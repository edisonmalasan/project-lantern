using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The hand, with the Stray Hand: docs/sandbox/first-weapons.md, sections 2 and 3.</summary>
    public sealed class HandTests
    {
        // Start, hit and rest of the Stray Hand together.
        private const double Use = 0.33, Began = 10;

        private readonly List<HandEvent> heard = new List<HandEvent>();
        private Hand hand;

        [SetUp]
        public void AStrayHand()
        {
            heard.Clear();
            hand = new Hand(Weapon.StrayHand);
        }

        private void Press(double at) => heard.AddRange(hand.Press(at));
        private void Release(double at) => heard.AddRange(hand.Release(at));
        private void Advance(double now) => heard.AddRange(hand.Advance(now));

        // A press and at once the finger off again, so that nothing is held.
        private void Tap(double at)
        {
            Press(at);
            Release(at);
        }

        private int[] Swings() => heard.Where(one => one.Kind == HandEventKind.Blow).Select(one => one.Strength).ToArray();

        private string Said() => string.Join(", ", heard.Select(one => $"{one.Kind} {one.Use}/{one.Strength} {one.At - Began:0.00}"));

        [Test]
        public void TheStrayHandsNumbersAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/first-weapons.md");
            string[] row = Sheets.Table(sheet, "| Order | Weapon |").Single(one => one[1] == "Stray Hand");
            string own = sheet.Substring(sheet.IndexOf("## 3. Stray Hand", StringComparison.Ordinal));
            own = own.Substring(0, own.IndexOf("## 4.", StringComparison.Ordinal));
            double Number(string text) => double.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
            double[] Found(string pattern) => Regex.Match(own, pattern).Groups.Cast<Group>().Skip(1).Select(group => Number(group.Value)).ToArray();
            Weapon weapon = Weapon.StrayHand;

            Assert.AreEqual((ItemKind.StrayHand, HandStyle.Swing), (weapon.Kind, weapon.Style));
            Assert.AreEqual((Number(row[3]), Number(row[4]), Number(row[5])), (weapon.Start, weapon.Hit, weapon.Rest));
            Assert.AreEqual(3, weapon.Strengths);
            foreach (int strength in new[] { 1, 2 })
                Assert.AreEqual(((int)Number(row[7]), (float)Number(row[8])), (weapon.Of(strength).Damage, weapon.Of(strength).Reach));
            Assert.AreEqual(((int)Number(row[7]), (float)Found("Reaches ([0-9.]+) instead")[0]), (weapon.Of(3).Damage, weapon.Of(3).Reach));
            Assert.Throws<ArgumentOutOfRangeException>(() => weapon.Of(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => weapon.Of(4));
            CollectionAssert.AreEqual(Found("between ([0-9.]+) s before and ([0-9.]+) s after"), new[] { Hand.BeatEarly, Hand.BeatLate });
            CollectionAssert.AreEqual(Found("step ([0-9.]+) Block forward behind it in ([0-9.]+) s").Select(one => (float)one),
                new[] { Stride.Length, Stride.Seconds });
            Assert.AreEqual(0.1f, Stride.BeforeAnEdge);
            Assert.AreEqual((0.15, 0.20), (Hand.Remember, Hand.BrokenRest));
        }

        [Test]
        public void APressActsAtOnceThenItRests()
        {
            Press(Began);
            Assert.AreEqual("Started 1/1 0.00, Blow 1/1 0.00", Said());

            Release(Began + 0.01);
            Advance(Began + 1);

            Assert.AreEqual("Started 1/1 0.00, Blow 1/1 0.00, Over 1/1 0.10, Ready 1/1 0.33", Said());
        }

        [Test]
        public void APressUpTo015EarlyIsRemembered()
        {
            Tap(Began);
            Tap(Began + Use - 0.15);
            Advance(Began + 0.32);
            Assert.AreEqual(1, Swings().Length);

            Advance(Began + 0.34);

            Assert.AreEqual(2, Swings().Length);
            Assert.AreEqual(Began + Use, heard.Last(one => one.Kind == HandEventKind.Started).At, 1e-9);
        }

        [Test]
        public void AnEarlierPressIsForgotten()
        {
            Tap(Began);
            Tap(Began + Use - 0.17);

            Advance(Began + 2);

            Assert.AreEqual(1, Swings().Length);
        }

        // Early or late, measured from the end of the rest before each of the next swings.
        private int[] Beating(params double[] offs)
        {
            double at = Began;
            Tap(at);
            double ends = at + Use;
            foreach (double off in offs)
            {
                double press = ends + off;
                Tap(press);
                ends = Math.Max(press, ends) + Use;
            }
            Advance(ends + 1);
            return Swings();
        }

        [TestCase(-0.09, 0.11)]
        [TestCase(0.11, -0.09)]
        [TestCase(-0.10, 0.12)]
        [TestCase(0.0, 0.0)]
        public void TwoSwingsOnTheBeatMakeTheThird(double second, double third) =>
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, Beating(second, third));

        [TestCase(-0.13, 0.0, 1, 2)]
        [TestCase(0.0, -0.13, 2, 1)]
        [TestCase(0.13, 0.0, 1, 2)]
        [TestCase(0.0, 0.13, 2, 1)]
        [TestCase(-0.11, -0.11, 1, 1)]
        public void APressOffTheBeatBeginsAgainAtOne(double second, double third, int asSecond, int asThird) =>
            CollectionAssert.AreEqual(new[] { 1, asSecond, asThird }, Beating(second, third));

        [Test]
        public void AfterTheThirdTheCountStartsAgain() =>
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 1, 2, 3 }, Beating(0, 0, 0, 0, 0));

        [Test]
        public void HoldingRepeatsButNeverMakesTheThird()
        {
            Press(Began);
            Advance(Began + 5);
            Release(Began + 5);
            Advance(Began + 7);

            CollectionAssert.AreEqual(Enumerable.Repeat(1, 16), Swings());
            CollectionAssert.AreEqual(Enumerable.Range(1, 16), heard.Where(one => one.Kind == HandEventKind.Started).Select(one => one.Use));
        }

        [Test]
        public void ASwingFromHoldingIsSwingOne()
        {
            Press(Began);
            Release(Began + 0.5);
            // The repeat began at 0.33 and ends at 0.66.
            Tap(Began + 2 * Use);
            Tap(Began + 3 * Use);
            Advance(Began + 3);

            CollectionAssert.AreEqual(new[] { 1, 1, 2, 3 }, Swings());
        }

        [Test]
        public void TheFirstPressAfterASwingBeganIsTheOneThatIsJudged()
        {
            Tap(Began);
            Tap(Began + Use - 0.20);
            // Well timed, and remembered, but too late to count.
            Tap(Began + Use - 0.05);
            Tap(Began + 2 * Use - 0.05);
            Advance(Began + 2);

            CollectionAssert.AreEqual(new[] { 1, 1, 2 }, Swings());
        }

        [Test]
        public void AnEarlyPressThatIsForgottenSpoilsTheBeatAsWell()
        {
            Tap(Began);
            Tap(Began + 0.05);
            Tap(Began + Use + 0.02);
            Advance(Began + 2);
            Tap(Began + Use + 0.02 + Use);
            Advance(Began + 3);

            CollectionAssert.AreEqual(new[] { 1, 1, 2 }, Swings());
        }

        [TestCase(5)]
        [TestCase(8)]
        [TestCase(10)]
        public void HammeringTheButtonNeverMakesTheThird(int aSecond)
        {
            for (int i = 0; i < 5 * aSecond; i++)
                Tap(Began + i / (double)aSecond);

            Assert.Greater(Swings().Length, 10);
            CollectionAssert.DoesNotContain(Swings(), 3);
        }

        [Test]
        public void OnePressALittleEarlyEachTimeMakesEveryThirdSwingTheThird() =>
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 1, 2, 3, 1, 2, 3 }, Beating(Enumerable.Repeat(-0.05, 8).ToArray()));

        [Test]
        public void AKnockbackForgetsThePressTheHoldAndTheBeat()
        {
            Tap(Began);
            Press(Began + Use);
            Press(Began + 2 * Use - 0.05);
            heard.AddRange(hand.Break(Began + 2 * Use - 0.04));
            Advance(Began + 2);
            CollectionAssert.AreEqual(new[] { 1, 2 }, Swings(), "Neither the remembered press nor the held button swings.");

            Tap(Began + 2);
            heard.AddRange(hand.Break(Began + 2.01));
            Tap(Began + 2 + Use);
            Advance(Began + 3);

            CollectionAssert.AreEqual(new[] { 1, 2, 1, 1 }, Swings());
        }

        // A slow weapon, for the start that the Stray Hand does not have.
        private static Weapon Slow => new Weapon(ItemKind.StrayHand, HandStyle.Swing, 0.3, 0.1, 0.4, new Power(1, 1f));

        [Test]
        public void ADashBreaksOffAStart()
        {
            hand = new Hand(Slow);
            Press(Began);
            heard.AddRange(hand.Dash(Began + 0.25));
            Release(Began + 0.26);
            Advance(Began + 2);

            Assert.AreEqual("Started 1/1 0.00, BrokenOff 1/1 0.25, Ready 1/1 0.45", Said());
        }

        [Test]
        public void AKnockbackBreaksOffAStartAsWell()
        {
            hand = new Hand(Slow);
            Press(Began);
            heard.AddRange(hand.Break(Began + 0.1));
            Advance(Began + 2);

            Assert.AreEqual("Started 1/1 0.00, BrokenOff 1/1 0.10, Ready 1/1 0.30", Said());
        }

        [Test]
        public void ADashDuringHitAndRestChangesNothing()
        {
            hand = new Hand(Slow);
            Tap(Began);
            Advance(Began + 0.35);
            heard.AddRange(hand.Dash(Began + 0.35));
            Advance(Began + 2);

            Assert.AreEqual("Started 1/1 0.00, Blow 1/1 0.30, Over 1/1 0.40, Ready 1/1 0.80", Said());
        }

        [Test]
        public void HowOftenTimeIsToldChangesNothing()
        {
            Press(Began);
            for (int step = 1; step <= 100; step++)
                Advance(Began + step * 0.02);
            string often = Said();
            AStrayHand();

            Press(Began);
            Advance(Began + 2);

            Assert.AreEqual(Said(), often);
        }

        [Test]
        public void HandsCanShareTheirUseNumbers()
        {
            int number = 40;
            var first = new Hand(Weapon.StrayHand, () => ++number);
            var second = new Hand(Weapon.StrayHand, () => ++number);

            Assert.AreEqual(41, first.Press(Began)[0].Use);
            Assert.AreEqual(42, second.Press(Began)[0].Use);
        }

        [Test]
        public void AWeaponThatTakesNoTimeIsRefused()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Weapon(ItemKind.StrayHand, HandStyle.Swing, 0, 0, 0, new Power(1, 1f)));
            Assert.Throws<ArgumentException>(() => new Weapon(ItemKind.StrayHand, HandStyle.Swing, 0, 0.1, 0.1));
        }
    }
}
