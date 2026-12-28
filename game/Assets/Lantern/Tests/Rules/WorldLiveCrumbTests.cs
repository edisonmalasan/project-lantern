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
        public void LiveCrumbAWorldWithoutTheBakerHasNoCounter()
        {
            Pc reed = Joined(1, CrumbAt);
            Assert.IsNull(host.Crumb);
            Assert.IsFalse(host.ResidentHurt(BakerKind, 1));
            Assert.AreEqual(Refusal.TooFar, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
            Assert.IsFalse(reed.Guest.Counter.IsOpen);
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
            Play(9);
            Assert.IsNull(Walker.Next, "the first reader is still there");
            Play(4);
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
            host.ResidentUnavailable += who => Assert.Fail("An injury alone cannot end a conversation.");
            Assert.IsFalse(host.HitResident(BakerKind, ResidentAttack.Mob));
            Assert.IsFalse(host.ResidentHurt(BakerKind, 0));
            Assert.IsFalse(host.ResidentHurt(BakerKind, -1));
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

        [Test]
        public void LiveCrumbTheRoomCanLoseAWallAndTheShopStillTradesAfterReload()
        {
            House(170);
            AtTheLamp();
            SavedCharacter customer = Customer(90, new Stack(ItemKind.Button, 6), new Stack(ItemKind.Felt, 1));
            var disk = new PretendDisk();
            new Saves(disk).Save(customer, ThatEvening);
            Pc reed = Joined(1, 171.5f, customer);
            Assert.AreEqual(ResidentAct.Housed, Walker.Act);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
            Becomes(OnGround(174, 1), default);
            Assert.IsFalse(Card(170).IsRoom);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Swap(10, ItemKind.Felt, reed.Body)));
            Assert.AreEqual(Refusal.None, Buys(reed));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 3));
            Assert.AreEqual(1, reed.Guest.Counter.Rows.Count);
            Leave(reed);
            Reopen();
            // A lost line left the old character file. The reopened World kept the trades.
            reed = Joined(1, 171.5f, new Saves(disk).OpenCharacter(customer.Id).It);
            Assert.AreEqual((69, 0, 2), (Coins(reed), HostsBag(reed).CountOf(ItemKind.Button),
                HostsBag(reed).CountOf(ItemKind.Felt)));
            Assert.AreEqual(Refusal.ShopShut, Buys(reed));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
            Assert.IsEmpty(reed.Guest.Counter.Rows);
            Assert.AreEqual(1, reed.Guest.Counter.PotionsToday);
            Assert.AreEqual(Refusal.None, Buys(reed));
        }

        [Test]
        public void LiveCrumbAnOpenDuringAStepStopsTheWalkUntilTheHostLeaves()
        {
            House(170);
            AtTheLamp();
            Pc wick = JoinedHere(1, CrumbAt, Customer(30));
            Play(10.1);
            Assert.AreEqual(OnGround(164), Walker.Next);
            wick.Guest.OpenShop(BakerKind, wick.Body);
            Assert.IsTrue(wick.Guest.Counter.IsOpen);
            Play(2);
            Assert.IsNull(Walker.Next);
            Assert.AreEqual(Baker, Walker.Feet);
            host.Disconnect(wick.Player);
            pcs.Remove(wick);
            PlayATick();
            Assert.AreEqual((Baker, OnGround(164), now), (Walker.Feet, Walker.Next.Value, Walker.Since));
            Play(3);
            Assert.AreEqual(ResidentAct.Housed, Walker.Act);
        }

        [Test]
        public void LiveCrumbTheGroundCanStillCauseAFallDuringASale()
        {
            (Pc wick, Pc reed) = BothAtTheBaker();
            byte[] sale = Held(reed, reed.Guest.Sell(10, 5, reed.Body));
            for (int x = LampX - 1; x <= LampX + 1; x++)
                Becomes(OnGround(x, 1), new Block(BlockKind.Stone));
            PlayATick();
            Assert.AreEqual(ResidentAct.Fallen, Walker.Act);
            Assert.AreEqual(ShopClosed.ResidentHit, wick.Guest.Counter.Why);
            host.Hear(reed.Player, sale);
            Play(0.5);
            Assert.AreEqual(ShopClosed.ResidentHit, reed.Guest.Counter.Why);
            Assert.AreEqual(Refusal.ShopShut, (Refusal)reed.ToGuest.Sent.Last(bytes => bytes[0] == TellsAnswer)[5]);
            Assert.AreEqual((100, 5), (Coins(reed), HostsBag(reed)[10].Count));
        }

        [Test]
        public void LiveCrumbNoFootingShutsForBothEvenBetweenTicks()
        {
            (Pc wick, Pc reed) = BothAtTheBaker();
            int before = reed.ToGuest.Sent.Count;
            Becomes(OnGround(LampX, -1), default);
            wick.Guest.Sell(10, 12, wick.Body);
            Assert.AreEqual(100, Coins(wick));
            Assert.AreEqual(ShopClosed.Away, wick.Guest.Counter.Why);
            Assert.AreEqual(1, Told(reed, TellsCounter, before));
            Play(0.4);
            Assert.AreEqual(ShopClosed.Away, reed.Guest.Counter.Why);
        }

        [Test]
        public void LiveCrumbVanishingWithoutANoticeClosesBothOnce()
        {
            (Pc wick, Pc reed) = BothAtTheBaker();
            int before = reed.ToGuest.Sent.Count;
            host.Counters = _ => null;
            Play(0.5);
            Assert.AreEqual(ShopClosed.Away, wick.Guest.Counter.Why);
            Assert.AreEqual(ShopClosed.Away, reed.Guest.Counter.Why);
            Assert.AreEqual(1, Told(reed, TellsCounter, before));
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void LiveCrumbAllFourTradesRecheckTheGroundBeforeTheNextTick(int trade)
        {
            AtTheLamp();
            Pc reed = Joined(1, CrumbAt, Customer(100, new Stack(ItemKind.Button, 6), new Stack(ItemKind.Felt, 1)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 1));
            SoldRow sold = reed.Guest.Counter.Rows.Single();
            byte[] request = Held(reed, trade switch
            {
                0 => reed.Guest.Buy(ItemKind.RestPotion, reed.Body),
                1 => reed.Guest.Sell(10, 1, reed.Body),
                2 => reed.Guest.Swap(10, ItemKind.Felt, reed.Body),
                _ => reed.Guest.TakeBack(sold, reed.Body)
            });
            int before = reed.ToGuest.Sent.Count;
            Becomes(OnGround(LampX, -1), default);
            host.Hear(reed.Player, request);
            Assert.AreEqual(Refusal.ShopShut, (Refusal)reed.ToGuest.Sent.Last(bytes => bytes[0] == TellsAnswer)[5]);
            Assert.AreEqual(1, Told(reed, TellsCounter, before));
            Assert.AreEqual((103, 5, 1), (Coins(reed), HostsBag(reed)[10].Count, HostsBag(reed)[11].Count));
            Play(0.4);
            Assert.AreEqual(sold, reed.Guest.Counter.Rows.Single());
            Assert.AreEqual(ShopClosed.Away, reed.Guest.Counter.Why);
            AssertAsTold(reed);
        }

        [Test]
        public void LiveCrumbAnotherShopDoesNotHoldTheBaker()
        {
            AtTheLamp();
            Pc wick = JoinedHere(1, CrumbAt, With());
            var live = host.Counters;
            host.Counters = kind => kind == ResidentKind.Peg ? new Body(CrumbAt, Ground + 1, 1, 2) : live(kind);
            wick.Guest.OpenShop(ResidentKind.Peg, wick.Body);
            Assert.IsTrue(wick.Guest.Counter.IsOpen);
            House(170);
            Play(13);
            Assert.AreEqual(ResidentAct.Housed, Walker.Act);
            Assert.IsTrue(wick.Guest.Counter.IsOpen);
        }

        [Test]
        public void LiveCrumbCannotTradeWhileClimbingOrTakeDamageWhileAsleep()
        {
            Pc wick = BakersShaft();
            Assert.IsFalse(host.ResidentHurt(BakerKind, 1));
            Play(1.1);
            Assert.AreEqual(ResidentAct.ToLamp, Walker.Act);
            Assert.Greater(Walker.Feet.Y, Ground);
            Assert.IsNull(host.Counters(BakerKind));
            wick.Guest.OpenShop(BakerKind, wick.Body);
            Assert.IsFalse(wick.Guest.Counter.IsOpen);
        }

        [Test]
        public void LiveCrumbOnlyTheLastShopClosingAllowsANewStep()
        {
            (Pc wick, Pc reed) = BothAtTheBaker();
            House(170);
            Leave(reed);
            Play(0.6);
            Assert.IsTrue(wick.Guest.Counter.IsOpen);
            Assert.IsNull(Walker.Next);
            Assert.AreEqual(Baker, Walker.Feet);
            wick.Guest.CloseShop(wick.Body);
            PlayATick();
            Assert.IsNull(Walker.Next);
            Play(10.1);
            Assert.AreEqual(OnGround(164), Walker.Next);
        }

        [Test]
        public void LiveCrumbAnOpenSentAtTheLampCannotCatchUpAfterTheMove()
        {
            AtTheLamp();
            Pc reed = Joined(1, CrumbAt, Customer(30));
            byte[] open = Held(reed, reed.Guest.OpenShop(BakerKind, reed.Body));
            House(170);
            Play(13);
            Assert.AreEqual(OnGround(171), Walker.Feet);
            host.Hear(reed.Player, open);
            Play(0.5);
            Assert.AreEqual(Refusal.TooFar, (Refusal)reed.ToGuest.Sent.Last(bytes => bytes[0] == TellsAnswer)[5]);
            Assert.IsFalse(reed.Guest.Counter.IsOpen);
            reed.Body = new Body(171.5f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(reed.Player, reed.Body);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
            Assert.AreEqual(Refusal.None, Buys(reed));
        }

        [TestCase(60, 1)]
        [TestCase(60.1, 0)]
        public void LiveCrumbASecondHitDoesNotExtendTheMinute(double elapsed, int rows)
        {
            AtTheLamp();
            Pc wick = JoinedHere(1, CrumbAt, Customer(0, new Stack(ItemKind.Button, 12)));
            host.Tick(100);
            wick.Guest.OpenShop(BakerKind, wick.Body);
            wick.Guest.Sell(10, 12, wick.Body);
            Assert.IsTrue(host.ResidentHurt(BakerKind, 1));
            Assert.AreEqual(1, wick.Guest.Counter.Rows.Count);
            host.Tick(130);
            Assert.IsTrue(host.ResidentHurt(BakerKind, 1));
            host.Tick(100 + elapsed);
            wick.Guest.OpenShop(BakerKind, wick.Body);
            Assert.IsTrue(wick.Guest.Counter.IsOpen);
            Assert.AreEqual(rows, wick.Guest.Counter.Rows.Count);
        }

        [Test]
        public void LiveCrumbBeingSentHomeClosesBeforeAnyoneHearsTheNews()
        {
            House(170);
            AtTheLamp();
            Pc reed = Joined(1, 171.5f);
            Assert.AreEqual(ResidentAct.Housed, Walker.Act);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
            int before = reed.ToGuest.Sent.Count;
            host.ResidentUnavailable += who => Assert.AreEqual(1, Told(reed, TellsCounter, before));
            host.SetBoss(NearBaker(171));
            Assert.AreEqual(1, Told(reed, TellsCounter, before));
            Play(0.5);
            Assert.AreEqual(ShopClosed.SentHome, reed.Guest.Counter.Why);
            Assert.AreEqual(Refusal.TooFar, Asked(reed, reed.Guest.OpenShop(BakerKind, reed.Body)));
        }
    }
}
