using System.Collections.Generic;

namespace Lantern.Rules
{
    // What stands in the Long Meadow: slice 3 of docs/sandbox/ticket-meadow.md. Its step has the number 43. All columns are
    // a part's own, counted as it is drawn before it is mirrored.
    public sealed partial class WorldMaker
    {
        // Of the pond's piece: a free column, the plot, a free column, the green, two of grass.
        private const int GreenFrom = 10, GreenWide = 48, BedWide = 14, BedDeep = 3, GreenHigh = 18, SoftDeep = 8,
            PlotFrom = 1, LampAt = 9;
        private const int WallHigh = 2, NearLime = 6, FarLime = 42, HookUp = 6;
        private const int StallFrom = 2, StallWide = 30, StallHigh = 14;
        private const int MillFrom = 8, CrookedFrom = 4, DeadTreeFrom = 10;

        // Where no Mob has room: what is built, and what is no flat ground.
        private readonly List<Area> built = new List<Area>();

        private static bool IsInTheBed(int i) => i > GreenFrom && i <= GreenFrom + BedWide;

        private static Area AreaOf(MeadowPart part, int from, int width, int y, int height) =>
            new Area(part.Flipped ? part.Right - from - width + 1 : part.X + from, y, width, height);

        /// <summary>The ground of the plot, and what stays empty above it.</summary>
        internal static Area StallPlotIn(MeadowPart part, int flatRow) => AreaOf(part, StallFrom, StallWide, flatRow, StallHigh + 1);

        internal static Area CrookedHouseIn(MeadowPart part, int flatRow) =>
            AreaOf(part, CrookedFrom, MeadowDrawings.CrookedHouse[0].Length, flatRow - 1, MeadowDrawings.CrookedHouse.Length);

        private void Reserve(Area area, bool isBuilt)
        {
            plan.Reserved.Add(area);
            if (isBuilt)
                built.Add(area);
        }

        private void StampMeadowPlaces(Chance chance)
        {
            built.Add(plan.Belfry);
            foreach (MeadowPart part in meadow.Parts)
                if (part.Form == MeadowForm.CottageGarden)
                    BuildCottage(chance, part);
                else if (part.Kind == MeadowKind.Pond)
                    LayPondGreen(part);
                else if (part.Kind == MeadowKind.StallPlot)
                    Reserve(StallPlotIn(part, recipe.FlatRow), isBuilt: false);
                else if (part.Kind == MeadowKind.CrookedHouse)
                    Stamp(part, CrookedFrom, recipe.FlatRow - 1, MeadowDrawings.CrookedHouse, new Amount(0, MeadowDrawings.CrookedHouse[0].Length - 1));
                else if (part.Kind == MeadowKind.MillHill)
                    // Its lowest rows are open on both sides, and the back wall is there too.
                    Stamp(part, MillFrom, recipe.FlatRow + recipe.MillHigh + 1, MeadowDrawings.Mill, new Amount(2, 11));
                else if (part.Kind == MeadowKind.DarkWood)
                {
                    Stamp(part, DeadTreeFrom, StandingRow, MeadowDrawings.DeadTree, null);
                    PlantDarkWood(chance, part);
                }
            // The outermost column of the Meadow is always level and empty.
            foreach (int border in new[] { Meadow.Columns.Least, Meadow.Columns.Most })
                Add(FindKind.Signpost, OnTheGround(border));
        }

        // inside: the drawing's columns with a back wall. In a row of walls and roof only what lies between them has one.
        private void Stamp(MeadowPart part, int from, int lowest, string[] drawing, Amount? inside)
        {
            int width = drawing[0].Length;
            Reserve(AreaOf(part, from, width, lowest, drawing.Length), isBuilt: inside != null);
            for (int up = 0; up < drawing.Length; up++)
            {
                string row = drawing[drawing.Length - 1 - up];
                int left = row.IndexOf('w'), right = row.LastIndexOf('w');
                for (int i = 0; i < width; i++)
                {
                    char letter = row[i];
                    bool hasWall = left >= 0 ? i >= left && i <= right : inside != null && inside.Value.Contains(i);
                    var spot = new Spot(ColumnOf(part, from + i), lowest + up);
                    world[spot] = new Block(
                        letter == '=' ? BlockKind.Frame : letter == 'w' || letter == '-' ? BlockKind.HouseTimber : BlockKind.None,
                        letter == '-' ? BlockShape.Platform : BlockShape.Full,
                        hasWall ? WallKind.Stone : WallKind.None);
                    if (letter == 'o')
                        Add(FindKind.Hook, spot);
                    if (letter == 'p')
                        Add(FindKind.Pot, spot);
                }
            }
        }

        // The first World's house, 2 or more from the ends of its stretch, with two beds in it.
        private void BuildCottage(Chance chance, MeadowPart part)
        {
            int width = Pick(chance, recipe.HouseWidth);
            var house = new Area(part.X + chance.Range(recipe.HouseFlat, part.Width - recipe.HouseFlat - width), recipe.FlatRow, width, recipe.HouseHeight);
            plan.Houses.Add(house);
            Reserve(house, isBuilt: true);
            StampHouse(house);
            Spread(chance, FindKind.Bed, recipe.BedsInAHouse, PlacesOn(new[] { InsideOf(house) }));
        }

        // Great-Uncle Gulp's place: docs/sandbox/boss-fights.md, section 1. The plot beside it stays empty.
        private void LayPondGreen(MeadowPart part)
        {
            // Nothing is cut or strewn in the whole piece, above ground or below.
            int down = Meadow.Down, top = recipe.FlatRow + GreenHigh;
            Reserve(new Area(part.X, down, part.Width, top - down + 1), isBuilt: false);
            built.Add(AreaOf(part, 0, GreenFrom + BedWide + 1, recipe.FlatRow, 1));
            Add(FindKind.EmptyPlot, new Spot(AreaOf(part, PlotFrom, ObjectType.Of(ObjectKind.EmptyPlot).Width, StandingRow, 1).X, StandingRow));
            Add(FindKind.UnlitLamp, new Spot(ColumnOf(part, LampAt), StandingRow));
            // Soft ground, and rock below.
            foreach (Spot spot in SpotsOf(AreaOf(part, GreenFrom, GreenWide, down, recipe.FlatRow - SoftDeep - down + 1)))
                Change(spot, BlockKind.Stone);
            foreach (int wall in new[] { GreenFrom, GreenFrom + GreenWide - 1 })
            {
                Area stones = AreaOf(part, wall, 1, StandingRow, WallHigh);
                built.Add(stones);
                foreach (Spot spot in SpotsOf(stones))
                    Change(spot, BlockKind.Brick);
            }
            // One step in the bed, at the wall: else nobody gets over that without a thread. His water runs through it.
            LayPlatform(AreaOf(part, GreenFrom + 1, 1, recipe.FlatRow, 1));
            foreach (int lime in new[] { NearLime, FarLime })
                Add(FindKind.Hook, new Spot(ColumnOf(part, GreenFrom + lime), StandingRow + HookUp));
        }

        // Three trees on each side of the dead one, never two side by side.
        private void PlantDarkWood(Chance chance, MeadowPart part)
        {
            foreach (int from in new[] { 1, 22 })
            {
                int first = chance.Range(0, 2), second = chance.Range(first + 2, 4), third = chance.Range(second + 2, 6);
                foreach (int tree in new[] { first, second, third })
                    Add(FindKind.Tree, new Spot(ColumnOf(part, from + tree), StandingRow), Pick(chance, recipe.DarkTreeHeight));
            }
        }
    }
}
