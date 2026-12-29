using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // What only a larger World is asked: docs/sandbox/first-world-maker.md, section 11, checks C25 and C62 to C65, and
    // docs/sandbox/ticket-lands-maker.md, slice 2b-5: C66. C67 is for docs/sandbox/ticket-great-places.md.
    public sealed partial class WorldCheck
    {
        // Of the larger World, else empty.
        private readonly Area stallPlot, crookedHouse;

        private bool IsLarger => recipe.Areas.Length > 0;

        private MeadowPart PartOf(MeadowKind kind) => MeadowThere().Parts.Single(part => part.Kind == kind);

        private MeadowLayout MeadowThere()
        {
            if (recipe.IsSmall)
                return SmallLayouts.Of(plan.Seed, plan.Attempt, plan.Small).Meadow;
            MeadowLayout layout = MeadowLayout.Draw(plan.Seed, plan.Attempt);
            if (plan.Belfry.X < plan.Start.X)
                layout = layout.Mirrored();
            return layout;
        }

        private IReadOnlyList<SideLayout> SidesThere() =>
            recipe.IsSmall ? SmallLayouts.Of(plan.Seed, plan.Attempt, plan.Small).Sides : SideLayout.Draw(plan.Seed, plan.Attempt);

        private void AskOfALargerWorld()
        {
            Ask("C25", StallPlot());
            Ask("C62", CrookedHouse());
            Ask("C63", WayToCrumb());
            Ask("C64", WayToPeg());
            Ask("C65", EnoughForFour());
            Ask("C66", LandsHold());
            Ask("C67", GreatPlacesAsDrawn());
        }

        private string GreatPlacesAsDrawn()
        {
            if (recipe.IsSmall)
                return Array.Find(GreatPlace.Of(plan.Small, plan.Seed, plan.Attempt), place => !IsAsDrawn(place)) is GreatPlace wrong
                    ? $"{wrong.Kind} at {wrong.Whole} is not as drawn" : null;
            foreach ((ChamberKind kind, int parts) in GreatPlace.All)
            {
                List<Chamber> found = plan.Chambers.FindAll(chamber => chamber.Kind == kind);
                if (found.Count != parts)
                    return $"{found.Count} of {kind}, not {parts}";
                if (!IsAsDrawn(GreatPlace.Of(found, isFlipped: false, recipe.SlotColumns)) && !IsAsDrawn(GreatPlace.Of(found, isFlipped: true, recipe.SlotColumns)))
                    return $"{kind} at {found[0].Inside} is not as drawn";
            }
            return null;
        }

        // But for the ways that lead into it. In a Small World that is a lift or a shaft: a whole road would excuse everything.
        private bool IsAsDrawn(GreatPlace place)
        {
            foreach ((Spot spot, char letter) in place.Cells())
            {
                if (WorldMaker.FindOf(letter) is FindKind find && !plan.Finds.Exists(one => one.Kind == find && one.Spot == spot))
                    return false;
                if (recipe.IsSmall ? place.WayIn?.Contains(spot) == true : plan.Ways.Exists(way => way.Space.Contains(spot)))
                    continue;
                // In a place its Platforms are laid like ledges, of plain Timber.
                Block block = world[spot];
                bool isPlatform = letter == '-';
                if (block.Shape != (isPlatform ? BlockShape.Platform : BlockShape.Full) || block.Kind != (isPlatform ? BlockKind.Timber : WorldMaker.KindOf(letter)))
                    return false;
            }
            return true;
        }

        // Wherever somebody stands in a land, and not close to the next one, it is that land. In the sides from the road's row
        // up, in the Meadow from its burrows up. The lands of a Small World that have no ground of their own yet are not asked.
        private string LandsHold()
        {
            // What the maker puts in counts for no land, only its Blocks do.
            var objects = new WorldObjects(world);
            IReadOnlyList<SideLayout> sides = SidesThere();
            foreach (LandArea area in recipe.Areas)
            {
                bool isMeadow = area.Columns.Contains(plan.Start.X);
                SideLayout there = sides.FirstOrDefault(side => area.Columns.Contains(side.Parts[0].X));
                if (!isMeadow && there == null)
                    continue;
                LandKind land = isMeadow ? LandKind.LongMeadow : there.Land == SideLand.Whitewood ? LandKind.Whitewood : LandKind.SingingDunes;
                // At the ends of the World no other land is near.
                int from = area.Columns.Least > recipe.Edge ? area.Columns.Least + recipe.LandHoldsFrom : area.Columns.Least;
                int to = area.Columns.Most < world.Width - recipe.Edge - 1 ? area.Columns.Most - recipe.LandHoldsFrom : area.Columns.Most;
                int lowest = isMeadow ? recipe.BurrowRows.Least : recipe.RoadRow;
                foreach (Spot spot in SpotsOf(new Area(from, lowest, to - from + 1, world.Height - lowest)))
                    if (Walker.IsStanding(world, spot) && LandTable.WithoutCounting(world, spot) == null && !LandTable.Real.Holds(world, objects, spot, land, out int count))
                        return $"{spot} should be {land}, but is {LandTable.Real.At(world, objects, spot).Land} with {count} Blocks of it";
            }
            return null;
        }

        private string StallPlot()
        {
            foreach (Spot spot in SpotsOf(stallPlot))
                if (spot.Y == recipe.FlatRow ? !world[spot].IsSolid || plan.Surface[spot.X] != recipe.FlatRow : world[spot].Kind != BlockKind.None)
                    return $"the plot of the stall is not free at {spot}";
            foreach (Find find in plan.Finds)
                if (SpotsOf(new Area(find.Spot.X, find.Spot.Y, 1, find.Size)).Any(stallPlot.Contains))
                    return $"{find} is on the plot of the stall";
            return null;
        }

        private string CrookedHouse()
        {
            string[] drawing = MeadowDrawings.CrookedHouse;
            foreach (Spot spot in SpotsOf(crookedHouse))
            {
                char drawn = drawing[crookedHouse.Top - spot.Y][spot.X - crookedHouse.X];
                bool isHook = FindsOf(FindKind.Hook).Any(hook => hook.Spot == spot);
                if (world[spot].Kind != (drawn == '=' ? BlockKind.Frame : BlockKind.None) || isHook != (drawn == 'o'))
                    return $"the crooked house is not as drawn at {spot}";
            }
            foreach (int door in new[] { crookedHouse.X, crookedHouse.Right })
                if (!walking.ReachesAndReturns(new Spot(door, recipe.FlatRow + 1)))
                    return $"no way through the door of the crooked house at column {door}";
            return null;
        }

        private string WayToCrumb()
        {
            Find[] crumbs = FindsOf(FindKind.Crumb).ToArray();
            if (crumbs.Length != 1 || crumbs[0].Spot != recipe.Crumb)
                return $"{crumbs.Length} of Crumb, or in a wrong place";
            var room = new Area(recipe.Crumb.X, recipe.Crumb.Y, 1, 2);
            foreach (Spot spot in SpotsOf(recipe.CrumbPocket))
                if (room.Contains(spot) ? world[spot].Kind != BlockKind.None : !world[spot].IsSolid)
                    return $"Crumb's pocket is wrong at {spot}";
            // Walled in all round, so nobody comes there without digging.
            return digging.ReachesAndReturns(recipe.Crumb) ? null : "nobody can dig to Crumb and back";
        }

        // Stone all round, two of timber for the door, and air inside: so nobody comes in without digging.
        private string WayToPeg()
        {
            Find[] pegs = FindsOf(FindKind.Peg).ToArray();
            if (pegs.Length != 1)
                return $"{pegs.Length} of Peg";
            Spot peg = pegs[0].Spot;
            Area cellar = plan.Reserved.Find(place => place.Contains(peg));
            bool isLeft = At(cellar.X, peg.Y) == BlockKind.Timber;
            int door = isLeft ? cellar.X : cellar.Right;
            foreach (Spot spot in SpotsOf(cellar))
            {
                BlockKind wanted = cellar.Around(-1).Contains(spot) ? BlockKind.None
                    : spot.X == door && (spot.Y == peg.Y || spot.Y == peg.Y + 1) ? BlockKind.Timber : BlockKind.Stone;
                // The door is of whole Blocks: nobody comes through a Platform by jumping.
                if (world[spot].Kind != wanted || world[spot].IsSolid != (wanted != BlockKind.None))
                    return $"Peg's cellar is not as drawn at {spot}";
            }
            if (!walking.ReachesAndReturns(new Spot(isLeft ? door - 1 : door + 1, peg.Y)))
                return "no way to Peg's door and back";
            return digging.ReachesAndReturns(peg) ? null : "nobody can dig to Peg and back";
        }

        /// <summary>What everything takes that four players make: "Enough for four players" in the sheet.</summary>
        private string EnoughForFour()
        {
            foreach ((int there, int needed, string what) in new[]
            {
                (Spots.Count(spot => world[spot].Kind == BlockKind.BrassOre), 510, "brass ore"),
                (FindsOf(FindKind.Tree).Sum(tree => tree.Size), recipe.TreeCells, "timber"),
                (FindsOf(FindKind.Lampcap).Count(), 65, "lampcaps"), (FindsOf(FindKind.Bed).Count(), 6, "beds"),
                (FindsOf(FindKind.FlatStone).Count(), 30, "flat stones")
            })
                // No ore before 3b.
                if (there < needed && !(recipe.IsSmall && what == "brass ore"))
                    return $"{there} {what} is not enough for four";
            return null;
        }
    }
}
