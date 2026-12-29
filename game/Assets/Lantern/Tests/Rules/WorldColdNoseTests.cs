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
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench) }, Sources.Of(nose));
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

        [Test]
        public void ColdNoseGuardsTheOrderInsteadOfBitingTheClosestAndDoesNotFetch()
        {
            Pc reed = KeeperOfNose();
            Fight(2.1);
            Assert.AreEqual(HelperMood.Hides, Nose.Mood);
            int stack = loose.Add(new Stack(ItemKind.Brick, 1), OnGround(159));
            int near = Dummy(160), far = Dummy(167);
            Blow baton = Swing(reed, ItemKind.ColdNose);
            reed.Guest.Order(baton.Use, OnGround(167), reed.Body);
            Assert.AreEqual(HelperMood.Walks, Nose.Mood);
            Fight(1.4);
            Assert.AreEqual(60000, Mobs[near].Health);
            Assert.AreEqual(60000 - 13, Mobs[far].Health);
            Assert.AreEqual((Spot?)OnGround(167), Nose.SentTo);
            Assert.AreEqual(ItemKind.None, Nose.Carries);
            Assert.AreEqual(OnGround(159), loose.At(stack));
            Fight(2);
            Assert.AreNotEqual(HelperMood.Hides, Nose.Mood);
        }

        [Test]
        public void ColdNoseMarkEndsHidingAndARejectedOrderCannotMoveIt()
        {
            Pc reed = KeeperOfNose();
            host.Tick(now = 2);
            reed.Guest.Order(999, OnGround(166), reed.Body);
            Assert.AreEqual(HelperMood.Hides, Nose.Mood);
            int id = Dummy(161);
            Hit(reed, Swing(reed, ItemKind.ColdNose), HitTarget.Mob(id));
            Assert.AreEqual(HelperMood.Walks, Nose.Mood);
            Fight(0.4);
            Assert.AreEqual(60000 - 10 - 13, Mobs[id].Health);
        }

        [Test]
        public void ColdNoseCanBiteABossButDoesNothingElseToIt()
        {
            KeeperOfNose();
            HushFights();
            int hurt = 0;
            host.BossStruck = (target, player, damage) => { hurt += damage; return damage; };
            host.SeeBoss(Hush.Number, new Body(Nose.X, Ground + 1.6f, 2.4f, 3.2f), null);
            host.LightWon += (player, light) => Assert.Fail("A bite earns no Light");
            Fight(0.5);
            Assert.AreEqual(13, hurt);
            Assert.AreEqual(ItemKind.None, Nose.Carries);
            Assert.IsEmpty(loose.Ids);
        }

        [TestCase("fall")]
        [TestCase("leave")]
        [TestCase("replace")]
        public void ColdNoseStaysWhenAnotherWeaponIsHeldAndGoesWithItsKey(string why)
        {
            Pc reed = KeeperOfNose();
            Helper original = Nose;
            Fight(0.4);
            Swing(reed, ItemKind.StrayHand);
            Fight(2);
            Assert.AreSame(original, Nose);
            Assert.AreEqual(HelperMood.Hides, Nose.Mood);
            if (why == "fall")
                host.Hurt(9, 200, HurtFrom.Boss);
            else if (why == "leave")
                host.Disconnect(9);
            else
                Swing(reed, ItemKind.ButtonMice);
            Assert.IsFalse(host.Weapons.Helpers.All.Contains(original));
            Assert.AreEqual(why == "replace" ? 3 : 0, host.Weapons.Helpers.AllOf(9).Count);
        }

        [Test]
        public void ColdNoseLateJoinShowsJustTheNoseAndRejectsForgedHelpers()
        {
            KeeperOfNose();
            host.Tick(now = 2);
            Pc late = Joined(2);
            HelperState seen = late.Guest.Helpers[9];
            Assert.AreEqual((ItemKind.ColdNose, HelperMood.Hides, 2d), (seen.Weapon, seen.Mood, seen.Since));
            Assert.AreEqual(Refusal.NothingThere, late.Guest.Pull(ThreadEnd.OnHelper(9), late.Body));
            byte[] list = late.ToGuest.Sent.Last(message => message[0] == HelpersMessage);
            foreach (var wrong in new[] { (25, (byte)HelperMood.Whistles), (25, (byte)HelperMood.Flies),
                (25, (byte)HelperMood.Sits), (25, (byte)7), (36, (byte)1), (37, (byte)ItemKind.Brick),
                (14, (byte)ItemKind.WalkingKettle) })
            {
                var forged = (byte[])list.Clone();
                forged[wrong.Item1] = wrong.Item2;
                late.Guest.Hear(forged);
                Assert.AreEqual(seen, late.Guest.Helpers[9], $"bad byte at {wrong.Item1}");
            }
        }

        [Test]
        public void ColdNoseSeesNeitherAnOrderNorAnEnemyThroughAShutDoor()
        {
            Pc reed = KeeperOfNose();
            objects.Put(new WorldObject(ObjectKind.Door, OnGround(162)));
            Dummy(163);
            int visible = Dummy(154);
            Blow use = Swing(reed, ItemKind.ColdNose);
            reed.Guest.Order(use.Use, OnGround(164), reed.Body);
            Fight(0.1);
            Assert.IsNull(Nose.SentTo);
            Assert.AreEqual(visible, Nose.Target);
        }

        [Test]
        public void ColdNoseChoosesLowerNumberOnATieAndCannotBiteThroughANewDoor()
        {
            KeeperOfNose();
            var owner = new HelperOwner(new Body(160.5f, Ground + 0.4f, 0.8f, 0.8f), false);
            var body = new Body(161, Ground + 0.4f, 1.2f, 0.8f);
            var pair = new[] { (7, body), (3, body) };
            Nose.Step(truth, owner, pair, 0.04, 0.02, objects: objects);
            Assert.AreEqual(3, Nose.Target);
            Assert.AreEqual(HelperMood.Butts, Nose.Mood);
            objects.Put(new WorldObject(ObjectKind.Door, OnGround(160)));
            Assert.IsEmpty(Nose.Step(truth, owner, pair, 0.24, 0.2, objects: objects).Hits);
        }

        [Test]
        public void ColdNoseNeverUnscrewsAnExtraMaterialOrBoils()
        {
            KeeperOfNose();
            int id = Dummy(160);
            Fight(9);
            Assert.AreEqual(60000 - 9 * 13, Mobs[id].Health);
            Assert.IsEmpty(loose.Ids);
            Assert.IsFalse(Nose.Kick(1, 0, now));
        }

        [Test]
        public void ColdNoseStartsAnotherWaitAtTheBite()
        {
            KeeperOfNose();
            host.Tick(now = 2);
            int id = Dummy(Nose.X);
            host.Tick(now = 2.1);
            host.Tick(now = 2.31);
            Assert.AreEqual(60000 - 26, Mobs[id].Health);
            Mobs.Set(id, Mobs[id].At(184, Ground, false));
            host.Tick(now = 4.09);
            Assert.AreEqual(HelperMood.Walks, Nose.Mood);
            host.Tick(now = 4.1);
            Assert.AreEqual(HelperMood.Hides, Nose.Mood);
        }

        [Test]
        public void ColdNoseRecallSweepsItsSquareOncePerEnemyWithoutLight()
        {
            KeeperOfNose();
            host.Tick(now = 2);
            Assert.IsTrue(Nose.Call(now));
            var owner = new HelperOwner(new Body(Nose.X + 5, Nose.Y, 0.8f, 0.8f), false);
            var edge = new Body(Nose.X + 2, Nose.Y + 0.42f, 0.2f, 0.1f);
            var outside = new Body(edge.X, Nose.Y + 0.47f, 0.2f, 0.1f);
            var step = Nose.Step(truth, owner, new[] { (1, edge), (1, edge), (2, outside), (3, edge) }, now + 0.5, 0.5);
            CollectionAssert.AreEquivalent(new[] { (1, 13), (3, 13) }, step.Hits);
            Assert.IsTrue(step.Comes);
            Assert.AreEqual(HelperMood.Walks, Nose.Mood);
        }
    }
}
