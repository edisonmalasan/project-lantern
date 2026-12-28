using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [Test]
        public void NobodyFetchAThousandPairsAlwaysLeaveAWay()
        {
            var random = new Random(9306);
            for (int i = 0; i < 1000; i++)
            {
                float aim = i % 20;
                int[] columns = NobodyFetch.Columns(aim, random.Next(20), _ => true);
                Assert.AreEqual(2, columns.Length);
                Assert.AreEqual(aim == 11 ? 10 : Math.Clamp((int)aim, 8, 14), columns[0]);
                Assert.That(columns[1], Is.InRange(8, 14));
                Assert.GreaterOrEqual(Math.Abs(columns[0] - columns[1]), 4);
            }
            CollectionAssert.AreEqual(new[] { 12, 8 }, NobodyFetch.Columns(11.6f, 11, _ => true));
            CollectionAssert.AreEqual(new[] { 11 }, NobodyFetch.Columns(11, null, _ => false));
            CollectionAssert.AreEqual(new[] { 13 }, NobodyFetch.Columns(14, null, x => x != 14));
        }

        [Test]
        public void NobodyFetchAvoidsBothColumnsOfATable()
        {
            Pc reed = BeforeFetch();
            Furniture(ItemKind.Table, 10);
            Assert.AreEqual(12, FetchOn(reed).Details[1]);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void NobodyFetchSitsOnTheExactGlowingBenchAtFive(bool own)
        {
            Pc reed = BeforeFetch(3);
            FetchOn(reed);
            WaitForTheOpenStove();
            BossPart bench = Sign(NobodyPart.Bench);
            Spot seat = At((int)bench.X - house.Whole.X, 0);
            Pc sitter = own ? JoinedHere(4, bench.X, With()) : reed;
            Stand(sitter, seat.X - house.Whole.X - 4.51f, 0.1f);
            Fight(0.4);
            Assert.IsFalse(sitter.Guest.CanSit(seat, bench.Number, sitter.Body));
            sitter.Guest.Sit(seat, bench.Number, sitter.Body);
            Fight(0.3);
            Assert.IsFalse(Parts.Any(p => p.Sitter.HasValue));
            Stand(sitter, seat.X - house.Whole.X - 4.5f, 0.1f);
            Assert.IsTrue(sitter.Guest.CanSit(seat, bench.Number, sitter.Body));
            Assert.IsFalse(sitter.Guest.CanSit(seat, 0, sitter.Body));
            sitter.Guest.Sit(seat, bench.Number, sitter.Body);
            Fight(0.4);
            Assert.AreEqual(sitter.Player, Sign(NobodyPart.Calm).Sitter);
            Assert.AreEqual(bench.Number, AttackOn(sitter).Details[2]);
        }

        [Test]
        public void NobodyFetchTheShadowHitsOnlyOnceEvenAcrossALongStep()
        {
            Pc reed = BeforeFetch();
            BossAttack order = FetchOn(reed);
            double end = order.Begins + 1.11;
            WaitFor(() => now >= end);
            int before = reed.ToHost.Sent.Count;
            reed.Guest.StepHouse(InHouse(7), order.Begins, end, false, true);
            reed.Guest.StepHouse(reed.Body, order.Begins, end, false, false);
            Assert.AreEqual(before, reed.ToHost.Sent.Count);
            reed.Guest.StepHouse(reed.Body, order.Begins, end, false, true);
            reed.Guest.StepHouse(reed.Body, order.Begins, end, false, true);
            Assert.AreEqual(before + 1, reed.ToHost.Sent.Count);
            Fight(0.5);
            Assert.AreEqual(80, Life(1).Health);
        }

        [Test]
        public void NobodyFetchAnOldBenchCannotClaimARealChairOrAnotherPart()
        {
            Pc reed = BeforeFetch(3);
            FetchOn(reed);
            WaitForTheOpenStove();
            BossPart bench = Sign(NobodyPart.Bench);
            int column = (int)bench.X - house.Whole.X;
            Stand(reed, column + 1);
            Fight(0.4);
            Assert.AreEqual(Refusal.Changed, Asked(reed, reed.Guest.Sit(At(column + 1, 0), bench.Number, reed.Body)));
            WaitFor(() => !Parts.Any(p => p.Number == bench.Number), 60);
            Furniture(ItemKind.Chair, column);
            Assert.AreEqual(Refusal.Changed, Asked(reed, reed.Guest.Sit(At(column, 0), bench.Number, reed.Body)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Sit(At(column, 0), 0, reed.Body)));
        }

        private Pc BeforeFetch(int players = 1)
        {
            OpenTheCrookedHouse(false);
            host.Rolls = new Rolls(n => n - 1);
            Pc reed = Comes(1, 11, Armed(ItemKind.Icicle));
            for (int i = 2; i <= players; i++)
                Comes(i, 12);
            TheDimBegins();
            Fight(0.2);
            host.SetBoss(Home.With(Home.Health / 2 - 1, 0));
            return reed;
        }

        private BossAttack FetchOn(Pc pc, int after = 0)
        {
            WaitFor(() => pc.Guest.Attacks.TryGetValue(NobodyHome.Number, out BossAttack order)
                && order.Number > after && order.Move == (int)NobodyMove.Fetch && now - order.Begins < 0.4, 32);
            return AttackOn(pc);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void NobodyFetchWarnsThenFallsThenStands(int players)
        {
            Pc reed = BeforeFetch(players);
            BossAttack fetch = FetchOn(reed);
            BossStrike strike = NobodyOrders.Strike(fetch, house);
            Assert.AreEqual(0.8, strike.Warning, 0.001);
            Assert.AreEqual(1.1, strike.Length, 0.001);
            Assert.AreEqual(players >= 3 ? 2 : 1, strike.Warned.Count);
            for (int i = 0; i < strike.Warned.Count; i++)
            {
                float left = house.Whole.X + fetch.Details[2 * i + 1];
                Assert.AreEqual(left, strike.Warned[i].Left);
                Assert.AreEqual(left + 2, strike.Warned[i].Right);
            }
            Assert.AreEqual((float)NobodyPart.HenHouse, fetch.Details[0]);
            Assert.IsEmpty(strike.Hurting(0.79f));
            Assert.IsTrue(strike.Hurting(0.8f).First().Meets(InHouse(fetch.Details[1] + 1, 6)));
            Assert.IsTrue(strike.Hurting(1.1f).First().Meets(InHouse(fetch.Details[1] + 1)));
            Assert.IsEmpty(strike.Hurting(1.11f));
            Assert.IsFalse(Parts.Any(p => p.Kind == (byte)NobodyPart.HenHouse));
            double opens = WhenTrue(IsStoveOpen);
            Assert.AreEqual(1.1, opens - fetch.Begins, 0.04);
            BossPart hen = Sign(NobodyPart.HenHouse);
            Assert.AreEqual(house.Whole.X + fetch.Details[1], hen.X);
            Assert.AreEqual(house.Inside.Y, hen.Y);
            if (players >= 3)
            {
                Assert.AreEqual(10, fetch.Details[1]);
                Assert.AreEqual(14, fetch.Details[3]);
                Assert.AreEqual((float)NobodyPart.Bench, fetch.Details[2]);
                Sign(NobodyPart.Bench);
                Sign(NobodyPart.GlowChair);
            }
            reed.Guest.BeHit(HurtBy.Boss(NobodyHome.Number, fetch.Number), now, reed.Body);
            Fight(0.5);
            Assert.AreEqual(80, Life(1).Health);
            Assert.AreEqual(1, WhenTrue(() => !IsStoveOpen()) - opens, 0.04);
        }

        [Test]
        public void NobodyFetchJoinSeesTheLandingAndReopeningClearsIt()
        {
            Pc reed = BeforeFetch();
            FetchOn(reed);
            Pc late = Connect(2, house.Whole.X - 6);
            Stand(late, -6);
            late.Guest.Join();
            Fight(0.6);
            Assert.IsFalse(late.Guest.Attacks.ContainsKey(NobodyHome.Number));
            WaitForTheOpenStove();
            Fight(0.4);
            Sign(NobodyPart.HenHouse);
            CollectionAssert.AreEqual(Parts, late.Guest.PartsOf(NobodyHome.Number));
            Use(Reopened(harbour));
            Assert.IsEmpty(Parts);
            Comes(1, 10);
            Assert.AreEqual(700, Home.Health);
            Assert.AreEqual(1, Parts.Count);
        }

        [Test]
        public void NobodyFetchTheLetterBoxCannotTakeTheTurnAfterTheBench()
        {
            Pc reed = BeforeFetch(3);
            BossAttack first = FetchOn(reed);
            FetchOn(reed, first.Number);
            WaitForTheOpenStove();
            Sign(NobodyPart.LetterBox);
            Sign(NobodyPart.GlowChair);
            // Finish the bench clock in a single step, before another attack can replace the letter box.
            now += 10.1;
            host.Tick(now);
            Sign(NobodyPart.CountedChair);
            Sign(NobodyPart.LetterBox);
            Assert.IsFalse(Parts.Any(p => p.Kind == (byte)NobodyPart.GlowTable || p.Kind == (byte)NobodyPart.CountedTable));
        }

        [Test]
        public void NobodyFetchAnEmptyBagCanWinAndTheGlowLetsWeaponsThrough()
        {
            Pc reed = BeforeFetch();
            BossAttack first = FetchOn(reed);
            BossAttack second = FetchOn(reed, first.Number);
            WaitForTheOpenStove();
            BossPart bench = Sign(NobodyPart.Bench);
            BossPart glow = Sign(NobodyPart.GlowChair);
            Stand(reed, bench.X - house.Whole.X - 0.5f);
            int lit = 0;
            host.LightWon += (_, much) => lit += much;
            var answers = AnswersOf(reed);
            foreach (ItemKind weapon in new[] { ItemKind.StrayHand, ItemKind.Icicle })
            {
                Hit(reed, Swing(reed, weapon), HitTarget.BossPart(NobodyHome.Number, bench.Number));
                Fight(0.8);
            }
            Assert.AreEqual(2, answers.Count);
            Assert.IsFalse(Whys(answers).Contains(HitRefusal.None));
            Assert.AreEqual(0, lit);
            Assert.AreEqual(glow, Sign(NobodyPart.GlowChair));
            FetchOn(reed, second.Number);
            WaitForTheOpenStove();
            Assert.AreEqual(bench.Number, Sign(NobodyPart.Bench).Number);
            Sign(NobodyPart.Barrel);
            Assert.IsFalse(Parts.Any(part => part.Kind == (byte)NobodyPart.HenHouse));
            WaitFor(() => Home.Phase == BossPhase.Beaten, 45);
            Assert.IsEmpty(Parts);
        }

        [TestCase(NobodyMove.Slam, 0.2)]
        [TestCase(NobodyMove.Gust, 1.1)]
        [TestCase(NobodyMove.Cough, 0.9)]
        [TestCase(NobodyMove.Fetch, 0.82)]
        public void NobodyFetchTiltInterruptsAnAttack(NobodyMove move, double elapsed)
        {
            Pc reed = BeforeFetch();
            BossAttack first = FetchOn(reed);
            WaitForTheOpenStove();
            BossPart hen = Sign(NobodyPart.HenHouse);
            Stand(reed, hen.X - house.Whole.X - 0.5f);
            host.Rolls = new Rolls(n => (int)move % n);
            WaitFor(() => reed.Guest.Attacks.TryGetValue(NobodyHome.Number, out BossAttack order)
                && order.Number != first.Number);
            BossAttack old = AttackOn(reed);
            Assert.AreEqual((int)move, old.Move);
            WaitFor(() => now >= old.Begins + elapsed);
            Hit(reed, Swing(reed), HitTarget.BossPart(NobodyHome.Number, hen.Number));
            Fight(0.4);
            Assert.AreEqual((int)NobodyMove.Tilt, AttackOn(reed).Move);
            Assert.IsNull(reed.Guest.Soot);
            reed.Guest.BeHit(HurtBy.Boss(NobodyHome.Number, old.Number), now, reed.Body);
            Fight(0.5);
            Assert.AreEqual(100, Life(1).Health);
            Assert.IsFalse(Parts.Any(p => p.Kind == (byte)NobodyPart.Bench));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void NobodyFetchHittingTheHenHouseTiltsOnceAndCancelsACalm(bool hold)
        {
            Pc reed = BeforeFetch();
            FetchOn(reed);
            WaitForTheOpenStove();
            BossPart hen = Sign(NobodyPart.HenHouse);
            Stand(reed, hen.X - house.Whole.X - 0.5f);
            Furniture(ItemKind.Chair, 8);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Sit(At(8, 0), 0, reed.Body)));
            int tilts = 0;
            reed.Guest.BossAttacks += (_, order) => { if (order.Move == (int)NobodyMove.Tilt) tilts++; };
            var target = HitTarget.BossPart(NobodyHome.Number, hen.Number);
            Hit(reed, Swing(reed), target);
            Fight(0.6);
            BossAttack tilt = AttackOn(reed);
            Assert.AreEqual((int)NobodyMove.Tilt, tilt.Move);
            Assert.IsFalse(reed.Guest.IsSitting);
            Sign(NobodyPart.Spent);
            Assert.IsFalse(Parts.Any(part => part.Kind == hen.Kind));
            Assert.IsTrue(IsStoveOpen());
            Assert.AreEqual(349, Home.Health);
            Body own = InHouse(9);
            Assert.AreEqual(own.X + 3, reed.Guest.StepHouse(own, tilt.Begins, tilt.Begins + 1, false, true).X, 0.01);
            Assert.AreEqual(own.X, reed.Guest.StepHouse(own, tilt.Begins, tilt.Begins + 1, false, false).X);
            Assert.AreEqual(own.X, reed.Guest.StepHouse(own, tilt.Begins + 3, tilt.Begins + 4, false, true).X);
            Hit(reed, Swing(reed), target);
            reed.Guest.BeHit(HurtBy.Boss(NobodyHome.Number, tilt.Number), now, reed.Body);
            Fight(0.6);
            Assert.AreEqual(100, Life(1).Health);
            Assert.AreEqual(1, tilts);
            if (hold)
            {
                Stand(reed, ByTheStove);
                Assert.AreEqual(Refusal.None, reed.Guest.Hold(OnTheStove, reed.Body));
                Fight(2);
                Assert.AreEqual(1, host.HoldersOf(OnTheStove).Count);
                Assert.AreEqual(own.X, reed.Guest.StepHouse(own, now, now + Tick, false, true).X);
            }
            Assert.AreEqual(hold ? 5 : 3, WhenTrue(() => !IsStoveOpen()) - tilt.Begins, 0.04);
        }
    }
}
