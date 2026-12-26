using System;
using System.Collections.Generic;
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
        public void FourHumpChoosesTheLongerDesertWhenBothSidesHaveWater()
        {
            CaravanRoad(0, 280);
            // Both sides offer a landing at 110. More of the Dunes lie west of column 160.
            int id = Caravan();
            Assert.Greater(id, 0);
            Assert.AreEqual(50.5f, Mobs[id].AimX);
            host.MobTakenAway(id);

            // Keep the longer desert, but take away its landings. The east one must be usable.
            for (int x = 40; x <= 60; x++)
                truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Stone);
            id = Caravan();
            Assert.Greater(id, 0);
            Assert.AreEqual(270.5f, Mobs[id].AimX);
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

        // Three Blocks or less from its body while it walks, and above ground unless said otherwise.
        [TestCase(MobKind.SummerBeetle, MobAct.Rests, 0.6f, TestName = "FourHumpWalksPast(left alone)")]
        [TestCase(MobKind.Trundler, MobAct.Thing, 0.6f, TestName = "FourHumpWalksPast(a thing)")]
        [TestCase(MobKind.Trundler, MobAct.InJar, 0.6f, TestName = "FourHumpWalksPast(in a jar)")]
        [TestCase(MobKind.SandGulp, MobAct.Flag, 0.6f, TestName = "FourHumpWalksPast(a flag)")]
        [TestCase(MobKind.NobodysTracks, MobAct.Hidden, 0.6f, TestName = "FourHumpWalksPast(hidden)")]
        [TestCase(MobKind.SiltDiver, MobAct.Rests, -0.5f, TestName = "FourHumpWalksPast(buried)")]
        [TestCase(MobKind.LooseEnd, MobAct.WoundPot, 0.6f, TestName = "FourHumpWalksPast(a wound pot)")]
        [TestCase(MobKind.Trundler, MobAct.OnWall, 0.6f, TestName = "FourHumpWalksPast(on a wall)")]
        [TestCase(MobKind.Trundler, MobAct.Along, 0.6f, TestName = "FourHumpWalksPast(taken along)")]
        public void FourHumpIsNotStoppedByWhatNobodySeesOrHurtsNobody(MobKind kind, MobAct act, float up)
        {
            CaravanRoad();
            for (int x = 161; x <= 165; x++)
                truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Silt);
            int id = Caravan();
            Mobs.Add(new MobState(kind, 163, Ground + up, false).Doing(act, 0));
            host.Tick(1);
            Assert.AreEqual(162.5f, Mobs[id].X);
        }

        [Test]
        public void FourHumpStopsForASandGulpFromTheMomentItComesOutBesideIt()
        {
            CaravanRoad();
            int id = Caravan();
            int gulp = Mobs.Add(new MobState(MobKind.SandGulp, 164, Ground + 0.5f, false).Doing(MobAct.Flag, 0));
            host.Tick(1);
            Assert.AreEqual(162.5f, Mobs[id].X);
            Mobs.Set(gulp, Mobs[gulp].Doing(MobAct.Rests, 1));
            host.Tick(2);
            Assert.AreEqual(162.5f, Mobs[id].X);
        }

        [TestCase(ItemKind.StayThere)]
        [TestCase(ItemKind.UnderGlass)]
        public void FourHumpIsADuneAtADirectHitThatDoesNothingElseToIt(ItemKind weapon)
        {
            CaravanRoad();
            Pc reed = JoinedHere(1, 158, Armed(weapon));
            int id = Caravan();
            var done = new List<string>();
            host.MobPushed += (mob, push) => done.Add("pushed");
            host.MobHangs += mob => done.Add("hung");
            host.MobCaught += mob => done.Add("caught");
            MobAct? gone = null;
            reed.Guest.MobGone += (number, last, how) =>
            {
                if (number == id)
                    gone = last.Act;
            };
            Fight(0.3);
            Shoot(reed, id, weapon: weapon);
            Fight(0.5);
            Assert.IsFalse(Mobs.Has(id));
            Assert.AreEqual(MobAct.Thing, gone);
            CollectionAssert.IsEmpty(done);
            Assert.IsEmpty(host.Jars);
        }

        [Test]
        public void FourHumpIsLeftAloneByAHelper()
        {
            CaravanRoad();
            Pc reed = Attacker(true, 160.5f, ItemKind.WalkingKettle);
            int id = Caravan();
            Helper kettle = CallKettle(reed);
            bool butted = false;
            Fight(4, () => butted |= kettle.Mood == HelperMood.Butts);
            Assert.IsFalse(butted);
            Assert.IsTrue(Mobs.Has(id));
        }

        [Test]
        public void FourHumpIsLeftAloneByAJarsRing()
        {
            CaravanRoad();
            Pc reed = JoinedHere(1, 155, Armed(ItemKind.UnderGlass));
            int id = Caravan();
            int jarred = Dummy(157), other = Dummy(156);
            Fight(0.5);
            ThrowsAt(reed, jarred);
            Fight(0.5);
            int before = Mobs[other].Health;
            Strikes(reed, jarred);
            Fight(0.5);
            Assert.AreEqual(4, before - Mobs[other].Health, "it rang");
            Assert.IsTrue(Mobs.Has(id));
        }

        [Test]
        public void FourHumpIsLeftAloneByTheBumpOfADraggedJar()
        {
            CaravanRoad();
            Pc reed = JoinedHere(1, 161, Armed(ItemKind.UnderGlass));
            CaughtAndHeldFrom(reed, 156);
            int other = Dummy(160), id = Caravan();
            Ticks(40);
            Assert.AreEqual(10, Lost(other), "it bumped");
            Assert.IsTrue(Mobs.Has(id));
        }

        [Test]
        public void FourHumpIsLeftAloneByLeapingFire()
        {
            CaravanRoad();
            Pc reed = Joined(1, 161.5f, Armed(ItemKind.PocketCandle));
            HasStuck(reed);
            int id = Caravan(), leapt = 0;
            reed.Guest.FlameLeaps += flame => leapt++;
            HitsTheFlame(reed);
            Fight(1);
            Assert.AreEqual((0, 1), (leapt, reed.Guest.Flames.All.Count));
            Assert.IsTrue(Mobs.Has(id));
        }

        [Test]
        public void FourHumpWakesNoGrumpyBox()
        {
            CaravanRoad();
            Pc reed = Joined(1, 161, Armed(ItemKind.GrumpyBox));
            truth[new Spot(163, Ground - 1)] = new Block(BlockKind.Stone); // A box does not stand on sand.
            PutBox(reed, new Spot(163, Ground));
            int id = Caravan();
            Fight(3);
            Assert.IsNull(objects.Boxes.Of(reed.Player).TuneFrom);
            Assert.IsTrue(Mobs.Has(id));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void FourHumpTakesOneMobPlaceAndTheRarePlaceUntilItIsGone(bool arrives)
        {
            CaravanRoad(120, 262);
            var player = new PlayerThere(new Body(arrives ? 255 : 165, Ground + 1, 1, 2), MobPlace.LitSurface);
            bool Room() => MobSpawning.HasRoom(0, new[] { player }, host.ForSpawn(player.Body));
            MobKind Drawn() => MobLists.Real.Draw(new LandHere(LandKind.SingingDunes), MobTime.Day, Weather.None, 0,
                Mobs.Ids.Select(one => Mobs[one].Kind), new Rolls(n => 0), harbour.Clock.Time);
            int id = Caravan();
            // High in the air, where they stop nobody.
            Dummy(player.Body.X, up: 10);
            Dummy(player.Body.X + 1, up: 10);
            if (!arrives)
                for (int y = Ground; y < Ground + 9; y++)
                    truth[new Spot(163, y)] = new Block(BlockKind.Stone);
            double end = arrives ? 50 : 10;
            host.Tick(end - 0.01);
            Assert.IsFalse(Room());
            Assert.AreNotEqual(MobKind.FourHump, Drawn());
            host.Tick(end);
            Assert.IsFalse(Mobs.Has(id));
            Assert.IsTrue(Room());
            Assert.AreEqual(MobKind.FourHump, Drawn());
        }

        [Test]
        public void FourHumpsChestIsNotReachedByWhoOnlySaysTheyAreNear()
        {
            SafeRoad();
            Pc reed = Joined(1, 270);
            Assert.Greater(Caravan(), 0);
            Play(55.5);
            Guid mine = reed.Guest.PersonalChests.Keys.Single();
            Body near = reed.Body;
            SavedCharacter who = host.WhoIs(1);
            void Stands(float x)
            {
                host.See(1, new Body(x, near.Y, near.Width, near.Height));
                Play(2); // Longer than the Host remembers where somebody was.
            }
            Stands(230);
            int coins = who.Coins;
            Assert.AreEqual(Refusal.None, reed.Guest.OpenPersonal(mine, near));
            Play(0.5);
            Assert.AreEqual(Refusal.TooFar, AnswerTo(reed));
            Assert.IsNull(reed.Guest.PersonalChest(mine));
            Assert.AreEqual(coins, who.Coins);
            Stands(270);
            reed.Guest.OpenPersonal(mine, near);
            Play(0.5);
            Stands(230);
            byte[] chest = reed.Guest.PersonalChest(mine).Pack(), bag = who.Bag.Pack();
            reed.Guest.TakePersonal(mine, 0, near);
            Play(0.5);
            Assert.AreEqual(Refusal.TooFar, AnswerTo(reed));
            CollectionAssert.AreEqual(bag, who.Bag.Pack());
            Stands(270);
            reed.Guest.OpenPersonal(mine, near);
            Play(0.5);
            CollectionAssert.AreEqual(chest, reed.Guest.PersonalChest(mine).Pack());
        }

        [Test]
        public void FourHumpsChestKeepsWhatDoesNotFitOfAPile()
        {
            SafeRoad();
            host.Rolls = new Rolls(n => n - 1);
            Pc reed = Joined(1, 270);
            Assert.Greater(Caravan(), 0);
            Play(55.5);
            Guid mine = reed.Guest.PersonalChests.Keys.Single();
            reed.Guest.OpenPersonal(mine, reed.Body);
            Play(0.5);
            Chest chest = reed.Guest.PersonalChest(mine);
            int slot = Enumerable.Range(0, Chest.Places).First(i => chest[i].Count > 1);
            Stack pile = chest[slot];
            Bag bag = host.WhoIs(1).Bag;
            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, new Stack(ItemKind.Brick, 1));
            int largest = Item.Of(pile.Kind).Largest;
            bag.Put(10, new Stack(pile.Thing, largest - 1));
            for (int again = 0; again < 2; again++)
            {
                reed.Guest.TakePersonal(mine, slot, reed.Body);
                Play(0.5);
                Assert.AreEqual(new Stack(pile.Thing, pile.Count - 1), chest[slot]);
                Assert.AreEqual(largest, bag.CountOf(pile.Kind));
                Assert.AreEqual(Bag.Places - 2, bag.CountOf(ItemKind.Brick));
            }
        }

        // The World maker can flip the drawing independently of which side has the Dunes.
        [TestCase(false)]
        [TestCase(true)]
        public void FourHumpPrefersTheBasinOfOldSandglass(bool flipped)
        {
            for (ulong seed = 1; seed < 500; seed++)
            {
                SideLayout dunes = SideLayout.Draw(seed).Single(side => side.Land == SideLand.SingingDunes);
                SidePart part = dunes.Parts.Single(one => one.Kind == SideKind.SandglassGround);
                // The plain sand at offset 2 is exactly 110 away. The basin starts four columns farther on.
                int start = part.Flipped ? part.Right + 108 : part.X - 108;
                if (part.Flipped != flipped || dunes.IsEast != flipped || start < 25 || start > 774)
                    continue;
                MadeWorld made = WorldMaker.Make(seed, WorldRecipe.Larger);
                if (made.Plan.Attempt != 0)
                    continue;
                int ground = WorldRecipe.Larger.FlatRow + 1;
                int plain = flipped ? part.Right - 2 : part.X + 2;
                foreach (int centre in new[] { start, plain })
                    for (int x = centre - 2; x <= centre + 2; x++)
                        for (int y = ground - 6; y < made.World.Height; y++)
                            made.World[new Spot(x, y)] = y < ground ? new Block(BlockKind.Sand) : default;

                // Without a Plan, the very same ground must offer a better landing by distance alone.
                Assert.AreEqual(plain, Aim(new SavedWorld(Guid.NewGuid(), "Sand", made.World)), $"seed {seed}");
                int column = Aim(new SavedWorld(Guid.NewGuid(), "Larger", made));
                Assert.That(flipped ? part.Right - column : column - part.X, Is.InRange(6, 15), $"seed {seed}");
                return;

                int Aim(SavedWorld saved)
                {
                    var larger = new WorldHost(saved);
                    int player = start + (flipped ? -20 : 20);
                    int id = larger.TryFourHump(new Spot(start - 2, ground),
                        new[] { new PlayerThere(new Body(player, ground + 1, 1, 2), MobPlace.LitSurface) },
                        Array.Empty<Spot>(), saved.Clock);
                    Assert.Greater(id, 0, $"seed {seed}");
                    return (int)larger.MobsThere[id].AimX;
                }
            }
            Assert.Fail("No seed has Old Sandglass there.");
        }
    }
}
