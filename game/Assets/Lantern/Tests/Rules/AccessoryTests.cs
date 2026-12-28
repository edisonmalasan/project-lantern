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

        private static void Open(Bag bag, int count) =>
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
        public void OnlyTheSixteenWearableFindsFit()
        {
            CollectionAssert.AreEqual(new[]
            {
                ItemKind.FeltSoles, ItemKind.SecondKnot, ItemKind.SpareFuse, ItemKind.BouncingBoots,
                ItemKind.HardHead, ItemKind.TurnipGrin, ItemKind.DirtyFingernails, ItemKind.SoftLanding,
                ItemKind.RoundEyes, ItemKind.OneMoreCoat, ItemKind.HoldYourBreath, ItemKind.ThumbSkates,
                ItemKind.BucketAndSpade, ItemKind.ShoppingList, ItemKind.ParasolHat, ItemKind.WoodenHead
            }, Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1).Where(kind => At(0).Fits(kind)));
        }
    }
}
