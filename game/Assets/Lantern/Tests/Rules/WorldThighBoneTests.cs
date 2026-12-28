using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private Pc Thrower(int player, float x = 159.5f) => JoinedHere(player, x, Armed(ItemKind.ThighBone));

        // The same three targets are in reach of a bone 0.2 s after release.
        private Blow BoneHits(Pc pc, int mob)
        {
            Blow bone = Swing(pc, ItemKind.ThighBone);
            Fight(0.2);
            pc.Guest.Hit(new WeaponHit(pc.Player, bone.Use, HitTarget.Mob(mob), bone.Time + 0.2), now, pc.Body);
            return bone;
        }

        [Test]
        public void TheThirdSmallHitOfAThighBoneRunsBackAndOpensOnlyOnDelivery()
        {
            Pc reed = Thrower(9);
            int first = Dummy(163), second = Dummy(163), third = Dummy(163);
            Fight(0.1);
            BoneHits(reed, first);
            Assert.AreEqual(60000 - 23, Mobs[first].Health);
            Assert.IsNull(host.TakerOf(first));
            Fight(0.5);
            BoneHits(reed, second);
            Assert.IsNull(host.TakerOf(second));
            Fight(0.5);
            Blow catches = BoneHits(reed, third);
            Assert.AreEqual(new Taker(TakerKind.Bone, 9, catches.Use), host.TakerOf(third));
            Assert.IsFalse(host.Weapons.Doors.IsOpen(third, now));
            Fight(0.2);
            Assert.AreEqual(161.4f, Mobs[third].X, 0.18f);
            Fight(0.2);
            Assert.IsNull(host.TakerOf(third));
            Assert.IsTrue(host.Weapons.Doors.IsOpen(third, now));
            Assert.IsFalse(host.MobStops.MayStop(third, now));
            Fight(1.55);
            Assert.IsFalse(host.Weapons.Doors.IsOpen(third, now));
        }

        private void TwoSmallHits(int player) => host.Weapons.Marks.Count(default, player, ItemKind.ThighBone, 2);

        private static int BoneCount(Pc pc) => pc.Guest.Marks.CountOf(default, pc.Player, ItemKind.ThighBone);

        [Test]
        public void AThighBoneCanOverlapAnotherAndHitsOnceAcrossBothLegs()
        {
            Pc reed = Thrower(9);
            int mob = Dummy(163);
            var answers = AnswersOf(reed);
            Blow first = BoneHits(reed, mob);
            Fight(0.48);
            Blow next = Swing(reed, ItemKind.ThighBone);
            Assert.AreEqual(2, reed.Guest.Bones.Count);
            Fight(0.22);
            Hit(reed, first, HitTarget.Mob(mob));
            Hit(reed, next, HitTarget.Mob(mob));
            Fight(0.6);
            CollectionAssert.AreEqual(new[] { 23, 0, 23 }, answers.Select(a => a.Answer.Damage));
            Assert.AreEqual(HitRefusal.AlreadyHit, answers[1].Answer.Refusal);
            Assert.AreEqual(2, BoneCount(reed));
            Assert.AreEqual(1, Owns(reed, ItemKind.ThighBone));
            Fight(0.6);
            Assert.IsEmpty(reed.Guest.Bones);
        }

        [Test]
        public void TwoThighBonesCanHitButOnlyTheFirstGetsTheRunner()
        {
            Pc reed = Thrower(9), wick = Thrower(2);
            int mob = Dummy(163);
            TwoSmallHits(9);
            TwoSmallHits(2);
            Blow first = Swing(reed, ItemKind.ThighBone), other = Swing(wick, ItemKind.ThighBone);
            Fight(0.2);
            Hit(reed, first, HitTarget.Mob(mob));
            Hit(wick, other, HitTarget.Mob(mob));
            Assert.AreEqual(60000 - 46, Mobs[mob].Health);
            Assert.AreEqual(new Taker(TakerKind.Bone, 9, first.Use), host.TakerOf(mob));
            Fight(0.04);
            Assert.AreEqual(0, BoneCount(wick));
            Assert.AreEqual(mob, wick.Guest.Bones[(9, first.Use)].Carrier);
            Assert.IsNull(reed.Guest.Bones[(2, other.Use)].Carrier);
        }

        [TestCase(4.99, false)]
        [TestCase(5.00, true)]
        public void AThighBoneSharesTheDoorknockersFiveSeconds(double after, bool opens)
        {
            var doors = new OpenDoors();
            doors.Knock(1, false, 0, 0);
            doors.Knock(1, false, 0.1, 0.1);
            Assert.IsTrue(doors.Knock(1, false, 0.2, 0.2));
            Assert.IsFalse(doors.TryOpen(1, 1.5, 2));
            Assert.IsFalse(doors.IsOpen(1, 3.2));
            double at = 0.2 + after;
            Assert.AreEqual(opens, doors.TryOpen(1, 1.5, at));
            Assert.AreEqual(opens, doors.IsOpen(1, at + 1.49));
            Assert.IsFalse(doors.IsOpen(1, at + 1.5));
        }

        [Test]
        public void TheThighBoneTurnsAtNineAndComesToTheMovingHand()
        {
            Pc reed = Thrower(9);
            var hand = new Hand(Weapon.Find(ItemKind.ThighBone));
            hand.Press(0);
            Assert.IsEmpty(hand.Advance(0.099));
            CollectionAssert.AreEqual(new[] { 0.1, 0.76 }, hand.Advance(0.8)
                .Where(one => one.Kind == HandEventKind.Blow).Select(one => one.At));
            Blow blow = Swing(reed, ItemKind.ThighBone);
            var bone = new ThighBone(blow);
            bone.Step(truth, objects, reed.Body, blow.Time + 9.0 / 16);
            Assert.AreEqual(168.5f, bone.X, 0.001f);
            Assert.IsTrue(bone.Returning);
            var above = new Body(168.5f, Ground + 4.4f, 1, 1);
            bone.Step(truth, objects, above, blow.Time + 9.0 / 16 + 0.125);
            Assert.AreEqual(Ground + 2.4f, bone.Y, 0.001f);
            bone.Step(truth, objects, above, blow.Time + 1);
            Assert.IsTrue(bone.Ended);
            Assert.AreEqual(above.Y - 0.25f, bone.Y, 0.001f);
        }
    }
}
