using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class ChestTests
    {
        private const ItemKind Stone = ItemKind.Stone, Silt = ItemKind.Silt, Timber = ItemKind.Timber, Hand = ItemKind.StrayHand;

        private static Stack Of(ItemKind kind, int count) => new Stack(kind, count);

        private static Bag BagWith(params (int Place, ItemKind Kind, int Count)[] stacks)
        {
            var bag = new Bag();
            foreach ((int place, ItemKind kind, int count) in stacks)
                bag.Put(place, Of(kind, count));
            return bag;
        }

        private static Chest ChestWith(params (int Place, ItemKind Kind, int Count)[] stacks)
        {
            var chest = new Chest();
            foreach ((int place, ItemKind kind, int count) in stacks)
                chest.Put(place, Of(kind, count));
            return chest;
        }

        private static Place InBag(int place) => Place.InBag(place);
        private static Place InChest(int place) => Place.InChest(place);

        /// <summary>Every stack of both, as "B9=10 x Stone" and "C0=...", favourites with a star.</summary>
        private static string Both(Bag bag, Chest chest) => string.Join("; ",
            Enumerable.Range(0, Bag.Places).Where(i => !bag[i].IsNothing)
                .Select(i => $"B{i}={bag[i].Count} {bag[i].Kind}{(bag.IsFavourite(i) ? "*" : "")}")
                .Concat(Enumerable.Range(0, Chest.Places).Where(i => !chest[i].IsNothing)
                    .Select(i => $"C{i}={chest[i].Count} {chest[i].Kind}")));

        [Test]
        public void AChestHasFortyPlacesAndAnEmptyOneSaysSo()
        {
            var chest = new Chest();
            int before = chest.Version;

            Assert.AreEqual(40, Chest.Places);
            Assert.IsTrue(chest.IsEmpty);
            chest.Put(39, Of(Stone, 1));
            Assert.IsFalse(chest.IsEmpty);
            Assert.AreNotEqual(before, chest.Version);
            Assert.Throws<ArgumentOutOfRangeException>(() => chest.Put(40, Of(Stone, 1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => chest.Put(-1, Of(Stone, 1)));
        }

        [Test]
        public void AStackMovesBothWaysAndWithinTheChest()
        {
            Bag bag = BagWith((9, Stone, 10));
            var chest = new Chest();
            int bagBefore = bag.Version, chestBefore = chest.Version;

            Assert.IsTrue(chest.Move(bag, InBag(9), Stone, InChest(2), null));
            Assert.AreEqual("C2=10 Stone", Both(bag, chest));
            Assert.AreNotEqual(bagBefore, bag.Version);
            Assert.AreNotEqual(chestBefore, chest.Version);

            Assert.IsTrue(chest.Move(bag, InChest(2), Stone, InChest(5), null));
            Assert.IsTrue(chest.Move(bag, InChest(5), Stone, InBag(20), null));
            Assert.AreEqual("B20=10 Stone", Both(bag, chest));
        }

        [Test]
        public void ItAddsUpOnTheSameThingAndSwapsWithAnother()
        {
            Bag bag = BagWith((9, Stone, 10), (10, Silt, 3));
            Chest chest = ChestWith((0, Stone, 995), (1, Timber, 7));

            Assert.IsTrue(chest.Move(bag, InBag(9), Stone, InChest(0), Stone));
            Assert.AreEqual("B9=6 Stone; B10=3 Silt; C0=999 Stone; C1=7 Timber", Both(bag, chest));
            Assert.IsFalse(chest.Move(bag, InBag(9), Stone, InChest(0), Stone), "It is full.");

            Assert.IsTrue(chest.Move(bag, InBag(10), Silt, InChest(1), Timber));
            Assert.AreEqual("B9=6 Stone; B10=7 Timber; C0=999 Stone; C1=3 Silt", Both(bag, chest));
            Assert.IsTrue(chest.Move(bag, InChest(1), Silt, InBag(10), Timber));
            Assert.AreEqual("B9=6 Stone; B10=3 Silt; C0=999 Stone; C1=7 Timber", Both(bag, chest));
            Assert.IsTrue(chest.Move(bag, InChest(0), Stone, InChest(1), Timber));
            Assert.AreEqual("B9=6 Stone; B10=3 Silt; C0=7 Timber; C1=999 Stone", Both(bag, chest));
        }

        [Test]
        public void HalfIsRoundedUpAndNeverSwaps()
        {
            Bag bag = BagWith((9, Stone, 9));
            Chest chest = ChestWith((1, Timber, 7));

            Assert.IsFalse(chest.MoveHalf(bag, InBag(9), Stone, InChest(1), Timber));
            Assert.IsTrue(chest.MoveHalf(bag, InBag(9), Stone, InChest(0), null));
            Assert.AreEqual("B9=4 Stone; C0=5 Stone; C1=7 Timber", Both(bag, chest));
            Assert.IsTrue(chest.MoveHalf(bag, InChest(0), Stone, InBag(9), Stone));
            Assert.AreEqual("B9=7 Stone; C0=2 Stone; C1=7 Timber", Both(bag, chest));
        }

        [Test]
        public void ARequestThatDoesNotFitWhatIsThereChangesNothing()
        {
            Bag bag = BagWith((9, Stone, 10), (10, Silt, 3));
            Chest chest = ChestWith((0, Timber, 5), (1, Silt, 2));
            string before = Both(bag, chest);
            int bagVersion = bag.Version, chestVersion = chest.Version;

            (Place From, Thing Seen, Place To, Thing There, string Why)[] requests =
            {
                (InChest(0), Stone, InBag(20), null, "another Thing is there now"),
                (InChest(2), Timber, InBag(20), null, "the place is empty now"),
                (InChest(2), null, InBag(20), null, "nothing to move"),
                (InChest(2), null, InChest(0), Timber, "nothing to move, or the other one would move backwards"),
                (InBag(9), Stone, InChest(1), null, "a friend put something where it was to go"),
                (InBag(9), Stone, InChest(2), Silt, "a friend took what was to be swapped"),
                (InBag(9), Stone, InChest(0), Silt, "the target holds another Thing than seen"),
                (InBag(9), Stone, InBag(20), null, "both in the bag: that is the bag's own rule"),
                (InChest(0), Timber, InChest(0), Timber, "from a place onto itself"),
                (InBag(0), null, InChest(2), null, "the tools' place"),
                (InChest(0), Timber, InBag(0), null, "onto the tools' place"),
                (InBag(48), Stone, InChest(2), null, "no such place"),
                (InBag(-1), Stone, InChest(2), null, "no such place"),
                (InBag(9), Stone, InChest(40), null, "no such place"),
                (InChest(-1), Stone, InBag(20), null, "no such place"),
                (InChest(int.MinValue), Stone, InBag(20), null, "no such place"),
                (InBag(int.MaxValue), Stone, InChest(2), null, "no such place"),
                (default, Stone, InChest(2), null, "a request with nothing in it"),
                (InChest(0), Timber, default, null, "onto a place nobody filled in"),
            };
            foreach ((Place from, Thing seen, Place to, Thing there, string why) in requests)
            {
                Assert.IsFalse(chest.Move(bag, from, seen, to, there), why);
                Assert.IsFalse(chest.MoveHalf(bag, from, seen, to, there), why);
                Assert.AreEqual(before, Both(bag, chest), why);
            }
            Assert.IsFalse(chest.Send(bag, InChest(0), Stone));
            Assert.IsFalse(chest.Send(bag, InChest(40), Stone));
            Assert.IsFalse(chest.Send(bag, InBag(0), null));
            Assert.IsFalse(chest.Send(bag, default, null));
            Assert.AreEqual((before, bagVersion, chestVersion), (Both(bag, chest), bag.Version, chest.Version));
        }

        [Test]
        public void AFavouriteNeverGoesIntoAChest()
        {
            Bag bag = BagWith((9, Stone, 10), (10, Silt, 3));
            bag.Mark(9, Stone, true);
            bag.Mark(10, Silt, true);
            Chest chest = ChestWith((0, Timber, 5), (1, Silt, 2));
            string before = Both(bag, chest);

            Assert.IsFalse(chest.Move(bag, InBag(9), Stone, InChest(2), null));
            Assert.IsFalse(chest.MoveHalf(bag, InBag(9), Stone, InChest(2), null));
            Assert.IsFalse(chest.Send(bag, InBag(9), Stone));
            Assert.IsFalse(chest.Move(bag, InBag(10), Silt, InChest(1), Silt));
            Assert.IsFalse(chest.Move(bag, InChest(0), Timber, InBag(9), Stone), "A swap would put it in.");
            Assert.AreEqual(before, Both(bag, chest));

            Assert.IsTrue(chest.Move(bag, InChest(1), Silt, InBag(10), Silt), "Onto a favourite it may come.");
            Assert.AreEqual("B9=10 Stone*; B10=5 Silt*; C0=5 Timber", Both(bag, chest));
        }

        [Test]
        public void SendingFillsStartedStacksFirstAndLeavesWhatDoesNotFit()
        {
            Bag bag = BagWith((9, Stone, 500));
            Chest chest = ChestWith((3, Stone, 900));

            Assert.IsTrue(chest.Send(bag, InBag(9), Stone));
            Assert.AreEqual("C0=401 Stone; C3=999 Stone", Both(bag, chest));
            Assert.IsTrue(chest.Send(bag, InChest(0), Stone));
            Assert.AreEqual("B1=401 Stone; C3=999 Stone", Both(bag, chest), "As picking up does: a Block goes to the quick bar.");

            var full = new Chest();
            for (int place = 0; place < Chest.Places; place++)
                full.Put(place, Of(Stone, place == 7 ? 990 : 999));
            Assert.IsTrue(full.Send(bag, InBag(1), Stone));
            Assert.AreEqual(392, bag.CountOf(Stone));
            var before = (bag.Version, full.Version);
            Assert.IsFalse(full.Send(bag, InBag(1), Stone), "There is no room at all.");
            Assert.AreEqual(before, (bag.Version, full.Version));
        }

        [Test]
        public void TwoPlayersInOneChestTheSecondToAskGetsNothing()
        {
            Chest chest = ChestWith((0, Stone, 10));
            Bag wick = new Bag(), reed = new Bag();

            Assert.IsTrue(chest.Move(wick, InChest(0), Stone, InBag(9), null));
            Assert.IsFalse(chest.Move(reed, InChest(0), Stone, InBag(9), null));
            Assert.IsFalse(chest.Send(reed, InChest(0), Stone));

            Assert.AreEqual((10, 0), (wick.CountOf(Stone), reed.CountOf(Stone)));
        }

        [Test]
        public void AddToWhatIsHereTakesOnlyKindsTheChestHasAndSparesTheQuickBarAndFavourites()
        {
            Bag bag = BagWith((1, Stone, 5), (9, Stone, 10), (10, Silt, 3), (11, Timber, 4), (12, Stone, 7), (47, Hand, 1));
            bag.Put(13, new Stack(new Thing(Hand, tuning: Tuning.Airy), 1));
            bag.Mark(12, Stone, true);
            Chest chest = ChestWith((0, Stone, 1), (1, Hand, 1));

            Assert.AreEqual(12, chest.AddToWhatIsHere(bag));

            Assert.AreEqual("B1=5 Stone; B10=3 Silt; B11=4 Timber; B12=7 Stone*; C0=11 Stone; C1=2 StrayHand; C2=1 StrayHand",
                Both(bag, chest));
            Assert.AreEqual(Tuning.Airy, chest[2].Thing.Tuning);
            Assert.AreEqual(0, chest.AddToWhatIsHere(bag));
            Assert.AreEqual(0, new Chest().AddToWhatIsHere(bag));
        }

        [Test]
        public void PutAllInTakesTheRowsAndTakeAllBringsEverythingThatFits()
        {
            Bag bag = BagWith((1, Stone, 5), (9, Stone, 10), (10, Silt, 3));
            bag.Put(12, Of(Timber, 7), true);
            var chest = new Chest();

            Assert.AreEqual(13, chest.PutAllIn(bag));
            Assert.AreEqual("B1=5 Stone; B12=7 Timber*; C0=10 Stone; C1=3 Silt", Both(bag, chest));

            Assert.AreEqual(13, chest.TakeAll(bag));
            Assert.AreEqual("B1=15 Stone; B2=3 Silt; B12=7 Timber*", Both(bag, chest));

            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, Of(Stone, place == 30 ? 997 : 999));
            chest.Put(4, Of(Silt, 1));
            chest.Put(5, Of(Stone, 10));
            Assert.AreEqual(2, chest.TakeAll(bag));
            Assert.AreEqual((Of(Silt, 1), Of(Stone, 8)), (chest[4], chest[5]));
        }

        [Test]
        public void SortingAChestJoinsAndOrdersAsTheBagDoes()
        {
            Chest chest = ChestWith((39, Timber, 4), (5, Stone, 990), (20, Stone, 20), (1, Hand, 1));
            int before = chest.Version;

            chest.Sort();

            Assert.AreEqual("C0=1 StrayHand; C1=999 Stone; C2=11 Stone; C3=4 Timber", Both(new Bag(), chest));
            Assert.AreNotEqual(before, chest.Version);
            before = chest.Version;
            chest.Sort();
            Assert.AreEqual(before, chest.Version);
        }

        [Test]
        public void TheMarkNotForCraftingIsSetByEitherFriend()
        {
            var chest = new Chest();
            int before = chest.Version;

            Assert.IsFalse(chest.NotForCrafting);
            Assert.IsTrue(chest.SetNotForCrafting(true));
            Assert.IsTrue(chest.NotForCrafting);
            Assert.AreNotEqual(before, chest.Version);
            before = chest.Version;
            Assert.IsFalse(chest.SetNotForCrafting(true));
            Assert.AreEqual(before, chest.Version);
            Assert.IsTrue(chest.SetNotForCrafting(false));
            Assert.IsFalse(chest.NotForCrafting);
        }

        [Test]
        public void OnlyAnEmptyChestCanBeTakenAway()
        {
            Chest chest = ChestWith((7, Stone, 1));
            var bag = new Bag();

            Assert.IsFalse(chest.TakeAway());
            Assert.IsFalse(chest.IsGone);
            chest.Move(bag, InChest(7), Stone, InBag(9), null);
            int before = chest.Version;

            Assert.IsTrue(chest.TakeAway());
            Assert.AreNotEqual(before, chest.Version, "Or the friends would not hear of it.");
            Assert.IsTrue(chest.IsGone);
            Assert.IsFalse(chest.TakeAway(), "Or it would be given back twice.");
        }

        [Test]
        public void ALateRequestForAChestThatIsGonePutsNothingIntoIt()
        {
            Bag bag = BagWith((9, Stone, 10));
            var chest = new Chest();
            chest.TakeAway();
            int before = bag.Version;

            Assert.IsFalse(chest.Move(bag, InBag(9), Stone, InChest(0), null));
            Assert.IsFalse(chest.MoveHalf(bag, InBag(9), Stone, InChest(0), null));
            Assert.IsFalse(chest.Send(bag, InBag(9), Stone));
            Assert.AreEqual(0, chest.PutAllIn(bag));
            Assert.AreEqual(0, chest.AddToWhatIsHere(bag));
            Assert.IsFalse(chest.SetNotForCrafting(true));

            Assert.AreEqual((10, before), (bag.CountOf(Stone), bag.Version));
            Assert.IsTrue(chest.IsEmpty);
        }

        [Test]
        public void AChestThatIsGoneGivesNothingAndIsNotSorted()
        {
            var chest = new Chest();
            chest.TakeAway();
            // Only loading still puts something into a chest that is gone.
            chest.Put(20, Of(Stone, 3));
            chest.Put(30, Of(Stone, 4));
            var bag = new Bag();
            var before = (chest.Version, bag.Version);

            Assert.AreEqual(0, chest.TakeAll(bag));
            chest.Sort();

            Assert.AreEqual("C20=3 Stone; C30=4 Stone", Both(bag, chest));
            Assert.AreEqual(before, (chest.Version, bag.Version));
        }

        [Test]
        public void EveryRequestNeedsABag()
        {
            Chest chest = ChestWith((0, Stone, 1)), gone = new Chest();
            gone.TakeAway();
            int before = chest.Version;

            foreach (Chest asked in new[] { chest, gone })
                foreach (TestDelegate request in new TestDelegate[]
                {
                    () => asked.Move(null, InChest(0), Stone, InChest(1), null),
                    () => asked.MoveHalf(null, InChest(0), Stone, InChest(1), null),
                    () => asked.Send(null, InChest(0), Stone),
                    () => asked.AddToWhatIsHere(null),
                    () => asked.PutAllIn(null),
                    () => asked.TakeAll(null),
                })
                    Assert.AreEqual("bag", Assert.Throws<ArgumentNullException>(request).ParamName);

            Assert.AreEqual(before, chest.Version);
        }
    }
}
