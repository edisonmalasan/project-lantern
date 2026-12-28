using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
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

        [Test]
        public void NobodyFetchHittingTheHenHouseTiltsOnceAndCancelsACalm()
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
            Hit(reed, Swing(reed), target);
            reed.Guest.BeHit(HurtBy.Boss(NobodyHome.Number, tilt.Number), now, reed.Body);
            Fight(0.6);
            Assert.AreEqual(100, Life(1).Health);
            Assert.AreEqual(1, tilts);
            Assert.AreEqual(3, WhenTrue(() => !IsStoveOpen()) - tilt.Begins, 0.04);
        }
    }
}
