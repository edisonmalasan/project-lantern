using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [TestCase(ItemKind.Bun)]
        [TestCase(ItemKind.ColdBun)]
        public void BunStaysWithItsCarrierAcrossChestAndShopRequestsUntilTheLineBreaks(ItemKind kind)
        {
            Chest chest = ChestWith(new Stack(ItemKind.Felt, 3));
            int id = loose.Add(new Stack(kind, 1), OnGround(160));
            Pc reed = AtCrumb(Customer(4));
            Assert.AreEqual(Refusal.None, Asked(reed, reed.Guest.PickUp(id, reed.Body)));
            int place = Enumerable.Range(1, Bag.Places - 1).Single(i => reed.Character.Bag[i].Kind == kind);
            Assert.That(place, Is.InRange(1, 7));
            Assert.AreEqual(Refusal.Changed, Asked(reed, reed.Guest.SendToOtherSide(Box, Place.InBag(place), reed.Body)));
            Assert.AreEqual(Refusal.Changed, Asked(reed,
                reed.Guest.MoveInChest(Box, Place.InChest(0), Place.InBag(place), false, reed.Body)));
            Assert.AreEqual(new Stack(ItemKind.Felt, 3), chest[0]);
            Assert.AreEqual(Refusal.NotForSale, Sells(reed, place, 1));
            Assert.AreEqual(Refusal.NotForSale, Asked(reed, reed.Guest.Swap(place, ItemKind.Scrap, reed.Body)));
            // Buying sends the whole character, including the bun.
            Assert.AreEqual(Refusal.None, Buys(reed, ItemKind.LampOil));
            Assert.AreEqual(kind, reed.Character.Bag[place].Kind);
            AssertAsTold(reed);
            Bag bag = HostsBag(reed);
            Leave(reed);
            Assert.IsTrue(bag[place].IsNothing);
            Assert.AreEqual(1, bag.CountOf(ItemKind.LampOil));
        }
    }

    // #99. The two Items have the same rules wherever they are carried.
    public sealed class BunTests
    {
        [TestCase(137, "Bun")]
        [TestCase(138, "Cold bun")]
        public void OneForPegAlone(int number, string name)
        {
            ItemKind kind = (ItemKind)number;
            Item item = Item.Of(kind);
            Assert.AreEqual((name, ItemGroup.Other, 2, 1), (item.Name, item.Group, item.Stage, item.Largest));
            Assert.AreEqual(NoSale.Quest, Prices.Pays(kind).Why);
            Assert.IsFalse(Prices.MaySwap(kind, ItemKind.Scrap));
            Assert.IsFalse(Prices.MaySwap(ItemKind.Button, kind));
            var bag = new Bag();
            bag.Put(1, new Stack(kind, 1));
            Assert.IsFalse(bag.Wear(1, kind));
            var who = new SavedCharacter(Guid.NewGuid(), "Reed", bag);
            Assert.IsFalse(new Thefts().Grab(1, who, new Rolls(below => 0)));
            Assert.AreEqual(kind, bag[1].Kind);
            Assert.Throws<ArgumentException>(() => who.Owed.Add(new Stack(kind, 1)));
            Assert.Throws<ArgumentException>(() => new Chest().Put(0, new Stack(kind, 1)));
        }

        [TestCase(ItemKind.Bun)]
        [TestCase(ItemKind.ColdBun)]
        public void EnteringDropsAnOldBunBeforeMakingRoomForWhatIsOwed(ItemKind kind)
        {
            var bag = new Bag();
            for (int i = 1; i < Bag.Places; i++)
                bag.Put(i, new Stack(ItemKind.Brick, 1));
            bag.Put(1, new Stack(kind, 1), favourite: true);
            var who = new SavedCharacter(Guid.NewGuid(), "Wren", bag);
            who.Owed.Add(new Stack(ItemKind.RestPotion, 2));
            var visits = new Visits();
            Assert.AreEqual(Entered.AsBrought, visits.Enter(who, Guid.NewGuid()));
            Assert.AreEqual(new Stack(ItemKind.RestPotion, 2), bag[1]);
            Assert.IsTrue(who.Owed.IsNothing);
            Assert.IsFalse(bag.IsFavourite(1));
            bag.Put(47, new Stack(kind, 1));
            Assert.AreEqual(Entered.AlreadyHere, visits.Enter(who, Guid.NewGuid()));
            Assert.AreEqual(kind, bag[47].Kind, "a refused join cannot take the real carrier's bun");
            who.Owed.Add(new Stack(ItemKind.Felt, 1));
            visits.Leave(who.Id);
            Assert.AreEqual(new Stack(ItemKind.Felt, 1), bag[47]);
            Assert.IsTrue(who.Owed.IsNothing);
        }

        [TestCase(ItemKind.Bun)]
        [TestCase(ItemKind.ColdBun)]
        public void TakesTheFirstFreePlaceOnTheBarThenTheRows(ItemKind kind)
        {
            var gave = new Bag();
            var took = new Bag();
            for (int i = 1; i < Bag.QuickPlaces; i++)
            {
                if (i != 5 && i != 7)
                    gave.Put(i, new Stack(ItemKind.Button, 1));
                if (i != 2)
                    took.Put(i, new Stack(ItemKind.Button, 1));
            }
            var bun = new Stack(kind, 1);
            Assert.IsTrue(gave.Add(bun).IsNothing);
            Assert.AreEqual(bun, gave[5]);
            var ground = new LooseItems();
            int id = ground.Throw(gave, 5, kind, 1, 1, 100, new Spot(5, 5));
            Assert.AreEqual(1, ground.PickUp(id, took, 2, 101));
            Assert.AreEqual(bun, took[2]);
            id = ground.Throw(took, 2, kind, 1, 2, 102, new Spot(5, 5));
            took.Put(2, new Stack(ItemKind.Felt, 1));
            ground.Carry(id);
            Assert.AreEqual(1, ground.Bring(id, took));
            Assert.AreEqual(bun, took[8]);
        }

        [TestCase(ItemKind.Bun)]
        [TestCase(ItemKind.ColdBun)]
        public void NeitherAnExchangeNorMovingTheWholeBagCanLeaveItInAChest(ItemKind kind)
        {
            var bag = new Bag();
            var chest = new Chest();
            var bun = new Stack(kind, 1);
            bag.Put(12, bun);
            chest.Put(0, new Stack(ItemKind.Felt, 5));
            Place from = Place.InBag(12), empty = Place.InChest(1), felt = Place.InChest(0);
            int was = chest.Version;
            Assert.IsFalse(chest.Move(bag, from, kind, empty, null));
            Assert.IsFalse(chest.MoveHalf(bag, from, kind, empty, null));
            Assert.IsFalse(chest.Move(bag, from, kind, felt, ItemKind.Felt));
            Assert.IsFalse(chest.Move(bag, felt, ItemKind.Felt, from, kind));
            Assert.IsFalse(chest.Send(bag, from, kind));
            Assert.AreEqual(was, chest.Version);
            bag.Put(11, new Stack(ItemKind.Button, 3));
            Assert.AreEqual(3, chest.PutAllIn(bag));
            Assert.AreEqual(bun, bag[12]);
            Assert.AreEqual(new Stack(ItemKind.Button, 3), chest[1]);
        }
    }
}
