using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Long Meadow of a Small World: slice 4 of docs/sandbox/ticket-small-ground.md.</summary>
    public sealed class SmallMeadowTests
    {
        private const int Flat = 420, LowestFeet = 411;

        private static readonly Dictionary<(ulong, bool), MadeWorld> Kept = new Dictionary<(ulong, bool), MadeWorld>();

        // Whoever changes one puts everything back.
        internal static MadeWorld Make(ulong seed, bool mirror)
        {
            lock (Kept)
            {
                if (Kept.TryGetValue((seed, mirror), out MadeWorld kept))
                    return kept;
                WorldRecipe recipe = WorldRecipe.Small;
                recipe.MirrorSmall = mirror;
                MadeWorld made = WorldMaker.Make(seed, recipe);
                Assert.IsEmpty(made.Faults, string.Join("\n", made.Faults));
                Assert.NotNull(made.World, string.Join("\n", made.Failures.Take(3)));
                Kept.Add((seed, mirror), made);
                return made;
            }
        }

        /// <summary>The first attempt that works out, without the checks, which take the most time.</summary>
        internal static (World World, WorldPlan Plan) Run(ulong seed, bool mirror, Action<SmallPlan> change = null)
        {
            const BindingFlags inside = BindingFlags.NonPublic | BindingFlags.Instance;
            for (int attempt = 0; attempt < 20; attempt++)
            {
                SmallPlan small = SmallPlan.Draw(seed, attempt, false, out _);
                if (small == null)
                    continue;
                change?.Invoke(small);
                object maker = Activator.CreateInstance(typeof(WorldMaker), inside, null, new object[] { seed, attempt, WorldRecipe.SmallFor(small) }, null);
                try
                {
                    typeof(WorldMaker).GetMethod("RunSteps", inside).Invoke(maker, new object[] { small, mirror });
                }
                catch (TargetInvocationException thrown) when (thrown.InnerException.Message.StartsWith("no room for"))
                {
                    continue;
                }
                return ((World)typeof(WorldMaker).GetField("world", inside).GetValue(maker),
                    (WorldPlan)typeof(WorldMaker).GetField("plan", inside).GetValue(maker));
            }
            Assert.Fail($"no World for seed {seed}");
            return default;
        }

        private static MeadowLayout LayoutOf(WorldPlan plan) => SmallLayouts.Of(plan.Seed, plan.Attempt, plan.Small).Meadow;
        private static MeadowPart PartOf(WorldPlan plan, MeadowKind kind) => LayoutOf(plan).Parts.Single(part => part.Kind == kind);
        private static bool IsDrift(SmallPlace place) => place.Name.EndsWith("_drift", StringComparison.Ordinal);

        // Counted with the Belfry to the east.
        private static bool HasWoodInTheWest(SmallPlan small, ulong seed, int attempt)
        {
            MeadowPart wood = SmallLayouts.Of(seed, attempt, small).Meadow.Parts.Single(part => part.Kind == MeadowKind.DarkWood);
            return wood.X < small.Start.X != small.Mirrored;
        }

        private static bool IsWhole(World world, Spot spot) => MeadowBurrowsTests.IsWhole(world, spot);

        private MadeWorld[] worlds;

        [OneTimeSetUp]
        public void OneWithTheWoodWestAndOneWithItEast()
        {
            MadeWorld first = Make(1, false);
            bool isWest = HasWoodInTheWest(first.Plan.Small, 1, first.Plan.Attempt);
            ulong other = 0;
            for (ulong seed = 2; other == 0 && seed < 500; seed++)
                for (int attempt = 0; attempt < 20; attempt++)
                    if (SmallPlan.Draw(seed, attempt, false, out _) is SmallPlan small)
                    {
                        // It has a shaft that turns aside as well.
                        if (HasWoodInTheWest(small, seed, attempt) != isWest && small.Places.Any(IsDrift))
                            other = seed;
                        break;
                    }
            Assert.Greater(other, 0UL);
            worlds = new[] { first, Make(1, true), Make(other, false), Make(other, true) };
            Assert.AreEqual(2, worlds.Count(one => HasWoodInTheWest(one.Plan.Small, one.Plan.Seed, one.Plan.Attempt)));
            Assert.AreEqual(2, worlds.Count(one => one.Plan.Small.Mirrored));
            Assert.IsTrue(worlds.Any(one => one.Plan.Small.Places.Any(IsDrift)));
        }

        private static string Name(MadeWorld made) => $"seed {made.Plan.Seed}, attempt {made.Plan.Attempt}, turned {made.Plan.Small.Mirrored}";

        private static Find Only(MadeWorld made, FindKind kind)
        {
            Find[] found = made.Plan.Finds.Where(find => find.Kind == kind).ToArray();
            Assert.AreEqual(1, found.Length, $"{Name(made)}: {kind}");
            return found[0];
        }

        // Another one is in the Lamplighter's Room.
        private static Spot LampAtTheStart(MadeWorld made) =>
            made.Plan.Finds.Single(find => find.Kind == FindKind.Lamp && find.Spot.Y == Flat + 1).Spot;

        [Test]
        public void StartPocketCrumbAndBelfryAreWhereThePlanSays()
        {
            foreach (MadeWorld made in worlds)
            {
                string of = Name(made);
                SmallPlan small = made.Plan.Small;
                Assert.AreEqual(small.Start, Only(made, FindKind.Start).Spot, of);
                Assert.IsTrue(Walker.IsStanding(made.World, small.Start), of);
                Assert.AreEqual(small.Crumb, Only(made, FindKind.Crumb).Spot, of);
                for (int y = small.CrumbPocket.Y; y <= small.CrumbPocket.Top; y++)
                    for (int x = small.CrumbPocket.X; x <= small.CrumbPocket.Right; x++)
                        Assert.AreEqual(x == small.Crumb.X && (y == 412 || y == 413) ? BlockKind.None : BlockKind.MeadowSoil,
                            made.World[new Spot(x, y)].Kind, $"{of}: the pocket at {x}, {y}");
                Assert.AreEqual(small.Belfry, made.Plan.Belfry, of);
                Assert.AreEqual(BlockKind.Frame, made.World[new Spot(small.Belfry.X, small.Belfry.Top)].Kind, of);
                int lamp = Math.Abs(LampAtTheStart(made).X - small.Start.X);
                Assert.That(lamp, Is.InRange(3, 6), of);
                // The hills stand on the new row.
                MeadowPart mill = PartOf(made.Plan, MeadowKind.MillHill);
                Assert.AreEqual(426, made.Plan.Surface[mill.X + mill.Width / 2], of);
                Assert.AreEqual(BlockKind.MeadowSoil, made.World[new Spot(mill.X + mill.Width / 2, 426)].Kind, of);
                // Under a House Oak lies no patch of stone.
                // As near to the border the snow may lie under the soil.
                int oak = small.Mirrored ? 1308 : 691;
                Assert.AreEqual(BlockKind.MeadowSoil, made.World[new Spot(oak, 407)].Kind, of);
                Assert.AreEqual(BlockKind.Stone, made.World[new Spot(oak, 406)].Kind, of);
                CollectionAssert.IsEmpty(WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Small), of);
            }
        }

        [Test]
        public void NothingIsLostOnTheWayFromTheWorldOf800()
        {
            const BindingFlags inside = BindingFlags.NonPublic | BindingFlags.Instance;
            foreach (MadeWorld made in worlds.Where(one => !one.Plan.Small.Mirrored))
            {
                string of = Name(made);
                // The same attempt, also where its deeper ground does not work out: the Meadow comes first.
                var maker = Activator.CreateInstance(typeof(WorldMaker), inside, null,
                    new object[] { made.Plan.Seed, made.Plan.Attempt, WorldRecipe.Larger }, null);
                try
                {
                    typeof(WorldMaker).GetMethod("RunSteps", inside).Invoke(maker, new object[] { null, false });
                }
                catch (TargetInvocationException)
                {
                }
                var before = (WorldPlan)typeof(WorldMaker).GetField("plan", inside).GetValue(maker);
                MeadowLayout old = MeadowGroundTests.LayoutOf(before), now = LayoutOf(made.Plan);

                Area[] Dens(WorldPlan plan) => plan.Reserved.Where(area => area.Width == 10 && area.Height == 7).ToArray();
                int ChestsInDens(WorldPlan plan) => plan.Finds.Count(find => find.Kind == FindKind.Chest && Dens(plan).Any(den => den.Contains(find.Spot)));
                int TreesIn(WorldPlan plan, MeadowLayout layout, MeadowKind kind)
                {
                    MeadowPart part = layout.Parts.Single(one => one.Kind == kind);
                    return plan.Finds.Count(find => find.Kind == FindKind.Tree && find.Spot.X >= part.X && find.Spot.X <= part.Right);
                }
                int Count(WorldPlan plan, FindKind kind) => plan.Finds.Count(find => find.Kind == kind);

                Assert.AreEqual(3, made.Plan.Houses.Count, of);
                Assert.AreEqual(before.Houses.Count, made.Plan.Houses.Count, of);
                Assert.That(Dens(made.Plan).Length, Is.InRange(3, 4), of);
                Assert.AreEqual(Dens(before).Length, Dens(made.Plan).Length, of);
                Assert.AreEqual(1, ChestsInDens(made.Plan), of);
                Assert.AreEqual(ChestsInDens(before), ChestsInDens(made.Plan), of);
                foreach (FindKind kind in new[] { FindKind.Signpost, FindKind.EmptyPlot })
                    Assert.AreEqual(Count(before, kind), Count(made.Plan, kind), $"{of}: {kind}");
                Assert.AreEqual(2, Count(made.Plan, FindKind.Signpost), of);
                Assert.AreEqual(6, TreesIn(made.Plan, now, MeadowKind.DarkWood), of);
                // How far they stand apart is drawn from one end to the other, so one more or less fits on each side of the start.
                int green = TreesIn(before, old, MeadowKind.Start);
                Assert.Greater(green, 4, of);
                Assert.That(TreesIn(made.Plan, now, MeadowKind.Start), Is.InRange(green - 2, green + 2), of);
                Assert.GreaterOrEqual(made.Plan.Finds.Where(find => find.Kind == FindKind.Tree).Sum(find => find.Size), 177, of);
            }
        }

        [Test]
        public void TheBelfryIsNeverTurned()
        {
            foreach (MadeWorld made in worlds)
            {
                string of = Name(made);
                Area belfry = made.Plan.Belfry;
                CollectionAssert.AreEqual(new[] { new Spot(7, 7), new Spot(15, 7), new Spot(24, 7) }, made.Plan.Finds
                    .Where(find => find.Kind == FindKind.Hook && belfry.Contains(find.Spot))
                    .Select(find => new Spot(find.Spot.X - belfry.X, find.Spot.Y - belfry.Y)).OrderBy(spot => spot.X), of);
                var hall = new HushHall(belfry);
                Assert.IsTrue(Walker.IsStanding(made.World, hall.Memory), of);
                Assert.IsFalse(made.Plan.Finds.Any(find => find.Spot == hall.Memory), of);
                for (int y = belfry.Y; y <= belfry.Top; y++)
                    for (int x = belfry.X; x <= belfry.Right; x++)
                        Assert.AreEqual(hall.IsProtected(new Spot(x, y)), made.World[new Spot(x, y)].Kind != BlockKind.None, $"{of}: {x}, {y}");
            }
        }

        [Test]
        public void EveryShaftOfTheSeedIsWalkedDownAndUpAlsoWhereItTurns()
        {
            int turns = 0;
            foreach (MadeWorld made in worlds)
            {
                string of = Name(made);
                World world = made.World;
                SmallPlace[] mouths = made.Plan.Small.Places.Where(place => place.Kind == SmallKind.Road && place.Bounds.Top == Flat
                    && place.Name.Contains("_shaft_")).ToArray();
                Assert.AreEqual(7, mouths.Length, of);
                int open = 0;
                foreach (SmallPlace mouth in mouths)
                {
                    string which = $"{of}: {mouth}";
                    SmallPlace foot = made.Plan.Small.Places.SingleOrDefault(place => place.Name == mouth.Name + "_foot") ?? mouth;
                    int from = mouth.Bounds.X, down = foot.Bounds.X;
                    // One column of the grass beside it, for that one that is open to the sky.
                    var whole = new Area(Math.Min(from, down) - 1, 350, Math.Abs(from - down) + 6, 74);
                    Assert.IsTrue(WorldCheck.OnFoot(world, whole, new Spot(from - 1, 421), new Spot(down + 1, 351)), which);
                    open += world[new Spot(from + 1, Flat)].Kind == BlockKind.None ? 1 : 0;
                    if (foot == mouth)
                        continue;
                    turns++;
                    int west = Math.Min(from, down), east = Math.Max(from, down) + 3;
                    for (int x = west; x <= east; x++)
                    {
                        Assert.AreNotEqual(BlockKind.None, world[new Spot(x, 402)].Kind, $"{which}: the landing at {x}");
                        for (int y = 403; y <= 405; y++)
                            Assert.IsFalse(IsWhole(world, new Spot(x, y)), $"{which}: {x}, {y}");
                    }
                    // Below the drift only its foot goes on.
                    for (int x = west; x <= east; x++)
                        Assert.AreEqual(x < down || x > down + 3, IsWhole(world, new Spot(x, 401)), $"{which}: under the drift at {x}");
                }
                // The near one, as in every World.
                Assert.AreEqual(1, open, of);
                Assert.AreEqual(BlockKind.None, world[new Spot(made.Plan.Entrances[0].X, Flat)].Kind, of);
                Assert.That(Math.Abs(made.Plan.Entrances[0].X - made.Plan.Start.X), Is.LessThanOrEqualTo(40), of);
                Assert.AreEqual(7, made.Plan.Entrances.Count, of);
            }
            Assert.Greater(turns, 0);
        }

        [Test]
        public void TheSignsStandInsideTheHouseOaks()
        {
            foreach (MadeWorld made in worlds)
            {
                string of = Name(made);
                CollectionAssert.AreEqual(made.Plan.Small.Mirrored ? new[] { new Spot(903, 421), new Spot(1306, 421) }
                    : new[] { new Spot(693, 421), new Spot(1096, 421) }, made.Plan.Finds.Where(find => find.Kind == FindKind.Signpost)
                    .Select(find => find.Spot).OrderBy(spot => spot.X), of);
                SmallPlace[] oaks = made.Plan.Small.Places.Where(place => place.Name.StartsWith("house_oak_")).ToArray();
                Assert.AreEqual(2, oaks.Length, of);
                foreach (Area oak in oaks.Select(place => place.Bounds))
                    for (int x = oak.X; x <= oak.Right; x++)
                    {
                        Assert.AreEqual(Flat, made.Plan.Surface[x], $"{of}: {x}");
                        Assert.AreEqual(BlockKind.MeadowSoil, made.World[new Spot(x, Flat)].Kind, $"{of}: {x}");
                        Assert.IsFalse(made.Plan.Finds.Any(find => find.Spot.X == x && find.Spot.Y > Flat), $"{of}: something at {x}");
                    }
            }
        }

        [Test]
        public void TheCityLiesBetweenTheMeadowAndTheCaverns()
        {
            foreach (MadeWorld made in worlds)
            {
                var objects = new WorldObjects(made.World);
                foreach (int x in new[] { made.Plan.Start.X, made.Plan.Start.X - 100, made.Plan.Start.X + 100 })
                {
                    LandKind At(int y) => LandTable.Real.At(made.World, objects, new Spot(x, y)).Land;
                    CollectionAssert.AreEqual(new[] { LandKind.Caverns, LandKind.SunkCity, LandKind.SunkCity, LandKind.LongMeadow },
                        new[] { At(269), At(270), At(409), At(411) }, $"{Name(made)}: column {x}");
                }
            }
        }

        // The columns that the stairs from a bank cut, and the first of the burrow behind them.
        private static (List<int> Cut, int Behind) StairsOf(World world, MeadowPart bank)
        {
            var cut = new List<int>();
            for (int down = 0; down <= Flat - LowestFeet; down++)
            {
                int x = MeadowGroundTests.ColumnOf(bank, bank.Width - 5 - down), feet = 407;
                while (IsWhole(world, new Spot(x, feet)))
                    feet++;
                // As high as the stair or higher, and as low as a burrow: this is one.
                if (feet >= Flat - down && feet <= 413)
                    return (cut, x);
                cut.Add(x);
            }
            Assert.Fail($"The stairs of {bank} meet no burrow.");
            return default;
        }

        // The banks whose stairs are built.
        private static MeadowPart[] OpenBanks(World world, WorldPlan plan) => LayoutOf(plan).Parts.Where(part => part.Form == MeadowForm.Burrow
            && world[new Spot(MeadowGroundTests.ColumnOf(part, part.Width - 5), Flat)].Kind == BlockKind.None).ToArray();

        [Test]
        public void TheStairsFromABankOpenOnlyTheColumnsThatTheyCut()
        {
            // Not every seed has one.
            ulong seed = Enumerable.Range(1, 60).Select(one => (ulong)one).First(one =>
            {
                (World world, WorldPlan plan) = Run(one, false);
                return OpenBanks(world, plan).Length > 0;
            });
            foreach (bool mirror in new[] { false, true })
            {
                (World world, WorldPlan plan) = Run(seed, mirror);
                MeadowPart bank = OpenBanks(world, plan)[0];
                (List<int> cut, int behind) = StairsOf(world, bank);
                string of = $"seed {seed}, turned {mirror}, {bank}: ";
                Assert.That(cut.Count, Is.InRange(7, 9), of);
                CollectionAssert.IsEmpty(WorldCheck.Failures(world, plan, WorldRecipe.Small), of);

                void Fails(int x, int y)
                {
                    var spot = new Spot(x, y);
                    Block before = world[spot];
                    Assert.IsTrue(IsWhole(world, spot), of + spot);
                    world[spot] = new Block(BlockKind.None, wall: before.Wall);
                    IReadOnlyList<string> errors = WorldCheck.Failures(world, plan, WorldRecipe.Small);
                    world[spot] = before;
                    Assert.IsTrue(errors.Any(error => error.StartsWith($"S5: the burrow at column {x} ")), $"{of}{spot}: {string.Join("; ", errors)}");
                }
                int feet = Enumerable.Range(407, 10).First(y => !IsWhole(world, new Spot(behind, y)));
                // A second hole over the burrow, one over the stairs and one under them.
                Fails(behind, feet + 4);
                Fails(cut[3], Flat);
                Fails(cut[3], 408);
            }
        }

        // The step alone: whether the attempt works out later does not matter.
        [Test]
        public void ARollingHillStandsOnTheNewRow()
        {
            const BindingFlags inside = BindingFlags.NonPublic | BindingFlags.Instance;
            SmallPlan any = worlds[0].Plan.Small;
            int hills = 0;
            for (ulong seed = 1; hills < 3 && seed < 200; seed++)
            {
                MeadowPart[] rolling = SmallLayouts.Of(seed, 0, any).Meadow.Parts.Where(part => part.Form == MeadowForm.RollingHill).ToArray();
                if (rolling.Length == 0)
                    continue;
                hills++;
                object maker = Activator.CreateInstance(typeof(WorldMaker), inside, null, new object[] { seed, 0, WorldRecipe.SmallFor(any) }, null);
                var plan = (WorldPlan)typeof(WorldMaker).GetField("plan", inside).GetValue(maker);
                plan.Surface = Enumerable.Repeat(Flat, SmallPlaces.Width).ToArray();
                typeof(WorldMaker).GetMethod("LayMeadowSurface", inside).Invoke(maker, new object[] { new Chance(seed, 0, 42) });
                foreach (MeadowPart part in rolling)
                {
                    int[] rows = Enumerable.Range(part.X, part.Width).Select(x => plan.Surface[x]).ToArray();
                    string of = $"seed {seed}: {part.X} to {part.Right}: {string.Join(" ", rows)}";
                    Assert.AreEqual((Flat, Flat), (rows[0], rows[rows.Length - 1]), of);
                    Assert.That(rows[rows.Length / 2], Is.InRange(Flat + 1, Flat + 6), of);
                    Assert.IsTrue(rows.All(row => row >= Flat), of);
                }
            }
            Assert.AreEqual(3, hills);
        }

        // One walks on over the way down in a burrow: on one floor, and on no other one beside it.
        [Test]
        public void WhereABurrowCrossesAWayDownIsItsFloorAndNoOther()
        {
            foreach (MadeWorld made in worlds.Take(2))
            {
                int from = made.Plan.Small.Mirrored ? 1131 : 865;
                string name = made.Plan.Small.Places.Single(place => place.Bounds.X == from && place.Bounds.Top == Flat).Name;
                Block Of(int x, int y) => made.World[new Spot(x, y)];
                foreach (int x in Enumerable.Range(from, 4))
                    Assert.AreEqual((BlockShape.Platform, BlockKind.None), (Of(x, 411).Shape, Of(x, 412).Kind), Name(made));
                AssertFails(made, Enumerable.Range(from, 4).Select(x => (new Spot(x, 411), BlockKind.None)).ToArray(), new[] { "S4 " + name });
                var stray = new Spot(from + 1, 412);
                made.World[stray] = new Block(BlockKind.Timber, BlockShape.Platform, WallKind.Stone);
                try
                {
                    AssertFails(made, Array.Empty<(Spot, BlockKind)>(), new[] { "S4 " + name });
                }
                finally
                {
                    made.World[stray] = new Block(BlockKind.None, wall: WallKind.Stone);
                }
            }
        }

        // Ways in are the shafts, the stairs from the banks and Crumb's pocket.
        private static HashSet<int> WaysIn(MadeWorld made)
        {
            var ways = new HashSet<int> { made.Plan.Small.Crumb.X };
            foreach (MeadowPart part in LayoutOf(made.Plan).Parts)
            {
                ways.UnionWith(MeadowGroundTests.ShaftOf(part));
                if (part.Form == MeadowForm.Burrow
                    && made.World[new Spot(MeadowGroundTests.ColumnOf(part, part.Width - 5), Flat)].Kind == BlockKind.None)
                    ways.UnionWith(StairsOf(made.World, part).Cut);
            }
            return ways;
        }

        [Test]
        public void TwoBlocksLieOverEveryBurrowUpToTheRealGround()
        {
            foreach (MadeWorld made in worlds)
            {
                HashSet<int> ways = WaysIn(made);
                MeadowLayout layout = LayoutOf(made.Plan);
                int cut = 0;
                for (int x = layout.Parts[0].X; x <= layout.Parts[layout.Parts.Count - 1].Right; x++)
                {
                    if (ways.Contains(x))
                        continue;
                    string of = $"{Name(made)}: column {x}, ground at {made.Plan.Surface[x]}";
                    int[] air = Enumerable.Range(407, made.Plan.Surface[x] - 406).Where(y => !IsWhole(made.World, new Spot(x, y))).ToArray();
                    if (air.Length == 0)
                        continue;
                    cut++;
                    Assert.That(air[0], Is.InRange(411, 413), of);
                    Assert.IsTrue(air.Length == 3 || air.Length == 5, of);
                    Assert.AreEqual(air.Length - 1, air[air.Length - 1] - air[0], of);
                    Assert.GreaterOrEqual(made.Plan.Surface[x] - air[air.Length - 1], 2, of);
                }
                Assert.Greater(cut, 40, Name(made));
            }
        }

        // Each of these is found before anybody walks, so they cost little.
        [TestCase("house_oak_west", 0, 0, BlockKind.None, "S3")]
        [TestCase("meadow_shaft_1", 1, 3, BlockKind.None, "S4")]
        [TestCase("dunes_shaft_1", 1, 4, BlockKind.Stone, "S4")]
        public void TheCheckNamesWhatIsBrokenAtAPlace(string name, int across, int up, BlockKind kind, string check)
        {
            MadeWorld made = worlds[0];
            SmallPlace place = made.Plan.Small.Places.Single(one => one.Name == name + "_foot" || one.Name == name
                && !made.Plan.Small.Places.Any(foot => foot.Name == name + "_foot"));
            AssertFails(made, new[] { (new Spot(place.Bounds.X + across, place.Bounds.Y + up), kind) }, new[] { check + " " + name });
        }

        // The second one of the Meadow is the near one.
        [TestCase("whitewood_shaft_1")]
        [TestCase("meadow_shaft_2")]
        public void AShaftWithoutItsPlatformsIsNoWayHome(string name)
        {
            MadeWorld made = worlds[0];
            SmallPlace shaft = made.Plan.Small.Places.First(place => place.Name.StartsWith(name) && place.Bounds.Y == 350);
            AssertFails(made, Enumerable.Range(shaft.Bounds.X, 4).Select(x => (new Spot(x, 380), BlockKind.None)).ToArray(), new[] { "S1 " + shaft.Name });
        }

        [Test]
        public void ADriftIsClear()
        {
            MadeWorld made = worlds.First(one => one.Plan.Small.Places.Any(IsDrift));
            SmallPlace drift = made.Plan.Small.Places.First(IsDrift);
            AssertFails(made, new[] { (new Spot(drift.Bounds.X, 403), BlockKind.Stone) }, new[] { "S1 " + drift.Name, "S4 " + drift.Name });
        }

        [Test]
        public void TheMeadowsOwnChecksAreAskedOfASmallWorldToo()
        {
            MadeWorld made = worlds[0];
            WorldPlan plan = made.Plan;
            HashSet<int> ways = WaysIn(made);
            // Over a burrow, one Block under the grass.
            int roofless = Enumerable.Range(700, 380).First(x => !ways.Contains(x) && plan.Surface[x] == Flat
                && !IsWhole(made.World, new Spot(x, 413)) && !plan.Finds.Any(find => find.Spot.X == x));
            MeadowPart house = PartOf(plan, MeadowKind.CrookedHouse), stall = PartOf(plan, MeadowKind.StallPlot);
            int lamp = plan.Finds.FindIndex(find => find.Kind == FindKind.Lamp);
            Find lit = plan.Finds[lamp];
            int ground = plan.Surface[roofless];
            AssertFails(made, new[] { (new Spot(roofless, 419), BlockKind.None) }, new[] { "S5" });
            try
            {
                // As if the ground were so low there that only one Block lay over the burrow.
                plan.Surface[roofless] = Enumerable.Range(413, 6).First(y => IsWhole(made.World, new Spot(roofless, y)));
                plan.Finds[lamp] = new Find(FindKind.Lamp, new Spot(lit.Spot.X, lit.Spot.Y - 1));
                AssertFails(made, new[]
                {
                    (new Spot(plan.Belfry.X + 12, plan.Belfry.Y + 9), BlockKind.Stone),
                    (new Spot(plan.Belfry.X, 421), BlockKind.Stone), (new Spot(plan.Belfry.X, 422), BlockKind.Stone),
                    (new Spot(plan.Belfry.X, 423), BlockKind.Stone),
                    (new Spot(house.X + 14, 424), BlockKind.Stone), (new Spot(stall.X + 17, 425), BlockKind.Stone),
                    (new Spot(plan.Small.Crumb.X + 1, 412), BlockKind.None)
                }, new[] { "C02", "C04", "C05", "C12", "C25", "C62", "C63", "S5" });
            }
            finally
            {
                plan.Finds[lamp] = lit;
                plan.Surface[roofless] = ground;
            }
        }

        [Test]
        public void AStartThatIsNotWhereThePlanSaysIsWrong()
        {
            MadeWorld made = worlds[0];
            Spot before = made.Plan.Start;
            try
            {
                // One column aside, with the lamp still beside it.
                made.Plan.Start = new Spot(before.X + (before.X - LampAtTheStart(made).X > 3 ? -1 : 1), before.Y);
                AssertFails(made, Array.Empty<(Spot, BlockKind)>(), new[] { "C02" });
            }
            finally
            {
                made.Plan.Start = before;
            }
        }

        private static void AssertFails(MadeWorld made, (Spot Spot, BlockKind Kind)[] changes, string[] checks)
        {
            Block[] before = changes.Select(change => made.World[change.Spot]).ToArray();
            try
            {
                foreach ((Spot spot, BlockKind kind) in changes)
                    made.World[spot] = new Block(kind, wall: made.World[spot].Wall);
                IReadOnlyList<string> errors = WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Small);
                foreach (string check in checks)
                    Assert.IsTrue(errors.Any(error => error.StartsWith(check)), $"{check} is missing in: {string.Join("\n", errors)}");
            }
            finally
            {
                for (int i = 0; i < changes.Length; i++)
                    made.World[changes[i].Spot] = before[i];
            }
        }
    }
}
