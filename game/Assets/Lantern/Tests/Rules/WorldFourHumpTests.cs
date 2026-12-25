using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private void CaravanRoad(int left = 60, int right = 319)
        {
            truth.LowestGround = Ground - 4;
            for (int x = left; x <= right; x++)
                for (int y = Ground - 16; y < Ground; y++)
                    truth[new Spot(x, y)] = new Block(BlockKind.Sand);
        }

        private int Caravan(int centre = 160, WorldClock time = null) =>
            host.TryFourHump(new Spot(centre - 2, Ground),
                new[] { new PlayerThere(new Body(centre - 20, Ground + 1, 1, 2), MobPlace.LitSurface) },
                Array.Empty<Spot>(), time ?? harbour.Clock);

        [Test]
        public void FourHumpWalksAHundredInFiftyWithoutAnAttackTurn()
        {
            CaravanRoad(120, 262);
            var turns = new AttackTurns();
            for (int i = 1; i <= 3; i++)
                Assert.IsTrue(turns.TryTake(20 + i, 1));
            int id = Caravan();
            Assert.Greater(id, 0);
            Assert.AreEqual((160.5f, 260.5f, Ground + 1.75f), (Mobs[id].X, Mobs[id].AimX, Mobs[id].Y));
            harbour.Clock.Passes(WorldClock.BrightLasts);
            host.Tick(49.99);
            Assert.AreEqual(260.48, Mobs[id].X, 0.001);
            host.Tick(50);
            Assert.IsFalse(Mobs.Has(id));
            Assert.IsFalse(turns.TryTake(24, 1));
        }

        [TestCase(4, 0, true)]
        [TestCase(5, 0, false)]
        [TestCase(0, 3, true)]
        [TestCase(0, 4, false)]
        [TestCase(0, -3, true)]
        [TestCase(0, -4, false)]
        public void FourHumpNeedsASafeWayAcross(int gap, int step, bool crosses)
        {
            CaravanRoad();
            int id = Caravan();
            for (int x = 163; x < 163 + gap; x++)
                for (int y = Ground - 8; y < Ground; y++)
                    truth[new Spot(x, y)] = default;
            for (int x = 163; x < 178; x++)
                for (int y = Math.Min(Ground, Ground + step); y < Math.Max(Ground, Ground + step); y++)
                    truth[new Spot(x, y)] = step > 0 ? new Block(BlockKind.Stone) : default;
            host.Tick(9.99);
            Assert.AreEqual(crosses ? 180.48 : 160.5, Mobs[id].X, 0.001);
            host.Tick(10);
            Assert.AreEqual(crosses, Mobs.Has(id));
        }

        [Test]
        public void FourHumpChecksTheLandingBeforeItStartsOverAGap()
        {
            CaravanRoad();
            int id = Caravan();
            for (int x = 163; x <= 166; x++)
                for (int y = Ground - 8; y < Ground; y++)
                    truth[new Spot(x, y)] = default;
            var roof = new Spot(167, Ground + 3);
            truth[roof] = new Block(BlockKind.Stone);
            host.Tick(1);
            Assert.AreEqual(160.5f, Mobs[id].X);
            truth[roof] = default;
            host.Tick(4);
            Assert.AreEqual(166.5f, Mobs[id].X);
        }

        [Test]
        public void FourHumpChecksItsBackUnderTheCeilingAndResetsOnProgress()
        {
            CaravanRoad();
            int id = Caravan();
            truth[new Spot(163, Ground + 2)] = new Block(BlockKind.Stone);
            var ceiling = new Spot(158, Ground + 5);
            truth[ceiling] = new Block(BlockKind.Stone);
            host.Tick(9);
            Assert.AreEqual(160.5f, Mobs[id].X);
            truth[ceiling] = default;
            host.Tick(9.5);
            Assert.AreEqual((161.5f, Ground + 4.75f), (Mobs[id].X, Mobs[id].Y));
            truth[new Spot(164, Ground + 6)] = new Block(BlockKind.Stone);
            host.Tick(19.49);
            Assert.IsTrue(Mobs.Has(id));
            host.Tick(19.5);
            Assert.IsFalse(Mobs.Has(id));
        }

        [Test]
        public void FourHumpCountsTwoFoesOnceAndTwoStopsTogether()
        {
            CaravanRoad();
            int id = Caravan();
            int Foe(float x) => Mobs.Add(new MobState(MobKind.Trundler, x, Ground + 1, false));
            int a = Foe(163), b = Foe(164);
            host.Tick(11);
            Assert.AreEqual(160.5f, Mobs[id].X);
            host.MobTakenAway(a);
            host.MobTakenAway(b);
            host.Tick(12);
            Assert.AreEqual(162.5f, Mobs[id].X);
            Foe(164);
            host.Tick(20.99);
            Assert.IsTrue(Mobs.Has(id));
            host.Tick(21);
            Assert.IsFalse(Mobs.Has(id));
            Assert.IsEmpty(loose.Ids);
        }

        [Test]
        public void FourHumpFailsOnlyForADirectBlowAndLeavesNoDrops()
        {
            CaravanRoad();
            Pc reed = Joined(1, 159, Armed());
            int id = Caravan();
            Play(0.3);
            MobAct? gone = null;
            reed.Guest.MobGone += (number, last, how) =>
            {
                if (number == id && how == MobEnd.TakenAway)
                    gone = last.Act;
            };
            int coins = reed.Character.Coins;
            Hit(reed, Swing(reed), HitTarget.Mob(id));
            Play(0.4);
            Assert.IsFalse(Mobs.Has(id));
            Assert.AreEqual(MobAct.Thing, gone);
            Assert.AreEqual(coins, reed.Character.Coins);
            Assert.IsEmpty(loose.Ids);
        }

        [Test]
        public void FourHumpDrawsTwoOrdinaryMobsAtFifteenAndThirtyFive()
        {
            CaravanRoad();
            Pc reed = Joined(1, 190.5f);
            host.Rolls = new Rolls(n => 0);
            int id = Caravan();
            Play(14.8);
            Assert.AreEqual(1, Mobs.Ids.Count());
            Play(0.3);
            int first = Mobs.Ids.Single(other => other != id);
            Assert.AreEqual(MobKind.SandGulp, Mobs[first].Kind);
            Assert.IsFalse(MobSpawning.IsOnScreen(truth, reed.Body, Mobs[first].Room, MobSpawning.SpareRound));
            host.MobTakenAway(first);
            Move(reed, 230.5f);
            Play(19.7);
            Assert.AreEqual(1, Mobs.Ids.Count());
            Play(0.4);
            Assert.AreEqual(MobKind.SandGulp, Mobs[Mobs.Ids.Single(other => other != id)].Kind);
        }

        private void SafeRoad()
        {
            CaravanRoad();
            // Keep the second encounter off the road while everybody waits at the destination.
            objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(249, Ground)));
        }

        [Test]
        public void FourHumpSavesOnlyWhatIsLeftUntilTheOriginalDeadline()
        {
            SafeRoad();
            var body = new Body(270, Ground + 1, 1, 2);
            var wick = NewCharacter("Wick");
            WorldGuest here = host.JoinHere(1, wick, body);
            Assert.Greater(Caravan(), 0);
            host.Tick(75); // 55 to arrive, then 20 of the 300.
            Guid key = here.PersonalChests.Keys.Single();
            here.OpenPersonal(key, body);
            Chest chest = here.PersonalChest(key);
            Assert.IsFalse(chest[0].IsNothing);
            here.TakePersonal(key, 0, body);
            Assert.IsTrue(chest[0].IsNothing);
            int coins = wick.Coins;
            byte[] remaining = chest.Pack();
            host.Disconnect(1);
            SavedWorld saved = Reopened(harbour);
            var again = new WorldHost(saved);
            again.Rolls = new Rolls(n => throw new AssertionException("No new roll"));
            WorldGuest back = again.JoinHere(3, wick, body);
            Assert.AreEqual(key, back.PersonalChests.Keys.Single());
            again.Tick(279.99);
            back.OpenPersonal(key, body);
            CollectionAssert.AreEqual(remaining, back.PersonalChest(key).Pack());
            Assert.AreEqual(coins, wick.Coins);
            again.Tick(280);
            Assert.IsEmpty(back.PersonalChests);
            Assert.IsNull(back.PersonalChest(key));
        }

        [Test]
        public void FourHumpRefusesAnotherOwnersKeyAndLeavesAFullBagsShareAlone()
        {
            SafeRoad();
            SavedCharacter full = NewCharacter("Reed");
            for (int i = 1; i < Bag.Places; i++)
                full.Bag.Put(i, new Stack(ItemKind.Brick, 1));
            Pc reed = Joined(1, 270, full), wick = Joined(2, 270), down = Joined(3, 270);
            Assert.Greater(Caravan(), 0);
            host.Tick(now += 54.9);
            host.Hurt(3, 200, HurtFrom.NoArmourHelps);
            Play(0.5);
            Assert.IsEmpty(down.Guest.PersonalChests);
            Guid mine = reed.Guest.PersonalChests.Keys.Single();
            Guid theirs = wick.Guest.PersonalChests.Keys.Single();
            wick.Guest.OpenPersonal(theirs, wick.Body);
            byte[] forged = wick.ToHost.Sent.Last().ToArray();
            wick.ToHost.Cut();
            Assert.AreEqual(58, forged[0]);
            mine.ToByteArray().CopyTo(forged, 15);
            host.Hear(2, forged);
            Assert.AreEqual(Refusal.NothingThere, LastAnswer(wick));
            Assert.AreEqual(0, host.WhoIs(2).Coins);
            reed.Guest.OpenPersonal(mine, reed.Body);
            Play(0.5);
            Chest chest = reed.Guest.PersonalChest(mine);
            byte[] before = chest.Pack();
            int coins = full.Coins;
            Assert.Greater(coins, 0);
            reed.Guest.TakePersonal(mine, 0, reed.Body);
            reed.Guest.OpenPersonal(mine, reed.Body);
            Play(0.5);
            CollectionAssert.AreEqual(before, chest.Pack());
            Assert.AreEqual(coins, full.Coins);
        }

        [Test]
        public void FourHumpPrefersMoreDesertAndNeedsADaylightStartAndAClearLanding()
        {
            CaravanRoad(0, 235);
            var night = new WorldClock();
            night.Passes(WorldClock.BrightLasts);
            Assert.AreEqual(0, Caravan(time: night));
            int id = Caravan();
            Assert.AreEqual(50.5f, Mobs[id].AimX);
            host.Tick(1);
            Assert.AreEqual(158.5f, Mobs[id].X);
            host.MobTakenAway(id);
            truth[new Spot(50, Ground - 1)] = new Block(BlockKind.Stone);
            id = Caravan();
            Assert.AreEqual(47.5f, Mobs[id].AimX);
            host.MobTakenAway(id);
            for (int x = 40; x <= 60; x++)
                truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Stone);
            Assert.AreEqual(0, Caravan());
        }

        private void AtWater(Pc pc, float x)
        {
            host.See(pc.Player, pc.Body = new Body(x, Ground + 1.75f, 0.8f, 0.8f));
        }

        [Test]
        public void FourHumpLeavesOneChestPerStandingCharacterAtTwelveButNotBeyond()
        {
            SafeRoad();
            Pc reed = Joined(1, 270), wick = Joined(2, 282), far = Joined(3, 282.6f);
            AtWater(wick, 282.5f);
            AtWater(far, 282.6f);
            int id = Caravan();
            Play(55.5);
            Assert.IsFalse(Mobs.Has(id));
            Guid mine = reed.Guest.PersonalChests.Keys.Single();
            Guid theirs = wick.Guest.PersonalChests.Keys.Single();
            Assert.AreNotEqual(mine, theirs);
            var water = new Spot(270, Ground);
            Assert.AreEqual(water, reed.Guest.PersonalChests[mine]);
            Assert.IsEmpty(far.Guest.PersonalChests);
            Assert.IsNull(reed.Guest.ChestAt(water));
            Assert.IsNull(reed.Guest.PersonalChest(mine));
            Assert.AreEqual(Refusal.None, wick.Guest.OpenPersonal(theirs, wick.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.TooFar, AnswerTo(wick));
            Assert.IsNull(wick.Guest.PersonalChest(theirs));
            AtWater(wick, 271);
            reed.Guest.OpenPersonal(mine, reed.Body);
            wick.Guest.OpenPersonal(theirs, wick.Body);
            Play(0.5);
            Chest seen = reed.Guest.PersonalChest(mine);
            Assert.IsFalse(seen[0].IsNothing);
            Assert.IsNull(wick.Guest.PersonalChest(mine));
            foreach (var (owner, key) in new[] { (reed, mine), (wick, theirs) })
            {
                byte[][] messages = owner.ToGuest.Sent.Where(bytes => bytes[0] == 138).ToArray();
                Assert.IsTrue(messages.Any(bytes => bytes[21] == 2), "An open chest, with contents");
                foreach (byte[] bytes in messages)
                    Assert.AreEqual(key, new Guid(bytes.Skip(1).Take(16).ToArray()));
            }
            Assert.IsFalse(far.ToGuest.Sent.Any(bytes => bytes[0] == 138));
            var first = seen[0];
            int had = Owns(reed, first.Kind);
            reed.Guest.TakePersonal(mine, 0, reed.Body);
            reed.Guest.TakePersonal(mine, 0, reed.Body);
            Play(0.6);
            Assert.AreEqual(had + first.Count, Owns(reed, first.Kind));
            Assert.IsTrue(seen[0].IsNothing);
            Assert.IsFalse(wick.Guest.PersonalChest(theirs)[0].IsNothing);
            byte[] left = seen.Pack();
            Leave(reed);
            Pc late = Joined(1, 270);
            Assert.IsEmpty(late.Guest.PersonalChests);
            Pc back = Joined(4, 270, AsTheyWere(reed));
            Assert.AreEqual(mine, back.Guest.PersonalChests.Keys.Single());
            back.Guest.OpenPersonal(mine, back.Body);
            Play(0.5);
            CollectionAssert.AreEqual(left, back.Guest.PersonalChest(mine).Pack());
            host.Tick(now += 300);
            Play(0.5);
            Assert.IsEmpty(back.Guest.PersonalChests);
            Assert.IsNull(back.Guest.PersonalChest(mine));
            Assert.AreEqual(Refusal.NothingThere, back.Guest.OpenPersonal(mine, back.Body));
        }
    }
}
