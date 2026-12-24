using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Open, and the three knocks that open: docs/sandbox/first-weapons.md, section 10.</summary>
    public sealed class OpenDoorsTests
    {
        private const int Mob = 7, Other = 8;

        private OpenDoors doors;

        [SetUp]
        public void AllShut() => doors = new OpenDoors();

        private bool Knock(double at, int target = Mob, bool boss = false) => doors.Knock(target, boss, at, at);

        private bool Three(double from, int target = Mob, bool boss = false) =>
            Knock(from, target, boss) | Knock(from + 0.24, target, boss) | Knock(from + 0.48, target, boss);

        [Test]
        public void TheThirdKnockOpensFor3Seconds()
        {
            Assert.IsFalse(Knock(100));
            Assert.IsFalse(Knock(100.5));
            Assert.IsFalse(doors.IsOpen(Mob, 100.5));

            Assert.IsTrue(Knock(101));

            Assert.IsTrue(doors.IsOpen(Mob, 103.99));
            Assert.IsFalse(doors.IsOpen(Mob, 104));
            Assert.IsFalse(doors.IsOpen(Other, 101));
        }

        [Test]
        public void EachKnockWithin1SecondOfTheLast()
        {
            Knock(100);
            Knock(101.1);
            Assert.IsFalse(Knock(101.5));

            // The two that are near each other still count.
            Assert.IsTrue(Knock(102.4));
        }

        [Test]
        public void EachTargetHasItsOwnCount()
        {
            Knock(100);
            Knock(100.1);

            Assert.IsFalse(Knock(100.2, Other));
            Assert.IsTrue(Knock(100.3));
        }

        [Test]
        public void KnocksGoByWhenTheSwingBeganNotByWhenTheNewsCame()
        {
            Assert.IsFalse(doors.Knock(Mob, false, 100, 100));
            Assert.IsFalse(doors.Knock(Mob, false, 101.6, 101.6));
            // Late news of a swing between the two.
            Assert.IsTrue(doors.Knock(Mob, false, 100.8, 101.7));

            Assert.IsTrue(doors.IsOpen(Mob, 104.69), "Open from when the Host counted it.");
            Assert.IsFalse(doors.IsOpen(Mob, 104.71));
        }

        [Test]
        public void For5SecondsAfterItOpenedKnocksCountForNothing()
        {
            Three(100);

            Assert.IsFalse(Knock(104) | Knock(104.5) | Knock(105.4));

            // Counting begins at one: the knocks before 105.48 are forgotten.
            Assert.IsFalse(Knock(105.5));
            Assert.IsFalse(Knock(105.8));
            Assert.IsTrue(Knock(106));
        }

        [Test]
        public void ABossIsOpenFor1AndAHalfSecondsAndNotAgainFor5()
        {
            Three(100, boss: true);

            Assert.IsTrue(doors.IsOpen(Mob, 101.97));
            Assert.IsFalse(doors.IsOpen(Mob, 101.99));
            Assert.IsFalse(Three(103, boss: true));
            Assert.IsTrue(Three(106, boss: true));
        }

        [Test]
        public void SomethingElseOpensWithoutKnocksUnderTheSameLimit()
        {
            Assert.IsTrue(doors.TryOpen(Mob, false, 100));
            Assert.IsTrue(doors.IsOpen(Mob, 102.9));
            Assert.IsFalse(doors.TryOpen(Mob, false, 104.9));
            Assert.IsFalse(Three(103));
            // A refusal begins the 5 s not anew.
            Assert.IsTrue(doors.TryOpen(Mob, true, 105));
            Assert.IsFalse(doors.IsOpen(Mob, 106.6));
        }

        [TestCase(9, 11)]
        [TestCase(10, 13)]
        [TestCase(35, 44)]
        [TestCase(38, 48)]
        [TestCase(26, 33)]
        public void AnOpenTargetTakesAQuarterMoreHalvesRoundedUp(int damage, int raised)
        {
            Assert.AreEqual(damage, doors.Raised(Mob, damage, 100));
            doors.TryOpen(Mob, false, 100);

            Assert.AreEqual(raised, doors.Raised(Mob, damage, 101));
            Assert.AreEqual(damage, doors.Raised(Other, damage, 101));
        }

        [Test]
        public void WhatIsGoneIsForgottenAllOfIt()
        {
            Three(100);
            Knock(100, Other);
            Knock(100.5, Other);

            doors.Gone(Mob);

            Assert.IsFalse(doors.IsOpen(Mob, 101));
            Assert.IsTrue(Three(101), "Not 5 s: it is another fight.");
            Assert.IsTrue(Knock(101.2, Other), "The others are not forgotten.");

            doors.Clear();
            Assert.IsFalse(doors.IsOpen(Mob, 102));
            Assert.IsFalse(Knock(102, Other));
        }
    }
}
