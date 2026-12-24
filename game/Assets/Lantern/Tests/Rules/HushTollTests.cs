using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class HushTollTests
    {
        private static HushToll Toll(params float[] gaps) => new HushToll(HushPlace.Hall, gaps);

        [Test]
        public void ItsRingsLeaveOneAfterTheOtherFromWhereHeHangs()
        {
            HushToll toll = Toll(-90, -90, -90);

            Assert.AreEqual((3, 30f, 17.6f), (toll.Rings, toll.X, toll.Y));
            Assert.IsNull(toll.Radius(0, 0.89f));
            Assert.AreEqual(0.8f, toll.Radius(0, 1), 0.001f);
            Assert.IsNull(toll.Radius(1, 1.49f));
            Assert.AreEqual(0.8f, toll.Radius(2, 2.2f), 0.001f);
            Assert.AreEqual(17.9f, toll.Radius(0, 0.9f + 17.9f / 8), 0.001f);
            Assert.IsNull(toll.Radius(0, 0.9f + 18.1f / 8));
            Assert.AreEqual(0.9f + 1.2f + 18f / 8, toll.Length, 0.001f);
        }

        [TestCase(-90, -90, true)]
        [TestCase(-90, -112, true)]
        [TestCase(-90, -113, false)]
        [TestCase(-90, -68, true)]
        [TestCase(-90, -67, false)]
        [TestCase(-150, 190, true)]
        [TestCase(170, -170, true)]
        [TestCase(-90, 90, false)]
        public void AGapIs45DegreesWideAllRoundTheCircle(float gap, float degrees, bool isIn) =>
            Assert.AreEqual(isIn, Toll(gap).IsInGap(0, degrees));

        [Test]
        public void ARingTouchesWhoItPassesAndNotWhoStandsInItsGap()
        {
            HushToll toll = Toll(-90, 0);
            Body under = HushPlace.Standing(30, 11), side = new Body(36.2f, 17.6f, 0.6f, 0.8f);
            float at = 0.9f + 6.2f / 8;

            Assert.IsTrue(toll.Meets(0, at, side));
            Assert.IsFalse(toll.Meets(0, at, under), "in the gap");
            Assert.IsTrue(toll.Meets(1, at + 0.6f, under));
            Assert.IsFalse(toll.Meets(1, at + 0.6f, side), "in the gap");
            Assert.IsFalse(toll.Meets(1, at, under), "not out yet");
        }

        // A body 0.6 wide with its middle 6.2 away is touched while the ring, 0.5 thick, is between 5.65 and 6.75 or so.
        [TestCase(5.6f, false)]
        [TestCase(5.7f, true)]
        [TestCase(6.7f, true)]
        [TestCase(6.85f, false)]
        public void OnlyWhileItIsThere(float radius, bool meets) =>
            Assert.AreEqual(meets, Toll(-90).Meets(0, 0.9f + radius / 8, new Body(36.2f, 17.6f, 0.6f, 0.8f)));

        // Decision 53: the doorway is safe from Slam and Sweep, and not from this.
        [TestCase(14.3f)]
        [TestCase(15.7f)]
        [TestCase(44.3f)]
        [TestCase(45.7f)]
        public void ItReachesWhoeverStandsInADoorway(float x)
        {
            Body body = HushPlace.Standing(x, 11);
            Assert.IsTrue(HushPlace.Hall.IsInDoorway(body));

            Assert.IsTrue(Enumerable.Range(0, 1000).Any(step => Toll(-90).Meets(0, step / 200f, body)));
            var slam = new HushSlam(HushPlace.Built(), HushPlace.Hall, 30, x);
            var sweep = new HushSweep(HushPlace.Built(), HushPlace.Hall, 30, true, false);
            Assert.IsFalse(slam.Warned.Concat(sweep.Warned).Any(strip => strip.Meets(new Body(x, 11.4f, 0.2f, 0.8f))));
        }
    }
}
