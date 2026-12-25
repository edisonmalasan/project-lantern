using System;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class ArmourTests
    {
        // The second is the example of the Gear screen (screens-two.md).
        [TestCase(26, 0, 26)]
        [TestCase(34, 42, 24)]
        [TestCase(20, 10, 18)]
        [TestCase(26, 10, 24)]
        [TestCase(100, 100, 50)]
        [TestCase(25, 100, 13, Description = "a half is rounded up")]
        public void AHitIsDividedByWhatIsWorn(int hit, int armour, int left)
        {
            Assert.AreEqual(left, Armour.Leaves(hit, armour, 100, false));
            Assert.AreEqual(left, Armour.Leaves(hit, armour, 100, true));
        }

        [TestCase(100, false, 5)]
        [TestCase(100, true, 10)]
        [TestCase(120, false, 6)]
        [TestCase(120, true, 12)]
        [TestCase(110, false, 6, Description = "at least a twentieth, so 5.5 is 6")]
        [TestCase(101, true, 11)]
        public void AHitAlwaysCostsAPartOfFullHealth(int fullHealth, bool isBoss, int least)
        {
            Assert.AreEqual(least, Armour.Leaves(20, 1000, fullHealth, isBoss));
            Assert.AreEqual(least, Armour.Leaves(20, int.MaxValue, fullHealth, isBoss));
        }

        [Test]
        public void ArmourNeverMakesAHitWorse()
        {
            Assert.AreEqual(3, Armour.Leaves(3, 0, 100, false));
            Assert.AreEqual(3, Armour.Leaves(3, 50, 100, false));
            Assert.AreEqual(8, Armour.Leaves(8, 50, 100, true));
            Assert.AreEqual(0, Armour.Leaves(0, 10, 100, true), "what does not hurt still does not");
            Assert.AreEqual(0, Armour.Leaves(-5, 10, 100, true));
        }

        [Test]
        public void MoreArmourNeverHelpsLess([Values] bool isBoss)
        {
            for (int hit = 1; hit <= 120; hit++)
                for (int armour = 1; armour <= 120; armour++)
                {
                    int left = Armour.Leaves(hit, armour, 100, isBoss);
                    Assert.LessOrEqual(left, Armour.Leaves(hit, armour - 1, 100, isBoss));
                    Assert.Greater(left, 0);
                }
        }

        [Test]
        public void ALargeHitDoesNotOverflow()
        {
            Assert.AreEqual(int.MaxValue, Armour.Leaves(int.MaxValue, 0, 100, false));
            Assert.AreEqual(1073741824, Armour.Leaves(int.MaxValue, 100, 100, false));
        }

        [Test]
        public void NobodyWearsLessThanNothingOrHasNoHealth()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Armour.Leaves(20, -1, 100, false));
            Assert.Throws<ArgumentOutOfRangeException>(() => Armour.Leaves(20, 10, 0, false));
        }

        // ---- The price of a heal

        private static Bag Lamplighter(params ItemKind[] without)
        {
            var bag = new Bag();
            foreach (ItemKind kind in new[] { ItemKind.LamplighterCage, ItemKind.LamplighterCoat, ItemKind.LamplighterBoots })
                if (Array.IndexOf(without, kind) < 0)
                {
                    bag.Put(9, new Stack(kind, 1));
                    Assert.IsTrue(bag.Wear(9, kind));
                }
            return bag;
        }

        private static WorldObjects Street(out World world)
        {
            world = new World(32, 32);
            for (int x = 0; x < world.Width; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
            return new WorldObjects(world);
        }

        private static Body At(float x, float y) => new Body(x, y, 0.8f, 0.8f);

        // The lamp's middle is at 10.5 and 1.5, that of the lamp post and of a planted Street Lamp at 10.5 and 2.5.
        [TestCase(ItemKind.Lamp, 18.5f, 1.5f, 2)]
        [TestCase(ItemKind.Lamp, 18.6f, 1.5f, 3)]
        [TestCase(ItemKind.Lamp, 2.5f, 1.5f, 2)]
        [TestCase(ItemKind.Lamp, 2.4f, 1.5f, 3)]
        [TestCase(ItemKind.Lamp, 10.5f, 9.5f, 2)]
        [TestCase(ItemKind.Lamp, 10.5f, 9.6f, 3)]
        [TestCase(ItemKind.LampPost, 10.5f, 10.5f, 2)]
        [TestCase(ItemKind.LampPost, 10.5f, 10.6f, 3)]
        [TestCase(ItemKind.StreetLamp, 10.5f, 10.5f, 2)]
        [TestCase(ItemKind.StreetLamp, 10.5f, 10.6f, 3)]
        [TestCase(ItemKind.StreetLamp, 18.5f, 2.5f, 2)]
        [TestCase(ItemKind.Workbench, 10.5f, 1.5f, 3, Description = "it does not shine")]
        public void AHealIsCheaperNearALampThatAPlayerPutDown(ItemKind lamp, float x, float y, int costs)
        {
            WorldObjects objects = Street(out World world);
            if (lamp == ItemKind.StreetLamp)
                Assert.IsTrue(objects.Lamps.Stand(world, 7, new Spot(10, 1), objects));
            else
                objects.Put(new WorldObject(lamp, new Spot(10, 1)));

            Assert.AreEqual(costs, Armour.HealCosts(Lamplighter(), objects, At(x, y)));
            Assert.AreEqual(3, Armour.HealCosts(Lamplighter(ItemKind.LamplighterBoots), objects, At(x, y)), "not the whole set");
        }

        [Test]
        public void WhatShinesInTheWorldByItselfAndABuriedLampMakeNoHealCheaper()
        {
            WorldObjects objects = Street(out World world);
            Assert.AreEqual(3, Armour.HealCosts(Lamplighter(), objects, At(10.5f, 1.5f)));
            objects.Put(new WorldObject(ObjectKind.StreetLamp, new Spot(10, 1)));
            objects.Put(new WorldObject(ObjectKind.Lampcap, new Spot(11, 1)));
            Assert.AreEqual(3, Armour.HealCosts(Lamplighter(), objects, At(10.5f, 1.5f)));

            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(12, 1)));
            Assert.AreEqual(2, Armour.HealCosts(Lamplighter(), objects, At(10.5f, 1.5f)));
            world[new Spot(12, 1)] = new Block(BlockKind.Silt);
            Assert.AreEqual(3, Armour.HealCosts(Lamplighter(), objects, At(10.5f, 1.5f)), "It gives no light.");
        }
    }
}
