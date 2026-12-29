using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // Steps 10 and 11: everything a player finds, and the corners cut off the ceilings.
    public sealed partial class WorldMaker
    {
        // The Spots that hold something already.
        private readonly HashSet<Spot> used = new HashSet<Spot>();

        private readonly HashSet<Spot> hooks = new HashSet<Spot>();

        // Chamber hooks are recorded before the later step that fills used.
        private void Record(Find find)
        {
            plan.Finds.Add(find);
            if (find.Kind == FindKind.Hook)
                hooks.Add(find.Spot);
        }

        private void Add(FindKind kind, Spot spot, int size = 1)
        {
            Record(new Find(kind, spot, size));
            for (int up = 0; up < size; up++)
                used.Add(new Spot(spot.X, spot.Y + up));
        }

        private int CountOf(Chance chance, FindKind kind) => Pick(chance, recipe.Finds[kind]);

        private void StrewFinds(Chance chance)
        {
            foreach (Find find in plan.Finds)
                used.Add(find.Spot);
            // The larger World has them already, and the beds and the trees of its Meadow.
            bool isLarger = recipe.Areas.Length > 0;
            if (!isLarger)
            {
                Add(FindKind.Start, plan.Start);
                Add(FindKind.Lamp, new Spot(lampColumn, StandingRow));
            }

            Chamber lamplighter = ChamberAt(room);
            Add(FindKind.Lamp, new Spot(lamplighter.Middle, lamplighter.Floor));

            // A lower chamber is fitted out after the beds are laid, and may put something on one. Check C03 says how many stones
            // are enough.
            List<Spot> inBeds = PlacesOn(plan.StreamBeds);
            Spread(chance, FindKind.FlatStone, Math.Min(CountOf(chance, FindKind.FlatStone), inBeds.Count), inBeds);
            StrewChests(chance, lamplighter);
            for (int left = CountOf(chance, FindKind.SpareFlame); left > 0; left--)
                Spread(chance, FindKind.SpareFlame, 1, PlacesIn(OpenChambers(isUpper: false))
                    .FindAll(spot => FromStart(spot.X) >= recipe.FlameFromStart && IsFarFromFlames(spot)));
            StrewPipes(chance);
            if (!isLarger)
                StrewBeds(chance);
            foreach ((int Slot, int Row) cellar in cellars)
                Spread(chance, FindKind.Lampcap, CountOf(chance, FindKind.Lampcap), PlacesIn(new[] { ChamberAt(cellar) }));

            // Before the trees, which could take both columns.
            Area near = plan.Entrances[0];
            Spread(chance, FindKind.Glowbud, 1, new List<Spot> { OnTheGround(near.X - 1), OnTheGround(near.Right + 1) });
            if (!isLarger)
                PlantTrees(chance);
            StrewSurface(chance);
            StrewPots(chance);
            BuryStreetLamp(chance);
        }

        private Spot OnTheGround(int x) => new Spot(x, plan.Surface[x] + 1);
        private int FromStart(int x) => Math.Abs(x - recipe.StartColumn);

        /// <summary>Puts so many of one kind on places chosen from the list.</summary>
        private void Spread(Chance chance, FindKind kind, int count, List<Spot> places)
        {
            Shuffle(chance, places);
            foreach (Spot spot in places)
            {
                if (count <= 0)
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
        private bool IsPlace(Spot spot) => IsFree(spot) && !IsInThePlan(spot);

        // A reserved place or a road of a Small World. Only what is drawn there stands in it.
        private bool IsInThePlan(Spot spot) => plan.Small != null && plan.Small.Places.Any(place => place.Bounds.Contains(spot));

        private bool IsFree(Spot spot) =>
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

        /// <summary>First where a new player looks, then some in every chamber, then the rest.</summary>
        private void StrewPots(Chance chance)
        {
            // Some stand in the drawn places of the Meadow already.
            int before = plan.Finds.Count, wanted = CountOf(chance, FindKind.Pot) - plan.Finds.FindAll(find => find.Kind == FindKind.Pot).Count;
            foreach (Area house in plan.Houses)
            {
                List<Spot> free = PlacesOn(new[] { InsideOf(house) });
                Spread(chance, FindKind.Pot, Math.Min(recipe.PotsInAHouse, free.Count), free);
            }

            // Down the shaft of the near entrance to its highest platform.
            // It shows the way, so in a Small World too it stands on that road.
            var row = new List<Spot>();
            for (int y = plan.Entrances[0].Y; row.Count == 0; y--)
                for (int x = plan.Entrances[0].X; x <= plan.Entrances[0].Right; x++)
                    if (IsFree(new Spot(x, y)))
                        row.Add(new Spot(x, y));
            Spread(chance, FindKind.Pot, 1, row);

            foreach (Chamber chamber in OpenChambers())
                if (chamber.Kind == ChamberKind.JarCellar)
                    FillJarCellar(chance, chamber);
                else
                    Spread(chance, FindKind.Pot, recipe.PotsInAChamber, PlacesIn(new[] { chamber }));

            List<Spot> places = PlacesIn(OpenChambers());
            foreach (Way way in plan.Ways)
                if (!way.IsShaft)
                    places.AddRange(PlacesOn(new[] { way.Space }));
            Spread(chance, FindKind.Pot, wanted - (plan.Finds.Count - before), places);
        }

        // On its ledges first.
        private void FillJarCellar(Chance chance, Chamber cellar)
        {
            int jars = cellar.Inside.Width < ChamberThings.Wide ? recipe.JarsInACellar.Least : recipe.JarsInACellar.Most;
            List<Spot> onLedges = PlacesOn(cellar.Ledges.ConvertAll(ledge => new Area(ledge.X, ledge.Y + 1, ledge.Width, 1)));
            int above = Math.Min(jars, onLedges.Count);
            Spread(chance, FindKind.Pot, above, onLedges);
            Spread(chance, FindKind.Pot, jars - above, PlacesOn(new[] { cellar.Inside }));
        }

        private bool IsFarFromFlames(Spot spot) =>
            !plan.Finds.Exists(find => find.Kind == FindKind.SpareFlame && Math.Abs(find.Spot.X - spot.X) < recipe.FlamesApart);

        private static Area InsideOf(Area house) => new Area(house.X + 1, house.Y + 1, house.Width - 2, house.Height - 2);

        private void StrewChests(Chance chance, Chamber lamplighter)
        {
            plan.GrumpyBoxChest = AddChest(chance, PlacesIn(new[] { lamplighter }));
            plan.LowNoteChest = AddChest(chance, PlacesWithoutChest(isUpper: false));
            AddChest(chance, ChamberUnder(plan.Entrances[0]) is Chamber under ? PlacesIn(new[] { under }) : new List<Spot>());
            for (int i = 0; i < recipe.UpperChests + recipe.LowerChests; i++)
                AddChest(chance, PlacesWithoutChest(isUpper: i < recipe.UpperChests));
            AddChest(chance, PlacesInTheNearestHouse());
        }

        /// <summary>In any other chamber or house if none of these places is far enough from the other chests.</summary>
        private Spot AddChest(Chance chance, List<Spot> places)
        {
            List<Spot> free = places.FindAll(IsFarFromChests);
            if (free.Count == 0)
            {
                free = PlacesWithoutChest();
                free.AddRange(PlacesInHouses());
                free = free.FindAll(IsFarFromChests);
            }
            Spread(chance, FindKind.Chest, 1, free);
            return plan.Finds[plan.Finds.Count - 1].Spot;
        }

        private bool IsFarFromChests(Spot spot) => !plan.Finds.Exists(find => find.Kind == FindKind.Chest
            && Math.Abs(find.Spot.X - spot.X) < recipe.ChestsApart && Math.Abs(find.Spot.Y - spot.Y) < recipe.ChestsApart);

        // A chamber holds one chest at most, however wide it is.
        private List<Spot> PlacesWithoutChest(bool? isUpper = null)
        {
            var chambers = new List<Chamber>(OpenChambers(isUpper));
            chambers.RemoveAll(chamber => plan.Finds.Exists(find => find.Kind == FindKind.Chest && chamber.Inside.Contains(find.Spot)));
            return PlacesIn(chambers);
        }

        /// <summary>The house nearest to the start where a chest is allowed. Of two as near, the left one.</summary>
        private List<Spot> PlacesInTheNearestHouse()
        {
            var nearest = new List<Spot>();
            int least = int.MaxValue, column = 0;
            foreach (Area house in plan.Houses)
            {
                int far = Math.Min(FromStart(house.X), FromStart(house.Right));
                List<Spot> places = PlacesOn(new[] { InsideOf(house) }).FindAll(IsFarFromChests);
                if (places.Count == 0 || far > least || far == least && house.X > column)
                    continue;
                (nearest, least, column) = (places, far, house.X);
            }
            return nearest;
        }

        /// <summary>They stick out of a side wall, just above a ledge or the floor, and rest on nothing.</summary>
        private void StrewPipes(Chance chance)
        {
            var chambers = new List<Chamber>(OpenChambers());
            chambers.RemoveAll(IsInASideLand);
            Shuffle(chance, chambers);
            // The pipe works before any other.
            List<Chamber> works = chambers.FindAll(chamber => chamber.Kind == ChamberKind.PipeWorks);
            chambers.RemoveAll(works.Contains);
            chambers.InsertRange(0, works);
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
                        if (world[wall].IsSolid && world[spot].Kind == BlockKind.None && !used.Contains(spot) && !IsInThePlan(spot) && CanBeReachedFromBeside(spot))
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
                if (IsOpenSurface(x) && FromStart(x) >= recipe.TreeFromStart && Math.Abs(x - lampColumn) >= recipe.TreeFromStart
                    && !used.Contains(OnTheGround(x)))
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
                    Add(FindKind.Tree, OnTheGround(x), height);
                    trees.Add(x);
                    left--;
                    near += isNear ? height : 0;
                }
            if (left > 0)
                throw new NoRoom("trees");
        }

        /// <summary>Under the sky, with nothing handmade and no entrance there.</summary>
        private bool IsOpenSurface(int x) =>
            !plan.Belfry.HasColumn(x) && !plan.Houses.Exists(house => house.HasColumn(x)) && !plan.Entrances.Exists(entrance => entrance.HasColumn(x))
            // The larger World keeps more places free.
            && (recipe.Areas.Length == 0 || !IsReserved(OnTheGround(x)) && !isKeptBare[x]);

        private void StrewSurface(Chance chance)
        {
            var open = new List<Spot>();
            for (int x = recipe.Edge; x < recipe.Width - recipe.Edge; x++)
                if (IsOpenSurface(x))
                    open.Add(OnTheGround(x));

            Spread(chance, FindKind.Glowbud, recipe.GlowbudsAtLamp, open.FindAll(spot => Math.Abs(spot.X - lampColumn) <= recipe.GlowbudFromLamp));
            // Of the lands only the Meadow grows them.
            List<Spot> meadowGrass = recipe.Areas.Length == 0 ? open : open.FindAll(spot => world[new Spot(spot.X, spot.Y - 1)].Kind == Meadow.Ground);
            Spread(chance, FindKind.Glowbud, CountOf(chance, FindKind.Glowbud) - recipe.GlowbudsAtLamp - 1, meadowGrass);

            Spread(chance, FindKind.ScrapHeap, recipe.HeapsNear, open.FindAll(spot => FromStart(spot.X) <= recipe.NearColumns));
            open.AddRange(PlacesInHouses());
            // Some lie in the drawn pieces of the side lands already, and those near the start.
            Spread(chance, FindKind.ScrapHeap, CountOf(chance, FindKind.ScrapHeap) - plan.Finds.FindAll(find => find.Kind == FindKind.ScrapHeap).Count, open);
        }

        /// <summary>Inside a Block of stone or of the Meadow's soil, a little below the grass. Whoever digs beside it can reach it.</summary>
        private void BuryStreetLamp(Chance chance)
        {
            for (int i = 0; i < Tries; i++)
            {
                int x = recipe.StartColumn + (chance.Range(0, 1) == 0 ? 1 : -1) * Pick(chance, recipe.StreetLampFromStart);
                var spot = new Spot(x, plan.Surface[x] - Pick(chance, recipe.StreetLampDepth));
                bool isGround = world[spot].Kind == BlockKind.Stone || recipe.Areas.Length > 0 && world[spot].Kind == Meadow.Ground;
                if (!isGround || IsReserved(spot) || !IsOpenSurface(x))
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
                    Block block = world[spot];
                    if (!Slopes.IsNatural(block.Kind) || IsReserved(spot))
                        continue;
                    BlockShape shape = Slopes.ShapeAt(world, spot, recipe.FloorSlopes);
                    // Hardly one in a thousand is a corner.
                    if (shape != block.Shape)
                        world[spot] = block.Shaped(shape);
                }
        }
    }
}
