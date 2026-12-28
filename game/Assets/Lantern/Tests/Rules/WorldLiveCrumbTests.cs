using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Both customers use the real baker, one immediately and one over the slow line.
    public sealed partial class WorldMessagesTests
    {
        private (Pc Wick, Pc Reed) BothAtTheBaker()
        {
            AtTheLamp();
            Pc wick = JoinedHere(1, CrumbAt, Customer(100, new Stack(ItemKind.Button, 12)));
            Pc reed = Joined(2, CrumbAt, Customer(100, new Stack(ItemKind.Felt, 5)));
            wick.Guest.OpenShop(BakerKind, wick.Body);
            Assert.IsTrue(wick.Guest.Counter.IsOpen);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
            return (wick, reed);
        }

        [Test]
        public void LiveCrumbAsleepDoesNotSell()
        {
            StoppedBaker();
            Pc reed = Joined(1, CrumbAt);
            Assert.AreEqual(ResidentAct.Stopped, Walker.Act);
            Assert.AreEqual(Refusal.TooFar, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
        }

        [Test]
        public void LiveCrumbAtTheLampMeasuresThreeFromTheMiddle()
        {
            AtTheLamp();
            Pc reed = Joined(1, CrumbAt, Customer(30));
            Assert.AreEqual(new Body(CrumbAt, Ground + 1, 1, 2), host.Counters(BakerKind));
            Assert.IsNull(host.Counters(ResidentKind.Peg));
            reed.Body = new Body(CrumbAt, Ground + 4.1f, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Assert.AreEqual(Refusal.TooFar, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
            reed.Body = new Body(CrumbAt, Ground + 4, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
            Assert.AreEqual(Refusal.None, Buys(reed));
        }

        [Test]
        public void LiveCrumbReturnsAtBrightOneSecondLaterWithBothListsWhole()
        {
            (Pc wick, Pc reed) = BothAtTheBaker();
            wick.Guest.Sell(10, 12, wick.Body);
            wick.Guest.Buy(ItemKind.RestPotion, wick.Body);
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 5));
            Assert.AreEqual(Refusal.None, Buys(reed));
            SoldRow a = wick.Guest.Counter.Rows.Single(), b = reed.Guest.Counter.Rows.Single();
            Assert.AreEqual((12, 5), (a.Things.Count, b.Things.Count));
            foreach (Pc pc in pcs)
                Assert.AreEqual(1, pc.Guest.Counter.PotionsToday);

            harbour.Clock.Passes(1439);
            double fell = now;
            Assert.IsTrue(host.ResidentFalls(BakerKind));
            Assert.AreEqual(ShopClosed.ResidentHit, wick.Guest.Counter.Why, "before the next tick");
            Assert.IsTrue(reed.Guest.Counter.IsOpen, "the message is still travelling");
            Play(0.3);
            foreach (Pc pc in pcs)
            {
                ShopNow shut = pc.Guest.Counter;
                Assert.AreEqual((false, ShopClosed.ResidentHit, 60f), (shut.IsOpen, shut.Why, shut.SecondsLeft));
            }
            Assert.AreEqual(Refusal.TooFar, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
            harbour.Clock.Passes(1);
            now = fell + 1;
            host.Tick(now);
            Assert.AreEqual(ResidentAct.Waiting, Walker.Act);
            wick.Guest.OpenShop(BakerKind, wick.Body);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
            Assert.AreEqual(a, wick.Guest.Counter.Rows.Single());
            Assert.AreEqual(b, reed.Guest.Counter.Rows.Single());
            foreach (Pc pc in pcs)
                Assert.AreEqual((true, 0), (pc.Guest.Counter.IsOpen, pc.Guest.Counter.PotionsToday));
            wick.Guest.TakeBack(a, wick.Body);
            Assert.AreEqual(Refusal.None, TakesBack(reed, b));
            Assert.AreEqual((70, 70), (Coins(wick), Coins(reed)));
            Assert.AreEqual((12, 5), (HostsBag(wick).CountOf(ItemKind.Button), HostsBag(reed).CountOf(ItemKind.Felt)));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void LiveCrumbWaitsForTheLastCustomerEvenAfterALostLine(bool disconnect)
        {
            (Pc wick, Pc reed) = BothAtTheBaker();
            House(170);
            Play(0.6);
            Assert.AreEqual((ResidentAct.Waiting, Baker), (Walker.Act, Walker.Feet));
            wick.Guest.CloseShop(wick.Body);
            Play(1);
            Assert.IsNull(Walker.Next);
            Assert.AreEqual(Baker, Walker.Feet);
            if (disconnect)
                Leave(reed);
            else
                reed.Guest.CloseShop(reed.Body);
            Play(3);
            Assert.AreEqual((ResidentAct.Housed, OnGround(171)), (Walker.Act, Walker.Feet));
        }

        [Test]
        public void LiveCrumbSentHomeByABossCannotImmediatelyReopenAtTheSameSpot()
        {
            (Pc wick, Pc reed) = BothAtTheBaker();
            BossState fight = NearBaker(LampX);
            host.SetBoss(fight);
            Assert.AreEqual(Baker, Walker.Feet);
            Assert.AreEqual(ShopClosed.SentHome, wick.Guest.Counter.Why);
            Play(0.4);
            Assert.AreEqual(ShopClosed.SentHome, reed.Guest.Counter.Why);
            Assert.AreEqual(Refusal.TooFar, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
            host.SetBoss(fight.In(BossPhase.Lost, now));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
        }

        [Test]
        public void LiveCrumbOnlyActualDamageShutsBothCountersWithoutAFall()
        {
            (Pc wick, Pc reed) = BothAtTheBaker();
            Assert.IsFalse(host.HitResident(BakerKind, ResidentAttack.Mob));
            Assert.IsFalse(host.ResidentHurt(BakerKind, 0));
            Assert.IsFalse(host.ResidentHurt(ResidentKind.Peg, 1));
            Play(0.3);
            Assert.IsTrue(wick.Guest.Counter.IsOpen && reed.Guest.Counter.IsOpen);
            Assert.IsTrue(host.ResidentHurt(BakerKind, 1));
            Assert.AreEqual(ShopClosed.ResidentHit, wick.Guest.Counter.Why);
            Play(0.3);
            Assert.AreEqual(ShopClosed.ResidentHit, reed.Guest.Counter.Why);
            Assert.AreEqual(ResidentAct.Waiting, Walker.Act);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
        }
    }
}
