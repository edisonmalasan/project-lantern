using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class WorldTests
    {
        [Test]
        public void ANewWorldIsAllAir()
        {
            var world = new World(400, 120);

            foreach (Spot spot in new[] { new Spot(0, 0), new Spot(399, 119), new Spot(200, 60) })
                Assert.AreEqual(BlockKind.None, world[spot].Kind);
        }

        [Test]
        public void AChangedBlockReadsBackAndItsNeighboursStay()
        {
            var world = new World(400, 120);

            world[new Spot(7, 3)] = new Block(BlockKind.Stone);

            Assert.AreEqual(BlockKind.Stone, world[new Spot(7, 3)].Kind);
            foreach (Spot beside in new[] { new Spot(6, 3), new Spot(8, 3), new Spot(7, 2), new Spot(7, 4), new Spot(3, 7) })
                Assert.AreEqual(BlockKind.None, world[beside].Kind, beside.ToString());
        }

        // Just outside each edge. (400, 5) would be (0, 6) if nobody looked.
        private static readonly Spot[] Outside = { new Spot(-1, 5), new Spot(400, 5), new Spot(5, -1), new Spot(5, 120) };

        [Test]
        public void OutsideTheWorldIsFrameOnEverySideSoNobodyLeavesOrDigsOut([ValueSource(nameof(Outside))] Spot spot)
        {
            var world = new World(400, 120);

            Assert.IsFalse(world.Contains(spot));
            Assert.AreEqual(BlockKind.Frame, world[spot].Kind);
        }

        [Test]
        public void NothingCanBePutOutsideTheWorld([ValueSource(nameof(Outside))] Spot spot)
        {
            var world = new World(400, 120);

            Assert.Throws<ArgumentOutOfRangeException>(() => world[spot] = new Block(BlockKind.Stone));
        }

        [Test]
        public void AWorldHasASize([Values(0, -1, 65536)] int wrong)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new World(wrong, 120));
            Assert.Throws<ArgumentOutOfRangeException>(() => new World(400, wrong));
            Assert.IsTrue(new World(400, 120).Contains(new Spot(399, 119)));
        }

        [Test]
        public void DiggingABlockLeavesTheWallBehindIt()
        {
            var world = new World(400, 120);
            var spot = new Spot(7, 3);
            world[spot] = new Block(BlockKind.Stone, BlockShape.RisesRight, WallKind.Stone);
            Assert.AreEqual(BlockShape.RisesRight, world[spot].Shape);

            world[spot] = world[spot].With(BlockKind.None);

            Assert.AreEqual(BlockKind.None, world[spot].Kind);
            Assert.AreEqual(WallKind.Stone, world[spot].Wall);
        }

        [Test]
        public void AirHasNoShapeSoTwoEmptySpotsAreAlwaysTheSame()
        {
            Block dug = new Block(BlockKind.Stone, BlockShape.RisesRight).With(BlockKind.None);

            Assert.AreEqual(default(Block), dug);
            Assert.AreEqual(default(Block), new Block(BlockKind.None, BlockShape.RisesLeft));
            Assert.AreNotEqual(default(Block), new Block(BlockKind.None, wall: WallKind.Stone));
        }

        [Test]
        public void EachReaderCanTellWhichChunksChangedSinceItLastLooked()
        {
            var world = new World(400, 120);
            Chunk changed = Chunk.Of(new Spot(33, 3)), other = Chunk.Of(new Spot(31, 3));
            Assert.AreNotEqual(changed, other);
            int before = world.VersionOf(changed), otherBefore = world.VersionOf(other);

            world[new Spot(33, 3)] = new Block(BlockKind.Stone);

            int after = world.VersionOf(changed);
            Assert.AreNotEqual(before, after);
            Assert.AreEqual(otherBefore, world.VersionOf(other));
            // Putting there what is there already changes nothing, so nobody has to work for it.
            world[new Spot(33, 3)] = new Block(BlockKind.Stone);
            Assert.AreEqual(after, world.VersionOf(changed));
        }

        [Test]
        public void TheChunksCoverTheWholeWorldOnce()
        {
            var world = new World(400, 120);

            Chunk[] all = world.Chunks.ToArray();

            Assert.AreEqual(52, all.Length, "13 wide and 4 high.");
            Assert.AreEqual(52, all.Distinct().Count());
            Assert.Contains(Chunk.Of(new Spot(0, 0)), all);
            Assert.Contains(Chunk.Of(new Spot(399, 119)), all);
        }
    }
}
