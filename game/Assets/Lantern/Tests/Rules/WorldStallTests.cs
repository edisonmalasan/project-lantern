using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The counter of the Night's stall, and when the Night opened (#98, slice 2R-5;
    /// docs/sandbox/ticket-night-of-lost-things.md, sections 5 and 6). The stall sells something else than it will in play.
    /// </summary>
    public sealed class WorldStallTests
    {
        private const double Tick = 0.05;
        private const int Ground = 190, Price = 10;
        // It has a count of bad luck, as The Other Boot will.
        private const ItemKind Sold = ItemKind.ReturnedPost;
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

        private void Begins()
        {
            pcs.Clear();
            now = 0;
            var world = new World(240, 240) { SkyFrom = 210 };
            for (int y = Ground - 3; y <= Ground; y++)
                for (int x = 0; x < world.Width; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            saved = new SavedWorld(new Guid(5, 0, 0, new byte[8]), "Old Harbour", world);
            Hosts();
            saved.Bosses.IsBeaten(Hush.Number);
        }

        private void Hosts() => host = new WorldHost(saved, stallPlot: Plot)
        {
            StallStock = new[] { new StallGood(ItemKind.None, 5), new StallGood(Sold, Price), new StallGood(ItemKind.None, 15) }
        };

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

        private Pc Joined(int player, Bag bag)
        {
            var pc = new Pc { Player = player, Body = BodyAt(15), Character = new SavedCharacter(Guid.NewGuid(), $"Player{player}", bag) };
            pc.ToHost = new PretendLine(100 + player, bytes => host.Hear(player, bytes));
            pc.ToGuest = new PretendLine(150 + player, bytes => pc.Guest.Hear(bytes));
            pc.Guest = new WorldGuest(pc.Character, bytes => pc.ToHost.Send(now, bytes));
            pc.Guest.HostRefused += pc.Refused.Add;
            host.Connect(player, bytes => pc.ToGuest.Send(now, bytes));
            host.See(player, pc.Body);
            pcs.Add(pc);
            pc.Guest.Join();
            Play(3);
            Assert.IsTrue(pc.Guest.IsIn);
            return pc;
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
        public void TheSameRequestTwiceIsPaidOnceAndANewOneAgain()
        {
            Pc reed = AtTheStall(With(30));
            Assert.AreEqual(Refusal.None, Buys(reed));
            byte[] asked = reed.ToHost.Sent.Last(message => message[0] == 202);
            host.Hear(2, asked);
            host.Hear(2, asked);
            Play(0.6);
            Has(reed, 1, 20);
            Assert.AreEqual(Refusal.None, Buys(reed));
            Has(reed, 2, 10);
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
            // As it is until 2S: three places, and all are soon.
            Assert.AreEqual(new[] { 5, 10, 15 }, Stall.Stock.Select(one => one.Tickets).ToArray());
            Assert.IsFalse(Stall.Stock.Any(one => one.IsOnSale));
            Assert.AreSame(Stall.Stock, new WorldHost(saved, stallPlot: Plot).StallStock);
        }

        [Test]
        public void OnlyTheBuyersBadLuckIsForgottenAndOnlyThatOfTheThing()
        {
            Begins();
            Pc wick = JoinedHere(1, With(9)), reed = Joined(2, With(10));
            Counter count = Counter.Mob(Sold), other = Counter.Mob(ItemKind.FeltSoles);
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
        public void InAnOpenedWorldItBeganLongAgoAndTheStallIsOpen()
        {
            Pc reed = AtTheStall(With(10));
            var disk = new PretendDisk();
            new Saves(disk).Save(saved, Evening);
            saved = new Saves(disk).OpenWorld(saved.Id).It;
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
        }
    }
}
