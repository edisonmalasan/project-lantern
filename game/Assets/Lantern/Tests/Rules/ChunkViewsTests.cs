using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Which Chunk views to make, draw again and free (docs/sandbox/unity-side.md, U4).</summary>
    public class ChunkViewsTests
    {
        private World world;
        private WorldObjects objects;
        private HashSet<Chunk> arrived;
        private ChunkViews views;
        private readonly List<Chunk> draw = new List<Chunk>(), free = new List<Chunk>();

        [SetUp]
        public void AWideWorld()
        {
            world = new World(320, 128);
            objects = new WorldObjects(world);
            arrived = null;
            views = new ChunkViews(world, objects, chunk => arrived == null || arrived.Contains(chunk));
        }

        // A small picture, so that the numbers are easy: 16 across and 8 up.
        private void Look(float x, float y, int most = 1000) => views.Look(new Picture(x, y, 16, 8), most, draw, free);

        private static Chunk At(int x, int y) => new Chunk(x, y);

        private void Set(int x, int y, BlockKind kind, BlockShape shape = BlockShape.Full) =>
            world[new Spot(x, y)] = new Block(kind, shape);

        [Test]
        public void WhatIsInViewAndALittleRoundItIsMade()
        {
            // The view reaches from 44 to 60 across and 44 to 52 up, and 8 Blocks further: 36 to 68, 36 to 60.
            Look(52, 48);
            CollectionAssert.AreEquivalent(new[] { At(1, 1), At(2, 1) }, draw);
            CollectionAssert.IsEmpty(free);
            CollectionAssert.AreEquivalent(draw, views.Made);
            Look(52, 48);
            CollectionAssert.IsEmpty(draw);
        }

        [Test]
        public void NothingOutsideTheWorldIsMade()
        {
            Look(0, 0);
            CollectionAssert.AreEquivalent(new[] { At(0, 0) }, draw);
            Look(5000, 5000);
            CollectionAssert.IsEmpty(draw);
        }

        [Test]
        public void TheNearestComeFirstAndOnlySoManyAtOnce()
        {
            var order = new List<Chunk>();
            for (int frame = 0; frame < 20; frame++)
            {
                views.Look(new Picture(176, 48, 120, 40), 2, draw, free);
                Assert.LessOrEqual(draw.Count, 2);
                order.AddRange(draw);
            }
            Assert.Greater(order.Count, 6);
            CollectionAssert.AllItemsAreUnique(order);
            double Far(Chunk chunk) => Math.Pow(chunk.X * 32 + 16 - 176, 2) + Math.Pow(chunk.Y * 32 + 16 - 48, 2);
            CollectionAssert.AreEqual(order.OrderBy(Far).Select(Far).ToList(), order.Select(Far).ToList());
            Assert.AreEqual(At(5, 1), order[0]);
        }

        [Test]
        public void AViewIsFreedOnlyFurtherOffThanItIsMade()
        {
            // The right edge of the view and 8 more is at x + 16: from 49 on it reaches into the third Chunk (64).
            Look(47, 48);
            CollectionAssert.DoesNotContain(views.Made, At(2, 1));
            Look(49, 48);
            CollectionAssert.Contains(draw, At(2, 1));
            for (int step = 0; step < 10; step++)
            {
                Look(step % 2 == 0 ? 47 : 49, 48);
                CollectionAssert.IsEmpty(draw);
                CollectionAssert.IsEmpty(free);
            }
            // 16 beyond the view is x + 24: kept until it is below 64.
            Look(41, 48);
            CollectionAssert.IsEmpty(free);
            Look(39, 48);
            CollectionAssert.Contains(free, At(2, 1));
            CollectionAssert.DoesNotContain(views.Made, At(2, 1));
        }

        [Test]
        public void ADigInTheMiddleOfAChunkDrawsOnlyThatOne()
        {
            Set(48, 48, BlockKind.Stone);
            // Wide enough that the Chunks round it are made too: they are the ones that must be left alone.
            var picture = new Picture(48, 48, 40, 40);
            views.Look(picture, 1000, draw, free);
            Assert.Greater(views.Made.Count, 1);
            Set(48, 48, BlockKind.None);
            views.Look(picture, 1000, draw, free);
            CollectionAssert.AreEqual(new[] { At(1, 1) }, draw);
        }

        [Test]
        public void ADigAtABorderDrawsTheNeighbourToo([Values(1, 2, 3, 4)] int side)
        {
            // Two Blocks that touch over a border of the Chunk at (1, 1).
            (int x, int y, int beyondX, int beyondY, Chunk other) = side switch
            {
                1 => (63, 48, 64, 48, At(2, 1)),
                2 => (32, 48, 31, 48, At(0, 1)),
                3 => (48, 63, 48, 64, At(1, 2)),
                _ => (48, 32, 48, 31, At(1, 0))
            };
            Set(x, y, BlockKind.Stone);
            Set(beyondX, beyondY, BlockKind.Stone);
            var picture = new Picture(48, 48, 40, 40);
            views.Look(picture, 1000, draw, free);
            CollectionAssert.IsSubsetOf(new[] { At(1, 1), other }, views.Made);
            Set(x, y, BlockKind.None);
            views.Look(picture, 1000, draw, free);
            CollectionAssert.AreEquivalent(new[] { At(1, 1), other }, draw);
            views.Look(picture, 1000, draw, free);
            CollectionAssert.IsEmpty(draw);
        }

        [Test]
        public void AnObjectThatComesGoesOrOpensDrawsItsChunkAgain()
        {
            Set(48, 47, BlockKind.Stone);
            Look(48, 48);
            var door = new WorldObject(ItemKind.Door, new Spot(48, 48));
            objects.Put(door);
            Look(48, 48);
            CollectionAssert.AreEqual(new[] { At(1, 1) }, draw);

            var host = new ObjectHost(objects, new LooseItems());
            var body = new Body(46.5f, 49, 0.8f, 0.8f);
            Assert.AreEqual(Refusal.None, host.Decide(1, ObjectRequest.UseDoor(1, door.Spot, body.X, body.Y, open: true), body,
                Array.Empty<Body>(), Bag.ToStartWith(), Guid.NewGuid()).Refusal);
            Look(48, 48);
            CollectionAssert.AreEqual(new[] { At(1, 1) }, draw);

            objects.Unpack(At(1, 1), new WorldObjects(world).Pack(At(1, 1)));
            Look(48, 48);
            CollectionAssert.AreEqual(new[] { At(1, 1) }, draw);
        }

        [Test]
        public void GroundThatHasNotComeIsNotMadeAndWhenItComesItsNeighboursKnow()
        {
            arrived = new HashSet<Chunk> { At(1, 1) };
            Set(63, 48, BlockKind.Stone);
            Look(52, 48);
            CollectionAssert.AreEqual(new[] { At(1, 1) }, draw);
            // What comes next to it is air: now the Block at the border has an edge there.
            arrived.Add(At(2, 1));
            Look(52, 48);
            CollectionAssert.AreEquivalent(new[] { At(1, 1), At(2, 1) }, draw);
        }

        [Test]
        public void ADigAtACornerDrawsAllFourThatMeetThere()
        {
            Set(63, 63, BlockKind.Stone);
            var picture = new Picture(56, 56, 40, 40);
            views.Look(picture, 1000, draw, free);
            Set(63, 63, BlockKind.None);
            views.Look(picture, 1000, draw, free);
            CollectionAssert.AreEquivalent(new[] { At(1, 1), At(2, 1), At(1, 2), At(2, 2) }, draw);
        }

        [Test]
        public void AWallHammeredAwayAboveABorderDrawsTheGroundBelowAgain()
        {
            Set(48, 63, BlockKind.MeadowSoil);
            world[new Spot(48, 64)] = new Block(BlockKind.None, wall: WallKind.Stone);
            var picture = new Picture(48, 56, 16, 16);
            views.Look(picture, 1000, draw, free);
            world[new Spot(48, 64)] = new Block(BlockKind.None);
            views.Look(picture, 1000, draw, free);
            CollectionAssert.AreEquivalent(new[] { At(1, 1), At(1, 2) }, draw);
        }

        [Test]
        public void GroundThatIsLeftLosesItsViewAndItsNeighboursKnow()
        {
            arrived = new HashSet<Chunk> { At(1, 1), At(2, 1) };
            Set(63, 48, BlockKind.Stone);
            Look(52, 48);
            arrived.Remove(At(2, 1));
            Look(52, 48);
            CollectionAssert.AreEqual(new[] { At(2, 1) }, free);
            CollectionAssert.AreEqual(new[] { At(1, 1) }, draw);
            CollectionAssert.AreEqual(new[] { At(1, 1) }, views.Made);
            arrived.Add(At(2, 1));
            Look(52, 48);
            CollectionAssert.AreEquivalent(new[] { At(1, 1), At(2, 1) }, draw);
        }

        [Test]
        public void AChangeThatWaitsForItsTurnIsNotForgotten()
        {
            Set(63, 48, BlockKind.Stone);
            Set(64, 48, BlockKind.Stone);
            Look(60, 48);
            Set(64, 48, BlockKind.None);
            Look(60, 48, most: 1);
            var drawn = new List<Chunk>(draw);
            Look(60, 48, most: 1);
            drawn.AddRange(draw);
            CollectionAssert.AreEquivalent(new[] { At(1, 1), At(2, 1) }, drawn);
        }

        [Test]
        public void AFreedViewIsMadeAnewWhenItIsNearAgain()
        {
            Look(48, 48);
            Look(200, 48);
            CollectionAssert.Contains(free, At(1, 1));
            Look(48, 48);
            CollectionAssert.Contains(draw, At(1, 1));
        }

        [Test]
        public void SomebodyMustBeAllowedToBeDrawn()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Look(48, 48, most: 0));
        }
    }
}
