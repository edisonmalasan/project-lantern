using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Asks of a finished World whether it can be played: docs/sandbox/first-world-maker.md, section 3, checks C01 to
    /// C21. C22 to C24 are about many Worlds, and belong to the tests and to tools/world.py.
    /// </summary>
    public sealed partial class WorldCheck
    {
        private readonly World world;
        private readonly WorldPlan plan;
        private readonly WorldRecipe recipe;
        private readonly Walk walking, digging;
        private readonly List<string> failures = new List<string>();
        // Of the drawn pieces of the side lands: the row of the ground in each of their columns, and where their frame is.
        private readonly Dictionary<int, int> drawnSurface = new Dictionary<int, int>();
        private readonly HashSet<Spot> drawnFrame = new HashSet<Spot>();
        // The room of the Mother Lode with its frame. Empty in the first World.
        private readonly Area lode;
        // The pot in the Leaning Tower's niche: two friends reach it, one hanging from the other.
        private readonly HashSet<Spot> onlyForTwo = new HashSet<Spot>();

        /// <summary>One line for each check that failed, beginning with its number. Empty for a good World.</summary>
        public static IReadOnlyList<string> Failures(World world, WorldPlan plan, WorldRecipe recipe)
        {
            if (recipe.IsSmall)
                return SmallFailures(world, plan);
            var check = new WorldCheck(world, plan, recipe);
            check.AskAll();
            return check.failures;
        }

        private WorldCheck(World world, WorldPlan plan, WorldRecipe recipe)
        {
            this.world = world;
            this.plan = plan;
            this.recipe = recipe;
            var walker = new Walker(world, plan.Finds);
            walking = walker.From(plan.Start, digs: false);
            digging = walker.From(plan.Start, digs: true);
            if (IsLarger)
            {
                stallPlot = WorldMaker.StallPlotIn(PartOf(MeadowKind.StallPlot), recipe.FlatRow);
                crookedHouse = WorldMaker.CrookedHouseIn(PartOf(MeadowKind.CrookedHouse), recipe.FlatRow);
            }
            if (IsLarger)
            {
                foreach ((_, SidePart part, SideDrawing drawing, int x, int i) in WorldMaker.DrawnColumns(SidesThere()))
                {
                    drawnSurface.Add(x, recipe.FlatRow + drawing.SurfaceAt(i));
                    for (int rise = drawing.Low; rise <= drawing.High; rise++)
                    {
                        if (drawing.At(i, rise) == 'E')
                            drawnFrame.Add(new Spot(x, recipe.FlatRow + rise));
                        if (drawing.At(i, rise) == 'p' && part.Kind == SideKind.LeaningTower)
                            onlyForTwo.Add(new Spot(x, recipe.FlatRow + rise));
                    }
                }
                if (plan.Chambers.Find(chamber => chamber.Kind == ChamberKind.MotherLode) is Chamber cave)
                {
                    GreatPlace place = GreatPlace.Of(new[] { cave }, isFlipped: false, recipe.SlotColumns);
                    lode = place.Whole;
                    // Its frame is the same either way round.
                    foreach ((Spot spot, char letter) in place.Cells())
                        if (letter == 'E')
                            drawnFrame.Add(spot);
                }
            }
        }

        private void AskAll()
        {
            Ask("C01", Edge());
            Ask("C02", StartAndLamp());
            Ask("C03", Counts());
            Ask("C04", WayToTheBelfry());
            Ask("C05", WaysToFinds());
            Ask("C06", WayToTheStreetLamp());
            Ask("C07", BrassNearTheStart());
            Ask("C08", RubbleOnGround());
            Ask("C09", digging.Trap is Spot trap ? $"no way back from {trap}" : null);
            if (!recipe.IsFull)
                return;
            Ask("C10", SurfaceLine());
            Ask("C11", FlatStart());
            Ask("C12", BelfryAsDrawn());
            Ask("C13", HardGroundOnlyBelow());
            Ask("C14", OreAmounts());
            Ask("C15", ChamberSizes());
            Ask("C16", WaysToFloorsAndLedges());
            Ask("C17", RoofsOfChambers());
            Ask("C18", FirstThingsNear());
            Ask("C19", EntranceNear());
            Ask("C20", RoomForMobs());
            Ask("C21", CutCorners());
            if (IsLarger)
                AskOfALargerWorld();
        }

        private void Ask(string number, string fault)
        {
            if (fault != null)
                failures.Add($"{number}: {fault}");
        }

        // Each question below gives what is wrong, or null.

        private IEnumerable<Spot> Spots => SpotsOf(new Area(0, 0, world.Width, world.Height));

        private static IEnumerable<Spot> SpotsOf(Area area)
        {
            for (int y = area.Y; y <= area.Top; y++)
                for (int x = area.X; x <= area.Right; x++)
                    yield return new Spot(x, y);
        }

        private BlockKind At(int x, int y) => world[new Spot(x, y)].Kind;
        private int FromStart(int x) => Math.Abs(x - plan.Start.X);
        private IEnumerable<Find> FindsOf(FindKind kind) => plan.Finds.Where(find => find.Kind == kind);
        private IEnumerable<Chamber> OpenChambers => plan.Chambers.Where(chamber => !chamber.IsSmallRoom);

        private string Edge()
        {
            foreach (Spot spot in Spots)
            {
                bool isEdge = spot.X < recipe.Edge || spot.X >= world.Width - recipe.Edge || spot.Y < recipe.Edge;
                bool isFrame = world[spot].Kind == BlockKind.Frame;
                if (isEdge && !isFrame)
                    return $"the edge is open at {spot}";
                if (!isEdge && isFrame && !plan.Belfry.Contains(spot) && !crookedHouse.Contains(spot) && !drawnFrame.Contains(spot))
                    return $"a frame at {spot}, where none belongs";
            }
            return null;
        }

        private string StartAndLamp()
        {
            if (FindsOf(FindKind.Start).Count() != 1 || !Walker.IsStanding(world, plan.Start))
                return "nobody can stand at the start";
            bool hasLamp = FindsOf(FindKind.Lamp).Any(lamp => lamp.Spot.Y == plan.Start.Y && recipe.LampFromStart.Contains(FromStart(lamp.Spot.X)));
            return hasLamp ? null : "no lit lamp beside the start";
        }

        private string Counts()
        {
            foreach (KeyValuePair<FindKind, Amount> wanted in recipe.Finds)
            {
                // Of a larger World's trees only the timber counts: C65.
                if (IsLarger && wanted.Key == FindKind.Tree)
                    continue;
                int count = FindsOf(wanted.Key).Count();
                // So many lampcaps in each Cellar.
                int times = wanted.Key == FindKind.Lampcap ? recipe.Cellars : 1;
                if (count < wanted.Value.Least * times || count > wanted.Value.Most * times)
                    return $"{count} of {wanted.Key}, not {wanted.Value}";
            }
            return null;
        }

        private string WayToTheBelfry()
        {
            if (!walking.ReachesAndReturns(plan.BelfryFloor))
                return "no way into the Belfry and back";
            if (recipe.IsFull)
                foreach (int door in new[] { plan.Belfry.X, plan.Belfry.Right })
                    if (!walking.ReachesAndReturns(new Spot(door, plan.BelfryFloor.Y)))
                        return $"no way through the door at column {door}";
            return null;
        }

        private string WaysToFinds()
        {
            var taken = new HashSet<Spot>();
            foreach (Find find in plan.Finds)
                foreach (Spot spot in SpotsOf(new Area(find.Spot.X, find.Spot.Y, 1, find.Size)))
                {
                    if (find.Kind != FindKind.StreetLamp && world[spot].IsSolid)
                        return $"{find} is inside a Block";
                    if (!taken.Add(spot))
                        return $"{find} is where something else is";
                }
            foreach (Find find in plan.Finds)
                if (find.Kind != FindKind.StreetLamp && find.Kind != FindKind.Hook && !IsHidden(find.Kind) && !IsAtHand(find) && !IsUnderClearIce(find) && !onlyForTwo.Contains(find.Spot))
                    return $"no way to {find} and back";
            return null;
        }

        // C63 and C64 ask for the way to these.
        private static bool IsHidden(FindKind kind) => kind == FindKind.Crumb || kind == FindKind.Peg;

        // Only the Summer Beetle's warmth opens it. Then one drops in and climbs out again.
        private bool IsUnderClearIce(Find find)
        {
            const int DeepestNiche = 3;
            for (int up = 1; up <= DeepestNiche; up++)
            {
                var over = new Spot(find.Spot.X, find.Spot.Y + up);
                if (world[over].Kind != BlockKind.None)
                    return world[over].Kind == BlockKind.ClearIce && walking.ReachesAndReturns(new Spot(over.X, over.Y + 1));
            }
            return false;
        }

        /// <summary>The walker stands at most one column away, in the same row or the one below, and comes home again.</summary>
        private bool IsAtHand(Find find)
        {
            for (int across = -1; across <= 1; across++)
                for (int down = 0; down <= 1; down++)
                    if (walking.ReachesAndReturns(new Spot(find.Spot.X + across, find.Spot.Y - down)))
                        return true;
            return false;
        }

        private string WayToTheStreetLamp()
        {
            foreach (Find lamp in FindsOf(FindKind.StreetLamp))
                if (!SpotsOf(new Area(lamp.Spot.X, lamp.Spot.Y, 1, 1).Around(1)).Any(digging.ReachesAndReturns))
                    return $"nobody can dig to {lamp} and back";
            return null;
        }

        private string BrassNearTheStart()
        {
            int near = Spots.Count(spot => world[spot].Kind == BlockKind.BrassOre && FromStart(spot.X) <= recipe.BrassNearColumns);
            return near >= recipe.BrassNear ? null : $"only {near} brass near the start";
        }

        private string RubbleOnGround()
        {
            foreach (Spot spot in Spots)
                if (world[spot].Kind == BlockKind.Rubble && !world[new Spot(spot.X, spot.Y - 1)].IsSolid)
                    return $"nothing under the rubble at {spot}";
            return null;
        }

        private string SurfaceLine()
        {
            for (int x = 0; x < world.Width; x++)
                if (drawnSurface.TryGetValue(x, out int drawn) ? plan.Surface[x] != drawn
                    : !recipe.SurfaceRows.Contains(plan.Surface[x])
                        // Every piece begins as high as the ground beside it, but for the cliffs at Neverback's run.
                        || x > 0 && !drawnSurface.ContainsKey(x - 1) && Math.Abs(plan.Surface[x] - plan.Surface[x - 1]) > recipe.SteepestStep)
                    return $"the ground at column {x} is too high, too low or too steep";
            return null;
        }

        private string FlatStart()
        {
            for (int x = recipe.StartFlat.Least; x <= recipe.StartFlat.Most; x++)
            {
                if (plan.Surface[x] != recipe.FlatRow)
                    return $"the start is not flat at column {x}";
                for (int up = 1; up <= recipe.StartSky; up++)
                    if (world[new Spot(x, recipe.FlatRow + up)].IsSolid)
                        return $"something solid over the start, at column {x}";
            }
            return null;
        }

        private string BelfryAsDrawn()
        {
            Area belfry = plan.Belfry;
            foreach (Spot spot in SpotsOf(new Area(belfry.X, belfry.Y, BelfryDrawing.Width, BelfryDrawing.Height)))
            {
                Block block = world[spot];
                char found = block.Kind == BlockKind.Frame ? '='
                    : block.Shape == BlockShape.Platform ? '-'
                    : block.Kind != BlockKind.None ? '?'
                    : FindsOf(FindKind.Hook).Any(hook => hook.Spot == spot) ? 'o' : '.';
                if (found != BelfryDrawing.At(spot.X - belfry.X, spot.Y - belfry.Y))
                    return $"the Belfry is not as drawn at {spot}";
            }
            int wall = belfry.X > plan.Start.X ? belfry.X - plan.Start.X : plan.Start.X - belfry.Right;
            // Mirrored in an even width it stands one further from the start.
            if (IsLarger && !recipe.IsSmall && belfry.X < plan.Start.X)
                wall--;
            return belfry.Y == recipe.FlatRow - 1 && recipe.BelfryFromStart.Contains(wall) ? null : $"the Belfry stands {wall} from the start";
        }

        private string HardGroundOnlyBelow()
        {
            foreach (Spot spot in Spots)
                if (spot.Y > recipe.HardBandRows.Most && (world[spot].Kind == BlockKind.HardStone || world[spot].Kind == BlockKind.ColdIronOre))
                    return $"hard ground at {spot}";
            return null;
        }

        private string OreAmounts()
        {
            // What the Mother Lode has comes on top.
            int brass = Spots.Count(spot => world[spot].Kind == BlockKind.BrassOre && !lode.Contains(spot));
            int iron = Spots.Count(spot => world[spot].Kind == BlockKind.ColdIronOre);
            return recipe.Brass.Contains(brass) && recipe.ColdIron.Contains(iron) ? null : $"{brass} brass and {iron} cold iron";
        }

        private string ChamberSizes()
        {
            int wanted = recipe.SlotRows.Length * recipe.SlotColumns - recipe.Cellars - 1;
            // The Mother Lode is under one, in place of none.
            int there = OpenChambers.Count(chamber => chamber.Kind != ChamberKind.MotherLode);
            if (there != wanted)
                return $"{there} chambers, not {wanted}";
            foreach (Chamber chamber in OpenChambers)
            {
                // C67 holds it to its drawing.
                if (chamber.IsGreatPlace)
                    continue;
                Area inside = chamber.Inside;
                int slot = recipe.FirstSlot + chamber.Slot * recipe.SlotWidth;
                int row = recipe.SlotRowOf(chamber);
                if (!recipe.ChamberWidth.Contains(inside.Width) || !recipe.ChamberHeight.Contains(inside.Height)
                    || inside.X < slot + recipe.SlotMargin || inside.Right >= slot + recipe.SlotWidth - recipe.SlotMargin
                    || row < 0 || inside.Top > recipe.SlotRows[row].Most)
                    return $"the chamber {inside} has a wrong size or place";
            }
            return null;
        }

        private string WaysToFloorsAndLedges()
        {
            foreach (Chamber chamber in plan.Chambers)
            {
                // The upper chambers of the Great Cave are over the lower ones.
                int floors = chamber.Kind == ChamberKind.GreatCave && plan.Chambers.Exists(other => other.Kind == ChamberKind.GreatCave && other.Floor < chamber.Floor)
                    ? 0 : chamber.Inside.Width;
                IEnumerable<Spot> floor = Enumerable.Range(chamber.Inside.X, floors).Select(x => FloorOf(chamber, x));
                foreach (Spot spot in chamber.Ledges.Where(ledge => !IsAnIsland(chamber, ledge)).SelectMany(SpotsOf).Concat(floor))
                    if (!walking.ReachesAndReturns(new Spot(spot.X, spot.Y + 1)))
                        return $"no way to stand on {spot} and back";
            }
            return null;
        }

        // One of the four in the middle of the Great Cave. They catch who falls off its line of hooks, and the walker does not go
        // from hook to hook. From there it is only down to the floor.
        private bool IsAnIsland(Chamber chamber, Area ledge)
        {
            if (chamber.Kind != ChamberKind.GreatCave)
                return false;
            // The stair at each side wall.
            const int StairWidth = 10;
            List<Chamber> cave = plan.Chambers.FindAll(one => one.Kind == ChamberKind.GreatCave);
            return ledge.X - cave.Min(one => one.Inside.X) >= StairWidth && cave.Max(one => one.Inside.Right) - ledge.Right >= StairWidth;
        }

        // The Block one stands on in a column of a chamber: on top of what stands on its floor, or in a dip.
        private Spot FloorOf(Chamber chamber, int x)
        {
            const int DeepestDip = 4;
            int y = chamber.Floor - 1;
            // Only a kind puts something there.
            if (chamber.Kind == ChamberKind.None)
                return new Spot(x, y);
            while (y < chamber.Inside.Top && world[new Spot(x, y + 1)].IsSolid)
                y++;
            while (y > chamber.Floor - 1 - DeepestDip && !world[new Spot(x, y)].CarriesFeet)
                y--;
            return new Spot(x, y);
        }

        // Stone, or the firm ground of a side land. No ore, which somebody takes out.
        private static bool IsRoof(BlockKind kind) =>
            kind == BlockKind.Stone || kind == BlockKind.FrozenSoil || kind == BlockKind.Ice || kind == BlockKind.Sandstone;

        private string RoofsOfChambers()
        {
            foreach (Chamber chamber in plan.Chambers.Where(chamber => !chamber.IsGreatPlace))
                foreach (Spot spot in SpotsOf(new Area(chamber.Inside.X, chamber.Inside.Top + 1, chamber.Inside.Width, 2)))
                    if (!IsRoof(world[spot].Kind) && !plan.Ways.Exists(way => way.Space.Contains(spot)))
                        return $"the roof over {chamber.Inside} is not whole at {spot}";
            return null;
        }

        private string FirstThingsNear()
        {
            int Near(FindKind kind) => FindsOf(kind).Where(find => FromStart(find.Spot.X) <= recipe.NearColumns && IsAtHand(find)).Sum(find => find.Size);
            int timber = Near(FindKind.Tree), heaps = Near(FindKind.ScrapHeap), glowbuds = Near(FindKind.Glowbud);
            return timber >= recipe.TreeCellsNear && heaps >= recipe.HeapsNear && glowbuds >= recipe.GlowbudsNear ? null
                : $"near the start are only {timber} timber, {heaps} Scrap heaps and {glowbuds} glowbuds";
        }

        private string EntranceNear()
        {
            foreach (Area entrance in plan.Entrances)
                if (recipe.EntranceFromStart.Contains(FromStart(entrance.X)) && recipe.EntranceFromStart.Contains(FromStart(entrance.Right))
                    && !SpotsOf(entrance).Any(spot => world[spot].IsSolid))
                    return null;
            return "no entrance near the start";
        }

        private string RoomForMobs()
        {
            int stretches = plan.MobStretches.Count(stretch => stretch.Width >= recipe.MobStretchWidth.Least
                && FromStart(stretch.X) > recipe.MobStretchFromStart && FromStart(stretch.Right) > recipe.MobStretchFromStart
                && Enumerable.Range(stretch.X, stretch.Width).All(x => plan.Surface[x] == stretch.Y));
            int beds = plan.SiltBeds.Count(bed => bed.Width >= recipe.SiltWidth.Least && bed.Height >= recipe.SiltDepth
                && SpotsOf(bed).All(spot => world[spot].Kind == BlockKind.Silt));
            int pipes = FindsOf(FindKind.PipeMouth).Count();
            int chambers = plan.Chambers.Count(chamber => FindsOf(FindKind.PipeMouth).Any(pipe => chamber.Inside.Around(1).Contains(pipe.Spot)));
            return stretches >= recipe.MobStretches && beds >= recipe.SiltBeds.Least
                && pipes >= recipe.Finds[FindKind.PipeMouth].Least && chambers >= recipe.PipeChambers.Least ? null
                : $"room for Mobs: {stretches} stretches, {beds} silt beds, {pipes} pipe mouths in {chambers} chambers";
        }

        private string CutCorners()
        {
            foreach (Spot spot in Spots)
            {
                Block block = world[spot];
                if (block.Shape == BlockShape.Platform)
                    continue;
                BlockShape corner = Slopes.IsNatural(block.Kind) ? Slopes.ShapeAt(world, spot, recipe.FloorSlopes) : BlockShape.Full;
                // Only a corner needs the long question.
                if (corner != BlockShape.Full && (plan.Reserved.Exists(place => place.Contains(spot))
                    || plan.Small != null && plan.Small.Places.Any(place => place.Bounds.Contains(spot))))
                    corner = BlockShape.Full;
                if (block.Shape != corner)
                    return $"the corner at {spot} is cut wrongly";
            }
            return null;
        }
    }
}
