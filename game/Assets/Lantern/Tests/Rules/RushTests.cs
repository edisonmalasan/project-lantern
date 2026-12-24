using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>A rush along the ground, with the numbers of the Hill Ram (meadow-mobs.md): 2.4 wide, 2 high, 10 far at 13.</summary>
    public sealed class RushTests
    {
        private static readonly RushShape Ram = new RushShape(far: 10, speed: 13);
        private const float Wide = 2.4f, High = 2;
        // The rows under the floor, so that a hole is deep. Everything below is told from the floor up.
        private const int Up = 2;

        private World world;

        // Stone up to row 0, and air.
        [SetUp]
        public void AFloor()
        {
            world = Hall(40, 14);
            for (int x = 0; x < 40; x++)
                for (int y = 1; y <= Up; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
        }

        // feet: 1 is on the floor.
        private Rush From(float x, bool right = true, float feet = 1) =>
            new Rush(Ram, new Body(x, feet + Up + High / 2, Wide, High), right);

        private void Stone(int x, int y) => world[new Spot(x, y + Up)] = new Block(BlockKind.Stone);
        private void Board(int x, int y) => world[new Spot(x, y + Up)] = new Block(BlockKind.Timber, BlockShape.Platform);
        private void Air(int x, int y) => world[new Spot(x, y + Up)] = default;
        // 1 deep, 2 deep and 3 deep.
        private void Dip(int x) => Air(x, 0);
        private void Pit(int x) { Air(x, 0); Air(x, -1); }
        private void Hole(int x) { Air(x, 0); Air(x, -1); Air(x, -2); }

        // A wall from the floor up, three high and one Block thick.
        private void Wall(int x)
        {
            for (int y = 1; y <= 3; y++)
                Stone(x, y);
        }

        private static void IsAt(float x, float feet, Rush rush)
        {
            Assert.AreEqual(x, rush.Body.X, 0.01f);
            Assert.AreEqual(feet + Up, rush.Body.Y - High / 2, 0.01f);
        }

        [Test]
        public void ItRunsStraightAtItsSpeedAsFarAsItGoes()
        {
            Rush rush = From(5);
            Assert.AreEqual(RushEnd.None, rush.Passes(world, 0.5));
            IsAt(11.5f, 1, rush);
            Assert.IsFalse(rush.IsOver);
            Assert.AreEqual(RushEnd.Far, rush.Passes(world, 1));
            IsAt(15, 1, rush);
            Assert.IsTrue(rush.IsOver);
            Assert.AreEqual(RushEnd.Far, rush.Passes(world, 1));
            IsAt(15, 1, rush);

            rush = From(20, right: false);
            rush.Passes(world, 2);
            IsAt(10, 1, rush);
        }

        [Test]
        public void SomethingSolidStopsItWithItsNoseOnIt()
        {
            Wall(12);
            Wall(25);
            Rush rush = From(5);
            Assert.AreEqual(RushEnd.Wall, rush.Passes(world, 2), "One long step does not carry it past.");
            IsAt(10.8f, 1, rush);

            rush = From(33, right: false);
            Assert.AreEqual(RushEnd.Wall, rush.Passes(world, 2));
            IsAt(27.2f, 1, rush);
        }

        // Its nose may begin inside the wall by less than a touch, as it may when it leans on it.
        [Test]
        public void AThinWallStopsItWhereverItStartsAndHoweverLongTheFramesAre(
            [Values(5f, 8.77f, 10.8f, 10.81f, 10.819f)] float from,
            [Values(0.001, 1.0 / 60, 0.05, 0.37, 2)] double frame)
        {
            Wall(12);
            Wall(27);
            foreach (bool right in new[] { true, false })
            {
                // To the left the same, mirrored about column 20.
                Rush rush = From(right ? from : 40 - from, right);
                for (int i = 0; i < 2000 && !rush.IsOver; i++)
                    rush.Passes(world, frame);
                Assert.AreEqual(RushEnd.Wall, rush.End);
                float middle = System.Math.Max(10.8f, from);
                IsAt(right ? middle : 40 - middle, 1, rush);
            }
        }

        [TestCase(10.801f)]
        [TestCase(10.81f)]
        [TestCase(10.819f)]
        [TestCase(11.3f)]
        public void WhatIsPutRightBeforeItsNoseStopsIt(float there)
        {
            Rush rush = From(5);
            rush.Passes(world, (there - 5) / 13.0);
            Wall(12);
            Assert.AreEqual(RushEnd.Wall, rush.Passes(world, 1));
            IsAt(there, 1, rush);
        }

        [Test]
        public void TheEdgeOfTheWorldStopsItToo()
        {
            Rush rush = From(1.19f, right: false);
            Assert.AreEqual(RushEnd.Wall, rush.Passes(world, 1));
            IsAt(1.19f, 1, rush);
        }

        [Test]
        public void AlsoWhatOnlyItsHeadMeetsAndNothingAboveIt()
        {
            Stone(12, 3);
            Assert.AreEqual(RushEnd.Far, From(5).Passes(world, 2), "It goes under that.");
            Stone(12, 2);
            Assert.AreEqual(RushEnd.Wall, From(5).Passes(world, 2));
        }

        [Test]
        public void ItStepsUpOneBlockAsWhenItWalks()
        {
            for (int x = 12; x < 40; x++)
                Stone(x, 1);
            Rush rush = From(5);
            Assert.AreEqual(RushEnd.Far, rush.Passes(world, 2));
            IsAt(15, 2, rush);
        }

        [TestCase(11)]
        [TestCase(12)]
        public void ButNotWhereThereIsNoRoomUpThere(int roofColumn)
        {
            Stone(12, 1);
            Stone(roofColumn, 3);
            Rush rush = From(5);
            Assert.AreEqual(RushEnd.Wall, rush.Passes(world, 2));
            IsAt(10.8f, 1, rush);
        }

        [Test]
        public void ItRunsDownAStepOfOne()
        {
            for (int x = 0; x < 12; x++)
                Stone(x, 1);
            Rush rush = From(5, feet: 2);
            Assert.AreEqual(RushEnd.Far, rush.Passes(world, 2));
            IsAt(15, 1, rush);
        }

        [Test]
        public void AndDownOneStepAfterAnother()
        {
            for (int x = 0; x < 13; x++)
                for (int y = 1; y <= System.Math.Min(4, 13 - x); y++)
                    Stone(x, y);
            Rush rush = From(5, feet: 5);
            Assert.AreEqual(RushEnd.Far, rush.Passes(world, 2));
            IsAt(15, 1, rush);
        }

        [Test]
        public void ADitchOnlyOneDeepNeverCatchesItHoweverWide()
        {
            for (int x = 10; x <= 13; x++)
                Dip(x);
            Rush rush = From(5);
            Assert.AreEqual(RushEnd.Far, rush.Passes(world, 2));
            IsAt(15, 1, rush);

            for (int x = 14; x < 40; x++)
                Dip(x);
            rush = From(5);
            Assert.AreEqual(RushEnd.Far, rush.Passes(world, 2));
            IsAt(15, 0, rush);
        }

        [Test]
        public void ADropOfTwoEndsIt()
        {
            for (int x = 12; x < 40; x++)
                Pit(x);
            Rush rush = From(5);
            Assert.AreEqual(RushEnd.Gap, rush.Passes(world, 2));
            IsAt(13.5f, 1, rush);
        }

        [Test]
        public void ItRollsOverAGapNarrowerThanItself()
        {
            Hole(12);
            Hole(13);
            Rush rush = From(5);
            Assert.AreEqual(RushEnd.Far, rush.Passes(world, 2));
            IsAt(15, 1, rush);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void ButFallsIntoAWiderOne(bool right)
        {
            Hole(12);
            Hole(13);
            Hole(14);
            Rush rush = From(right ? 5 : 20, right);
            Assert.AreEqual(RushEnd.Gap, rush.Passes(world, 2));
            IsAt(13.5f, 1, rush);
            Mob wide = Mob.Of(MobKind.Trundler);
            Assert.IsFalse(MobWalking.CanStand(world, wide, MobWalking.PlaceOf(wide, rush.Body)), "So it falls.");
        }

        [Test]
        public void OffAnEdgeItFallsAsIntoAGap()
        {
            for (int x = 12; x < 40; x++)
                Hole(x);
            Rush rush = From(5);
            Assert.AreEqual(RushEnd.Gap, rush.Passes(world, 2));
            Assert.That(rush.Body.X, Is.InRange(13.2f, 13.8f));
        }

        [Test]
        public void APlatformCarriesItAndDoesNotStopIt()
        {
            for (int x = 12; x <= 14; x++)
            {
                Hole(x);
                Board(x, 0);
            }
            Board(16, 1);
            Rush rush = From(8);
            Assert.AreEqual(RushEnd.Far, rush.Passes(world, 2));
            IsAt(18, 1, rush);
        }

        // A player one Block wide and two high.
        private static Body Player(float x, float feet = 1) => new Body(x, feet + Up + 1, 1, 2);

        [Test]
        public void ItHurtsWhoIsInItsWayEachOnce()
        {
            Rush rush = From(5);
            Assert.IsFalse(rush.TryHit(1, Player(5)), "Touching does not hurt: it has not moved.");
            rush.Passes(world, 0.1);
            Assert.IsFalse(rush.TryHit(1, Player(9)));
            rush.Passes(world, 0.2);
            Assert.IsTrue(rush.TryHit(1, Player(9)));
            Assert.IsFalse(rush.TryHit(1, Player(9)));
            Assert.IsTrue(rush.TryHit(2, Player(9)));
            Assert.IsFalse(rush.TryHit(3, Player(9, feet: 3.2f)), "Who jumps over it.");
        }

        [Test]
        public void ALongStepDoesNotCarryItPastAnybody()
        {
            Rush rush = From(5);
            rush.Passes(world, 2);
            Assert.IsTrue(rush.TryHit(1, Player(9)));

            rush = From(20, right: false);
            rush.Passes(world, 2);
            Assert.IsTrue(rush.TryHit(1, Player(16)), "To the left too.");
        }

        [Test]
        public void AStepUpDoesNotLiftWhatItRanThroughBefore()
        {
            for (int x = 12; x < 40; x++)
                Stone(x, 1);
            Rush rush = From(5);
            rush.Passes(world, 2);
            Assert.IsFalse(rush.TryHit(1, Player(7, feet: 3.2f)), "It passed there before it went up.");
            Assert.IsTrue(rush.TryHit(2, Player(14, feet: 3.5f)), "Up on the step it is higher.");
            Assert.IsTrue(rush.TryHit(3, Player(5)));
        }

        [Test]
        public void NorDoesAStepDown()
        {
            for (int x = 0; x < 12; x++)
                Stone(x, 1);
            Rush rush = From(5, feet: 2);
            rush.Passes(world, 2);
            Assert.IsFalse(rush.TryHit(1, Player(15.5f, feet: 3.2f)), "It is down by then.");
            Assert.IsTrue(rush.TryHit(2, Player(15.5f)), "Down there it hurts.");
            Assert.IsTrue(rush.TryHit(3, Player(7, feet: 3.5f)), "Before the step it was higher.");
        }

        [Test]
        public void WhatIsOverStaysOver()
        {
            Wall(12);
            Rush rush = From(5);
            rush.Passes(world, 2);
            for (int y = 1; y <= 3; y++)
                Air(12, y);
            Assert.AreEqual(RushEnd.Wall, rush.Passes(world, 2), "Though the wall is gone.");
            IsAt(10.8f, 1, rush);
        }

        [Test]
        public void WhoStandsBeforeTheWallIsHitAndAfterThatItHurtsNobody()
        {
            Wall(12);
            Rush rush = From(5);
            rush.Passes(world, 2);
            Assert.IsTrue(rush.TryHit(1, Player(11.5f)));
            rush.Passes(world, 0.1);
            Assert.IsFalse(rush.TryHit(2, Player(11.5f)));
        }
    }
}
