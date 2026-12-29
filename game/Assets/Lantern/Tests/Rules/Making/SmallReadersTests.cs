using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The rules outside the World maker that ask where something lies, in a Small World, and its fixed numbers: slice 8 of
    /// docs/sandbox/ticket-small-ground.md.
    /// </summary>
    public sealed class SmallReadersTests
    {
        private const int Flat = 420;

        private static string Name(MadeWorld made) => $"seed {made.Plan.Seed}, attempt {made.Plan.Attempt}, width {made.World.Width}, turned {made.Plan.Small?.Mirrored}";

        private static (int, int, int, int) Of(Area area) => (area.X, area.Y, area.Width, area.Height);

        // FourHump is not for the game's other parts, so it is asked from behind.
        private static Spot? Water(MadeWorld made, Spot start) =>
            (Spot?)typeof(WorldHost).Assembly.GetType("Lantern.Rules.FourHump").GetMethod("Water", BindingFlags.Public | BindingFlags.Static)
                .Invoke(null, new object[] { made.World, WorldObjects.Of(made.World, made.Plan), made.Plan, start });

        private static int SurfaceOf(World world, int x) => Enumerable.Range(1, world.Height).Select(i => world.Height - i).First(y => world[new Spot(x, y)].Kind != BlockKind.None);

        [Test]
        public void TheRingingWoodLiesOnItsIceBesideTheFall([Values] bool mirror)
        {
            MadeWorld made = SmallMeadowTests.Make(1, mirror);
            AdvicePlaces places = AdvicePlaces.Of(made.World, made.Plan);
            Area wood = places.RingingWood.Value;
            Assert.AreEqual((true, true), (places.HasBelfry, places.HasUncleGreen));
            Assert.AreEqual((40, 16, Flat + 1), (wood.Width, wood.Height, wood.Y), Name(made));

            bool HasIce(int x) => made.World[new Spot(x, Flat - 2)].Kind == BlockKind.Ice;
            foreach (int x in Enumerable.Range(wood.X, wood.Width).Where(x => !made.Plan.Entrances.Any(way => way.HasColumn(x))))
                Assert.IsTrue(HasIce(x), $"{Name(made)}, column {x}");
            // Towards the fall there is snow first, and no wood is longer than its ice.
            Assert.IsFalse(HasIce(wood.X - 1) && HasIce(wood.Right + 1), Name(made));
            Assert.AreEqual(LandKind.Whitewood, LandTable.Real.At(made.World, WorldObjects.Of(made.World, made.Plan), new Spot(wood.X + 20, wood.Y)).Land);
        }

        [Test]
        public void OldSandglassLiesUnderItsTwoHooks([Values] bool mirror)
        {
            MadeWorld made = SmallMeadowTests.Make(1, mirror);
            Area hill = AdvicePlaces.Of(made.World, made.Plan).Sandglass.Value;
            Assert.AreEqual((50, 20, Flat + 1), (hill.Width, hill.Height, hill.Y), Name(made));
            int[] hooks = HooksOver(made, hill);
            Assert.AreEqual(2, hooks.Length, Name(made));
            Assert.AreEqual(9, hooks[1] - hooks[0], Name(made));
            Assert.AreEqual(6, Math.Min(hooks[0] - hill.X, hill.Right - hooks[1]), Name(made));
        }

        private static int[] HooksOver(MadeWorld made, Area hill) => made.Plan.Finds
            .Where(find => find.Kind == FindKind.Hook && find.Spot.Y == hill.Y + 2 && find.Spot.X >= hill.X && find.Spot.X <= hill.Right)
            .Select(find => find.Spot.X).OrderBy(x => x).ToArray();

        [Test]
        public void TheNightHasItsStallOnTheLevelPlot([Values] bool mirror)
        {
            MadeWorld made = SmallMeadowTests.Make(1, mirror);
            Area plot = made.Plan.Reserved.Single(area => area.Width == WorldNight.PlotWidth && area.Height == WorldNight.PlotHeight);
            // Its lowest row is the level ground, with nothing on it.
            for (int x = plot.X; x <= plot.Right; x++)
                Assert.AreEqual(plot.Y, SurfaceOf(made.World, x), $"{Name(made)}, column {x}");
            Area? found = new WorldHost(new SavedWorld(Guid.NewGuid(), "Small", made)).StallPlot;
            Assert.IsNotNull(found, Name(made));
            Assert.AreEqual(Of(plot), Of(found.Value), Name(made));
        }

        // From outside the Dunes all of their sand lies on the side of the basin.
        private static void WaterIsBetweenTheHooks(MadeWorld made, int hillX, int[] hooks, ref int asked)
        {
            int middle = (hooks[0] + hooks[1]) / 2;
            var objects = WorldObjects.Of(made.World, made.Plan);
            foreach (int x in new[] { middle - 110, middle + 110 })
            {
                if (x < 25 || x >= made.World.Width - 25)
                    continue;
                var start = new Spot(x, SurfaceOf(made.World, x) + 1);
                if (LandTable.Real.At(made.World, objects, start).Land == LandKind.SingingDunes)
                    continue;
                asked++;
                Spot? water = Water(made, start);
                Assert.IsNotNull(water, $"{Name(made)}, from {start}");
                Assert.That(water.Value.X, Is.InRange(hooks[0], hooks[1]), $"{Name(made)}, from {start}, ground at {hillX}");
            }
        }

        [Test]
        public void FourHumpGoesToTheBasin([Values] bool mirror)
        {
            MadeWorld made = SmallMeadowTests.Make(1, mirror);
            Area hill = AdvicePlaces.Of(made.World, made.Plan).Sandglass.Value;
            int asked = 0;
            WaterIsBetweenTheHooks(made, hill.X, HooksOver(made, hill), ref asked);
            Assert.Greater(asked, 0, Name(made));
        }

        [Test]
        public void InAWorldOf800AllThreeAnswerAsBefore()
        {
            int asked = 0;
            for (int seed = 1; seed <= 20; seed++)
            {
                MadeWorld made = MeadowGroundTests.Make(seed);
                SidePart[] parts = SideLayout.Draw(made.Plan.Seed, made.Plan.Attempt).SelectMany(side => side.Parts).ToArray();
                SidePart fall = parts.Single(part => part.Kind == SideKind.FrozenFall), sand = parts.Single(part => part.Kind == SideKind.SandglassGround);
                AdvicePlaces places = AdvicePlaces.Of(made.World, made.Plan);
                Assert.AreEqual((fall.Flipped ? fall.X : fall.X + 24, 191, fall.Width - 24, 16), Of(places.RingingWood.Value), Name(made));
                Assert.AreEqual((sand.X, 191, sand.Width, 20), Of(places.Sandglass.Value), Name(made));

                Area plot = made.Plan.Reserved.Single(area => area.Width == WorldNight.PlotWidth && area.Height == WorldNight.PlotHeight);
                Assert.AreEqual(Of(plot), Of(new WorldHost(new SavedWorld(Guid.NewGuid(), "Larger", made)).StallPlot.Value), Name(made));

                int[] hooks = { sand.Flipped ? sand.Right - 15 : sand.X + 6, sand.Flipped ? sand.Right - 6 : sand.X + 15 };
                WaterIsBetweenTheHooks(made, sand.X, hooks, ref asked);
            }
            Assert.Greater(asked, 5);
        }

        [Test]
        public void ASmallWorldIsSavedAndOpenedByteForByteAndCrumbWaits([Values] bool mirror)
        {
            // Up to its name a file holds the number and the day of the save, and at its end the check of all.
            const int name = 40, check = 4;
            MadeWorld made = SmallMeadowTests.Make(1, mirror);
            var id = new Guid(8, 0, 0, new byte[8]);
            string file = id.ToString("N") + ".world";
            var disk = new PretendDisk();
            var watch = Stopwatch.StartNew();
            var saved = new SavedWorld(id, "Small", made);
            long built = watch.ElapsedMilliseconds;
            Assert.AreEqual((ResidentAct.Stopped, made.Plan.Small.Crumb), (saved.Residents.Crumb.Value.Act, saved.Residents.Crumb.Value.Feet), Name(made));

            var evening = new DateTime(2026, 1, 2, 20, 0, 0, DateTimeKind.Utc);
            watch.Restart();
            new Saves(disk).Save(saved, evening);
            long packed = watch.ElapsedMilliseconds;
            byte[] before = disk.Files[file];

            watch.Restart();
            var again = new Saves(new PretendDisk(new Dictionary<string, byte[]> { [file] = before }));
            SavedWorld opened = again.OpenWorld(id).It;
            long read = watch.ElapsedMilliseconds;
            Assert.AreEqual(saved.Residents.Crumb, opened.Residents.Crumb);
            int changed = 0;
            for (int y = 0; y < made.World.Height; y++)
                for (int x = 0; x < made.World.Width; x++)
                    changed += made.World[new Spot(x, y)].Equals(opened.World[new Spot(x, y)]) ? 0 : 1;
            Assert.AreEqual(0, changed, Name(made));

            var other = new PretendDisk();
            new Saves(other).Save(opened, evening);
            CollectionAssert.AreEqual(before.Skip(name).SkipLast(check).ToArray(), other.Files[file].Skip(name).SkipLast(check).ToArray(), Name(made));
            string report = $"Saving a Small World, {Name(made)}: {before.Length:N0} bytes, {built} ms to a SavedWorld, {packed} ms to save, {read} ms to open\n";
            TestContext.Progress.WriteLine(report);
            if (Environment.GetEnvironmentVariable("LANTERN_MEASURED") is string measured && measured != "")
                File.AppendAllText(measured, report);
        }

        // As in MadeWorldTests: these numbers may change only when a change is meant to change the Small Worlds. Each seed
        // chooses its own side.
        [TestCase(1, true, 16788682467125437834ul)]
        [TestCase(2, false, 17979791345874043329ul)]
        [TestCase(3, true, 4785668288874129179ul)]
        public void TheSameSeedGivesTheSameSmallWorldForEver(int seed, bool turned, ulong expected)
        {
            MadeWorld made = WorldMaker.Make((ulong)seed, WorldRecipe.Small);
            Assert.AreEqual((turned, expected), (made.Plan.Small.Mirrored, made.CheckNumber()));
        }
    }
}
