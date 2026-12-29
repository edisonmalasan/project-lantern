using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class ArrivedChunksTests
    {
        private static readonly Body[] Nobody = new Body[0];

        private World truth, mine;
        private WorldObjects trueObjects, myObjects;
        private ArrivedChunks arrived;

        [SetUp]
        public void AWorldOnTheHostAndNothingYetOnTheGuest()
        {
            // 4 x 4 Chunks, the last ones only partly inside.
            truth = new World(120, 100);
            mine = new World(120, 100);
            trueObjects = new WorldObjects(truth);
            myObjects = new WorldObjects(mine);
            arrived = new ArrivedChunks(mine, myObjects);
        }

        [Test]
        public void WhiteStairWaitsForTheHooksAboveAndTheEmptyPlaceBelow()
        {
            Spot Step(int n) => new Spot(36 + 2 * n, 27 + 5 * n);
            for (int i = 0; i < 6; i++)
                trueObjects.Put(new WorldObject(ObjectKind.Hook, Step(i)));
            Assert.IsTrue(trueObjects.IsBottomOfWhiteStair(Step(0)));
            Assert.IsFalse(trueObjects.IsBottomOfWhiteStair(Step(1)));

            var below = new Chunk(1, 0);
            Arrive(below);
            Assert.IsFalse(myObjects.IsBottomOfWhiteStair(Step(0), arrived));
            Arrive(new Chunk(1, 1));
            Assert.IsTrue(myObjects.IsBottomOfWhiteStair(Step(0), arrived));
            arrived.Forget(below);
            Assert.IsFalse(myObjects.IsBottomOfWhiteStair(Step(1), arrived));
        }

        [Test]
        public void WhiteStairNeedsFiveHooksOfTheWorldInOneDirection()
        {
            Spot Step(int n) => new Spot(36 + 2 * n, 27 + 5 * n);
            for (int i = 0; i < 5; i++)
                trueObjects.Put(new WorldObject(ItemKind.Hook, Step(i)));
            Assert.IsFalse(trueObjects.IsBottomOfWhiteStair(Step(0)));
            for (int i = 0; i < 4; i++)
                myObjects.Put(new WorldObject(ObjectKind.Hook, Step(i)));
            myObjects.Put(new WorldObject(ObjectKind.Hook, new Spot(40, 47)));
            Assert.IsFalse(myObjects.IsBottomOfWhiteStair(Step(0)));
            myObjects.Put(new WorldObject(ItemKind.Hook, Step(4)));
            Assert.IsFalse(myObjects.IsBottomOfWhiteStair(Step(0)));
        }

        [Test]
        public void AChunkThatArrivesIsPutInItsPlace()
        {
            truth[new Spot(40, 70)] = new Block(BlockKind.Stone);
            Assert.IsFalse(arrived.Has(new Chunk(1, 2)));

            Arrive(new Chunk(1, 2));

            Assert.IsTrue(arrived.Has(new Chunk(1, 2)));
            Assert.AreEqual(truth[new Spot(40, 70)], mine[new Spot(40, 70)]);
        }

        [Test]
        public void AGuestWhoComesLateGetsAPipeMouthWithTheBlockInIt()
        {
            var mouth = new Spot(40, 70);
            truth[new Spot(39, 70)] = new Block(BlockKind.Stone);
            trueObjects.Put(new WorldObject(ObjectKind.PipeMouth, mouth));
            truth[mouth] = default(Block).Placed(BlockKind.Stone);

            Arrive(new Chunk(1, 2));

            Assert.AreEqual(truth[mouth], mine[mouth]);
            Assert.AreEqual(ObjectKind.PipeMouth, myObjects[mouth].Kind);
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
            // Nor is there anything to wait for just past the left and bottom edges, where nothing has arrived.
            Assert.IsTrue(arrived.Has(At(-0.5f, 50)));
            Assert.IsTrue(arrived.Has(At(50, -0.5f)));
        }

        [Test]
        public void ADamagedOrForgedChunkIsRefusedAndCountsForNothing()
        {
            truth[new Spot(5, 5)] = new Block(BlockKind.Stone);
            byte[] damaged = Sent(new Chunk(0, 0));
            damaged[10]++;
            byte[] ofAnotherWorld = Joined(new World(64, 64).Pack(new Chunk(0, 0)), trueObjects.Pack(new Chunk(0, 0)));
            mine[new Spot(6, 6)] = new Block(BlockKind.Timber);

            Assert.Throws<InvalidDataException>(() => arrived.Receive(new Chunk(0, 0), damaged));
            Assert.Throws<InvalidDataException>(() => arrived.Receive(new Chunk(0, 0), ofAnotherWorld));

            Assert.IsFalse(arrived.Has(new Chunk(0, 0)));
            Assert.AreEqual(BlockKind.None, mine[new Spot(5, 5)].Kind);
            Assert.AreEqual(BlockKind.Timber, mine[new Spot(6, 6)].Kind);
        }

        [Test]
        public void TheObjectsOfAChunkComeWithIt()
        {
            var chunk = new Chunk(1, 2);
            trueObjects.Put(new WorldObject(ItemKind.Forge2, new Spot(63, 70)));
            trueObjects.Put(new WorldObject(ObjectKind.Pot, new Spot(70, 70)));

            arrived.ReceiveObjects(chunk, trueObjects.Pack(chunk));
            Assert.IsEmpty(myObjects.All, "never before it");
            Arrive(chunk);
            Assert.AreEqual(ObjectKind.Forge2, myObjects.All.Single().Kind);

            trueObjects.Put(new WorldObject(ObjectKind.Pot, new Spot(50, 70)));
            arrived.ReceiveObjects(chunk, trueObjects.Pack(chunk));
            Assert.AreEqual(2, myObjects.All.Count());
            Assert.Throws<InvalidDataException>(() => arrived.ReceiveObjects(chunk, trueObjects.Pack(chunk).Skip(1).ToArray()));
            Assert.AreEqual(2, myObjects.All.Count());
        }

        [Test]
        public void OfBlocksAndObjectsBothArriveOrNeither()
        {
            var chunk = new Chunk(0, 0);
            truth[new Spot(5, 5)] = new Block(BlockKind.Stone);
            trueObjects.Put(new WorldObject(ObjectKind.Pot, new Spot(6, 6)));
            byte[] blocks = truth.Pack(chunk), objects = trueObjects.Pack(chunk), sent = Sent(chunk);
            byte[] Broken(byte[] bytes)
            {
                var broken = (byte[])bytes.Clone();
                broken[broken.Length - 1]++;
                return broken;
            }

            foreach (byte[] wrong in new[]
            {
                Joined(Broken(blocks), objects), Joined(blocks, Broken(objects)), Joined(blocks, new byte[0]), Joined(new byte[0], objects),
                new byte[0], new byte[3], BitConverter.GetBytes(-1).Concat(blocks).ToArray(), BitConverter.GetBytes(int.MaxValue).Concat(blocks).ToArray(),
                BitConverter.GetBytes(blocks.Length + 1).Concat(blocks).ToArray(), sent.Append((byte)0).ToArray()
            })
            {
                Assert.Throws<InvalidDataException>(() => arrived.Receive(chunk, wrong));
                Assert.IsFalse(arrived.Has(chunk));
                Assert.AreEqual(BlockKind.None, mine[new Spot(5, 5)].Kind);
                Assert.IsEmpty(myObjects.All);
            }
            Assert.Throws<ArgumentNullException>(() => arrived.Receive(chunk, null));

            arrived.Receive(chunk, sent);
            Assert.AreEqual(BlockKind.Stone, mine[new Spot(5, 5)].Kind);
            Assert.AreEqual(ObjectKind.Pot, myObjects.All.Single().Kind);
        }

        [Test]
        public void BytesOfAnotherChunkThanAnnouncedAreRefused()
        {
            truth[new Spot(40, 70)] = new Block(BlockKind.Stone);
            mine[new Spot(41, 70)] = new Block(BlockKind.Timber);

            Assert.Throws<InvalidDataException>(() => arrived.Receive(new Chunk(0, 0), Sent(new Chunk(1, 2))));

            Assert.IsFalse(arrived.Has(new Chunk(0, 0)));
            Assert.IsFalse(arrived.Has(new Chunk(1, 2)));
            Assert.AreEqual(BlockKind.None, mine[new Spot(40, 70)].Kind);
            Assert.AreEqual(BlockKind.Timber, mine[new Spot(41, 70)].Kind);
        }

        // Between asking again and the new copy the Host sends no changes of that Chunk, because they are in the copy.
        // A Guest who did not take a Chunk that it has already would lose them for good.
        [Test]
        public void AChunkThatComesAgainBringsWhatChangedMeanwhile()
        {
            var sender = new ChunkSender(truth, trueObjects);
            var guest = new Body(48, 48, 0.8f, 0.8f);
            byte[] first = sender.Next(guest, 0, out Chunk chunk);
            arrived.Receive(chunk, first);
            Assert.IsTrue(sender.AskAgain(chunk));

            var spot = new Spot(40, 40);
            truth[spot] = new Block(BlockKind.Stone);
            Assert.IsFalse(sender.HasSent(spot), "so the change is not sent by itself");
            byte[] second = sender.Next(guest, 1, out Chunk again);
            arrived.Receive(again, second);

            Assert.AreEqual(chunk, again);
            Assert.AreEqual(truth[spot], mine[spot]);
        }

        // A dig that has no answer yet, in a Chunk that comes a second time: packed before or after the Host decided,
        // and so arriving before or after the answer. The Host says yes, or no because somebody changed the Block.
        [Test]
        public void ADigStillOpenInAChunkThatComesAgainEndsAsTheHostSays([Values] bool packedBefore, [Values] bool refused)
        {
            var spot = new Spot(40, 40);
            var chunk = new Chunk(1, 1);
            var player = new Body(38.5f, 40.5f, 0.8f, 0.8f);
            truth[spot] = new Block(BlockKind.Stone);
            Arrive(chunk);
            var host = new BlockHost(truth);
            var guess = new BlockGuess(mine, arrived.IsUnknown);
            Assert.AreEqual(Refusal.None, guess.Dig(spot, 1, player, out BlockRequest request));
            if (refused)
                truth[spot] = new Block(BlockKind.Timber);

            byte[] before = Sent(chunk);
            BlockAnswer answer = host.Decide(1, request, player, Nobody);
            if (packedBefore)
            {
                arrived.Receive(chunk, before);
                guess.Hear(answer);
            }
            else
            {
                guess.Hear(answer);
                Arrive(chunk);
            }

            Assert.AreEqual(refused ? Refusal.Changed : Refusal.None, answer.Refusal);
            Assert.AreEqual(truth[spot], mine[spot]);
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

        // The tests below have the Chunk (1, 1) from the start, which is Spots 32 to 63, and a small body in it.
        private static Body At(float x, float y) => new Body(x, y, 0.8f, 0.8f);

        [TestCase(80, 48, 63.6f, 48)]
        [TestCase(10, 48, 32.4f, 48)]
        [TestCase(48, 80, 48, 63.6f)]
        [TestCase(48, 10, 48, 32.4f)]
        public void ABodyStopsAtTheEdgeOfGroundThatHasNotArrived(float toX, float toY, float x, float y)
        {
            Arrive(new Chunk(1, 1));

            AssertAt(x, y, arrived.Move(At(48, 48), toX, toY));
        }

        [Test]
        public void WhereAllHasArrivedABodyMovesAsItLikes()
        {
            Arrive(new Chunk(1, 1));
            Arrive(new Chunk(2, 1));

            AssertAt(90, 40, arrived.Move(At(48, 48), 90, 40));
            AssertAt(33, 63, arrived.Move(At(90, 40), 33, 63));
        }

        // Two Chunks with a missing one between them, in a row or in a column, gone through either way.
        [TestCase(48, 48, 1, 0, 63.6f, 48)]
        [TestCase(112, 48, -1, 0, 96.4f, 48)]
        [TestCase(48, 48, 0, 1, 48, 63.6f)]
        [TestCase(48, 112, 0, -1, 48, 96.4f)]
        public void HoweverFastItGoesABodyNeverPassesThrough(float fromX, float fromY, int across, int up, float x, float y)
        {
            Arrive(new Chunk(1, 1));
            Arrive(across != 0 ? new Chunk(3, 1) : new Chunk(1, 3));

            // As far as a dash goes between two steps of the game, then far more than a Chunk at once.
            foreach (float step in new[] { 22f / 50, 22f, 64f, 500f })
            {
                Body body = At(fromX, fromY);
                for (int i = 0; i < 200; i++)
                    body = arrived.Move(body, body.X + across * step, body.Y + up * step);

                AssertAt(x, y, body);
            }
        }

        [Test]
        public void AlongTheEdgeABodyStillMovesAndFalls()
        {
            Arrive(new Chunk(1, 1));

            AssertAt(63.6f, 40, arrived.Move(At(63.6f, 48), 70, 40));
            AssertAt(40, 32.4f, arrived.Move(At(48, 32.4f), 40, 30));
        }

        // Standing on the line, or a hair over it, with the missing ground on the far side of it, and going along it
        // into the next Chunk.
        [TestCase(48, 32.4f, 90, 32.4f, 2, 1)]
        [TestCase(48, 32.39f, 90, 32.39f, 2, 1)]
        [TestCase(48, 63.61f, 90, 63.61f, 2, 1)]
        [TestCase(32.39f, 48, 32.39f, 90, 1, 2)]
        [TestCase(63.61f, 48, 63.61f, 90, 1, 2)]
        public void AlongTheEdgeABodyGoesOnIntoTheNextChunk(float fromX, float fromY, float toX, float toY, int chunkX, int chunkY)
        {
            Arrive(new Chunk(1, 1));
            Arrive(new Chunk(chunkX, chunkY));

            AssertAt(toX, toY, arrived.Move(At(fromX, fromY), toX, toY), 0.011f);
        }

        [Test]
        public void ACornerIsNotCut()
        {
            Arrive(new Chunk(1, 1));
            Arrive(new Chunk(2, 1));
            Arrive(new Chunk(1, 2));

            AssertAt(70, 63.6f, arrived.Move(At(60, 60), 70, 70));
        }

        // A body on the line between two rows, or two columns, needs the ground of both.
        [TestCase(2, 1, 80, 64, 63.6f, 64)]
        [TestCase(2, 2, 80, 64, 63.6f, 64)]
        [TestCase(1, 2, 64, 80, 64, 63.6f)]
        [TestCase(2, 2, 64, 80, 64, 63.6f)]
        public void EveryPartOfABodyCounts(int chunkX, int chunkY, float toX, float toY, float x, float y)
        {
            Arrive(new Chunk(1, 1));
            Arrive(new Chunk(chunkX, chunkY));
            bool across = toX == 80;
            // The other Chunk under the body, so that it may stand where it starts.
            Arrive(across ? new Chunk(1, 2) : new Chunk(2, 1));

            AssertAt(x, y, arrived.Move(At(across ? 48 : 64, across ? 64 : 48), toX, toY));
        }

        [Test]
        public void ABodyInGroundThatHasNotArrivedIsHeldStill()
        {
            Arrive(new Chunk(1, 1));
            // All of it outside, and half of it: the right half, the left, the head and the feet.
            foreach (Body body in new[] { At(16, 16), At(64, 48), At(32, 48), At(48, 64), At(48, 32) })
            {
                Assert.IsFalse(arrived.Has(body));
                AssertAt(body.X, body.Y, arrived.Move(body, 48, 48));
                AssertAt(body.X, body.Y, arrived.Move(body, body.X, body.Y - 10));
            }

            Arrive(new Chunk(2, 1));

            Assert.IsTrue(arrived.Has(At(64, 48)));
            AssertAt(70, 48, arrived.Move(At(64, 48), 70, 48));
        }

        // Somebody who stands on the edge is not in the ground beyond, though the numbers may say so by a hair.
        [TestCase(63.61f, 48, 1, 0, 63.6f, 48)]
        [TestCase(32.39f, 48, -1, 0, 32.4f, 48)]
        [TestCase(48, 63.61f, 0, 1, 48, 63.6f)]
        [TestCase(48, 32.39f, 0, -1, 48, 32.4f)]
        public void AHairOverTheEdgeIsOnTheEdge(float fromX, float fromY, int across, int up, float x, float y)
        {
            Arrive(new Chunk(1, 1));
            Body body = At(fromX, fromY);

            Assert.IsTrue(arrived.Has(body));
            // Further that way it is put back onto the edge, and along the edge it moves as it likes.
            AssertAt(x, y, arrived.Move(body, fromX + across * 10, fromY + up * 10));
            float alongX = fromX + Math.Abs(up) * 5, alongY = fromY + Math.Abs(across) * 5;
            // It may come back by the hair.
            AssertAt(alongX, alongY, arrived.Move(body, alongX, alongY), 0.011f);
        }

        [Test]
        public void TheEdgeOfTheWorldHoldsNobody()
        {
            foreach (Chunk chunk in truth.Chunks)
                Arrive(chunk);

            // Against each side and past it: what stops a body there is the Frame, not this rule.
            foreach (Body body in new[] { At(0.4f, 50), At(119.6f, 50), At(50, 0.4f), At(50, 99.6f), At(125, 105), At(-5, -5) })
            {
                Assert.IsTrue(arrived.Has(body), $"{body.X}, {body.Y}");
                AssertAt(200, -100, arrived.Move(body, 200, -100));
                AssertAt(-100, 200, arrived.Move(body, -100, 200));
            }
        }

        // However thin a body is, or of however little sense, it is at least where its middle is.
        [Test]
        public void ABodyWithNoSizeIsStillSomewhere([Values(0.03f, 0f, -5f)] float size)
        {
            Arrive(new Chunk(1, 1));
            Body Small(float x, float y) => new Body(x, y, size, size);

            Assert.IsFalse(arrived.Has(Small(64, 48)));
            Assert.IsFalse(arrived.Has(Small(48, 64)));
            Assert.IsTrue(arrived.Has(Small(63.99f, 48)));
            foreach ((float toX, float toY, float x, float y) in new[]
                { (80f, 48f, 63.98f, 48f), (10f, 48f, 32.02f, 48f), (48f, 80f, 48f, 63.98f), (48f, 10f, 48f, 32.02f) })
            {
                Body body = arrived.Move(Small(48, 48), toX, toY);

                Assert.AreEqual(x, body.X, 0.001f, "across");
                Assert.AreEqual(y, body.Y, 0.001f, "up");
                Assert.AreEqual(size, body.Width);
                Assert.IsTrue(arrived.Has(body), "it must not end where it would be held for good");
            }
        }

        [Test]
        public void ABodyOrATargetThatIsNoNumberMovesNothing()
        {
            Arrive(new Chunk(1, 1));
            foreach (float wrong in new[] { float.NaN, float.PositiveInfinity, float.NegativeInfinity })
            {
                AssertAt(48, 48, arrived.Move(At(48, 48), wrong, 48));
                AssertAt(48, 48, arrived.Move(At(48, 48), 48, wrong));
            }

            foreach (Body nowhere in new[]
            {
                new Body(float.NaN, 48, 0.8f, 0.8f), new Body(48, float.NaN, 0.8f, 0.8f),
                new Body(48, 48, float.NaN, 0.8f), new Body(48, 48, 0.8f, float.NaN),
                new Body(float.PositiveInfinity, 48, 0.8f, 0.8f),
            })
            {
                Assert.IsFalse(arrived.Has(nowhere), $"{nowhere.X}, {nowhere.Y}, {nowhere.Width} x {nowhere.Height}");
                Body still = arrived.Move(nowhere, 40, 40);
                Assert.AreEqual((nowhere.X, nowhere.Y), (still.X, still.Y));
            }
        }

        [Test]
        public void AnEnormousMoveTakesNoLongerThanTheWorldIsWide()
        {
            foreach (Chunk chunk in truth.Chunks)
                Arrive(chunk);
            var clock = Stopwatch.StartNew();

            for (int again = 0; again < 3; again++)
                foreach (float far in new[] { 2e9f, -2e9f, 3e38f, -3e38f })
                {
                    Body across = arrived.Move(At(50, 50), far, 50), up = arrived.Move(At(50, 50), 50, far);

                    Assert.AreEqual(far, across.X);
                    Assert.AreEqual(far, up.Y);
                }

            Assert.Less(clock.Elapsed.TotalSeconds, 1);
        }

        // The World is 120 x 100, so its last Chunks reach to 128, past its edges.
        [Test]
        public void PastTheWorldThereIsNothingToWaitFor()
        {
            foreach (Body past in new[] { At(125, 50), At(50, 105), At(125, 105), At(120.4f, 50), At(50, 100.4f) })
                Assert.IsTrue(arrived.Has(past), $"{past.X}, {past.Y}");
            // Partly inside still waits.
            foreach (Body partly in new[] { At(120.2f, 50), At(50, 100.2f) })
                Assert.IsFalse(arrived.Has(partly), $"{partly.X}, {partly.Y}");
        }

        [Test]
        public void ABodyComingBackFromPastTheWorldStopsAtItsEdge()
        {
            AssertAt(120.4f, 50, arrived.Move(At(125, 50), 110, 50));
            AssertAt(50, 100.4f, arrived.Move(At(50, 105), 50, 90));
        }

        private static void AssertAt(float x, float y, Body body, float within = 0.001f)
        {
            Assert.AreEqual(x, body.X, within, "across");
            Assert.AreEqual(y, body.Y, within, "up");
            Assert.AreEqual(0.8f, body.Width);
            Assert.AreEqual(0.8f, body.Height);
        }

        private void Arrive(Chunk chunk) => arrived.Receive(chunk, Sent(chunk));

        /// <summary>As ChunkSender sends it.</summary>
        private byte[] Sent(Chunk chunk) => Joined(truth.Pack(chunk), trueObjects.Pack(chunk));

        private static byte[] Joined(byte[] blocks, byte[] objects) => BitConverter.GetBytes(blocks.Length).Concat(blocks).Concat(objects).ToArray();
    }
}
