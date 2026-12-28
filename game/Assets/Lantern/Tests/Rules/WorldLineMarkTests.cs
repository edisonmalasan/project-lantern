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
            // Five hits made it boil, and then it whistles for 8 seconds.
            PlayUntil(() => kettle.Target == near, 10);
            Assert.AreEqual(near, kettle.Target);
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
            CollectionAssert.AreEqual(new[] { 2, 1 }, line.Tips);
        }

        [Test]
        public void LongStingTakesTheFarthestOfTwoPartsOnOneRay()
        {
            var line = new LongSting(Sting());
            Body Dot(float distance) => new Body(160 + distance, Ground + 10, 0.02f, 0.01f);
            line.Step(truth, objects, new[] { (HitTarget.Boss(1), -2, Dot(5.2f)), (HitTarget.BossPart(1), -2, Dot(5.9f)),
                (HitTarget.Mob(2), 2, Dot(5.5f)) }, 11);
            CollectionAssert.AreEqual(new[] { -2, 2 }, line.Tips);
        }

        [Test]
        public void LongStingThatJumpedStaysThereWhenAnEarlierHitIsConfirmedLate()
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey));
            int high = Dummy(165.5f, up: 2.4f), low = Dummy(166), next = Dummy(166.5f);
            Blow use = StingAt(pc, low);
            host.MobBeaten(low, Array.Empty<int>(), host.Rolls, host.Luck);
            LineMark jumped = pc.Guest.LineMarks.Single();
            Assert.AreEqual((HitTarget.Mob(next), true), (jumped.Target, jumped.Passed));
            Hit(pc, use, HitTarget.Mob(high));
            Assert.Less(Mobs[high].Health, 60000);
            Assert.AreEqual(jumped, pc.Guest.LineMarks.Single());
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
        public void LongStingRejectsDamagedNewsOfMarksWithoutLosingTheRealOne()
        {
            Pc reed = Joined(1, character: Armed(StingKey));
            int id = Dummy(166);
            host.Weapons.Stings.Put(1, StingKey, HitTarget.Mob(id), 15, now);
            Fight(0.4);
            LineMark real = reed.Guest.LineMarks.Single();
            byte[] sent = reed.ToGuest.Sent.Last(packet => packet[0] == 157);
            // How many, owner, Line, on what, its number and part, percent, since when, and whether it has jumped.
            Assert.AreEqual(2 + 4 + 2 + 1 + 4 + 1 + 1 + 8 + 1, sent.Length);
            for (int length = 1; length <= sent.Length + 1; length++)
                if (length != sent.Length)
                    Refuses(sent.Concat(new byte[1]).Take(length).ToArray(), $"{length} bytes");
            foreach ((int at, byte[] wrong) in new[]
            {
                (6, BitConverter.GetBytes((ushort)ItemKind.ButtonMice)), (8, new byte[] { 0 }), (8, new byte[] { 99 }), (13, new byte[] { 1 }),
                (14, new byte[] { 16 }), (15, BitConverter.GetBytes(double.NaN)), (23, new byte[] { 2 })
            })
            {
                var message = (byte[])sent.Clone();
                Array.Copy(wrong, 0, message, at, wrong.Length);
                Refuses(message, $"byte {at}");
            }
            // One Line of one player in two places.
            Refuses(new byte[] { 157, 2 }.Concat(sent.Skip(2)).Concat(sent.Skip(2)).ToArray(), "twice");
            // Without a part: a Snare, a ball, and a boss that a sting jumped to.
            Refuses(On(HitOn.Snare, 0), "a Snare");
            Refuses(On(HitOn.Roller, 0), "a ball");
            Refuses(On(HitOn.Boss, 1), "jumped to a boss");
            reed.Guest.Hear(On(HitOn.Boss, 0));
            Assert.AreEqual(HitOn.Boss, reed.Guest.LineMarks.Single().Target.On);

            byte[] On(HitOn what, byte passed) => sent.Take(8).Append((byte)what).Concat(sent.Skip(9).Take(4)).Concat(sent.Skip(14).Take(9))
                .Append(passed).ToArray();

            void Refuses(byte[] message, string why)
            {
                reed.Guest.Hear(message);
                Assert.AreEqual(real, reed.Guest.LineMarks.Single(), why);
            }
        }

        private int MummyByAPot(int health)
        {
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(168, Ground)));
            return Mummy(166.2f, health);
        }

        [TestCase("nothing", 1)]
        [TestCase("fall", 0)]
        [TestCase("break off", 0)]
        [TestCase("taken away", 0)]
        public void LongStingMarksOnlyWhenItsSweepEndsAndBothAreStillThere(string what, int marks)
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey));
            int mob = Dummy(166);
            Blow use = Swing(pc, StingKey);
            host.Tick(now = use.Time + 0.08);
            Hit(pc, use, HitTarget.Mob(mob));
            Assert.AreEqual(59985, Mobs[mob].Health);
            Assert.IsEmpty(pc.Guest.LineMarks);
            if (what == "fall")
                host.Hurt(9, 200, HurtFrom.Boss);
            else if (what == "break off")
                pc.Guest.BreakOff(use.Use, pc.Body);
            else if (what == "taken away")
                host.MobTakenAway(mob);
            host.Tick(now = use.Time + 0.1);
            Assert.AreEqual(marks, pc.Guest.LineMarks.Count);
            Fight(0.5);
            Assert.AreEqual(marks, pc.Guest.LineMarks.Count);
        }

        [TestCase(0.08)]
        [TestCase(0.1)]
        public void LongStingLeavesNothingInTheWoundPot(double hits)
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey));
            int mob = MummyByAPot(10), haft = Dummy(163);
            Blow use = Swing(pc, StingKey);
            host.Tick(now = use.Time + hits);
            Hit(pc, use, HitTarget.Mob(mob));
            Assert.AreEqual(MobAct.WoundPot, Mobs[mob].Act);
            host.Tick(now = use.Time + 0.1);
            // Late news of the same sweep must not find it either.
            Hit(pc, use, HitTarget.Mob(haft));
            Assert.Less(Mobs[haft].Health, 60000);
            Assert.IsEmpty(pc.Guest.LineMarks);
        }

        [Test]
        public void LongStingDoesNotJumpFromAMobThatWindsUpOrSplits()
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey));
            int mummy = MummyByAPot(40), camel = Mobs.Add(new MobState(MobKind.PantomimeCamel, 166, Ground + 0.95f, false).With(50));
            Dummy(165);
            host.Weapons.Stings.Put(9, StingKey, HitTarget.Mob(mummy), 15, now);
            Assert.AreEqual(1, pc.Guest.LineMarks.Count);
            host.MobBeaten(mummy, Array.Empty<int>(), host.Rolls, host.Luck);
            Assert.AreEqual(MobAct.WoundPot, Mobs[mummy].Act);
            Assert.IsEmpty(pc.Guest.LineMarks);
            host.Weapons.Stings.Put(9, StingKey, HitTarget.Mob(camel), 15, now);
            StingAt(pc, camel);
            Assert.AreEqual(2, Mobs.Ids.Count(id => Mobs[id].Kind == MobKind.PantomimeCamel), "it is two now");
            Assert.IsEmpty(pc.Guest.LineMarks);
        }

        [TestCase(BossPhase.Beaten, 1)]
        [TestCase(BossPhase.Lost, 0)]
        public void LongStingJumpsFromABeatenBossButNotFromOneWhoWon(BossPhase end, int marks)
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey));
            HushFights();
            host.SeeBoss(Hush.Number, new Body(166, Ground + 1, 2, 2), null);
            int mob = Dummy(163);
            host.Weapons.Stings.Put(9, StingKey, HitTarget.Boss(Hush.Number), 15, now);
            host.SetBoss(Now.In(end, now));
            Assert.AreEqual(marks, pc.Guest.LineMarks.Count);
            Assert.IsTrue(pc.Guest.LineMarks.All(m => m.Passed && m.Target.Equals(HitTarget.Mob(mob))));
        }

        [Test]
        public void LongStingOnTheOnePartOfABossMarksTheBoss()
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey));
            HushFights();
            host.SeeBoss(Hush.Number, null, new Body(166, Ground + 1, 1, 1));
            Blow use = Swing(pc, StingKey);
            host.Tick(now = use.Time + 0.1);
            Hit(pc, use, HitTarget.BossPart(Hush.Number));
            Assert.AreEqual(HitTarget.Boss(Hush.Number), pc.Guest.LineMarks.Single().Target);
        }

        [Test]
        public void LongStingInABulgeMarksTheBodyItIsInUntilThatBodyGoes()
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey));
            HeFights();
            SetParts(Part(2), Part(4, 0, kind: 2));
            host.SeeBossPart(Uncle.Number, 4, new Body(166, Ground + 1, 1, 1), 2);
            // The blow bursts it.
            host.BossStruck = (target, player, damage) =>
            {
                SetParts(Part(2));
                return damage;
            };
            Blow use = Swing(pc, StingKey);
            host.Tick(now = use.Time + 0.1);
            Hit(pc, use, OnPart(4));
            Assert.AreEqual(OnPart(2), pc.Guest.LineMarks.Single().Target);
            SetParts(Part(2), Part(5, 0, kind: 2));
            host.SeeBossPart(Uncle.Number, 5, new Body(166, Ground + 1, 1, 1), 2);
            SetParts(Part(2));
            Assert.AreEqual(OnPart(2), pc.Guest.LineMarks.Single().Target, "another bulge went");
            Dummy(163);
            SetParts();
            Assert.IsEmpty(pc.Guest.LineMarks);
        }

        [Test]
        public void LongStingCannotMarkAPartThatTheBlowTookAway()
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey));
            HeFights();
            SetParts(Part(2));
            host.SeeBossPart(Uncle.Number, 2, new Body(166, Ground + 1, 1, 1));
            host.BossStruck = (target, player, damage) =>
            {
                SetParts();
                return damage;
            };
            Blow use = Swing(pc, StingKey);
            host.Tick(now = use.Time + 0.1);
            Hit(pc, use, OnPart(2));
            Assert.IsEmpty(pc.Guest.LineMarks);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void LongStingJumpsToNobodyWhoIsHiddenOrAPartOfTheLand(bool land)
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey));
            int old = Dummy(166);
            if (land)
                Mobs.Add(new MobState(MobKind.FourHump, 166, Ground + 1.75f, true));
            else
                Mobs.Add(new MobState(MobKind.Trundler, 165, Ground + 0.6f, true).Doing(MobAct.Hidden, now));
            host.Weapons.Stings.Put(9, StingKey, HitTarget.Mob(old), 15, now);
            host.MobBeaten(old, Array.Empty<int>(), host.Rolls, host.Luck);
            Assert.IsEmpty(pc.Guest.LineMarks);
            Assert.IsNull(host.Weapons.Stings.Enemy(9));
        }

        [Test]
        public void LongStingJumpsToTheLowerNumberOfTwoAsNear()
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey));
            int old = Dummy(166), lower = Dummy(168), higher = Dummy(164);
            Assert.Less(lower, higher);
            host.Weapons.Stings.Put(9, StingKey, HitTarget.Mob(old), 15, now);
            host.MobBeaten(old, Array.Empty<int>(), host.Rolls, host.Luck);
            Assert.AreEqual(HitTarget.Mob(lower), pc.Guest.LineMarks.Single().Target);
        }

        [Test]
        public void LongStingSendsTheHelpersAfterItsJumpAndAlsoOneCalledLater()
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey, ItemKind.WalkingKettle));
            int near = Dummy(162), old = Dummy(166), next = Dummy(168);
            StingAt(pc, old);
            Fight(0.1);
            Helper kettle = CallKettle(pc);
            Assert.AreEqual(old, kettle.Target);
            host.MobTakenAway(near);
            near = Dummy(161);
            host.MobBeaten(old, Array.Empty<int>(), host.Rolls, host.Luck);
            Assert.AreEqual(next, host.Weapons.Stings.Enemy(9));
            PlayUntil(() => kettle.Target == next, 1.5);
            Assert.AreEqual(next, kettle.Target);
            Assert.IsTrue(Mobs.Has(near));
        }

        [Test]
        public void LongStingNewsThatComesLateCannotUndoAnOrderOrANewerSting()
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(StingKey, ItemKind.WalkingKettle));
            Helper kettle = CallKettle(pc);
            int far = Dummy(166);
            Blow sting = Swing(pc, StingKey);
            Fight(0.2);
            Blow baton = Swing(pc, ItemKind.WalkingKettle);
            pc.Guest.Order(baton.Use, OnGround(159), pc.Body);
            Assert.AreEqual((Spot?)OnGround(159), kettle.SentTo);
            pc.Guest.Hit(new WeaponHit(9, sting.Use, HitTarget.Mob(far), sting.Time + 0.1), now, pc.Body);
            Assert.AreEqual(sting.Time + 0.1, pc.Guest.LineMarks.Single().Since, 0.00001);
            Assert.AreEqual((Spot?)OnGround(159), kettle.SentTo);

            LineMarks marks = host.Weapons.Stings;
            marks.Put(9, StingKey, HitTarget.Mob(1), 15, now);
            marks.Put(9, StingKey, HitTarget.Mob(2), 15, now - 0.1);
            Assert.AreEqual(1, marks.All.Single().Target.Number);
        }

        [Test]
        public void LongStingRaisesEachHitOfItsOwnersHelperAndNoneOfAFriendsWhileItLasts()
        {
            Pc reed = Joined(1, character: Armed(StingKey, ItemKind.WalkingKettle)), wick = Joined(2, character: Armed(ItemKind.WalkingKettle));
            CallKettle(reed);
            CallKettle(wick);
            int mob = Dummy(166);
            var hits = new System.Collections.Generic.List<(int Player, int Damage, double At)>();
            host.MobStruck += (struck, player, damage) => hits.Add((player, damage, now));
            Blow use = Swing(reed, StingKey);
            Fight(0.08);
            Hit(reed, use, HitTarget.Mob(mob));
            Fight(0.6);
            LineMark mark = host.Weapons.Stings.All.Single();
            foreach (Pc pc in new[] { reed, wick })
                Assert.AreEqual(mark, pc.Guest.LineMarks.Single());
            Fight(6);
            const int plain = 9, raised = 10;
            int[] during = hits.Where(h => h.Player == 1 && h.Damage != 15 && h.At > mark.Since && h.At < mark.Until).Select(h => h.Damage).ToArray();
            Assert.GreaterOrEqual(during.Length, 2);
            Assert.IsTrue(during.All(d => d == raised), string.Join(" ", during));
            Assert.IsTrue(hits.Where(h => h.Player == 1 && h.At >= mark.Until).All(h => h.Damage == plain));
            int[] friends = hits.Where(h => h.Player == 2).Select(h => h.Damage).ToArray();
            Assert.GreaterOrEqual(friends.Length, 2);
            Assert.IsTrue(friends.All(d => d == plain), string.Join(" ", friends));
            foreach (Pc pc in new[] { reed, wick })
            {
                Assert.IsEmpty(pc.Guest.LineMarks);
                Assert.AreEqual(Mobs[mob].Health, pc.Guest.Mobs[mob].Health);
            }
        }

        [Test]
        public void LongStingTurnsTheFistOfABoxThatStands()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.GrumpyBox, StingKey));
            PutBox(reed, OnGround(162));
            int near = Dummy(161), marked = Dummy(164.2f);
            host.Weapons.Stings.Put(1, StingKey, HitTarget.Mob(marked), 15, now);
            PlayUntil(() => Mobs[near].Health + Mobs[marked].Health < 120000, 3);
            Assert.AreEqual((60000, 60000 - 44), (Mobs[near].Health, Mobs[marked].Health));
        }

        [Test]
        public void LongStingDirectsAnUncleWhoIsPouredLaterUntilItEnds()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.LittleUncle, StingKey));
            int near = Dummy(161.4f), marked = Dummy(164);
            host.Weapons.Stings.Put(1, StingKey, HitTarget.Mob(marked), 15, now);
            Pour(reed, UnclesPlace);
            PlayUntil(() => Mobs[near].Health + Mobs[marked].Health < 120000, 3);
            Assert.AreEqual((60000, 60000 - 14), (Mobs[near].Health, Mobs[marked].Health));
            PlayUntil(() => host.Weapons.Stings.All.Count == 0, 4.5);
            Fight(0.2);
            int before = Mobs[marked].Health;
            PlayUntil(() => Mobs[near].Health < 60000, 3);
            Assert.AreEqual((60000 - 12, before), (Mobs[near].Health, Mobs[marked].Health));
        }

        [Test]
        public void LongStingDirectsTheBellsUntilItEnds()
        {
            SleepyBells bells = host.Weapons.Helpers.CallBells(77);
            var enemies = new[] { (1, new Body(160.2f, Ground + 0.6f, 0.2f, 0.2f)), (2, new Body(160.9f, Ground + 0.6f, 0.2f, 0.2f)) };
            host.Weapons.Stings.Put(77, StingKey, HitTarget.Mob(2), 15, now);
            Assert.AreEqual(2, FirstHit());
            host.Tick(now += 4);
            Assert.IsEmpty(host.Weapons.Stings.All);
            Assert.AreEqual(1, FirstHit());

            int FirstHit()
            {
                for (int i = 0; i < 250; i++)
                {
                    now += 0.02;
                    var hits = bells.Step(truth, new Body(160.5f, Ground + 0.4f, 0.8f, 0.8f), true, enemies, now, 0.02);
                    if (hits.Count > 0)
                        return hits[0].Enemy;
                }
                return 0;
            }
        }
    }
}
