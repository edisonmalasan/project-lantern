using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class PipeMouthsTests
    {
        // Three mouths of one chamber, and a player whose middle is level with the lowest two.
        private static readonly Spot Left = new Spot(10, 10), Right = new Spot(30, 10), High = new Spot(20, 18);
        private static readonly Spot[] Group = { Left, Right, High };

        private static World Room() => new World(60, 40);

        private static Body Player(float x, float y = 10.5f) => new Body(x, y, 1, 2);

        private static Spot? Choose(World world, Body player, Spot? last = null) =>
            PipeMouths.Choose(world, Group, player, 12, last);

        [Test]
        public void ItLooksOutOfTheFreeMouthNearestToThePlayer()
        {
            Assert.AreEqual(Left, Choose(Room(), Player(14)));
            Assert.AreEqual(Right, Choose(Room(), Player(27)));
            Assert.AreEqual(High, Choose(Room(), Player(20.5f, 16)));
        }

        // From the middle of the mouth, (10.5, 10.5), to the middle of the player.
        [Test]
        public void ItStaysInWhileThePlayerIsFurtherThanItSees()
        {
            var world = Room();

            Assert.AreEqual(Left, PipeMouths.Choose(world, new[] { Left }, Player(22.5f), 12, null));
            Assert.IsNull(PipeMouths.Choose(world, new[] { Left }, Player(22.6f), 12, null));
        }

        [Test]
        public void ABlockInTheSpotOfAMouthShutsIt()
        {
            var world = Room();
            world[Left] = new Block(BlockKind.Stone);

            Assert.IsTrue(PipeMouths.IsShut(world, Left));
            Assert.AreEqual(High, Choose(world, Player(14)));
        }

        [Test]
        public void WhatOnePassesThroughDoesNotShutIt()
        {
            var world = Room();
            world[Left] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.IsFalse(PipeMouths.IsShut(world, Left));

            world[Left] = new Block(BlockKind.Stone).Switched(off: true);
            Assert.IsFalse(PipeMouths.IsShut(world, Left));
        }

        [Test]
        public void WithOneMouthLeftItAlwaysComesOutThere()
        {
            var world = Room();
            world[Left] = new Block(BlockKind.Stone);
            world[High] = new Block(BlockKind.Stone);

            Assert.AreEqual(Right, Choose(world, Player(22), last: Right));
        }

        [Test]
        public void WithNoneLeftItStaysIn()
        {
            var world = Room();
            foreach (Spot mouth in Group)
                world[mouth] = new Block(BlockKind.Stone);

            Assert.IsNull(Choose(world, Player(14)));
        }

        [Test]
        public void NotTheSameMouthTwiceInARow()
        {
            Assert.AreEqual(High, Choose(Room(), Player(14), last: Left));
        }

        // The nearest of the others is what it takes, or it stays in: it does not fall back on the last one.
        [Test]
        public void AlsoWhenOnlyTheLastOneIsInReach()
        {
            Assert.IsNull(PipeMouths.Choose(Room(), new[] { Left, Right }, Player(10.5f), 12, Left));
        }

        [Test]
        public void OfTwoEquallyNearItTakesTheLeftOneAndThenTheLower()
        {
            var two = new[] { new Spot(24, 10), new Spot(16, 10) };
            var above = new[] { new Spot(20, 14), new Spot(20, 6) };

            Assert.AreEqual(new Spot(16, 10), PipeMouths.Choose(Room(), two, Player(20.5f), 12, null));
            Assert.AreEqual(new Spot(20, 6), PipeMouths.Choose(Room(), above, Player(20.5f), 12, null));
        }

        [TestCase(10, 10, 30, 10, 4f)]
        [TestCase(10, 10, 13, 14, 1f)]
        [TestCase(10, 10, 11, 10, 0.5f)]
        public void FromMouthToMouthItTakesTheStraightWayAtItsSpeed(int x, int y, int toX, int toY, float seconds)
        {
            Assert.AreEqual(seconds, PipeMouths.SecondsBetween(new Spot(x, y), new Spot(toX, toY), 5), 0.0001f);
        }
    }
}
