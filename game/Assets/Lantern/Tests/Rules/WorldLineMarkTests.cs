using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private static readonly ItemKind StingKey = ItemKind.LongSting;

        [Test]
        public void LineMarksRoundOnceForTheirOwnerBeforeOpenAndKeepTheNewestTwo()
        {
            var weapons = new WeaponHost();
            LineMarks marks = weapons.Stings;
            HitTarget target = HitTarget.Mob(5);
            marks.Put(1, StingKey, target, 15, 0);
            Assert.AreEqual(23, weapons.HelperHit(1, 5, 20, 0).Damage);
            Assert.AreEqual(20, weapons.HelperHit(2, 5, 20, 0).Damage);
            Assert.AreEqual(20, weapons.HelperHit(1, 6, 20, 0).Damage);
            Assert.AreEqual(44, weapons.BoxHit(1, 5, 0).Damage);
            // Use two stand-ins for future Lines, so two friends and three Lines can be tested now.
            marks.Put(2, StingKey, target, 15, 0);
            marks.Put(1, ItemKind.ButtonMice, target, 10, 0.1);
            Assert.AreEqual(25, weapons.HelperHit(1, 5, 20, 0.1).Damage);
            Assert.AreEqual(13, weapons.HelperHit(1, 5, 10, 0.1).Damage);
            Assert.IsTrue(weapons.Doors.TryOpen(5, false, 0.1));
            Assert.AreEqual(31, weapons.HelperHit(1, 5, 20, 0.1).Damage);
            marks.Put(1, ItemKind.GrumpyBox, target, 20, 0.2);
            Assert.AreEqual(31, weapons.HelperHit(1, 5, 20, 0.2).Damage);
            CollectionAssert.AreEquivalent(new[] { ItemKind.GrumpyBox, ItemKind.ButtonMice },
                marks.All.Where(m => m.Owner == 1).Select(m => m.Line));
            Assert.AreEqual(3, marks.All.Count);
            marks.Put(1, ItemKind.ButtonMice, HitTarget.Mob(6), 10, 0.3);
            Assert.AreEqual(24, weapons.HelperHit(1, 5, 20, 3.9).Damage);
            Assert.AreEqual(22, weapons.HelperHit(1, 6, 20, 4.29).Damage);
            Assert.AreEqual(20, weapons.HelperHit(1, 6, 20, 4.3).Damage);
        }

        private Blow StingAt(Pc pc, params int[] ids)
        {
            Blow blow = Swing(pc, StingKey);
            host.Tick(now = blow.Time + 0.1);
            foreach (int id in ids)
                Hit(pc, blow, HitTarget.Mob(id));
            return blow;
        }

        [Test]
        public void LongStingMarksTheLastSurvivingTipContactEvenAfterAHaftHit()
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey));
            int high = Dummy(165.5f, up: 2.4f), low = Dummy(165.5f), shortOne = Dummy(164);
            Blow use = StingAt(pc, low, high, shortOne);
            LineMark mark = pc.Guest.LineMarks.Single();
            Assert.AreEqual((9, StingKey, HitTarget.Mob(low), 15), (mark.Owner, mark.Line, mark.Target, mark.Percent));
            Assert.AreEqual(use.Time + 4.1, mark.Until, 0.00001);
            Fight(0.5);
            StingAt(pc, shortOne);
            Assert.AreEqual(mark.Until, pc.Guest.LineMarks.Single().Until);
            Fight(0.5);
            StingAt(pc, low);
            Assert.Greater(pc.Guest.LineMarks.Single().Until, mark.Until);
        }

        [Test]
        public void LongStingTipStopsAtStoneEvenIfTheHaftTouchesAWideBody()
        {
            var line = new LongSting(Sting());
            Wall(163, Ground + 4, Ground + 16);
            var wide = new Body(164, Ground + 10, 4, 1);
            var hits = line.Step(truth, objects, new[] { (HitTarget.Mob(1), 1, wide) }, 11);
            Assert.AreEqual(1, hits.Count);
            Assert.IsEmpty(line.Tips);
        }

        [Test]
        public void LongStingOwnersShareTheTargetButKeepTheirOwnMarksAndLoseThemOnFallOrLeave()
        {
            Pc reed = Joined(1, character: Armed(StingKey)), wick = Joined(2, character: Armed(StingKey));
            int mob = Dummy(166);
            Fight(0.3);
            foreach (Pc pc in new[] { reed, wick })
            {
                Blow blow = Swing(pc, StingKey);
                Fight(0.08);
                Hit(pc, blow, HitTarget.Mob(mob));
            }
            Fight(0.7);
            Pc late = Connect(3);
            late.Guest.Join();
            PlayUntil(() => late.Guest.LineMarks.Count == 2 && late.Guest.Mobs.ContainsKey(mob), 2);
            foreach (Pc pc in new[] { reed, wick, late })
            {
                CollectionAssert.AreEquivalent(new[] { 1, 2 }, pc.Guest.LineMarks.Select(m => m.Owner));
                Assert.IsTrue(pc.Guest.LineMarks.All(m => m.Target.Equals(HitTarget.Mob(mob))));
                Assert.AreEqual(59970, pc.Guest.Mobs[mob].Health);
            }
            host.Hurt(1, 200, HurtFrom.Boss);
            Fight(0.4);
            Assert.AreEqual(2, late.Guest.LineMarks.Single().Owner);
            Leave(wick);
            Fight(0.4);
            Assert.IsEmpty(late.Guest.LineMarks);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void LongStingJumpsOnceAtThreePointNineAndExpiresOnTime(bool defeatAgain)
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey));
            int mob = Dummy(166), blocked = Dummy(168), next = Dummy(162), farther = Dummy(161.99f);
            Wall(167);
            StingAt(pc, mob);
            double until = pc.Guest.LineMarks.Single().Until;
            host.Tick(now = until - 0.1);
            host.MobBeaten(mob, Array.Empty<int>(), host.Rolls, host.Luck);
            LineMark jumped = pc.Guest.LineMarks.Single();
            Assert.AreEqual((HitTarget.Mob(next), true, until), (jumped.Target, jumped.Passed, jumped.Until));
            if (defeatAgain)
                host.MobBeaten(next, Array.Empty<int>(), host.Rolls, host.Luck);
            else
                host.Tick(now = until);
            Assert.IsEmpty(pc.Guest.LineMarks);
            Assert.IsTrue(Mobs.Has(blocked) && Mobs.Has(farther));
        }

        [Test]
        public void LongStingAndAnOrderDisplaceEachOtherWithoutRestoringTheOldOrder()
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey, ItemKind.WalkingKettle));
            Helper kettle = CallKettle(pc);
            int far = Dummy(166);
            StingAt(pc, far);
            int near = Dummy(161);
            Fight(0.1);
            Assert.AreEqual(far, kettle.Target);
            Blow baton = Swing(pc, ItemKind.WalkingKettle);
            pc.Guest.Order(baton.Use, OnGround(159), pc.Body);
            Fight(0.5);
            Assert.AreEqual((Spot?)OnGround(159), kettle.SentTo);
            Assert.AreEqual(23, host.Weapons.HelperHit(9, far, 20, now).Damage);
            StingAt(pc, far);
            Assert.IsNull(kettle.SentTo);
            PlayUntil(() => kettle.Target == far, 1.5);
            Fight(4.5);
            Assert.IsNull(kettle.SentTo);
            Assert.IsEmpty(pc.Guest.LineMarks);
            Assert.AreEqual(20, host.Weapons.HelperHit(9, far, 20, now).Damage);
            Assert.IsTrue(Mobs.Has(near));
        }

        [Test]
        public void LongStingADeadLastContactCannotTakeTheEarlierSurvivorsMark()
        {
            Pc reed = JoinedHere(9, 160.5f, Armed(StingKey));
            int high = Dummy(165.5f, up: 2.4f), low = Dummy(166, 1);
            StingAt(reed, low, high);
            Assert.IsFalse(Mobs.Has(low));
            Assert.AreEqual(HitTarget.Mob(high), reed.Guest.LineMarks.Single().Target);
            host.MobTakenAway(high);
            Assert.IsEmpty(reed.Guest.LineMarks);
        }

        [Test]
        public void LongStingOnABossAlsoRaisesTheOwnersWalkingHelperHit()
        {
            Pc reed = JoinedHere(9, 160.5f, Armed(StingKey, ItemKind.WalkingKettle));
            HushFights();
            int hurt = 0;
            host.BossStruck = (target, owner, damage) => { hurt += damage; return damage; };
            host.SeeBoss(Hush.Number, new Body(166, Ground + 1, 2, 2), null);
            Blow use = Swing(reed, StingKey);
            host.Tick(now = use.Time + 0.1);
            Hit(reed, use, HitTarget.Boss(Hush.Number));
            Assert.AreEqual(HitTarget.Boss(Hush.Number), reed.Guest.LineMarks.Single().Target);
            Assert.AreEqual(15, hurt);
            Swing(reed, ItemKind.WalkingKettle);
            PlayUntil(() => hurt > 15, 2);
            Assert.AreEqual(25, hurt);
        }

        [Test]
        public void LongStingMakesTheFistPreferTheMarkedSideWithinReach()
        {
            var boxes = new GrumpyBoxes();
            Assert.IsTrue(boxes.Stand(truth, 9, OnGround(160), objects, now));
            var targets = new[] { (1, new Body(159, Ground + 0.5f, 1, 1)), (2, new Body(163, Ground + 0.5f, 1, 1)) };
            GrumpyBox box = boxes.Of(9);
            Assert.AreEqual(1, box.Strikes(truth, Array.Empty<Body>(), targets).Mobs.Single());
            Assert.AreEqual(2, box.Strikes(truth, Array.Empty<Body>(), targets, 2).Mobs.Single());
        }

        [Test]
        public void LongStingTransferCannotCancelANewerOrderOrOutliveItsFourSeconds()
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey, ItemKind.WalkingKettle));
            Helper kettle = CallKettle(pc);
            int old = Dummy(166), next = Dummy(164);
            StingAt(pc, old);
            Fight(0.1);
            Blow baton = Swing(pc, ItemKind.WalkingKettle);
            pc.Guest.Order(baton.Use, OnGround(159), pc.Body);
            host.MobBeaten(old, Array.Empty<int>(), host.Rolls, host.Luck);
            Assert.AreEqual(HitTarget.Mob(next), pc.Guest.LineMarks.Single().Target);
            Assert.AreEqual((Spot?)OnGround(159), kettle.SentTo);
            Assert.IsNull(host.Weapons.Stings.Enemy(9));
            Fight(4.1);
            Assert.AreEqual((Spot?)OnGround(159), kettle.SentTo);
        }

        [Test]
        public void LongStingCannotJumpToAMobJustOverFourAway()
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey));
            int old = Dummy(166);
            Dummy(161.99f);
            StingAt(pc, old);
            Assert.AreEqual(1, pc.Guest.LineMarks.Count);
            host.MobBeaten(old, Array.Empty<int>(), host.Rolls, host.Luck);
            Assert.IsEmpty(pc.Guest.LineMarks);
        }

        [Test]
        public void LongStingTipIncludesExactlyFiveAndPrefersTheLastDistanceOnTheLastRay()
        {
            var line = new LongSting(Sting());
            Body Dot(float distance) => new Body(160 + distance, Ground + 10, 0.02f, 0.01f);
            line.Step(truth, objects, new[] { (HitTarget.Mob(1), 1, Dot(4.99f)), (HitTarget.Mob(2), 2, Dot(5.8f)),
                (HitTarget.Mob(3), 3, Dot(4.98f)) }, 11);
            CollectionAssert.AreEqual(new[] { HitTarget.Mob(2), HitTarget.Mob(1) }, line.Tips);
        }

        [Test]
        public void LongStingCannotReplaceAPlayersNewerInstructionWhenTheOtherTargetFalls()
        {
            var marks = new LineMarks();
            marks.Put(1, StingKey, HitTarget.Mob(1), 15, 0);
            marks.Put(1, ItemKind.GrumpyBox, HitTarget.Mob(2), 10, 1);
            Assert.AreEqual(2, marks.Enemy(1));
            Assert.AreEqual(23, marks.Raised(1, 1, 20, 1));
            Assert.AreEqual(22, marks.Raised(1, 2, 20, 1));
        }

        [TestCase(ItemKind.GrumpyBox, 44)]
        [TestCase(ItemKind.LittleUncle, 14)]
        [TestCase(ItemKind.SleepyBells, 6)]
        public void LongStingRaisesEveryKindOfHelperHitOnce(ItemKind weapon, int expected)
        {
            Pc reed = Joined(1, character: Armed(weapon, StingKey));
            if (weapon == ItemKind.GrumpyBox)
                PutBox(reed, OnGround(162));
            else if (weapon == ItemKind.LittleUncle)
                Pour(reed, UnclesPlace);
            else
                CallBells(reed);
            int mob = Dummy(weapon == ItemKind.SleepyBells ? 160.5f : 164);
            host.Weapons.Stings.Put(1, StingKey, HitTarget.Mob(mob), 15, now);
            PlayUntil(() => Mobs[mob].Health < 60000, 3);
            Assert.AreEqual(expected, 60000 - Mobs[mob].Health);
        }

        [Test]
        public void LongStingRejectsAnUnknownMarkWithoutLosingTheRealOne()
        {
            Pc reed = Joined(1, character: Armed(StingKey));
            int id = Dummy(166);
            host.Weapons.Stings.Put(1, StingKey, HitTarget.Mob(id), 15, now);
            Fight(0.4);
            LineMark real = reed.Guest.LineMarks.Single();
            byte[] bytes = reed.ToGuest.Sent.Last(packet => packet[0] == 157);
            byte[] wrong = (byte[])bytes.Clone();
            wrong[6] = (byte)ItemKind.Bone;
            reed.Guest.Hear(wrong);
            Assert.AreEqual(real, reed.Guest.LineMarks.Single());
            reed.Guest.Hear(bytes.Take(bytes.Length - 1).ToArray());
            Assert.AreEqual(real, reed.Guest.LineMarks.Single());
        }
    }
}
