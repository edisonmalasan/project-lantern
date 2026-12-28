using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Little Uncle between the PCs (#74): the Host has him, everybody sees him. What he does is LittleUncleTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private const byte UnclesMessage = 125;

        private static readonly Spot UnclesPlace = new Spot(162, Ground), Shaft = new Spot(163, Ground - 3);

        private Pc Pourer(bool isTheHosts = false) => Attacker(isTheHosts, 160.5f, ItemKind.LittleUncle, ItemKind.GrumpyBox, ItemKind.WalkingKettle);

        private Blow Pour(Pc pc, Spot spot, ItemKind weapon = ItemKind.LittleUncle)
        {
            Blow blow = Swing(pc, weapon);
            Fight(0.3);
            pc.Guest.Leave(LeftThing.Uncle, blow.Use, spot, pc.Body);
            Fight(0.3);
            return blow;
        }

        private LittleUncle UncleOf(Pc pc) => host.Weapons.Uncles.Of(pc.Player);

        // A shaft 1 wide and 3 deep, which everybody knows of.
        private LittleUncle PourGuard(Pc pc)
        {
            for (int y = 0; y < 3; y++)
                truth[new Spot(Shaft.X, Shaft.Y + y)] = default;
            Pour(pc, Shaft);
            Fight(0.6);
            Assert.AreEqual((LittleShape.Guard, LittleMood.Stands), (UncleOf(pc)?.Shape, UncleOf(pc)?.Mood));
            return UncleOf(pc);
        }

        private void AssertTheSameUncles()
        {
            foreach (Pc pc in pcs)
                CollectionAssert.AreEquivalent(host.Weapons.Uncles.All.Select(LittleState.Of), pc.Guest.Uncles.Values, $"player {pc.Player}");
        }

        [Test]
        public void LittleUncleIsPouredAndEverybodySeesHimAlsoWhoComesLater([Values] bool isTheHosts)
        {
            Pc reed = Pourer(isTheHosts), friend = Joined(2, 163.5f);
            var refused = RefusedOf(reed);
            Pour(reed, UnclesPlace);
            CollectionAssert.IsEmpty(refused);
            LittleState seen = friend.Guest.Uncles[reed.Player];
            Assert.AreEqual((LittleShape.Hill, UnclesPlace, LittleMood.Sinks), (seen.Shape, seen.From, seen.Mood));
            Assert.AreEqual(new Body(162.5f, Ground + 0.5f, 1.2f, 1), seen.Body);
            AssertTheSameUncles();
            Fight(0.6);
            Joined(4, 158.5f);
            Assert.AreEqual(1, pcs.Last().Guest.Uncles.Count);
            AssertTheSameUncles();
        }

        [Test]
        public void HisFlopTakes12AndEverybodySeesHimFlop([Values] bool isTheHosts)
        {
            Pc reed = Pourer(isTheHosts), friend = Joined(2, 158.5f);
            Pour(reed, UnclesPlace);
            var moods = new HashSet<LittleMood>();
            int dummy = Dummy(164);
            Fight(2.9, () => moods.Add(friend.Guest.Uncles[reed.Player].Mood));
            Assert.AreEqual(60_000 - 3 * 12, Mobs[dummy].Health);
            Assert.IsTrue(moods.Contains(LittleMood.Flops));
            Assert.AreEqual(1, TakingPartOf(dummy).Single());
        }

        private IReadOnlyList<int> TakingPartOf(int mob) => host.TakingPart.Of(mob, now).Select(player => player == 9 ? 1 : player).ToList();

        [Test]
        public void AGateStopsHimToo()
        {
            Pc reed = Pourer();
            Pour(reed, UnclesPlace);
            int dummy = Dummy(164);
            host.IsGuarded = (mob, from) => mob == dummy && from.X < 164;
            var seen = MobHitsOf(reed);
            Fight(2);
            Assert.AreEqual(60_000, Mobs[dummy].Health);
            Assert.IsNotEmpty(seen);
            Assert.IsTrue(seen.All(one => one.Mob == dummy && one.Blocked), string.Join(" ", seen));
        }

        [Test]
        public void HePrefersTheMobThatABatonHitLast()
        {
            Pc reed = Pourer();
            Pour(reed, UnclesPlace);
            Fight(0.6);
            int near = Dummy(162.5f), marked = Dummy(161.4f);
            Fight(0.1);
            Blow blow = Swing(reed, ItemKind.LittleUncle);
            Hit(reed, blow, HitTarget.Mob(marked));
            Fight(1.5);
            int before = Mobs[near].Health;
            Fight(2.5);
            Assert.AreEqual(before, Mobs[near].Health);
            Assert.Less(Mobs[marked].Health, 60_000 - 10 - 12);
        }

        [Test]
        public void HoldingTheBatonOnHimBringsHimBack([Values] bool isAGuard)
        {
            Pc reed = Pourer(), friend = Joined(2, 158.5f);
            if (isAGuard)
                PourGuard(reed);
            else
                Pour(reed, UnclesPlace);
            var refused = RefusedOf(reed);
            Fight(0.5);
            Pour(reed, isAGuard ? new Spot(Shaft.X, Ground + 2) : UnclesPlace);
            CollectionAssert.IsEmpty(refused);
            Assert.IsNull(UncleOf(reed));
            CollectionAssert.IsEmpty(friend.Guest.Uncles);
        }

        [Test]
        public void ANoIsSaidWithItsReasonAndHeStaysWhereHeWas()
        {
            Pc reed = Pourer();
            Pour(reed, UnclesPlace);
            Fight(1);
            var refused = RefusedOf(reed);
            int far = Pour(reed, new Spot(171, Ground)).Use, air = Pour(reed, new Spot(164, Ground + 2)).Use,
                other = Pour(reed, new Spot(164, Ground), ItemKind.GrumpyBox).Use;
            CollectionAssert.AreEqual(new[]
            {
                (WeaponAsk.Leave, far, HitRefusal.TooFar), (WeaponAsk.Leave, air, HitRefusal.NothingThere),
                (WeaponAsk.Leave, other, HitRefusal.UnknownUse)
            }, refused);
            Assert.AreEqual(UnclesPlace, UncleOf(reed).Hole.From);

            refused.Clear();
            Blow blow = Pour(reed, new Spot(164, Ground));
            reed.Guest.Leave(LeftThing.Uncle, blow.Use, new Spot(165, Ground), reed.Body);
            int soon = Pour(reed, new Spot(165, Ground)).Use;
            CollectionAssert.AreEqual(new[]
            {
                (WeaponAsk.Leave, blow.Use, HitRefusal.UnknownUse), (WeaponAsk.Leave, soon, HitRefusal.TooOften)
            }, refused);
            Assert.AreEqual(164, UncleOf(reed).Hole.From.X);
        }

        [Test]
        public void HeGoesForEverybodyWithTheBagAnotherHelperARestartAndHisPlayer([Range(1, 5)] int end)
        {
            Pc reed = Pourer(), friend = Joined(2, 158.5f);
            Pour(reed, UnclesPlace);
            Assert.AreEqual(1, friend.Guest.Uncles.Count);
            switch (end)
            {
                case 1:
                    host.WhoIs(1).Bag.Put(10, default);
                    break;
                case 2:
                    PutBox(reed, new Spot(164, Ground));
                    break;
                case 3:
                    Swing(reed, ItemKind.WalkingKettle);
                    break;
                case 4:
                    host.Hurt(reed.Player, 100, HurtFrom.NoArmourHelps);
                    host.StartAgain(new[] { reed.Player });
                    break;
                default:
                    Leave(reed);
                    break;
            }
            Fight(0.5);
            Assert.IsNull(host.Weapons.Uncles.Of(1));
            CollectionAssert.IsEmpty(friend.Guest.Uncles);
        }

        [Test]
        public void WhereHeIsPouredTheBoxAndTheKettleGoBack([Values] bool isTheBox)
        {
            Pc reed = Pourer();
            if (isTheBox)
                PutBox(reed, new Spot(164, Ground));
            else
                CallKettle(reed);
            Fight(0.5);
            Pour(reed, UnclesPlace);
            Assert.IsNotNull(UncleOf(reed));
            Assert.IsNull(host.Weapons.Helpers.Of(1));
            Assert.IsNull(objects.Boxes.Of(1));
        }

        [Test]
        public void TheSleepyBellsAndHeSendEachOtherBack()
        {
            Pc reed = Attacker(false, 160.5f, ItemKind.LittleUncle, ItemKind.SleepyBells);
            Pour(reed, UnclesPlace);
            Assert.IsNotNull(UncleOf(reed));
            Swing(reed, ItemKind.SleepyBells);
            Fight(1);
            Assert.IsNull(UncleOf(reed));
            Assert.IsNotNull(host.Weapons.Helpers.Bells.Of(1));
            Pour(reed, UnclesPlace);
            Assert.IsNotNull(UncleOf(reed));
            Assert.IsNull(host.Weapons.Helpers.Bells.Of(1));
        }

        [Test]
        public void WhileHisPlayerIsAGhostHeWaitsAndHitsNobody()
        {
            Pc reed = Pourer();
            Joined(2, 180.5f);
            Pour(reed, UnclesPlace);
            host.Hurt(reed.Player, 100, HurtFrom.NoArmourHelps);
            Assert.AreEqual(LifeState.Ghost, Life(reed.Player).State);
            int dummy = Dummy(164);
            Fight(2);
            Assert.AreEqual((LittleMood.Waits, 60_000), (UncleOf(reed).Mood, Mobs[dummy].Health));
            AssertTheSameUncles();
        }

        [Test]
        public void TheGuardDrawsMobsButNoThiefAndNoneThatAPlayerHasJustHit()
        {
            Pc reed = Pourer();
            LittleUncle guard = PourGuard(reed);
            int dummy = Dummy(165), thief = Mobs.Add(new MobState(MobKind.ButtonThief, 168.5f, Ground + 0.75f, true));
            CollectionAssert.AreEqual(new[] { guard }, host.GuardsFor(dummy));
            CollectionAssert.IsEmpty(host.GuardsFor(thief));

            // His own flop is not his player's blow.
            Fight(1);
            Assert.Less(Mobs[dummy].Health, 60_000);
            CollectionAssert.IsNotEmpty(host.GuardsFor(dummy));

            Blow blow = Swing(reed, ItemKind.LittleUncle);
            Move(reed, 163.5f);
            Hit(reed, blow, HitTarget.Mob(dummy));
            Fight(0.3);
            Move(reed, 160.5f);
            int health = Mobs[dummy].Health;
            CollectionAssert.IsEmpty(host.GuardsFor(dummy), $"it was hit, at {health}");
            Fight(3.1);
            CollectionAssert.IsNotEmpty(host.GuardsFor(dummy));
        }

        [Test]
        public void AMobsHitsOnTheGuardAreSeenByEverybodyUntilHeIsGone([Values] bool isTheHosts)
        {
            Pc reed = Pourer(isTheHosts), friend = Joined(2, 158.5f);
            PourGuard(reed);
            for (int hit = 1; hit < 4; hit++)
            {
                Assert.IsTrue(host.HurtGuard(reed.Player, 26));
                Fight(0.3);
                Assert.AreEqual(90 - 26 * hit, friend.Guest.Uncles[reed.Player].Health);
                AssertTheSameUncles();
            }
            host.HurtGuard(reed.Player, 26);
            Fight(0.3);
            CollectionAssert.IsEmpty(friend.Guest.Uncles);
            Assert.IsFalse(host.HurtGuard(reed.Player, 26));
        }

        // ---- The bridge

        [Test]
        public void EverybodySeesTheBridgeAndNobodyBuildsInItUntilHeIsGone([Values] bool isTheHosts)
        {
            for (int x = 162; x < 165; x++)
                truth[new Spot(x, Ground - 1)] = default;
            Pc reed = Pourer(isTheHosts), friend = Joined(2, 160.5f, With(new Stack(ItemKind.Brick, 5), new Stack(ItemKind.Platform, 5),
                new Stack(ItemKind.GrumpyBox, 1), new Stack(ItemKind.LittleUncle, 1), new Stack(ItemKind.Lamp, 1)));
            var spot = new Spot(163, Ground - 1);
            Pour(reed, spot);
            Fight(0.6);
            LittleState seen = friend.Guest.Uncles[reed.Player];
            Assert.AreEqual((LittleShape.Bridge, 3, true, new Body(163.5f, Ground - 0.5f, 3, 1)), (seen.Shape, seen.Wide, seen.CarriesFeet, seen.Body));
            AssertTheSameUncles();

            var refused = RefusedOf(friend);
            friend.Guest.Place(10, spot, BlockShape.Full, friend.Body, Nobody);
            Fight(0.5);
            friend.Guest.Place(11, spot, BlockShape.Platform, friend.Body, Nobody);
            Fight(0.5);
            friend.Guest.PutObject(14, spot, friend.Body, Nobody);
            Fight(0.5);
            Blow box = Swing(friend, ItemKind.GrumpyBox);
            Fight(0.3);
            friend.Guest.Leave(LeftThing.Box, box.Use, spot, friend.Body);
            Fight(0.5);
            Blow other = Pour(friend, spot);
            Assert.AreEqual((BlockKind.None, (WorldObject)null), (truth[spot].Kind, objects[spot]));
            CollectionAssert.AreEqual(new[] { (WeaponAsk.Leave, box.Use, HitRefusal.NothingThere), (WeaponAsk.Leave, other.Use, HitRefusal.NothingThere) }, refused);

            Pour(reed, spot);
            Assert.IsNull(UncleOf(reed), "his own player calls him back");
            friend.Guest.PutObject(14, spot, friend.Body, Nobody);
            Fight(0.5);
            Assert.IsNotNull(objects[spot]);
        }

        // The bridge lies in the row under the grass. A lamp takes three Spots, a box needs two, and a second Little Uncle would lie in the same place.
        [TestCase(LeftThing.Lamp, 2, false)]
        [TestCase(LeftThing.Lamp, 3, false)]
        [TestCase(LeftThing.Box, 2, false)]
        [TestCase(LeftThing.Box, 3, true)]
        [TestCase(LeftThing.Uncle, 2, false)]
        public void OnTheGroundOfTheHoleStandsOnlyWhatFitsUnderTheBridge(LeftThing what, int deep, bool fits)
        {
            int floor = Ground - deep;
            for (int x = 162; x < 166; x++)
                for (int y = floor; y < Ground; y++)
                    truth[new Spot(x, y)] = default;
            ItemKind weapon = what == LeftThing.Lamp ? ItemKind.StreetLamp : what == LeftThing.Box ? ItemKind.GrumpyBox : ItemKind.LittleUncle;
            Pc reed = Pourer(true), friend = JoinedHere(2, 160.5f, Armed(weapon));
            StandsAt(friend, 163.5f, floor + 0.4f);
            var bridge = new Spot(163, Ground - 1);
            Pour(reed, new Spot(163, floor));
            Fight(0.6);
            Assert.AreEqual((LittleShape.Bridge, bridge.Y), (UncleOf(reed).Shape, UncleOf(reed).Hole.Mouth.Y));

            Assert.AreEqual(fits, Stands());
            Pour(reed, bridge);
            Assert.IsNull(UncleOf(reed));
            Assert.IsTrue(Stands(), "without the bridge");

            bool Stands()
            {
                Blow blow = Swing(friend, weapon);
                Fight(0.4);
                friend.Guest.Leave(what, blow.Use, new Spot(164, floor), friend.Body);
                Fight(0.5);
                return what == LeftThing.Lamp ? objects.Lamps.Of(2) != null
                    : what == LeftThing.Box ? objects.Boxes.Of(2) != null
                    : UncleOf(friend) != null;
            }
        }

        [Test]
        public void OnesOwnBridgeIsNotInTheWayWhenHeIsPouredAnewUnderIt()
        {
            for (int x = 162; x < 166; x++)
                for (int y = Ground - 3; y < Ground; y++)
                    truth[new Spot(x, y)] = default;
            Pc reed = Pourer(true);
            Pour(reed, new Spot(163, Ground - 3));
            Fight(1);
            Pour(reed, new Spot(164, Ground - 3));
            Assert.AreEqual((LittleShape.Bridge, new Spot(164, Ground - 3)), (UncleOf(reed).Shape, UncleOf(reed).Hole.From));
        }

        // Two holes become one, 6 wide, and both lie across it.
        [Test]
        public void OneIsCalledBackAlsoWhereAnothersBridgeLies()
        {
            foreach (int x in new[] { 161, 162, 164, 165, 166 })
                truth[new Spot(x, Ground - 1)] = default;
            Pc reed = Pourer(true), friend = JoinedHere(2, 160.5f, Armed(ItemKind.LittleUncle));
            Pour(friend, new Spot(162, Ground - 1));
            Pour(reed, new Spot(165, Ground - 1));
            Fight(0.6);
            Assert.AreEqual((LittleShape.Hill, LittleShape.Bridge), (UncleOf(friend).Shape, UncleOf(reed).Shape));
            truth[new Spot(163, Ground - 1)] = default;
            Fight(0.6);
            Assert.AreEqual((LittleShape.Bridge, UncleOf(friend).Body), (UncleOf(friend).Shape, UncleOf(reed).Body));

            Pour(reed, new Spot(165, Ground - 1));
            Assert.IsNull(UncleOf(reed));
            Pour(friend, new Spot(162, Ground - 1));
            Assert.IsNull(UncleOf(friend));
        }

        [Test]
        public void OutsideTheWorldNobodyIsPoured()
        {
            Pc reed = Pourer(true);
            Pour(reed, new Spot(int.MaxValue, int.MaxValue));
            Pour(reed, new Spot(int.MinValue, 0));
            Assert.IsNull(UncleOf(reed));
        }

        [Test]
        public void TheListOfTheUnclesIsReadWholeOrNotAtAll()
        {
            Pc reed = Pourer(), friend = Joined(2, 158.5f);
            Pour(reed, UnclesPlace);
            Fight(0.6);
            byte[] list = friend.ToGuest.Sent.Last(message => message[0] == UnclesMessage);
            LittleState before = friend.Guest.Uncles[1];
            // Behind the kind: how many, then owner, shape.
            var changed = (byte[])list.Clone();
            changed[2] = 5;
            for (int length = 1; length < changed.Length; length++)
                friend.Guest.Hear(changed.Take(length).ToArray());
            friend.Guest.Hear(changed.Append((byte)0).ToArray());
            // The shape after the guard's, and one more health than there is.
            foreach ((int place, byte wrong) in new[] { (6, (byte)3), (list.Length - 1, (byte)91) })
            {
                var bad = (byte[])changed.Clone();
                bad[place] = wrong;
                friend.Guest.Hear(bad);
            }
            Assert.AreEqual(before, friend.Guest.Uncles.Values.Single());
            friend.Guest.Hear(changed);
            Assert.AreEqual(5, friend.Guest.Uncles.Keys.Single());
        }
    }
}
