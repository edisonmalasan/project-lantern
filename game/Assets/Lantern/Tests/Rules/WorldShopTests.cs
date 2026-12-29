using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Crumb's shop, slices 2 to 4 of docs/sandbox/ticket-shop.md. A test says where Crumb stands.
    public sealed partial class WorldMessagesTests
    {
        private const byte AsksShop = 57, TellsCounter = 135, TellsCharacter = 74, TellsBag = 69, TellsAnswer = 71;
        private const float CrumbAt = 163.5f;
        private int forged;

        // The players of these tests stand 3.0 Blocks to its left.
        private void CrumbStands() => host.Counters = who =>
            who == ResidentKind.Crumb ? new Body(CrumbAt, Ground + 0.4f, 1, 2) : (Body?)null;

        private static SavedCharacter Customer(int coins, params Stack[] stacks)
        {
            SavedCharacter character = With(stacks);
            character.Coins = coins;
            return character;
        }

        // Every place of the bag but the tools' holds a brick, then these.
        private static SavedCharacter FullBag(int coins, params Stack[] last)
        {
            var bag = Bag.ToStartWith();
            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, new Stack(ItemKind.Brick, 1));
            for (int i = 0; i < last.Length; i++)
                bag.Put(10 + i, last[i]);
            return new SavedCharacter(Guid.NewGuid(), "Reed", bag) { Coins = coins };
        }

        private Pc AtCrumb(SavedCharacter character, int player = 1)
        {
            CrumbStands();
            Pc pc = Joined(player, character: character);
            Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.OpenShop(ResidentKind.Crumb, pc.Body)));
            return pc;
        }

        private Refusal Asked(Pc pc, Refusal sent)
        {
            Assert.AreEqual(Refusal.None, sent, "nothing was sent");
            Play(0.5);
            return (Refusal)pc.ToGuest.Sent.Last(message => message[0] == TellsAnswer)[5];
        }

        private Refusal Buys(Pc pc, ItemKind kind = ItemKind.RestPotion) => Asked(pc, pc.Guest.Buy(kind, pc.Body));

        private Refusal Sells(Pc pc, int place, int count) => Asked(pc, pc.Guest.Sell(place, count, pc.Body));

        private int Coins(Pc pc) => host.WhoIs(pc.Player).Coins;

        private static int Told(Pc pc, byte kind, int since = 0) => pc.ToGuest.Sent.Skip(since).Count(message => message[0] == kind);

        private void AssertAsTold(Pc pc)
        {
            Assert.AreEqual(Coins(pc), pc.Character.Coins);
            CollectionAssert.AreEqual(HostsBag(pc).Pack(), pc.Character.Bag.Pack());
            CollectionAssert.AreEqual(host.WhoIs(pc.Player).Known, pc.Character.Known);
        }

        // What their PC would send, held back.
        private byte[] Held(Pc pc, Refusal sent)
        {
            Assert.AreEqual(Refusal.None, sent);
            byte[] message = pc.ToHost.Sent.Last();
            pc.ToHost.Cut();
            Assert.AreEqual(AsksShop, message[0]);
            return message;
        }

        // The same with a number that was not used yet, and perhaps one thing changed.
        private void Arrives(Pc pc, byte[] honest, Action<byte[]> change = null)
        {
            var copy = (byte[])honest.Clone();
            Array.Copy(BitConverter.GetBytes(1000 + ++forged), 0, copy, 3, 4);
            change?.Invoke(copy);
            host.Hear(pc.Player, copy);
        }

        private Refusal Forged(Pc pc, byte[] honest, Action<byte[]> change = null)
        {
            Arrives(pc, honest, change);
            Play(0.5);
            return (Refusal)pc.ToGuest.Sent.Last(message => message[0] == TellsAnswer)[5];
        }

        // ---- Buying

        [TestCase(41, Refusal.None, 11, 1)]
        [TestCase(30, Refusal.None, 0, 1)]
        [TestCase(29, Refusal.TooFewCoins, 29, 0)]
        public void ARestPotionIsBoughtForThirty(int coins, Refusal answer, int left, int potions)
        {
            Pc reed = AtCrumb(Customer(coins));
            Assert.AreEqual(answer, Buys(reed));
            Assert.AreEqual((left, potions), (Coins(reed), HostsBag(reed).CountOf(ItemKind.RestPotion)));
            Assert.AreEqual(potions, reed.Guest.Counter.PotionsToday);
            AssertAsTold(reed);
        }

        [Test]
        public void WithoutRoomNothingIsBoughtAndAStartedPileIsRoom()
        {
            Pc reed = AtCrumb(FullBag(30));
            Assert.AreEqual(Refusal.NoRoom, Buys(reed));
            Assert.AreEqual((30, 0, 0), (Coins(reed), reed.Guest.Counter.PotionsToday, host.WhoIs(1).Owed.Things.Count));
            Pc wick = AtCrumb(FullBag(30, new Stack(ItemKind.RestPotion, 98)), 2);
            Assert.AreEqual(Refusal.None, Buys(wick));
            Assert.AreEqual((0, 99), (Coins(wick), HostsBag(wick).CountOf(ItemKind.RestPotion)));
        }

        [Test]
        public void ClaimTicketsHaveNoPriceHereNeitherWay()
        {
            Pc reed = AtCrumb(Customer(999, new Stack(ItemKind.ClaimTicket, 30)));
            int place = Enumerable.Range(0, Bag.Places).First(one => HostsBag(reed)[one].Kind == ItemKind.ClaimTicket);
            Assert.AreEqual(Refusal.NotForSale, Sells(reed, place, 1));
            Assert.AreEqual(Refusal.NotForSale, Sells(reed, place, 30));
            Assert.AreEqual(Refusal.NotForSale, Buys(reed, ItemKind.ClaimTicket));
            Assert.AreEqual((999, 30), (Coins(reed), HostsBag(reed).CountOf(ItemKind.ClaimTicket)));
        }

        [Test]
        public void FivePotionsADayAndNoLimitForOil()
        {
            Pc reed = AtCrumb(Customer(330));
            for (int i = 0; i < 5; i++)
                Assert.AreEqual(Refusal.None, Buys(reed));
            Assert.AreEqual(Refusal.SoldOut, Buys(reed));
            Assert.AreEqual((180, 5, 5), (Coins(reed), HostsBag(reed).CountOf(ItemKind.RestPotion), reed.Guest.Counter.PotionsToday));
            for (int i = 0; i < 7; i++)
                Assert.AreEqual(Refusal.None, Buys(reed, ItemKind.LampOil));
            Assert.AreEqual((152, 7), (Coins(reed), HostsBag(reed).CountOf(ItemKind.LampOil)));
            AssertAsTold(reed);
        }

        [Test]
        public void SoldOutComesBeforeTooFewCoinsAndCoinsBeforeRoom()
        {
            Pc reed = AtCrumb(Customer(150));
            for (int i = 0; i < 5; i++)
                Assert.AreEqual(Refusal.None, Buys(reed));
            Assert.AreEqual(Refusal.SoldOut, Buys(reed), "and no coins either");
            Pc wick = AtCrumb(FullBag(29), 2);
            Assert.AreEqual(Refusal.TooFewCoins, Buys(wick), "and no room either");
        }

        [Test]
        public void NewPotionsComeWithTheBrightAndWhoLooksHearsIt()
        {
            harbour.Clock.Passes(1439);
            Pc reed = AtCrumb(Customer(300));
            for (int i = 0; i < 5; i++)
                Assert.AreEqual(Refusal.None, Buys(reed));
            int before = reed.ToGuest.Sent.Count;
            Play(1);
            Assert.AreEqual(0, Told(reed, TellsCounter, before), "that time passes sends nothing");
            harbour.Clock.Passes(1);
            Play(0.5);
            Assert.AreEqual(1, Told(reed, TellsCounter, before));
            Assert.AreEqual(0, reed.Guest.Counter.PotionsToday);
            Assert.AreEqual(Refusal.None, Buys(reed));
        }

        [Test]
        public void ANewDaySendsNothingToWhoHasShut()
        {
            Pc reed = AtCrumb(Customer(30));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.CloseShop(reed.Body)));
            int before = reed.ToGuest.Sent.Count;
            harbour.Clock.Passes(1440);
            Play(1);
            Assert.AreEqual(0, Told(reed, TellsCounter, before));
        }

        [Test]
        public void LeavingAndComingBackGivesNoNewPotions()
        {
            Pc reed = AtCrumb(Customer(330));
            for (int i = 0; i < 5; i++)
                Assert.AreEqual(Refusal.None, Buys(reed));
            Guid id = reed.Character.Id;
            Leave(reed);
            reed = Joined(1, character: new SavedCharacter(id, "Reed", new Bag()) { Coins = 100 });
            Assert.AreEqual(Refusal.ShopShut, Buys(reed), "a shop does not outlast the connection");
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(ResidentKind.Crumb, reed.Body)));
            Assert.AreEqual(5, reed.Guest.Counter.PotionsToday);
            Assert.AreEqual(Refusal.SoldOut, Buys(reed));
        }

        [Test]
        public void TheCountIsSavedWithTheWorldInTheSameMomentAsTheCoins()
        {
            Pc reed = AtCrumb(Customer(41));
            Guid id = reed.Character.Id;
            var disk = new PretendDisk();
            var saves = new Saves(disk);
            var when = new DateTime(2026, 12, 26, 20, 0, 0, DateTimeKind.Utc);
            saves.Save(harbour, when);
            int before = disk.AfterPowerCut.Count;
            Assert.AreEqual(Refusal.None, Buys(reed));
            saves.Save(harbour, when.AddMinutes(1));

            var found = new HashSet<(int, int, int)>();
            foreach (Dictionary<string, byte[]> files in disk.AfterPowerCut.Skip(before - 1).Append(disk.Files))
            {
                SavedWorld opened = new Saves(new PretendDisk(new Dictionary<string, byte[]>(files))).OpenWorld(harbour.Id).It;
                var back = new SavedCharacter(id, "Reed", new Bag());
                opened.Visits.Enter(back, Guid.NewGuid());
                found.Add((back.Coins, back.Bag.CountOf(ItemKind.RestPotion),
                    opened.Shop.Bought(id, ItemKind.RestPotion, opened.Clock.Day)));
            }
            CollectionAssert.AreEquivalent(new[] { (41, 0, 0), (11, 1, 1) }, found);
        }

        [Test]
        public void AnotherWorldHasItsOwnFive()
        {
            Pc reed = AtCrumb(Customer(300));
            for (int i = 0; i < 5; i++)
                Assert.AreEqual(Refusal.None, Buys(reed));
            var other = new SavedWorld(Guid.NewGuid(), "Other", new World(64, 64));
            Assert.AreEqual(0, other.Shop.Bought(reed.Character.Id, ItemKind.RestPotion, 0));
            Assert.AreEqual(5, harbour.Shop.Bought(reed.Character.Id, ItemKind.RestPotion, 0));
        }

        [TestCase(ItemKind.RopeShot)]
        [TestCase(ItemKind.Button)]
        public void WhatCrumbDoesNotSellIsNotForSale(ItemKind kind)
        {
            Pc reed = AtCrumb(Customer(300));
            Assert.AreEqual(Refusal.NotForSale, Buys(reed, kind));
            Assert.AreEqual(300, Coins(reed));
        }

        [Test]
        public void BuyAsksForTheWholeThing()
        {
            Pc reed = AtCrumb(Customer(300));
            Assert.AreEqual(Refusal.NotForSale, Asked(reed, reed.Guest.Buy(new Thing(ItemKind.RestPotion, 2), reed.Body)));
            Assert.AreEqual(Refusal.NotForSale, Asked(reed, reed.Guest.Buy(new Thing(ItemKind.LampOil, colour: 1), reed.Body)));
            Assert.AreEqual(300, Coins(reed));
        }

        [Test]
        public void AResidentSellsOnlyWhatIsTheirs()
        {
            host.Counters = who => new Body(CrumbAt, Ground + 0.4f, 1, 2);
            Pc reed = Joined(1, character: Customer(300));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(ResidentKind.Peg, reed.Body)));
            Assert.AreEqual(ResidentKind.Peg, reed.Guest.Counter.With);
            Assert.AreEqual(Refusal.NotForSale, Buys(reed));
        }

        // ---- Selling

        [Test]
        public void CrumbPaysCoinsForTheOtherBootAndNeverTickets()
        {
            Pc reed = AtCrumb(Customer(5, new Stack(ItemKind.OtherBoot, 1)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 1));
            Assert.AreEqual((113, 0, 0), (Coins(reed), HostsBag(reed).CountOf(ItemKind.OtherBoot), HostsBag(reed).CountOf(ItemKind.ClaimTicket)));
            AssertAsTold(reed);
        }

        [TestCase(1, 44, 11)]
        [TestCase(12, 77, 0)]
        public void OneButtonOrTheWholePileIsSold(int count, int coins, int left)
        {
            Pc reed = AtCrumb(Customer(41, new Stack(ItemKind.Button, 12)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, count));
            Assert.AreEqual((coins, left), (Coins(reed), HostsBag(reed).CountOf(ItemKind.Button)));
            AssertAsTold(reed);
        }

        [TestCase(5)]
        [TestCase(0)]
        [TestCase(13)]
        public void NoOtherNumberCanBeSold(int count)
        {
            Pc reed = AtCrumb(Customer(41, new Stack(ItemKind.Button, 12)));
            byte[] request = Held(reed, reed.Guest.Sell(10, 12, reed.Body));
            Assert.AreEqual(Refusal.NotForSale, Forged(reed, request, bytes => bytes[bytes.Length - 2] = (byte)count));
            Assert.AreEqual((41, 12), (Coins(reed), HostsBag(reed)[10].Count));
            Assert.AreEqual(Refusal.None, Forged(reed, request), "the same request with all of them is good");
        }

        [Test]
        public void IfAnotherThingLiesThereByNowNothingIsSoldAndTheBagComesAgain()
        {
            Pc reed = AtCrumb(Customer(41, new Stack(ItemKind.Button, 12)));
            HostsBag(reed).Put(10, new Stack(ItemKind.Felt, 12));
            Assert.AreEqual(Refusal.Changed, Sells(reed, 10, 12));
            Assert.AreEqual((41, 12), (Coins(reed), HostsBag(reed).CountOf(ItemKind.Felt)));
            AssertAsTold(reed);
        }

        [Test]
        public void OnlyTheChosenPileIsSold()
        {
            var character = Customer(0, new Stack(ItemKind.Button, 12));
            character.Bag.Put(9, new Stack(ItemKind.Button, 7));
            Pc reed = AtCrumb(character);
            Assert.AreEqual(Refusal.None, Sells(reed, 9, 7));
            Assert.AreEqual((21, 12), (Coins(reed), HostsBag(reed)[10].Count));
            Assert.IsTrue(HostsBag(reed)[9].IsNothing);
        }

        [Test]
        public void AFavouriteIsNotTakenNorWhatCrumbDoesNotBuy()
        {
            var character = Customer(41, new Stack(ItemKind.Button, 12), new Stack(ItemKind.Stone, 5));
            character.Bag.Mark(10, ItemKind.Button, true);
            Pc reed = AtCrumb(character);
            Assert.AreEqual(Refusal.NotForSale, Sells(reed, 10, 12));
            Assert.AreEqual(Refusal.NotForSale, Sells(reed, 11, 5));
            Assert.AreEqual((41, 12, 5), (Coins(reed), HostsBag(reed)[10].Count, HostsBag(reed)[11].Count));
        }

        [Test]
        public void WhoHasNearlyTheMostCoinsGetsWhatStillFits()
        {
            Pc reed = AtCrumb(Customer(2_147_483_600, new Stack(ItemKind.StreetLamp, 1)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 1));
            Assert.AreEqual(int.MaxValue, Coins(reed));
            Assert.IsTrue(HostsBag(reed)[10].IsNothing);
            AssertAsTold(reed);
        }

        [Test]
        public void WhatIsOwedTakesTheFreedPlaceAndTheCharacterIsSentOnce()
        {
            SavedCharacter character = FullBag(0, new Stack(ItemKind.Button, 12));
            character.Owed.Add(new Stack(ItemKind.BedSpring, 1));
            Pc reed = AtCrumb(character);
            Assert.IsFalse(reed.Character.Known.Contains(ItemKind.BedSpring));
            int before = reed.ToGuest.Sent.Count;
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 12));
            Assert.AreEqual(ItemKind.BedSpring, HostsBag(reed)[10].Kind);
            Assert.IsTrue(host.WhoIs(1).Owed.IsNothing);
            Assert.IsTrue(reed.Character.Known.Contains(ItemKind.BedSpring));
            Assert.AreEqual((1, 0), (Told(reed, TellsCharacter, before), Told(reed, TellsBag, before)));
            AssertAsTold(reed);
        }

        // ---- Swapping

        [Test]
        public void CrumbSwapsThreeFromTheChosenPileWithoutPayingOrRecordingASale()
        {
            Pc reed = AtCrumb(Customer(41, new Stack(ItemKind.Button, 12), new Stack(ItemKind.BedSpring, 1)));
            Assert.AreEqual(Refusal.None, Sells(reed, 11, 1));
            int coins = Coins(reed);
            var rows = reed.Guest.Counter.Rows.ToArray();
            for (int i = 1; i <= 4; i++)
            {
                Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Swap(10, ItemKind.BedSpring, reed.Body)));
                Assert.AreEqual(12 - 3 * i, HostsBag(reed).CountOf(ItemKind.Button));
                Assert.AreEqual(i, HostsBag(reed).CountOf(ItemKind.BedSpring));
                Assert.AreEqual(coins, Coins(reed));
                CollectionAssert.AreEqual(rows, reed.Guest.Counter.Rows);
                AssertAsTold(reed);
            }
            Assert.AreEqual(Refusal.Changed, reed.Guest.Swap(10, ItemKind.BedSpring, reed.Body));
        }

        [TestCase(ItemKind.Felt, ItemKind.Button)]
        [TestCase(ItemKind.Button, ItemKind.Button)]
        [TestCase(ItemKind.BellBronze, ItemKind.Felt)]
        [TestCase(ItemKind.Stamp, ItemKind.BellBronze)]
        [TestCase(ItemKind.ClaimTicket, ItemKind.Stamp)]
        [TestCase(ItemKind.Stamp, ItemKind.ClaimTicket)]
        [TestCase(ItemKind.Timber, ItemKind.Felt)]
        [TestCase(ItemKind.Button, ItemKind.Timber)]
        public void CrumbRefusesTheWrongMaterialsEvenWhenBothAreKnown(ItemKind give, ItemKind want)
        {
            Pc reed = AtCrumb(Customer(41, new Stack(give, 3), new Stack(want, 1)));
            byte[] before = HostsBag(reed).Pack();
            Assert.AreEqual(Refusal.NotForSale, Asked(reed, reed.Guest.Swap(10, want, reed.Body)));
            CollectionAssert.AreEqual(before, HostsBag(reed).Pack());
            AssertAsTold(reed);
        }

        [Test]
        public void CrumbNeedsThreeInTheChosenPlaceAndNeverTakesAFavourite()
        {
            var character = Customer(0, new Stack(ItemKind.Button, 2), new Stack(ItemKind.Button, 2),
                new Stack(ItemKind.BedSpring, 1), new Stack(ItemKind.Button, 3));
            character.Bag.Mark(13, ItemKind.Button, true);
            Pc reed = AtCrumb(character);
            byte[] before = HostsBag(reed).Pack();
            foreach (int place in new[] { 10, 13 })
                Assert.AreEqual(Refusal.NotForSale, Asked(reed, reed.Guest.Swap(place, ItemKind.BedSpring, reed.Body)));
            CollectionAssert.AreEqual(before, HostsBag(reed).Pack());
            AssertAsTold(reed);
        }

        [Test]
        public void CrumbTakesOnlyTheChosenThreeEvenWithAnotherPile()
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, 5), new Stack(ItemKind.Button, 4),
                new Stack(ItemKind.PaperWing, 1)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Swap(11, ItemKind.PaperWing, reed.Body)));
            Assert.AreEqual((5, 1, 2), (HostsBag(reed)[10].Count, HostsBag(reed)[11].Count, HostsBag(reed)[12].Count));
            AssertAsTold(reed);
        }

        [TestCase(3, Refusal.None)]
        [TestCase(4, Refusal.NoRoom)]
        public void CrumbCanUseThePlaceJustEmptiedAndNeverOwesASwap(int buttons, Refusal answer)
        {
            Pc reed = AtCrumb(FullBag(41, new Stack(ItemKind.Button, buttons), new Stack(ItemKind.BedSpring, 1)));
            Assert.AreEqual(Refusal.None, Sells(reed, 11, 1));
            Assert.AreEqual(Refusal.None, Buys(reed, ItemKind.LampOil));
            Assert.AreEqual(ItemKind.LampOil, HostsBag(reed)[11].Kind);
            int coins = Coins(reed);
            byte[] before = HostsBag(reed).Pack();
            Assert.AreEqual(answer, Asked(reed, reed.Guest.Swap(10, ItemKind.BedSpring, reed.Body)));
            if (answer == Refusal.None)
                Assert.AreEqual(new Stack(ItemKind.BedSpring, 1), HostsBag(reed)[10]);
            else
                CollectionAssert.AreEqual(before, HostsBag(reed).Pack());
            Assert.IsTrue(host.WhoIs(1).Owed.IsNothing);
            Assert.AreEqual(coins, Coins(reed));
            AssertAsTold(reed);
        }

        [Test]
        public void CrumbCanAddToAStartedPileInAFullBag()
        {
            Pc reed = AtCrumb(FullBag(0, new Stack(ItemKind.Button, 4), new Stack(ItemKind.BedSpring, 10)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.Swap(10, ItemKind.BedSpring, reed.Body)));
            Assert.AreEqual(new Stack(ItemKind.Button, 1), HostsBag(reed)[10]);
            Assert.AreEqual(new Stack(ItemKind.BedSpring, 11), HostsBag(reed)[11]);
            AssertAsTold(reed);
        }

        [Test]
        public void CrumbChecksTheWholeThingAgainWhenTheSwapArrives()
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, 3), new Stack(ItemKind.Felt, 1)));
            byte[] swap = Held(reed, reed.Guest.Swap(10, ItemKind.Felt, reed.Body));
            foreach (byte place in new byte[] { 0, 9, 48, 255 })
                Assert.AreEqual(Refusal.Changed, Forged(reed, swap, bytes => bytes[16] = place));
            HostsBag(reed).Put(10, new Stack(new Thing(ItemKind.Button, colour: 1), 3));
            int before = reed.ToGuest.Sent.Count;
            Assert.AreEqual(Refusal.Changed, Forged(reed, swap));
            Assert.AreEqual(1, Told(reed, TellsBag, before));
            Assert.AreEqual(1, Told(reed, TellsCounter, before));
            Assert.AreEqual((3, 1), (HostsBag(reed)[10].Count, HostsBag(reed)[11].Count));
            AssertAsTold(reed);
        }

        [Test]
        public void EitherPlayerCanSwapForFeltAfterSellingTheirFirstFromATrundler([Values] bool isTheHosts)
        {
            CrumbStands();
            SavedCharacter character = Customer(0, new Stack(ItemKind.Scrap, 2));
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, character) : Joined(1, character: character);
            Assert.IsFalse(character.Known.Contains(ItemKind.Felt));
            host.MobBeaten(Trundler(165), new[] { 1 }, new Rolls(_ => 0), _ => 0);
            Play(0.5);
            Assert.AreEqual(3, character.Bag.CountOf(ItemKind.Scrap));
            int felt = Enumerable.Range(1, Bag.Places - 1).Single(place => character.Bag[place].Kind == ItemKind.Felt);
            void Request(Refusal sent)
            {
                Assert.AreEqual(Refusal.None, sent);
                Play(0.5);
            }
            Request(reed.Guest.OpenShop(ResidentKind.Crumb, reed.Body));
            Request(reed.Guest.Sell(felt, character.Bag[felt].Count, reed.Body));
            Assert.AreEqual(0, character.Bag.CountOf(ItemKind.Felt));
            Request(reed.Guest.CloseShop(reed.Body));
            Request(reed.Guest.OpenShop(ResidentKind.Crumb, reed.Body));
            Assert.IsTrue(character.Known.Contains(ItemKind.Felt));
            int coins = character.Coins;
            Request(reed.Guest.Swap(10, ItemKind.Felt, reed.Body));
            Assert.AreEqual((0, 1, coins), (character.Bag.CountOf(ItemKind.Scrap), character.Bag.CountOf(ItemKind.Felt), character.Coins));
            AssertAsTold(reed);
        }

        [Test]
        public void OnlyCrumbTakesThingsEvenIfPegIsAlsoThere()
        {
            host.Counters = _ => new Body(CrumbAt, Ground + 0.4f, 1, 2);
            Pc reed = Joined(1, character: Customer(0, new Stack(ItemKind.Button, 3), new Stack(ItemKind.Felt, 1)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(ResidentKind.Peg, reed.Body)));
            Assert.AreEqual(Refusal.NotForSale, Sells(reed, 10, 1));
            Assert.AreEqual(Refusal.NotForSale, Asked(reed, reed.Guest.Swap(10, ItemKind.Felt, reed.Body)));
            Assert.AreEqual((0, 3, 1), (Coins(reed), HostsBag(reed)[10].Count, HostsBag(reed)[11].Count));
        }

        [Test]
        public void CrumbMustStillBeThereWhenTheRequestArrives()
        {
            Pc reed = AtCrumb(Customer(41, new Stack(ItemKind.Button, 3), new Stack(ItemKind.Felt, 1)));
            host.Counters = _ => null;
            // The Host notices the empty counter before the first request crosses the line.
            Assert.AreEqual(Refusal.ShopShut, Sells(reed, 10, 1));
            Assert.AreEqual(ShopClosed.Away, reed.Guest.Counter.Why);
            Assert.AreEqual(Refusal.ShopShut, Asked(reed, reed.Guest.Swap(10, ItemKind.Felt, reed.Body)));
            Assert.AreEqual(Refusal.ShopShut, Buys(reed));
            Assert.AreEqual((41, 3, 1), (Coins(reed), HostsBag(reed)[10].Count, HostsBag(reed)[11].Count));
            AssertAsTold(reed);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.CloseShop(reed.Body)));
        }

        [Test]
        public void CrumbSwapsOnceWhileTheAnswerIsOnItsWay()
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, 6), new Stack(ItemKind.Felt, 1)));
            int before = reed.ToGuest.Sent.Count;
            reed.ToGuest.StandStillUntil(now + 1);
            Assert.AreEqual(Refusal.None, reed.Guest.Swap(10, ItemKind.Felt, reed.Body));
            byte[] request = reed.ToHost.Sent.Last();
            Play(0.3);
            Assert.AreEqual(3, HostsBag(reed)[10].Count);
            Assert.AreEqual(6, reed.Character.Bag[10].Count);
            host.Hear(reed.Player, request);
            Play(1);
            Assert.AreEqual((3, 2), (HostsBag(reed)[10].Count, HostsBag(reed)[11].Count));
            Assert.AreEqual(1, Told(reed, TellsAnswer, before));
            Assert.AreEqual(1, Told(reed, TellsCounter, before));
            AssertAsTold(reed);
        }

        // ---- Taking back

        private Refusal TakesBack(Pc pc, SoldRow row) => Asked(pc, pc.Guest.TakeBack(row, pc.Body));

        [Test]
        public void CrumbReturnsTheWholeRowForWhatWasPaidOnlyOnce()
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, 12)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 12));
            Assert.AreEqual(1, reed.Guest.Counter.Rows.Count);
            SoldRow row = reed.Guest.Counter.Rows.Single();
            Assert.AreEqual((new Stack(ItemKind.Button, 12), 36), (row.Things, row.Coins));
            int before = reed.ToGuest.Sent.Count;
            Assert.AreEqual(Refusal.None, TakesBack(reed, row));
            Assert.AreEqual((0, 12), (Coins(reed), HostsBag(reed).CountOf(ItemKind.Button)));
            CollectionAssert.IsEmpty(reed.Guest.Counter.Rows);
            Assert.AreEqual((1, 0), (Told(reed, TellsCharacter, before), Told(reed, TellsBag, before)));
            AssertAsTold(reed);
            Assert.AreEqual(Refusal.Changed, TakesBack(reed, row));
            Assert.AreEqual((0, 12), (Coins(reed), HostsBag(reed).CountOf(ItemKind.Button)));
        }

        [Test]
        public void CrumbAddsSingleSalesToOneRowAndRejectsAnOlderSize()
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, 13)));
            for (int i = 0; i < 12; i++)
                Assert.AreEqual(Refusal.None, Sells(reed, 10, 1));
            SoldRow seen = reed.Guest.Counter.Rows.Single();
            Assert.AreEqual((12, 36), (seen.Things.Count, seen.Coins));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 1));
            int before = reed.ToGuest.Sent.Count;
            Assert.AreEqual(Refusal.Changed, TakesBack(reed, seen));
            Assert.AreEqual(1, Told(reed, TellsCounter, before));
            SoldRow larger = reed.Guest.Counter.Rows.Single();
            Assert.AreEqual((seen.Number, 13, 39), (larger.Number, larger.Things.Count, larger.Coins));
            Assert.AreEqual((39, 0), (Coins(reed), HostsBag(reed).CountOf(ItemKind.Button)));
        }

        [TestCase(999, 1)]
        [TestCase(997, 3)]
        public void CrumbStartsANewRowWhenThePileFills(int first, int next)
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, first), new Stack(ItemKind.Button, next)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, first));
            SoldRow original = reed.Guest.Counter.Rows.Single();
            Assert.AreEqual(Refusal.None, Sells(reed, 11, next));
            var rows = reed.Guest.Counter.Rows;
            Assert.AreEqual(2, rows.Count);
            Assert.AreEqual((1, 3), (rows[0].Things.Count, rows[0].Coins));
            Assert.AreEqual((original.Number, 999, 2997), (rows[1].Number, rows[1].Things.Count, rows[1].Coins));
            Assert.AreNotEqual(rows[0].Number, rows[1].Number);
            Assert.AreEqual(Refusal.None, TakesBack(reed, rows[1]));
            Assert.AreEqual(Refusal.None, TakesBack(reed, rows[0]));
            Assert.AreEqual((0, 1000), (Coins(reed), HostsBag(reed).CountOf(ItemKind.Button)));
        }

        [Test]
        public void CrumbChargesOnlyTheCoinsThatFitEvenWhenSplittingARow()
        {
            Pc reed = AtCrumb(Customer(int.MaxValue - 2996, new Stack(ItemKind.Button, 998), new Stack(ItemKind.Button, 3)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 998));
            Assert.AreEqual(Refusal.None, Sells(reed, 11, 3));
            var rows = reed.Guest.Counter.Rows;
            Assert.AreEqual((2, 0), (rows[0].Things.Count, rows[0].Coins));
            Assert.AreEqual((999, 2996), (rows[1].Things.Count, rows[1].Coins));
            foreach (SoldRow row in rows)
                Assert.AreEqual(Refusal.None, TakesBack(reed, row));
            Assert.AreEqual((int.MaxValue - 2996, 1001), (Coins(reed), HostsBag(reed).CountOf(ItemKind.Button)));
        }

        [Test]
        public void CrumbReturnsTheSameWeaponAndChargesThePriceItBrought()
        {
            var hand = new Thing(ItemKind.StrayHand, 2, Tuning.Snappy, 3, ItemKind.StreetLamp);
            Pc reed = AtCrumb(Customer(0, new Stack(hand, 1)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 1));
            SoldRow row = reed.Guest.Counter.Rows.Single();
            Assert.AreEqual((hand, 16), (row.Things.Thing, row.Coins));
            Assert.AreEqual(Refusal.None, TakesBack(reed, row));
            Assert.AreEqual(0, Coins(reed));
            Assert.AreEqual(hand, HostsBag(reed)[3].Thing);
            AssertAsTold(reed);
        }

        [Test]
        public void CrumbTakesBackTheExactPickAndTheOldOneGoesIntoTheBag()
        {
            var pick = new Thing(ItemKind.BellPick, colour: 3);
            Pc reed = AtCrumb(Customer(0, new Stack(pick, 1)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 1));
            SoldRow row = reed.Guest.Counter.Rows.Single();
            Assert.AreEqual(4, row.Coins);
            Assert.AreEqual(Refusal.None, TakesBack(reed, row));
            Assert.AreEqual(pick, HostsBag(reed).Worn(Tool.Pick));
            Assert.AreEqual((0, 1, 0), (Coins(reed), HostsBag(reed).CountOf(ItemKind.ScrapPick), HostsBag(reed).CountOf(ItemKind.BellPick)));
            AssertAsTold(reed);
        }

        [Test]
        public void CrumbAddsToTheMatchingColourAndMakesThatSaleTheNewest()
        {
            var red = new Thing(ItemKind.PaintPot, colour: 3);
            var blue = new Thing(ItemKind.PaintPot, colour: 4);
            Pc reed = AtCrumb(Customer(0, new Stack(red, 2), new Stack(blue, 1)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 1));
            int first = reed.Guest.Counter.Rows.Single().Number;
            Assert.AreEqual(Refusal.None, Sells(reed, 11, 1));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 1));
            var rows = reed.Guest.Counter.Rows;
            Assert.AreEqual(2, rows.Count);
            Assert.AreEqual((first, new Stack(red, 2), 6), (rows[0].Number, rows[0].Things, rows[0].Coins));
            Assert.AreEqual(new Stack(blue, 1), rows[1].Things);
        }

        [Test]
        public void CrumbKeepsTheRowWhenTheCoinsHaveBeenSpent()
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, 12)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 12));
            SoldRow row = reed.Guest.Counter.Rows.Single();
            Assert.AreEqual(Refusal.None, Buys(reed, ItemKind.LampOil));
            Assert.AreEqual(Refusal.TooFewCoins, TakesBack(reed, row));
            Assert.AreEqual(row, reed.Guest.Counter.Rows.Single());
            Assert.AreEqual((32, 0), (Coins(reed), HostsBag(reed).CountOf(ItemKind.Button)));
            AssertAsTold(reed);
        }

        [TestCase(995)]
        [TestCase(999)]
        public void CrumbReturnsNothingUntilThereIsRoomForAll(int already)
        {
            Pc reed = AtCrumb(FullBag(4, new Stack(ItemKind.Button, 12), new Stack(ItemKind.Button, already)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 12));
            SoldRow row = reed.Guest.Counter.Rows.Single();
            Assert.AreEqual(Refusal.None, Buys(reed, ItemKind.LampOil));
            byte[] before = HostsBag(reed).Pack();
            Assert.AreEqual(Refusal.NoRoom, TakesBack(reed, row));
            Assert.AreEqual(36, Coins(reed));
            Assert.AreEqual(row, reed.Guest.Counter.Rows.Single());
            Assert.IsTrue(host.WhoIs(1).Owed.IsNothing);
            CollectionAssert.AreEqual(before, HostsBag(reed).Pack());
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.CloseShop(reed.Body)));
            Assert.AreEqual(Refusal.None, reed.Guest.Throw(10, 1, 162, Ground, reed.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(ResidentKind.Crumb, reed.Body)));
            Assert.AreEqual(Refusal.None, TakesBack(reed, row));
            Assert.AreEqual((0, already + 12), (Coins(reed), HostsBag(reed).CountOf(ItemKind.Button)));
            AssertAsTold(reed);
        }

        [Test]
        public void CrumbKeepsTheNewestFortyAndNeverReusesARowNumber()
        {
            var bag = Bag.ToStartWith();
            for (int i = 1; i <= 41; i++)
                bag.Put(i, new Stack(new Thing(ItemKind.StrayHand, colour: (byte)i), 1));
            Pc reed = AtCrumb(new SavedCharacter(Guid.NewGuid(), "Reed", bag));
            Assert.AreEqual(Refusal.None, Sells(reed, 1, 1));
            SoldRow first = reed.Guest.Counter.Rows.Single();
            for (int i = 2; i <= 41; i++)
                Assert.AreEqual(Refusal.None, Sells(reed, i, 1));
            var rows = reed.Guest.Counter.Rows;
            Assert.AreEqual(40, rows.Count);
            Assert.AreEqual(40, rows.Select(row => row.Number).Distinct().Count());
            Assert.AreEqual((41, 2), ((int)rows[0].Things.Thing.Colour, (int)rows[39].Things.Thing.Colour));
            Assert.AreEqual(Refusal.Changed, TakesBack(reed, first));
            Assert.AreEqual(40, reed.Guest.Counter.Rows.Count);
        }

        [Test]
        public void CrumbReceiptsCannotBeRedeemedAtAnotherCounter()
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, 12)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 12));
            SoldRow row = reed.Guest.Counter.Rows.Single();
            host.Counters = _ => new Body(CrumbAt, Ground + 0.4f, 1, 2);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(ResidentKind.Peg, reed.Body)));
            Assert.AreEqual(Refusal.NotForSale, TakesBack(reed, row));
            Assert.AreEqual((36, 0), (Coins(reed), HostsBag(reed).CountOf(ItemKind.Button)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(ResidentKind.Crumb, reed.Body)));
            Assert.AreEqual(Refusal.None, TakesBack(reed, row));
        }

        [Test]
        public void CrumbLooksUpTheSameNumberInEachPlayersOwnList()
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, 12)));
            Pc wick = AtCrumb(Customer(0, new Stack(ItemKind.Felt, 12)), 2);
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 12));
            SoldRow row = reed.Guest.Counter.Rows.Single();
            Assert.IsEmpty(wick.Guest.Counter.Rows);
            Assert.AreEqual(Refusal.Changed, TakesBack(wick, row));
            Assert.AreEqual(Refusal.None, Sells(wick, 10, 12));
            Assert.AreEqual(row.Number, wick.Guest.Counter.Rows.Single().Number);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeBack(row, reed.Body));
            Assert.AreEqual(Refusal.None, wick.Guest.TakeBack(row, wick.Body));
            Play(0.5);
            Assert.AreEqual((0, 12, 0), (Coins(reed), HostsBag(reed).CountOf(ItemKind.Button), HostsBag(reed).CountOf(ItemKind.Felt)));
            Assert.AreEqual((0, 0, 12), (Coins(wick), HostsBag(wick).CountOf(ItemKind.Button), HostsBag(wick).CountOf(ItemKind.Felt)));
            Assert.IsEmpty(reed.Guest.Counter.Rows);
            Assert.IsEmpty(wick.Guest.Counter.Rows);
            AssertAsTold(reed);
            AssertAsTold(wick);
        }

        [Test]
        public void CrumbForgetsTheListWhenTheLineDropsEvenBeforeTheSaleAnswer()
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, 12)));
            reed.ToGuest.StandStillUntil(now + 2);
            Assert.AreEqual(Refusal.None, reed.Guest.Sell(10, 12, reed.Body));
            Play(0.3);
            Assert.AreEqual(36, Coins(reed));
            Assert.AreEqual(0, reed.Character.Coins);
            Leave(reed);
            Pc back = AtCrumb(new SavedCharacter(reed.Character.Id, "Reed", Bag.ToStartWith()));
            Assert.IsEmpty(back.Guest.Counter.Rows);
            Assert.AreEqual((36, 0), (Coins(back), HostsBag(back).CountOf(ItemKind.Button)));
            AssertAsTold(back);
        }

        [Test]
        public void CrumbKeepsTheTradeWhenTheTakeBackReplyIsLostOnLeaving()
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, 12)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 12));
            SoldRow row = reed.Guest.Counter.Rows.Single();
            reed.ToGuest.StandStillUntil(now + 2);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeBack(row, reed.Body));
            Play(0.3);
            Assert.AreEqual((0, 36), (Coins(reed), reed.Character.Coins));
            Leave(reed);
            // Their file still has the coins from the sale. The Host kept the newer visit.
            Pc back = AtCrumb(new SavedCharacter(reed.Character.Id, "Reed", Bag.ToStartWith()) { Coins = 36 });
            Assert.AreEqual(Refusal.Changed, TakesBack(back, row));
            Assert.AreEqual((0, 12), (Coins(back), HostsBag(back).CountOf(ItemKind.Button)));
            Assert.IsEmpty(back.Guest.Counter.Rows);
            AssertAsTold(back);
        }

        [Test]
        public void BothPlayersBuyTheirFifthPotionInTheSameTick()
        {
            Pc reed = AtCrumb(Customer(150)), wick = AtCrumb(Customer(150), 2);
            for (int i = 0; i < 4; i++)
            {
                Assert.AreEqual(Refusal.None, Buys(reed));
                Assert.AreEqual(Refusal.None, Buys(wick));
            }
            byte[] a = Held(reed, reed.Guest.Buy(ItemKind.RestPotion, reed.Body));
            byte[] b = Held(wick, wick.Guest.Buy(ItemKind.RestPotion, wick.Body));
            host.Hear(1, a);
            host.Hear(2, b);
            Play(0.5);
            foreach (Pc pc in new[] { reed, wick })
            {
                Assert.AreEqual((5, 5, 0), (pc.Guest.Counter.PotionsToday, HostsBag(pc).CountOf(ItemKind.RestPotion), Coins(pc)));
                AssertAsTold(pc);
            }
        }

        // ---- When the shop closes. The local player can ask at an exact Host time.

        private Pc SoldHere()
        {
            CrumbStands();
            Pc wick = JoinedHere(1, 160.5f, Customer(0, new Stack(ItemKind.Button, 12)));
            host.Tick(100);
            wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body);
            wick.Guest.Sell(10, 12, wick.Body);
            Assert.AreEqual(1, wick.Guest.Counter.Rows.Count);
            return wick;
        }

        [TestCase(false, 160, 1)]
        [TestCase(false, 160.1, 0)]
        [TestCase(true, 160, 1)]
        [TestCase(true, 160.1, 0)]
        public void CrumbKeepsTheRowThroughExactlySixtyHostSeconds(bool hit, double at, int rows)
        {
            Pc wick = SoldHere();
            if (hit)
                host.Hurt(1, 10, HurtFrom.NoArmourHelps);
            else
                wick.Guest.CloseShop(wick.Body);
            ShopNow shut = wick.Guest.Counter;
            Assert.AreEqual((false, hit ? ShopClosed.Hit : ShopClosed.Chose, 60f), (shut.IsOpen, shut.Why, shut.SecondsLeft));
            host.Tick(110);
            Assert.AreSame(shut, wick.Guest.Counter, "the passing seconds send nothing");
            var refused = new List<Refusal>();
            wick.Guest.HostRefused += refused.Add;
            wick.Guest.TakeBack(shut.Rows.Single(), wick.Body);
            CollectionAssert.AreEqual(new[] { Refusal.ShopShut }, refused);
            Assert.AreEqual(50, wick.Guest.Counter.SecondsLeft);
            Assert.AreEqual(36, Coins(wick));
            host.Tick(at);
            wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body);
            Assert.IsTrue(wick.Guest.Counter.IsOpen);
            Assert.AreEqual(0, wick.Guest.Counter.SecondsLeft);
            Assert.AreEqual(rows, wick.Guest.Counter.Rows.Count);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void CrumbStartsANewMinuteOnlyWhenTheShopClosesAgain(bool reopen)
        {
            Pc wick = SoldHere();
            host.Hurt(1, 5, HurtFrom.NoArmourHelps);
            host.Tick(120);
            if (reopen)
                wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body);
            host.Tick(130);
            host.Hurt(1, 5, HurtFrom.NoArmourHelps);
            wick.Guest.CloseShop(wick.Body);
            Assert.AreEqual(ShopClosed.Hit, wick.Guest.Counter.Why);
            host.Tick(185);
            wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body);
            Assert.AreEqual(reopen ? 1 : 0, wick.Guest.Counter.Rows.Count);
        }

        [Test]
        public void CrumbWaitsWhileThePlayerIsBackAndForAMinuteAfterTheyChooseToLeave()
        {
            Pc wick = SoldHere();
            host.Hurt(1, 5, HurtFrom.NoArmourHelps);
            host.Tick(120);
            wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body);
            host.Tick(200);
            wick.Guest.CloseShop(wick.Body);
            host.Tick(260);
            wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body);
            Assert.AreEqual(1, wick.Guest.Counter.Rows.Count);
            Assert.AreEqual(ShopClosed.None, wick.Guest.Counter.Why);
        }

        [Test]
        public void CrumbClosesOnlyForThePlayerActuallyHurt()
        {
            Pc reed = AtCrumb(Customer(0)), wick = AtCrumb(Customer(0), 2);
            int mob = Dummy(162);
            Play(1);
            reed.Guest.BeHit(Strike(reed, mob), now, reed.Body);
            Play(0.5);
            Assert.AreEqual((false, ShopClosed.Hit), (reed.Guest.Counter.IsOpen, reed.Guest.Counter.Why));
            Assert.IsTrue(wick.Guest.Counter.IsOpen);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(ResidentKind.Crumb, reed.Body)));
            reed.Guest.BeHit(HurtBy.Host, now, reed.Body);
            Play(0.5);
            Assert.IsTrue(reed.Guest.Counter.IsOpen, "a refused hit");
        }

        [Test]
        public void CrumbDoesNotCloseForAHitThatTakesNothingOrForHealthGained()
        {
            Pc wick = SoldHere();
            Assert.IsTrue(host.Hurt(1, 5, HurtFrom.Mob));
            wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body);
            Assert.IsFalse(host.Hurt(1, 5, HurtFrom.Mob), "safe after the hit");
            Assert.Greater(host.GiveHealth(1, 10), 0);
            Assert.IsTrue(wick.Guest.Counter.IsOpen);
            host.Tick(102);
            Assert.IsFalse(host.Hurt(1, 0, HurtFrom.Mob));
            Assert.IsTrue(wick.Guest.Counter.IsOpen);
        }

        [Test]
        public void CrumbKeepsTheSaleWhileAFriendGetsTheFallenCustomerUp()
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, 3)));
            Joined(2, 161.5f);
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 3));
            host.Hurt(1, 500, HurtFrom.NoArmourHelps);
            Play(0.5);
            Assert.AreEqual((false, ShopClosed.Fell), (reed.Guest.Counter.IsOpen, reed.Guest.Counter.Why));
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            Play(4);
            Assert.AreEqual(LifeState.Stands, Life(1).State);
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(ResidentKind.Crumb, reed.Body)));
            Assert.AreEqual(Refusal.None, TakesBack(reed, reed.Guest.Counter.Rows.Single()));
        }

        [Test]
        public void CrumbRefusesAnOpenFromBeforeAPullWithoutRenewingTheMinute()
        {
            Pc wick = SoldHere();
            host.Tick(101);
            host.See(1, new Body(CrumbAt + 5.1f, Ground + 0.4f, 0.8f, 0.8f));
            // The old request was made in reach. The Host still knows both positions.
            var refused = new List<Refusal>();
            wick.Guest.HostRefused += refused.Add;
            wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body);
            CollectionAssert.AreEqual(new[] { Refusal.TooFar }, refused);
            Assert.AreEqual((false, ShopClosed.Away, 60f),
                (wick.Guest.Counter.IsOpen, wick.Guest.Counter.Why, wick.Guest.Counter.SecondsLeft));
            host.Tick(101.2);
            wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body);
            Assert.AreEqual(59.8f, wick.Guest.Counter.SecondsLeft, 0.001);
            host.See(1, wick.Body);
            host.Tick(161.1);
            wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body);
            Assert.IsTrue(wick.Guest.Counter.IsOpen);
            Assert.IsEmpty(wick.Guest.Counter.Rows);
        }

        [Test]
        public void CrumbExpiresSilentlyAndTheNextRefusalShowsNoRows()
        {
            Pc wick = SoldHere();
            wick.Guest.CloseShop(wick.Body);
            ShopNow shut = wick.Guest.Counter;
            host.Tick(161);
            Assert.AreSame(shut, wick.Guest.Counter);
            var refused = new List<Refusal>();
            wick.Guest.HostRefused += refused.Add;
            wick.Guest.Buy(ItemKind.LampOil, wick.Body);
            CollectionAssert.AreEqual(new[] { Refusal.ShopShut }, refused);
            Assert.AreEqual((0, 0f, 36), (wick.Guest.Counter.Rows.Count, wick.Guest.Counter.SecondsLeft, Coins(wick)));
        }

        [Test]
        public void CrumbDoesNotReuseAnExpiredNumberForAnIdenticalSale()
        {
            Pc wick = SoldHere();
            SoldRow first = wick.Guest.Counter.Rows.Single();
            wick.Guest.CloseShop(wick.Body);
            host.Tick(161);
            wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body);
            Assert.IsTrue(HostsBag(wick).Add(first.Things).IsNothing);
            host.Tick(162);
            int place = Enumerable.Range(0, Bag.Places).Single(i => HostsBag(wick)[i].Kind == ItemKind.Button);
            wick.Guest.Sell(place, 12, wick.Body);
            SoldRow next = wick.Guest.Counter.Rows.Single();
            Assert.AreNotEqual(first.Number, next.Number);
            var refused = new List<Refusal>();
            wick.Guest.HostRefused += refused.Add;
            wick.Guest.TakeBack(first, wick.Body);
            CollectionAssert.AreEqual(new[] { Refusal.Changed }, refused);
            Assert.AreEqual(next, wick.Guest.Counter.Rows.Single());
            Assert.AreEqual((72, 0), (Coins(wick), HostsBag(wick).CountOf(ItemKind.Button)));
        }

        [Test]
        public void CrumbClosesBeyondFiveEvenBeforeTheNextTrade()
        {
            Pc wick = SoldHere();
            host.See(1, new Body(CrumbAt + 5, Ground + 0.4f, 0.8f, 0.8f));
            host.Tick(101);
            Assert.IsTrue(wick.Guest.Counter.IsOpen);
            host.See(1, new Body(CrumbAt + 5.1f, Ground + 0.4f, 0.8f, 0.8f));
            wick.Guest.TakeBack(wick.Guest.Counter.Rows.Single(), wick.Body);
            Assert.AreEqual((false, ShopClosed.Away, 60f), (wick.Guest.Counter.IsOpen, wick.Guest.Counter.Why, wick.Guest.Counter.SecondsLeft));
            Assert.AreEqual(36, Coins(wick));
            host.See(1, wick.Body);
            host.Tick(161);
            wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body);
            Assert.AreEqual(1, wick.Guest.Counter.Rows.Count);
            host.See(1, new Body(CrumbAt, Ground + 5.5f, 0.8f, 0.8f));
            host.Tick(162);
            Assert.IsFalse(wick.Guest.Counter.IsOpen, "also without another request");
        }

        [TestCase(ShopClosed.ResidentHit)]
        [TestCase(ShopClosed.SentHome)]
        public void CrumbClosesForBothCustomersButNotForPegs(ShopClosed why)
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, 12)));
            Pc wick = AtCrumb(Customer(0, new Stack(ItemKind.Felt, 5)), 2);
            host.Counters = _ => new Body(CrumbAt, Ground + 0.4f, 1, 2);
            Pc ash = Joined(3);
            Assert.AreEqual(Refusal.None, Asked(ash, ash.Guest.OpenShop(ResidentKind.Peg, ash.Body)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 12));
            Assert.AreEqual(Refusal.None, Sells(wick, 10, 5));
            host.CloseShops(ResidentKind.Crumb, why);
            Play(0.5);
            Assert.IsTrue(ash.Guest.Counter.IsOpen);
            foreach (Pc pc in new[] { reed, wick })
            {
                ShopNow shut = pc.Guest.Counter;
                Assert.AreEqual((false, why, 60f), (shut.IsOpen, shut.Why, shut.SecondsLeft));
                Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.OpenShop(ResidentKind.Crumb, pc.Body)));
                Assert.AreEqual(Refusal.None, TakesBack(pc, shut.Rows.Single()));
                AssertAsTold(pc);
            }
            Assert.AreEqual(12, HostsBag(reed).CountOf(ItemKind.Button));
            Assert.AreEqual(5, HostsBag(wick).CountOf(ItemKind.Felt));
        }

        [TestCase(1, 1)]
        [TestCase(60, 1)]
        [TestCase(60.1, 0)]
        public void CrumbLosesTheShopJustBeforeBrightButTheRowsUseHostTime(double later, int rows)
        {
            harbour.Clock.Passes(1439);
            Pc wick = SoldHere();
            wick.Guest.Buy(ItemKind.RestPotion, wick.Body);
            Assert.AreEqual(1, wick.Guest.Counter.PotionsToday);
            host.CloseShops(ResidentKind.Crumb, ShopClosed.ResidentHit);
            harbour.Clock.Passes(1);
            host.Tick(100 + later);
            wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body);
            Assert.AreEqual((true, 0, rows), (wick.Guest.Counter.IsOpen, wick.Guest.Counter.PotionsToday, wick.Guest.Counter.Rows.Count));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void CrumbDecidesOnceEvenWhenTheShopClosesWhileTheReplyIsOnTheWay(bool hitFirst)
        {
            Pc reed = AtCrumb(Customer(0, new Stack(ItemKind.Button, 12)));
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 12));
            SoldRow row = reed.Guest.Counter.Rows.Single();
            byte[] request = Held(reed, reed.Guest.TakeBack(row, reed.Body));
            reed.ToGuest.StandStillUntil(now + 1);
            int before = reed.ToGuest.Sent.Count;
            if (hitFirst)
                host.Hurt(1, 5, HurtFrom.NoArmourHelps);
            host.Hear(1, request);
            if (!hitFirst)
                host.Hurt(1, 5, HurtFrom.NoArmourHelps);
            host.Hear(1, request);
            Assert.AreEqual(36, reed.Character.Coins);
            Play(1.5);
            Assert.AreEqual(1, Told(reed, TellsAnswer, before));
            Assert.AreEqual(hitFirst ? Refusal.ShopShut : Refusal.None,
                (Refusal)reed.ToGuest.Sent.Last(bytes => bytes[0] == TellsAnswer)[5]);
            Assert.AreEqual(ShopClosed.Hit, reed.Guest.Counter.Why);
            Assert.AreEqual(hitFirst ? 1 : 0, reed.Guest.Counter.Rows.Count);
            Assert.AreEqual(hitFirst ? (36, 0) : (0, 12), (Coins(reed), HostsBag(reed).CountOf(ItemKind.Button)));
            AssertAsTold(reed);
        }

        [Test]
        public void CrumbBalancesTwoThousandRequestsOnTwoSlowLines()
        {
            var lot = new Random(9404);
            var players = new[] { 1, 2 }.Select(id => AtCrumb(Customer(2000,
                new Stack(ItemKind.Button, 999), new Stack(ItemKind.BedSpring, 1)), id)).ToArray();
            var buttons = new[] { 999, 999 };
            var springs = new[] { 1, 1 };
            var coins = new[] { 2000, 2000 };
            var oil = new int[2];
            var sold = new int[2];
            var open = new[] { true, true };
            int[] done = new int[6];
            int hits = 0;
            for (int step = 0; step < 2000; step++)
            {
                int i = lot.Next(2);
                Pc pc = players[i];
                if (lot.Next(20) == 0 && host.Hurt(pc.Player, 1, HurtFrom.NoArmourHelps))
                {
                    hits++;
                    open[i] = false;
                    host.GiveHealth(pc.Player, 1);
                    Play(0.5);
                }
                int wish = !open[i] && lot.Next(2) == 0 ? 0 : lot.Next(6);
                bool trades = open[i] && wish != 0 && wish != 5;
                Refusal expected = !open[i] && wish != 0 && wish != 5 ? Refusal.ShopShut : Refusal.None;
                Refusal sent;
                switch (wish)
                {
                    case 0:
                        sent = pc.Guest.OpenShop(ResidentKind.Crumb, pc.Body);
                        open[i] = true;
                        break;
                    case 1:
                        sent = pc.Guest.Buy(ItemKind.LampOil, pc.Body);
                        if (trades)
                        {
                            coins[i] -= 4;
                            oil[i]++;
                        }
                        break;
                    case 2:
                        sent = pc.Guest.Sell(10, 1, pc.Body);
                        if (trades)
                        {
                            buttons[i]--;
                            coins[i] += 3;
                            sold[i]++;
                        }
                        break;
                    case 3:
                        sent = pc.Guest.Swap(10, ItemKind.BedSpring, pc.Body);
                        if (trades)
                        {
                            buttons[i] -= 3;
                            springs[i]++;
                        }
                        break;
                    case 4:
                        SoldRow row = pc.Guest.Counter.Rows.SingleOrDefault();
                        sent = pc.Guest.TakeBack(row, pc.Body);
                        if (trades && sold[i] == 0)
                            expected = Refusal.Changed;
                        else if (trades)
                        {
                            buttons[i] += sold[i];
                            coins[i] -= 3 * sold[i];
                            sold[i] = 0;
                        }
                        break;
                    default:
                        sent = pc.Guest.CloseShop(pc.Body);
                        open[i] = false;
                        break;
                }
                Assert.AreEqual(expected, Asked(pc, sent), $"request {step}, wish {wish}");
                if (expected == Refusal.None)
                    done[wish]++;
                for (int j = 0; j < players.Length; j++)
                {
                    Pc one = players[j];
                    Bag bag = HostsBag(one);
                    ShopNow counter = one.Guest.Counter;
                    Assert.AreEqual((coins[j], buttons[j], springs[j], oil[j]),
                        (Coins(one), bag.CountOf(ItemKind.Button), bag.CountOf(ItemKind.BedSpring), bag.CountOf(ItemKind.LampOil)));
                    Assert.GreaterOrEqual(Coins(one), 0);
                    Assert.AreEqual((open[j], sold[j] == 0 ? 0 : 1), (counter.IsOpen, counter.Rows.Count));
                    if (sold[j] > 0)
                        Assert.AreEqual((new Stack(ItemKind.Button, sold[j]), 3 * sold[j]), (counter.Rows[0].Things, counter.Rows[0].Coins));
                    AssertAsTold(one);
                }
            }
            Assert.IsTrue(done.All(count => count > 0));
            Assert.Greater(hits, 0);
        }

        // ---- Open and shut

        [Test]
        public void ThreeBlocksAwayIsNearEnoughAndNoFarther()
        {
            CrumbStands();
            Pc reed = Joined(1, CrumbAt - 3.1f);
            Assert.AreEqual(Refusal.TooFar, Asked(reed, reed.Guest.OpenShop(ResidentKind.Crumb, reed.Body)));
            Assert.IsFalse(reed.Guest.Counter.IsOpen);
            Pc wick = Joined(2, CrumbAt - 3);
            Assert.AreEqual(Refusal.None, Asked(wick, wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body)));
            Assert.AreEqual((true, ResidentKind.Crumb, ShopClosed.None),
                (wick.Guest.Counter.IsOpen, wick.Guest.Counter.With, wick.Guest.Counter.Why));
        }

        [Test]
        public void WhoOnlySaysThatTheyStandThereOpensNothing()
        {
            CrumbStands();
            Pc reed = Joined(1, CrumbAt - 40);
            Assert.AreEqual(Refusal.TooFar, Asked(reed, reed.Guest.OpenShop(ResidentKind.Crumb, new Body(CrumbAt, Ground + 0.4f, 0.8f, 0.8f))));
            // Near enough to keep a shop, but not where they say.
            Pc wick = Joined(2, CrumbAt + 2);
            Assert.AreEqual(Refusal.TooFar, Asked(wick, wick.Guest.OpenShop(ResidentKind.Crumb, new Body(CrumbAt - 2.5f, Ground + 0.4f, 0.8f, 0.8f))));
        }

        [Test]
        public void NobodyOpensTheShopOfWhoIsNotThere()
        {
            Pc reed = Joined(1);
            Assert.AreEqual(Refusal.TooFar, Asked(reed, reed.Guest.OpenShop(ResidentKind.Crumb, reed.Body)), "asleep");
            CrumbStands();
            Assert.AreEqual(Refusal.TooFar, Asked(reed, reed.Guest.OpenShop(ResidentKind.Peg, reed.Body)));
        }

        [Test]
        public void NobodyShopsWhileTheyHeal()
        {
            CrumbStands();
            Pc reed = Joined(1);
            host.Hurt(1, 50, HurtFrom.NoArmourHelps);
            Play(0.5);
            reed.Guest.Heal(reed.Body);
            Assert.AreEqual(Refusal.NotYet, Asked(reed, reed.Guest.OpenShop(ResidentKind.Crumb, reed.Body)));
        }

        [Test]
        public void AShutShopSellsAndBuysNothing()
        {
            CrumbStands();
            Pc reed = Joined(1, character: Customer(300, new Stack(ItemKind.Button, 12)));
            Assert.AreEqual(Refusal.ShopShut, Buys(reed));
            Assert.AreEqual(Refusal.ShopShut, Sells(reed, 10, 12));
            Assert.AreEqual(Refusal.ShopShut, Asked(reed, reed.Guest.Swap(10, ItemKind.Felt, reed.Body)));
            Assert.AreEqual(Refusal.ShopShut, Asked(reed, reed.Guest.TakeBack(new SoldRow(1, new Stack(ItemKind.Button, 1), 3), reed.Body)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.CloseShop(reed.Body)), "letting go always works");
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.OpenShop(ResidentKind.Crumb, reed.Body)));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.CloseShop(reed.Body)));
            Assert.AreEqual((false, ShopClosed.Chose), (reed.Guest.Counter.IsOpen, reed.Guest.Counter.Why));
            Assert.AreEqual(Refusal.ShopShut, Buys(reed));
            Assert.AreEqual((300, 12), (Coins(reed), HostsBag(reed)[10].Count));
        }

        [Test]
        public void UnknownMaterialAndAnInventedRowAreRefused()
        {
            Pc reed = AtCrumb(Customer(300, new Stack(ItemKind.Button, 12)));
            Assert.AreEqual(Refusal.NotForSale, Asked(reed, reed.Guest.Swap(10, ItemKind.Felt, reed.Body)));
            Assert.AreEqual(Refusal.Changed, TakesBack(reed, new SoldRow(1, new Stack(ItemKind.Button, 1), 3)));
            Assert.AreEqual((300, 12), (Coins(reed), HostsBag(reed)[10].Count));
        }

        [Test]
        public void WhoHasFallenOrHasNoPressLeftMayOnlyClose([Values] bool fallen)
        {
            Pc reed = AtCrumb(Customer(300)), wick = Joined(2, 158.5f);
            byte[] buy = Held(reed, reed.Guest.Buy(ItemKind.LampOil, reed.Body));
            byte[] close = Held(reed, reed.Guest.CloseShop(reed.Body));
            if (fallen)
            {
                host.Hurt(1, 500, HurtFrom.NoArmourHelps);
                Play(0.5);
            }

            // Every press there is, at once and not over the line, which may hold one back.
            reed.Guest.SortBag(reed.Body);
            byte[] sort = reed.ToHost.Sent.Last();
            reed.ToHost.Cut();
            void SpendAll()
            {
                for (int i = 0; !fallen && i < 40; i++)
                    Arrives(reed, sort);
            }

            SpendAll();
            Assert.AreEqual(Refusal.TooFast, Forged(reed, buy));
            SpendAll();
            Assert.AreEqual(Refusal.None, Forged(reed, close));
            Assert.AreEqual(300, Coins(reed));
            Assert.IsFalse(reed.Guest.Counter.IsOpen);
        }

        // ---- What is said

        [Test]
        public void OnlyThatPlayerHearsAndTheCounterComesAfterTheCharacterAndBeforeTheAnswer()
        {
            Pc reed = AtCrumb(Customer(300)), wick = Joined(2, 158.5f);
            int before = reed.ToGuest.Sent.Count;
            Assert.AreEqual(Refusal.None, Buys(reed));
            byte[] kinds = reed.ToGuest.Sent.Skip(before).Select(message => message[0])
                .Where(kind => kind == TellsCharacter || kind == TellsBag || kind == TellsCounter || kind == TellsAnswer).ToArray();
            CollectionAssert.AreEqual(new[] { TellsCharacter, TellsCounter, TellsAnswer }, kinds);
            Assert.AreEqual(0, Told(wick, TellsCounter));
        }

        [Test]
        public void TheSameRequestTwiceOrLateCountsOnce()
        {
            Pc reed = AtCrumb(Customer(300, new Stack(ItemKind.Button, 12)));
            byte[] early = Held(reed, reed.Guest.Sell(10, 1, reed.Body));
            Assert.AreEqual(Refusal.None, Buys(reed));
            host.Hear(1, early);
            Play(0.5);
            Assert.AreEqual((270, 12), (Coins(reed), HostsBag(reed)[10].Count), "a later one was answered before");
            Assert.AreEqual(Refusal.None, Sells(reed, 10, 1));
            byte[] sold = reed.ToHost.Sent.Last();
            int before = reed.ToGuest.Sent.Count;
            host.Hear(1, sold);
            Play(0.5);
            Assert.AreEqual((273, 11), (Coins(reed), HostsBag(reed)[10].Count));
            Assert.AreEqual(0, Told(reed, TellsAnswer, before), "one answer");
        }

        [Test]
        public void ForgedRequestsChangeNothing()
        {
            Pc cheat = AtCrumb(Customer(300, new Stack(ItemKind.Button, 12)));
            byte[] sell = Held(cheat, cheat.Guest.Sell(10, 12, cheat.Body));
            byte[] buy = Held(cheat, cheat.Guest.Buy(ItemKind.LampOil, cheat.Body));
            byte[] open = Held(cheat, cheat.Guest.OpenShop(ResidentKind.Crumb, cheat.Body));
            // A place that holds nothing, the tools', and one that is not there.
            foreach (byte place in new byte[] { 0, 11, 48, 255 })
                Assert.AreEqual(Refusal.Changed, Forged(cheat, sell, bytes => bytes[16] = place), place.ToString());
            // Felt where the Buttons are. They hear how their bag is, although nothing changed.
            int told = cheat.ToGuest.Sent.Count;
            Assert.AreEqual(Refusal.Changed, Forged(cheat, sell, bytes => bytes[17] = (byte)ItemKind.Felt));
            Assert.AreEqual(1, Told(cheat, TellsBag, told));
            Assert.AreEqual(Refusal.NotForSale, Forged(cheat, buy, bytes => { bytes[16] = (byte)ItemKind.Button; bytes[18] = 2; }));
            // These are no messages: a wish, a Resident and a kind that there are not.
            int before = cheat.ToGuest.Sent.Count;
            foreach (Action<byte[]> wrong in new Action<byte[]>[] { bytes => bytes[15] = 0, bytes => bytes[15] = 7, bytes => bytes[16] = 0, bytes => bytes[16] = 3 })
                Forged(cheat, open, wrong);
            Forged(cheat, buy, bytes => bytes[17] = 250);
            host.Hear(1, sell.Append((byte)0).ToArray());
            host.Hear(1, buy.Take(buy.Length - 1).ToArray());
            Play(0.5);
            Assert.AreEqual(0, Told(cheat, TellsAnswer, before));
            Assert.AreEqual((300, 12, 0), (Coins(cheat), HostsBag(cheat)[10].Count, HostsBag(cheat).CountOf(ItemKind.LampOil)));
            Assert.AreEqual(Refusal.None, Forged(cheat, sell));
            Assert.AreEqual(336, Coins(cheat));
        }

        [Test]
        public void TheGuestsPcReadsRowsAndTheSecondsThatAreLeft()
        {
            Pc reed = Joined(1);
            byte[] buy = Held(reed, reed.Guest.Buy(ItemKind.LampOil, reed.Body));
            byte[] oil = buy.Skip(16).ToArray();
            byte[] Counter(float seconds) => new byte[] { TellsCounter, 0, 1, 2, 3, 0, 1 }
                .Concat(BitConverter.GetBytes(7)).Concat(BitConverter.GetBytes((ushort)12)).Concat(BitConverter.GetBytes(48))
                .Concat(oil).Concat(BitConverter.GetBytes(seconds)).ToArray();

            byte[] good = Counter(42);
            byte[] pegsWithARow = Counter(42);
            pegsWithARow[2] = (byte)ResidentKind.Peg;
            foreach (byte[] wrong in new[] { pegsWithARow, Counter(61), Counter(-1), Counter(float.NaN),
                good.Append((byte)0).ToArray(), good.Take(good.Length - 1).ToArray() })
            {
                reed.Guest.Hear(wrong);
                Assert.AreEqual(ResidentKind.None, reed.Guest.Counter.With);
            }
            reed.Guest.Hear(good);
            ShopNow now = reed.Guest.Counter;
            Assert.AreEqual((false, ResidentKind.Crumb, ShopClosed.Hit, 3, 42f), (now.IsOpen, now.With, now.Why, now.PotionsToday, now.SecondsLeft));
            SoldRow row = now.Rows.Single();
            Assert.AreEqual((7, new Stack(ItemKind.LampOil, 12), 48), (row.Number, row.Things, row.Coins));
        }

        [Test]
        public void TheHostsOwnPlayerShopsAsAGuestDoes()
        {
            CrumbStands();
            SavedCharacter character = Customer(41, new Stack(ItemKind.Button, 12));
            Pc wick = JoinedHere(1, 160.5f, character);
            Assert.AreEqual(Refusal.None, wick.Guest.OpenShop(ResidentKind.Crumb, wick.Body));
            Assert.IsTrue(wick.Guest.Counter.IsOpen);
            Assert.AreEqual(Refusal.None, wick.Guest.Buy(ItemKind.RestPotion, wick.Body));
            Assert.AreEqual(Refusal.None, wick.Guest.Sell(10, 12, wick.Body));
            Assert.AreEqual((47, 1, 1), (character.Coins, character.Bag.CountOf(ItemKind.RestPotion), wick.Guest.Counter.PotionsToday));
            Assert.IsTrue(character.Known.Contains(ItemKind.RestPotion), "at once");
            Assert.AreEqual(Refusal.None, wick.Guest.CloseShop(wick.Body));
            Assert.IsFalse(wick.Guest.Counter.IsOpen);
        }

        // ---- What a character has held

        [Test]
        public void WhatHasBeenInTheBagIsKnownForGood([Values] bool isTheHosts)
        {
            SavedCharacter character = Customer(0, new Stack(ItemKind.BedSpring, 1));
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, character) : Joined(1, character: character);
            // At once: no Play here, because the next tick would learn it as well.
            foreach (ItemKind kind in new[] { ItemKind.BedSpring, ItemKind.StrayHand, ItemKind.ScrapPick })
                Assert.IsTrue(host.WhoIs(1).Known.Contains(kind), kind.ToString());
            // Thrown away, and something else put there.
            HostsBag(reed).Put(10, new Stack(ItemKind.Felt, 1));
            Play(0.5);
            Assert.IsTrue(reed.Character.Known.Contains(ItemKind.BedSpring));
            Assert.IsTrue(reed.Character.Known.Contains(ItemKind.Felt), "from the bag alone");
            Assert.IsTrue(host.WhoIs(1).Known.Contains(ItemKind.BedSpring));
            Assert.IsFalse(reed.Character.Known.Contains(ItemKind.Button));
        }

        [Test]
        public void ACharacterWhoComesBackKnowsWhatEitherCopyKnew()
        {
            Pc reed = Joined(1, character: Customer(0, new Stack(ItemKind.BedSpring, 1)));
            Guid id = reed.Character.Id;
            Leave(reed);
            var other = new SavedCharacter(id, "Reed", Customer(0, new Stack(ItemKind.Felt, 1)).Bag);
            reed = Joined(1, character: other);
            Assert.IsTrue(reed.Character.Known.Contains(ItemKind.BedSpring));
            Assert.IsTrue(host.WhoIs(1).Known.Contains(ItemKind.BedSpring));
        }
    }
}
