using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class WorldClockTests
    {
        private static WorldClock At(int minutes, double seconds = 0) => new WorldClock(minutes * 60 + seconds);

        [Test]
        public void TheSheetsSayHowLongEachLasts()
        {
            var rows = Sheets.Table(Sheets.Read("docs/sandbox/world.md"), "## 5. Time");
            Assert.AreEqual(Minutes(rows[0], "The Bright"), WorldClock.BrightLasts);
            Assert.AreEqual(Minutes(rows[1], "The Dim"), WorldClock.DimLasts);
            Assert.AreEqual(Number(Sheets.Read("docs/sandbox/look.md"), @"The change takes (\d+) seconds"),
                WorldClock.ChangeLasts);
        }

        [Test]
        public void TheSheetSaysHowFastABedMakesTheNightPass() =>
            Assert.AreEqual(Number(Sheets.Read("docs/sandbox/step-2.md"), @"the clock runs (\d+) times as fast"),
                WorldClock.InBedFaster);

        [TestCase(1, 1, false, 5)]
        [TestCase(4, 4, false, 5)]
        [TestCase(4, 3, false, 1)]
        [TestCase(1, 0, false, 1)]
        [TestCase(0, 0, false, 1)]
        [TestCase(2, 2, true, 1)]
        public void TheClockRunsFasterOnlyWhileAllLieInBedsAndNothingGoesOn(int players, int lying, bool eventOrBoss,
            double speed) => Assert.AreEqual(speed, WorldClock.Speed(players, lying, eventOrBoss));

        private static double Minutes(string[] row, string name)
        {
            Assert.AreEqual(name, row[0]);
            return 60 * Number(row[1], @"about (\d+) minutes");
        }

        private static double Number(string text, string pattern)
        {
            Match match = Regex.Match(text, pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        }

        [Test]
        public void ANewWorldBeginsInTheBrightAtOnce()
        {
            var clock = new WorldClock();
            Assert.AreEqual(0, clock.Time);
            Assert.IsFalse(clock.IsDim);
            Assert.AreEqual(0, clock.Dimness);
            Assert.AreEqual(0, At(0, 10).Dimness, "There was no Dim before it.");
        }

        [Test]
        public void AfterTheBrightTheDimAndAfterThatTheBrightAgain()
        {
            Assert.IsFalse(At(14, 59).IsDim);
            Assert.IsTrue(At(15).IsDim);
            Assert.IsTrue(At(23, 59).IsDim);
            Assert.IsFalse(At(24).IsDim);
            Assert.IsFalse(At(38, 59).IsDim);
            Assert.IsTrue(At(39).IsDim);
        }

        [Test]
        public void TheDaysAreCountedAndTheHourIsToldWithinOne()
        {
            Assert.AreEqual(0, At(23, 59).Day);
            Assert.AreEqual(1, At(24).Day);
            WorldClock later = At(3 * 24 + 5, 2);
            Assert.AreEqual(3, later.Day);
            Assert.AreEqual(302, later.IntoDay);
        }

        [Test]
        public void TimePasses()
        {
            var clock = new WorldClock(899);
            clock.Passes(0.5);
            Assert.IsFalse(clock.IsDim);
            clock.Passes(0.5);
            Assert.AreEqual(900, clock.Time);
            Assert.IsTrue(clock.IsDim);
        }

        [Test]
        public void AClockMadeFromAnothersTimeShowsTheSameHour()
        {
            var host = new WorldClock();
            host.Passes(5000.25);
            var guest = new WorldClock(host.Time);
            host.Passes(12);
            guest.Passes(12);
            Assert.AreEqual(host.Time, guest.Time);
            Assert.AreEqual(host.Day, guest.Day);
            Assert.AreEqual(host.IsDim, guest.IsDim);
            Assert.AreEqual(host.Dimness, guest.Dimness);
        }

        [TestCase(-1)]
        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        public void NoClockRunsBackOrBeyondAllTime(double seconds)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new WorldClock(seconds));
            var clock = new WorldClock(100);
            Assert.Throws<ArgumentOutOfRangeException>(() => clock.Passes(seconds));
            Assert.AreEqual(100, clock.Time);
        }

        [Test]
        public void TheDimFallsOverThirtySecondsAndLiftsOverThirty()
        {
            Assert.AreEqual(0, At(15).Dimness);
            Assert.AreEqual(0.5f, At(15, 15).Dimness);
            Assert.AreEqual(1, At(15, 30).Dimness);
            Assert.AreEqual(1, At(23, 59).Dimness);
            Assert.AreEqual(1, At(24).Dimness);
            Assert.AreEqual(0.5f, At(24, 15).Dimness);
            Assert.AreEqual(0, At(24, 30).Dimness);
            Assert.AreEqual(0, At(30).Dimness, "And stays bright.");
            Assert.AreEqual(0.5f, At(39, 15).Dimness, "Every day, not only the first.");
        }

        [Test]
        public void DaylightReachesLessFarBlockByBlock()
        {
            Assert.AreEqual(Light.DaylightInTheBright, At(1).Daylight);
            Assert.AreEqual(8, At(15, 10).Daylight);
            Assert.AreEqual(Light.DaylightInTheDim, At(16).Daylight);
            Assert.AreEqual(5, At(24, 10).Daylight);
            for (int second = 0; second < 30; second++)
                Assert.LessOrEqual(Math.Abs(At(15, second + 1).Daylight - At(15, second).Daylight), 1);
        }

        [Test]
        public void TheOpenSkyIsAsBrightAsTheHour()
        {
            var light = new Light(new World(64, 64));
            light.Update(new Spot(0, 0), 64, 64, new LightSource[0], At(1).Daylight);
            Assert.AreEqual(60, light.OpenSky);
            light.Update(new Spot(0, 0), 64, 64, new LightSource[0], At(16).Daylight);
            Assert.AreEqual(40, light.OpenSky);
        }

        [Test]
        public void TheStreetIsLitInTheBrightOnly()
        {
            Assert.AreEqual(MobPlace.LitSurface, At(14, 59).SurfacePlace);
            Assert.AreEqual(MobPlace.DimOrUnderground, At(15).SurfacePlace, "From the first moment of the Dim.");
            Assert.AreEqual(MobPlace.LitSurface, At(24).SurfacePlace);
        }

        [TestCase(MobKind.MothLamp)]
        [TestCase(MobKind.ButtonThief)]
        public void TheMobsOfTheDarkWalkTheStreetInTheDimOnly(MobKind kind)
        {
            Assert.IsFalse(Mob.Of(kind).MayComeIn(At(1).SurfacePlace));
            Assert.IsTrue(Mob.Of(kind).MayComeIn(At(16).SurfacePlace));
        }

        [Test]
        public void TheOthersWalkItAtAnyHour()
        {
            Assert.IsTrue(Mob.Of(MobKind.Trundler).MayComeIn(At(1).SurfacePlace));
            Assert.IsTrue(Mob.Of(MobKind.Trundler).MayComeIn(At(16).SurfacePlace));
        }
    }
}
