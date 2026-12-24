using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The expected numbers come from the published examples of SplitMix64 and FNV-1a, not from our code.</summary>
    public sealed class ChanceTests
    {
        [TestCase(0ul, new[] { 0xE220A8397B1DCDAFul, 0x6E789E6AA1B965F4ul, 0x06C45D188009454Ful })]
        [TestCase(1234567ul, new[] { 6457827717110365317ul, 3203168211198807973ul, 9817491932198370423ul })]
        public void TheNumbersAreThoseOfSplitMix64(ulong seed, ulong[] expected)
        {
            var chance = new Chance(seed);

            Assert.AreEqual(expected, new[] { chance.Next(), chance.Next(), chance.Next() });
        }

        // The start is seed XOR (attempt x 0x100000001B3) XOR (step x 0x9E3779B97F4A7C15). SplitMix64 adds that last
        // number before each answer, so step 1 of seed 0 begins with the second number of seed 0.
        [Test]
        public void EachStepAndAttemptStartsWhereTheSheetSays()
        {
            Assert.AreEqual(0x6E789E6AA1B965F4ul, new Chance(0, 0, 1).Next());
            Assert.AreEqual(new Chance(5 ^ 0x100000001B3ul).Next(), new Chance(5, 1, 0).Next());
            Assert.AreEqual(new Chance(5 ^ 0x20000000366ul ^ 0x3C6EF372FE94F82Aul).Next(), new Chance(5, 2, 2).Next());
        }

        [Test]
        public void NoTwoStepsOrAttemptsShareTheirNumbers()
        {
            var first = from attempt in Enumerable.Range(0, 20) from step in Enumerable.Range(1, 30) select new Chance(42, attempt, step).Next();

            Assert.AreEqual(600, first.Distinct().Count());
        }

        [Test]
        public void ARangeGivesBothItsEndsAndNothingOutside()
        {
            var chance = new Chance(1);
            int[] drawn = Enumerable.Range(0, 1000).Select(_ => chance.Range(-2, 3)).ToArray();

            Assert.AreEqual(new[] { -2, -1, 0, 1, 2, 3 }, drawn.Distinct().OrderBy(value => value).ToArray());
            Assert.AreEqual(7, chance.Range(7, 7));
            Assert.Throws<ArgumentOutOfRangeException>(() => chance.Range(3, 2));
        }

        [Test]
        public void ARangeIsTheRestOfADivisionAsTheSheetSays()
        {
            // The first number of seed 0 is 16294208416658607535, which leaves 5 when divided by 10.
            Assert.AreEqual(105, new Chance(0).Range(100, 109));
        }

        [Test]
        public void OneInFourIsAboutAQuarter()
        {
            var chance = new Chance(9);

            Assert.That(Enumerable.Range(0, 10000).Count(_ => chance.OneIn(4)), Is.InRange(2300, 2700));
        }

        [TestCase("12", 12ul)]
        [TestCase("007", 7ul)]
        [TestCase("18446744073709551615", 18446744073709551615ul)]
        [TestCase("a", 0xAF63DC4C8601EC8Cul)]
        [TestCase("foobar", 0x85944171F73967E8ul)]
        public void TextBecomesANumber(string text, ulong expected) => Assert.AreEqual(expected, Seed.FromText(text));

        [Test]
        public void OnlyPlainDigitsAreANumber()
        {
            // Too large by one, a sign, a space inside, and the digit three as it is written in Arabic: all are text.
            foreach (string text in new[] { "18446744073709551616", "-1", "+1", "1 2", "1,000", "\u0663" })
            {
                Assert.IsNotNull(Seed.FromText(text), text);
                Assert.Greater(Seed.FromText(text).Value, 1000ul, text);
            }
            Assert.AreNotEqual(Seed.FromText("Lantern"), Seed.FromText("lantern"));
            Assert.AreNotEqual(Seed.FromText("\u00FC"), Seed.FromText("\u00F6"), "Letters outside English count too.");
        }

        [Test]
        public void SpacesAtTheEndsDoNotCount()
        {
            Assert.AreEqual(12ul, Seed.FromText("  12 "));
            Assert.AreEqual(Seed.FromText("Lantern"), Seed.FromText(" Lantern  "));
            Assert.AreNotEqual(Seed.FromText("two words"), Seed.FromText("twowords"));
            Assert.IsNull(Seed.FromText("   "));
        }

        [Test]
        public void NoTextIsNoSeed()
        {
            Assert.IsNull(Seed.FromText(""));
            Assert.IsNull(Seed.FromText(null));
        }
    }
}
