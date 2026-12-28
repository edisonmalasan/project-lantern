using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class AccessoryTests
    {
        private const ItemKind Soles = ItemKind.FeltSoles, Boots = ItemKind.BouncingBoots;
        private static WearPlace At(int i) => new WearPlace((WearKind)7, i);

        [Test]
        public void ThreeFindsInOrderThenThePlayerChooses()
        {
            var bag = new Bag();
            var finds = new[] { Soles, ItemKind.SecondKnot, ItemKind.SpareFuse, Boots };
            for (int i = 0; i < finds.Length; i++)
                bag.Put(i + 10, new Stack(finds[i], 1), favourite: true);
            for (int i = 0; i < 3; i++)
            {
                Assert.IsTrue(bag.Wear(i + 10, finds[i]));
                Assert.AreEqual(finds[i], bag.Worn(At(i)).Kind);
                Assert.IsTrue(bag[i + 10].IsNothing);
                Assert.IsFalse(bag.IsFavourite(i + 10));
            }
            int version = bag.Version;
            Assert.IsFalse(bag.Wear(13, Boots));
            Assert.IsFalse(bag.Wear(13, Boots, At(3)));
            Assert.AreEqual(version, bag.Version);
            Assert.IsTrue(bag.Wear(13, Boots, At(1)));
            Assert.AreEqual(Boots, bag.Worn(At(1)).Kind);
            Assert.AreEqual(ItemKind.SecondKnot, bag[13].Kind);
            Assert.IsFalse(bag.IsFavourite(13));
        }

        internal static void Open(Bag bag, int count) =>
            typeof(Bag).GetMethod("OpenAccessoryPlaces", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(bag, new object[] { count });

        [Test]
        public void EachCharacterOpensTheirOwnPlacesOnce()
        {
            var bag = new Bag();
            Assert.AreEqual(3, bag.AccessoryPlaces);
            Assert.AreEqual(7, Bag.MostAccessoryPlaces);
            for (int i = -1; i <= 7; i++)
            {
                Assert.AreEqual(i >= 0 && i < 7, At(i).Fits(Soles));
                Assert.AreEqual(i >= 0 && i < 3, bag.IsOpen(At(i)));
            }
            Assert.IsTrue(bag.IsOpen(new WearPlace(WearKind.Hammer)));
            Assert.IsFalse(bag.IsOpen(new WearPlace(WearKind.Pick, 1)));
            Assert.IsFalse(bag.IsOpen(new WearPlace((WearKind)8)));
            int before = bag.Version;
            Open(bag, 4);
            Assert.AreEqual(before + 1, bag.Version);
            Open(bag, 4);
            Open(bag, 2);
            Assert.AreEqual((4, before + 1), (bag.AccessoryPlaces, bag.Version));
            bag.Put(1, new Stack(Soles, 2));
            Assert.IsTrue(bag.Wear(1, Soles, At(3)));
            Assert.IsFalse(bag.Wear(1, Soles, At(4)));
            Open(bag, 20);
            Assert.AreEqual(7, bag.AccessoryPlaces);
            Assert.IsTrue(bag.Wear(1, Soles, At(6)));
        }

        [Test]
        public void OnlyASingleCopyFreesRoomInAFullBag()
        {
            var bag = new Bag();
            bag.Put(1, new Stack(Soles, 1));
            bag.Wear(1, Soles);
            for (int i = 1; i < Bag.Places; i++)
                bag.Put(i, new Stack(ItemKind.Brick, 999));
            bag.Put(13, new Stack(Boots, 2));
            int before = bag.Version;
            Assert.IsFalse(bag.TakeOff(At(0), Soles));
            Assert.IsFalse(bag.Wear(13, Boots, At(0)));
            Assert.AreEqual((before, 2, Soles), (bag.Version, bag[13].Count, bag.Worn(At(0)).Kind));
            bag.Put(13, new Stack(Boots, 1), favourite: true);
            Assert.IsTrue(bag.Wear(13, Boots, At(0)));
            Assert.AreEqual((Soles, false, Boots), (bag[13].Kind, bag.IsFavourite(13), bag.Worn(At(0)).Kind));
            bag.Put(14, new Stack(Boots, 98));
            Assert.IsTrue(bag.TakeOff(At(0), Boots));
            Assert.AreEqual(99, bag[14].Count);
            Assert.AreEqual(At(0), bag.FirstFreeAccessory());
        }

        [Test]
        public void SameNameInTwoPlacesAndADifferentStageInTheSamePlace()
        {
            var bag = new Bag();
            bag.Put(10, new Stack(Soles, 3));
            Assert.IsTrue(bag.Wear(10, Soles));
            Assert.IsFalse(bag.Wear(10, Soles, At(0)));
            Assert.IsTrue(bag.Wear(10, Soles, At(1)));
            Assert.AreEqual(1, bag.CountOf(Soles));
            Thing better = new Thing(Soles, 2);
            bag.Put(12, new Stack(better, 1));
            Assert.IsTrue(bag.Wear(12, better, At(0)));
            Assert.AreEqual((better, (Thing)Soles, (Thing)Soles), (bag.Worn(At(0)), bag.Worn(At(1)), bag[12].Thing));
            Assert.IsTrue(bag.IsWearing(Soles));
        }

        [Test]
        public void ARewardAlreadyWornIsTheirsAndJoinedPartsWorkToo()
        {
            var bag = new Bag();
            var who = new SavedCharacter(Guid.NewGuid(), "Reed", bag);
            var joined = new Thing(ItemKind.SoftLanding, parts: new Thing[] { new Thing(Boots, parts: new Thing[] { Soles }) });
            bag.Put(10, new Stack(joined, 1));
            Assert.IsFalse(bag.IsWearing(Soles));
            Assert.IsTrue(bag.Wear(10, joined));
            Assert.AreEqual(0, bag.CountOf(ItemKind.SoftLanding));
            Assert.IsTrue(who.Has(ItemKind.SoftLanding));
            Assert.IsTrue(bag.IsWearing(Soles));
            Assert.IsFalse(bag.IsWearing(ItemKind.SecondKnot));
            Assert.AreEqual(0, new LooseItems().Throw(bag, 10, joined, 1, 1, 0, default));
            bag.Sort();
            Assert.IsTrue(bag.TakeOff(At(0), joined));
            Assert.IsFalse(bag.IsWearing(Soles));
        }

        [Test]
        public void OnlyTheSeventeenWearableFindsFit()
        {
            var finds = Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1).Where(kind => At(0).Fits(kind)).ToArray();
            Assert.IsTrue(finds.All(kind => Armour.Of(kind) == 0));
            CollectionAssert.AreEqual(new[]
            {
                ItemKind.FeltSoles, ItemKind.SecondKnot, ItemKind.SpareFuse, ItemKind.BouncingBoots,
                ItemKind.HardHead, ItemKind.TurnipGrin, ItemKind.DirtyFingernails, ItemKind.SoftLanding,
                ItemKind.RoundEyes, ItemKind.OneMoreCoat, ItemKind.HoldYourBreath, ItemKind.ThumbSkates,
                ItemKind.BucketAndSpade, ItemKind.ShoppingList, ItemKind.ParasolHat, ItemKind.WoodenHead,
                ItemKind.Latchkey
            }, finds);
        }

        [Test]
        public void HiddenBelongsToAnOpenAccessoryPlace()
        {
            var bag = new Bag();
            int before = bag.Version;
            foreach (WearPlace wrong in new[] { At(-1), At(3), At(7), new WearPlace(WearKind.Coat), WearPlace.Of(Tool.Pick) })
            {
                Assert.IsFalse(bag.SetHidden(wrong, true));
                Assert.IsFalse(bag.IsHidden(wrong));
            }
            Assert.IsFalse(bag.SetHidden(At(1), false));
            Assert.AreEqual(before, bag.Version);
            Assert.IsTrue(bag.SetHidden(At(1), true));
            Assert.IsFalse(bag.SetHidden(At(1), true));
            Assert.AreEqual(before + 1, bag.Version);
            bag.Put(10, new Stack(Soles, 1));
            bag.Wear(10, Soles, At(1));
            Assert.IsTrue(bag.IsWearing(Soles));
            bag.Put(10, new Stack(Boots, 1));
            bag.Wear(10, Boots, At(1));
            Assert.IsTrue(bag.IsHidden(At(1)));
            Assert.IsFalse(bag.IsHidden(At(0)));
            Assert.IsTrue(bag.TakeOff(At(1), Boots));
            Assert.IsTrue(bag.IsHidden(At(1)));
            Assert.IsTrue(bag.SetHidden(At(1), false));
            Assert.IsFalse(bag.IsHidden(At(1)));
        }

        [Test]
        public void TheFourthAndSeventhPlacesComeBackEvenWhenHidden()
        {
            var bag = new Bag();
            Open(bag, 7);
            bag.Put(10, new Stack(Soles, 2));
            foreach (int i in new[] { 3, 6 })
            {
                bag.SetHidden(At(i), true);
                bag.Wear(10, Soles, At(i));
            }
            bag.SetHidden(At(0), true);
            bag.SetHidden(At(3), false);
            byte[] bytes = bag.Pack();
            CollectionAssert.AreEqual(new byte[] { 66, 4, 0, 7, 65, 2, 7, 3 }, bytes.Take(8));
            var back = new Bag();
            back.Unpack(bytes);
            Assert.AreEqual(7, back.AccessoryPlaces);
            Assert.IsTrue(back.IsHidden(At(6)));
            Assert.IsFalse(back.IsHidden(At(3)));
            CollectionAssert.AreEqual(bag.Gear, back.Gear);
            CollectionAssert.AreEqual(bytes, back.Pack());
        }

        [TestCase(2, 0, 0)]
        [TestCase(8, 0, 0)]
        [TestCase(3, 8, 0)]
        [TestCase(7, 128, 0)]
        [TestCase(3, 0, 3)]
        [TestCase(7, 0, 7)]
        public void BadPlacesAndHiddenBitsAreRejected(int count, int hidden, int worn)
        {
            var bag = new Bag();
            bag.SetHidden(At(2), true);
            byte[] bytes = { 66, 4, 0, (byte)count, (byte)hidden, 1, 7, (byte)worn, 55, 0, 1, 0, 0, 0 };
            Assert.Throws<InvalidDataException>(() => bag.Unpack(SavedBagTests.Closed(bytes)));
            Assert.IsTrue(bag.IsHidden(At(2)));
            Assert.IsEmpty(bag.Gear);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void OldBagsKeepTheActiveFindsFirstInBagOrderAndSkipDuplicates(int version)
        {
            var bytes = new System.Collections.Generic.List<byte> { 66, (byte)version, 6 };
            void Put(byte place, ItemKind kind, byte count = 1) =>
                bytes.AddRange(new byte[] { place, 1, count, 0, (byte)kind, 0, (byte)Item.Of(kind).Stage, 0, 0, 0 });
            Put(1, Soles);
            Put(2, ItemKind.ThumbSkates);
            Put(3, ItemKind.SoftLanding, 2);
            Put(4, ItemKind.SoftLanding);
            Put(7, ItemKind.SecondKnot);
            Put(47, ItemKind.ParasolHat);
            if (version > 1)
                bytes.Add(0);
            var bag = new Bag();
            bag.Unpack(SavedBagTests.Closed(bytes.ToArray()));
            Assert.AreEqual(3, bag.AccessoryPlaces);
            CollectionAssert.AreEqual(new[] { ItemKind.ThumbSkates, ItemKind.SoftLanding, ItemKind.ParasolHat },
                Enumerable.Range(0, 3).Select(i => bag.Worn(At(i)).Kind));
            Assert.AreEqual((true, 1, 1), (bag.IsFavourite(3), bag[3].Count, bag[4].Count));
            Assert.IsTrue(bag[2].IsNothing);
            Assert.IsFalse(bag.IsFavourite(2));
            Assert.IsFalse(bag.IsHidden(At(2)));
            Assert.IsTrue(bag.TakeOff(At(1), ItemKind.SoftLanding));
            bag.Unpack(bag.Pack());
            Assert.IsNull(bag.Worn(At(1)));
            Assert.AreEqual(3, bag.CountOf(ItemKind.SoftLanding));
        }

        [Test]
        public void AVisitKeepsTheLargerNumberWhicheverBagWins([Values] bool keptHasMore, [Values] bool returning)
        {
            var visits = new Visits();
            Guid id = Guid.NewGuid(), visit = Guid.NewGuid();
            var kept = new SavedCharacter(id, "Pip", new Bag());
            var brought = new SavedCharacter(id, "Pip", new Bag());
            Open(keptHasMore ? kept.Bag : brought.Bag, 4);
            visits.Enter(kept, visit);
            kept.Bag.Put(8, new Stack(ItemKind.Felt, 1));
            visits.Leave(id);
            if (!returning)
            {
                Guid elsewhere = Guid.NewGuid();
                brought.StartVisit(elsewhere, brought.Pack());
                brought.VisitIsSaved(elsewhere);
            }
            Assert.AreEqual(returning ? Entered.AsKept : Entered.AsBrought, visits.Enter(brought, Guid.NewGuid()));
            Assert.AreEqual(4, brought.Bag.AccessoryPlaces);
            Assert.AreEqual(returning ? 1 : 0, brought.Bag.CountOf(ItemKind.Felt));
        }

        [Test]
        public void AnOldBagCannotClaimItHasAccessoriesOnAlready()
        {
            byte[] bytes = { 66, 3, 0, 1, 7, 0, 55, 0, 1, 0, 0, 0 };
            Assert.Throws<InvalidDataException>(() => new Bag().Unpack(SavedBagTests.Closed(bytes)));
        }

        [Test]
        public void MigrationSkipsMatchingNamesAndKeepsTheWholeFind()
        {
            byte stage = (byte)Item.Of(ItemKind.SoftLanding).Stage;
            byte[] bytes =
            {
                66, 3, 3,
                1, 0, 1, 0, 77, 0, stage, 0, 0, 1, 55, 0, 1, 0, 0, 0,
                2, 0, 1, 0, 55, 0, 2, 0, 0, 0,
                3, 0, 1, 0, 55, 0, 1, 0, 0, 0,
                0
            };
            var bag = new Bag();
            bag.Unpack(SavedBagTests.Closed(bytes));
            Assert.AreEqual(Soles, bag.Worn(At(0)).Parts.Single().Kind);
            Assert.AreEqual(new Thing(Soles, 2), bag.Worn(At(1)));
            Assert.IsNull(bag.Worn(At(2)));
            Assert.AreEqual(Soles, bag[3].Kind);
        }
    }
}
