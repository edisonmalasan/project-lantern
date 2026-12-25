using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // Steps 6 to 9: rough walls, the handmade places, loose ground and ores.
    public sealed partial class WorldMaker
    {
        private IEnumerable<Chamber> OpenChambers(bool? isUpper = null)
        {
            foreach (Chamber chamber in plan.Chambers)
                if (!chamber.IsSmallRoom && !chamber.IsGreatPlace && (isUpper == null || chamber.IsUpper == isUpper))
                    yield return chamber;
        }

        private void Roughen(Chance chance)
        {
            foreach (Chamber chamber in OpenChambers())
                foreach (int x in new[] { chamber.Inside.X - 1, chamber.Inside.Right + 1 })
                    for (int y = chamber.Inside.Y; y <= chamber.Inside.Top; y++)
                    {
                        var spot = new Spot(x, y);
                        if (world[spot].Kind == BlockKind.Stone && chance.OneIn(recipe.RoughenOneIn) && world[new Spot(x, y - 1)].IsSolid)
                            world[spot] = world[spot].Dug();
                    }
        }

        private void StampPlaces()
        {
            StampBelfry();
            foreach (Area house in plan.Houses)
                StampHouse(house);
        }

        private void StampBelfry()
        {
            foreach (Spot spot in SpotsOf(plan.Belfry))
            {
                char letter = BelfryDrawing.At(spot.X - plan.Belfry.X, spot.Y - plan.Belfry.Y);
                Put(spot, letter == '=' ? BlockKind.Frame : BlockKind.None);
                if (letter == '-')
                    LayPlatform(new Area(spot.X, spot.Y, 1, 1));
                if (letter == 'o')
                    plan.Finds.Add(new Find(FindKind.Hook, spot));
            }
        }

        // Its floor is the ground, and it has a doorway without a door on both sides.
        private void StampHouse(Area house)
        {
            const int DoorHeight = 2;
            foreach (Spot spot in SpotsOf(house))
            {
                if (spot.Y == house.Y)
                    continue;
                bool isSide = spot.X == house.X || spot.X == house.Right, isDoor = spot.Y <= house.Y + DoorHeight;
                Put(spot, spot.Y == house.Top || isSide && !isDoor ? BlockKind.HouseTimber : BlockKind.None);
            }
        }

        private void Put(Spot spot, BlockKind kind) => world[spot] = new Block(kind, wall: WallKind.Stone);

        private void Change(Spot spot, BlockKind kind) => world[spot] = new Block(kind, wall: world[spot].Wall);

        private static IEnumerable<Spot> SpotsOf(Area area)
        {
            for (int x = area.X; x <= area.Right; x++)
                for (int y = area.Y; y <= area.Top; y++)
                    yield return new Spot(x, y);
        }

        private void StrewLooseGround(Chance chance)
        {
            var lower = new List<Chamber>(OpenChambers(isUpper: false));
            Shuffle(chance, lower);
            // What the kinds of chambers put on their floors leaves less room. The flat stones need all their beds, and a bed of
            // silt less will do.
            bool isLarger = recipe.Areas.Length > 0;
            if (isLarger)
                LayStreamBeds(chance, lower);
            int beds = Pick(chance, recipe.SiltBeds);
            foreach (Chamber chamber in lower)
            {
                if (plan.SiltBeds.Count == beds)
                    break;
                LaySiltBed(chance, chamber);
            }
            // Too few chambers have room for one: some have room for two.
            foreach (Chamber chamber in lower)
                if (isLarger && plan.SiltBeds.Count < recipe.SiltBeds.Least)
                    LaySiltBed(chance, chamber);

            if (plan.SiltBeds.Count < (isLarger ? recipe.SiltBeds.Least : beds))
                throw new NoRoom("a silt bed");
            if (!isLarger)
                LayStreamBeds(chance, lower);

            foreach (Way way in plan.Ways)
                if (recipe.Areas.Length > 0)
                    waysides.UnionWith(SpotsOf(way.Space.Around(1)));
            for (int i = Pick(chance, recipe.RubblePatches); i > 0; i--)
                foreach (Spot spot in Patch(chance, "a patch of rubble", Pick(chance, recipe.RubbleSize), () => NextToAir(chance), CanBeRubble))
                    Change(spot, BlockKind.Rubble);
        }

        // In the floor, if there is room.
        private void LaySiltBed(Chance chance, Chamber chamber)
        {
            Area floor = chamber.Inside;
            int width = Pick(chance, recipe.SiltWidth);
            // Not in a way that comes up through the floor or runs close below it.
            Area BedAt(int from) => new Area(from, floor.Y - recipe.SiltDepth, width, recipe.SiltDepth);
            int? PickPlace() => PickColumn(chance, floor.X, floor.Right - width + 1, from => IsWhole(BedAt(from))
                && !plan.StreamBeds.Exists(stream => stream.Y == floor.Y && stream.ColumnsFrom(BedAt(from)) < 0)
                && !plan.SiltBeds.Exists(other => other.Y == floor.Y - recipe.SiltDepth && other.ColumnsFrom(BedAt(from)) < 0));
            int? x = PickPlace();
            while (recipe.Areas.Length > 0 && x == null && width > recipe.SiltWidth.Least)
            {
                width--;
                x = PickPlace();
            }
            if (x == null)
                return;
            Area bed = BedAt(x.Value);
            foreach (Spot spot in SpotsOf(bed))
                Change(spot, BlockKind.Silt);
            plan.SiltBeds.Add(bed);
        }

        // Dry beds on the floor. They change no Block, and hold the flat stones, one in a Spot.
        private void LayStreamBeds(Chance chance, List<Chamber> lower)
        {
            int stones = recipe.Finds[FindKind.FlatStone].Most;
            if (recipe.StreamBeds.Most * recipe.StreamWidth.Most < stones)
                throw new NoRoom("the flat stones");
            var widths = new List<int>();
            for (int i = Pick(chance, recipe.StreamBeds); i > 0; i--)
                widths.Add(Pick(chance, recipe.StreamWidth));
            // Too short for all the stones: a further bed, or a wider one.
            for (int i = 0; Sum(widths) < stones; i++)
                if (widths.Count < recipe.StreamBeds.Most && i % 2 == 0)
                    widths.Add(recipe.StreamWidth.Least);
                else
                    widths[i % widths.Count] = Math.Min(widths[i % widths.Count] + 1, recipe.StreamWidth.Most);

            // The widest first, because it is the hardest to place. Each has a chamber of its own.
            widths.Sort((a, b) => b - a);
            Shuffle(chance, lower);
            int lacking = 0;
            foreach (int width in widths)
            {
                Area? bed = PickStreamBed(chance, lower, width);
                // A narrower one will do, and one more for the rest.
                for (int less = width - 1; recipe.Areas.Length > 0 && bed == null && less >= recipe.StreamWidth.Least; less--)
                    bed = PickStreamBed(chance, lower, less);
                plan.StreamBeds.Add(bed ?? throw new NoRoom("a stream bed"));
                lacking += width - bed.Value.Width;
            }
            for (; lacking > 0; lacking -= recipe.StreamWidth.Least)
                plan.StreamBeds.Add((plan.StreamBeds.Count < recipe.StreamBeds.Most ? PickStreamBed(chance, lower, recipe.StreamWidth.Least) : null)
                    ?? throw new NoRoom("a stream bed for the last flat stones"));
        }

        private Area? PickStreamBed(Chance chance, List<Chamber> lower, int width)
        {
            foreach (Chamber chamber in lower)
            {
                Area floor = chamber.Inside;
                if (plan.StreamBeds.Exists(bed => bed.Y == floor.Y && floor.HasColumn(bed.X)))
                    continue;
                int? x = PickColumn(chance, floor.X, floor.Right - width + 1,
                    from => IsWhole(new Area(from, floor.Y - 1, width, 1)) && IsOpen(new Area(from, floor.Y, width, 1))
                        && !plan.SiltBeds.Exists(silt => silt.Top == floor.Y - 1 && silt.ColumnsFrom(new Area(from, floor.Y, width, 1)) < 0));
                if (x != null)
                    return new Area(x.Value, floor.Y, width, 1);
            }
            return null;
        }

        private bool IsWhole(Area area)
        {
            foreach (Spot spot in SpotsOf(area))
                if (!world[spot].IsSolid)
                    return false;
            return true;
        }

        // What a kind of chamber has on its floor holds no flat stones.
        private bool IsOpen(Area area)
        {
            foreach (Spot spot in SpotsOf(area))
                if (recipe.Areas.Length > 0 && world[spot].Kind != BlockKind.None)
                    return false;
            return true;
        }

        private static int Sum(List<int> numbers)
        {
            int sum = 0;
            foreach (int number in numbers)
                sum += number;
            return sum;
        }

        /// <summary>Somewhere in the wall or the floor of a chamber, or just under the grass.</summary>
        private Spot NextToAir(Chance chance)
        {
            // Under the grass of the larger World is no stone of this kind.
            if (recipe.Areas.Length == 0 && chance.Range(0, 2) == 0)
            {
                int x = chance.Range(recipe.Edge, recipe.Width - 1 - recipe.Edge);
                return new Spot(x, plan.Surface[x] - chance.Range(1, 3));
            }
            var chambers = new List<Chamber>(OpenChambers());
            chambers.RemoveAll(IsInASideLand);
            Area inside = chambers[chance.Range(0, chambers.Count - 1)].Inside;
            return chance.Range(0, 2) switch
            {
                0 => new Spot(inside.X - chance.Range(1, 2), chance.Range(inside.Y, inside.Top)),
                1 => new Spot(inside.Right + chance.Range(1, 2), chance.Range(inside.Y, inside.Top)),
                _ => new Spot(chance.Range(inside.X, inside.Right), inside.Y - chance.Range(1, 2))
            };
        }

        private bool CanBeRubble(Spot spot) => IsFreeStone(spot) && world[new Spot(spot.X, spot.Y - 1)].IsSolid && !waysides.Contains(spot) && !IsInALand(spot);

        // Beside the ways of the larger World nothing may fall, so that no fall ever shuts one.
        private readonly HashSet<Spot> waysides = new HashSet<Spot>();

        // The upper rows at the sides are not the City's.
        private bool IsInASideLand(Chamber chamber) => recipe.Areas.Length > 0 && chamber.IsUpper && !recipe.CitySlots.Contains(chamber.Slot);

        // Above the City and the Caverns. A patch grows no further than their border.
        private bool IsInALand(Spot spot) => Array.Exists(recipe.Areas, land => land.Columns.Contains(spot.X) && spot.Y >= land.Down);

        // It keeps its own soil and stone.
        private bool IsInTheMeadow(Spot spot) => recipe.Areas.Length > 0 && Meadow.Columns.Contains(spot.X) && spot.Y >= Meadow.Down;

        /// <summary>Natural stone that a step may turn into something else.</summary>
        private bool IsFreeStone(Spot spot) =>
            world[spot].Kind == BlockKind.Stone && !IsReserved(spot) && !IsAboveAChamber(spot) && !IsInTheMeadow(spot) && !IsDrawn(spot) && !IsInAGreatPlace(spot);

        // Two rows of whole stone, to swing from.
        private bool IsAboveAChamber(Spot spot) =>
            plan.Chambers.Exists(chamber => chamber.Inside.HasColumn(spot.X) && spot.Y > chamber.Inside.Top && spot.Y <= chamber.Inside.Top + 2);

        private void LayOres(Chance chance)
        {
            for (int i = 0; i < recipe.BrassVeins; i++)
            {
                int reach = i < recipe.BrassVeinsNear ? recipe.BrassNearColumns : recipe.Width;
                int from = Math.Max(recipe.StartColumn - reach, recipe.Edge);
                int to = Math.Min(recipe.StartColumn + reach, recipe.Width - 1 - recipe.Edge);
                LayVein(chance, BlockKind.BrassOre, Pick(chance, recipe.BrassVeinSize),
                    () => new Spot(chance.Range(from, to), chance.Range(recipe.BrassLowestRow, recipe.SurfaceRows.Most)),
                    spot => spot.X >= from && spot.X <= to && spot.Y >= recipe.BrassLowestRow && IsFreeStone(spot));
            }
            for (int i = 0; i < recipe.ColdIronVeins; i++)
                LayVein(chance, BlockKind.ColdIronOre, Pick(chance, recipe.ColdIronVeinSize),
                    () => new Spot(chance.Range(recipe.Edge, recipe.Width - 1 - recipe.Edge), chance.Range(recipe.Edge, recipe.HardBandRows.Most)),
                    spot => world[spot].Kind == BlockKind.HardStone && !IsInAGreatPlace(spot));
        }

        private void LayVein(Chance chance, BlockKind ore, int size, Func<Spot> next, Predicate<Spot> fits)
        {
            // Not beside another vein, so that each stays one of its own.
            foreach (Spot spot in Patch(chance, $"a vein of {ore}", size, next, spot => fits(spot) && !HasBeside(spot, ore)))
                Change(spot, ore);
        }

        private bool HasBeside(Spot spot, BlockKind kind)
        {
            for (int side = 0; side < 4; side++)
                if (world[Beside(spot, side)].Kind == kind)
                    return true;
            return false;
        }

        private static Spot Beside(Spot spot, int side) => side switch
        {
            0 => new Spot(spot.X + 1, spot.Y),
            1 => new Spot(spot.X - 1, spot.Y),
            2 => new Spot(spot.X, spot.Y + 1),
            _ => new Spot(spot.X, spot.Y - 1)
        };

        /// <summary>So many Spots in one piece, each touching another by a side.</summary>
        private static List<Spot> Patch(Chance chance, string forWhat, int size, Func<Spot> next, Predicate<Spot> fits)
        {
            for (int i = 0; i < Tries; i++)
            {
                Spot first = next();
                if (!fits(first))
                    continue;
                var patch = new List<Spot> { first };
                for (int grow = 0; grow < Tries && patch.Count < size; grow++)
                {
                    Spot spot = Beside(patch[chance.Range(0, patch.Count - 1)], chance.Range(0, 3));
                    if (!patch.Contains(spot) && fits(spot))
                        patch.Add(spot);
                }
                if (patch.Count == size)
                    return patch;
            }
            throw new NoRoom(forWhat);
        }
    }
}
