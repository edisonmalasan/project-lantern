using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Strikes;

namespace Lantern.Tests.Rules
{
    /// <summary>What lies on the green once it is out of him: docs/sandbox/boss-fights.md, section 3.</summary>
    public sealed class UncleThingsTests
    {
        // Between the walls lie the columns 11 to 56, his bed is 11 to 24, and one stands at 20.
        private static readonly UncleGreen Green = new UncleGreen(new Area(10, 20, 48, 18), 19);

        private World world;
        private UncleThings things;

        [SetUp]
        public void AFlatGreen()
        {
            world = new World(70, 45);
            for (int x = 0; x < 70; x++)
                for (int y = 0; y < 20; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            things = new UncleThings(world, Green);
        }

        private static Body Hill(float x) => new Body(x, 24.5f, 14, 9);

        private int Lands(UncleThing kind, Body him, float toX)
        {
            UncleProp thing = things.ComesOut(kind, him, toX);
            Assert.AreEqual((kind, things.All.Last()), (thing.Kind, thing));
            return thing.X;
        }

        private void Dig(int left, int right, int bottom)
        {
            for (int x = left; x <= right; x++)
                for (int y = bottom; y < 20; y++)
                    world[new Spot(x, y)] = default;
        }

        [Test]
        public void TheSizesAreTheSheets()
        {
            string text = Sheets.Read("docs/sandbox/boss-fights.md");
            Dictionary<string, string[]> rows = Sheets.Table(text, "**What the things are, once they are out:**").ToDictionary(row => row[0]);
            Assert.AreEqual($"{Uncle.CartWide} wide, {Uncle.CartHigh} high", rows["Hay cart"][1]);
            Assert.AreEqual($"{Uncle.BoatWide} wide, keel {Uncle.BoatHigh} above the ground", rows["Boat, upside down"][1]);
            Assert.AreEqual($"{Uncle.TreeWide} wide, nothing solid, hook {Uncle.TreeHook} above the ground", rows["Apple tree"][1]);
            StringAssert.Contains("its four apples fall to the grass, 3 and 1 columns to its left and 1 and 3 to its right", rows["Apple tree"][2]);
            StringAssert.Contains($"Each heals {Uncle.AppleHeals}, once", rows["Apple tree"][2]);
            CollectionAssert.AreEqual(new[] { -3, -1, 1, 3 }, Uncle.Apples);
            StringAssert.Contains(FormattableString.Invariant($"it flies {Uncle.ThingFlies} s and hurts nobody"), text);
            StringAssert.Contains($"**The pond,** {Green.Bed.Width} wide, {Green.Bed.Height} deep", text);
        }

        [Test]
        public void HisBedIsAtOneEndOfTheGreen()
        {
            Assert.AreEqual(new Area(11, 17, 14, 3), Green.Bed);
            Assert.AreEqual(new Area(43, 17, 14, 3), new UncleGreen(new Area(10, 20, 48, 18), 19, isMirrored: true).Bed);
        }

        [Test]
        public void EachHasItsTopAndTheTreeItsHook()
        {
            var cart = new UncleProp(UncleThing.HayCart, 30, 20);
            var boat = new UncleProp(UncleThing.Boat, 30, 20);
            var tree = new UncleProp(UncleThing.AppleTree, 30, 20);
            Assert.AreEqual((true, 22, true, 23, false), (cart.IsRoof, cart.Top, boat.IsRoof, boat.Top, tree.IsRoof));
            Assert.IsNull(cart.Hook);
            Assert.IsNull(boat.Hook);
            Assert.AreEqual(new Spot(30, 26), tree.Hook);
            Assert.AreEqual((false, true, true, false), (cart.Covers(29), cart.Covers(30), cart.Covers(33), cart.Covers(34)));
            Assert.Throws<ArgumentOutOfRangeException>(() => things.ComesOut(UncleThing.None, Hill(40), 0));
        }

        // ---- Where it lands

        [TestCase(40, 50, 47)]
        [TestCase(40, 30, 29)]
        [TestCase(40.5f, 50, 48)]
        [TestCase(40.5f, 30, 29)]
        [TestCase(48, 60, 53)]
        public void RightBesideHimOnTheSideOfThePlayer(float x, float toX, int lands) =>
            Assert.AreEqual(lands, Lands(UncleThing.HayCart, Hill(x), toX));

        [Test]
        public void NeverInHisBed()
        {
            // He stands in it, and towards the wall there is only bed.
            Assert.AreEqual(25, Lands(UncleThing.HayCart, Hill(18), 11));
            things.Clear();
            Assert.AreEqual(25, Lands(UncleThing.HayCart, new Body(13, 21.5f, 3, 3), 20));
            things.Clear();
            Assert.AreEqual(40, Lands(UncleThing.HayCart, Hill(33), 11));
            things.Clear();
            Assert.AreEqual(25, Lands(UncleThing.HayCart, Hill(36), 11));

            things = new UncleThings(world, new UncleGreen(new Area(10, 20, 48, 18), 19, isMirrored: true));
            Assert.AreEqual(39, Lands(UncleThing.HayCart, Hill(50), 60));
        }

        [Test]
        public void NorOnAnother()
        {
            Assert.AreEqual(43, Lands(UncleThing.HayCart, Hill(36), 50));
            Assert.AreEqual(47, Lands(UncleThing.Boat, Hill(36), 50));
            Assert.IsEmpty(things.Apples, "They come with the tree alone.");
            Assert.AreEqual(28, Lands(UncleThing.AppleTree, Hill(36), 30));
            things.Clear();

            // At the wall there is no room behind the first.
            Assert.AreEqual(53, Lands(UncleThing.HayCart, Hill(46), 60));
            Assert.AreEqual(34, Lands(UncleThing.Boat, Hill(46), 60));
        }

        [Test]
        public void AlsoWhereHisBedIsAtTheRight()
        {
            things = new UncleThings(world, new UncleGreen(new Area(10, 20, 48, 18), 19, isMirrored: true));
            Assert.AreEqual(29, Lands(UncleThing.HayCart, Hill(40), 30));
            Assert.AreEqual(28, Lands(UncleThing.AppleTree, Hill(40), 30));
            things.Clear();
            Assert.AreEqual(11, Lands(UncleThing.HayCart, Hill(20), 12), "As near to the wall as that lets it.");
            things.Clear();
            Assert.AreEqual(11, Lands(UncleThing.AppleTree, Hill(18), 11));
            CollectionAssert.AreEqual(new[] { 11, 11, 12, 14 }, things.Apples.Select(apple => apple.X), "None in the wall.");
        }

        [Test]
        public void IfNeitherSideHasRoomOnTheNearestFreePlace()
        {
            // A pancake over nearly the whole green: at his left is his bed, and at the wall lies the cart.
            Lands(UncleThing.HayCart, Hill(46), 60);
            Assert.AreEqual(38, Lands(UncleThing.Boat, new Body(41, 21.5f, 44, 3), 20));
        }

        // ---- The ground under it

        [Test]
        public void ItSinksToTheHighestGroundUnderItAndStaysLevel()
        {
            Lands(UncleThing.HayCart, Hill(36), 50);
            Assert.AreEqual(20, things.All[0].Feet);
            Dig(43, 45, 15);
            things.Settle();
            Assert.AreEqual(20, things.All[0].Feet);
            Dig(46, 46, 17);
            things.Settle();
            Assert.AreEqual((17, 19), (things.All[0].Feet, things.All[0].Top));
            Dig(46, 46, 14);
            things.Settle();
            Assert.AreEqual(15, things.All[0].Feet);

            Dig(47, 51, 18);
            Assert.AreEqual((47, 18), (Lands(UncleThing.Boat, Hill(36), 50), things.All[1].Feet));
        }

        [Test]
        public void WhatIsFilledUnderItDoesNotLiftIt()
        {
            Lands(UncleThing.HayCart, Hill(36), 50);
            world[new Spot(44, 20)] = default(Block).Placed(BlockKind.Timber, BlockShape.Full);
            things.Settle();
            Assert.AreEqual(20, things.All[0].Feet);
        }

        [Test]
        public void BoatAndTreeStayInTheWorldAndTheCartGoes()
        {
            Assert.IsEmpty(things.Stay);
            Lands(UncleThing.HayCart, Hill(36), 50);
            Lands(UncleThing.Boat, Hill(36), 50);
            Lands(UncleThing.AppleTree, Hill(36), 50);
            Dig(47, 51, 18);
            things.Settle();
            CollectionAssert.AreEqual(new[] { (ItemKind.Boat, new Spot(47, 20)), (ItemKind.AppleTree, new Spot(52, 20)) }, things.Stay, "on the grass, for the ground comes back");
            CollectionAssert.AreEquivalent(things.Stay.Select(one => one.Kind), Uncle.Swallows);
        }

        [Test]
        public void AsObjectsTheyAreAsLargeAsInTheFight()
        {
            ObjectType boat = ObjectType.Of(ItemKind.Boat), tree = ObjectType.Of(ItemKind.AppleTree);
            Assert.AreEqual((5, 3, false, 1, 7, true), (boat.Width, boat.Height, boat.HoldsThread, tree.Width, tree.Height, tree.HoldsThread));
            var stands = new WorldObject(ItemKind.AppleTree, new Spot(30, 20));
            Assert.AreEqual(new UncleProp(UncleThing.AppleTree, 30, 20).Hook, new Spot((int)stands.ThreadX, (int)stands.ThreadY));
        }

        // ---- Apples

        [Test]
        public void FourApplesFallAroundTheTree()
        {
            Dig(44, 44, 18);
            Assert.AreEqual(43, Lands(UncleThing.AppleTree, Hill(36), 50));
            CollectionAssert.AreEqual(new[] { new Spot(40, 20), new Spot(42, 20), new Spot(44, 18), new Spot(46, 20) }, things.Apples);
            Dig(40, 40, 19);
            things.Settle();
            CollectionAssert.AreEqual(new[] { new Spot(40, 19), new Spot(42, 20), new Spot(44, 18), new Spot(46, 20) }, things.Apples);
            things.Clear();
            Assert.IsEmpty(things.Apples);
            Assert.IsEmpty(things.All);

            Assert.AreEqual(56, Lands(UncleThing.AppleTree, Hill(50), 60));
            CollectionAssert.AreEqual(new[] { 53, 55, 56, 56 }, things.Apples.Select(apple => apple.X), "None in the wall.");
        }

        [Test]
        public void EachIsEatenOnce()
        {
            Lands(UncleThing.AppleTree, Hill(36), 50);
            BossPlayer At(float x, bool isDown = false) => new BossPlayer(1, HushPlace.Standing(x, 20), isDown);

            Assert.IsFalse(things.Eats(At(40.5f), isWhole: true));
            Assert.IsFalse(things.Eats(At(40.5f, isDown: true), isWhole: false));
            Assert.IsFalse(things.Eats(At(38.5f), isWhole: false));
            Assert.IsTrue(things.Eats(At(40.5f), isWhole: false));
            Assert.IsFalse(things.Eats(At(40.5f), isWhole: false));
            CollectionAssert.AreEqual(new[] { 42, 44, 46 }, things.Apples.Select(apple => apple.X));
        }

        // ---- What stops at them

        [Test]
        public void CartAndBoatStopAPip()
        {
            // The six fall in the columns 36, 40, 44, 48, 52 and 56.
            DangerStrip[] Pips(int high = 9) => new UnclePips(world, Green, 14, high, 28, new[] { 48.5f }, things.All).Warned.ToArray();
            CollectionAssert.AreEqual(new[] { 36, 40, 44, 48, 52, 56 }, Pips().Select(strip => (int)strip.Left));
            Assert.IsTrue(Pips().All(strip => strip.BottomLeft == 20));

            things.ComesOut(UncleThing.HayCart, Hill(36), 50);
            things.ComesOut(UncleThing.Boat, Hill(36), 50);
            things.ComesOut(UncleThing.AppleTree, Hill(36), 50);
            CollectionAssert.AreEqual(new[] { (43, 4), (47, 5), (52, 1) }, things.All.Select(thing => (thing.X, thing.Wide)));
            CollectionAssert.AreEqual(new[] { 20f, 20, 22, 23, 20, 20 }, Pips().Select(strip => strip.BottomLeft));
            Assert.IsTrue(Pips().All(strip => strip.TopLeft == 29));
            CollectionAssert.AreEqual(new[] { 36, 40, 44, 52, 56 }, Pips(3).Select(strip => (int)strip.Left), "The boat is as high as he is.");
            WhatHurtsWasWarnedAndWhatIsWarnedHurts(new UnclePips(world, Green, 14, 9, 28, new[] { 48.5f }, things.All));
        }
    }
}
