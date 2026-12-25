using System;
using System.Collections.Generic;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>docs/sandbox/boss-fights.md, Soft Landing, exactly.</summary>
    public sealed class SoftLandingTests
    {
        private SoftLanding landing;
        private World world;

        [SetUp]
        public void SomebodyStandsAtTen()
        {
            landing = new SoftLanding();
            world = new World(30, 30);
            for (int x = 0; x < 30; x++)
                world[new Spot(x, 9)] = new Block(BlockKind.Silt);
            Assert.IsFalse(Stands(10));
        }

        private static Body At(float feet, float x = 10.5f) => new Body(x, feet + 0.4f, 0.8f, 0.8f);

        private bool Stands(float feet) => landing.Lands(At(feet), stands: true, holds: false);

        private void Falls(params float[] through)
        {
            foreach (float feet in through)
                Assert.IsFalse(landing.Lands(At(feet), stands: false, holds: false));
        }

        private void Holds(float feet) => Assert.IsFalse(landing.Lands(At(feet), stands: false, holds: true));

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string text = Sheets.Read("docs/sandbox/boss-fights.md");
            StringAssert.Contains($"you land on ground **{SoftLanding.From} Blocks or more** below the highest point since you last stood", text);
            StringAssert.Contains($"a cushion of jelly lies under you, {JellyCushion.Wide} wide, for {JellyCushion.Lasts} s.", text);
            StringAssert.Contains($"**Whoever jumps from it jumps {JellyCushion.JumpsHigh} high instead of 3.5,**", text);
        }

        [TestCase(2.1f, false)]
        [TestCase(2f, true)]
        [TestCase(-20f, true)]
        public void EightBlocksDeepIsDeepEnough(float down, bool isSoft)
        {
            Falls(9, 5);
            Assert.AreEqual(isSoft, Stands(down));
            Assert.IsFalse(Stands(down), "It lands once.");
        }

        [Test]
        public void TheHighestPointOfTheJumpCounts()
        {
            Falls(11, 13.5f, 12, 8);
            Assert.IsTrue(Stands(5.5f));
            Falls(6, 9, 6);
            Assert.IsFalse(Stands(1.1f), "from there it counts anew");
        }

        [Test]
        public void AThreadOnTheWayStartsTheCountAnew()
        {
            Falls(6);
            Holds(4);
            Holds(5);
            Falls(3, 0);
            Assert.IsFalse(Stands(-2.9f));
            Holds(5);
            Falls(0);
            Assert.IsTrue(Stands(-3));
        }

        // A pool so shallow that they are in the water and on its ground in the same step.
        [Test]
        public void OnTheGroundOfAPoolOrOnAThreadLiesNone()
        {
            Falls(12, 6);
            Assert.IsFalse(landing.Lands(At(0), stands: true, holds: true));
            Assert.IsFalse(landing.Lands(At(0), stands: true, holds: false), "nor when the water is gone");
            Falls(3);
            Assert.IsFalse(Stands(-4), "it was a landing, so the count began anew there");
            Falls(4);
            Assert.IsTrue(Stands(-4));
        }

        [Test]
        public void WhoStepsDownWithoutFallingLandsOnNothing()
        {
            Assert.IsFalse(Stands(0));
        }

        [Test]
        public void DownAStairEverySecondLandingIsSoftIfTheyJumpFromEach()
        {
            var soft = new List<bool>();
            for (int feet = 1; feet > -60; feet -= 9)
            {
                Falls(feet + 9, feet + 5);
                soft.Add(Stands(feet));
                if (soft[soft.Count - 1])
                    landing.JumpsFromACushion();
            }
            CollectionAssert.AreEqual(new[] { true, false, true, false, true, false, true }, soft);
        }

        [Test]
        public void AlsoALittleLandingIsTheNextOne()
        {
            landing.JumpsFromACushion();
            Falls(11);
            Assert.IsFalse(Stands(10));
            Falls(9);
            Assert.IsTrue(Stands(0));
        }

        [Test]
        public void ToBeSomewhereElseIsNoFall()
        {
            Falls(9);
            landing.IsMoved();
            Falls(-5);
            Assert.IsFalse(Stands(-6));
            landing.IsMoved();
            Assert.IsFalse(Stands(-30));
        }

        // ---- The cushion

        [Test]
        public void ItCarriesThoseWhoStandOnItAndNobodyBeside()
        {
            JellyCushion cushion = JellyCushion.Under(world, At(10), 5).Value;
            Assert.AreEqual(new JellyCushion(10.5f, 10, new Spot(10, 9), 5), cushion);
            // It reaches from 9 to 12, and they are 0.8 wide.
            foreach ((float x, bool carries) in new[] { (8.55f, false), (8.65f, true), (10.5f, true), (12.35f, true), (12.45f, false) })
                Assert.AreEqual(carries, cushion.Carries(At(10, x)), $"{x}");
            Assert.IsTrue(cushion.Carries(At(10.03f)), "by a hair");
            Assert.IsFalse(cushion.Carries(At(10.2f)), "over it");
            Assert.IsFalse(cushion.Carries(At(9.8f)), "under it");
        }

        [Test]
        public void ItLiesThereForThreeSecondsAndAsLongAsItsGround()
        {
            JellyCushion cushion = JellyCushion.Under(world, At(10), 5).Value;
            Assert.AreEqual((true, true, false), (cushion.Lies(world, 5), cushion.Lies(world, 7.99), cushion.Lies(world, 8)));
            world[new Spot(9, 9)] = default;
            world[new Spot(11, 9)] = default;
            Assert.IsTrue(cushion.Lies(world, 6), "not the ground beside them");
            world[new Spot(10, 9)] = default;
            Assert.IsFalse(cushion.Lies(world, 6));
            Assert.IsFalse(new JellyCushion(10.5f, 10, new Spot(30, 9), 5).Lies(world, 6), "beside the World");
        }

        [Test]
        public void AlsoOnAPlatformOnHalfABlockAndOnAnEdge()
        {
            world[new Spot(10, 9)] = default;
            Assert.IsNull(JellyCushion.Under(world, At(10), 0), "over a hole");
            Assert.AreEqual(new Spot(9, 9), JellyCushion.Under(world, At(10, 10.2f), 0)?.On, "its left edge");
            Assert.AreEqual(new Spot(11, 9), JellyCushion.Under(world, At(10, 10.8f), 0)?.On, "its right edge");
            Assert.IsNull(JellyCushion.Under(world, At(12), 0), "in the air");
            Assert.IsNull(JellyCushion.Under(world, At(0), 0), "under the World");

            world[new Spot(10, 9)] = default(Block).Placed(BlockKind.Timber, BlockShape.Platform);
            Assert.AreEqual(new Spot(10, 9), JellyCushion.Under(world, At(10), 0)?.On);
            world[new Spot(10, 10)] = default(Block).Placed(BlockKind.Timber, BlockShape.Half);
            Assert.AreEqual((new Spot(10, 10), 10.5f), (JellyCushion.Under(world, At(10.5f), 0)?.On, JellyCushion.Under(world, At(10.5f), 0)?.Feet));

            // Low on a slope: half a Block under their feet is the Platform, but they stand on the slope.
            world[new Spot(10, 10)] = default(Block).Placed(BlockKind.Timber, BlockShape.RisesRight);
            Assert.AreEqual(new Spot(10, 10), JellyCushion.Under(world, At(10.3f), 0)?.On);
        }
    }
}
