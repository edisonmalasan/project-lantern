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
        private WorldObjects objects;
        private ChunkSender sender;
        private double now;

        [SetUp]
        public void AWideWorld()
        {
            world = new World(320, 320);
            objects = new WorldObjects(world);
            sender = new ChunkSender(world, objects);
            now = 0;
        }

        [Test]
        public void TheChunkTheGuestStandsInGoesFirst()
        {
            Assert.AreEqual(new Chunk(4, 4), ChunkOf(sender.Next(Guest, now, out _)));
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
            sender.Next(Guest, now, out _);

            Assert.AreEqual(new Chunk(8, 1), ChunkOf(Wait(At(270, 40))));
        }

        [Test]
        public void TheHostKnowsWhichChunksTheGuestHas()
        {
            Assert.IsFalse(sender.HasSent(new Spot(140, 140)));

            sender.Next(Guest, now, out _);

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
            sender = new ChunkSender(world, objects);

            Assert.AreEqual(25, SendAll(Guest).Count);
        }

        [Test]
        public void APlaceThatIsNoNumberDoesNotTroubleTheHost()
        {
            Assert.DoesNotThrow(() => Wait(new Body(float.NaN, float.PositiveInfinity, 0.8f, 0.8f)));
            Assert.DoesNotThrow(() => Wait(new Body(-1e30f, 1e30f, 0.8f, 0.8f)));
        }

        // What the sender may do, in bytes: so much a second, and so much saved up from a time when nothing went.
        private const int ASecond = 32_000, Saved = 8_192;

        [Test]
        public void NoMoreThan32KBASecondAndNotMuchLess()
        {
            foreach (Chunk chunk in Square(2, 2, 6, 6))
                Fill(chunk);
            var sent = new List<(double When, int Bytes)>();
            // Sixty times a second, as the game would ask it once a picture.
            for (int picture = 0; picture < 600; picture++)
                for (byte[] packed; (packed = sender.Next(Guest, picture / 60.0, out _)) != null;)
                    sent.Add((picture / 60.0, packed.Length));

            Assert.AreEqual(25, sent.Count);
            for (int from = 0; from < sent.Count; from++)
                for (int to = from, bytes = 0; to < sent.Count; to++)
                {
                    bytes += sent[to].Bytes;
                    Assert.LessOrEqual(bytes, Saved + ASecond * (sent[to].When - sent[from].When) + 1, $"Chunks {from} to {to}");
                }
            int all = sent.Sum(one => one.Bytes);
            Assert.Greater(all, 70_000, "Chunks too small to show anything");
            Assert.Less(sent[sent.Count - 1].When, (all - Saved) / (double)ASecond + 0.2, "slower than it may be");
        }

        [Test]
        public void NothingPilesUpWhileNothingIsSent()
        {
            foreach (Chunk chunk in Square(2, 2, 9, 6))
                Fill(chunk);
            SendAll(Guest);

            now += 1000;
            int bytes = 0;
            for (byte[] packed; (packed = sender.Next(At(236, 140), now, out _)) != null;)
                bytes += packed.Length;

            Assert.LessOrEqual(bytes, Saved);
            Assert.Greater(bytes, 0);
        }

        [Test]
        public void AChunkThatDoesNotFitWaitsAndNoSmallerOneGoesPastIt()
        {
            SendTwoFullOnesAndReachAThird(out Body guest);

            Assert.IsNull(sender.Next(guest, now, out _), "an empty Chunk, further away, would fit");
            Assert.AreEqual(new Chunk(4, 3), ChunkOf(Wait(guest)));
        }

        [Test]
        public void AGuestWhoIsCarriedOffWhileAChunkWaitsGetsNoBytesOfThatOne()
        {
            Fill(new Chunk(8, 1));
            SendTwoFullOnesAndReachAThird(out Body guest);
            Assert.IsNull(sender.Next(guest, now, out _));
            // Changed as often as each other, so only their places tell the two apart.
            Assert.AreEqual(world.VersionOf(new Chunk(4, 3)), world.VersionOf(new Chunk(8, 1)));

            byte[] packed = sender.Next(At(270, 40), now += 1, out Chunk chunk);

            Assert.AreEqual(new Chunk(8, 1), chunk);
            Assert.AreEqual(chunk, ChunkOf(packed));
        }

        [Test]
        public void AChunkIsPackedAsItIsSentNotAsItStartsToWait()
        {
            SendTwoFullOnesAndReachAThird(out Body guest);
            Assert.IsNull(sender.Next(guest, now, out _));

            var spot = new Spot(130, 100);
            world[spot] = new Block(BlockKind.ColdIronOre, BlockShape.Half);
            var copy = new World(320, 320);
            copy.Unpack(BlocksOf(Wait(guest)));

            Assert.AreEqual(world[spot], copy[spot]);
        }

        [Test]
        public void AClockThatStepsBackCostsNothingAndSendingGoesOnFromThere()
        {
            SendWhatMayGoOfAFullSquareAt(100);

            Assert.IsNull(sender.Next(Guest, 90, out _));
            Assert.IsNotNull(sender.Next(Guest, 90.25, out _), "a quarter of a second after the step back");
        }

        [Test]
        public void ATimeThatIsNoNumberCountsAsNoTimeAndIsNotRemembered(
            [Values(double.NaN, double.PositiveInfinity, double.NegativeInfinity)] double wrong)
        {
            SendWhatMayGoOfAFullSquareAt(100);

            Assert.IsNull(sender.Next(Guest, wrong, out _));
            Assert.IsNull(sender.Next(Guest, 100, out _), "no time has passed since");
            Assert.IsNotNull(sender.Next(Guest, 100.25, out _), "a quarter of a second later");
        }

        private void SendWhatMayGoOfAFullSquareAt(double time)
        {
            foreach (Chunk chunk in Square(2, 2, 6, 6))
                Fill(chunk);
            for (int sent = 0; sender.Next(Guest, time, out _) != null; sent++)
                Assert.Less(sent, 10, "it never stops sending");
        }

        [Test]
        public void TheHostIsToldWhichChunkTheBytesAre()
        {
            byte[] packed = sender.Next(At(270, 40), now, out Chunk chunk);

            Assert.AreEqual(ChunkOf(packed), chunk);
        }

        [Test]
        public void AChunkIsSentAgainWhenAskedThreeTimesAndNoMore()
        {
            var own = new Chunk(4, 4);
            sender.Next(Guest, now, out _);
            for (int time = 1; time <= 3; time++)
            {
                Assert.IsTrue(sender.AskAgain(own), $"time {time}");
                Assert.IsFalse(sender.HasSent(own));
                Assert.IsFalse(sender.AskAgain(own), "it is to be sent already, so this counts for nothing");
                Assert.AreEqual(own, ChunkOf(Wait(Guest)), "nearest first");
                Assert.IsTrue(sender.HasSent(own));
            }

            Assert.IsFalse(sender.AskAgain(own));
            Assert.IsTrue(sender.HasSent(own));
            // Each Chunk is counted by itself.
            Chunk other = ChunkOf(Wait(Guest));
            Assert.AreNotEqual(own, other);
            Assert.IsTrue(sender.AskAgain(other));
        }

        [Test]
        public void OnlyAChunkThatWasSentCanBeAskedForAgain()
        {
            sender.Next(Guest, now, out _);

            foreach (Chunk never in new[] { new Chunk(5, 4), new Chunk(-1, 0), new Chunk(10, 10), new Chunk(int.MaxValue, int.MinValue) })
            {
                Assert.IsFalse(sender.AskAgain(never), never.ToString());
                Assert.IsFalse(sender.HasSent(never), never.ToString());
            }
        }

        [Test]
        public void WhatIsAskedForAgainWaitsForTheRateLikeTheRest()
        {
            SendTwoFullOnesAndReachAThird(out Body guest);

            Assert.IsTrue(sender.AskAgain(new Chunk(4, 4)));

            Assert.IsNull(sender.Next(guest, now, out _), "too little is left for it");
            Assert.AreEqual(new Chunk(4, 4), ChunkOf(Wait(guest)));
        }

        [Test]
        public void TheCopySentAgainIsPackedAnewWhateverBecameOfTheFirst()
        {
            byte[] first = sender.Next(Guest, now, out Chunk chunk);
            first[first.Length / 2]++;

            sender.AskAgain(chunk);

            // Unpacking a damaged copy throws.
            Assert.AreEqual(chunk, ChunkOf(Wait(Guest)));
        }

        [Test]
        public void TheObjectsAreSentAsTheyAreAtThatMoment()
        {
            SendTwoFullOnesAndReachAThird(out Body guest);
            var pot = new WorldObject(ObjectKind.Pot, new Spot(130, 100));
            objects.Put(pot);
            Assert.IsNull(sender.Next(guest, now, out _));
            objects.UseUp(pot.Spot, ObjectKind.Pot);
            var chest = new WorldObject(ItemKind.Chest, new Spot(131, 100));
            objects.Put(chest);
            Assert.IsNull(sender.Next(guest, now, out _));
            chest.Chest.Put(0, new Stack(ItemKind.Stone, 3));

            byte[] packed = Wait(guest);

            var chunk = new Chunk(4, 3);
            Assert.AreEqual(chunk, ChunkOf(packed));
            Assert.AreEqual(objects.Pack(chunk), packed.Skip(4 + BlocksOf(packed).Length).ToArray());
        }

        [Test]
        public void AChunkWithMoreInItsChestsThanCanBeSavedUpGoesAndIsPaidBack()
        {
            for (int i = 0; i < 60; i++)
            {
                var it = new WorldObject(ItemKind.Chest, new Spot(128 + i % 32, 130 + i / 32));
                for (int place = 0; place < Chest.Places; place++)
                    it.Chest.Put(place, new Stack(new Thing(ItemKind.StrayHand, colour: (byte)place), 1));
                objects.Put(it);
            }
            // So little is missing, and still it waits until all is saved up.
            sender.Next(At(270, 40), now, out _);
            Assert.IsNull(sender.Next(Guest, now, out _));

            byte[] large = Wait(Guest);
            Assert.AreEqual(new Chunk(4, 4), ChunkOf(large));
            Assert.Greater(large.Length, 2 * Saved);

            double back = (large.Length - Saved) / (double)ASecond;
            Assert.IsNull(sender.Next(Guest, now + back - 0.01, out _));
            Assert.IsNotNull(sender.Next(Guest, now + back + 0.1, out _));
        }

        [Test]
        public void AskingInVainMakesNoGarbage()
        {
            SendTwoFullOnesAndReachAThird(out Body guest);
            Assert.AreEqual(0, GarbageOf(() => sender.Next(guest, now, out _)), "while a Chunk waits");

            SendAll(guest);

            Assert.AreEqual(0, GarbageOf(() => sender.Next(guest, now, out _)), "when all is sent");
        }

        /// <summary>
        /// The bytes that a hundred calls leave behind. The quietest of five rounds: the runtime itself leaves some now
        /// and then, but a call that does would do it in every round.
        /// </summary>
        private static long GarbageOf(Action call)
        {
            long least = long.MaxValue;
            for (int round = 0; round < 5; round++)
            {
                call();
                long before = GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < 100; i++)
                    call();
                least = Math.Min(least, GC.GetAllocatedBytesForCurrentThread() - before);
            }
            return least;
        }

        // The three nearest are full and the rest are empty and tiny. Two full ones leave too little for the third.
        private void SendTwoFullOnesAndReachAThird(out Body guest)
        {
            guest = At(139, 140);
            Fill(new Chunk(4, 4));
            Fill(new Chunk(3, 4));
            Fill(new Chunk(4, 3));
            Assert.AreEqual(new Chunk(4, 4), ChunkOf(sender.Next(guest, now, out _)));
            Assert.AreEqual(new Chunk(3, 4), ChunkOf(sender.Next(guest, now, out _)));
        }

        /// <summary>Every Spot something else, which squeezes as badly as a Chunk can.</summary>
        private void Fill(Chunk chunk)
        {
            var random = new Random(chunk.X * 100 + chunk.Y);
            for (int x = 0; x < Chunk.Size; x++)
                for (int y = 0; y < Chunk.Size; y++)
                {
                    Block wall = default(Block).Walled((WallKind)random.Next(2));
                    var kind = (BlockKind)random.Next(1, 9);
                    var shape = (BlockShape)random.Next(6);
                    Block block = random.Next(2) == 0 ? wall.Placed(kind, shape) : new Block(kind, shape, wall.Wall);
                    world[new Spot(chunk.Corner.X + x, chunk.Corner.Y + y)] =
                        block.Turned((Sickness)random.Next(4)).Switched(random.Next(2) == 0);
                }
        }

        private static Body At(float x, float y) => new Body(x, y, 0.8f, 0.8f);

        /// <summary>The next Chunk after a second, so that there is surely enough to send it.</summary>
        private byte[] Wait(Body guest) => sender.Next(guest, now += 1, out _);

        /// <summary>Asks until there is nothing left to send.</summary>
        private List<Chunk> SendAll(Body guest)
        {
            var chunks = new List<Chunk>();
            for (byte[] packed; (packed = Wait(guest)) != null;)
            {
                chunks.Add(ChunkOf(packed));
                Assert.Less(chunks.Count, 100, "it never stops sending");
            }
            return chunks;
        }

        private Chunk ChunkOf(byte[] packed) => new World(world.Width, world.Height).Unpack(BlocksOf(packed));

        /// <summary>What comes is the length of the Blocks, the Blocks, and the objects.</summary>
        private static byte[] BlocksOf(byte[] packed) => packed.Skip(4).Take(BitConverter.ToInt32(packed, 0)).ToArray();

        private static float DistanceTo(Body guest, Chunk chunk)
        {
            float x = chunk.Corner.X + Chunk.Size / 2 - guest.X, y = chunk.Corner.Y + Chunk.Size / 2 - guest.Y;
            return x * x + y * y;
        }

        private static IEnumerable<Chunk> Square(int left, int bottom, int right, int top) =>
            from x in Enumerable.Range(left, right - left + 1) from y in Enumerable.Range(bottom, top - bottom + 1) select new Chunk(x, y);
    }
}
