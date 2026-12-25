using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The Snow Roller between the PCs (#64). How a ball goes is RollerBallTests' matter, and what taking along is WorldAlongTests'.
    public sealed partial class WorldMessagesTests
    {
        // The balls of a PC that tells its hits, and up to when it has looked for them.
        private readonly Dictionary<(int Use, int Mob), double> rolledInto = new Dictionary<(int, int), double>();

        private Pc RollerPc(int player, float x, bool isTheHosts) =>
            isTheHosts ? JoinedHere(player, x, Armed(ItemKind.SnowRoller)) : Joined(player, x, Armed(ItemKind.SnowRoller));

        // It begins on Snow, so that it rolls 24.
        private void SnowAt(int x) => truth[new Spot(x, Ground - 1)] = new Block(BlockKind.Snow);

        // As their PC does: it tells what its ball meets in the first run. Until now is over.
        private void RollsFor(Pc pc, Blow blow, double seconds, params int[] mobs)
        {
            RollerBall own = RollerBall.Thrown(pc.Guest.World, pc.Guest.Objects, blow);
            double looked = blow.Time;
            Fight(seconds, () =>
            {
                RollerBall ball = pc.Guest.Rollers.Values.FirstOrDefault(one => one.Use == blow.Use) ?? own;
                foreach (int mob in mobs)
                    if (ball.Run == 0 && !rolledInto.ContainsKey((blow.Use, mob)) && pc.Guest.Mobs.TryGetValue(mob, out MobState it)
                        && ball.Meets(it.Struck, looked, now) is double at)
                    {
                        rolledInto[(blow.Use, mob)] = at;
                        pc.Guest.Hit(new WeaponHit(pc.Player, blow.Use, HitTarget.Mob(mob), at), now, pc.Body);
                    }
                looked = now;
            });
        }

        private void AssertTheSameRollers(Pc pc)
        {
            CollectionAssert.AreEqual(host.Rollers.Select(one => (one.Number, one.Maker, one.Use, one.Run, one.Lies)),
                pc.Guest.Rollers.Values.OrderBy(one => one.Number).Select(one => (one.Number, one.Maker, one.Use, one.Run, one.Lies)), $"player {pc.Player}: the balls");
            foreach (RollerBall ball in host.Rollers)
            {
                RollerBall seen = pc.Guest.Rollers[ball.Number];
                CollectionAssert.AreEqual(ball.Riders, seen.Riders);
                for (double at = ball.At; at < ball.Until; at += 0.1)
                    Assert.AreEqual((ball.PlaceAt(at), ball.WideAt(at), ball.DamageAt(at), ball.IsFullAt(at)), (seen.PlaceAt(at), seen.WideAt(at), seen.DamageAt(at), seen.IsFullAt(at)));
            }
        }

        // A hit on a ball that lies there.
        private void Knocks(Pc pc, int ball, ItemKind weapon = ItemKind.StrayHand, float dirX = 1)
        {
            Hit(pc, Swing(pc, weapon, dirX: dirX), HitTarget.Roller(ball));
            pc.Guest.SendHits(now, pc.Body);
        }

        [Test]
        public void EverybodySeesTheSameBallAndItsPlayersPcTellsWhomItHits([Values] bool isTheHosts)
        {
            // A step down on its way.
            Wall(150, Ground, Ground);
            Pc reed = RollerPc(9, 150.5f, isTheHosts), friend = Joined(2, 158.5f);
            reed.Body = new Body(150.5f, Ground + 1.4f, 0.8f, 0.8f);
            host.See(9, reed.Body);
            // Its left side is 13.5 from the start, and the other stands behind.
            int before = Dummy(164.8f), behind = Dummy(148);
            Fight(0.5);
            host.GiveLight(9, -3);
            var answers = AnswersOf(reed);
            var along = new List<int>();
            host.MobTaken += along.Add;
            Blow blow = Swing(reed, ItemKind.SnowRoller);
            RollsFor(reed, blow, 1, before, behind);
            RollerBall ball = host.Rollers.Single();
            Assert.AreEqual((9, blow.Use, 0, 8f, 16.0, Ground + 1), (ball.Maker, ball.Use, ball.Run, ball.Speed, ball.Far, ball.Row));
            AssertTheSameRollers(friend);
            AssertTheSameRollers(reed);
            RollsFor(reed, blow, 1.5, before, behind);
            // It has grown six times by then.
            Assert.AreEqual(HitRefusal.None, answers.Single().Answer.Refusal);
            Assert.AreEqual((60_000 - 26, 60_000), (Mobs[before].Health, Mobs[behind].Health));
            Assert.AreEqual(1, Life(9).Light);
            Assert.IsEmpty(along, "it is not full yet");
            AssertTheSameMobs(friend);
            Fight(5.2);
            Assert.IsEmpty(host.Rollers);
            Assert.AreEqual((0, 0), (friend.Guest.Rollers.Count, reed.Guest.Rollers.Count));
        }

        [Test]
        public void TheHostLooksWhetherItCanHaveHit()
        {
            Pc reed = RollerPc(1, 160.5f, false);
            int near = Dummy(163), far = Dummy(174), first = Dummy(162);
            Fight(0.5);
            host.GiveLight(1, -3);
            var answers = AnswersOf(reed);
            Blow blow = Swing(reed, ItemKind.SnowRoller);
            double sent = now;
            Fight(0.4);
            void Says(int mob, double at) => TellsOf(reed, blow, mob, at);
            Says(near, sent + 0.2);
            Says(near, sent + 0.2);
            Says(far, sent + 0.3);
            // Before it left: then it counts as just then.
            Says(first, sent - 0.2);
            Fight(3);
            Says(far, sent + 1.7);
            // The run lasted 2 s.
            Says(far, now);
            Fight(0.5);
            CollectionAssert.AreEqual(new[] { HitRefusal.None, HitRefusal.AlreadyHit, HitRefusal.TooFar, HitRefusal.None, HitRefusal.TooLate, HitRefusal.TooLate }, Whys(answers));
            Assert.AreEqual((60_000 - 14, 60_000 - 14, 60_000), (Mobs[near].Health, Mobs[first].Health, Mobs[far].Health));
            Assert.AreEqual(1, Life(1).Light, "once for a use");
        }

        private void TellsOf(Pc pc, Blow blow, int mob, double at) =>
            pc.Guest.Hit(new WeaponHit(pc.Player, blow.Use, HitTarget.Mob(mob), at), now, pc.Body);

        [Test]
        public void AFullOneTakesWhomItHitsAlongUntilItLies([Values] bool isTheHosts)
        {
            SnowAt(160);
            Pc reed = RollerPc(9, 160.5f, isTheHosts), friend = Joined(2, 158.5f);
            var let = new List<double>();
            host.MobLetGo += mob => let.Add(now);
            // It is full after 16, and there after 17.5.
            int mob = Dummy(179.55f);
            Fight(0.5);
            Blow blow = Swing(reed, ItemKind.SnowRoller);
            RollsFor(reed, blow, 2.6, mob);
            Assert.AreEqual((MobAct.Along, 60_000 - 30), (Mobs[mob].Act, Mobs[mob].Health));
            RollerBall ball = host.Rollers.Single();
            Assert.AreEqual(new Taker(TakerKind.Ball, 9, ball.Number), host.TakerOf(mob).Value);
            Assert.AreEqual(ball.RiderAt(Mobs[mob].Line, now), (Mobs[mob].X, Mobs[mob].Y));
            CollectionAssert.AreEqual(new[] { mob }, friend.Guest.Rollers.Values.Single().Riders);
            Fight(0.9);
            Assert.AreEqual(ball.Lies, let.Single(), 0.03);
            Assert.AreEqual(184.5f + 0.75f + 0.8f, Mobs[mob].X, 0.3f);
            Assert.AreEqual(MobAct.Rests, Mobs[mob].Act);
            Assert.IsEmpty(friend.Guest.Rollers.Values.Single().Riders);
            AssertTheSameRollers(friend);
            AssertTheSameMobs(friend);
        }

        [Test]
        public void ItsMakersFallDropsWhoItTakesAlongAndItRollsOn([Values] bool leaves)
        {
            SnowAt(160);
            Pc reed = RollerPc(9, 160.5f, true), friend = Joined(2, 158.5f);
            int mob = Dummy(179.55f), later = Dummy(182.5f);
            Fight(0.5);
            Blow blow = Swing(reed, ItemKind.SnowRoller);
            RollsFor(reed, blow, 2.4, mob);
            Assert.AreEqual(MobAct.Along, Mobs[mob].Act);
            if (leaves)
            {
                pcs.Remove(reed);
                host.Disconnect(9);
            }
            else
                host.Hurt(9, 200, HurtFrom.Boss);
            Assert.AreEqual(MobAct.Rests, Mobs[mob].Act);
            Assert.AreEqual(leaves ? 0 : 1, host.Rollers.Count());
            if (!leaves)
                RollsFor(reed, blow, 0.5, later);
            Assert.AreEqual((MobAct.Goes, leaves ? 60_000 : 60_000 - 30), (Mobs[later].Act, Mobs[later].Health), "it hits and takes none along");
            Fight(0.5);
            AssertTheSameRollers(friend);
        }

        // ---- A blow sends it on

        [Test]
        public void ABlowOfAnybodySendsItOnOnceAndTheHitsAreItsMakers([Values] bool toTheLeft)
        {
            Pc wick = RollerPc(9, 160.5f, true), reed = RollerPc(1, 155.5f, false);
            Fight(0.5);
            host.GiveLight(9, -3);
            host.GiveLight(1, -3);
            var answers = AnswersOf(reed);
            var its = AnswersOf(wick);
            var struck = new List<(int, int, int)>();
            host.MobStruck += (which, player, damage) => struck.Add((which, player, damage));
            Swing(wick, ItemKind.SnowRoller);
            Fight(1.9);
            int number = host.Rollers.Single().Number;
            Knocks(wick, number);
            Assert.AreEqual(HitRefusal.NothingThere, its.Single().Answer.Refusal, "it still rolls");
            Fight(0.2);
            // It lies at 176.5.
            foreach (Pc pc in new[] { wick, reed })
            {
                pc.Body = new Body(toTheLeft ? 177.6f : 175.4f, Ground + 0.4f, 0.8f, 0.8f);
                host.See(pc.Player, pc.Body);
            }
            int way = toTheLeft ? -1 : 1, mob = Dummy(176.5f + way * 5);
            Fight(0.3);
            its.Clear();
            Hit(reed, Swing(reed, dirX: way), HitTarget.Roller(number));
            reed.Guest.SendHits(now, reed.Body);
            Fight(0.1);
            // Both before anybody has heard of the other.
            Knocks(wick, number, dirX: way);
            Fight(1.2);
            CollectionAssert.AreEquivalent(new[] { HitRefusal.None, HitRefusal.NothingThere }, Whys(answers).Concat(Whys(its)));
            RollerBall ball = host.Rollers.Single();
            Assert.AreEqual((number, 1, 9, 8f * way), (ball.Number, ball.Run, ball.Maker, ball.Speed));
            AssertTheSameRollers(reed);
            Assert.AreEqual((mob, 9, 30), struck.Single());
            Assert.AreEqual((0, 0), (Life(9).Light, Life(1).Light));
            Assert.AreEqual(MobAct.Along, Mobs[mob].Act);
            CollectionAssert.Contains(host.TakingPart.Of(mob, now), 9);
            Assert.AreEqual(Whys(answers).Single() == HitRefusal.None, host.TakingPart.Of(mob, now).Contains(1), "who sent it on has helped");
        }

        [Test]
        public void AfterTwoSecondsItLetsGoAndRollsOn()
        {
            Pc wick = RollerPc(9, 160.5f, true);
            SnowAt(176);
            Fight(0.5);
            Swing(wick, ItemKind.SnowRoller);
            Fight(2.1);
            wick.Body = new Body(175.4f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(9, wick.Body);
            var let = new List<double>();
            host.MobLetGo += which => let.Add(now);
            int mob = Dummy(179);
            Fight(0.1);
            double sent = now;
            Knocks(wick, host.Rollers.Single().Number);
            Fight(2.7);
            RollerBall ball = host.Rollers.Single();
            Assert.AreEqual((1, 24.0), (ball.Run, ball.Far));
            // It met it after 0.95 across.
            Assert.AreEqual(sent + 0.12 + 2, let.Single(), 0.08);
            Assert.Less(let.Single(), ball.Lies);
            Assert.AreEqual((MobAct.Rests, 60_000 - 30), (Mobs[mob].Act, Mobs[mob].Health), "once in a run");
        }

        [Test]
        public void OneUseSendsItOnOnceAndOnlyFromNearBy()
        {
            Pc wick = RollerPc(9, 160.5f, true);
            Fight(0.5);
            var answers = AnswersOf(wick);
            Blow blow = Swing(wick, ItemKind.SnowRoller);
            Fight(2.1);
            int number = host.Rollers.Single().Number;
            Hit(wick, blow, HitTarget.Roller(number));
            Knocks(wick, number);
            Hit(wick, Swing(wick), HitTarget.Roller(number + 1));
            Hit(wick, new Blow(9, 9999, ItemKind.StrayHand, ItemKind.StrayHand, 0, 0, 1, 0, now), HitTarget.Roller(number));
            wick.Guest.SendHits(now, wick.Body);
            CollectionAssert.AreEqual(new[] { HitRefusal.UnknownUse, HitRefusal.TooFar, HitRefusal.NothingThere, HitRefusal.UnknownUse }, Whys(answers));
            Assert.AreEqual(0, host.Rollers.Single().Run);
            // A wall right beside it: it lies there again at once.
            wick.Body = new Body(175.4f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(9, wick.Body);
            Wall(178);
            answers.Clear();
            Blow again = Swing(wick);
            Hit(wick, again, HitTarget.Roller(number));
            wick.Guest.SendHits(now, wick.Body);
            Fight(0.5);
            Hit(wick, again, HitTarget.Roller(number));
            wick.Guest.SendHits(now, wick.Body);
            CollectionAssert.AreEqual(new[] { HitRefusal.None, HitRefusal.AlreadyHit }, Whys(answers));
            Assert.AreEqual((1, 0.75), (host.Rollers.Single().Run, Math.Round(host.Rollers.Single().Far, 3)));
        }

        // ---- What becomes of them

        [Test]
        public void StartingAgainTakesOnlyTheFallenPlayersBall()
        {
            Pc reed = RollerPc(1, 160.5f, false), friend = RollerPc(2, 158.5f, true);
            Fight(0.5);
            Swing(reed, ItemKind.SnowRoller);
            Swing(friend, ItemKind.SnowRoller, dirX: -1);
            Fight(0.5);
            host.Hurt(1, 200, HurtFrom.Boss);
            Fight(0.3);
            CollectionAssert.AreEquivalent(new[] { 1, 2 }, host.Rollers.Select(ball => ball.Maker));
            AssertTheSameRollers(reed);
            AssertTheSameRollers(friend);

            host.StartAgain(new[] { 1, 2 });
            Fight(0.5);
            Assert.AreEqual(2, host.Rollers.Single().Maker);
            AssertTheSameRollers(reed);
            AssertTheSameRollers(friend);
        }

        [Test]
        public void TheFourthOfOnePlayerTakesTheOldestAndWhoeverLeavesTakesTheirs()
        {
            Pc reed = RollerPc(1, 160.5f, false), friend = JoinedHere(2, 158.5f, Armed(ItemKind.SnowRoller));
            Fight(0.5);
            var gone = new List<(int, int)>();
            friend.Guest.RollerGone += (maker, use) => gone.Add((maker, use));
            Blow other = Swing(friend, ItemKind.SnowRoller, dirX: -1);
            Fight(0.1);
            var uses = new List<int>();
            for (int i = 0; i < 4; i++)
            {
                Assert.IsEmpty(gone);
                uses.Add(Swing(reed, ItemKind.SnowRoller).Use);
                Fight(1);
            }
            CollectionAssert.AreEqual(new[] { (1, uses[0]) }, gone);
            CollectionAssert.AreEquivalent(uses.Skip(1).Append(other.Use), host.Rollers.Select(one => one.Use));
            Pc late = Joined(3, 162.5f);
            Fight(0.4);
            CollectionAssert.IsNotEmpty(late.Guest.Rollers);
            AssertTheSameRollers(late);
            Swing(friend, ItemKind.SnowRoller);
            Fight(0.3);
            Leave(reed);
            Assert.IsTrue(host.Rollers.All(one => one.Maker == 2) && host.Rollers.Any());
            Fight(0.5);
            AssertTheSameRollers(late);
        }

        [Test]
        public void WithoutGroundOrBrokenOffThereIsNone([Values] bool isBrokenOff)
        {
            Pc reed = RollerPc(1, 160.5f, false);
            if (!isBrokenOff)
            {
                reed.Body = new Body(160.5f, Ground + 1.8f, 0.8f, 0.8f);
                host.See(1, reed.Body);
            }
            Fight(0.5);
            var gone = new List<(int, int)>();
            reed.Guest.RollerGone += (maker, use) => gone.Add((maker, use));
            Blow blow = Swing(reed, ItemKind.SnowRoller);
            if (isBrokenOff)
                reed.Guest.BreakOff(blow.Use, reed.Body);
            Fight(0.5);
            Assert.IsEmpty(host.Rollers);
            CollectionAssert.AreEqual(new[] { (1, blow.Use) }, gone);
            int mob = Dummy(163);
            var answers = AnswersOf(reed);
            Fight(0.2);
            TellsOf(reed, blow, mob, now - 0.3);
            Fight(0.5);
            Assert.AreEqual(HitRefusal.UnknownUse, answers.Single().Answer.Refusal);
        }

        [Test]
        public void ABlockThatIsDugOrPlacedOnItsWayChangesItForEverybody()
        {
            Pc reed = RollerPc(1, 160.5f, false), friend = Joined(2, 158.5f);
            Fight(0.5);
            Swing(reed, ItemKind.SnowRoller);
            Fight(0.5);
            Assert.AreEqual(16, friend.Guest.Rollers.Values.Single().Far);
            Wall(170);
            Fight(0.3);
            Assert.AreEqual(9, friend.Guest.Rollers.Values.Single().Far, 0.001);
            AssertTheSameRollers(friend);
            Fight(1);
            for (int x = 168; x < 171; x++)
                truth[new Spot(x, Ground - 1)] = default;
            Fight(0.5);
            Assert.IsEmpty(host.Rollers);
            Assert.IsEmpty(friend.Guest.Rollers);
        }

        [Test]
        public void ABossIsHitAndNotTakenAlong()
        {
            Pc wick = RollerPc(9, 160.5f, true);
            HushFights();
            host.SeeBoss(Hush.Number, new Body(170, Ground + 1.6f, 2.4f, 3.2f), null);
            var struck = new List<int>();
            host.BossStruck = (target, player, damage) =>
            {
                struck.Add(damage);
                return damage;
            };
            Fight(0.3);
            Blow blow = Swing(wick, ItemKind.SnowRoller);
            Fight(1.1);
            wick.Guest.Hit(new WeaponHit(9, blow.Use, HitTarget.Boss(Hush.Number), blow.Time + 1.05), now, wick.Body);
            wick.Guest.SendHits(now, wick.Body);
            CollectionAssert.AreEqual(new[] { 22 }, struck);
        }

        [Test]
        public void SentOnItRollsIntoTheLegsOfAKindShadeOnce()
        {
            Pc wick = RollerPc(9, 160.5f, true);
            Fight(0.5);
            Swing(wick, ItemKind.SnowRoller);
            Fight(2.1);
            int number = host.Rollers.Single().Number;
            // It lies at 176.5.
            wick.Body = new Body(175.4f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(9, wick.Body);
            int bird = Bird(181.5f);
            Mobs.Set(bird, Mobs[bird].With(60_000));
            var struck = new List<int>();
            host.MobStruck += (mob, player, damage) => struck.Add(mob);
            Fight(0.3);
            Knocks(wick, number);
            Fight(1.2);
            CollectionAssert.AreEqual(new[] { bird }, struck);
        }

        [Test]
        public void NoLampOfABellPullSendsItOn()
        {
            Pc wick = JoinedHere(9, 160.5f, Armed(ItemKind.SnowRoller, ItemKind.BellPull));
            LampAt(178);
            Fight(0.5);
            Swing(wick, ItemKind.SnowRoller);
            Fight(2.1);
            int number = host.Rollers.Single().Number;
            // It lies at 176.5.
            wick.Body = new Body(175.4f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(9, wick.Body);
            Fight(0.3);
            var answers = AnswersOf(wick);
            BellPull pull = Pulls(wick);
            Hit(wick, pull.Blow, HitTarget.Roller(number), 1 + Ground * truth.Width + 178);
            wick.Guest.SendHits(now, wick.Body);
            Fight(0.3);
            CollectionAssert.AreEqual(new[] { HitRefusal.UnknownUse }, Whys(answers));
            Assert.AreEqual(0, host.Rollers.Single().Run);
        }
    }
}
