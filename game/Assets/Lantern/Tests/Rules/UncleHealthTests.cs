using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>His health, and how the village is pulled out of him: docs/sandbox/boss-fights.md, section 3, "Pulling, exactly".</summary>
    public sealed class UncleHealthTests
    {
        private const float Step = 0.05f;
        private static readonly BossPlayer Ann = At(1, 30), Ben = At(2, 50), BenDown = At(2, 50, isDown: true);
        private static readonly BossPlayer[] Alone = { Ann, BenDown }, Both = { Ann, Ben };
        private static readonly Dictionary<int, float> One = new Dictionary<int, float> { [0] = 40 }, Three = new Dictionary<int, float> { [0] = 60, [1] = 44, [2] = 20 };

        private UncleHealth uncle;

        [SetUp]
        public void HeIsWhole() => uncle = new UncleHealth(1);

        private static BossPlayer At(int id, float x, bool isDown = false) => new BossPlayer(id, HushPlace.Standing(x, 20), isDown);

        // Plays until there is news, or so long. How long it took, and the news.
        private (float After, UncleNews News) Play(float seconds, int threads = 0, BossPlayer[] players = null, UncleShape shape = UncleShape.Hill,
            Dictionary<int, float> bodies = null)
        {
            int steps = (int)Math.Round(seconds / Step);
            for (int i = 1; i <= steps; i++)
            {
                UncleNews news = uncle.Passes(Step, shape, threads, bodies ?? One, players ?? Both);
                if (news != UncleNews.None)
                    return ((float)Math.Round(i * Step, 2), news);
            }
            return (seconds, UncleNews.None);
        }

        private void HurtTo(int health) => uncle.Hurt(0, uncle.Health - health, false);

        // The cart bulges out of him.
        private void ToTheCart()
        {
            HurtTo(787);
            Play(Step);
            Assert.AreEqual(UncleThing.HayCart, uncle.Bulge);
        }

        // ---- The sheet

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string text = Sheets.Read("docs/sandbox/boss-fights.md");
            string Say(FormattableString words) => FormattableString.Invariant(words);
            StringAssert.Contains(Say($"one thread {Uncle.Pull}, two or more {Uncle.PullByTwo}, alone {Uncle.PullAlone}. From a tower half of that: {Uncle.Pull / Uncle.TowerFaster}, {Uncle.PullByTwo / Uncle.TowerFaster} and {Uncle.PullAlone / Uncle.TowerFaster}."), text);
            StringAssert.Contains(Say($"**His {Uncle.Bulges} s stand still while a thread holds.**"), text);
            StringAssert.Contains(Say($"it bulges out {Uncle.BulgesNext} s after the earlier one came out. What he sucks in comes again itself after {Uncle.BulgesAgain} s"), text);
            StringAssert.Contains(Say($"**What he has back:** {Uncle.SucksBack} health with one player"), text);
            StringAssert.Contains(Say($"**The double blows for {Uncle.DoubleAlone} s** count on any part of him"), text);
            StringAssert.Contains("**Alone, five hits on the same bulge** bring it out too", text);
            Assert.AreEqual((5, 2), (Uncle.HitsOut, Uncle.HeldBlow));
            StringAssert.Contains("Whoever strikes the bulge while the thread is tight does double.", text);
            StringAssert.Contains("on his way he hops " + string.Join(", ", Uncle.HopSpeed.Select(speed => Say($"{speed}"))) + " a second", text);
            Assert.AreEqual(Uncle.Hill.Length, Uncle.HopSpeed.Length);
            Assert.AreEqual(Uncle.Hill.Length, Uncle.Things + 1);
        }

        [Test]
        public void TheNumbersOfTheThingsNeverChange() => Assert.AreEqual(new[] { "None=0", "HayCart=1", "Boat=2", "AppleTree=3" },
            Enum.GetValues(typeof(UncleThing)).Cast<UncleThing>().Select(thing => $"{thing}={(int)thing}").ToArray());

        // ---- When a thing bulges out

        [Test]
        public void AThingBulgesOutAtEachQuarter()
        {
            Assert.AreEqual((1050, 1050, 0), (uncle.Full, uncle.Health, uncle.ThingsOut));
            foreach ((int health, UncleThing thing) in new[] { (787, UncleThing.HayCart), (525, UncleThing.Boat), (262, UncleThing.AppleTree) })
            {
                HurtTo(health + 1);
                Play(1);
                Assert.AreEqual(UncleThing.None, uncle.Bulge, $"at {health + 1}");
                HurtTo(health);
                Play(Step);
                Assert.AreEqual(thing, uncle.Bulge, $"at {health}");
                Assert.AreEqual(UncleNews.CameOut, Play(2, threads: 1).News);
                Assert.AreEqual((thing, (int)thing, UncleThing.None, 0f), (uncle.LastOut, uncle.ThingsOut, uncle.Bulge, uncle.Pulled));
            }
            HurtTo(1);
            Play(20);
            Assert.AreEqual(UncleThing.None, uncle.Bulge, "Nothing more is in him.");
        }

        [Test]
        public void WithFriendsHisQuartersAreLarger()
        {
            uncle = new UncleHealth(2);
            HurtTo(1051);
            Play(1);
            Assert.AreEqual((1400, UncleThing.None), (uncle.Full, uncle.Bulge));
            HurtTo(1050);
            Play(Step);
            Assert.AreEqual(UncleThing.HayCart, uncle.Bulge);
        }

        [Test]
        public void TwoMarksInOneBlowComeOneAfterTheOther()
        {
            HurtTo(500);
            Play(Step);
            Assert.AreEqual(UncleThing.HayCart, uncle.Bulge);
            Play(2, threads: 1);
            Assert.AreEqual((1, UncleThing.None), (uncle.ThingsOut, uncle.Bulge));
            Play(2.9f);
            Assert.AreEqual(UncleThing.None, uncle.Bulge);
            Play(0.15f);
            Assert.AreEqual(UncleThing.Boat, uncle.Bulge, "3 s later.");
            uncle.Hurt(0, 10, isOnBulge: true);
            Assert.AreEqual(490, uncle.Health, "The thread of before holds nothing any more.");
        }

        [Test]
        public void HalfHisHealthIsAMarkToo()
        {
            HurtTo(526);
            Assert.IsFalse(uncle.IsBelowHalf);
            HurtTo(525);
            Assert.IsTrue(uncle.IsBelowHalf);
            Play(Step);
            Play(9);
            Assert.AreEqual(565, uncle.Health);
            Assert.IsTrue(uncle.IsBelowHalf, "A mark once reached counts.");
        }

        // ---- Pulling

        [TestCase(1, false, UncleShape.Hill, 1.5f)]
        [TestCase(2, false, UncleShape.Hill, 0.8f)]
        [TestCase(3, false, UncleShape.Ball, 0.8f)]
        [TestCase(1, true, UncleShape.Pancake, 3f)]
        [TestCase(1, false, UncleShape.Tower, 0.75f)]
        [TestCase(2, false, UncleShape.Tower, 0.4f)]
        [TestCase(1, true, UncleShape.Tower, 1.5f)]
        public void SoLongItTakes(int threads, bool isAlone, UncleShape shape, float takes)
        {
            ToTheCart();
            (float after, UncleNews news) = Play(5, threads, isAlone ? Alone : Both, shape);
            Assert.AreEqual(UncleNews.CameOut, news);
            Assert.AreEqual(takes, after, Step + 0.001f);
        }

        [Test]
        public void ASecondThreadHalfwayMakesTheRestFaster()
        {
            ToTheCart();
            Play(0.75f, threads: 1);
            Assert.AreEqual(0.5f, uncle.Pulled, 0.001f);
            Assert.AreEqual(0.4f, Play(5, threads: 2).After, Step + 0.001f);
        }

        [Test]
        public void AFriendFallsDuringAPull()
        {
            ToTheCart();
            Play(0.75f, threads: 1);
            Assert.AreEqual(1.5f, Play(5, threads: 1, players: Alone).After, Step + 0.001f);
        }

        [Test]
        public void OnceNoThreadHoldsItBeginsAnew()
        {
            ToTheCart();
            Play(1.4f, threads: 1);
            Play(Step);
            Assert.AreEqual(0, uncle.Pulled);
            Assert.AreEqual(1.5f, Play(5, threads: 1).After, Step + 0.001f);
        }

        [Test]
        public void AThreadOnNothingPullsNothing()
        {
            HurtTo(900);
            Assert.AreEqual(UncleNews.None, Play(5, threads: 2).News);
            Assert.AreEqual((0, 0f), (uncle.ThingsOut, uncle.Pulled));
        }

        // ---- He sucks it in again

        [Test]
        public void AfterEightSecondsHeSucksItInAndHasHealthBackOnce()
        {
            ToTheCart();
            Assert.AreEqual((8f, UncleNews.SuckedIn), Rounded(Play(9)));
            Assert.AreEqual((827, UncleThing.None), (uncle.Health, uncle.Bulge));
            Play(9.9f);
            Assert.AreEqual(UncleThing.None, uncle.Bulge);
            Play(0.15f);
            Assert.AreEqual(UncleThing.HayCart, uncle.Bulge, "The same comes again, though he is above the mark.");
            Assert.AreEqual((8f, UncleNews.SuckedIn), Rounded(Play(9)));
            Assert.AreEqual(827, uncle.Health);

            // For the next thing he has some back again.
            Play(10.1f);
            Play(2, threads: 1);
            HurtTo(500);
            Play(Step);
            Assert.AreEqual(UncleThing.Boat, uncle.Bulge);
            Play(9);
            Assert.AreEqual(540, uncle.Health);

            (float, UncleNews) Rounded((float After, UncleNews News) played) => ((float)Math.Round(played.After), played.News);
        }

        // Somebody alone reaches the mark and falls in the same moment, or falls while he is a wave.
        [Test]
        public void HeHasHisHealthBackThoughNobodyStands([Values] bool pours)
        {
            BossPlayer[] nobody = { At(1, 30, isDown: true), BenDown };
            HurtTo(787);
            if (pours)
            {
                Play(Step);
                uncle.Pours();
                Play(1, players: nobody);
                uncle.Stops();
            }
            Assert.AreEqual(UncleNews.SuckedIn, Play(9, players: nobody).News);
            Assert.AreEqual(827, uncle.Health);
        }

        [Test]
        public void HisEightSecondsStandStillWhileAThreadHolds()
        {
            ToTheCart();
            Play(7.5f);
            Assert.AreEqual(UncleNews.None, Play(1.4f, threads: 1).News);
            Assert.AreEqual(UncleNews.None, Play(0.4f).News);
            Assert.AreEqual(UncleNews.SuckedIn, Play(0.2f).News);
        }

        [Test]
        public void WhatHeHasBackGrowsWithHisHealth()
        {
            uncle = new UncleHealth(4);
            HurtTo(2100);
            Play(Step);
            Play(9);
            Assert.AreEqual(2100 + 106, uncle.Health);
        }

        // ---- Blows

        [Test]
        public void ABlowOnABulgeThatAThreadHoldsCountsDouble()
        {
            uncle.Hurt(0, 10, isOnBulge: true);
            Assert.AreEqual(1040, uncle.Health, "There is no bulge yet.");
            ToTheCart();
            uncle.Hurt(0, 10, isOnBulge: true);
            Assert.AreEqual(777, uncle.Health, "Nobody holds it.");
            Play(Step, threads: 1);
            uncle.Hurt(0, 10, isOnBulge: true);
            Assert.AreEqual(757, uncle.Health);
            uncle.Hurt(0, 10, isOnBulge: false);
            Assert.AreEqual(747, uncle.Health);
            Play(Step);
            uncle.Hurt(0, 10, isOnBulge: true);
            Assert.AreEqual(737, uncle.Health);
        }

        [Test]
        public void ABlowFromInsideHimCountsDoubleAndNeverMore()
        {
            uncle.Hurt(0, 10, isOnBulge: false, isFromInside: true);
            Assert.AreEqual(1030, uncle.Health);
            ToTheCart();
            Play(Step, threads: 1);
            uncle.Hurt(0, 10, isOnBulge: true, isFromInside: true);
            Assert.AreEqual(767, uncle.Health);
            // It comes out, and whoever is alone counts double anyway.
            Assert.AreEqual(UncleNews.CameOut, Play(4, threads: 1, players: Alone).News);
            uncle.Hurt(0, 10, isOnBulge: true, isFromInside: true);
            Assert.AreEqual(747, uncle.Health);
        }

        [Test]
        public void AloneEveryBlowCountsDoubleForTwoSecondsAfterwards()
        {
            ToTheCart();
            Assert.AreEqual(UncleNews.CameOut, Play(4, threads: 1, players: Alone).News);
            uncle.Hurt(0, 10, isOnBulge: false);
            Assert.AreEqual(767, uncle.Health);
            Play(1.9f, players: Alone);
            uncle.Hurt(0, 10, isOnBulge: false);
            Assert.AreEqual(747, uncle.Health);
            Play(0.15f, players: Alone);
            uncle.Hurt(0, 10, isOnBulge: false);
            Assert.AreEqual(737, uncle.Health);
        }

        [Test]
        public void ButNotWithAFriend()
        {
            ToTheCart();
            Assert.AreEqual(UncleNews.CameOut, Play(2, threads: 1).News);
            uncle.Hurt(0, 10, isOnBulge: false);
            Assert.AreEqual(777, uncle.Health);
        }

        [Test]
        public void AloneFiveHitsBringItOutToo()
        {
            ToTheCart();
            uncle.Hurt(0, 1, isOnBulge: true);
            Play(Step, players: Alone);
            uncle.Hurt(0, 1, isOnBulge: false);
            for (int i = 0; i < 4; i++)
                Assert.AreEqual(UncleNews.None, uncle.Hurt(0, 1, isOnBulge: true), "The one with a friend does not count.");
            Assert.AreEqual(UncleNews.CameOut, uncle.Hurt(0, 1, isOnBulge: true));
            Assert.AreEqual((1, 787 - 7), (uncle.ThingsOut, uncle.Health));
            uncle.Hurt(0, 1, isOnBulge: false);
            Assert.AreEqual(787 - 9, uncle.Health, "Double from now on.");
        }

        [Test]
        public void SuckedInTheHitsBeginAnewButNotAfterAPour()
        {
            ToTheCart();
            Play(Step, players: Alone);
            for (int i = 0; i < 3; i++)
                uncle.Hurt(0, 1, isOnBulge: true);
            Play(9, players: Alone);
            Play(10.1f, players: Alone);
            Assert.AreEqual(UncleThing.HayCart, uncle.Bulge);
            for (int i = 0; i < 4; i++)
                Assert.AreEqual(UncleNews.None, uncle.Hurt(0, 1, isOnBulge: true));
            uncle.Pours();
            uncle.Stops();
            Play(Step, players: Alone);
            Assert.AreEqual(UncleNews.CameOut, uncle.Hurt(0, 1, isOnBulge: true));
        }

        [Test]
        public void TheHitsOnTheNextThingBeginAnew()
        {
            HurtTo(500);
            Play(2 * Step, players: Alone);
            for (int i = 0; i < 5; i++)
                uncle.Hurt(0, 1, isOnBulge: true);
            Play(3.1f, players: Alone);
            Assert.AreEqual(UncleThing.Boat, uncle.Bulge);
            for (int i = 0; i < 4; i++)
                Assert.AreEqual(UncleNews.None, uncle.Hurt(0, 1, isOnBulge: true));
            Assert.AreEqual(UncleNews.CameOut, uncle.Hurt(0, 1, isOnBulge: true));
        }

        [Test]
        public void WithoutABulgeNoHitCounts()
        {
            Play(Step, players: Alone);
            for (int i = 0; i < 6; i++)
                Assert.AreEqual(UncleNews.None, uncle.Hurt(0, 1, isOnBulge: true));
            Assert.AreEqual(0, uncle.ThingsOut);
        }

        [Test]
        public void HeCanBeBeatenWithoutAThread()
        {
            HurtTo(1);
            Play(30);
            Assert.AreEqual((UncleNews.Beaten, 0), (uncle.Hurt(0, 5000, false), uncle.Health));
            Assert.AreEqual(UncleNews.None, uncle.Hurt(0, 1, false));
            Assert.AreEqual(UncleNews.None, Play(20).News, "Nothing bulges out of him any more, nor is it sucked in.");
            Assert.AreEqual((UncleThing.None, 0, 0), (uncle.Bulge, uncle.Health, uncle.Bodies.Count));
        }

        // ---- While he is a wave

        [Test]
        public void AWaveHasNoBulgeAndItsTimesStandStill()
        {
            ToTheCart();
            Play(7);
            Play(1, threads: 1);
            uncle.Pours();
            Assert.AreEqual((UncleThing.None, 0f), (uncle.Bulge, uncle.Pulled));
            Assert.AreEqual(UncleNews.None, Play(12, threads: 1).News);
            uncle.Hurt(0, 10, isOnBulge: true);
            Assert.AreEqual(777, uncle.Health, "No double blow on a wave.");
            uncle.Stops();
            Assert.AreEqual(UncleThing.HayCart, uncle.Bulge, "The moment the wave stops.");
            uncle.Hurt(0, 10, isOnBulge: true);
            Assert.AreEqual(767, uncle.Health, "Every thread has let go.");
            Assert.AreEqual(UncleNews.None, Play(0.9f).News);
            Assert.AreEqual(UncleNews.SuckedIn, Play(0.2f).News);
            Assert.AreEqual(807, uncle.Health);

            Play(5);
            uncle.Pours();
            Play(12);
            uncle.Stops();
            Play(4.9f);
            Assert.AreEqual(UncleThing.None, uncle.Bulge, "The 10 s too.");
            Play(0.2f);
            Assert.AreEqual(UncleThing.HayCart, uncle.Bulge);
        }

        [Test]
        public void HeSetsLongerOnceSomebodyHoldsTheBulge()
        {
            ToTheCart();
            Play(0.5f, threads: 1);
            uncle.Pours();
            uncle.Stops();
            Play(0.5f);
            Assert.AreEqual(2, uncle.Sets);
            Play(Step, threads: 1);
            Play(Step);
            Assert.AreEqual(3, uncle.Sets);
            uncle.Pours();
            uncle.Stops();
            Assert.AreEqual(2, uncle.Sets);

            uncle = new UncleHealth(1);
            uncle.Pours();
            uncle.Stops();
            Play(1, threads: 2);
            Assert.AreEqual(2, uncle.Sets, "No bulge, nothing to hold.");
        }

        // ---- As three

        [Test]
        public void EachOfThreeHasAThirdOfWhatIsLeft()
        {
            HurtTo(800);
            uncle.ComesOutAsThree();
            CollectionAssert.AreEquivalent(new[] { 0, 1, 2 }, uncle.Bodies);
            Assert.AreEqual((267, 267, 266, 800), (uncle.HealthOf(0), uncle.HealthOf(1), uncle.HealthOf(2), uncle.Health));

            Assert.AreEqual(UncleNews.None, uncle.Hurt(1, 1000, false));
            CollectionAssert.AreEquivalent(new[] { 0, 2 }, uncle.Bodies);
            Assert.AreEqual((0, 533), (uncle.HealthOf(1), uncle.Health), "What one loses he has lost, and no more.");
            Assert.AreEqual(UncleNews.None, uncle.Hurt(1, 10, false));
            Assert.AreEqual(533, uncle.Health);

            uncle.Pours();
            CollectionAssert.AreEqual(new[] { 0 }, uncle.Bodies, "Those that are left run together.");
            Assert.AreEqual((533, 533), (uncle.HealthOf(0), uncle.Health));

            uncle.ComesOutAsThree();
            uncle.Hurt(0, 1000, false);
            uncle.Hurt(1, 1000, false);
            Assert.AreEqual(UncleNews.Beaten, uncle.Hurt(2, 1000, false));
        }

        [Test]
        public void WithTwoHealthLeftOnlyTwoComeOut()
        {
            HurtTo(2);
            uncle.ComesOutAsThree();
            CollectionAssert.AreEquivalent(new[] { 0, 1 }, uncle.Bodies);
        }

        [Test]
        public void TheOneNearestToAPlayerHasTheThing()
        {
            HurtTo(787);
            uncle.ComesOutAsThree();
            Play(Step, bodies: Three);
            Assert.AreEqual((UncleThing.HayCart, 1), (uncle.Bulge, uncle.BulgesOutOf), "Ben at 50, 6 from the one at 44.");
            Play(1, players: Alone, bodies: new Dictionary<int, float> { [0] = 30, [1] = 44, [2] = 20 });
            Assert.AreEqual(1, uncle.BulgesOutOf, "Once it is chosen it stays.");

            uncle.Pours();
            uncle.Stops();
            uncle.ComesOutAsThree();
            Play(Step, players: Alone, bodies: Three);
            Assert.AreEqual(2, uncle.BulgesOutOf, "Whoever is down does not count.");
        }

        [Test]
        public void WhileNobodyStandsNoneOfTheThreeIsChosenAndItsTimeWaits()
        {
            BossPlayer[] nobody = { At(1, 30, isDown: true), BenDown };
            HurtTo(787);
            Play(Step);
            uncle.ComesOutAsThree();
            Assert.AreEqual(UncleThing.None, uncle.Bulge, "Nobody has it yet.");
            Assert.AreEqual(UncleNews.None, Play(20, players: nobody, bodies: Three).News);
            Assert.AreEqual((UncleThing.None, 787), (uncle.Bulge, uncle.Health));
            Play(Step, players: Alone, bodies: Three);
            Assert.AreEqual((UncleThing.HayCart, 2), (uncle.Bulge, uncle.BulgesOutOf));
            Assert.AreEqual(UncleNews.None, Play(7.8f, bodies: Three).News);
            Assert.AreEqual(UncleNews.SuckedIn, Play(0.3f, bodies: Three).News);
        }

        [Test]
        public void OnlyBlowsOnTheOneThatHasItCountAsOnTheBulge()
        {
            HurtTo(787);
            uncle.ComesOutAsThree();
            Play(2 * Step, threads: 1, players: Alone, bodies: Three);
            Assert.AreEqual(2, uncle.BulgesOutOf);
            for (int i = 0; i < 6; i++)
                Assert.AreEqual(UncleNews.None, uncle.Hurt(0, 10, isOnBulge: true));
            Assert.AreEqual(263 - 60, uncle.HealthOf(0));
            uncle.Hurt(2, 10, isOnBulge: true);
            Assert.AreEqual(262 - 20, uncle.HealthOf(2));
        }

        [Test]
        public void TheLastOfTheThreeHasTheNextThingWithoutChoosing()
        {
            HurtTo(787);
            uncle.ComesOutAsThree();
            Play(Step, bodies: Three);
            uncle.Hurt(0, 1000, false);
            Assert.AreEqual(UncleNews.CameOut, uncle.Hurt(1, 1000, false));
            // Half of his health is gone too: the boat comes 3 s later, though nobody stands.
            Play(3.1f, players: new[] { BenDown }, bodies: new Dictionary<int, float> { [2] = 20 });
            Assert.AreEqual((UncleThing.Boat, 2), (uncle.Bulge, uncle.BulgesOutOf));
        }

        [Test]
        public void IfThatOneIsBeatenItFallsOut()
        {
            HurtTo(787);
            uncle.ComesOutAsThree();
            Play(Step, bodies: Three);
            Assert.AreEqual(UncleNews.None, uncle.Hurt(0, 1000, false));
            Assert.AreEqual(UncleNews.CameOut, uncle.Hurt(1, 1000, false));
            Assert.AreEqual((1, UncleThing.HayCart, UncleThing.None), (uncle.ThingsOut, uncle.LastOut, uncle.Bulge));
        }

        [Test]
        public void ALittleOneHasNoMoreBackThanItCameOutWith()
        {
            HurtTo(787);
            uncle.ComesOutAsThree();
            Play(Step, bodies: Three);
            uncle.Hurt(1, 10, false);
            uncle.Hurt(0, 10, false);
            Assert.AreEqual(UncleNews.SuckedIn, Play(9, bodies: Three).News);
            Assert.AreEqual((253, 262, 262), (uncle.HealthOf(0), uncle.HealthOf(1), uncle.HealthOf(2)));
        }
    }
}
