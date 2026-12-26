using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What the Host tells everybody near about each blow that reaches a Mob, stopped or not.
    public sealed partial class WorldMessagesTests
    {
        private static List<(int Mob, MobSide Side, bool Blocked)> MobHitsOf(Pc pc)
        {
            var seen = new List<(int, MobSide, bool)>();
            pc.Guest.MobHit += (mob, side, blocked) => seen.Add((mob, side, blocked));
            return seen;
        }

        [Test]
        public void MobHitIsToldToWhoeverKnowsTheMobAndToNobodyElse([Values] bool isBlocked)
        {
            Pc reed = Joined(1, 161.8f, Armed()), wick = JoinedHere(2, 164.2f, Armed()), far = Joined(3, 40.5f);
            int gulp = GateGulp();
            Fight(1);
            Assert.IsFalse(far.Guest.Mobs.ContainsKey(gulp));
            var seen = new[] { reed, wick, far }.Select(MobHitsOf).ToArray();
            GateSwing(isBlocked ? wick : reed, gulp);
            var expected = new[] { (gulp, isBlocked ? MobSide.Right : MobSide.Left, isBlocked) };
            CollectionAssert.AreEqual(expected, seen[0]);
            CollectionAssert.AreEqual(expected, seen[1]);
            Assert.IsEmpty(seen[2]);
            Assert.IsFalse(far.ToGuest.Sent.Any(message => message[0] == 148), "they are not even told");
        }

        [TestCase(161.8f, 0f, 0.5f, 1, 0, MobSide.Left)]
        [TestCase(164.2f, 0f, 0.5f, -1, 0, MobSide.Right)]
        [TestCase(163f, 1.4f, 0.5f, 0, -1, MobSide.Above)]
        [TestCase(163f, 0f, 1.9f, 0, 1, MobSide.Below)]
        public void MobHitSaysTheSideItCameFrom(float x, float up, float gulpUp, int dirX, int dirY, MobSide side)
        {
            Pc reed = Joined(1, x, Armed());
            reed.Body = new Body(x, reed.Body.Y + up, reed.Body.Width, reed.Body.Height);
            host.See(reed.Player, reed.Body);
            // It faces the blow from a side, so that the gate is not in the way.
            int gulp = Mobs.Add(new MobState(MobKind.Gulp, 163, Ground + gulpUp, side != MobSide.Right, Swallowed.GardenGate));
            host.IsCross = mob => false;
            Fight(1);
            var seen = MobHitsOf(reed);
            var blow = new Blow(reed.Player, ++lastUse, ItemKind.StrayHand, ItemKind.StrayHand, reed.Body.X, reed.Body.Y, dirX, dirY, now, 1);
            reed.Guest.Use(blow, reed.Body);
            Fight(0.1);
            Hit(reed, blow, HitTarget.Mob(gulp));
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { (gulp, side, false) }, seen);
        }

        [Test]
        public void MobHitIsToldBeforeTheMobIsGone()
        {
            Pc reed = Joined(1, 161.8f, Armed());
            int dummy = Dummy(163, health: 1);
            Fight(1);
            var order = new List<string>();
            reed.Guest.MobHit += (mob, side, blocked) => order.Add("hit");
            reed.Guest.MobGone += (mob, last, how) => order.Add("gone");
            Hit(reed, Swing(reed), HitTarget.Mob(dummy));
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { "hit", "gone" }, order);
        }

        [Test]
        public void MobHitIsToldOfAFourHumpThatGoesIntoADune()
        {
            Pc reed = Joined(1, 161.8f, Armed());
            int hump = Mobs.Add(new MobState(MobKind.FourHump, 164, Ground + 1.75f, true));
            Fight(0.5);
            var seen = MobHitsOf(reed);
            Hit(reed, Swing(reed), HitTarget.Mob(hump));
            Fight(0.5);
            Assert.IsFalse(Mobs.Has(hump));
            CollectionAssert.AreEqual(new[] { (hump, MobSide.Left, false) }, seen);
        }

        // Burning hurts many times over and would flood the line. What set it alight was a blow.
        [Test]
        public void MobHitIsNotToldOfBurning()
        {
            Pc reed = Joined(1, 160.5f, Armed(ItemKind.PocketCandle));
            int dummy = Dummy(163);
            var seen = MobHitsOf(reed);
            Fight(0.5);
            SetsAlight(reed, HitTarget.Mob(dummy));
            Fight(0.5);
            int health = Mobs[dummy].Health;
            Fight(6);
            Assert.Less(Mobs[dummy].Health, health, "it burnt");
            Assert.AreEqual(1, seen.Count);
        }

        [Test]
        public void MobHitComesOnceForEachBlowOfAHelper([Values] bool isBlocked)
        {
            Pc reed = Owner();
            var seen = MobHitsOf(reed);
            int struck = 0;
            host.MobStruck += (mob, player, damage) => struck++;
            host.IsGuarded = (mob, from) => isBlocked;
            CallKettle(reed);
            int dummy = Dummy(162.2f);
            Fight(3);
            Assert.IsNotEmpty(seen);
            if (!isBlocked)
                Assert.AreEqual(struck, seen.Count);
            Assert.IsTrue(seen.All(one => one == (dummy, MobSide.Left, isBlocked)), string.Join(" ", seen));
        }

        [Test]
        public void MobHitIsToldOfABellPullLampThatAGateStops()
        {
            objects.Put(new WorldObject(ObjectKind.LampPost, new Spot(168, Ground)));
            Pc reed = Attacker(false, 160.5f, ItemKind.BellPull);
            int lying = NineBreathsAt(166, Ground + 0.5f, MobAct.Goes, health: 60_000);
            Fight(1);
            var seen = MobHitsOf(reed);
            host.IsGuarded = (mob, from) => true;
            BellPull pull = Pulls(reed, size: 0.1f);
            Strikes(reed, pull, lying);
            Fight(0.5);
            Assert.AreEqual(60_000, Mobs[lying].Health);
            Assert.AreEqual((lying, true), seen.Select(one => (one.Mob, one.Blocked)).Single());
        }

        [Test]
        public void MobHitIsToldOnceOfASharedFlashThatAGateStops()
        {
            LampAt(162);
            Pc first = JoinedHere(8, 160.5f, Armed(ItemKind.BellPull)), second = JoinedHere(9, 161.5f, Armed(ItemKind.BellPull));
            int mob = Dummy(164);
            Fight(0.6);
            var seen = MobHitsOf(first);
            host.IsGuarded = (which, from) => true;
            Pulls(first);
            Pulls(second, after: 0.05);
            Fight(1);
            Assert.AreEqual(60_000, Mobs[mob].Health);
            Assert.AreEqual((mob, true), seen.Select(one => (one.Mob, one.Blocked)).Single());
        }

        [Test]
        public void MobHitThatIsDamagedTellsNothing()
        {
            Pc reed = Joined(1, 161.8f);
            int dummy = Dummy(163);
            Fight(1);
            var seen = MobHitsOf(reed);
            byte[] Said(int mob, byte side, byte blocked) =>
                new byte[] { 148 }.Concat(BitConverter.GetBytes(mob)).Concat(new[] { side, blocked }).ToArray();
            byte[] good = Said(dummy, 1, 0);
            reed.Guest.Hear(Said(dummy, 0, 0));
            reed.Guest.Hear(Said(dummy, 5, 0));
            reed.Guest.Hear(Said(dummy, 1, 2));
            reed.Guest.Hear(Said(dummy + 100, 1, 0));
            reed.Guest.Hear(good.Take(good.Length - 1).ToArray());
            reed.Guest.Hear(good.Append((byte)0).ToArray());
            Assert.IsEmpty(seen);
            reed.Guest.Hear(Said(dummy, 4, 1));
            CollectionAssert.AreEqual(new[] { (dummy, MobSide.Below, true) }, seen);
        }
    }
}
