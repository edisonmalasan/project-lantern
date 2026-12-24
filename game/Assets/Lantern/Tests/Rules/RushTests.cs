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

        private World world;

        // A floor of stone, row 0, and air.
        [SetUp]
        public void AFloor() => world = Hall(40, 12);

        private Rush From(float x, bool right = true) => new Rush(Ram, new Body(x, 1 + High / 2, Wide, High), right);

        private void Stone(int x, int y) => world[new Spot(x, y)] = new Block(BlockKind.Stone);
        private void Board(int x, int y) => world[new Spot(x, y)] = new Block(BlockKind.Timber, BlockShape.Platform);
        private void Hole(int x) => world[new Spot(x, 0)] = default;

        private static void IsAt(float x, float feet, Rush rush)
        {
            Assert.AreEqual(x, rush.Body.X, 0.01f);
            Assert.AreEqual(feet, rush.Body.Y - High / 2, 0.01f);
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
            for (int y = 1; y <= 3; y++)
            {
                Stone(12, y);
                Stone(25, y);
            }
            Rush rush = From(5);
            Assert.AreEqual(RushEnd.Wall, rush.Passes(world, 2), "One long step does not carry it past.");
            IsAt(10.8f, 1, rush);

            rush = From(33, right: false);
            Assert.AreEqual(RushEnd.Wall, rush.Passes(world, 2));
            IsAt(27.2f, 1, rush);
        }

        [Test]
        public void ANoseThatLeansIntoAColumnStillMeetsIt()
        {
            for (int y = 1; y <= 3; y++)
            {
                Stone(12, y);
                Stone(25, y);
            }
            Rush rush = From(10.81f);
            Assert.AreEqual(RushEnd.Wall, rush.Passes(world, 1));
            IsAt(10.81f, 1, rush);

            rush = From(27.19f, right: false);
            Assert.AreEqual(RushEnd.Wall, rush.Passes(world, 1));
            IsAt(27.19f, 1, rush);
        }

        [Test]
        public void WhatIsPutRightBeforeItsNoseStopsIt()
        {
            Rush rush = From(5);
            rush.Passes(world, 5.81 / 13);
            for (int y = 1; y <= 3; y++)
                Stone(12, y);
            Assert.AreEqual(RushEnd.Wall, rush.Passes(world, 1));
            IsAt(10.81f, 1, rush);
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
            Assert.AreEqual(RushEnd.Far, From(8).Passes(world, 2));
        }

        // A player one Block wide and two high.
        private static Body Player(float x, float feet = 1) => new Body(x, feet + 1, 1, 2);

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
            Assert.IsTrue(rush.TryHit(3, Player(5, feet: 1)));
        }

        [Test]
        public void WhatIsOverStaysOver()
        {
            for (int y = 1; y <= 3; y++)
                Stone(12, y);
            Rush rush = From(5);
            rush.Passes(world, 2);
            for (int y = 1; y <= 3; y++)
                world[new Spot(12, y)] = default;
            Assert.AreEqual(RushEnd.Wall, rush.Passes(world, 2), "Though the wall is gone.");
            IsAt(10.8f, 1, rush);
        }

        [Test]
        public void WhoStandsBeforeTheWallIsHitAndAfterThatItHurtsNobody()
        {
            for (int y = 1; y <= 3; y++)
                Stone(12, y);
            Rush rush = From(5);
            rush.Passes(world, 2);
            Assert.IsTrue(rush.TryHit(1, Player(11.5f)));
            rush.Passes(world, 0.1);
            Assert.IsFalse(rush.TryHit(2, Player(11.5f)));
        }
    }
}
