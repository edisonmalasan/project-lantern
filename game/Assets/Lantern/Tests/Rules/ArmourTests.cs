using System;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class ArmourTests
    {
        // The second is the example of the Gear screen (screens-two.md).
        [TestCase(26, 0, 26)]
        [TestCase(34, 42, 24)]
        [TestCase(20, 10, 18)]
        [TestCase(26, 10, 24)]
        [TestCase(100, 100, 50)]
        [TestCase(25, 100, 13, Description = "a half is rounded up")]
        public void AHitIsDividedByWhatIsWorn(int hit, int armour, int left)
        {
            Assert.AreEqual(left, Armour.Leaves(hit, armour, 100, false));
            Assert.AreEqual(left, Armour.Leaves(hit, armour, 100, true));
        }

        [TestCase(100, false, 5)]
        [TestCase(100, true, 10)]
        [TestCase(120, false, 6)]
        [TestCase(120, true, 12)]
        [TestCase(110, false, 6, Description = "at least a twentieth, so 5.5 is 6")]
        [TestCase(101, true, 11)]
        public void AHitAlwaysCostsAPartOfFullHealth(int fullHealth, bool isBoss, int least)
        {
            Assert.AreEqual(least, Armour.Leaves(20, 1000, fullHealth, isBoss));
            Assert.AreEqual(least, Armour.Leaves(20, int.MaxValue, fullHealth, isBoss));
        }

        [Test]
        public void ArmourNeverMakesAHitWorse()
        {
            Assert.AreEqual(3, Armour.Leaves(3, 0, 100, false));
            Assert.AreEqual(3, Armour.Leaves(3, 50, 100, false));
            Assert.AreEqual(8, Armour.Leaves(8, 50, 100, true));
            Assert.AreEqual(0, Armour.Leaves(0, 10, 100, true), "what does not hurt still does not");
            Assert.AreEqual(0, Armour.Leaves(-5, 10, 100, true));
        }

        [Test]
        public void MoreArmourNeverHelpsLess([Values] bool isBoss)
        {
            for (int hit = 1; hit <= 120; hit++)
                for (int armour = 1; armour <= 120; armour++)
                {
                    int left = Armour.Leaves(hit, armour, 100, isBoss);
                    Assert.LessOrEqual(left, Armour.Leaves(hit, armour - 1, 100, isBoss));
                    Assert.Greater(left, 0);
                }
        }

        [Test]
        public void ALargeHitDoesNotOverflow()
        {
            Assert.AreEqual(int.MaxValue, Armour.Leaves(int.MaxValue, 0, 100, false));
            Assert.AreEqual(1073741824, Armour.Leaves(int.MaxValue, 100, 100, false));
        }

        [Test]
        public void NobodyWearsLessThanNothingOrHasNoHealth()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Armour.Leaves(20, -1, 100, false));
            Assert.Throws<ArgumentOutOfRangeException>(() => Armour.Leaves(20, 10, 0, false));
        }
    }
}
