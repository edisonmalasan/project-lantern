using System;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>Sliding on, and what is slippery: docs/sandbox/first-lands-mobs.md, "The Whitewood" and "Frost Gulp" (#85).</summary>
    public sealed class SlideTests
    {
        private static readonly IceStrip[] NoStrips = Array.Empty<IceStrip>();

        private World world;

        [SetUp]
        public void AFloor() => world = Hall();

        // The front of it is 0.6 further.
        private static Slide From(float x, bool right = true, float feet = 1) => new Slide(new Body(x, feet + 0.5f, 1.2f, 1), right);

        // As large as a player's hit box.
        private static Body Player(float x, float feet = 1) => new Body(x, feet + 0.4f, 0.8f, 0.8f);

        private void Ice(int x, int y = 0) => world[new Spot(x, y)] = new Block(BlockKind.Ice);

        [Test]
        public void ItSlowsEvenlyFromEightToNothing()
        {
            Assert.AreEqual(8, Slide.GoneAfter(0.001) / 0.001, 0.02);
            Assert.AreEqual(3, Slide.GoneAfter(0.5), 0.001);
            Assert.AreEqual(4, Slide.GoneAfter(1), 0.001);
            Assert.AreEqual(4, Slide.GoneAfter(9), 0.001);
        }

        [Test]
        public void ItGoesFourInOneSecondWhateverTheFramesAre([Values(true, false)] bool right, [Values(0.02, 0.05, 0.5)] double frame)
        {
            Slide slide = From(20, right);
            int way = right ? 1 : -1, frames = (int)Math.Round(0.5 / frame);
            for (int i = 0; i < frames; i++)
                slide.Passes(world, frame);
            Assert.AreEqual(20 + 3 * way, slide.Body.X, 0.001f);
            Assert.IsFalse(slide.IsOver);
            for (int i = 0; i <= frames; i++)
                slide.Passes(world, frame);
            Assert.IsTrue(slide.IsOver);
            Assert.AreEqual((20 + 4f * way, 1.5f), (slide.Body.X, slide.Body.Y));
            Assert.AreEqual(right ? 20.6f : 15.4f, slide.Under.Left, 0.001f);
            Assert.AreEqual(right ? 24.6f : 19.4f, slide.Under.Right, 0.001f);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void TheLipOfADropStopsIt(bool right)
        {
            // One Block of ground is before it.
            world[new Spot(right ? 22 : 17, 0)] = default;
            Slide slide = From(right ? 20.4f : 19.6f, right);
            slide.Passes(world, 2);
            Assert.IsTrue(slide.IsOver);
            Assert.AreEqual(right ? 21.4f : 18.6f, slide.Body.X, 0.002f);
            Assert.AreEqual(1, slide.Under.Right - slide.Under.Left, 0.002f);
        }

        [TestCase(1)]
        [TestCase(2)]
        public void SomethingSolidStopsItAndWhatIsOverItDoesNot(int row)
        {
            world[new Spot(22, row)] = new Block(BlockKind.Stone);
            Slide slide = From(20);
            slide.Passes(world, 2);
            Assert.AreEqual(row == 1 ? 21.4f : 24, slide.Body.X, 0.002f);
        }

        [Test]
        public void WhatIsBuiltBeforeItStopsItToo()
        {
            Slide slide = From(20);
            slide.Passes(world, 0.25);
            Assert.AreEqual(21.75f, slide.Body.X, 0.001f);
            world[new Spot(23, 1)] = new Block(BlockKind.Timber);
            slide.Passes(world, 0.25);
            Assert.AreEqual(22.4f, slide.Body.X, 0.002f);
            world[new Spot(23, 1)] = default;
            slide.Passes(world, 1);
            Assert.AreEqual(22.4f, slide.Body.X, 0.002f, "What is over stays over.");
        }

        [Test]
        public void RightAtAWallItGoesNowhere()
        {
            world[new Spot(21, 1)] = new Block(BlockKind.Stone);
            Slide slide = From(20.4f);
            slide.Passes(world, 0.1);
            Assert.IsTrue(slide.IsOver);
            Assert.AreEqual(slide.Under.Left, slide.Under.Right, 0.001f);
            Assert.IsFalse(slide.Meets(slide.Body), "It did not slide into anybody.");
        }

        [Test]
        public void APlatformCarriesItAndDoesNotStopIt()
        {
            for (int x = 18; x < 30; x++)
                world[new Spot(x, 3)] = new Block(BlockKind.Timber, BlockShape.Platform);
            world[new Spot(23, 4)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Slide slide = From(20, feet: 4);
            slide.Passes(world, 1);
            Assert.AreEqual((4, 24f), (slide.Row, slide.Body.X));
        }

        // Its front begins at 20.6, and hurts up to 22.6.
        [TestCase(20f, 1f, true)]
        [TestCase(22.9f, 1f, true)]
        [TestCase(23.1f, 1f, false)]
        [TestCase(18.9f, 1f, false)]
        [TestCase(21f, 1.9f, true)]
        [TestCase(21f, 2.1f, false)]
        public void ItHurtsInTheFirstTwo(float x, float feet, bool hurts)
        {
            foreach (double frame in new[] { 0.02, 1 })
            {
                Slide slide = From(20);
                bool met = false;
                for (double left = 1; left > 0; left -= frame)
                {
                    slide.Passes(world, frame);
                    met |= slide.Meets(Player(x, feet));
                }
                Assert.AreEqual(hurts, met, $"{frame}");
            }
        }

        [Test]
        public void AndAfterThatNobody()
        {
            Slide slide = From(20);
            slide.Passes(world, 0.5);
            slide.Passes(world, 0.1);
            Assert.IsFalse(slide.Meets(slide.Body));
            slide = From(20);
            world[new Spot(21, 1)] = new Block(BlockKind.Stone);
            slide.Passes(world, 0.1);
            slide.Passes(world, 0.1);
            Assert.IsFalse(slide.Meets(slide.Body), "It is over.");
        }

        // ---- What is slippery

        [Test]
        public void ItIsTheGroundUnderTheMiddle()
        {
            Ice(10);
            Assert.IsTrue(Slippery.IsUnder(world, NoStrips, Player(10.5f)));
            Assert.IsTrue(Slippery.IsUnder(world, NoStrips, Player(10.9f)));
            Assert.IsFalse(Slippery.IsUnder(world, NoStrips, Player(11.2f)), "Only its side is over the ice.");
            Assert.IsFalse(Slippery.IsUnder(world, NoStrips, Player(9.8f)));
            Assert.IsFalse(Slippery.IsUnder(world, NoStrips, Player(10.5f, 1.1f)), "In the air.");
            world[new Spot(11, 0)] = default;
            Assert.IsTrue(Slippery.IsUnder(world, NoStrips, Player(11.2f)), "It hangs over the edge of the ice.");
        }

        [TestCase(BlockKind.Snow)]
        [TestCase(BlockKind.FrozenSoil)]
        public void NothingElseIs(BlockKind kind)
        {
            world[new Spot(10, 0)] = new Block(kind);
            Assert.IsFalse(Slippery.IsUnder(world, NoStrips, Player(10.5f)));
        }

        [TestCase(BlockKind.Ice)]
        [TestCase(BlockKind.ClearIce)]
        public void EitherIceIsSlipperyUnlessYouWearThumbSkates(BlockKind kind)
        {
            world[new Spot(10, 0)] = new Block(kind);
            Assert.IsTrue(Slippery.IsUnder(world, NoStrips, Player(10.5f)));
            Assert.IsFalse(Slippery.IsUnder(world, NoStrips, Player(10.5f), hasThumbSkates: true));
        }

        // ---- A rush that ends on ice

        private static readonly Mob Ram = Mob.Of(MobKind.HillRam), Drift = Mob.Of(MobKind.SevenCoats);
        private const float RamsEnd = 15.5f;

        private static Body Standing(Mob mob, float x) => new Body(x, 1 + mob.Height / 2, mob.Width, mob.Height);

        // The Ram runs from 5.5 to 15.5.
        private Rush Rushes(Mob mob, bool isTold = true)
        {
            Assert.AreEqual(10, mob.Attack.Far);
            return new Rush(mob, Standing(mob, 5.5f), true, isTold);
        }

        private bool EndsOnIce(Mob mob, bool right = true, float from = 5.5f) => Rush.EndsOnIce(world, NoStrips, mob, Standing(mob, from), right);

        [Test]
        public void ItsWarningKnowsWhetherItEndsOnIce()
        {
            for (int x = 8; x < 14; x++)
                Ice(x);
            Assert.IsFalse(EndsOnIce(Ram), "It only runs over it.");
            Ice(15);
            Assert.IsTrue(EndsOnIce(Ram));
            Assert.IsTrue(EndsOnIce(Ram, right: false, from: 25.5f));
            // Where the wall stops it there is ice too.
            Ice(14);
            world[new Spot(16, 1)] = world[new Spot(16, 2)] = new Block(BlockKind.Stone);
            Assert.IsFalse(EndsOnIce(Ram), "It does not get there.");
        }

        [Test]
        public void ItSlidesOnFourInOneSecond()
        {
            // Also where the ice goes on: it slides once.
            for (int x = 12; x < 35; x++)
                Ice(x);
            Rush rush = Rushes(Ram);
            double runs = Ram.Attack.Far / Ram.Attack.Speed;
            Assert.AreEqual(RushEnd.None, rush.Passes(world, runs + 0.5, NoStrips));
            Assert.AreEqual(RamsEnd + 3, rush.Body.X, 0.01f);
            Assert.AreEqual(RushEnd.None, rush.Passes(world, 0.4, NoStrips));
            Assert.AreEqual(RushEnd.Far, rush.Passes(world, 0.2, NoStrips));
            Assert.AreEqual(RamsEnd + 4, rush.Body.X, 0.01f);
        }

        [TestCase(true, false)]
        [TestCase(false, true)]
        public void ItDoesNotIfTheIceCameOrWentAfterItsWarningBegan(bool isTold, bool isThere)
        {
            if (isThere)
                Ice(15);
            Rush rush = Rushes(Ram, isTold);
            Assert.AreEqual(RushEnd.Far, rush.Passes(world, 1, NoStrips));
            Assert.AreEqual(RamsEnd, rush.Body.X, 0.01f);
        }

        [Test]
        public void AWallStopsItOnTheIceToo()
        {
            Ice(15);
            for (int y = 1; y < 4; y++)
                world[new Spot(18, y)] = new Block(BlockKind.Stone);
            Rush rush = Rushes(Ram);
            Assert.AreEqual(RushEnd.Wall, rush.Passes(world, 3, NoStrips));
            Assert.AreEqual(18 - Ram.Width / 2, rush.Body.X, 0.01f);
        }

        // Its nose is 1.2 before the middle of the Ram; the drift's lance ends 3 before its middle.
        [TestCase(MobKind.HillRam, 19f, true)]
        [TestCase(MobKind.HillRam, 19.2f, false)]
        [TestCase(MobKind.SevenCoats, 20.8f, true)]
        [TestCase(MobKind.SevenCoats, 21f, false)]
        public void TheSamePartHurtsInTheFirstTwoOfIt(MobKind kind, float x, bool hurts)
        {
            Ice(15);
            foreach (double frame in new[] { 0.02, 3 })
            {
                Rush rush = Rushes(Mob.Of(kind));
                bool hit = false;
                while (!rush.IsOver)
                {
                    rush.Passes(world, frame, NoStrips);
                    hit |= rush.TryHit(1, Player(x, 1.2f));
                }
                Assert.AreEqual(hurts, hit, $"{frame}");
                Assert.AreEqual(RamsEnd + 4, rush.Body.X, 0.01f);
            }
        }

        [Test]
        public void WhomTheRushHitTheSlideDoesNot()
        {
            Ice(15);
            Rush rush = Rushes(Ram);
            int hits = 0;
            while (!rush.IsOver)
            {
                rush.Passes(world, 0.02, NoStrips);
                // They are pushed along.
                hits += rush.TryHit(1, Player(rush.Body.X + 1)) ? 1 : 0;
            }
            Assert.AreEqual(1, hits);
        }
    }
}
