using System;
using System.IO;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class ArrivedChunksTests
    {
        private static readonly Body[] Nobody = new Body[0];

        private World truth, mine;
        private ArrivedChunks arrived;

        [SetUp]
        public void AWorldOnTheHostAndNothingYetOnTheGuest()
        {
            // 4 x 4 Chunks, the last ones only partly inside.
            truth = new World(120, 100);
            mine = new World(120, 100);
            arrived = new ArrivedChunks(mine);
        }

        [Test]
        public void AChunkThatArrivesIsPutInItsPlace()
        {
            truth[new Spot(40, 70)] = new Block(BlockKind.Stone);
            Assert.IsFalse(arrived.Has(new Chunk(1, 2)));

            Assert.AreEqual(new Chunk(1, 2), arrived.Receive(truth.Pack(new Chunk(1, 2))));

            Assert.IsTrue(arrived.Has(new Chunk(1, 2)));
            Assert.AreEqual(truth[new Spot(40, 70)], mine[new Spot(40, 70)]);
        }

        [Test]
        public void GroundThatHasNotArrivedIsUnknownNotAir()
        {
            var there = new Spot(40, 70);
            Assert.IsTrue(arrived.IsUnknown(there));

            Arrive(new Chunk(1, 2));

            Assert.IsFalse(arrived.IsUnknown(there));
            Assert.IsTrue(arrived.IsUnknown(new Spot(31, 70)));
            Assert.IsTrue(arrived.IsUnknown(new Spot(64, 70)));
            Assert.IsTrue(arrived.IsUnknown(new Spot(40, 63)));
            Assert.IsTrue(arrived.IsUnknown(new Spot(40, 96)));
        }

        [Test]
        public void OutsideTheWorldIsNeverUnknown()
        {
            foreach (Spot spot in new[] { new Spot(-1, 50), new Spot(120, 50), new Spot(50, -1), new Spot(50, 100) })
                Assert.IsFalse(arrived.IsUnknown(spot), spot.ToString());
        }

        [Test]
        public void ADamagedOrForgedChunkIsRefusedAndCountsForNothing()
        {
            truth[new Spot(5, 5)] = new Block(BlockKind.Stone);
            byte[] damaged = truth.Pack(new Chunk(0, 0));
            damaged[damaged.Length / 2]++;
            byte[] ofAnotherWorld = new World(64, 64).Pack(new Chunk(0, 0));
            mine[new Spot(6, 6)] = new Block(BlockKind.Timber);

            Assert.Throws<InvalidDataException>(() => arrived.Receive(damaged));
            Assert.Throws<InvalidDataException>(() => arrived.Receive(ofAnotherWorld));

            Assert.IsFalse(arrived.Has(new Chunk(0, 0)));
            Assert.AreEqual(BlockKind.None, mine[new Spot(5, 5)].Kind);
            Assert.AreEqual(BlockKind.Timber, mine[new Spot(6, 6)].Kind);
        }

        [Test]
        public void NothingIsDugOrPlacedInGroundThatHasNotArrived()
        {
            // The Guest has the Chunk on the left only, and stands by its right edge.
            truth[new Spot(31, 9)] = new Block(BlockKind.Stone);
            Arrive(new Chunk(0, 0));
            var guess = new BlockGuess(mine, arrived.IsUnknown);
            var player = new Body(30.5f, 10.4f, 0.8f, 0.8f);

            // There is a Block to hold on to beside the Spot, so only the missing Chunk stands in the way.
            Assert.AreEqual(Refusal.Protected, guess.Place(new Spot(32, 9), BlockKind.Stone, BlockShape.Full, player, Nobody, out _));
            Assert.AreEqual(Refusal.Protected, guess.Dig(new Spot(32, 9), 1, player, out _));
            Assert.AreEqual(BlockKind.None, mine[new Spot(32, 9)].Kind);

            Arrive(new Chunk(1, 0));
            Assert.AreEqual(Refusal.None, guess.Place(new Spot(32, 9), BlockKind.Stone, BlockShape.Full, player, Nobody, out _));
        }

        private void Arrive(Chunk chunk) => arrived.Receive(truth.Pack(chunk));
    }
}
