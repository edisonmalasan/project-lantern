using System;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>What hangs falls on whoever is under it: docs/sandbox/first-lands-mobs.md, "Umbrella Bat" (#85).</summary>
    public sealed class PlungeTests
    {
        // 1.5 to each side and 12 down, at 20.
        private static readonly FallShape Shape = new FallShape(aside: 1.5f, down: 12, speed: 20);
        // Its feet, or its point, are 11 over the floor.
        private static readonly Body Hanging = new Body(20.5f, 12.6f, 0.6f, 1.2f);

        private World world;

        [SetUp]
        public void AFloor() => world = Hall(40, 30);

        // As large as a player's hit box.
        private static Body Player(float x, float feet = 1) => new Body(x, feet + 0.4f, 0.8f, 0.8f);

        private void Put(int x, int y, BlockShape shape = BlockShape.Full) => world[new Spot(x, y)] = new Block(BlockKind.Timber, shape);

        private bool MayBegin(Body player) => Plunge.MayBegin(world, Shape, Hanging, player);

        [Test]
        public void ItBeginsWhenSomebodyIsUnderIt()
        {
            foreach (int side in new[] { 1, -1 })
            {
                Assert.IsTrue(MayBegin(Player(20.5f + side * 1.4f)));
                Assert.IsFalse(MayBegin(Player(20.5f + side * 1.6f)));
            }
            Assert.IsFalse(MayBegin(Player(20.5f, 12)), "Beside its point.");
            Assert.IsFalse(MayBegin(Player(20.5f, 14)), "Over it.");
        }

        [Test]
        public void NoFurtherDownThanItLooks()
        {
            Body high = new Body(20.5f, 14, 0.6f, 1.2f);
            Assert.AreEqual(13.4f, high.Y - high.Height / 2, 0.001f);
            Assert.IsTrue(Plunge.MayBegin(world, Shape, high, Player(20.5f, 1.1f)));
            Assert.IsFalse(Plunge.MayBegin(world, Shape, high, Player(20.5f, 0.9f)));
        }

        [TestCase(BlockShape.Full, false)]
        [TestCase(BlockShape.Platform, true)]
        public void NotThroughWhatIsSolid(BlockShape shape, bool begins)
        {
            Put(20, 5, shape);
            Assert.AreEqual(begins, MayBegin(Player(20.5f)));
            Assert.IsTrue(MayBegin(Player(20.5f, 6)), "They stand on it.");
        }

        [Test]
        public void NorThroughAWall()
        {
            Put(21, 8);
            Put(21, 7);
            Put(21, 6);
            Assert.IsFalse(MayBegin(Player(21.9f, 4)));
        }

        [TestCase(0.02)]
        [TestCase(0.05)]
        [TestCase(0.25)]
        public void ItFallsStraightAndSticks(double frame)
        {
            var plunge = new Plunge(Shape, Hanging);
            for (int i = 0; i < Math.Round(0.5 / frame); i++)
                plunge.Passes(world, frame);
            Assert.AreEqual((20.5f, false), (plunge.Body.X, plunge.IsOver));
            Assert.AreEqual(2.6f, plunge.Body.Y, 0.001f);
            for (int i = 0; i <= Math.Round(0.1 / frame); i++)
                plunge.Passes(world, frame);
            Assert.IsTrue(plunge.IsOver);
            Assert.AreEqual(1.6f, plunge.Body.Y, 0.001f);
            plunge.Passes(world, frame);
            Assert.AreEqual(1.6f, plunge.Body.Y, 0.001f);
        }

        [TestCase(BlockShape.Full)]
        [TestCase(BlockShape.Platform)]
        public void WhatIsBuiltUnderItMeanwhileStopsIt(BlockShape shape)
        {
            var plunge = new Plunge(Shape, Hanging);
            plunge.Passes(world, 0.2);
            Put(20, 4, shape);
            plunge.Passes(world, 1);
            Assert.AreEqual(5.6f, plunge.Body.Y, 0.001f);
            Assert.IsTrue(plunge.IsOver);
        }

        [Test]
        public void ItHurtsWhoIsUnderItOnceHoweverLongTheFramesAre([Values(0.02, 2)] double frame)
        {
            var plunge = new Plunge(Shape, Hanging);
            int under = 0, beside = 0, inTheAir = 0;
            for (double left = 2; left > 0; left -= frame)
            {
                plunge.Passes(world, frame);
                under += plunge.TryHit(1, Player(21.1f)) ? 1 : 0;
                beside += plunge.TryHit(2, Player(21.3f)) ? 1 : 0;
                inTheAir += plunge.TryHit(3, Player(21.1f, feet: 6)) ? 1 : 0;
            }
            Assert.AreEqual((1, 0, 1), (under, beside, inTheAir));
        }

        [Test]
        public void WhoComesWhenItSticksIsNotHurt()
        {
            var plunge = new Plunge(Shape, Hanging);
            plunge.Passes(world, 2);
            plunge.Passes(world, 0.02);
            Assert.IsFalse(plunge.TryHit(1, Player(20.5f)));
        }
    }
}
