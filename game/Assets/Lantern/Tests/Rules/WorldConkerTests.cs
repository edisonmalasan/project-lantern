using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [Test]
        public void TheConkerTurnsOnTheSameUseUntilRelease()
        {
            Weapon weapon = Weapon.Find(ItemKind.Conker);
            Assert.IsNotNull(weapon);
            Assert.AreEqual(WeaponClass.Steel, weapon.Class);
            var hand = new Hand(weapon);
            hand.Press(0);
            Assert.IsEmpty(hand.Advance(0.099));
            var turns = hand.Advance(1.11);
            CollectionAssert.AreEqual(new[] { 0.1, 0.6, 1.1 }, turns.Select(one => one.At));
            Assert.IsTrue(turns.All(one => one.Kind == HandEventKind.Blow && one.Use == 1));
            Assert.AreEqual(1, hand.Release(1.2).Single().Use);
            Assert.IsEmpty(hand.Advance(2.19));
            Assert.AreEqual(HandEventKind.Ready, hand.Advance(2.2).Single().Kind);
        }

        [Test]
        public void AConkerTapThrowsAtOnceButSwitchingCancels()
        {
            var hand = new Hand(Weapon.Conker);
            hand.Press(0);
            Assert.AreEqual(HandEventKind.Cast, hand.Release(0.02).Single().Kind);
            Assert.IsEmpty(hand.Advance(1));
            Assert.AreEqual(HandEventKind.Ready, hand.Wound(1, 1).Single().Kind);
            hand.Press(2);
            hand.Advance(2.2);
            Assert.AreEqual(HandEventKind.BrokenOff, hand.Break(2.3).Single().Kind);
            Assert.IsEmpty(hand.Release(2.31));
            Assert.AreEqual(HandEventKind.Ready, hand.Advance(3).Single().Kind);
            hand.Press(4);
            hand.Release(4.01);
            hand.Press(4.9);
            hand.Release(4.95);
            Assert.AreEqual(HandEventKind.Cast, hand.Advance(5.02).Last().Kind);
        }

        private Blow Nut(Pc pc, int use, float dx = 1, float dy = 0, double? at = null) =>
            new Blow(pc.Player, use, ItemKind.Conker, ItemKind.Conker, pc.Body.X, pc.Body.Y, dx, dy, at ?? now, 1);

        [Test]
        public void TheHostChecksEachConkerTurnAndPaysOnceEvenAfterRelease([Values] bool local)
        {
            Pc reed = local ? JoinedHere(9, 150, Armed(ItemKind.Conker)) : Joined(9, 150, Armed(ItemKind.Conker));
            Pc friend = Joined(2, 156);
            int mob = Dummy(152.5f), behind = Dummy(147.5f);
            Fight(0.3);
            var answers = AnswersOf(reed);
            Blow nut = Swing(reed, ItemKind.Conker);
            Hit(reed, nut, HitTarget.Mob(mob));
            Hit(reed, nut, HitTarget.Mob(mob));
            Hit(reed, nut, HitTarget.Mob(behind));
            Fight(0.5);
            Assert.AreEqual(nut.Use, friend.Guest.Conkers[9].Blow.Use);
            reed.Guest.Use(Nut(reed, nut.Use, at: nut.Time + 0.5), reed.Body);
            reed.Guest.Hit(new WeaponHit(9, nut.Use, HitTarget.Mob(mob), nut.Time + 0.5), now, reed.Body);
            Fight(0.2);
            reed.Guest.CastConker(Nut(reed, nut.Use), reed.Body);
            Fight(0.17);
            Hit(reed, nut, HitTarget.Mob(mob));
            Fight(0.4);
            CollectionAssert.AreEqual(new[] { 19, 0, 0, 19, 19 }, answers.Select(a => a.Answer.Damage), string.Join(", ", answers.Select(a => a.Answer.Refusal)));
            Assert.AreEqual(1, answers.Sum(a => a.Answer.Light));
            Assert.AreEqual(HitRefusal.AlreadyHit, answers[1].Answer.Refusal);
        }

        [Test]
        public void TheConkerSweepsClockwiseAndCannotReachThroughStone()
        {
            Pc reed = Joined(9, 150, Armed(ItemKind.Conker));
            var nut = Conker.Held(Nut(reed, 1, 0, 1));
            var right = new Body(152.5f, reed.Body.Y, 0.1f, 0.1f);
            Assert.AreEqual(152.5f, nut.PlaceAt(now + 0.125).X, 0.001);
            Assert.IsNotNull(nut.Meets(truth, objects, right, now, now + 0.25));
            Assert.IsNull(nut.Meets(truth, objects, right, now + 0.5, now + 1));
            Wall(151, Ground, Ground + 3);
            Assert.IsNull(nut.Meets(truth, objects, right, now, now + 0.25));
        }

        [Test]
        public void TheFirstConkerPostKeepsItForALateGuestAndLeavesTheHandFree()
        {
            Spot first = new Spot(152, Ground);
            objects.Put(new WorldObject(new Thing(ItemKind.LampPost, 2), first));
            Stands(ObjectKind.LampPost, 155);
            Pc reed = Joined(9, 150, Armed(ItemKind.Conker)), other = Joined(2, 149);
            reed.Body = new Body(150, Ground + 2.5f, 0.8f, 0.8f);
            host.See(9, reed.Body);
            Fight(0.25);
            reed.Guest.CastConker(Nut(reed, ++lastUse), reed.Body);
            Fight(0.6);
            Pc late = JoinedHere(4, 149, Armed());
            foreach (Pc pc in new[] { reed, other, late })
            {
                Conker nut = pc.Guest.Conkers[9];
                Assert.AreEqual(Above(first, 2), nut.Anchor);
                Assert.AreEqual(5, nut.Until - nut.At, 0.00001);
                Assert.AreEqual(late.Guest.Conkers[9].PlaceAt(now), nut.PlaceAt(now));
            }
            var refused = RefusedOf(reed);
            Swing(reed);
            Swing(reed, ItemKind.Conker);
            Fight(0.5);
            Assert.AreEqual(lastUse, refused.Single().Item2);
            var ground = new Spot(first.X, Ground - 1);
            truth[ground] = default;
            objects.LetGo(ground, loose);
            Fight(0.5);
            Assert.IsEmpty(other.Guest.Conkers);
        }

        [TestCase(ObjectKind.Tree)]
        [TestCase(ObjectKind.Fir)]
        [TestCase(ObjectKind.Palm)]
        public void AConkerNeedsOnlyItsOwnRowOfTrunk(ObjectKind kind)
        {
            Spot foot = Stands(kind, 152, 5);
            Pc reed = JoinedHere(9, 150, Armed(ItemKind.Conker));
            reed.Body = new Body(150, Ground + 1.5f, 0.8f, 0.8f);
            host.See(9, reed.Body);
            reed.Guest.CastConker(Nut(reed, ++lastUse), reed.Body);
            Fight(0.25);
            Assert.IsTrue(objects.UseUp(Above(foot, 2), kind));
            Fight(0.1);
            Assert.AreEqual(Above(foot, 1), reed.Guest.Conkers[9].Anchor);
            Assert.IsTrue(objects.UseUp(Above(foot, 1), kind));
            Fight(0.1);
            Assert.IsEmpty(reed.Guest.Conkers);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void AConkerOnAHookHasTenTurnsNoLightAndEndsOnAFall(bool fall)
        {
            Stands(ObjectKind.Hook, 160);
            Pc reed = JoinedHere(9, 160.5f, Armed(ItemKind.Conker));
            HushFights();
            host.SeeBoss(Hush.Number, new Body(163, Ground + 0.5f, 1, 1), null);
            int hits = 0;
            host.BossStruck = (target, player, damage) =>
            {
                Assert.AreEqual((9, 19), (player, damage));
                hits++;
                return damage;
            };
            int won = 0;
            host.LightWon += (player, light) => won += light;
            host.GiveLight(9, -3);
            reed.Guest.CastConker(Nut(reed, ++lastUse), reed.Body);
            Assert.AreEqual(new Spot(160, Ground), reed.Guest.Conkers[9].Anchor);
            Fight(0.45);
            if (fall)
                host.Hurt(9, 200, HurtFrom.Boss);
            Fight(5);
            Assert.AreEqual(fall ? 1 : 10, hits);
            Assert.IsEmpty(reed.Guest.Conkers);
            Assert.AreEqual(0, won);
            Assert.AreEqual(fall ? Vitals.HealCosts : 0, Life(9).Light);
        }

        [Test]
        public void AConkerThatMeetsStoneCannotWindAndStillLocksTheHand()
        {
            Wall(151);
            Stands(ObjectKind.Hook, 152);
            Pc reed = JoinedHere(9, 150, Armed(ItemKind.Conker));
            var refused = RefusedOf(reed);
            Blow cast = Nut(reed, ++lastUse);
            reed.Guest.CastConker(cast, reed.Body);
            Fight(0.25);
            Assert.IsEmpty(reed.Guest.Conkers);
            reed.Guest.BreakOff(cast.Use, reed.Body);
            Blow early = Swing(reed);
            Fight(0.8);
            Swing(reed);
            Assert.AreEqual(early.Use, refused.Single().Item2);
        }

        [Test]
        public void TheConkerSamplesSteelAgainAtEachTurnAndOnTheThrow()
        {
            ARoomToSwingIn();
            Pc reed = JoinedHere(9, 160.5f, Armed(ItemKind.Conker));
            int dummy = Dummy(163);
            Fight(0.25);
            var answers = AnswersOf(reed);
            Blow first = Swing(reed, ItemKind.Conker);
            Hit(reed, first, HitTarget.Mob(dummy));
            Fight(0.5);
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(OnLampPost, reed.Body));
            reed.Guest.Use(reed.Guest.OnThread(Nut(reed, first.Use, at: first.Time + 0.5), 22, 0), reed.Body);
            reed.Guest.Hit(new WeaponHit(9, first.Use, HitTarget.Mob(dummy), first.Time + 0.5), now, reed.Body);
            Fight(0.1);
            reed.Guest.LetGo(reed.Body);
            reed.Guest.CastConker(Nut(reed, first.Use), reed.Body);
            Fight(0.17);
            Hit(reed, first, HitTarget.Mob(dummy));
            Fight(0.25);
            CollectionAssert.AreEqual(new[] { 19, 29, 19 }, answers.Select(a => a.Answer.Damage), string.Join(", ", answers.Select(a => a.Answer.Refusal)));
        }

        [Test]
        public void TheConkerStringStartsAtTheHandAndStopsAtAShutDoor()
        {
            var door = new Spot(151, Ground);
            objects.Put(new WorldObject(ObjectKind.Door, door));
            Stands(ObjectKind.AppleTree, 154);
            Pc reed = JoinedHere(9, 150, Armed(ItemKind.Conker));
            Conker nut = Conker.Thrown(Nut(reed, 1));
            var blocked = nut.Flight(truth, objects);
            Assert.IsNull(blocked.Wound);
            Assert.AreEqual(0.75 / 14, blocked.Stops - now, 0.00001);
            Assert.AreEqual(Refusal.None, reed.Guest.UseDoor(door, true, reed.Body));
            var free = nut.Flight(truth, objects);
            Assert.AreEqual(new Spot(154, Ground), free.Wound.Anchor);
            Assert.AreEqual(4.5 - Math.Sqrt(0.25 * 0.25 - 0.1 * 0.1), (free.Stops - now) * 14, 0.0001);
            Assert.Less(free.Wound.PlaceAt(free.Stops).X, 154.5f);
        }

        [Test]
        public void AConkerHasOneFlightAndNoSecondHitOrHitAfterEight()
        {
            Pc reed = JoinedHere(9, 150, Armed(ItemKind.Conker));
            int near = Dummy(152.5f), far = Dummy(158.5f);
            var answers = AnswersOf(reed);
            Blow cast = Nut(reed, ++lastUse);
            Conker nut = Conker.Thrown(cast);
            Assert.AreEqual(8.0 / 14, nut.Until - nut.At, 0.00001);
            Assert.AreEqual(157f, nut.PlaceAt(nut.At + 0.5).X, 0.001);
            reed.Guest.CastConker(cast, reed.Body);
            Hit(reed, cast, HitTarget.Mob(near));
            Fight(0.18);
            Hit(reed, cast, HitTarget.Mob(near));
            Hit(reed, cast, HitTarget.Mob(near));
            Fight(0.4);
            reed.Guest.Hit(new WeaponHit(9, cast.Use, HitTarget.Mob(far), nut.Until), now, reed.Body);
            CollectionAssert.AreEqual(new[] { 0, 19, 0, 0 }, answers.Select(a => a.Answer.Damage));
        }

        [Test]
        public void SwitchingCancelsAHeldConkerAndLeavingClearsEvenAWoundOne()
        {
            Stands(ObjectKind.Hook, 152);
            Pc reed = Joined(9, 150, Armed(ItemKind.Conker)), friend = Joined(1, 151);
            Swing(reed, ItemKind.Conker);
            Fight(0.4);
            Assert.IsTrue(friend.Guest.Conkers.ContainsKey(9));
            Swing(reed);
            Fight(0.4);
            Assert.IsEmpty(friend.Guest.Conkers);
            reed.Guest.CastConker(Nut(reed, ++lastUse), reed.Body);
            Fight(0.5);
            Assert.IsNotNull(friend.Guest.Conkers[9].Anchor);
            Leave(reed);
            Fight(0.5);
            Assert.IsEmpty(friend.Guest.Conkers);
        }

        [Test]
        public void AConkerCannotRestartATurnEarlyOrChangeAimUntilTheThrow()
        {
            Pc reed = JoinedHere(9, 150, Armed(ItemKind.Conker));
            int left = Dummy(147.5f);
            var refused = RefusedOf(reed);
            var answers = AnswersOf(reed);
            Blow first = Swing(reed, ItemKind.Conker);
            Fight(0.1);
            reed.Guest.Use(Nut(reed, first.Use, -1), reed.Body);
            Assert.AreEqual(HitRefusal.TooOften, refused.Single().Item3);
            Fight(0.4);
            reed.Guest.Use(Nut(reed, first.Use, -1, at: first.Time + 0.5), reed.Body);
            Assert.AreEqual(1, reed.Guest.Conkers[9].Blow.DirX);
            Fight(0.1);
            reed.Guest.CastConker(Nut(reed, first.Use, -1), reed.Body);
            Assert.AreEqual(-1, reed.Guest.Conkers[9].Blow.DirX);
            Fight(0.18);
            Hit(reed, first, HitTarget.Mob(left));
            Assert.AreEqual(19, answers.Single().Answer.Damage);
        }

        [Test]
        public void TheHostAlsoChecksCoverOnAHeldConker()
        {
            Wall(151);
            Pc reed = JoinedHere(9, 150, Armed(ItemKind.Conker));
            int mob = Dummy(152.5f);
            var answers = AnswersOf(reed);
            Blow first = Swing(reed, ItemKind.Conker);
            Hit(reed, first, HitTarget.Mob(mob));
            Assert.AreEqual(HitRefusal.TooFar, answers.Single().Answer.Refusal);
            Assert.AreEqual(60000, Mobs[mob].Health);
        }
    }
}
