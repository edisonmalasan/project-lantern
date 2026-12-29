using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The 800 x 240 World so far: slice 2b-1 of docs/sandbox/ticket-lands-maker.md, its size, its areas and the places
    /// that stand whatever is built in it later. The numbers are those of first-world-maker.md, section 11.
    /// </summary>
    public sealed class LargerWorldTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 25, 20, 30, 0, DateTimeKind.Utc);
        private static readonly Guid Harbour = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");

        private static readonly Area Pocket = new Area(397, 180, 7, 7), StartZone = new Area(394, 190, 13, 16);
        private static readonly Spot Crumb = new Spot(400, 182), Above = new Spot(400, 183);

        private static MadeWorld Make(int seed) => WorldMaker.Make((ulong)seed, WorldRecipe.Larger);

        private static IEnumerable<Spot> SpotsOf(Area area)
        {
            for (int x = area.X; x <= area.Right; x++)
                for (int y = area.Y; y <= area.Top; y++)
                    yield return new Spot(x, y);
        }

        private static Spot Only(WorldPlan plan, FindKind kind) => plan.Finds.Single(find => find.Kind == kind).Spot;

        // What every one of them must be. Returns whether its Belfry is to the left.
        private static bool Check(int seed)
        {
            MadeWorld made = Make(seed);
            string of = $"seed {seed}";
            CollectionAssert.IsEmpty(made.Faults, of);
            CollectionAssert.IsEmpty(made.Failures, of);
            World world = made.World;
            WorldPlan plan = made.Plan;
            Assert.AreEqual("800 x 240", $"{world.Width} x {world.Height}", of);

            // For the Belfry to the left a place at x, w wide, stands at 800 - x - w.
            bool left = plan.Belfry.X < 400;
            Assert.AreEqual(new Area(left ? 278 : 490, 189, 32, 17).ToString(), plan.Belfry.ToString(), of);
            Assert.AreEqual(new Spot(plan.Belfry.X + 16, 191), plan.BelfryFloor, of);

            Assert.AreEqual(new Spot(400, 191), plan.Start, of);
            Assert.AreEqual(plan.Start, Only(plan, FindKind.Start), of);
            // The other lit one is in the Lamplighter's Room.
            Spot lamp = plan.Finds.Single(find => find.Kind == FindKind.Lamp && find.Spot.Y == 191).Spot;
            // To the other side than the Belfry.
            Assert.That((lamp.X - 400) * (left ? 1 : -1), Is.InRange(3, 6), of);

            Assert.AreEqual(Crumb, Only(plan, FindKind.Crumb), of);
            foreach (Area area in new[] { plan.Belfry, StartZone, Pocket })
                CollectionAssert.Contains(plan.Reserved.Select(one => one.ToString()), area.ToString(), of);

            // What stands in the Long Meadow is MeadowPlacesTests', what stands at the sides is SidePiecesTests' and SidePlantsTests', and the
            // chambers below row 177 are CityChambersTests'.
            var atTheSides = new[]
            {
                FindKind.ScrapHeap, FindKind.Hook, FindKind.Pot, FindKind.Chest,
                FindKind.Fir, FindKind.Palm, FindKind.Cactus, FindKind.FrostMint, FindKind.Saltwort
            };
            foreach (Find find in plan.Finds)
                if (find.Spot.Y >= 177 && !atTheSides.Contains(find.Kind))
                    Assert.That(find.Spot.X, Is.InRange(208, 591), $"{of}: {find}");

            CheckGround(world, plan, of);

            // The lowest dry ground, a ditch of the Meadow where it has one.
            Assert.AreEqual(plan.Surface.Min() + 1, world.SkyFrom, of);
            Assert.AreEqual(plan.Surface.Min() + 1, world.LowestGround, of);
            Assert.AreEqual($"SunkCity (208, 80) to (591, 176); SunkCity {plan.Belfry}", string.Join("; ", world.FixedPlaces), of);
            return left;
        }

        private static void CheckGround(World world, WorldPlan plan, string of)
        {
            // The pieces of the side lands stand in columns 14 to 199, and as far from the other end.
            Assert.IsTrue(Enumerable.Range(0, 800).All(x => x >= 14 && x < 200 || x >= 208 && x < 592 || x >= 600 && x < 786 || plan.Surface[x] == 190), of);
            Assert.IsTrue(plan.LayerBorder.All(row => row >= 157 && row <= 163), of);
            // Chambers with a notch here and there in their side walls, and the ways between them.
            var cut = new HashSet<Spot>(plan.Chambers.SelectMany(chamber => SpotsOf(chamber.Inside.Around(1, 0)))
                .Concat(plan.Ways.SelectMany(way => SpotsOf(way.Space)))
                // The basins of a dry lake are up to 3 deep.
                .Concat(plan.Chambers.Where(chamber => chamber.Kind == ChamberKind.DryLake)
                    .SelectMany(chamber => SpotsOf(new Area(chamber.Inside.X, chamber.Floor - 3, chamber.Inside.Width, 3))))
                // Peg's cellar, which CityChambersTests knows.
                .Concat(plan.Reserved.Where(area => area.Width == 12 && area.Height == 8).SelectMany(SpotsOf)));
            cut.UnionWith(GreatPlacesTests.WholesOf(world, plan).SelectMany(SpotsOf));
            string wrong = null;
            foreach (Spot spot in SpotsOf(new Area(0, 0, 800, 240)))
            {
                // The ground of the Meadow is MeadowGroundTests', but for Crumb's pocket.
                bool isMeadow = spot.X >= 208 && spot.X <= 591 && spot.Y >= 177;
                // The sides and their borders are SideGroundTests'.
                bool isSide = (spot.X < 216 || spot.X >= 584) && spot.X >= 2 && spot.X < 798 && spot.Y >= 108 && spot.Y <= 190;
                bool isPiece = spot.Y > 190 && (spot.X >= 14 && spot.X < 200 || spot.X >= 600 && spot.X < 786);
                if (isSide || isPiece || plan.Belfry.Contains(spot) || isMeadow && !Pocket.Contains(spot) || cut.Contains(spot))
                    continue;
                Block block = world[spot];
                // Loose ground and ores in the stone are CityGroundTests'.
                BlockKind kind = block.Kind == BlockKind.Silt || block.Kind == BlockKind.Rubble || block.Kind == BlockKind.BrassOre ? BlockKind.Stone
                    : block.Kind == BlockKind.ColdIronOre ? BlockKind.HardStone : block.Kind;
                bool isEdge = spot.X < 2 || spot.X >= 798 || spot.Y < 2;
                bool fits = isEdge ? block.Kind == BlockKind.Frame
                    : spot.Y > 190 ? block.Kind == BlockKind.None && block.Wall == WallKind.None
                    : block.Wall == WallKind.Stone && (spot.Equals(Crumb) || spot.Equals(Above) ? block.Kind == BlockKind.None
                        : Pocket.Contains(spot) ? block.Kind == BlockKind.MeadowSoil
                        // The hard band is 30 to 38, column by column.
                        : spot.Y <= 30 ? kind == BlockKind.HardStone
                        : spot.Y > 38 ? kind == BlockKind.Stone
                        : kind == BlockKind.HardStone || kind == BlockKind.Stone);
                // A corner of a ceiling may be cut: CityChecksTests.
                bool isCorner = block.Shape == BlockShape.CeilingRisesLeft || block.Shape == BlockShape.CeilingRisesRight;
                if (!fits || block.Shape != BlockShape.Full && !isCorner)
                {
                    wrong = $"{of}: {block.Kind}, wall {block.Wall}, {block.Shape} at {spot}";
                    break;
                }
            }
            Assert.IsNull(wrong);
        }

        [Test]
        public void SeedsOneToAHundredHaveTheirPlacesWhereTheSheetSays()
        {
            int left = Enumerable.Range(1, 100).Count(Check);
            // The seed draws the side.
            Assert.That(left, Is.InRange(25, 75));
        }

        [Test]
        public void TheBelfryIsTheSameAsInTheFirstWorld()
        {
            MadeWorld first = WorldMaker.Make(1, WorldRecipe.First), larger = Make(1);
            string Drawn(MadeWorld made)
            {
                Area belfry = made.Plan.Belfry;
                return string.Join(" ", SpotsOf(belfry).Select(spot =>
                {
                    bool isHook = made.Plan.Finds.Any(find => find.Kind == FindKind.Hook && find.Spot.Equals(spot));
                    return $"{made.World[spot].Kind}{made.World[spot].Shape}{(isHook ? " hook" : "")}";
                }));
            }

            Assert.AreEqual(Drawn(first), Drawn(larger));
        }

        // As in MadeWorldTests: these numbers may change only when a change is meant to change the Worlds of this size.
        [TestCase(1, 12066814982679486086ul)]
        [TestCase(7, 9245137527595401699ul)]
        [TestCase(42, 13529727243722617263ul)]
        public void TheSameSeedGivesTheSameLargerWorldForEver(int seed, ulong expected) =>
            Assert.AreEqual(expected, Make(seed).CheckNumber());

        [Test]
        public void TheSameSeedGivesTheSameWorld() => Assert.AreEqual(Make(7).CheckNumber(), Make(7).CheckNumber());

        [Test]
        public void TheMeadowTheCityAndTheBelfryAreTheLandsOfTheSheet()
        {
            MadeWorld made = Make(1);
            var objects = WorldObjects.Of(made.World, made.Plan);
            LandHere At(Spot spot) => LandTable.Real.At(made.World, objects, spot);

            Assert.AreEqual(new LandHere(LandKind.LongMeadow), At(made.Plan.Start));
            // Below the ground it takes the meadow soil to be one.
            Assert.AreEqual(new LandHere(LandKind.LongMeadow), At(Crumb));
            Assert.AreEqual(new LandHere(LandKind.SunkCity), At(new Spot(400, 176)));
            Assert.AreEqual(new LandHere(LandKind.SunkCity), At(made.Plan.BelfryFloor));
        }

        [Test]
        public void ItsFactsAndCrumbSurviveSavingAndOpening()
        {
            MadeWorld made = Make(1);
            var disk = new PretendDisk();
            new Saves(disk).Save(new SavedWorld(Harbour, "Old Harbour", made), Evening);
            SavedWorld opened = new Saves(disk).OpenWorld(Harbour).It;

            string Facts(World world) => $"{world.Width} x {world.Height}, {world.SkyFrom}, {world.LowestGround}: {string.Join("; ", world.FixedPlaces)}";
            int ground = made.Plan.Surface.Min() + 1;
            Assert.AreEqual($"800 x 240, {ground}, {ground}: SunkCity (208, 80) to (591, 176); SunkCity {made.Plan.Belfry}", Facts(opened.World));
            Assert.AreEqual(Facts(opened.World), Facts(World.FromFacts(opened.World.PackFacts())));
            Assert.AreEqual(Crumb, Only(opened.Plan, FindKind.Crumb));
            Assert.AreEqual((ResidentAct.Stopped, Crumb), (opened.Residents.Crumb.Value.Act, opened.Residents.Crumb.Value.Feet));
            Assert.AreEqual(ObjectKind.Crumb, opened.Objects[Crumb]?.Kind);
            Assert.AreSame(opened.Objects[Crumb], opened.Objects[Above], "Crumb is two high.");
            Assert.IsTrue(opened.Objects.IsProtected(new Spot(400, 181)), "Nobody digs the ground from under Crumb.");
            // Everything that lies or grows in it, firs and cacti too.
            CollectionAssert.AreEqual(made.Plan.Finds.Select(find => find.ToString()), opened.Plan.Finds.Select(find => find.ToString()));
            Assert.AreEqual(((SmallPlan)null, (SmallPlan)null), (made.Plan.Small, opened.Plan.Small), "only a Small World has that");
        }
    }
}
