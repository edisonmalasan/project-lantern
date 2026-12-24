using System;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What the Host says to "my thread is on this cell".</summary>
    public sealed class ThreadHostTests
    {
        private static readonly Spot Ceiling = new Spot(10, 9);

        private readonly ThreadTuning tuning = new ThreadTuning();
        private World world;
        private ThreadHost host;
        private int number;

        [SetUp]
        public void ARowOfStoneFourUp()
        {
            world = new World(30, 20);
            Row(BlockKind.Stone);
            host = new ThreadHost(world, tuning);
            number = 0;
        }

        private void Row(BlockKind kind, BlockShape shape = BlockShape.Full)
        {
            for (int x = 0; x < world.Width; x++)
                world[new Spot(x, 9)] = new Block(kind, shape);
        }

        private static Body At(float x, float y) => new Body(x, y, 0.6f, 1.5f);

        // Seen by the Host at (10.5, 5), and there on their own PC unless said otherwise.
        private ThreadRefusal Ask(Spot spot, CellSide side = CellSide.Bottom, float x = 10.5f, float y = 5) =>
            host.Decide(1, new ThreadRequest(++number, spot, side, x, y), At(10.5f, 5)).Refusal;

        [Test]
        public void YesToAThreadOnAStoneCeiling()
        {
            ThreadAnswer answer = host.Decide(1, new ThreadRequest(7, Ceiling, CellSide.Bottom, 10.5f, 5), At(10.5f, 5));

            Assert.AreEqual(ThreadRefusal.None, answer.Refusal);
            Assert.AreEqual((7, Ceiling, CellSide.Bottom), (answer.Number, answer.Spot, answer.Side));
            Assert.AreEqual(world[Ceiling], answer.Truth);
        }

        // What the Host sees of a Guest is older than what the Guest asks from: 3 Blocks of room, as for digging.
        [Test]
        public void ALateGuestHasThreeBlocksOfRoom()
        {
            Assert.AreEqual(ThreadRefusal.None, Ask(Ceiling, x: 13.4f));
            Assert.AreEqual(ThreadRefusal.TooFar, Ask(Ceiling, x: 13.6f));
            Assert.AreEqual(ThreadRefusal.TooFar, Ask(Ceiling, x: float.NaN));
        }

        [Test]
        public void NothingFurtherThanTheReach()
        {
            Assert.AreEqual(ThreadRefusal.None,
                host.Decide(1, new ThreadRequest(1, Ceiling, CellSide.Bottom, 10.5f, 3), At(10.5f, 3)).Refusal);
            Assert.AreEqual(ThreadRefusal.TooFar,
                host.Decide(1, new ThreadRequest(2, Ceiling, CellSide.Bottom, 10.5f, 2.9f), At(10.5f, 2.9f)).Refusal);
        }

        [Test]
        public void ThereMustBeABlockWithThatSide()
        {
            Assert.AreEqual(ThreadRefusal.NothingThere, Ask(new Spot(10, 7)));
            Assert.AreEqual(ThreadRefusal.NothingThere, Ask(new Spot(-1, 5), CellSide.Right));
            Assert.AreEqual(ThreadRefusal.NothingThere, Ask(Ceiling, CellSide.Slope));
            Assert.AreEqual(ThreadRefusal.NothingThere, Ask(Ceiling, (CellSide)9));
            world[Ceiling] = world[Ceiling].Switched(true);
            Assert.AreEqual(ThreadRefusal.NothingThere, Ask(Ceiling));
        }

        [TestCase(BlockKind.Silt, BlockShape.Full, ThreadRefusal.Loose)]
        [TestCase(BlockKind.Rubble, BlockShape.Full, ThreadRefusal.Loose)]
        [TestCase(BlockKind.Stone, BlockShape.Platform, ThreadRefusal.DoesNotHold)]
        public void NoToWhatDoesNotHold(BlockKind kind, BlockShape shape, ThreadRefusal why)
        {
            Row(kind, shape);

            ThreadAnswer answer = host.Decide(1, new ThreadRequest(1, Ceiling, CellSide.Bottom, 10.5f, 5), At(10.5f, 5));

            Assert.AreEqual(why, answer.Refusal);
            Assert.AreEqual(world[Ceiling], answer.Truth);
        }

        [Test]
        public void NoWhenSomethingIsBetween()
        {
            world[new Spot(10, 7)] = new Block(BlockKind.Silt);

            Assert.AreEqual(ThreadRefusal.Covered, Ask(Ceiling));
        }

        [Test]
        public void NoToASideThatFacesAway()
        {
            Assert.AreEqual(ThreadRefusal.Covered, Ask(Ceiling, CellSide.Top));

            var alone = new Spot(10, 6);
            world[alone] = new Block(BlockKind.Stone);
            Assert.AreEqual(ThreadRefusal.Covered, Ask(alone, CellSide.Left, x: 12.5f, y: 6.5f));
            Assert.AreEqual(ThreadRefusal.None, Ask(alone, CellSide.Right, x: 12.5f, y: 6.5f));
        }

        // The World may have changed since the Guest saw it.
        [Test]
        public void ItAnswersByTheWorldAsItIsNow()
        {
            Assert.AreEqual(ThreadRefusal.None, Ask(Ceiling));
            world[Ceiling] = world[Ceiling].Dug();
            Assert.AreEqual(ThreadRefusal.NothingThere, Ask(Ceiling));
            world[Ceiling] = world[Ceiling].Placed(BlockKind.Silt);
            Assert.AreEqual(ThreadRefusal.Loose, Ask(Ceiling));
        }

        [Test]
        public void ARequestIsAnsweredOnce()
        {
            ThreadRefusal Ask(int player, int asked) =>
                host.Decide(player, new ThreadRequest(asked, Ceiling, CellSide.Bottom, 10.5f, 5), At(10.5f, 5)).Refusal;

            Assert.AreEqual(ThreadRefusal.None, Ask(1, 5));
            Assert.AreEqual(ThreadRefusal.AlreadyAnswered, Ask(1, 5));
            Assert.AreEqual(ThreadRefusal.AlreadyAnswered, Ask(1, 4));
            Assert.AreEqual(ThreadRefusal.None, Ask(1, 6));
            Assert.AreEqual(ThreadRefusal.None, Ask(2, 1));

            host.Forget(1);
            Assert.AreEqual(ThreadRefusal.None, Ask(1, 1));
        }

        // What the owner's PC chooses, a Host that sees the same World and the same place grants.
        [Test]
        public void WhateverTheChoiceTakesTheHostGrants()
        {
            var random = new Random(43);
            BlockKind[] kinds = { BlockKind.Stone, BlockKind.Stone, BlockKind.Timber, BlockKind.Silt };
            int asked = 0;
            for (int round = 0; round < 60; round++)
            {
                var rough = new World(20, 20);
                for (int cx = 0; cx < 20; cx++)
                    for (int cy = 0; cy < 20; cy++)
                        if (random.Next(100) < 12)
                            rough[new Spot(cx, cy)] = new Block(kinds[random.Next(kinds.Length)], (BlockShape)random.Next(7));
                var judge = new ThreadHost(rough, tuning);
                float x = 6 + (float)random.NextDouble() * 8, y = 6 + (float)random.NextDouble() * 8;

                for (int degrees = 0; degrees < 360; degrees += 3)
                {
                    double turn = degrees * Math.PI / 180;
                    ThreadChoice choice = ThreadAim.Choose(rough, x, y, (float)Math.Cos(turn), (float)Math.Sin(turn),
                        degrees % 2 == 0, 1, tuning, null);
                    if (!(choice.Hold is ThreadHold hold))
                        continue;
                    var request = new ThreadRequest(++asked, hold.Spot, hold.Side, x, y);
                    Assert.AreEqual(ThreadRefusal.None, judge.Decide(1, request, At(x, y)).Refusal,
                        $"round {round}, {degrees} degrees from {x}, {y}: {hold.Spot} {hold.Side}");
                }
            }
            Assert.Greater(asked, 1000);
        }
    }
}
