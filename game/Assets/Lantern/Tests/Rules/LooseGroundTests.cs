using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>Where loose ground lands when the Spot under it becomes empty (ticket-lands-maker.md, ticket 2d).</summary>
    public sealed class LooseGroundTests
    {
        private static Spot At(int x, int y) => new Spot(x, y);
        private static Block Rubble => new Block(BlockKind.Rubble);

        // Of each piece: column, lowest row, how many, and the row its lowest Block comes to.
        private static string Falls(World world, Spot emptied, WorldObjects objects = null,
            System.Predicate<Spot> isProtected = null) =>
            string.Join(" ", LooseGround.Above(world, emptied, objects, isProtected)
                .Select(piece => $"{piece.From.X},{piece.From.Y}x{piece.Blocks.Count}>{piece.Landing}"));

        [Test]
        public void AColumnOfThreeComesDownAsOne()
        {
            World world = Draw("r", "r", "r", ".", ".", "#");
            Assert.AreEqual("0,3x3>1", Falls(world, At(0, 2)));
            Assert.AreEqual(BlockKind.Rubble, world[At(0, 3)].Kind, "Looking changes nothing.");
        }

        [Test]
        public void OnlyWhatStandsStraightOverTheSpot()
        {
            World world = Draw("rrr", "r.r", "###");
            Assert.AreEqual("1,2x1>1", Falls(world, At(1, 1)));
        }

        [Test]
        public void AGapEndsTheColumn()
        {
            World world = Draw("r", ".", "r", ".", "#");
            Assert.AreEqual("0,2x1>1", Falls(world, At(0, 1)));
        }

        [TestCase("#")]
        [TestCase("s")]
        [TestCase("-")]
        public void WhatHoldsItsShapeStaysAndCarriesWhatIsOverIt(string other)
        {
            Assert.AreEqual("", Falls(Draw(other, ".", "#"), At(0, 1)));
            Assert.AreEqual("0,2x1>1", Falls(Draw("r", other, "r", ".", "#"), At(0, 1)));
        }

        [Test]
        public void NothingFallsFromASpotThatIsNotEmpty()
        {
            Assert.AreEqual("", Falls(Draw("r", "#", "."), At(0, 1)));
            Assert.AreEqual("", Falls(Draw("r", "r", "."), At(0, 1)));
        }

        [Test]
        public void ItLandsOnTheFirstThingBelowABlockOrAPlatform()
        {
            Assert.AreEqual("0,4x1>1", Falls(Draw("r", ".", ".", ".", "-"), At(0, 3)));
            Assert.AreEqual("0,4x1>2", Falls(Draw("r", ".", ".", "s", "."), At(0, 3)));
        }

        [Test]
        public void AtTheBottomOfTheWorldItLandsOnItsFloor() =>
            Assert.AreEqual("0,2x1>0", Falls(Draw("r", ".", "."), At(0, 1)));

        [Test]
        public void TwentyAreSixteenAndThenFour()
        {
            World world = Hall(3, 24);
            for (int y = 3; y < 23; y++)
                world[At(1, y)] = Rubble;
            Assert.AreEqual("1,3x16>1 1,19x4>17", Falls(world, At(1, 2)));
        }

        [Test]
        public void EachPieceHasItsBlocksFromTheBottom()
        {
            World world = Draw("r", "r", ".", "#");
            world[At(0, 3)] = world[At(0, 3)].Shaped(BlockShape.Half);
            Assert.AreEqual(new[] { BlockShape.Full, BlockShape.Half },
                LooseGround.Above(world, At(0, 1))[0].Blocks.Select(block => block.Shape).ToArray());
        }

        [TestCase(BlockShape.RisesRight)]
        [TestCase(BlockShape.RisesLeft)]
        [TestCase(BlockShape.CeilingRisesRight)]
        [TestCase(BlockShape.CeilingRisesLeft)]
        public void ASlopeFallsAsAFullBlockAndKeepsWhoPutItThere(BlockShape slope)
        {
            World world = Draw(".", ".", "#");
            world[At(0, 2)] = default(Block).Placed(BlockKind.Rubble, slope);
            Block falls = LooseGround.Above(world, At(0, 1))[0].Blocks[0];
            Assert.AreEqual((BlockKind.Rubble, BlockShape.Full, true), (falls.Kind, falls.Shape, falls.IsPlaced));
        }

        [Test]
        public void TheWallStaysWhereItIs()
        {
            World world = Draw(".", ".", "#");
            world[At(0, 2)] = new Block(BlockKind.Rubble, wall: WallKind.Stone);
            Assert.AreEqual(WallKind.None, LooseGround.Above(world, At(0, 1))[0].Blocks[0].Wall);
        }

        [Test]
        public void ABlockSwitchedOffStaysAndCarriesWhatIsOverIt()
        {
            World world = Draw("r", "r", "r", ".", "#");
            world[At(0, 3)] = Rubble.Switched(true);
            Assert.AreEqual("0,2x1>1", Falls(world, At(0, 1)));

            world = Draw("r", ".", "s", "#");
            world[At(0, 1)] = world[At(0, 1)].Switched(true);
            Assert.AreEqual("0,3x1>2", Falls(world, At(0, 2)), "It is still there to land on.");
        }

        private static WorldObjects With(World world, ObjectKind kind, int x, int y)
        {
            var objects = new WorldObjects(world);
            objects.Put(new WorldObject(kind, At(x, y)));
            return objects;
        }

        [TestCase(ObjectKind.Chest)]
        [TestCase(ObjectKind.Hook)]
        [TestCase(ObjectKind.Table)]
        [TestCase(ObjectKind.Door)]
        public void ABlockThatSomethingStandsOnStays(ObjectKind kind)
        {
            // Three of rubble, and the thing on the top one.
            World world = Draw("...", "...", ".r.", ".r.", ".r.", "...", "###");
            var objects = With(world, kind, kind == ObjectKind.Table ? 0 : 1, 5);
            Assert.AreEqual("1,2x2>1", Falls(world, At(1, 1), objects));
        }

        [Test]
        public void AHookThatHoldsOnTheWallOrBesideItHoldsNothing()
        {
            World world = Draw("...", ".r.", "...", "###");
            world[At(1, 3)] = new Block(BlockKind.None, wall: WallKind.Stone);
            Assert.AreEqual("1,2x1>1", Falls(world, At(1, 1), With(world, ObjectKind.Hook, 1, 3)));
            Assert.AreEqual("1,2x1>1", Falls(world, At(1, 1), With(world, ObjectKind.Hook, 0, 2)));
        }

        [Test]
        public void ABlockWithSomethingLyingInItStaysButAPipeMouthLetsItGo()
        {
            World world = Draw("r", "r", ".", "#");
            Assert.AreEqual("0,2x1>1", Falls(world, At(0, 1), With(world, ObjectKind.StreetLamp, 0, 3)));
            Assert.AreEqual("0,2x2>1", Falls(world, At(0, 1), With(world, ObjectKind.PipeMouth, 0, 3)));
        }

        [Test]
        public void AProtectedSpotStays()
        {
            World world = Draw("r", "r", "r", ".", "#");
            Assert.AreEqual("0,2x1>1", Falls(world, At(0, 1), isProtected: spot => spot.Y == 3));
        }

        [Test]
        public void AnObjectBelowCountsAsGround()
        {
            World world = Draw("r", ".", ".", "#");
            Assert.AreEqual("0,3x1>2", Falls(world, At(0, 2), With(world, ObjectKind.Chest, 0, 1)));

            world = Draw("r", ".", ".", ".", ".", ".", "#");
            var objects = new WorldObjects(world);
            Assert.IsTrue(objects.Lamps.Stand(world, 1, At(0, 1), objects));
            Assert.AreEqual("0,6x1>4", Falls(world, At(0, 5), objects));
        }

        [Test]
        public void NothingFallsIntoASpotThatSomethingStandsIn()
        {
            World world = Draw("r", ".", "#");
            Assert.AreEqual("", Falls(world, At(0, 1), With(world, ObjectKind.Chest, 0, 1)));
        }

        [Test]
        public void WithoutAWorldItSaysSo() => Assert.Throws<System.ArgumentNullException>(() => LooseGround.Above(null, At(0, 1)));

        [Test]
        public void APipeMouthIsEmptyForWhatFalls()
        {
            World world = Draw("#r", "#.", "#.", "##");
            Assert.AreEqual("1,3x1>1", Falls(world, At(1, 2), With(world, ObjectKind.PipeMouth, 1, 2)));
            Assert.AreEqual("1,3x1>1", Falls(world, At(1, 2), With(world, ObjectKind.PipeMouth, 1, 1)));
        }

        [Test]
        public void OnlyRubbleAndSandFall()
        {
            foreach (BlockKind kind in System.Enum.GetValues(typeof(BlockKind)))
                Assert.AreEqual(kind == BlockKind.Rubble || kind == BlockKind.Sand, BlockType.Of(kind).Falls, kind.ToString());
        }
    }
}
