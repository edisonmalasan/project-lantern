using System.Globalization;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>"As the Dim falls" in mob-numbers.md: on the surface the Dim's Mobs come little by little.</summary>
    public sealed class DimFallsTests
    {
        // The clock so many seconds after the first Dim began.
        private static WorldClock Dim(double second) => new WorldClock(WorldClock.BrightLasts + second);

        private static PlayerThere[] OnTheSurface(WorldClock clock, int players = 1)
        {
            var all = new PlayerThere[players];
            for (int i = 0; i < players; i++)
                all[i] = new PlayerThere(new Body(200 + 2 * i, 100, 1, 2), clock.SurfacePlace, false, clock.Dimness);
            return all;
        }

        private static int Most(WorldClock clock, int friends = 0) =>
            MobSpawning.MostNear(clock.SurfacePlace, friends, clock.Dimness);

        private static bool DarkOnesCome(WorldClock clock)
        {
            bool moth = Mob.Of(MobKind.MothLamp).MayComeIn(clock.SurfacePlace, clock.Dimness);
            Assert.AreEqual(moth, Mob.Of(MobKind.ButtonThief).MayComeIn(clock.SurfacePlace, clock.Dimness));
            return moth;
        }

        // Whether one is due so long after the last.
        private static bool Comes(WorldClock clock, double after) =>
            new SpawnClock().Passes(after, 0, OnTheSurface(clock), new Body[0]);

        private static Body[] MobsNear(int many)
        {
            var mobs = new Body[many];
            for (int i = 0; i < many; i++)
                mobs[i] = new Body(218 + i, 100, 1, 1);
            return mobs;
        }

        [Test]
        public void TheNumbersAreTheSheets()
        {
            var rows = Sheets.Table(Sheets.Read("docs/sandbox/mob-numbers.md"), "#### As the Dim falls");
            Assert.AreEqual(5, rows.Count);
            foreach (string[] row in rows)
            {
                WorldClock clock = Dim(double.Parse(row[0].Replace("second ", ""), CultureInfo.InvariantCulture));
                double every = double.Parse(row[2].Replace(" s", ""), CultureInfo.InvariantCulture);
                Assert.AreEqual(int.Parse(row[1], CultureInfo.InvariantCulture), Most(clock), row[0]);
                Assert.IsFalse(Comes(clock, every - 0.1), row[0]);
                Assert.IsTrue(Comes(clock, every + 0.1), row[0]);
                Assert.AreEqual(row[3] != "no", DarkOnesCome(clock), row[0]);
            }
        }

        [Test]
        public void EachStepComesAtItsSecondAndNotBefore()
        {
            Assert.AreEqual(3, Most(Dim(9.9)));
            Assert.AreEqual(4, Most(Dim(10)));
            Assert.AreEqual(4, Most(Dim(19.9)));
            Assert.AreEqual(5, Most(Dim(20)));
            Assert.IsFalse(DarkOnesCome(Dim(14.9)));
            Assert.IsTrue(DarkOnesCome(Dim(15)));
        }

        [Test]
        public void FriendsAddTheirTwoAllTheWay()
        {
            Assert.AreEqual(5, Most(Dim(0), friends: 1));
            Assert.AreEqual(8, Most(Dim(10), friends: 2));
        }

        [Test]
        public void UndergroundNothingChangesAtAnyHour()
        {
            Assert.AreEqual(5, MobSpawning.MostNear(MobPlace.DimOrUnderground, 0));
            Assert.IsTrue(Mob.Of(MobKind.MothLamp).MayComeIn(MobPlace.DimOrUnderground));
            var deep = new[] { new PlayerThere(new Body(200, 100, 1, 2), MobPlace.DimOrUnderground) };
            Assert.IsTrue(new SpawnClock().Passes(8, 0, deep, new Body[0]));
            Assert.AreEqual(7, MobSpawning.MostNear(MobPlace.Deep, 0, 0));
        }

        [Test]
        public void AtTheFirstMomentOfTheBrightAllIsAsByDay()
        {
            var bright = new WorldClock(WorldClock.DayLasts);
            Assert.AreEqual(3, Most(bright));
            Assert.IsFalse(Comes(bright, 14.9));
            Assert.IsTrue(Comes(bright, 15));
            Assert.IsFalse(DarkOnesCome(bright));
        }

        [Test]
        public void WhoIsWaitingNeverWaitsLongerThanTheTimeThatCountsNow()
        {
            var next = new SpawnClock();
            Assert.IsFalse(next.Passes(9, 0, OnTheSurface(Dim(0)), new Body[0]));
            Assert.IsTrue(next.Passes(0.1, 0, OnTheSurface(Dim(30)), new Body[0]), "9.1 s are more than 8.");
        }

        [Test]
        public void TheRoomForOneMoreGrowsWithTheDark()
        {
            Assert.IsFalse(MobSpawning.HasRoom(0, OnTheSurface(Dim(0)), MobsNear(3)));
            Assert.IsTrue(MobSpawning.HasRoom(0, OnTheSurface(Dim(10)), MobsNear(3)));
            Assert.IsFalse(new SpawnClock().Passes(100, 0, OnTheSurface(Dim(0)), MobsNear(3)));
            Assert.IsTrue(new SpawnClock().Passes(100, 0, OnTheSurface(Dim(30)), MobsNear(3)));
        }

        [Test]
        public void WhileAllLieInBedsTheStepsFollowTheHour()
        {
            WorldClock clock = Dim(0);
            clock.Passes(2 * WorldClock.Speed(1, 1, false));
            Assert.AreEqual(4, Most(clock), "Two seconds in bed are ten of the hour.");
        }
    }
}
