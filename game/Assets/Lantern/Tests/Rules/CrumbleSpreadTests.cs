using System;
using System.Collections.Generic;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class CrumbleSpreadTests
    {
        private static readonly Block Stone = new Block(BlockKind.Stone);
        private static readonly Block Sick = Stone.Turned(Sickness.Crumble);
        private static readonly Spot Source = new Spot(31, 4), Target = new Spot(32, 4);
        private World world;
        private CrumbleSpread spread;

        [SetUp]
        public void TwoStonesAcrossAChunkEdge()
        {
            world = new World(70, 10);
            world[Source] = Sick;
            world[Target] = Stone;
            // Seed 33 wins the very first one-in-forty roll. No player or loaded Chunk is needed.
            spread = new CrumbleSpread(33);
        }

        private IReadOnlyList<Spot> Play(double seconds = 30) =>
            spread.Advance(world, seconds, spot => false, Array.Empty<Warm>());

        [Test]
        public void AtThirtySecondsOfPlayTheFarStoneTurns()
        {
            Assert.IsEmpty(Play(29.99));
            Assert.AreEqual(Stone, world[Target]);
            Assert.AreEqual(0, spread.Ticks);
            Assert.AreEqual(29.99, spread.Remainder);
            CollectionAssert.AreEqual(new[] { Target }, Play(0.01));
            Assert.AreEqual(Sick, world[Target]);
            Assert.AreEqual(1, spread.Ticks);
            Assert.AreEqual(0, spread.Remainder);
        }

        [Test]
        public void ReopeningUsesTheSavedTickAndOnlyTheRemainingPlayTime()
        {
            spread = new CrumbleSpread(143);
            Assert.IsEmpty(Play(52.5));
            Assert.AreEqual(1, spread.Ticks);
            Assert.AreEqual(22.5, spread.Remainder);
            spread = new CrumbleSpread(143, spread.Ticks, spread.Remainder);
            Assert.IsEmpty(Play(0));
            Assert.IsEmpty(Play(7.49));
            CollectionAssert.AreEqual(new[] { Target }, Play(0.01));
            Assert.AreEqual(2, spread.Ticks);
            Assert.AreEqual(0, spread.Remainder);
        }
    }
}
