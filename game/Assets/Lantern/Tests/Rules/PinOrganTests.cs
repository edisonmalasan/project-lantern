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
    }
}
