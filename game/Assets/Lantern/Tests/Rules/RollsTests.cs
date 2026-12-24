using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Luck: docs/sandbox/gear-and-growing.md, section 1.</summary>
    public sealed class RollsTests
    {
        /// <summary>Rolls that draw these numbers, and what each draw was asked for.</summary>
        private static Rolls Drawing(List<int> asked, params int[] numbers)
        {
            var left = new Queue<int>(numbers);
            return new Rolls(below =>
            {
                asked.Add(below);
                return left.Dequeue();
            });
        }

        [TestCase(1, 10, 0, 100, 1000)]
        [TestCase(1, 10, 50, 150, 1000)]
        [TestCase(1, 25, -20, 80, 2500)]
        [TestCase(2, 3, 50, 300, 300)]
        public void LuckMakesAChanceLargerByHundredthsOfItself(int a, int b, int luck, int winning, int of)
        {
            var asked = new List<int>();

            Assert.IsTrue(Drawing(asked, winning - 1).Happens(a, b, luck), "The last winning number.");
            if (winning < of)
                Assert.IsFalse(Drawing(asked, winning).Happens(a, b, luck), "The first losing number.");

            Assert.IsTrue(asked.All(below => below == of));
        }

        [Test]
        public void ASureThingStaysSureWithoutADraw()
        {
            Assert.IsTrue(Drawing(new List<int>()).Happens(1, 1, -20));
            Assert.IsTrue(Drawing(new List<int>()).Happens(3, 2, -20));
        }

        [TestCase(new int[0], 0)]
        [TestCase(new[] { 5, 10, -15, 7 }, 7)]
        [TestCase(new[] { 30, 30, 20, 15 }, 50)]
        [TestCase(new[] { -15, -10, -10 }, -20)]
        public void LuckIsTheSumOfItsSourcesWithinItsLimits(int[] sources, int luck)
        {
            Assert.AreEqual(luck, Rolls.Luck(sources));
        }

        [Test]
        public void LuckPastTheLimitsCountsAsTheLimit()
        {
            Assert.IsFalse(Drawing(new List<int>(), 150).Happens(1, 10, 95));
            Assert.IsTrue(Drawing(new List<int>(), 79).Happens(1, 10, -90));
            Assert.AreEqual(1, Drawing(new List<int>(), 0, 5000).HowMany(1, 3, 95), "50 in 100, not 95.");
            Assert.AreEqual(3, Drawing(new List<int>(), 2, 2000).HowMany(1, 3, -90), "20 in 100, not 90.");
            Assert.AreEqual(50, Rolls.Luck(int.MaxValue, int.MaxValue));
            Assert.AreEqual(-20, Rolls.Luck(int.MinValue, int.MinValue));
        }

        [TestCase(1, 25, 48, false)]
        [TestCase(1, 25, 49, true)]
        [TestCase(2, 25, 23, false)]
        [TestCase(2, 25, 24, true)]
        public void AtTwiceTheOddsItIsCertainWhateverTheLuck(int a, int b, int misses, bool certain)
        {
            var asked = new List<int>();

            Assert.AreEqual(certain, Drawing(asked, 100 * b - 1).Happens(a, b, -20, misses));

            Assert.AreEqual(certain ? 0 : 1, asked.Count);
        }

        [Test]
        public void HowManyIsDrawnOnceWithoutLuck()
        {
            var asked = new List<int>();
            Assert.AreEqual(1, Drawing(asked, 0).HowMany(1, 3, 0));
            Assert.AreEqual(3, Drawing(asked, 2).HowMany(1, 3, 0));
            CollectionAssert.AreEqual(new[] { 3, 3 }, asked);
            Assert.AreEqual(4, Drawing(asked).HowMany(4, 4, 50), "Nothing to draw.");
            Assert.AreEqual(int.MaxValue, Drawing(asked, int.MaxValue - 1).HowMany(1, int.MaxValue, 0), "The widest there is.");

        }

        [Test]
        public void GoodLuckSometimesDrawsTwiceAndKeepsTheHigherAndBadLuckTheLower()
        {
            // First how many, then whether Luck helps (30 in 100: below 3000 of 10000), then again how many.
            Assert.AreEqual(3, Drawing(new List<int>(), 0, 2999, 2).HowMany(1, 3, 30));
            Assert.AreEqual(3, Drawing(new List<int>(), 2, 2999, 0).HowMany(1, 3, 30));
            Assert.AreEqual(1, Drawing(new List<int>(), 0, 3000).HowMany(1, 3, 30));
            Assert.AreEqual(1, Drawing(new List<int>(), 2, 1999, 0).HowMany(1, 3, -20));
            Assert.AreEqual(1, Drawing(new List<int>(), 0, 1999, 2).HowMany(1, 3, -20));
            Assert.AreEqual(3, Drawing(new List<int>(), 2, 2000).HowMany(1, 3, -20));
        }

        [Test]
        public void AMistakeInATableIsRefusedAtOnce()
        {
            var rolls = new Rolls(below => 0);
            Assert.Throws<ArgumentOutOfRangeException>(() => rolls.Happens(1, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => rolls.Happens(-1, 5, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => rolls.HowMany(3, 2, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => rolls.Happens(1, 5, 0, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => rolls.HowMany(0, int.MaxValue, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => rolls.HowMany(int.MinValue, int.MaxValue, 0));
            Assert.Throws<ArgumentNullException>(() => new Rolls(null));
        }

        [Test]
        public void WhatHasNoChanceNeverHappensAndIsNotDrawn()
        {
            Assert.IsFalse(Drawing(new List<int>()).Happens(0, 5, 50));
            Assert.IsFalse(Drawing(new List<int>()).Happens(0, 5, 50, 1000));
        }

        [Test]
        public void ManyMissesDoNotOverflow()
        {
            Assert.IsTrue(Drawing(new List<int>()).Happens(1, 25, 0, int.MaxValue));
            Assert.IsTrue(Drawing(new List<int>()).Happens(1000, 20_000_000, 0, 3_000_000));
        }

        [Test]
        public void RareThingsDoNotOverflow()
        {
            var asked = new List<int>();
            Assert.Throws<ArgumentOutOfRangeException>(() => Drawing(asked, 0).Happens(1, 30_000_000, 0));
            Assert.IsTrue(Drawing(asked, 2_099_999_999).Happens(20_000_000, 21_000_000, 50));
        }

        [Test]
        public void ARealSourceGivesTheRightChance()
        {
            var random = new Random(7);
            var rolls = new Rolls(random.Next);

            int won = Enumerable.Range(0, 100_000).Count(_ => rolls.Happens(1, 10, 50));

            Assert.AreEqual(15_000, won, 500);
        }
    }
}
