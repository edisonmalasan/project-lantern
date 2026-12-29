using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // #99, slice 3. Peg and Crumb at opposite sides of the same lamp, both in reach.
    public sealed partial class WorldMessagesTests
    {
        private void TwoCounters()
        {
            BothByTheLamp();
            now = 34;
            Assert.AreEqual(new Body(211.5f, Ground + 1, 1, 2), host.Counters(Carpenter));
            Assert.AreEqual(new Body(209.5f, Ground + 1, 1, 2), host.Counters(BakerKind));
        }

        private Pc AtPeg(SavedCharacter who, int player = 2)
        {
            Pc buyer = Joined(player, 210.5f, who);
            Assert.AreEqual(Refusal.None, Asked(buyer, buyer.Guest.OpenShop(Carpenter, buyer.Body)));
            Assert.AreEqual(Carpenter, buyer.Guest.Counter.With);
            return buyer;
        }

        [TestCase(0)]
        [TestCase(100)]
        public void PegShopShowsBuyAndTheLineFromTheBeginning(int coins)
        {
            TwoCounters();
            Pc pc = JoinedHere(2, 210.5f, Customer(coins));
            var refusals = new List<Refusal>();
            pc.Guest.HostRefused += refusals.Add;
            pc.Guest.OpenShop(Carpenter, pc.Body);
            ShopNow page = pc.Guest.Counter;
            Assert.IsTrue(page.BuyOnly);
            Assert.AreEqual("shop.peg_only_sells", page.FooterKey);
            CollectionAssert.AreEqual(
                new[] { ItemKind.Door, ItemKind.Table, ItemKind.Chair, ItemKind.Chest, ItemKind.Bed }
                    .Concat(Enumerable.Repeat(ItemKind.PaintPot, 15)),
                page.Offers.Select(offer => offer.Thing.Kind));
            Assert.IsEmpty(refusals);
            pc.Guest.Buy(ItemKind.LampOil, pc.Body);
            Assert.AreEqual(Refusal.NotForSale, refusals.Single());
            Assert.AreEqual("shop.peg_only_sells", pc.Guest.Counter.FooterKey);
            pc.Guest.CloseShop(pc.Body);
            Assert.IsFalse(pc.Guest.Counter.BuyOnly);
            Assert.IsNull(pc.Guest.Counter.FooterKey);
            Assert.IsEmpty(pc.Guest.Counter.Offers);
            pc.Guest.OpenShop(BakerKind, pc.Body);
            Assert.IsFalse(pc.Guest.Counter.BuyOnly);
            Assert.IsNull(pc.Guest.Counter.FooterKey);
            CollectionAssert.AreEqual(new[] { ItemKind.LampOil, ItemKind.RestPotion },
                pc.Guest.Counter.Offers.Select(offer => offer.Thing.Kind));
        }

        [TestCase(ItemKind.Door, 12, 3)]
        [TestCase(ItemKind.Table, 40, 4)]
        [TestCase(ItemKind.Chair, 40, 2)]
        [TestCase(ItemKind.Chest, 40, 6)]
        [TestCase(ItemKind.Bed, 60, 12)]
        public void PegShopBuysTheWorkbenchThingAndSellsItAtCrumb(ItemKind kind, int price, int paid)
        {
            TwoCounters();
            Pc pc = AtPeg(Customer(price));
            Assert.AreEqual(Refusal.None, Buys(pc, kind));
            Assert.AreEqual((0, 1), (Coins(pc), HostsBag(pc).CountOf(kind)));
            AssertAsTold(pc);
            Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.OpenShop(BakerKind, pc.Body)));
            Assert.AreEqual(Refusal.NotForSale, Buys(pc, kind));
            int place = Enumerable.Range(1, Bag.Places - 1).Single(i => HostsBag(pc)[i].Kind == kind);
            Assert.AreEqual(Refusal.None, Sells(pc, place, 1));
            Assert.AreEqual((paid, 0), (Coins(pc), HostsBag(pc).CountOf(kind)));
            AssertAsTold(pc);
        }

        [Test]
        public void PegShopChecksThePriceTheSpaceAndTheExactThing()
        {
            TwoCounters();
            Pc a = AtPeg(Customer(11)), b = AtPeg(FullBag(60), 3);
            Assert.AreEqual(Refusal.TooFewCoins, Buys(a, ItemKind.Door));
            Assert.AreEqual(Refusal.NoRoom, Buys(b, ItemKind.Bed));
            Assert.AreEqual(Refusal.NotForSale, Buys(a, ItemKind.RestPotion));
            Assert.AreEqual(Refusal.NotForSale, Asked(b, b.Guest.Buy(new Thing(ItemKind.Door, colour: 1), b.Body)));
            foreach (byte bad in new byte[] { 0, 13, 24, 28 })
                Assert.AreEqual(Refusal.NotForSale, Asked(b, b.Guest.Buy(new Thing(ItemKind.PaintPot, colour: bad), b.Body)));
            Assert.AreEqual((11, 60), (Coins(a), Coins(b)));
            Assert.AreEqual((0, 0), (HostsBag(a).CountOf(ItemKind.Door), HostsBag(b).CountOf(ItemKind.Bed)));
            AssertAsTold(a);
            AssertAsTold(b);
        }

        [Test]
        public void PegShopTableAndChairAndMoreThanFiveDoorsInOneDay()
        {
            TwoCounters();
            Pc a = AtPeg(Customer(100)), b = AtPeg(Customer(72), 3);
            Assert.AreEqual(Refusal.None, Buys(a, ItemKind.Table));
            Assert.AreEqual(Refusal.None, Buys(a, ItemKind.Chair));
            Assert.AreEqual((20, 1, 1), (Coins(a), HostsBag(a).CountOf(ItemKind.Table), HostsBag(a).CountOf(ItemKind.Chair)));
            for (int i = 0; i < 6; i++)
                Assert.AreEqual(Refusal.None, Buys(b, ItemKind.Door));
            Assert.AreEqual((0, 6, 0), (Coins(b), HostsBag(b).CountOf(ItemKind.Door),
                harbour.Shop.Bought(b.Character.Id, ItemKind.Door, harbour.Clock.Day)));
        }

        [Test]
        public void PegShopFourPlayersBuyADoorInTheSameTick()
        {
            AtTheLamp(LampX, Waiting(Carpenter, LampX));
            Pc[] buyers = Enumerable.Range(1, 4).Select(p => Joined(p, CrumbAt, Customer(12))).ToArray();
            foreach (Pc pc in buyers)
                Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.OpenShop(Carpenter, pc.Body)));
            var requests = buyers.Select(pc => Held(pc, pc.Guest.Buy(ItemKind.Door, pc.Body))).ToArray();
            for (int i = 0; i < buyers.Length; i++)
            {
                host.Hear(buyers[i].Player, requests[i]);
                host.Hear(buyers[i].Player, requests[i]);
            }
            Assert.AreEqual(0, buyers.Sum(Coins));
            Assert.AreEqual(4, buyers.Sum(pc => HostsBag(pc).CountOf(ItemKind.Door)));
            Play(1);
            foreach (Pc pc in buyers)
            {
                Assert.AreEqual(1, pc.Character.Bag.CountOf(ItemKind.Door));
                AssertAsTold(pc);
            }
        }

        [Test]
        public void PegShopSendsTheTimeButNoRowsAcrossTheLineEvenOnAHit()
        {
            TwoCounters();
            Pc pc = Joined(2, 210.5f, Customer(0, new Stack(ItemKind.Button, 12)));
            Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.OpenShop(BakerKind, pc.Body)));
            Assert.AreEqual(Refusal.None, Sells(pc, 10, 12));
            byte[] sale = pc.ToHost.Sent.Last(message => message[0] == AsksShop);
            SoldRow row = pc.Guest.Counter.Rows.Single();
            Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.OpenShop(Carpenter, pc.Body)));
            Assert.AreEqual(60, pc.Guest.Counter.SecondsLeft);
            Assert.AreEqual(0, pc.ToGuest.Sent.Last(message => message[0] == TellsCounter)[6]);
            Assert.AreEqual(Refusal.None, Buys(pc, ItemKind.Door));
            Assert.AreEqual(Refusal.NotForSale, TakesBack(pc, row));
            float left = pc.Guest.Counter.SecondsLeft;
            Assert.That(left, Is.InRange(58f, 59.9f));
            Assert.IsTrue(host.ResidentHurt(Carpenter, 1));
            Play(0.5);
            Assert.AreEqual(ShopClosed.ResidentHit, pc.Guest.Counter.Why);
            Assert.Less(pc.Guest.Counter.SecondsLeft, left);
            Assert.IsEmpty(pc.Guest.Counter.Rows);
            Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.OpenShop(BakerKind, pc.Body)));
            Assert.AreEqual(row, pc.Guest.Counter.Rows.Single());
            Assert.AreEqual(Refusal.TooFewCoins, TakesBack(pc, row));
            Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.OpenShop(Carpenter, pc.Body)));
            Assert.AreEqual(Refusal.NotForSale, Forged(pc, sale), "even when the pile is gone");
        }

        private (Pc Customer, SoldRow Receipt) SoldAtTheLamp()
        {
            TwoCounters();
            Pc pc = JoinedHere(2, 210.5f, Customer(0, new Stack(ItemKind.Button, 12), new Stack(ItemKind.Felt, 1)));
            host.Tick(100);
            pc.Guest.OpenShop(BakerKind, pc.Body);
            pc.Guest.Sell(10, 12, pc.Body);
            Assert.AreEqual(36, Coins(pc));
            return (pc, pc.Guest.Counter.Rows.Single());
        }

        [Test]
        public void PegShopNeverShowsOrRenewsTheBakersRows([Values] bool direct,
            [Values] bool shutPeg, [Values(160d, 160.1d)] double returns)
        {
            (Pc pc, SoldRow row) = SoldAtTheLamp();
            if (!direct)
            {
                pc.Guest.CloseShop(pc.Body);
                host.Tick(110);
            }
            pc.Guest.OpenShop(Carpenter, pc.Body);
            ShopNow atPeg = pc.Guest.Counter;
            Assert.AreEqual((true, Carpenter, direct ? 60f : 50f), (atPeg.IsOpen, atPeg.With, atPeg.SecondsLeft));
            Assert.IsEmpty(atPeg.Rows);
            host.Tick(125);
            Assert.AreSame(atPeg, pc.Guest.Counter, "time alone sends nothing");
            if (shutPeg)
                pc.Guest.CloseShop(pc.Body);
            else
                pc.Guest.OpenShop(Carpenter, pc.Body);
            Assert.AreEqual(35, pc.Guest.Counter.SecondsLeft);
            Assert.IsEmpty(pc.Guest.Counter.Rows);
            host.Tick(returns);
            pc.Guest.OpenShop(BakerKind, pc.Body);
            Assert.AreEqual(0, pc.Guest.Counter.SecondsLeft);
            if (returns == 160)
            {
                Assert.AreEqual(row, pc.Guest.Counter.Rows.Single());
                host.Tick(180);
                pc.Guest.TakeBack(row, pc.Body);
                Assert.AreEqual((0, 12), (Coins(pc), HostsBag(pc).CountOf(ItemKind.Button)));
            }
            else
                Assert.IsEmpty(pc.Guest.Counter.Rows);
        }

        [Test]
        public void PegShopRejectsSalesSwapsAndEvenAGoodReceipt()
        {
            (Pc pc, SoldRow row) = SoldAtTheLamp();
            pc.Guest.OpenShop(Carpenter, pc.Body);
            HostsBag(pc).Put(10, new Stack(ItemKind.Button, 12));
            host.Tick(101);
            var refusals = new List<Refusal>();
            pc.Guest.HostRefused += refusals.Add;
            pc.Guest.Sell(10, 12, pc.Body);
            pc.Guest.Swap(10, ItemKind.Felt, pc.Body);
            pc.Guest.TakeBack(row, pc.Body);
            CollectionAssert.AreEqual(Enumerable.Repeat(Refusal.NotForSale, 3), refusals);
            Assert.AreEqual((36, 12, 1), (Coins(pc), HostsBag(pc).CountOf(ItemKind.Button), HostsBag(pc).CountOf(ItemKind.Felt)));
            pc.Guest.OpenShop(BakerKind, pc.Body);
            Assert.AreEqual(row, pc.Guest.Counter.Rows.Single());
        }

        [Test]
        public void PegShopWhenPegIsHurtOnlyPegsCustomersLeave([Values] bool falls)
        {
            TwoCounters();
            Pc a = AtPeg(Customer(12)), b = Joined(3, 210.5f, Customer(30));
            Assert.AreEqual(Refusal.None, Asked(b, b.Guest.OpenShop(BakerKind, b.Body)));
            Assert.IsTrue(falls ? host.ResidentFalls(Carpenter) : host.ResidentHurt(Carpenter, 1));
            Play(0.5);
            Assert.AreEqual((false, ShopClosed.ResidentHit, 0f),
                (a.Guest.Counter.IsOpen, a.Guest.Counter.Why, a.Guest.Counter.SecondsLeft));
            Assert.IsTrue(b.Guest.Counter.IsOpen);
            Assert.AreEqual(Refusal.None, Buys(b, ItemKind.RestPotion));
            Assert.AreEqual(Refusal.ShopShut, Buys(a, ItemKind.Door));
        }

        [Test]
        public void PegShopIsClosedWhilePegSleepsAndMeasuresFromPegAlone()
        {
            PegWorld(crumb: true);
            Assert.IsNull(host.Counters(Carpenter));
            MakeWorld(320);
            TwoCounters();
            Pc a = Joined(2, 208);
            Assert.AreEqual(Refusal.TooFar, Asked(a, a.Guest.OpenShop(Carpenter, a.Body)));
            Assert.AreEqual(Refusal.None, Asked(a, a.Guest.OpenShop(BakerKind, a.Body)));
            Assert.AreEqual(Refusal.TooFar, Asked(a, a.Guest.OpenShop(Carpenter, a.Body)));
            Assert.AreEqual((true, BakerKind), (a.Guest.Counter.IsOpen, a.Guest.Counter.With));
        }
    }
}
