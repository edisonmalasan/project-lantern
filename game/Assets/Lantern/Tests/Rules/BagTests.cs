using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class BagTests
    {
        private const int Row = Bag.QuickPlaces, Last = Bag.Places - 1;
        private const ItemKind Stone = ItemKind.Stone, Silt = ItemKind.Silt, Rubble = ItemKind.Rubble,
            Timber = ItemKind.Timber, Ore = ItemKind.BrassOre, Hand = ItemKind.StrayHand;

        private static Stack Of(ItemKind kind, int count) => new Stack(kind, count);

        private static Bag With(params (int place, ItemKind kind, int count)[] stacks)
        {
            var bag = new Bag();
            foreach ((int place, ItemKind kind, int count) in stacks)
                bag.Put(place, Of(kind, count));
            return bag;
        }

        /// <summary>Stone in every place, each stack full.</summary>
        private static Bag Full() => With(Enumerable.Range(1, Last).Select(place => (place, Stone, 999)).ToArray());

        [Test]
        public void PutSaysWhatIsThereForLoadingAndForAGuestsCopy()
        {
            var bag = new Bag();

            bag.Put(5, Of(Stone, 7), true);
            Assert.AreEqual(Of(Stone, 7), bag[5]);
            Assert.IsTrue(bag.IsFavourite(5));
            bag.Put(5, default, true);
            Assert.IsTrue(bag[5].IsNothing);
            Assert.IsFalse(bag.IsFavourite(5), "Nothing is no favourite.");

            foreach (int wrong in new[] { Bag.ToolPlace, -1, Bag.Places })
                Assert.Throws<ArgumentOutOfRangeException>(() => bag.Put(wrong, Of(Stone, 1)));
        }

        // Adding

        [Test]
        public void ThingsForTheHandGoToTheQuickBarAndMaterialsToTheRows()
        {
            var bag = new Bag();

            bag.Add(Of(Stone, 1));
            bag.Add(Of(Hand, 1));
            bag.Add(Of(Ore, 1));

            Assert.AreEqual(Of(Stone, 1), bag[1], "Place 0 belongs to the tools.");
            Assert.AreEqual(Of(Hand, 1), bag[2]);
            Assert.AreEqual(Of(Ore, 1), bag[Row]);
        }

        [Test]
        public void WhenTheirOwnPartIsFullTheyGoToTheOther()
        {
            Bag quickFull = With(Enumerable.Range(1, 7).Select(place => (place, Stone, 999)).ToArray());
            quickFull.Add(Of(Silt, 1));
            Assert.AreEqual(Of(Silt, 1), quickFull[Row]);

            Bag rowsFull = With(Enumerable.Range(Row, 40).Select(place => (place, Stone, 999)).ToArray());
            rowsFull.Add(Of(Ore, 1));
            Assert.AreEqual(Of(Ore, 1), rowsFull[1]);
        }

        [Test]
        public void AStartedStackIsFilledBeforeAFreePlaceIsUsed()
        {
            Bag bag = With((3, Ore, 990), (Row + 5, Silt, 10));

            Assert.IsTrue(bag.Add(Of(Ore, 20)).IsNothing);
            Assert.IsTrue(bag.Add(Of(Silt, 5)).IsNothing);

            Assert.AreEqual(Of(Ore, 999), bag[3]);
            Assert.AreEqual(Of(Ore, 11), bag[Row]);
            Assert.AreEqual(Of(Silt, 15), bag[Row + 5]);
        }

        [Test]
        public void OfTwoStartedStacksTheFirstIsFilledFirst()
        {
            Bag bag = With((2, Stone, 990), (12, Stone, 10));
            bag.Add(Of(Stone, 12));
            Assert.AreEqual((Of(Stone, 999), Of(Stone, 13)), (bag[2], bag[12]));
        }

        [Test]
        public void WhenNothingFitsNothingChanged()
        {
            Bag bag = Full();
            int before = bag.Version;
            bag.Add(Of(Stone, 5));
            bag.Add(Of(Hand, 1));
            Assert.AreEqual(before, bag.Version);
        }

        [Test]
        public void WeaponsThatAreTheSameShareAPlaceUpTo99()
        {
            Bag bag = With((1, Hand, 98));
            bag.Add(Of(Hand, 3));

            Assert.AreEqual((Of(Hand, 99), Of(Hand, 2)), (bag[1], bag[2]));
        }

        [Test]
        public void WhatDoesNotFitIsGivenBackAndTheToolPlaceStaysEmpty()
        {
            Bag bag = Full();
            bag.Put(5, Of(Stone, 997));

            Assert.AreEqual(Of(Stone, 8), bag.Add(Of(Stone, 10)));
            Assert.AreEqual(Of(Silt, 3), bag.Add(Of(Silt, 3)));

            Assert.AreEqual(47 * 999, bag.CountOf(Stone));
            Assert.IsTrue(bag[Bag.ToolPlace].IsNothing);
        }

        // Moving

        [Test]
        public void MovingToAFreePlaceMoves()
        {
            Bag bag = With((1, Stone, 7));

            Assert.IsTrue(bag.Move(1, Last, Stone));

            Assert.AreEqual((default(Stack), Of(Stone, 7)), (bag[1], bag[Last]));
        }

        [Test]
        public void MovingToTheSameKindAddsUpAndLeavesTheRest()
        {
            Bag bag = With((1, Stone, 600), (9, Stone, 500));

            Assert.IsTrue(bag.Move(1, 9, Stone));

            Assert.AreEqual((Of(Stone, 101), Of(Stone, 999)), (bag[1], bag[9]));
            Assert.IsFalse(bag.Move(1, 9, Stone), "It is full now.");
        }

        [Test]
        public void MovingToAnotherKindSwapsTheTwoAndTheirFavouriteMarks()
        {
            Bag bag = With((1, Stone, 5), (9, Silt, 6));
            bag.Mark(1, Stone, true);

            Assert.IsTrue(bag.Move(1, 9, Stone));

            Assert.AreEqual((Of(Silt, 6), Of(Stone, 5)), (bag[1], bag[9]));
            Assert.AreEqual((false, true), (bag.IsFavourite(1), bag.IsFavourite(9)));
        }

        [Test]
        public void HalfIsRoundedUpAndGoesToAFreePlaceOrTheSameKind()
        {
            Bag bag = With((1, Stone, 7), (9, Silt, 6));

            Assert.IsTrue(bag.MoveHalf(1, 2, Stone));
            Assert.AreEqual((Of(Stone, 3), Of(Stone, 4)), (bag[1], bag[2]));
            Assert.IsTrue(bag.MoveHalf(1, 2, Stone));
            Assert.AreEqual((Of(Stone, 1), Of(Stone, 6)), (bag[1], bag[2]));
            Assert.IsTrue(bag.MoveHalf(1, 2, Stone), "Half of one is that one.");
            Assert.AreEqual((default(Stack), Of(Stone, 7)), (bag[1], bag[2]));

            Assert.IsFalse(bag.MoveHalf(2, 9, Stone), "Half a stack cannot swap.");
            Assert.AreEqual((Of(Stone, 7), Of(Silt, 6)), (bag[2], bag[9]));
        }

        [Test]
        public void HalfThatDoesNotFitStaysWhereItWas()
        {
            Bag bag = With((1, Stone, 100), (2, Stone, 990));

            Assert.IsTrue(bag.MoveHalf(1, 2, Stone));

            Assert.AreEqual((Of(Stone, 91), Of(Stone, 999)), (bag[1], bag[2]));
            Assert.IsFalse(bag.MoveHalf(1, 2, Stone));
        }

        [Test]
        public void ARequestThatDoesNotFitTheBagChangesNothing()
        {
            Bag bag = With((1, Stone, 7), (9, Silt, 6));
            int before = bag.Version;

            // Something else is there by now, or nothing.
            Assert.IsFalse(bag.Move(1, 2, Silt));
            Assert.IsFalse(bag.Move(1, 2, new Thing(Stone, 2)), "The same kind, but not the same thing.");
            Assert.IsFalse(bag.MoveHalf(1, 2, Silt));
            Assert.IsFalse(bag.Use(1, Silt));
            Assert.IsFalse(bag.Mark(1, Silt, true));
            Assert.IsFalse(bag.Move(3, 4, null));
            Assert.IsFalse(bag.Move(3, 1, null), "Nothing cannot swap with something.");
            Assert.IsFalse(bag.MoveHalf(3, 4, null));
            Assert.IsFalse(bag.Mark(3, null, true));
            Assert.IsFalse(bag.Use(3, null));
            // Numbers from another PC can be anything.
            foreach (int wrong in new[] { Bag.ToolPlace, -1, Bag.Places, int.MaxValue, int.MinValue })
            {
                Assert.IsFalse(bag.Move(1, wrong, Stone));
                Assert.IsFalse(bag.MoveHalf(1, wrong, Stone));
                foreach (Thing seen in new Thing[] { Stone, null })
                {
                    Assert.IsFalse(bag.Move(wrong, 2, seen));
                    Assert.IsFalse(bag.Use(wrong, seen));
                    Assert.IsFalse(bag.Mark(wrong, seen, true));
                }
            }
            Assert.IsFalse(bag.Move(1, 1, Stone), "Onto itself.");
            Assert.IsFalse(bag.MoveHalf(1, 1, Stone));

            Assert.AreEqual(before, bag.Version);
            Assert.AreEqual((Of(Stone, 7), Of(Silt, 6)), (bag[1], bag[9]));
        }

        // Favourites

        [Test]
        public void AJoinedStackIsAFavouriteIfEitherWasAndSoAreBothHalves()
        {
            Bag bag = With((1, Stone, 8), (9, Stone, 2));
            bag.Mark(1, Stone, true);

            bag.MoveHalf(1, 2, Stone);
            Assert.IsTrue(bag.IsFavourite(1) && bag.IsFavourite(2));

            bag.Move(1, 9, Stone);
            Assert.IsTrue(bag.IsFavourite(9), "The favourite came to it.");
            Assert.IsFalse(bag.IsFavourite(1), "Nothing is there any more.");

            bag.Mark(9, Stone, false);
            bag.Move(9, 2, Stone);
            Assert.IsTrue(bag.IsFavourite(2), "It came to the favourite.");
        }

        [Test]
        public void AFavouriteStaysOneWhenItIsMovedToAFreePlaceAndWhenOneIsUsed()
        {
            Bag bag = With((1, Stone, 3));
            bag.Mark(1, Stone, true);

            bag.Use(1, Stone);
            Assert.IsTrue(bag.IsFavourite(1));
            bag.Move(1, 9, Stone);
            Assert.AreEqual((false, true), (bag.IsFavourite(1), bag.IsFavourite(9)));
        }

        // Sorting

        [Test]
        public void SortingJoinsThenGoesByGroupStageAndNameAndLeavesTheQuickBar()
        {
            Bag bag = With((1, Timber, 1), (3, Stone, 7), (Row, Ore, 3), (Row + 2, Silt, 4), (Row + 9, Hand, 1),
                (Row + 12, Stone, 900), (Row + 20, Stone, 100), (Last, Rubble, 5));

            bag.Sort();

            Assert.AreEqual((Of(Timber, 1), Of(Stone, 7)), (bag[1], bag[3]));
            Assert.AreEqual(new[] { Of(Hand, 1), Of(Rubble, 5), Of(Silt, 4), Of(Stone, 999), Of(Stone, 1), Of(Ore, 3), default },
                Enumerable.Range(Row, 7).Select(place => bag[place]).ToArray());
            int sorted = bag.Version;
            bag.Sort();
            Assert.AreEqual(sorted, bag.Version, "Sorted already.");
        }

        [Test]
        public void WeaponsOfOneKindAreSortedByStageThenTuningThenColour()
        {
            Thing[] order =
            {
                Hand, new Thing(Hand, colour: 4), new Thing(Hand, tuning: Tuning.Long), new Thing(Hand, tuning: Tuning.Taut), new Thing(Hand, 2)
            };
            var bag = new Bag();
            for (int i = 0; i < order.Length; i++)
                bag.Put(Last - i, new Stack(order[i], 1));

            bag.Sort();

            Assert.AreEqual(order, Enumerable.Range(Row, order.Length).Select(place => bag[place].Thing).ToArray());
        }

        [Test]
        public void SortingJoinsTheSameThingsEvenIfOthersLieBetweenThem()
        {
            var joined = new Thing(Hand, parts: Hand);
            var bag = new Bag();
            bag.Put(Row, Of(Hand, 1));
            bag.Put(Row + 1, new Stack(joined, 1));
            bag.Put(Row + 2, Of(Hand, 1));

            bag.Sort();

            Assert.AreEqual((Of(Hand, 2), new Stack(joined, 1), default(Stack)), (bag[Row], bag[Row + 1], bag[Row + 2]));
        }

        [Test]
        public void SortingLeavesFavouritesWhereTheyAre()
        {
            Bag bag = With((Row + 1, Ore, 3), (Row + 5, Stone, 4), (Last, Silt, 2));
            bag.Mark(Row + 1, Ore, true);

            bag.Sort();

            Assert.AreEqual(new[] { Of(Silt, 2), Of(Ore, 3), Of(Stone, 4) }, new[] { bag[Row], bag[Row + 1], bag[Row + 2] });
            Assert.IsTrue(bag.IsFavourite(Row + 1));
            Assert.IsFalse(bag.IsFavourite(Row) || bag.IsFavourite(Row + 2));
        }

        [Test]
        public void SortingAFullBagKeepsEverything()
        {
            Bag bag = Full();
            bag.Sort();
            Assert.AreEqual(47 * 999, bag.CountOf(Stone));
        }

        // Using up

        [Test]
        public void UsingTakesOne()
        {
            Bag bag = With((1, Stone, 2), (2, Stone, 9));
            Assert.IsTrue(bag.Use(1, Stone));
            Assert.AreEqual((Of(Stone, 1), Of(Stone, 9)), (bag[1], bag[2]));
        }

        [Test]
        public void WhenAStackRunsOutTheNextOfItsKindTakesItsPlaceAndTheMarkStays()
        {
            Bag bag = With((1, Stone, 1), (9, Silt, 5), (12, Stone, 30), (20, Stone, 40));
            bag.Mark(1, Stone, true);

            Assert.IsTrue(bag.Use(1, Stone));

            Assert.AreEqual(new[] { Of(Stone, 30), Of(Silt, 5), default, Of(Stone, 40) }, new[] { bag[1], bag[9], bag[12], bag[20] });
            Assert.IsTrue(bag.IsFavourite(1));
        }

        [Test]
        public void TheNextStackKeepsItsOwnMarkAndLeavesNoneBehind()
        {
            Bag bag = With((1, Stone, 1), (12, Stone, 30));
            bag.Mark(12, Stone, true);

            bag.Use(1, Stone);

            Assert.AreEqual((true, false), (bag.IsFavourite(1), bag.IsFavourite(12)));
        }

        [Test]
        public void TheLastOneLeavesAnEmptyPlaceWithoutAMark()
        {
            Bag bag = With((1, Stone, 1));
            bag.Mark(1, Stone, true);

            Assert.IsTrue(bag.Use(1, Stone));

            Assert.IsTrue(bag[1].IsNothing);
            Assert.IsFalse(bag.IsFavourite(1));
        }

        [Test]
        public void EveryChangeGivesAnotherVersionSoItIsSentAndDrawn()
        {
            var bag = new Bag();
            int last = bag.Version;
            void Changed(string what)
            {
                Assert.AreNotEqual(last, bag.Version, what);
                last = bag.Version;
            }

            bag.Add(Of(Stone, 9));
            Changed("add");
            bag.Move(1, 12, Stone);
            Changed("move");
            bag.MoveHalf(12, 13, Stone);
            Changed("half");
            bag.Mark(13, Stone, true);
            Changed("mark");
            Assert.IsFalse(bag.Mark(13, Stone, true), "It is one already.");
            Assert.AreEqual(last, bag.Version);
            bag.Use(12, Stone);
            Changed("use");
            bag.Sort();
            Changed("sort");
            bag.Put(1, Of(Silt, 1));
            Changed("put");
        }
    }
}
