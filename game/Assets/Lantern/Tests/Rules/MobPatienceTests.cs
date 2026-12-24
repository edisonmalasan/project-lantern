using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class MobPatienceTests
    {
        [Test]
        public void AfterThirtySecondsOffEveryScreenAMobIsTakenAway()
        {
            var patience = new MobPatience();

            patience.Passes(29, onAScreen: false, hasAWay: true);
            Assert.IsFalse(patience.IsToBeTakenAway);

            patience.Passes(1, false, true);
            Assert.IsTrue(patience.IsToBeTakenAway);
        }

        [Test]
        public void BeingSeenStartsTheThirtySecondsAgain()
        {
            var patience = new MobPatience();
            patience.Passes(29, onAScreen: false, hasAWay: true);

            patience.Passes(1, true, true);
            patience.Passes(29, false, true);

            Assert.IsFalse(patience.IsToBeTakenAway);
        }

        [Test]
        public void AfterEightSecondsWithoutAWayItLosesInterest()
        {
            var patience = new MobPatience();

            patience.Passes(7, onAScreen: true, hasAWay: false);
            Assert.IsFalse(patience.HasLostInterest);

            patience.Passes(1, true, false);
            Assert.IsTrue(patience.HasLostInterest);
            Assert.IsFalse(patience.IsToBeTakenAway);
        }

        [Test]
        public void AWayStartsTheEightSecondsAgain()
        {
            var patience = new MobPatience();
            patience.Passes(7, onAScreen: true, hasAWay: false);

            patience.Passes(1, true, true);
            patience.Passes(7, true, false);

            Assert.IsFalse(patience.HasLostInterest);
        }

        [Test]
        public void AfterTwoMinutesInOnePlaceAPlayerHasStoodStill()
        {
            var watch = new StillWatch();
            watch.Passes(0, 10, 5);

            watch.Passes(119, 10, 5);
            Assert.IsFalse(watch.HasStoodStill);

            watch.Passes(1, 10, 5);
            Assert.IsTrue(watch.HasStoodStill);
        }

        // Turning round or a small step is still standing still. 2 Blocks is a proposal: no sheet says (#48).
        [TestCase(12f, 5f, true)]
        [TestCase(10f, 3f, true)]
        [TestCase(12.5f, 5f, false)]
        [TestCase(11.5f, 6.5f, false)]
        public void WhoGoesMoreThanTwoBlocksHasNotStoodStill(float x, float y, bool still)
        {
            var watch = new StillWatch();
            watch.Passes(0, 10, 5);
            watch.Passes(120, 10, 5);

            watch.Passes(1, x, y);

            Assert.AreEqual(still, watch.HasStoodStill);
        }

        // Measured from where they stopped, so that creeping along does not count.
        [Test]
        public void CreepingAwayInSmallStepsIsNotStandingStill()
        {
            var watch = new StillWatch();
            for (int i = 0; i < 200; i++)
                watch.Passes(1, 10 + i * 0.5f, 5);

            Assert.IsFalse(watch.HasStoodStill);
        }

        [Test]
        public void TheTwoMinutesStartAgainAtTheNewPlace()
        {
            var watch = new StillWatch();
            watch.Passes(0, 10, 5);
            watch.Passes(100, 10, 5);
            watch.Passes(1, 20, 5);

            watch.Passes(119, 20, 5);
            Assert.IsFalse(watch.HasStoodStill);

            watch.Passes(1, 20, 5);
            Assert.IsTrue(watch.HasStoodStill);
        }
    }
}
