using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The counter of the Night's stall, and when the Night opened (#98, slice 2R-5;
    /// docs/sandbox/ticket-night-of-lost-things.md, sections 5 and 6), with The Other Boot on it
    /// (2S-5, docs/sandbox/ticket-boot.md, section 6).
    /// </summary>
    public sealed class WorldStallTests
    {
        private const double Tick = 0.05;
        private const int Ground = 190;
        private const ItemKind Sold = ItemKind.OtherBoot;
        private static readonly DateTime Evening = new DateTime(2026, 12, 28, 21, 0, 0, DateTimeKind.Utc);
        private static readonly Area Plot = new Area(100, Ground, WorldNight.PlotWidth, WorldNight.PlotHeight);

        private sealed class Pc
        {
            public int Player;
            public SavedCharacter Character;
            public WorldGuest Guest;
            public PretendLine ToHost, ToGuest;
            public Body Body;
            public readonly List<Refusal> Refused = new List<Refusal>();
        }

        private SavedWorld saved;
        private WorldHost host;
        private double now;
        private readonly List<Pc> pcs = new List<Pc>();

        // ---- The Night. All come before it opens.

        private void Begins(int worldNumber = 5)
        {
            pcs.Clear();
            now = 0;
            var world = new World(240, 240) { SkyFrom = 210 };
            for (int y = Ground - 3; y <= Ground; y++)
                for (int x = 0; x < world.Width; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            saved = new SavedWorld(new Guid(worldNumber, 0, 0, new byte[8]), "Old Harbour", world);
            Hosts();
            saved.Bosses.IsBeaten(Hush.Number);
        }

        private void Hosts() => host = new WorldHost(saved, stallPlot: Plot);

        private void Opens()
        {
            Step(WorldClock.DayLasts + WorldClock.BrightLasts - saved.Clock.Time);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
            Play(0.5);
        }

        private static Bag With(int tickets)
        {
            Bag bag = Bag.ToStartWith();
            if (tickets > 0)
                bag.Put(20, new Stack(ItemKind.ClaimTicket, tickets));
            return bag;
        }

        // Every place but the tools' and that of the tickets holds a brick.
        private static Bag Full(int tickets)
        {
            Bag bag = With(tickets);
            for (int place = 1; place < Bag.Places; place++)
                if (place != 20)
                    bag.Put(place, new Stack(ItemKind.Brick, 1));
            return bag;
        }

        private Pc JoinedHere(int player, Bag bag)
        {
            var pc = new Pc { Player = player, Body = BodyAt(15), Character = new SavedCharacter(Guid.NewGuid(), $"Host{player}", bag) };
            pc.Guest = host.JoinHere(player, pc.Character, pc.Body);
            pc.Guest.HostRefused += pc.Refused.Add;
            pcs.Add(pc);
            return pc;
        }

        private Pc Joined(int player, Bag bag) => Joined(player, new SavedCharacter(Guid.NewGuid(), $"Player{player}", bag));

        private Pc Joined(int player, SavedCharacter who, double wait = 3)
        {
            var pc = new Pc { Player = player, Body = BodyAt(15), Character = who };
            pc.ToHost = new PretendLine(100 + player, bytes => host.Hear(player, bytes));
            pc.ToGuest = new PretendLine(150 + player, bytes => pc.Guest.Hear(bytes));
            pc.Guest = new WorldGuest(pc.Character, bytes => pc.ToHost.Send(now, bytes));
            pc.Guest.HostRefused += pc.Refused.Add;
            host.Connect(player, bytes => pc.ToGuest.Send(now, bytes));
            host.See(player, pc.Body);
            pcs.Add(pc);
            pc.Guest.Join();
            Play(wait);
            Assert.IsTrue(pc.Guest.IsIn);
            return pc;
        }

        // Save the visit while the buyer can still hear the Host acknowledge it.
        private SavedCharacter Leaves(Pc buyer, out Saves worldFiles)
        {
            worldFiles = new Saves(new PretendDisk());
            worldFiles.Save(saved, Evening);
            Play(0.6);
            Assert.AreNotEqual(Guid.Empty, buyer.Character.Visit);
            host.Disconnect(buyer.Player);
            pcs.Remove(buyer);

            var files = new Saves(new PretendDisk());
            files.Save(buyer.Character, Evening);
            files.Close(buyer.Character);
            return files.OpenCharacter(buyer.Character.Id).It;
        }

        private static Body BodyAt(float at) => new Body(Plot.X + at, Ground + 1.5f, 0.8f, 0.8f);

        private void Goes(Pc pc, float at)
        {
            pc.Body = BodyAt(at);
            host.See(pc.Player, pc.Body);
        }

        private void Step(double passed)
        {
            now += passed;
            saved.Clock.Passes(passed);
            foreach (Pc pc in pcs)
                pc.ToHost?.Deliver(now);
            host.Tick(now);
            foreach (Pc pc in pcs)
                pc.ToGuest?.Deliver(now);
        }

        private void Play(double seconds)
        {
            for (double end = now + seconds; now + 1e-9 < end;)
                Step(Math.Min(Tick, end - now));
        }

        // None if it was bought.
        private Refusal Buys(Pc pc, ItemKind kind = Sold)
        {
            pc.Refused.Clear();
            Assert.AreEqual(Refusal.None, pc.Guest.BuyStall(kind, pc.Body), "nothing was sent");
            Play(0.6);
            return pc.Refused.SingleOrDefault();
        }

        // On both PCs.
        private void Has(Pc pc, int things, int tickets)
        {
            Bag bag = host.WhoIs(pc.Player).Bag;
            Assert.AreEqual((things, tickets), (bag.CountOf(Sold), bag.CountOf(ItemKind.ClaimTicket)), $"player {pc.Player}");
            CollectionAssert.AreEqual(bag.Pack(), pc.Character.Bag.Pack(), $"player {pc.Player}");
        }

        private Pc AtTheStall(Bag bag)
        {
            Begins();
            JoinedHere(1, With(0));
            Pc reed = Joined(2, bag);
            Opens();
            return reed;
        }

        // ---- Buying

        [TestCase(9, Refusal.TooFewTickets, 0, 9)]
        [TestCase(10, Refusal.None, 1, 0)]
        [TestCase(23, Refusal.None, 1, 13)]
        public void ItCostsTenTickets(int tickets, Refusal answer, int things, int left)
        {
            Pc reed = AtTheStall(With(tickets));
            Assert.AreEqual(answer, Buys(reed));
            Has(reed, things, left);
        }

        [Test]
        public void TicketsInSeveralPilesCountTogether()
        {
            Bag bag = With(4);
            bag.Put(30, new Stack(ItemKind.ClaimTicket, 3));
            bag.Put(40, new Stack(ItemKind.ClaimTicket, 5));
            Pc reed = AtTheStall(bag);
            Assert.AreEqual(Refusal.None, Buys(reed));
            Has(reed, 1, 2);
        }

        [Test]
        public void TheTicketsThatArePaidMakeRoomInAFullBag()
        {
            Pc reed = AtTheStall(Full(10));
            Assert.AreEqual(Refusal.None, Buys(reed));
            Has(reed, 1, 0);
        }

        // 11 and 4 in a full bag: only if the 4 go first is there a place.
        [TestCase(12)]
        [TestCase(35)]
        public void TheSmallestPileIsPaidFirstAlsoAFavourite(int small)
        {
            Bag bag = Full(11);
            bag.Put(small, new Stack(ItemKind.ClaimTicket, 4), favourite: true);
            Pc reed = AtTheStall(bag);
            Assert.AreEqual(Refusal.None, Buys(reed));
            Has(reed, 1, 5);
            Assert.AreEqual(Sold, host.WhoIs(2).Bag[small].Kind);
            Assert.IsFalse(host.WhoIs(2).Bag.IsFavourite(small));
        }

        [Test]
        public void WithoutRoomNothingIsPaid()
        {
            Pc reed = AtTheStall(Full(11));
            Assert.AreEqual(Refusal.NoRoom, Buys(reed));
            Has(reed, 0, 11);
            Assert.IsEmpty(host.WhoIs(2).Owed.Things);
        }

        [Test]
        public void TheSameRequestTwiceIsPaidOnceAndANewOneIsSoldOut()
        {
            Pc reed = AtTheStall(With(30));
            Assert.AreEqual(Refusal.None, Buys(reed));
            byte[] asked = reed.ToHost.Sent.Last(message => message[0] == 202);
            host.Hear(2, asked);
            host.Hear(2, asked);
            Play(0.6);
            Has(reed, 1, 20);
            Assert.AreEqual(Refusal.SoldOut, reed.Guest.BuyStall(Sold, reed.Body), "their own PC knows it");
            Play(0.6);
            Has(reed, 1, 20);
        }

        // ---- One for each player in a Night. The Host has the last word: these two are on their way before anybody hears.

        [Test]
        public void TwoOfOnePlayerInOneStepAreOneAndItIsSaidBeforeTheirTickets()
        {
            Pc reed = AtTheStall(With(10));
            Assert.AreEqual(Refusal.None, reed.Guest.BuyStall(Sold, reed.Body));
            Assert.AreEqual(Refusal.None, reed.Guest.BuyStall(Sold, reed.Body));
            Play(0.6);
            Assert.AreEqual(new[] { Refusal.SoldOut }, reed.Refused.ToArray());
            Has(reed, 1, 0);
        }

        [Test]
        public void ItIsSoldOutForWhoeverBoughtAndOnAllPcsAtOnce()
        {
            Begins();
            Pc wick = JoinedHere(1, With(20)), reed = Joined(2, With(20)), far = Joined(3, With(0));
            Goes(far, WorldNight.PlotWidth + WorldNight.SyncRange + 5);
            Opens();
            Assert.IsFalse(reed.Guest.IsSoldOut(Sold));
            Assert.AreEqual(Refusal.None, Buys(reed));
            Assert.IsTrue(reed.Guest.IsSoldOut(Sold));
            Assert.IsFalse(reed.Guest.IsSoldOut(ItemKind.LampOil));
            Assert.IsFalse(wick.Guest.IsSoldOut(Sold), "a friend has their own");
            CollectionAssert.AreEqual(new[] { (2, Sold) }, wick.Guest.Night.Sold);
            CollectionAssert.AreEqual(new[] { (2, Sold) }, far.Guest.Night.Sold, "where the lost things are too far off to be told of");
            Assert.AreEqual(Refusal.None, Buys(wick));
            Has(wick, 1, 10);
            Has(reed, 1, 10);
        }

        [Test]
        public void GivingItAwayOrPuttingItInAChestGivesNoSecond()
        {
            Begins();
            Pc wick = JoinedHere(1, With(20));
            Opens();
            Assert.AreEqual(Refusal.None, wick.Guest.BuyStall(Sold, wick.Body));
            Bag bag = host.WhoIs(1).Bag;
            bag.Put(Enumerable.Range(1, Bag.Places - 1).First(place => bag[place].Kind == Sold), default);
            // The Host answers this one: they hear of the first with the next step.
            Assert.AreEqual(Refusal.None, wick.Guest.BuyStall(Sold, wick.Body));
            Assert.AreEqual(new[] { Refusal.SoldOut }, wick.Refused.ToArray());
            Has(wick, 0, 10);
        }

        // Whoever comes under the number of somebody who left is somebody else.
        [Test]
        public void LeavingAndComingBackGivesNoSecondAndTheNumberOfOneWhoLeftSaysNothing()
        {
            Pc reed = AtTheStall(With(30));
            Assert.AreEqual(Refusal.None, Buys(reed));
            SavedCharacter bought = Leaves(reed, out _);
            Pc other = Joined(2, With(10));
            Assert.IsFalse(other.Guest.IsSoldOut(Sold));
            Assert.AreEqual(Refusal.None, Buys(other));
            Pc again = Joined(3, bought);
            Assert.IsTrue(again.Guest.IsSoldOut(Sold), "it comes with the welcome");
            Assert.AreEqual(Refusal.SoldOut, again.Guest.BuyStall(Sold, again.Body));
            Assert.AreEqual(20, host.WhoIs(3).Bag.CountOf(ItemKind.ClaimTicket));
        }

        [Test]
        public void APlayerFarAwaySeesTheBuyerLeaveAndReturnUnderAnotherNumber()
        {
            Begins();
            JoinedHere(1, With(0));
            Pc buyer = Joined(2, With(20)), far = Joined(3, With(0));
            Goes(far, WorldNight.PlotWidth + WorldNight.SyncRange + 5);
            Opens();
            // No news of a pair may incidentally refresh the stall during either change of player.
            Assert.IsTrue(host.ClearNightPair(host.Night.Twins[0].PairId));
            Assert.AreEqual(Refusal.None, Buys(buyer));
            CollectionAssert.AreEqual(new[] { (2, Sold) }, far.Guest.Night.Sold);

            SavedCharacter bought = Leaves(buyer, out _);
            Play(0.4);
            Assert.IsEmpty(far.Guest.Night.Sold, "the buyer left");
            Pc newcomer = Joined(2, new SavedCharacter(Guid.NewGuid(), "Newcomer", With(10)), wait: 0.5);
            Assert.IsFalse(newcomer.Guest.IsSoldOut(Sold));
            Assert.IsEmpty(far.Guest.Night.Sold, "somebody else has that number");
            host.Disconnect(2);
            pcs.Remove(newcomer);

            // No increase in the peak, and no new pair to send everybody the stall again.
            Pc again = Joined(4, bought, wait: 0.5);
            Assert.IsEmpty(host.Night.Twins);
            Assert.IsTrue(again.Guest.IsSoldOut(Sold));
            CollectionAssert.AreEqual(new[] { (4, Sold) }, far.Guest.Night.Sold);
        }

        [Test]
        public void OneCharacterCanBuyOnceInEachWorldAndNoMoreOnReturning()
        {
            Pc buyer = AtTheStall(With(30));
            Assert.AreEqual(Refusal.None, Buys(buyer));
            Has(buyer, 1, 20);
            SavedCharacter traveller = Leaves(buyer, out Saves first);
            Guid home = saved.Id;
            first.Close(saved);

            Begins(worldNumber: 6);
            JoinedHere(1, With(0));
            buyer = Joined(2, traveller);
            Opens();
            Assert.AreEqual(Refusal.None, Buys(buyer));
            Assert.AreEqual(Refusal.SoldOut, buyer.Guest.BuyStall(Sold, buyer.Body));
            Has(buyer, 2, 10);
            traveller = Leaves(buyer, out _);

            saved = first.OpenWorld(home).It;
            pcs.Clear();
            now = 0;
            Hosts();
            JoinedHere(1, With(0));
            buyer = Joined(3, traveller);
            Assert.AreEqual(Refusal.SoldOut, buyer.Guest.BuyStall(Sold, buyer.Body));
            Has(buyer, 2, 10);
        }

        // The World's clock is already in the next day, and the Host has not made a step since: it is still this Night.
        [Test]
        public void AtTheFirstMomentOfTheMorningItIsStillSoldOut()
        {
            Begins();
            Pc wick = JoinedHere(1, With(30));
            Opens();
            Assert.AreEqual(Refusal.None, wick.Guest.BuyStall(Sold, wick.Body));
            saved.Clock.Passes(2 * WorldClock.DayLasts + 0.01 - saved.Clock.Time);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
            Assert.AreEqual(Refusal.None, wick.Guest.BuyStall(Sold, wick.Body));
            Assert.AreEqual(new[] { Refusal.SoldOut }, wick.Refused.ToArray());
        }

        [Test]
        public void TheNextNightHasOneForEachAgain()
        {
            Pc reed = AtTheStall(With(20));
            Assert.AreEqual(Refusal.None, Buys(reed));
            for (int day = 0; day < 100 && (day == 0 || host.Night.Phase != NightPhase.Open); day++)
            {
                Step((saved.Clock.Day + 1) * WorldClock.DayLasts + 100 - saved.Clock.Time);
                Assert.AreEqual(NightPhase.None, host.Night.Phase);
                Step(WorldClock.BrightLasts - saved.Clock.IntoDay);
            }
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
            Play(0.5);
            Assert.IsFalse(reed.Guest.IsSoldOut(Sold));
            Assert.AreEqual(Refusal.None, Buys(reed));
            Has(reed, 2, 0);
        }

        [Test]
        public void TwoBuyInOneStepAndEachPaysTheirOwn()
        {
            Begins();
            Pc wick = JoinedHere(1, With(12)), reed = Joined(2, With(10));
            Opens();
            Assert.AreEqual(Refusal.None, reed.Guest.BuyStall(Sold, reed.Body));
            Play(PretendLine.OneWay + 0.045);
            Assert.AreEqual(Refusal.None, wick.Guest.BuyStall(Sold, wick.Body));
            Play(0.6);
            Has(wick, 1, 2);
            Has(reed, 1, 0);
        }

        [Test]
        public void WhatIsSoonOrNotThereIsNotForSale()
        {
            Pc reed = AtTheStall(With(30));
            Assert.AreEqual(Refusal.NotForSale, reed.Guest.BuyStall(ItemKind.None, reed.Body));
            Assert.AreEqual(Refusal.NotForSale, Buys(reed, ItemKind.LampOil));
            Has(reed, 0, 30);
            // The Outfit piece and the Odd Glove are soon.
            Assert.AreEqual(new[] { 5, 10, 15 }, Stall.Stock.Select(one => one.Tickets).ToArray());
            Assert.AreEqual(new[] { ItemKind.None, Sold, ItemKind.None }, Stall.Stock.Select(one => one.Kind).ToArray());
            Assert.AreSame(Stall.Stock, new WorldHost(saved, stallPlot: Plot).StallStock);
        }

        [Test]
        public void OnlyTheBuyersBadLuckIsForgottenAndOnlyThatOfTheThing()
        {
            Begins();
            Pc wick = JoinedHere(1, With(9)), reed = Joined(2, With(10));
            Counter count = Counter.Mob(Sold), other = Counter.Mob(ItemKind.ReturnedPost);
            foreach (Pc pc in pcs)
                foreach (Counter one in new[] { count, count, other })
                    host.WhoIs(pc.Player).Finds.BadLuck.Happens(new Odds(0, 1), one, new Rolls(new Random(1).Next), 0);
            Opens();
            Assert.AreEqual(Refusal.TooFewTickets, Buys(wick));
            Assert.AreEqual(Refusal.None, Buys(reed));
            BadLuck Of(int player) => host.WhoIs(player).Finds.BadLuck;
            Assert.AreEqual((0, 1, 2, 1), (Of(2).Misses(count), Of(2).Misses(other), Of(1).Misses(count), Of(1).Misses(other)));
            Assert.AreEqual((0, 1), (reed.Character.Finds.BadLuck.Misses(count), reed.Character.Finds.BadLuck.Misses(other)));
        }

        // ---- Where and when

        [TestCase(12f, Refusal.None)]
        [TestCase(18f, Refusal.None)]
        [TestCase(11.8f, Refusal.TooFar)]
        [TestCase(18.2f, Refusal.TooFar)]
        public void ItIsThreeBlocksFromTheMiddleOfTheCounter(float at, Refusal answer)
        {
            Pc reed = AtTheStall(With(10));
            Goes(reed, at);
            Play(0.3);
            Assert.AreEqual(answer == Refusal.None, Stall.IsNear(Plot, reed.Body));
            Assert.AreEqual(answer, Buys(reed));
        }

        [Test]
        public void WhoeverTheHostSeesFarAwayBuysNothingAndThePageClosesPastFive()
        {
            Pc reed = AtTheStall(With(10));
            Body said = reed.Body;
            Goes(reed, -30);
            // The Host remembers for a moment where they were.
            Play(3);
            Assert.AreEqual(Refusal.None, reed.Guest.BuyStall(Sold, said));
            Play(0.6);
            Assert.AreEqual(new[] { Refusal.TooFar }, reed.Refused.ToArray());
            Has(reed, 0, 10);
            Assert.AreEqual((false, false, true), (Stall.HasLeft(Plot, BodyAt(15)), Stall.HasLeft(Plot, BodyAt(20)), Stall.HasLeft(Plot, BodyAt(20.1f))));
        }

        [Test]
        public void ItIsShutBeforeTheNightAndFromTheMorningOn()
        {
            Begins();
            JoinedHere(1, With(0));
            Pc reed = Joined(2, With(20));
            Assert.AreEqual(Refusal.ShopShut, reed.Guest.BuyStall(Sold, reed.Body));
            Opens();
            Step(2 * WorldClock.DayLasts - 0.04 - saved.Clock.Time);
            // They ask in the Night, and it is morning when the Host hears it.
            Assert.AreEqual(Refusal.None, reed.Guest.BuyStall(Sold, reed.Body));
            Step(0.05);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.IsEmpty(reed.Refused);
            Play(0.6);
            Assert.AreEqual(new[] { Refusal.ShopShut }, reed.Refused.ToArray());
            Has(reed, 0, 20);
            Assert.AreEqual(Refusal.ShopShut, reed.Guest.BuyStall(Sold, reed.Body));
        }

        [Test]
        public void WhoeverHealsOrHasFallenBuysNothing()
        {
            Pc reed = AtTheStall(With(10));
            host.Hurt(2, 20, HurtFrom.NoArmourHelps);
            host.GiveLight(2, 99);
            Play(0.5);
            reed.Guest.Heal(reed.Body);
            Assert.AreEqual(Refusal.NotYet, Buys(reed));
            Play(3);
            Assert.IsTrue(host.Hurt(2, 9999, HurtFrom.NoArmourHelps));
            Play(0.5);
            Assert.AreEqual(Refusal.TooFast, Buys(reed));
            Has(reed, 0, 10);
        }

        // ---- When it opened

        [Test]
        public void EverybodyHearsWhenItOpenedAndWhoeverJoinsAtOnceStillSeesTheStart()
        {
            Begins();
            Pc wick = JoinedHere(1, With(0)), reed = Joined(2, With(0));
            Assert.IsNull(reed.Guest.Night.OpenedAt);
            Step(WorldClock.DayLasts + WorldClock.BrightLasts - saved.Clock.Time);
            double opened = now;
            Pc late = Joined(3, With(0));
            foreach (Pc pc in new[] { wick, reed, late })
                Assert.AreEqual(opened, pc.Guest.Night.OpenedAt, $"player {pc.Player}");
            Assert.IsTrue(late.Guest.Night.ShowsStart(now));
            Assert.IsTrue(late.Guest.Night.ShowsStart(opened + 9.9));
            Assert.IsFalse(late.Guest.Night.ShowsStart(opened + 10));
            Play(8);
            Assert.AreEqual(opened, reed.Guest.Night.OpenedAt);
            Step(2 * WorldClock.DayLasts - saved.Clock.Time);
            Play(0.5);
            Assert.IsNull(reed.Guest.Night.OpenedAt);
            Assert.IsFalse(reed.Guest.Night.ShowsStart(now));
        }

        [Test]
        public void InAnOpenedWorldItBeganLongAgoAndTheStallIsOpenButSoldOutForWhoeverBought()
        {
            Pc reed = AtTheStall(With(20));
            Assert.AreEqual(Refusal.None, Buys(reed));
            SavedCharacter bought = Leaves(reed, out Saves worldFiles);
            worldFiles.Close(saved);
            saved = worldFiles.OpenWorld(saved.Id).It;
            pcs.Clear();
            now = 0;
            Hosts();
            JoinedHere(1, With(0));
            reed = Joined(2, With(10));
            Assert.AreEqual(NightPhase.Open, reed.Guest.Night.Phase);
            Assert.IsNull(reed.Guest.Night.OpenedAt);
            Assert.IsFalse(reed.Guest.Night.ShowsStart(now), "the Host's clock begins anew");
            Assert.AreEqual(Refusal.None, Buys(reed));
            Has(reed, 1, 0);
            Pc again = Joined(3, bought);
            Assert.IsTrue(again.Guest.IsSoldOut(Sold));
            Assert.AreEqual(Refusal.SoldOut, again.Guest.BuyStall(Sold, again.Body));
        }
    }
}
