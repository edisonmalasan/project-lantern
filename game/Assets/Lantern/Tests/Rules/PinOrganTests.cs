using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The Pin organ in its test cellar: docs/sandbox/places-step-3.md, "Five families, six devices", with the numbers of
    /// step-3-numbers.md, 3C.
    /// </summary>
    public sealed class PinOrganTests
    {
        // Highest row first. P is the organ, at (4, 1). t and : are the Trip thread, which is not there yet.
        private static readonly string[] cellar =
        {
            "............................",
            "............................",
            "............................",
            "............................",
            ".......---------............",
            "............................",
            "...........t................",
            ".....------:-------.........",
            "...........:................",
            "....P......t................",
            "############################"
        };

        private static readonly Guid Ada = new Guid("11111111-1111-1111-1111-111111111111");
        private static readonly Guid Bo = new Guid("22222222-2222-2222-2222-222222222222");

        private static World Cellar() => Draw(cellar);
        private static PinOrgan Organ() => new PinOrgan(new Spot(4, 1), facesRight: true);

        // One wide and two high, with the feet on that row. Its near side is x - 5.5 Blocks from the muzzle.
        private static Body Stands(float x, float feet = 1) => new Body(x, feet + 1, 1, 2);

        private static TrapBody Moves(TrapBodyKind kind, float from, float to, float feet = 1) =>
            new TrapBody(kind, Ada, Stands(from, feet), Stands(to, feet), 100);

        private static TrapBody Player(Guid who, float x, float feet = 1, int full = 100, int armour = 0) =>
            new TrapBody(TrapBodyKind.Player, who, Stands(x, feet), Stands(x, feet), full, armour);

        private static IReadOnlyList<PinEvent> Pass(PinOrgan organ, World world, double seconds, params TrapBody[] bodies) =>
            organ.Passes(world, seconds, bodies);

        // Sets it off with something that no pin stops at.
        private static IReadOnlyList<PinEvent> SetOff(PinOrgan organ, World world) =>
            Pass(organ, world, 0.02, Moves(TrapBodyKind.Thing, 10, 6.5f));

        private static int Count(IEnumerable<PinEvent> news, PinNews what) => news.Count(one => one.News == what);

        [TestCase(5.5f)]
        [TestCase(6.5f)]
        [TestCase(7.4f)]
        public void EnteringTheTwoCellsAheadStartsTheWarning(float to)
        {
            PinOrgan organ = Organ();
            var news = Pass(organ, Cellar(), 0.02, Moves(TrapBodyKind.Player, 10, to));
            Assert.AreEqual(1, Count(news, PinNews.Warns));
            Assert.AreEqual(PinPhase.Warning, organ.Phase);
        }

        [TestCase(10, 7.5f, 1, "Up to the third cell, and no further.")]
        [TestCase(1.5f, 3.5f, 1, "Behind it.")]
        [TestCase(10, 5.5f, 2, "Jumping over.")]
        public void OutsideTheMarkNothingStarts(float from, float to, float feet, string why)
        {
            PinOrgan organ = Organ();
            Assert.IsEmpty(Pass(organ, Cellar(), 0.02, Moves(TrapBodyKind.Player, from, to, feet)), why);
            Assert.AreEqual(PinPhase.Idle, organ.Phase, why);
        }

        [Test]
        public void SomethingThatCrossesTheWholeMarkInOneStepSetsItOff()
        {
            var news = Pass(Organ(), Cellar(), 0.02, Moves(TrapBodyKind.Player, 10, 2));
            Assert.AreEqual(1, Count(news, PinNews.Warns));
        }

        [TestCase(TrapBodyKind.Player, 1)]
        [TestCase(TrapBodyKind.Mob, 1)]
        [TestCase(TrapBodyKind.Thing, 1)]
        [TestCase(TrapBodyKind.Ghost, 0)]
        [TestCase(TrapBodyKind.SmallAnimal, 0)]
        public void WhatSetsItOff(TrapBodyKind kind, int warnings)
        {
            var news = Pass(Organ(), Cellar(), 0.02, Moves(kind, 10, 6.5f));
            Assert.AreEqual(warnings, Count(news, PinNews.Warns));
        }

        [Test]
        public void TwoBodiesInOneStepAreOneActivation()
        {
            var news = Pass(Organ(), Cellar(), 0.02, Moves(TrapBodyKind.Player, 10, 6.5f), Moves(TrapBodyKind.Mob, 10, 5.5f));
            Assert.AreEqual(1, Count(news, PinNews.Warns));
        }

        [Test]
        public void WhoStandsInTheMarkAlreadyHasNotEnteredIt()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            for (int i = 0; i < 3; i++)
                Assert.IsEmpty(Pass(organ, world, 0.5, Player(Ada, 6)));
            Assert.AreEqual(PinPhase.Idle, organ.Phase);
        }

        // All that happens in so many seconds, a hundredth at a time.
        private static List<PinEvent> Run(PinOrgan organ, World world, double seconds, params TrapBody[] bodies)
        {
            var news = new List<PinEvent>();
            for (int i = (int)Math.Round(seconds * 100); i > 0; i--)
                news.AddRange(organ.Passes(world, 0.01, bodies));
            return news;
        }

        private static List<PinEvent> Burst(PinOrgan organ, World world, params TrapBody[] bodies)
        {
            SetOff(organ, world);
            return Run(organ, world, 1.8, bodies);
        }

        private static List<PinEvent> Hits(IEnumerable<PinEvent> news) => news.Where(one => one.News == PinNews.Hits).ToList();

        private static float[] Stops(IEnumerable<PinEvent> news) =>
            news.Where(one => one.News == PinNews.Stops).OrderBy(one => one.Pin).Select(one => one.X).ToArray();

        private static void StopAt(float x, IEnumerable<PinEvent> news, int pins = 5)
        {
            float[] stops = Stops(news);
            Assert.AreEqual(pins, stops.Length);
            foreach (float stop in stops)
                Assert.AreEqual(x, stop, 0.01f);
        }

        [TestCase(0.60, 0)]
        [TestCase(0.70, 1)]
        [TestCase(0.80, 2)]
        [TestCase(0.90, 3)]
        [TestCase(1.00, 4)]
        public void TheKeyTurnsAndThePinsFireOneAfterAnother(double at, int pin)
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            Assert.AreEqual(pin, Count(Pass(organ, world, at - 0.001), PinNews.Fires), "Not sooner.");
            var news = Pass(organ, world, 0.001);
            Assert.AreEqual(1, Count(news, PinNews.Fires));
            PinEvent fired = news.First(one => one.News == PinNews.Fires);
            Assert.AreEqual(pin, fired.Pin);
            Assert.AreEqual(5f, fired.X, "From the edge of the muzzle.");
        }

        [Test]
        public void APinFliesSixteenBlocksASecond()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            Assert.IsNull(organ.PinAt(0));
            Pass(organ, world, 0.6);
            Assert.AreEqual(PinPhase.Firing, organ.Phase);
            Assert.AreEqual(5f, organ.PinAt(0).Value, 0.01f);
            Assert.IsNull(organ.PinAt(1));
            Pass(organ, world, 0.25);
            Assert.AreEqual(9f, organ.PinAt(0).Value, 0.01f);
            Assert.AreEqual(7.4f, organ.PinAt(1).Value, 0.01f, "1.6 behind it.");
        }

        [Test]
        public void AClearLaneEndsAt175AndItIsReadyAt375()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            var news = new List<PinEvent>(Pass(organ, world, 1.74));
            Assert.AreEqual(4, Stops(news).Length);
            Assert.AreEqual(PinPhase.Firing, organ.Phase);
            news.AddRange(Pass(organ, world, 0.01));
            StopAt(17, news);
            Assert.AreEqual(PinPhase.Resetting, organ.Phase);
            Assert.IsNull(organ.PinAt(4));
            Pass(organ, world, 1.99);
            Assert.AreEqual(PinPhase.Resetting, organ.Phase);
            Pass(organ, world, 0.01);
            Assert.AreEqual(PinPhase.Idle, organ.Phase);
        }

        [Test]
        public void EntriesWhileItIsBusyAreNotSavedUp()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            // While the key turns, while it fires and while it resets.
            foreach (double wait in new[] { 0.3, 1.0, 1.5 })
            {
                Pass(organ, world, wait);
                Assert.IsEmpty(Pass(organ, world, 0.001, Moves(TrapBodyKind.Thing, 10, 6.5f))
                    .Where(one => one.News == PinNews.Warns));
            }
            var news = Run(organ, world, 2, Player(Bo, 6, feet: 3));
            news.AddRange(Run(organ, world, 0.5, Player(Ada, 6)));
            Assert.AreEqual(0, Count(news, PinNews.Warns), "Still standing there is not coming in.");
            Assert.AreEqual(PinPhase.Idle, organ.Phase);
            Assert.AreEqual(1, Count(SetOff(organ, world), PinNews.Warns), "A fresh entry.");
        }

        [Test]
        public void AnEntryInTheStepThatMakesItReadyIsNotTaken()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            Pass(organ, world, 3.74);
            var news = Pass(organ, world, 0.02, Moves(TrapBodyKind.Player, 10, 6.5f));
            Assert.AreEqual(0, Count(news, PinNews.Warns));
            Assert.AreEqual(PinPhase.Idle, organ.Phase);
        }

        [TestCase(TrapBodyKind.Player, 26)]
        [TestCase(TrapBodyKind.Mob, 21)]
        public void APinStopsAtWhomItMeetsAndOneOfTheBurstHurtsThem(TrapBodyKind kind, int damage)
        {
            // Its near side is 4 Blocks from the muzzle, at 9.
            var news = Burst(Organ(), Cellar(), new TrapBody(kind, Ada, Stands(9.5f), Stands(9.5f), 100));
            PinEvent hit = Hits(news).Single();
            Assert.AreEqual((Ada, damage, 0), (hit.Who, hit.Damage, hit.Pin));
            StopAt(9, news);
        }

        [Test]
        public void TheNextActivationHurtsThemAgain()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            Burst(organ, world, Player(Ada, 9.5f));
            Run(organ, world, 2, Player(Ada, 9.5f));
            Assert.AreEqual(1, Hits(Burst(organ, world, Player(Ada, 9.5f))).Count);
        }

        [Test]
        public void WhoeverStandsBehindIsSafeUntilTheFirstIsGone()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            var news = Run(organ, world, 0.85, Player(Ada, 9.5f), Player(Bo, 12.5f));
            Assert.AreEqual(Ada, Hits(news).Single().Who);
            news = Run(organ, world, 1, Player(Bo, 12.5f));
            Assert.AreEqual(Bo, Hits(news).Single().Who);
        }

        [Test]
        public void TheNearerOfTwoIsMetInWhicheverOrderTheyAreGiven()
        {
            var news = Burst(Organ(), Cellar(), Player(Bo, 12.5f), Player(Ada, 9.5f));
            Assert.AreEqual(Ada, Hits(news).Single().Who);
        }

        [TestCase(17.5f, 1, "12 Blocks from the muzzle.")]
        [TestCase(17.51f, 0, "Just beyond.")]
        public void ThePinsReachTwelveBlocks(float x, int hits, string why) =>
            Assert.AreEqual(hits, Hits(Burst(Organ(), Cellar(), Player(Ada, x))).Count, why);

        [TestCase(-1, 0)]
        [TestCase(1, 1)]
        [TestCase(1.9f, 1)]
        [TestCase(2, 0)]
        [TestCase(2.5f, 0)]
        public void TheStripeIsOneRowHigh(float feet, int hits) =>
            Assert.AreEqual(hits, Hits(Burst(Organ(), Cellar(), Player(Ada, 9.5f, feet))).Count);

        [Test]
        public void WhoLeansOnTheMuzzleIsHitAndWhoIsBehindItIsNot()
        {
            var news = Burst(Organ(), Cellar(), Player(Ada, 5.5f));
            Assert.AreEqual(Ada, Hits(news).Single().Who);
            StopAt(5, news);
            Assert.IsEmpty(Hits(Burst(Organ(), Cellar(), Player(Bo, 3.5f))));
        }

        [TestCase(TrapBodyKind.Ghost)]
        [TestCase(TrapBodyKind.Thing)]
        [TestCase(TrapBodyKind.SmallAnimal)]
        public void PinsFlyThroughWhatTheyCannotHurt(TrapBodyKind kind)
        {
            var news = Burst(Organ(), Cellar(), new TrapBody(kind, Bo, Stands(9.5f), Stands(9.5f)), Player(Ada, 12.5f));
            Assert.AreEqual(Ada, Hits(news).Single().Who);
        }

        [Test]
        public void ASolidBlockStopsThePins()
        {
            World world = Cellar();
            world[new Spot(10, 1)] = new Block(BlockKind.Stone);
            var news = Burst(Organ(), world, Player(Ada, 12.5f));
            Assert.IsEmpty(Hits(news));
            StopAt(10, news);
        }

        [Test]
        public void ABlockRightAtTheMuzzleStopsThemThereAndTheOneBehindTheOrganDoesNot()
        {
            World world = Cellar();
            world[new Spot(3, 1)] = new Block(BlockKind.Stone);
            world[new Spot(4, 1)] = new Block(BlockKind.Stone);
            StopAt(17, Burst(Organ(), world));
            world[new Spot(5, 1)] = new Block(BlockKind.Stone);
            StopAt(5, Burst(Organ(), world));
        }

        [Test]
        public void ABlockPutBehindAPinInTheAirDoesNotStopIt()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            var news = new List<PinEvent>(Pass(organ, world, 0.7));
            world[new Spot(5, 1)] = new Block(BlockKind.Stone);
            news.AddRange(Run(organ, world, 1.2));
            float[] stops = Stops(news);
            Assert.AreEqual(17, stops[0], 0.01f, "The first is past it.");
            Assert.AreEqual(5, stops[1], 0.01f);
        }

        [Test]
        public void PlatformsStopNoPin()
        {
            World world = Cellar();
            world[new Spot(10, 1)] = new Block(BlockKind.Timber, BlockShape.Platform);
            var news = Burst(Organ(), world, Player(Ada, 12.5f));
            Assert.AreEqual(1, Hits(news).Count);
        }

        [Test]
        public void ResetRunsFromWhenTheLastPinStops()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            // The last pin leaves at 1.0 and has 4 Blocks to go.
            Run(organ, world, 1.25, Player(Ada, 9.5f));
            Assert.AreEqual(PinPhase.Resetting, organ.Phase);
            Pass(organ, world, 1.99);
            Assert.AreEqual(PinPhase.Resetting, organ.Phase);
            Pass(organ, world, 0.01);
            Assert.AreEqual(PinPhase.Idle, organ.Phase);
        }

        // The cap is 60 hundredths of full health, rounded down, of what Armour has left.
        [TestCase(100, 0, 26)]
        [TestCase(44, 0, 26)]
        [TestCase(43, 0, 25)]
        [TestCase(40, 0, 24)]
        [TestCase(100, 30, 20)]
        [TestCase(40, 30, 20)]
        [TestCase(30, 30, 18)]
        public void OneActivationTakesAtMostSixtyOfAHundred(int full, int armour, int damage)
        {
            var news = Burst(Organ(), Cellar(), Player(Ada, 9.5f, full: full, armour: armour));
            Assert.AreEqual(damage, Hits(news).Single().Damage);
        }

        [Test]
        public void AFrailMobTakesAllOfItAndArmourPointsAreNotItsOwn()
        {
            var news = Burst(Organ(), Cellar(),
                new TrapBody(TrapBodyKind.Mob, Ada, Stands(9.5f), Stands(9.5f), fullHealth: 30, armourPoints: 30));
            Assert.AreEqual(21, Hits(news).Single().Damage);
        }

        [Test]
        public void NothingHappensWhileNoTimePasses()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            Assert.IsEmpty(Pass(organ, world, 0, Moves(TrapBodyKind.Player, 10, 6.5f)));
            SetOff(organ, world);
            Pass(organ, world, 0.65);
            Assert.IsEmpty(Pass(organ, world, 0, Player(Ada, 9.5f)));
            Assert.AreEqual(5.8f, organ.PinAt(0).Value, 0.01f);
        }

        // The game gives its steps as floats, which add up to a hair less than the time.
        [Test]
        public void ShortStepsBringThePinsOnTime()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            var fired = new List<int>();
            for (int step = 1; step <= 50; step++)
                if (Count(Pass(organ, world, 0.02f), PinNews.Fires) == 1)
                    fired.Add(step);
            CollectionAssert.AreEqual(new[] { 30, 35, 40, 45, 50 }, fired);
        }

        [Test]
        public void APinCatchesWhoRushesPastItInOneStep()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            Pass(organ, world, 0.6);
            // The pin goes from 0 to 4 Blocks while they go from 6 ahead of the muzzle to 2 behind it.
            var news = Pass(organ, world, 0.25,
                new TrapBody(TrapBodyKind.Player, Ada, Stands(11.5f), Stands(2.5f), 100));
            Assert.AreEqual(Ada, Hits(news).First().Who);
        }

        [Test]
        public void OneLongStepPlaysAllOfIt()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            var news = Pass(organ, world, 30, Player(Ada, 12.5f));
            Assert.AreEqual(5, Count(news, PinNews.Fires));
            Assert.AreEqual(1, Hits(news).Count);
            Assert.AreEqual(5, Stops(news).Length);
            Assert.AreEqual(PinPhase.Idle, organ.Phase);
        }

        [Test]
        public void TurnedTheOtherWayItDoesTheSame()
        {
            World world = Draw(cellar.Select(row => new string(row.Reverse().ToArray())).ToArray());
            var organ = new PinOrgan(new Spot(23, 1), facesRight: false);
            float Turned(float x) => 28 - x;
            Assert.IsEmpty(Pass(organ, world, 0.02, Moves(TrapBodyKind.Player, Turned(1.5f), Turned(3.5f))), "Behind it.");
            var news = new List<PinEvent>(Pass(organ, world, 0.02,
                Moves(TrapBodyKind.Thing, Turned(10), Turned(6.5f))));
            Assert.AreEqual(1, Count(news, PinNews.Warns));
            news.AddRange(Run(organ, world, 0.6));
            Assert.AreEqual(Turned(5), organ.PinAt(0).Value, 0.01f);
            news.AddRange(Run(organ, world, 1.2, Player(Ada, Turned(9.5f))));
            Assert.AreEqual(Ada, Hits(news).Single().Who);
            Assert.AreEqual(Turned(9), Stops(news).Last(), 0.01f);
        }

        private static PinOrgan Loaded(PinOrgan organ) => new PinOrgan(organ.At, organ.FacesRight, organ.Save());

        [TestCase(0.3)]
        [TestCase(0.6)]
        [TestCase(0.75)]
        [TestCase(1.0)]
        [TestCase(1.3)]
        [TestCase(2.5)]
        public void ALoadInTheMiddleNeverPlaysALaunchTwice(double saved)
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            var news = new List<PinEvent>(SetOff(organ, world));
            news.AddRange(Run(organ, world, saved, Player(Ada, 9.5f)));
            organ = Loaded(organ);
            // Ready 2 s after the last pin reached her, at 1.25.
            news.AddRange(Run(organ, world, 3.24 - saved, Player(Ada, 9.5f)));
            Assert.AreEqual(PinPhase.Resetting, organ.Phase);
            news.AddRange(Run(organ, world, 0.01, Player(Ada, 9.5f)));
            Assert.AreEqual(PinPhase.Idle, organ.Phase);
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4 },
                news.Where(one => one.News == PinNews.Fires).Select(one => one.Pin));
            Assert.AreEqual(5, Stops(news).Length);
            Assert.AreEqual(1, Hits(news).Count);
        }

        [Test]
        public void APinThatHasStoppedDoesNotFlyOnAfterALoad()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            Run(organ, world, 0.9, Player(Ada, 9.5f));
            organ = Loaded(organ);
            Assert.IsNull(organ.PinAt(0));
            Assert.AreEqual(6.6f, organ.PinAt(2).Value, 0.01f, "The third is on its way.");
            // She has gone. The others find nobody at her place and reach Bo, whom she hid.
            var news = Run(organ, world, 1, Player(Bo, 12.5f));
            Assert.AreEqual(Bo, Hits(news).Single().Who);
            Assert.AreEqual(4, Stops(news).Length);
        }

        [Test]
        public void AValueThatWasSavedStaysAsItWas()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            PinOrganState early = organ.Save();
            Run(organ, world, 0.9, Player(Ada, 9.5f));
            PinOrganState later = organ.Save();
            Run(organ, world, 3, Player(Ada, 9.5f));
            Assert.IsEmpty(early.Hit);
            CollectionAssert.AreEqual(new[] { Ada }, later.Hit);
            Assert.AreEqual(PinPhase.Firing, later.Phase);
            Assert.AreEqual(0.9, later.Elapsed, 1e-6);
        }

        [Test]
        public void EachTimeItGoesOffItHasAnIdOfItsOwn()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            Assert.AreEqual(Guid.Empty, organ.Activation);
            var news = new List<PinEvent>(SetOff(organ, world));
            Guid first = organ.Activation;
            Assert.AreNotEqual(Guid.Empty, first);
            news.AddRange(Run(organ, world, 1.8, Player(Ada, 9.5f)));
            foreach (PinEvent one in news)
                Assert.AreEqual(first, one.Activation, one.News.ToString());
            Run(organ, world, 2);
            Assert.AreEqual(Guid.Empty, organ.Activation, "Ready, and it has none.");
            SetOff(organ, world);
            Assert.AreNotEqual(Guid.Empty, organ.Activation);
            Assert.AreNotEqual(first, organ.Activation);
        }

        [Test]
        public void ALoadKeepsWhichActivationItIs()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            Guid first = organ.Activation;
            Run(organ, world, 0.65);
            organ = Loaded(organ);
            Assert.AreEqual(first, organ.Activation);
            var news = Run(organ, world, 1.2);
            Assert.IsNotEmpty(news);
            foreach (PinEvent one in news)
                Assert.AreEqual(first, one.Activation);
        }

        // Nothing spends a Pin organ, which is a machine: the value is for every trap's entry in a save.
        [Test]
        public void ASpentTrapDoesNotGoOffAndStaysSpent()
        {
            var organ = new PinOrgan(new Spot(4, 1), true,
                new PinOrganState(PinPhase.Idle, 0, 0, 0, null, spent: true));
            Assert.IsEmpty(SetOff(organ, Cellar()));
            Assert.AreEqual(PinPhase.Idle, organ.Phase);
            Assert.IsTrue(organ.Save().Spent);
            Assert.IsFalse(Organ().Save().Spent);
        }

        // Mobs are in no save, so after a load there is none of them to remember.
        [Test]
        public void OnlyCharactersAreRememberedInASave()
        {
            PinOrgan organ = Organ();
            World world = Cellar();
            SetOff(organ, world);
            var mob = new TrapBody(TrapBodyKind.Mob, Bo, Stands(9.5f), Stands(9.5f));
            var news = Run(organ, world, 0.85, mob, Player(Ada, 12.5f));
            // The Mob has gone, and the next pin reaches her.
            news.AddRange(Run(organ, world, 0.35, Player(Ada, 12.5f)));
            CollectionAssert.AreEquivalent(new[] { Bo, Ada }, Hits(news).Select(one => one.Who));
            CollectionAssert.AreEqual(new[] { Ada }, organ.Save().Hit);
            // Saving takes nothing from the one that goes on: the Mob is not hit again.
            Assert.IsEmpty(Hits(Run(organ, world, 0.6, mob)));
        }
    }
}
