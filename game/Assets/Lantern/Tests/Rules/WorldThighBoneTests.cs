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

        // A target near column 163 is in reach 0.2 s after release from 159.5.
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

        [Test]
        public void TheThighBoneOnAThreadCanBeCaughtInTheSweepBeforeItFlies()
        {
            ARoomToSwingIn();
            Pc reed = Thrower(9, 160.5f);
            HushFights();
            host.SeeBoss(Hush.Number, new Body(164, Ground + 1, 2, 2), null);
            int bossHits = 0;
            host.BossStruck = (target, player, damage) => { bossHits++; return damage; };
            int first = Dummy(164), second = Dummy(164);
            BoneHits(reed, first);
            Fight(0.5);
            BoneHits(reed, second);
            Fight(0.5);
            Blow atBoss = Swing(reed, ItemKind.ThighBone);
            Fight(0.2);
            Hit(reed, atBoss, HitTarget.Boss(Hush.Number));
            Fight(0.5);
            Assert.AreEqual(1, bossHits);
            Assert.AreEqual(2, BoneCount(reed));
            int far = Dummy(158.4f), near = Dummy(159);
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(OnLampPost, reed.Body));
            Blow cast = reed.Guest.OnThread(Plain(reed, ItemKind.ThighBone), 22, 0);
            reed.Guest.Use(cast, reed.Body);
            reed.Guest.BoneHits(new[] { new WeaponHit(9, cast.Use, HitTarget.Mob(far), now),
                new WeaponHit(9, cast.Use, HitTarget.Mob(near), now) }, now, reed.Body);
            Assert.AreEqual(60000 - 35, Mobs[near].Health);
            Assert.AreEqual(60000, Mobs[far].Health);
            Assert.AreEqual(near, reed.Guest.Bones[(9, cast.Use)].Carrier);
            Assert.AreEqual(OnLampPost, host.ThreadOf(9));
            Fight(0.2);
            Hit(reed, cast, HitTarget.Mob(first));
            Assert.AreEqual(60000 - 23, Mobs[first].Health);
            Assert.AreEqual(0, BoneCount(reed));
        }

        [Test]
        public void AThighBoneThrownJustAfterLettingGoTakesNoSpeedAlong()
        {
            ARoomToSwingIn();
            Pc reed = Thrower(9, 160.5f);
            int mob = Dummy(164);
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(OnLampPost, reed.Body));
            Fight(0.1);
            reed.Guest.LetGo(reed.Body);
            // A shot still would, for 0.3 s. The Thigh Bone is Steel: only a live thread counts.
            Blow cast = reed.Guest.OnThread(Plain(reed, ItemKind.ThighBone), 22, 0);
            Assert.IsTrue(cast.Thread.IsNothing);
            // Nor does the Host believe a PC that says otherwise.
            reed.Guest.Use(Forged(cast, OnLampPost, 22), reed.Body);
            Fight(0.2);
            Hit(reed, cast, HitTarget.Mob(mob));
            Assert.AreEqual(60000 - 23, Mobs[mob].Health);
        }

        [Test]
        public void AThighBoneTurnsAtCoverAndIsLostAtReturnCoverOrAfterTwoSeconds()
        {
            Pc reed = Thrower(9);
            Wall(164);
            Blow blow = Swing(reed, ItemKind.ThighBone);
            var bone = new ThighBone(blow);
            bone.Step(truth, objects, reed.Body, 0.3);
            Assert.IsTrue(bone.Returning);
            Assert.AreEqual(163.2f, bone.X, 0.01);
            Assert.IsNull(bone.Meets(truth, objects, new Body(164.5f, reed.Body.Y, 0.5f, 1), 0, 0.3));
            Assert.IsNotNull(bone.Meets(truth, objects, new Body(161, reed.Body.Y, 0.1f, 1), 0, 0.3));
            objects.Put(new WorldObject(ObjectKind.Door, new Spot(161, Ground)));
            bone.Step(truth, objects, reed.Body, 0.6);
            Assert.IsTrue(bone.Ended);
            Assert.AreEqual(162.25f, bone.X, 0.01);
            var away = new ThighBone(new Blow(9, 2, ItemKind.ThighBone, ItemKind.ThighBone, 159, reed.Body.Y, -1, 0, 0));
            var distant = new Body(100, reed.Body.Y, 1, 1);
            away.Step(truth, objects, distant, 1.99);
            Assert.IsFalse(away.Ended);
            away.Step(truth, objects, distant, 2);
            Assert.IsTrue(away.Ended);
        }

        [Test]
        public void TheThighBoneCannotTakeAFlyerButSpendsTheThirdAndGoesOn()
        {
            Pc reed = Thrower(9);
            int moth = Mobs.Add(new MobState(MobKind.MothLamp, 163, Ground + 1, true));
            int later = Dummy(165);
            TwoSmallHits(9);
            Blow blow = BoneHits(reed, moth);
            Assert.IsNull(host.TakerOf(moth));
            Fight(0.14);
            Assert.AreEqual(0, BoneCount(reed));
            Hit(reed, blow, HitTarget.Mob(later));
            Fight(0.1);
            Assert.AreEqual(60000 - 23, Mobs[later].Health);
            Assert.AreEqual(1, BoneCount(reed));
        }

        [Test]
        public void TheThighBoneCanBeFetchedByAHopperButNotAcrossANewPit()
        {
            Pc reed = Thrower(9, 156);
            int mob = Mobs.Add(new MobState(MobKind.FrostGulp, 163.5f, Ground + 0.5f, true));
            TwoSmallHits(9);
            Blow bone = Swing(reed, ItemKind.ThighBone);
            Fight(0.46);
            Hit(reed, bone, HitTarget.Mob(mob));
            Assert.IsNotNull(host.TakerOf(mob));
            Fight(0.06);
            for (int x = 158; x <= 161; x++)
                for (int y = Ground - 5; y < Ground; y++)
                    truth[new Spot(x, y)] = default;
            Fight(2.1);
            Assert.IsNull(host.TakerOf(mob));
            Assert.IsFalse(host.Weapons.Doors.IsOpen(mob, now));
            Assert.Greater(Mobs[mob].X, 161);
        }

        [Test]
        public void AGuestThrowsAThighBoneAndALateOneSeesTheCarrierButNoHitReplays()
        {
            Pc reed = Joined(9, 156, Armed(ItemKind.ThighBone)), friend = Joined(2, 154);
            int mob = Dummy(164);
            TwoSmallHits(9);
            var opens = new List<(HitTarget Target, double Until)>();
            friend.Guest.Opened += (target, until) => opens.Add((target, until));
            Fight(0.5);
            Assert.AreEqual(2, BoneCount(reed));
            Blow bone = Swing(reed, ItemKind.ThighBone);
            Fight(0.5);
            Assert.IsTrue(friend.Guest.Bones.ContainsKey((9, bone.Use)));
            Hit(reed, bone, HitTarget.Mob(mob));
            Fight(0.4);
            Pc late = JoinedHere(3, 154, With());
            foreach (Pc pc in new[] { reed, friend, late })
            {
                ThighBone seen = pc.Guest.Bones[(9, bone.Use)];
                Assert.AreEqual(mob, seen.Carrier);
                Assert.AreEqual(2, seen.Until - seen.At, 0.00001);
                Assert.AreEqual(0, pc.Guest.Marks.CountOf(default, 9, ItemKind.ThighBone));
            }
            Assert.AreEqual(60000 - 23, Mobs[mob].Health);
            Fight(1);
            Assert.IsEmpty(friend.Guest.Bones);
            Assert.IsEmpty(late.Guest.Bones);
            Assert.AreEqual(HitTarget.Mob(mob), opens.Single().Target);
            Assert.IsTrue(host.Weapons.Doors.IsOpen(mob, opens.Single().Until - 0.01));
            Assert.IsFalse(host.Weapons.Doors.IsOpen(mob, opens.Single().Until));
        }

        [TestCase("leaves")]
        [TestCase("falls")]
        [TestCase("dies")]
        [TestCase("pull")]
        public void AThighBoneCannotArriveAfterTheRunIsBrokenOff(string how)
        {
            Pc reed = Thrower(9), friend = Thrower(2, 162);
            int mob = Dummy(163, 30);
            TwoSmallHits(9);
            Fight(0.5);
            BoneHits(reed, mob);
            Assert.IsNotNull(host.TakerOf(mob));
            switch (how)
            {
                case "leaves":
                    pcs.Remove(reed);
                    host.Disconnect(9);
                    break;
                case "falls":
                    host.Hurt(9, 200, HurtFrom.Boss);
                    host.StartAgain(new[] { 9 });
                    break;
                case "dies":
                    Shoot(friend, mob, weapon: ItemKind.StrayHand);
                    Assert.IsFalse(Mobs.Has(mob));
                    break;
                case "pull":
                    Assert.AreEqual(Refusal.None, friend.Guest.Pull(ThreadEnd.OnMob(mob), friend.Body));
                    break;
            }
            Assert.IsNull(host.TakerOf(mob));
            Fight(0.6);
            Assert.IsEmpty(friend.Guest.Bones);
            Assert.IsFalse(host.Weapons.Doors.IsOpen(mob, now));
        }

        [Test]
        public void AThighBoneCanFirstHitOnTheReturn()
        {
            Pc reed = Thrower(9);
            int mob = Dummy(163);
            var answers = AnswersOf(reed);
            host.GiveLight(9, -3);
            Blow blow = Swing(reed, ItemKind.ThighBone);
            Hit(reed, blow, HitTarget.Mob(mob));
            Fight(0.9);
            Hit(reed, blow, HitTarget.Mob(mob));
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { 0, 23 }, answers.Select(a => a.Answer.Damage));
            Assert.AreEqual(1, Life(9).Light);
            Assert.AreEqual(1, BoneCount(reed));
        }

        [Test]
        public void TheThirdThighBoneHitOnAnAlreadyTakenMobSpendsTheCountWithoutStealingIt()
        {
            Pc reed = Thrower(9), friend = Thrower(2);
            int mob = Dummy(163);
            var ball = new Taker(TakerKind.Ball, friend.Player, 5);
            Assert.IsTrue(host.TakeAlong(mob, ball, now + 2));
            TwoSmallHits(9);
            Blow blow = BoneHits(reed, mob);
            Fight(0.1);
            Assert.AreEqual(0, BoneCount(reed));
            Assert.AreEqual(ball, host.TakerOf(mob));
            Assert.IsNull(reed.Guest.Bones[(9, blow.Use)].Carrier);
        }

        [Test]
        public void TheThighBoneCannotHitAfterTheThrowerFallsAndWakes()
        {
            Pc reed = Thrower(9);
            int mob = Dummy(163);
            TwoSmallHits(9);
            Blow blow = Swing(reed, ItemKind.ThighBone);
            Fight(0.2);
            host.Hurt(9, 200, HurtFrom.Boss);
            host.StartAgain(new[] { 9 });
            Hit(reed, blow, HitTarget.Mob(mob));
            Fight(0.2);
            Assert.IsEmpty(reed.Guest.Bones);
            Assert.AreEqual(0, BoneCount(reed));
            Assert.AreEqual(60000, Mobs[mob].Health);
        }

        [Test]
        public void AThighBoneThreadSweepCannotReachThroughCover()
        {
            Pc reed = Thrower(9, 160.1f);
            var blow = Forged(Plain(reed, ItemKind.ThighBone), OnLampPost, 22);
            var bone = new ThighBone(blow);
            Body body = new Body(158.8f, Ground + 0.4f, 0.1f, 0.1f);
            Assert.AreEqual(now, bone.Meets(truth, objects, body, now, now));
            Wall(159);
            Assert.IsNull(bone.Meets(truth, objects, body, now, now));
        }

        [Test]
        public void AThighBoneCanTouchAtReleaseAndASecondTargetEarnsNoMoreLight()
        {
            Pc reed = Thrower(9);
            int here = Dummy(159.5f), later = Dummy(163);
            var answers = AnswersOf(reed);
            Blow blow = Swing(reed, ItemKind.ThighBone);
            Hit(reed, blow, HitTarget.Mob(here));
            Fight(0.2);
            Hit(reed, blow, HitTarget.Mob(later));
            CollectionAssert.AreEqual(new[] { (23, 1), (23, 0) },
                answers.Select(a => (a.Answer.Damage, a.Answer.Light)));
        }

        [Test]
        public void TheRunnerWithTheThighBoneComesToWithinOneBlock()
        {
            Pc reed = Thrower(9);
            int mob = Dummy(163);
            TwoSmallHits(9);
            BoneHits(reed, mob);
            Assert.IsNotNull(host.TakerOf(mob));
            for (double end = now + 1; now < end && host.TakerOf(mob) != null;)
                Fight(0.02);
            Assert.IsTrue(host.Weapons.Doors.IsOpen(mob, now), "it was laid down");
            Assert.That(Mobs[mob].X - reed.Body.X, Is.InRange(0.5f, 1.001f));
        }

        [Test]
        public void TheThighBoneLosesTheRunnerAtTwoSecondsEvenIfTheHandKeepsMoving()
        {
            Pc reed = Thrower(9);
            int mob = Dummy(163);
            TwoSmallHits(9);
            BoneHits(reed, mob);
            double start = now;
            reed.Body = new Body(132, Ground + 0.4f, 0.8f, 0.8f);
            host.See(9, reed.Body);
            Fight(1.94);
            Assert.IsNotNull(host.TakerOf(mob));
            Fight(0.1);
            Assert.IsNull(host.TakerOf(mob));
            Assert.IsFalse(host.Weapons.Doors.IsOpen(mob, now));
            Assert.IsFalse(host.MobStops.MayStop(mob, start + 4.9));
        }

        [Test]
        public void ReopeningKeepsTheThighBoneButNeitherFlightRunnerNorCounts()
        {
            Pc reed = Thrower(9), wick = Thrower(2);
            int mob = Dummy(163);
            TwoSmallHits(9);
            TwoSmallHits(2);
            BoneHits(reed, mob);
            Swing(wick, ItemKind.ThighBone);
            Assert.IsNotNull(host.TakerOf(mob));
            Assert.AreEqual(2, reed.Guest.Bones.Count);

            var reopened = new WorldHost(SavedAndOpened());
            WorldGuest again = reopened.JoinHere(9, AsTheyWere(reed), reed.Body);
            WorldGuest other = reopened.JoinHere(2, AsTheyWere(wick), wick.Body);
            Assert.IsEmpty(again.Bones);
            Assert.IsEmpty(other.Bones);
            Assert.IsNull(reopened.TakerOf(mob));
            Assert.AreEqual(0, reopened.Weapons.Marks.CountOf(default, 2, ItemKind.ThighBone));
            Assert.AreEqual(1, reopened.WhoIs(9).Bag.CountOf(ItemKind.ThighBone));
            Assert.AreEqual(1, reopened.WhoIs(2).Bag.CountOf(ItemKind.ThighBone));
        }

        [Test]
        public void DeliveryCannotExtendAnOpeningThatOutlastsTheFiveSeconds()
        {
            var doors = new OpenDoors();
            Assert.IsTrue(doors.TryOpen(1, 6.0, 0));
            Assert.IsFalse(doors.TryOpen(1, ThighBone.Opens, 5));
            Assert.IsFalse(doors.IsOpen(1, 6));
        }
    }
}
