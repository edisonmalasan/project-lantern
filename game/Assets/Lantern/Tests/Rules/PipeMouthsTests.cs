using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class PipeMouthsTests
    {
        // Three mouths of one chamber, and a player whose middle is level with the lowest two.
        private static readonly Spot Left = new Spot(10, 10), Right = new Spot(30, 10), High = new Spot(20, 18);
        private static readonly PipeMouth[] Group = { Out(Left), Out(Right, false), Out(High) };

        private static PipeMouth Out(Spot at, bool right = true) => new PipeMouth(at, right);

        private static PipeMouth[] Out(params Spot[] spots) => spots.Select(spot => Out(spot)).ToArray();

        private static World Room() => new World(60, 40);

        private static Body Player(float x, float y = 10.5f) => new Body(x, y, 1, 2);

        private static Spot? Choose(World world, Body player, Spot? last = null) =>
            PipeMouths.Choose(world, Group, player, 12, last)?.At;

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

            Assert.AreEqual(Left, PipeMouths.Choose(world, Out(new[] { Left }), Player(22.5f), 12, null)?.At);
            Assert.IsNull(PipeMouths.Choose(world, Out(new[] { Left }), Player(22.6f), 12, null));
        }

        [Test]
        public void ABlockInTheSpotOfAMouthShutsIt()
        {
            var world = Room();
            world[Left] = new Block(BlockKind.Stone);

            Assert.IsTrue(PipeMouths.IsShut(world, Out(Left)));
            Assert.AreEqual(High, Choose(world, Player(14)));
        }

        [Test]
        public void ABlockRightInFrontOfAMouthShutsItToo()
        {
            var world = Room();
            world[new Spot(12, 10)] = new Block(BlockKind.Stone);
            world[new Spot(9, 10)] = new Block(BlockKind.Stone);
            Assert.IsFalse(PipeMouths.IsShut(world, Out(Left)), "two in front, and behind");

            world[new Spot(11, 10)] = new Block(BlockKind.Stone, BlockShape.Half);
            Assert.IsTrue(PipeMouths.IsShut(world, Out(Left)));
            Assert.IsFalse(PipeMouths.IsShut(world, Out(Right, false)));
            world[new Spot(29, 10)] = new Block(BlockKind.Stone);
            Assert.IsTrue(PipeMouths.IsShut(world, Out(Right, false)));
            Assert.AreEqual(High, Choose(world, Player(14)));
        }

        [Test]
        public void TheSpotInFrontIsTheWayItLooks()
        {
            Assert.AreEqual((new Spot(11, 10), true), (Out(Left).Front, Out(Left).LooksRight));
            Assert.AreEqual((new Spot(29, 10), false), (Out(Right, false).Front, Out(Right, false).LooksRight));
        }

        // From the wall outwards: the mouth's Spot and the one in front of it.
        [TestCase(true, 11f)]
        [TestCase(false, 10f)]
        public void LeaningOutItCanBeHit2WideAnd1High(bool right, float x)
        {
            Body body = PipeMouths.LeaningOut(Out(Left, right));

            Assert.AreEqual((x, 10.5f, 2f, 1f), (body.X, body.Y, body.Width, body.Height));
        }

        [TestCase(true, 13.5f)]
        [TestCase(false, 6.5f)]
        public void NobodyPlacesABlockWhereItLeansOut(bool right, float playerX)
        {
            var world = Room();
            // A back wall to hold what is placed.
            for (int x = 6; x <= 14; x++)
                world[new Spot(x, 10)] = new Block(BlockKind.None, BlockShape.Full, WallKind.Stone);
            PipeMouth mouth = Out(Left, right);
            Refusal Place(Spot spot, BlockShape shape = BlockShape.Full) => Placing.MayPlace(world, spot, BlockKind.Timber,
                shape, Player(playerX), new[] { PipeMouths.LeaningOut(mouth) });

            Assert.AreEqual(Refusal.SomebodyThere, Place(mouth.At));
            Assert.AreEqual(Refusal.SomebodyThere, Place(mouth.Front));
            Assert.AreEqual(Refusal.SomebodyThere, Place(mouth.Front, BlockShape.Half));
            Assert.AreEqual(Refusal.None, Place(mouth.At, BlockShape.Platform));
            Assert.AreEqual(Refusal.None, Place(new Spot(2 * mouth.Front.X - mouth.At.X, 10)));
        }

        [Test]
        public void WhatOnePassesThroughDoesNotShutIt()
        {
            var world = Room();
            foreach (Spot spot in new[] { Left, Out(Left).Front })
            {
                world[spot] = new Block(BlockKind.Timber, BlockShape.Platform);
                Assert.IsFalse(PipeMouths.IsShut(world, Out(Left)));

                world[spot] = new Block(BlockKind.Stone).Switched(off: true);
                Assert.IsFalse(PipeMouths.IsShut(world, Out(Left)));
            }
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
            foreach (PipeMouth mouth in Group)
                world[mouth.At] = new Block(BlockKind.Stone);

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
            Assert.IsNull(PipeMouths.Choose(Room(), Out(new[] { Left, Right }), Player(10.5f), 12, Left));
        }

        [Test]
        public void OfTwoEquallyNearItTakesTheLeftOneAndThenTheLower()
        {
            var two = new[] { new Spot(24, 10), new Spot(16, 10) };
            var above = new[] { new Spot(20, 14), new Spot(20, 6) };

            Assert.AreEqual(new Spot(16, 10), PipeMouths.Choose(Room(), Out(two), Player(20.5f), 12, null)?.At);
            Assert.AreEqual(new Spot(20, 6), PipeMouths.Choose(Room(), Out(above), Player(20.5f), 12, null)?.At);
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
