using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class ChunkSenderTests
    {
        // 10 x 10 Chunks. The Guest starts in Chunk (4, 4), a little left of and below its middle.
        private static readonly Body Guest = At(140, 140);

        private World world;
        private ChunkSender sender;
        private double now;

        [SetUp]
        public void AWideWorld()
        {
            world = new World(320, 320);
            sender = new ChunkSender(world);
            now = 0;
        }

        [Test]
        public void TheChunkTheGuestStandsInGoesFirst()
        {
            Assert.AreEqual(new Chunk(4, 4), ChunkOf(sender.Next(Guest, now)));
        }

        [Test]
        public void ThenTheRestNearestFirst()
        {
            float[] far = SendAll(Guest).Select(chunk => DistanceTo(Guest, chunk)).ToArray();

            CollectionAssert.AreEqual(far.OrderBy(one => one).ToArray(), far);
        }

        [Test]
        public void OnlyTheFiveByFiveRoundTheGuestAreSentAndEachOnce()
        {
            List<Chunk> sent = SendAll(Guest);

            CollectionAssert.AreEquivalent(Square(2, 2, 6, 6), sent);
        }

        [Test]
        public void AtACornerOfTheWorldThereAreFewer()
        {
            CollectionAssert.AreEquivalent(Square(0, 0, 2, 2), SendAll(At(1, 1)));
            CollectionAssert.AreEquivalent(Square(7, 7, 9, 9), SendAll(At(319, 319)));
        }

        [Test]
        public void FurtherChunksFollowAsTheGuestMoves()
        {
            SendAll(Guest);

            CollectionAssert.AreEquivalent(Square(7, 2, 7, 6), SendAll(At(172, 140)));
        }

        [Test]
        public void AGuestCarriedFarAwayGetsTheNewSurroundingsFirst()
        {
            sender.Next(Guest, now);

            Assert.AreEqual(new Chunk(8, 1), ChunkOf(Wait(At(270, 40))));
        }

        [Test]
        public void TheHostKnowsWhichChunksTheGuestHas()
        {
            Assert.IsFalse(sender.HasSent(new Spot(140, 140)));

            sender.Next(Guest, now);

            Assert.IsTrue(sender.HasSent(new Chunk(4, 4)));
            Assert.IsTrue(sender.HasSent(new Spot(140, 140)));
            Assert.IsFalse(sender.HasSent(new Chunk(5, 4)));
            Assert.IsFalse(sender.HasSent(new Spot(160, 140)));
            Assert.IsFalse(sender.HasSent(new Spot(-1, 140)));
        }

        [Test]
        public void WhoLeavesAndJoinsAgainGetsEverythingAgain()
        {
            SendAll(Guest);
            sender = new ChunkSender(world);

            Assert.AreEqual(25, SendAll(Guest).Count);
        }

        [Test]
        public void APlaceThatIsNoNumberDoesNotTroubleTheHost()
        {
            Assert.DoesNotThrow(() => Wait(new Body(float.NaN, float.PositiveInfinity, 0.8f, 0.8f)));
            Assert.DoesNotThrow(() => Wait(new Body(-1e30f, 1e30f, 0.8f, 0.8f)));
        }

        private static Body At(float x, float y) => new Body(x, y, 0.8f, 0.8f);

        /// <summary>The next Chunk after a second, so that there is surely enough to send it.</summary>
        private byte[] Wait(Body guest) => sender.Next(guest, now += 1);

        /// <summary>Asks until there is nothing left to send.</summary>
        private List<Chunk> SendAll(Body guest)
        {
            var chunks = new List<Chunk>();
            for (byte[] packed; (packed = Wait(guest)) != null;)
                chunks.Add(ChunkOf(packed));
            return chunks;
        }

        private Chunk ChunkOf(byte[] packed) => new World(world.Width, world.Height).Unpack(packed);

        private static float DistanceTo(Body guest, Chunk chunk)
        {
            float x = chunk.Corner.X + Chunk.Size / 2 - guest.X, y = chunk.Corner.Y + Chunk.Size / 2 - guest.Y;
            return x * x + y * y;
        }

        private static IEnumerable<Chunk> Square(int left, int bottom, int right, int top) =>
            from x in Enumerable.Range(left, right - left + 1) from y in Enumerable.Range(bottom, top - bottom + 1) select new Chunk(x, y);
    }
}
