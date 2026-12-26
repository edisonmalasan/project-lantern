using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Nobody Home's Gust between Host and Guest (#93): docs/sandbox/ticket-nobody-home.md, section 3.
    public sealed partial class WorldMessagesTests
    {
        private float SetLeft(IReadOnlyList<BossPart> parts) => house.SetLeft(parts);

        private static BossAttack AttackOn(Pc pc) => pc.Guest.Attacks[NobodyHome.Number];

        // The next Gust as this PC hears of it.
        private BossAttack NextGust(Pc pc, int after = 0)
        {
            WaitFor(() => pc.Guest.Attacks.TryGetValue(NobodyHome.Number, out BossAttack attack)
                && attack.Move == (int)NobodyMove.Gust && attack.Number > after, 20);
            return AttackOn(pc);
        }

        [Test]
        public void HeSlamsAndGustsAndTheSetSlidesThereAndBack()
        {
            Pc reed = ByHisStove();
            Assert.AreEqual(0, SetLeft(Parts));
            Assert.AreEqual(0, SetLeft(reed.Guest.PartsOf(NobodyHome.Number)));

            BossAttack first = NextGust(reed);
            CollectionAssert.AreEqual(new[] { 0f, 1 }, first.Details);
            double opened = WhenTrue(IsStoveOpen);
            Assert.AreEqual(2.4, opened - first.Begins, 0.05);
            Assert.AreEqual(16, SetLeft(Parts));
            Assert.AreEqual(0.8, WhenTrue(() => !IsStoveOpen()) - opened, 0.05);
            Assert.AreEqual(16, SetLeft(reed.Guest.PartsOf(NobodyHome.Number)));

            BossAttack second = NextGust(reed, first.Number);
            CollectionAssert.AreEqual(new[] { 16f, 0 }, second.Details);
            WaitForTheOpenStove();
            Assert.AreEqual(0, SetLeft(Parts));
        }

        [Test]
        public void TheSlamHitsOnTheSetWhereItStands()
        {
            Pc reed = ByHisStove();
            BossAttack gust = NextGust(reed);
            WaitFor(() => AttackOn(reed).Number > gust.Number && AttackOn(reed).Move == (int)NobodyMove.Slam);

            CollectionAssert.AreEqual(new[] { 16f }, AttackOn(reed).Details);
        }

        [Test]
        public void HostAndGuestSeeTheSetAtTheSamePlace()
        {
            Pc reed = ByHisStove();
            Pc wick = Comes(2, 12);
            BossAttack gust = NextGust(wick);
            var theirs = (NobodyGust)NobodyOrders.Strike(AttackOn(reed), new NobodyHouse(reed.Guest.Bosses[NobodyHome.Number].Place));
            var others = (NobodyGust)NobodyOrders.Strike(AttackOn(wick), new NobodyHouse(wick.Guest.Bosses[NobodyHome.Number].Place));
            foreach (float time in new[] { 0f, 0.8f, 1.6f, 2.4f })
                Assert.AreEqual(theirs.LeftAt(time), others.LeftAt(time));
            Assert.AreEqual(gust.Begins, AttackOn(reed).Begins);

            WaitForTheOpenStove();
            Fight(0.3);
            Assert.AreEqual(SetLeft(Parts), SetLeft(reed.Guest.PartsOf(NobodyHome.Number)));
            Assert.AreEqual(SetLeft(Parts), SetLeft(wick.Guest.PartsOf(NobodyHome.Number)));
        }

        [Test]
        public void FourPlayersAreEachHitOnceFor20()
        {
            Pc reed = ByHisStove();
            var all = new List<Pc> { reed, Comes(2, 8), Comes(3, 11), Comes(4, 14) };
            BossAttack gust = NextGust(all[3]);
            var before = all.Select(pc => Life(pc.Player).Health).ToList();
            var rides = all.Select(pc => new GustRide(house, (NobodyGust)NobodyOrders.Strike(AttackOn(pc), house), truth, objects)).ToList();
            float since = (float)(now - gust.Begins);

            while (since < 3)
            {
                Fight(Tick);
                float time = (float)(now - gust.Begins);
                for (int i = 0; i < all.Count; i++)
                {
                    (Body body, bool isHit) = rides[i].Step(all[i].Body, since, time, false, true);
                    all[i].Body = body;
                    host.See(all[i].Player, body);
                    if (isHit)
                    {
                        all[i].Guest.BeHit(HurtBy.Boss(NobodyHome.Number, gust.Number), now, body);
                        // Again, and with a part named: neither counts.
                        all[i].Guest.BeHit(HurtBy.Boss(NobodyHome.Number, gust.Number), now, body);
                        all[i].Guest.BeHit(HurtBy.Boss(NobodyHome.Number, gust.Number, 1), now, body);
                    }
                }
                since = time;
            }
            Fight(0.3);

            CollectionAssert.AreEqual(before.Select(health => health - 20), all.Select(pc => Life(pc.Player).Health));
            foreach (Pc pc in all)
                Assert.AreEqual(house.Whole.X + 17.6f, pc.Body.X, 0.01f, "all of them at the wall");
        }

        [Test]
        public void WhoeverJoinsInTheMiddleOfAGustSeesTheSetWhenItRests()
        {
            Pc reed = ByHisStove();
            BossAttack gust = NextGust(reed);
            Pc wick = Connect(2, house.Whole.X - 6);
            Stand(wick, -6);
            wick.Guest.Join();
            WaitFor(() => wick.Guest.IsIn && wick.Guest.PartsOf(NobodyHome.Number).Count > 0, 40);
            Assert.IsFalse(wick.Guest.Attacks.ContainsKey(NobodyHome.Number) && wick.Guest.Attacks[NobodyHome.Number].Number == gust.Number,
                "not the attack that runs");

            WaitForTheOpenStove();
            Fight(0.3);

            Assert.AreEqual(SetLeft(Parts), SetLeft(wick.Guest.PartsOf(NobodyHome.Number)));
        }

        [Test]
        public void TheNextFightBeginsWithTheSetAtTheLeftGoingRight()
        {
            Pc reed = ByHisStove();
            BossAttack gust = NextGust(reed);
            WaitForTheOpenStove();
            Assert.AreEqual(16, SetLeft(Parts));
            host.Hurt(1, 1000, HurtFrom.Boss);
            Play(5);
            Assert.IsEmpty(Parts);

            Stand(reed, ByTheStove);
            Play(0.2);
            Assert.AreEqual(0, SetLeft(Parts));

            CollectionAssert.AreEqual(new[] { 0f, 1 }, NextGust(reed, gust.Number).Details);
        }

        [Test]
        public void AReopenedWorldBeginsWithTheSetAtTheLeft()
        {
            Pc reed = ByHisStove();
            NextGust(reed);
            WaitForTheOpenStove();

            Use(Reopened(harbour));
            host.Rolls = new Rolls(n => 0);
            Assert.IsEmpty(Parts);
            TheDimBegins();
            Comes(1, 9);

            Assert.AreEqual(0, SetLeft(Parts));
        }
    }
}
