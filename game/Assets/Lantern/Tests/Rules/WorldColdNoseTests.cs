using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [Test]
        public void ColdNoseCallsOneBodyAndUsesTheButtonMiceBaton()
        {
            const ItemKind nose = ItemKind.ColdNose;
            Weapon baton = Weapon.Find(nose);
            Assert.IsNotNull(baton);
            Assert.AreEqual(WeaponClass.Flock, baton.Class);
            Assert.AreEqual((0d, 0.10, 0.23), (baton.Start, baton.Hit, baton.Rest));
            Assert.AreEqual((10, 1.4f), (baton.Of(1).Damage, baton.Of(1).Reach));
            Pc reed = JoinedHere(9, 160.5f, Armed(nose));
            Blow use = Swing(reed, nose);
            Helper dog = host.Weapons.Helpers.AllOf(9).Single();
            Assert.AreEqual(nose, dog.Kind.Weapon);
            int id = Dummy(161.5f);
            Hit(reed, use, HitTarget.Mob(id));
            Assert.AreEqual(60000 - 10, Mobs[id].Health);
            Fight(0.4);
            Swing(reed, nose);
            Assert.AreSame(dog, host.Weapons.Helpers.AllOf(9).Single());
        }

        private Pc KeeperOfNose()
        {
            Pc reed = JoinedHere(9, 160.5f, Armed(ItemKind.ColdNose, ItemKind.ButtonMice));
            Swing(reed, ItemKind.ColdNose);
            host.Tick(now = 0.02);
            return reed;
        }

        private Helper Nose => host.Weapons.Helpers.Of(9);

        [Test]
        public void ColdNoseHasItsOwnSizeRunAndBiteButNoMouseJobs()
        {
            HelperKind kind = HelperKind.ColdNose;
            Assert.AreEqual((0.8f, 0.8f, 9f, 4f), (kind.Width, kind.Height, kind.Speed, kind.JumpHeight));
            Assert.AreEqual((12f, 15f, 1d, 3d), (kind.Sight, kind.Leash, kind.StuckAfter, kind.LeftAlone));
            Assert.AreEqual((1.5f, 2.5f), (kind.TrotsBehind, kind.StandsWithin));
            Assert.AreEqual((10f, 4f, 10d), (kind.OrderFar, kind.Guards, kind.OrderLasts));
            Assert.AreEqual((0.2, 0.1, 0.7, 13, 1f), (kind.Start, kind.Hit, kind.Rest, kind.Damage, kind.Reach));
            Assert.AreEqual((1, 0, false), (kind.Many, kind.HitsToBoil, kind.Fetches));
        }

        [Test]
        public void ColdNoseMeasuresFromTheStartingPointAndResetsForMovementAndJump()
        {
            Pc reed = KeeperOfNose();
            void See(float x, bool jump = false)
            {
                reed.Body = new Body(x, Ground + 0.4f, 0.8f, 0.8f);
                host.See(9, reed.Body, jumped: jump);
            }
            See(160.75f);
            host.Tick(now = 1);
            See(161);
            host.Tick(now = 1.99);
            Assert.AreEqual(HelperMood.Walks, Nose.Mood);
            host.Tick(now = 2);
            Assert.AreEqual(HelperMood.Hides, Nose.Mood);
            See(161.01f);
            Assert.AreEqual(HelperMood.Walks, Nose.Mood);
            host.Tick(now = 3.99);
            Assert.AreEqual(HelperMood.Walks, Nose.Mood);
            host.Tick(now = 4);
            Assert.AreEqual(HelperMood.Hides, Nose.Mood);
            See(161.01f, true);
            Assert.AreEqual(HelperMood.Walks, Nose.Mood);
            host.Tick(now = 5.99);
            Assert.AreEqual(HelperMood.Walks, Nose.Mood);
            host.Tick(now = 6);
            Assert.AreEqual(HelperMood.Hides, Nose.Mood);
        }

        [Test]
        public void ColdNoseWaitsForReachAndOnlyItsFirstBiteFromHidingIsDouble()
        {
            KeeperOfNose();
            host.Tick(now = 2);
            float x = Nose.X;
            int far = Dummy(166);
            Fight(0.4);
            Assert.AreEqual((x, HelperMood.Hides), (Nose.X, Nose.Mood));
            int near = Dummy(x + 0.5f);
            Fight(0.1);
            Assert.AreEqual(HelperMood.Butts, Nose.Mood);
            Assert.AreEqual(60000, Mobs[near].Health);
            Fight(0.3);
            Assert.AreEqual(60000 - 26, Mobs[near].Health);
            Fight(1);
            Assert.AreEqual(60000 - 26 - 13, Mobs[near].Health);
            Assert.AreEqual(60000, Mobs[far].Health);
            Assert.IsFalse(Nose.Kick(1, 0, now));
        }

        [Test]
        public void ColdNoseCanBeCalledOutOfHidingForOrdinaryDamage()
        {
            Pc reed = KeeperOfNose();
            host.Tick(now = 2);
            int id = Dummy(Nose.X);
            Assert.AreEqual(Refusal.None, reed.Guest.Pull(ThreadEnd.OnHelper(9), reed.Body));
            Assert.AreEqual(HelperMood.Comes, Nose.Mood);
            Assert.IsFalse(Nose.Call(now));
            host.Tick(now = 2.1);
            Assert.AreEqual(60000 - 13, Mobs[id].Health);
            Assert.AreEqual(HelperMood.Walks, Nose.Mood);
            Mobs.Set(id, Mobs[id].At(180, Ground + 0.6f, true));
            host.Tick(now = 3.99);
            Assert.AreEqual(HelperMood.Walks, Nose.Mood);
            host.Tick(now = 4);
            Assert.AreEqual(HelperMood.Hides, Nose.Mood);
        }
    }
}
