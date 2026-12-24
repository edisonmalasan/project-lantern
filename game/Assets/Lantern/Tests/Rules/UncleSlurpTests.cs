using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.HushPlace;

namespace Lantern.Tests.Rules
{
    /// <summary>Being swallowed by Great-Uncle Gulp: docs/sandbox/boss-fights.md, sections 5 and 7.</summary>
    public sealed class UncleSlurpTests
    {
        // Between the walls lie the columns 11 to 56, and one stands at 20.
        private static readonly UncleGreen Green = new UncleGreen(new Area(10, 20, 48, 18), 19);

        // As the smallest hill he reaches from 26 to 34, and breathes in from the right.
        private static readonly UncleSlurp Slurp = new UncleSlurp(Green, 8, 6, 30, right: true);

        private const float Breathing = 2;

        private UncleBelly belly;

        [SetUp]
        public void HeSlurpsAtAHundred() => belly = new UncleBelly(Slurp, 100);

        private static (BossPlayer, int) At(int id, float x, int health = 100, bool isDown = false) =>
            (new BossPlayer(id, Standing(x, 20), isDown), health);

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string text = Sheets.Read("docs/sandbox/boss-fights.md");
            string[] row = Sheets.Table(text, "## 7. His numbers").Single(one => one[1] == "Slurp, below half");
            string Say(FormattableString words) => FormattableString.Invariant(words);
            Assert.AreEqual(Uncle.SlurpWarning, float.Parse(row[2], CultureInfo.InvariantCulture));
            Assert.AreEqual(Uncle.SlurpDamage, int.Parse(row[3]));
            Assert.AreEqual(Say($"Draws in from {Uncle.SlurpFar} in front at {Uncle.SlurpSpeed} a second, for {Uncle.SlurpTakes} s. Caught within {Uncle.SlurpCatches} of him"), row[4]);
            Assert.AreEqual(Say($"{Uncle.SlurpOpen:0.0}; {Uncle.SlurpOpenPulled:0.0} if somebody is pulled out"), row[5]);
            StringAssert.Contains($"loses {Uncle.SlurpDamage} health once, and sits in the cow's air bubble, {Uncle.Inside} s long", text);
            StringAssert.Contains($"never somebody with less than {Uncle.SlurpDamage + 1} health", text);
            StringAssert.Contains($"spits you out, {Uncle.SpitsHigh} high", text);
            StringAssert.Contains("**From inside every blow counts double.**", text);
            StringAssert.Contains(Say($"**The bubble** is {Uncle.BubbleWide} wide and {Uncle.BubbleHigh} high and stands on the grass."), text);
            StringAssert.Contains(Say($"from the middle of his box to {Uncle.SlurpCatches} beyond his edge"), text);
            StringAssert.Contains(Say($"**What draws:** {Uncle.SlurpFar} columns in front of his edge, as high as his box, from the grass up."), text);
            StringAssert.Contains(Say($"**Climbing out of a hole** takes {Uncle.Climbs} s."), text);
            Assert.AreEqual(2, Uncle.BlowFromInside);
        }

        // ---- The breath

        [TestCase(1.19f, false)]
        [TestCase(1.21f, true)]
        [TestCase(2.69f, true)]
        [TestCase(2.71f, false)]
        public void HeBreathesAfterTheWarning(float time, bool breathes)
        {
            Assert.AreEqual(breathes ? -3 : 0, Slurp.Draws(time, Standing(40, 20), false));
            Assert.AreEqual(breathes ? 1 : (int?)null, belly.Swallows(100 + time, new[] { At(1, 34) }));
        }

        // A player is 0.6 wide here. Somebody may stand in him, and behind his middle nothing draws.
        [TestCase(29.5f, false, false)]
        [TestCase(30, true, true)]
        [TestCase(35.7f, true, true)]
        [TestCase(35.9f, true, false)]
        [TestCase(44.2f, true, false)]
        [TestCase(44.4f, false, false)]
        public void WhoStandsInFrontOfHimIsDrawnAndFromNearSwallowed(float x, bool isDrawn, bool goesIn)
        {
            foreach (bool right in new[] { true, false })
            {
                var slurp = new UncleSlurp(Green, 8, 6, 30, right);
                float at = right ? x : 60 - x;
                Assert.AreEqual(!isDrawn ? 0 : right ? -3 : 3, slurp.Draws(Breathing, Standing(at, 20), false));
                Assert.AreEqual(goesIn ? 1 : (int?)null, new UncleBelly(slurp, 100).Swallows(100 + Breathing, new[] { At(1, at) }));
            }
        }

        [Test]
        public void InAHoleAndAboveHisBoxNothingDraws()
        {
            Assert.AreEqual((0f, -3f, 0f), (Slurp.Draws(Breathing, Standing(40, 19), false), Slurp.Draws(Breathing, Standing(40, 25.9f), false), Slurp.Draws(Breathing, Standing(40, 26.1f), false)));
        }

        [Test]
        public void WhoHangsByTheirThreadIsNotDrawnButGoesInFromHisMouth()
        {
            Assert.AreEqual(0, Slurp.Draws(Breathing, Standing(40, 22), hangs: true));
            Assert.AreEqual(1, belly.Swallows(100 + Breathing, new[] { (new BossPlayer(1, Standing(35, 23)), 100) }));
        }

        [Test]
        public void HeWarnsOfHisMouthAndHurtsNobodyByItself()
        {
            DangerStrip mouth = Slurp.Warned.Single();
            Assert.AreEqual((30f, 35.5f, 20f, 26f), (mouth.Left, mouth.Right, mouth.BottomLeft, mouth.TopRight));
            for (float time = 0; time < Slurp.Length; time += 1 / 60f)
                Assert.IsEmpty(Slurp.Hurting(time));
            Assert.AreEqual(3.7f, Slurp.Length, 1e-5f);
        }

        [Test]
        public void AGardenWallEndsHisBreath()
        {
            var right = new UncleSlurp(Green, 8, 6, 52, right: true);
            Assert.AreEqual((57f, 57f), (right.Air.Right, right.Warned.Single().Right));
            var left = new UncleSlurp(Green, 8, 6, 16, right: false);
            Assert.AreEqual((11f, 11f), (left.Air.Left, left.Warned.Single().Left));
        }

        [Test]
        public void TheBubbleStandsInEveryHill()
        {
            foreach ((int wide, int high) in Uncle.Hill)
            {
                Body bubble = new UncleSlurp(Green, wide, high, 30, true).Bubble;
                Assert.AreEqual((30f, 20f), (bubble.X, bubble.Y - bubble.Height / 2));
                Assert.IsTrue(bubble.Width <= wide && bubble.Height <= high);
            }
        }

        [TestCase(20, 40.5f)]
        [TestCase(48, 27.5f)]
        [TestCase(34, 47.5f)]
        public void HeSpitsOverTheLongerSideOfTheGreen(float x, float to)
        {
            foreach (bool right in new[] { true, false })
                Assert.AreEqual(to, new UncleSlurp(Green, 8, 6, x, right).SpitsTo);
        }

        // ---- Inside

        [Test]
        public void OnlyWhoStandsAndCanBearItGoesIn()
        {
            Assert.IsNull(belly.Swallows(102, new[] { At(1, 34, isDown: true), At(2, 34, health: 26), At(3, 40) }));
            Assert.AreEqual(2, belly.Swallows(102, new[] { At(1, 34, isDown: true), At(2, 34, health: 27) }));
        }

        [Test]
        public void OfTwoAtOnceTheNearerOneGoesInAndNobodyAfterThem()
        {
            Assert.AreEqual(2, belly.Swallows(102, new[] { At(1, 35), At(2, 34), At(3, 34.5f) }));
            Assert.IsNull(belly.Swallows(102.1, new[] { At(1, 34) }));
            belly.IsOut(102.2, 2);
            Assert.IsNull(belly.Swallows(102.3, new[] { At(1, 34), At(2, 34) }), "Not again in the same breath.");
        }

        [Test]
        public void AfterThreeSecondsHeSpitsAndIsDoneASecondLater()
        {
            Assert.IsFalse(belly.Spits(102));
            belly.Swallows(102, new[] { At(1, 34) });
            Assert.AreEqual((false, true), (belly.Spits(104.9), belly.Spits(105)));
            Assert.IsFalse(belly.IsOver(110), "Somebody is in him still.");
            belly.IsOut(105, null);
            Assert.IsFalse(belly.Spits(106));
            Assert.AreEqual((false, true), (belly.IsOver(105.9), belly.IsOver(106)));
        }

        [TestCase(2, 2)]
        [TestCase(1, 1)]
        [TestCase(null, 1)]
        public void AfterAFriendsPullHeIsOpenForLonger(int? by, int open)
        {
            belly.Swallows(102, new[] { At(1, 34) });
            belly.IsOut(103, by);
            Assert.AreEqual((false, true), (belly.IsOver(102.9 + open), belly.IsOver(103 + open)));
            belly.IsOut(103.5, 2);
            Assert.IsTrue(belly.IsOver(103 + open), "It is said once.");
        }

        [Test]
        public void WithNobodyInHimHeIsDoneAfterHisBreath()
        {
            belly.IsOut(101, 2);
            Assert.AreEqual((false, true), (belly.IsOver(103.65), belly.IsOver(103.75)));
        }
    }
}
