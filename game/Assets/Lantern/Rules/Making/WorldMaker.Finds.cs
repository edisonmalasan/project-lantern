using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // Steps 10 and 11: everything a player finds, and the corners cut off the ceilings.
    public sealed partial class WorldMaker
    {
        // The Spots that hold something already.
        private readonly HashSet<Spot> used = new HashSet<Spot>();

        private void Add(FindKind kind, Spot spot, int size = 1)
        {
            plan.Finds.Add(new Find(kind, spot, size));
            for (int up = 0; up < size; up++)
                used.Add(new Spot(spot.X, spot.Y + up));
        }

        private int CountOf(Chance chance, FindKind kind) => Pick(chance, recipe.Finds[kind]);

        private void StrewFinds(Chance chance)
        {
            foreach (Find hook in plan.Finds)
                used.Add(hook.Spot);
            Add(FindKind.Start, plan.Start);
            Add(FindKind.Lamp, new Spot(lampColumn, StandingRow));

            Chamber room = ChamberAt(roomSlot, false), cellar = ChamberAt(cellarSlot, true);
            Add(FindKind.Lamp, new Spot(room.Middle, room.Floor));

            Spread(chance, FindKind.FlatStone, CountOf(chance, FindKind.FlatStone), PlacesOn(plan.StreamBeds));
            StrewChests(chance, room);
            Spread(chance, FindKind.SpareFlame, CountOf(chance, FindKind.SpareFlame),
                PlacesIn(OpenChambers(isUpper: false)).FindAll(spot => FromStart(spot.X) >= recipe.FlameFromStart));
            StrewPipes(chance);
            StrewBeds(chance);
            Spread(chance, FindKind.Lampcap, CountOf(chance, FindKind.Lampcap), PlacesIn(new[] { cellar }));

            PlantTrees(chance);
            StrewSurface(chance);

            List<Spot> places = PlacesIn(OpenChambers());
            foreach (Way way in plan.Ways)
                if (!way.IsShaft)
                    places.AddRange(PlacesOn(new[] { way.Space }));
            places.AddRange(PlacesInHouses());
            Spread(chance, FindKind.Pot, CountOf(chance, FindKind.Pot), places);

            BuryStreetLamp(chance);
        }

        private int FromStart(int x) => Math.Abs(x - recipe.StartColumn);

        /// <summary>Puts so many of one kind on places chosen from the list.</summary>
        private void Spread(Chance chance, FindKind kind, int count, List<Spot> places)
        {
            Shuffle(chance, places);
            foreach (Spot spot in places)
            {
                if (count == 0)
                    return;
                if (used.Contains(spot))
                    continue;
                Add(kind, spot);
                count--;
            }
            if (count > 0)
                throw new NoRoom($"{count} more of {kind}");
        }

        // Air to put something in, on something to put it on.
        private bool IsPlace(Spot spot) =>
            world[spot].Kind == BlockKind.None && world[new Spot(spot.X, spot.Y - 1)].Kind != BlockKind.None && !used.Contains(spot);

        /// <summary>The lowest row of each area, where a place is.</summary>
        private List<Spot> PlacesOn(IEnumerable<Area> floors)
        {
            var places = new List<Spot>();
            foreach (Area floor in floors)
                for (int x = floor.X; x <= floor.Right; x++)
                    if (IsPlace(new Spot(x, floor.Y)))
                        places.Add(new Spot(x, floor.Y));
            return places;
        }

        /// <summary>The floors and the ledges.</summary>
        private List<Spot> PlacesIn(IEnumerable<Chamber> chambers)
        {
            var floors = new List<Area>();
            foreach (Chamber chamber in chambers)
            {
                floors.Add(chamber.Inside);
                foreach (Area ledge in chamber.Ledges)
                    floors.Add(new Area(ledge.X, ledge.Y + 1, ledge.Width, 1));
            }
            return PlacesOn(floors);
        }

        private List<Spot> PlacesInHouses()
        {
            var floors = new List<Area>();
            foreach (Area house in plan.Houses)
                floors.Add(InsideOf(house));
            return PlacesOn(floors);
        }

        private static Area InsideOf(Area house) => new Area(house.X + 1, house.Y + 1, house.Width - 2, house.Height - 2);

        private void StrewChests(Chance chance, Chamber room)
        {
            plan.GrumpyBoxChest = AddChest(chance, PlacesIn(new[] { room }));
            plan.LowNoteChest = AddChest(chance, PlacesIn(OpenChambers(isUpper: false)));
            List<Spot> places = PlacesIn(OpenChambers());
            places.AddRange(PlacesInHouses());
            for (int left = CountOf(chance, FindKind.Chest) - 2; left > 0; left--)
                AddChest(chance, places);
        }

        private Spot AddChest(Chance chance, List<Spot> places)
        {
            List<Spot> free = places.FindAll(spot => IsPlace(spot) && !plan.Finds.Exists(find => find.Kind == FindKind.Chest
                && Math.Abs(find.Spot.X - spot.X) < recipe.ChestsApart && Math.Abs(find.Spot.Y - spot.Y) < recipe.ChestsApart));
            Spread(chance, FindKind.Chest, 1, free);
            return plan.Finds[plan.Finds.Count - 1].Spot;
        }

        /// <summary>They stick out of a side wall, just above a ledge or the floor, and rest on nothing.</summary>
        private void StrewPipes(Chance chance)
        {
            var chambers = new List<Chamber>(OpenChambers());
            Shuffle(chance, chambers);
            int wanted = Pick(chance, recipe.PipeChambers), found = 0;
            foreach (Chamber chamber in chambers)
            {
                if (found == wanted)
                    return;
                var mouths = new List<Spot>();
                for (int y = chamber.Inside.Y; y <= chamber.Inside.Top; y++)
                    foreach (int side in new[] { -1, 1 })
                    {
                        // Where the wall has a notch, the mouth lies in the notch.
                        var spot = new Spot(side < 0 ? chamber.Inside.X : chamber.Inside.Right, y);
                        var wall = new Spot(spot.X + side, y);
                        if (!world[wall].IsSolid)
                            (spot, wall) = (wall, new Spot(wall.X + side, y));
                        if (world[wall].IsSolid && world[spot].Kind == BlockKind.None && !used.Contains(spot) && CanBeReachedFromBeside(spot))
                            mouths.Add(spot);
                    }
                if (mouths.Count < recipe.PipesInAChamber)
                    continue;
                Spread(chance, FindKind.PipeMouth, recipe.PipesInAChamber, mouths);
                found++;
            }
            if (found < recipe.PipeChambers.Least)
                throw new NoRoom("pipe mouths");
        }

        // By somebody who stands at most one column away, in its row or the one below.
        private bool CanBeReachedFromBeside(Spot spot)
        {
            for (int across = -1; across <= 1; across++)
                for (int down = 0; down <= 1; down++)
                    if (Walker.IsStanding(world, new Spot(spot.X + across, spot.Y - down)))
                        return true;
            return false;
        }

        private void StrewBeds(Chance chance)
        {
            // Every house as often as it may hold a bed, in any order.
            var rooms = new List<Area>();
            foreach (Area house in plan.Houses)
                for (int i = 0; i < recipe.BedsInAHouse; i++)
                    rooms.Add(InsideOf(house));
            Shuffle(chance, rooms);
            int beds = CountOf(chance, FindKind.Bed);
            if (beds > rooms.Count)
                throw new NoRoom("beds");
            for (int i = 0; i < beds; i++)
                Spread(chance, FindKind.Bed, 1, PlacesOn(new[] { rooms[i] }));
        }

        private void PlantTrees(Chance chance)
        {
            var columns = new List<int>();
            for (int x = recipe.Edge; x < recipe.Width - recipe.Edge; x++)
                if (IsOpenSurface(x) && FromStart(x) >= recipe.TreeFromStart && Math.Abs(x - lampColumn) >= recipe.TreeFromStart)
                    columns.Add(x);
            Shuffle(chance, columns);

            var trees = new List<int>();
            int left = CountOf(chance, FindKind.Tree), near = 0;
            // First those near the start, until there is enough timber, then all over the World.
            foreach (bool isNear in new[] { true, false })
                foreach (int x in columns)
                {
                    if (left == 0 || isNear && near >= recipe.TreeCellsNear)
                        break;
                    if (isNear && FromStart(x) > recipe.NearColumns || trees.Exists(tree => Math.Abs(tree - x) < recipe.TreesApart))
                        continue;
                    int height = Pick(chance, recipe.TreeHeight);
                    Add(FindKind.Tree, new Spot(x, plan.Surface[x] + 1), height);
                    trees.Add(x);
                    left--;
                    near += isNear ? height : 0;
                }
            if (left > 0)
                throw new NoRoom("trees");
        }

        /// <summary>Under the sky, with nothing handmade and no entrance there.</summary>
        private bool IsOpenSurface(int x) =>
            !plan.Belfry.HasColumn(x) && !plan.Houses.Exists(house => house.HasColumn(x)) && !plan.Entrances.Exists(entrance => entrance.HasColumn(x));

        private void StrewSurface(Chance chance)
        {
            var open = new List<Spot>();
            for (int x = recipe.Edge; x < recipe.Width - recipe.Edge; x++)
                if (IsOpenSurface(x))
                    open.Add(new Spot(x, plan.Surface[x] + 1));

            Spread(chance, FindKind.Glowbud, recipe.GlowbudsAtLamp, open.FindAll(spot => Math.Abs(spot.X - lampColumn) <= recipe.GlowbudFromLamp));
            Spread(chance, FindKind.Glowbud, CountOf(chance, FindKind.Glowbud) - recipe.GlowbudsAtLamp, open);

            Spread(chance, FindKind.ScrapHeap, recipe.HeapsNear, open.FindAll(spot => FromStart(spot.X) <= recipe.NearColumns));
            open.AddRange(PlacesInHouses());
            Spread(chance, FindKind.ScrapHeap, CountOf(chance, FindKind.ScrapHeap) - recipe.HeapsNear, open);
        }

        /// <summary>Inside a Block of stone, a little below the grass. Whoever digs beside it can reach it.</summary>
        private void BuryStreetLamp(Chance chance)
        {
            for (int i = 0; i < Tries; i++)
            {
                int x = recipe.StartColumn + (chance.Range(0, 1) == 0 ? 1 : -1) * Pick(chance, recipe.StreetLampFromStart);
                var spot = new Spot(x, plan.Surface[x] - Pick(chance, recipe.StreetLampDepth));
                if (world[spot].Kind != BlockKind.Stone || IsReserved(spot) || !IsOpenSurface(x))
                    continue;
                Add(FindKind.StreetLamp, spot);
                return;
            }
            throw new NoRoom("the Street Lamp");
        }

        private void CutSlopes()
        {
            for (int x = 0; x < recipe.Width; x++)
                for (int y = 0; y < recipe.Height; y++)
                {
                    var spot = new Spot(x, y);
                    if (Slopes.IsNatural(world[spot].Kind) && !IsReserved(spot))
                        world[spot] = world[spot].Shaped(Slopes.ShapeAt(world, spot, recipe.FloorSlopes));
                }
        }
    }
}
