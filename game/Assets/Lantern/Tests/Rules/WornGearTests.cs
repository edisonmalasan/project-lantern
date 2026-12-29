using System;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class WornGearTests
    {
        private const ItemKind Cage = ItemKind.LamplighterCage, Coat = ItemKind.LamplighterCoat, Boots = ItemKind.LamplighterBoots;
        private static readonly WearPlace OnHead = new WearPlace(WearKind.Cage), OnBody = new WearPlace(WearKind.Coat), OnFeet = new WearPlace(WearKind.Boots);

        private static Stack One(Thing thing) => new Stack(thing, 1);

        private static Bag Dressed()
        {
            var bag = new Bag();
            foreach (ItemKind kind in new[] { Boots, Cage, Coat })
            {
                bag.Put(9, One(kind));
                Assert.IsTrue(bag.Wear(9, kind), kind.ToString());
            }
            return bag;
        }

        private static void Fill(Bag bag)
        {
            for (int place = 1; place < Bag.Places; place++)
                if (bag[place].IsNothing)
                    bag.Put(place, new Stack(ItemKind.Stone, 999));
        }

        [Test]
        public void WhichThingIsWornWhereAndItsArmour()
        {
            Assert.AreEqual("SnipperAxe Axe 0, SnipperHammer Hammer 0, BellPick Pick 0, ScrapPick Pick 0, Axe Axe 0, LamplighterCage Cage 3, LamplighterCoat Coat 4, LamplighterBoots Boots 3, Hammer Hammer 0",
                string.Join(", ", Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1).Where(kind => Item.Of(kind).Worn is not (WearKind.None or WearKind.Accessory))
                    .Select(kind => $"{kind} {Item.Of(kind).Worn} {Armour.Of(kind)}")));
            Assert.AreEqual((0, 0), (Armour.Of(null), Armour.Of(ItemKind.Stone)));
        }

        [TestCase(Cage, "3 6 9 15 21 25 30")]
        [TestCase(Coat, "4 8 12 20 28 35 40")]
        [TestCase(Boots, "3 6 9 15 21 25 30")]
        public void AnUpgradedPieceHasTheArmourOfItsStage(ItemKind kind, string armour)
        {
            Assert.AreEqual(armour, string.Join(" ", Enumerable.Range(2, 7).Select(stage => Armour.Of(new Thing(kind, stage)))));
        }

        [Test]
        public void TheNumbersOfThePlacesNeverChange()
        {
            Assert.AreEqual("None=0 Cage=1 Coat=2 Boots=3 Pick=4 Axe=5 Hammer=6 Accessory=7",
                string.Join(" ", Enum.GetValues(typeof(WearKind)).Cast<WearKind>().Select(kind => $"{kind}={(int)kind}")));
            Assert.IsFalse(new WearPlace(WearKind.None).IsOpen);
            Assert.IsFalse(new WearPlace(WearKind.Accessory + 1).IsOpen);
            Assert.IsFalse(new WearPlace(WearKind.Coat, 1).IsOpen);
            Assert.IsFalse(new WearPlace(WearKind.Coat, -1).IsOpen);
        }

        [Test]
        public void EachPieceGoesToItsPlaceAndOutOfTheBag()
        {
            Bag bag = Dressed();
            Assert.AreEqual(((Thing)Cage, (Thing)Coat, (Thing)Boots), (bag.Worn(OnHead), bag.Worn(OnBody), bag.Worn(OnFeet)));
            Assert.AreEqual((10, ArmourSet.Lamplighter), (bag.ArmourPoints, bag.WornSet));
            Assert.IsTrue(bag[9].IsNothing);
            Assert.AreEqual(0, bag.CountOf(Coat), "What is worn does not lie in the bag.");
            CollectionAssert.AreEqual(new[] { OnHead, OnBody, OnFeet }, bag.Gear.Select(one => one.Key));
        }

        [Test]
        public void OnlyAllThreeAreASet()
        {
            Assert.AreEqual((0, ArmourSet.None), (new Bag().ArmourPoints, new Bag().WornSet));
            foreach (WearPlace place in new[] { OnHead, OnBody, OnFeet })
            {
                Bag bag = Dressed();
                Assert.IsTrue(bag.TakeOff(place, bag.Worn(place)));
                Assert.AreEqual(ArmourSet.None, bag.WornSet, place.ToString());
            }
        }

        [Test]
        public void ThePieceThatWasWornChangesPlacesAlsoInAFullBag()
        {
            Bag bag = Dressed();
            var red = new Thing(Coat, 3, colour: 3);
            bag.Put(9, One(red), true);
            Fill(bag);
            int before = bag.Version;

            Assert.IsTrue(bag.Wear(9, red));

            Assert.AreEqual((red, One(Coat), 14), (bag.Worn(OnBody), bag[9], bag.ArmourPoints));
            Assert.IsFalse(bag.IsFavourite(9), "It was the other one that they marked.");
            Assert.AreNotEqual(before, bag.Version);
            Assert.IsTrue(bag.Wear(9, Coat, OnBody), "They may say where.");
            Assert.AreEqual((Thing)Coat, bag.Worn(OnBody));
        }

        [Test]
        public void OneOfAStackIsPutOnIfThereIsRoomForTheOldOne()
        {
            Bag bag = Dressed();
            var red = new Thing(Coat, colour: 3);
            bag.Put(9, new Stack(red, 2));
            Fill(bag);
            int before = bag.Version;
            Assert.IsFalse(bag.Wear(9, red));
            Assert.AreEqual(((Thing)Coat, new Stack(red, 2), before), (bag.Worn(OnBody), bag[9], bag.Version));

            bag.Put(20, default);
            Assert.IsTrue(bag.Wear(9, red));
            Assert.AreEqual((red, One(red), One(Coat)), (bag.Worn(OnBody), bag[9], bag[20]));
        }

        [Test]
        public void WhatIsNotThereOrNotWornThereIsNotPutOn()
        {
            Bag bag = Dressed();
            bag.Put(9, One(Coat));
            bag.Put(10, One(ItemKind.Stone));
            bag.Put(11, One(new Thing(Coat, colour: 3)));
            bag.Put(12, One(ItemKind.BellPick));
            int before = bag.Version;
            Assert.IsFalse(bag.Wear(9, Coat), "They wear the same.");
            Assert.IsFalse(bag.Wear(9, Boots), "Something else is there by now.");
            Assert.IsFalse(bag.Wear(10, ItemKind.Stone));
            foreach (var wrong in new[] { new WearPlace(WearKind.Coat, 1), new WearPlace(WearKind.Coat, -1), OnFeet, default, new WearPlace((WearKind)200) })
                Assert.IsFalse(bag.Wear(11, new Thing(Coat, colour: 3), wrong), wrong.ToString());
            Assert.IsFalse(bag.Wear(12, ItemKind.BellPick, OnBody), "A pick has a place of its own.");
            Assert.AreEqual((before, 10, 3), (bag.Version, bag.ArmourPoints, bag.Gear.Count));
        }

        [Test]
        public void ItIsTakenOffIntoTheBagIfThereIsRoom()
        {
            Bag bag = Dressed();
            Fill(bag);
            int before = bag.Version;
            Assert.IsFalse(bag.TakeOff(OnBody, Coat), "no room");
            Assert.AreEqual(((Thing)Coat, before), (bag.Worn(OnBody), bag.Version));

            bag.Put(20, default);
            before = bag.Version;
            Assert.IsFalse(bag.TakeOff(OnBody, new Thing(Coat, colour: 3)), "They wear another by now.");
            Assert.IsFalse(bag.TakeOff(OnBody, null));
            Assert.IsFalse(bag.TakeOff(new WearPlace(WearKind.Coat, 1), Coat));
            Assert.IsFalse(bag.TakeOff(new WearPlace(WearKind.Coat, 1), null));
            Assert.AreEqual((before, true), (bag.Version, bag[20].IsNothing));

            Assert.IsTrue(bag.TakeOff(OnBody, Coat));
            Assert.AreEqual(((Thing)null, One(Coat), 6), (bag.Worn(OnBody), bag[20], bag.ArmourPoints));
            Assert.AreNotEqual(before, bag.Version);
            Assert.IsFalse(bag.TakeOff(OnBody, Coat), "only once");
        }

        [Test]
        public void AToolIsWornInAPlaceLikeAnyOther()
        {
            Bag bag = Bag.ToStartWith();
            CollectionAssert.AreEqual(new[] { WearPlace.Of(Tool.Pick), WearPlace.Of(Tool.Axe), WearPlace.Of(Tool.Hammer) }, bag.Gear.Select(one => one.Key));
            bag.Put(9, One(ItemKind.SnipperHammer));
            Assert.IsTrue(bag.Wear(9, ItemKind.SnipperHammer, WearPlace.Of(Tool.Hammer)));
            Assert.AreEqual((Thing)ItemKind.SnipperHammer, bag.Worn(Tool.Hammer));
            Assert.IsTrue(bag.TakeOff(WearPlace.Of(Tool.Pick), ItemKind.ScrapPick));
            Assert.AreEqual((0, 1), (bag.PowerOf(Tool.Pick), bag.CountOf(ItemKind.ScrapPick)));
            Assert.AreEqual((0, ArmourSet.None), (bag.ArmourPoints, bag.WornSet));
            Assert.IsNull(bag.Worn(Tool.None));
        }

        // Written down

        [Test]
        public void WhatIsWornComesBackWithTheBag()
        {
            Bag bag = Dressed(), opened = Dressed();
            var red = new Thing(Boots, 4, colour: 3);
            bag.Put(9, One(red));
            bag.Wear(9, red);

            opened.Unpack(bag.Pack());
            CollectionAssert.AreEqual(bag.Gear, opened.Gear);
            Assert.AreEqual(red, opened.Worn(OnFeet));

            opened.Unpack(new Bag().Pack());
            Assert.AreEqual(0, opened.Gear.Count, "Nothing was worn.");
        }

        [Test]
        public void ABagOfTheSecondVersionStillOpensWithItsTools()
        {
            // 999 stone, a dyed Bell pick and an axe. Never make it again: it stands for the characters players already have.
            const string saved = "QgIBAgDnAwEAAQAAAAIvAAMAAwAzAAEAAACLIsyG";
            Bag opened = Dressed();

            opened.Unpack(Convert.FromBase64String(saved));

            Assert.AreEqual((new Stack(ItemKind.Stone, 999), 2), (opened[2], opened.Gear.Count));
            Assert.AreEqual((new Thing(ItemKind.BellPick, colour: 3), (Thing)ItemKind.Axe), (opened.Worn(Tool.Pick), opened.Worn(Tool.Axe)));
        }

        // Kind of place, its number, and what is worn there.
        [TestCase("1 0 60", ExpectedResult = true)]
        [TestCase("1 0 60 2 0 84 3 0 85", ExpectedResult = true)]
        [TestCase("2 0 60", ExpectedResult = false, Description = "a cage is no coat")]
        [TestCase("2 1 84", ExpectedResult = false, Description = "there is one place for a coat")]
        [TestCase("1 0 60 4 0 47 5 0 51", ExpectedResult = true)]
        [TestCase("4 0 60", ExpectedResult = false, Description = "a cage is no pick")]
        [TestCase("4 0 51", ExpectedResult = false, Description = "an axe is no pick")]
        [TestCase("7 0 55", ExpectedResult = false, Description = "an Accessory place in version 3")]
        [TestCase("8 0 60", ExpectedResult = false, Description = "a place of a newer game")]
        [TestCase("0 0 1", ExpectedResult = false, Description = "no place")]
        [TestCase("0 1 1", ExpectedResult = false, Description = "no place")]
        [TestCase("1 0 1", ExpectedResult = false, Description = "stone")]
        [TestCase("1 0 60 1 0 60", ExpectedResult = false, Description = "two cages")]
        [TestCase("2 0 84 1 0 60", ExpectedResult = false, Description = "not in order")]
        public bool OnlyWhatCanBeWornThereIsRead(string worn)
        {
            byte[] numbers = worn.Split(' ').Select(byte.Parse).ToArray();
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write(new byte[] { (byte)'B', 3, 0, (byte)(numbers.Length / 3) });
            for (int i = 0; i < numbers.Length; i += 3)
            {
                var kind = (ItemKind)numbers[i + 2];
                writer.Write(new byte[] { numbers[i], numbers[i + 1], (byte)kind, 0, (byte)Item.Of(kind).Stage, 0, 0, 0 });
            }
            try
            {
                new Bag().Unpack(SavedBagTests.Closed(bytes.ToArray()));
                return true;
            }
            catch (InvalidDataException)
            {
                return false;
            }
        }
    }
}
