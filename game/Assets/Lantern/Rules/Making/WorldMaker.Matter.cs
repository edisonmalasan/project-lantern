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
                if (!chamber.IsSmallRoom && (isUpper == null || chamber.IsUpper == isUpper))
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

        // As today's BossArena, to the nearest whole Block. The Bell is not a Block and hangs itself up.
        private void StampBelfry()
        {
            const int Frame = 2, DoorHeight = 3;
            Area belfry = plan.Belfry;
            foreach (Spot spot in SpotsOf(belfry))
            {
                bool isFloor = spot.Y < belfry.Y + Frame, isRoof = spot.Y > belfry.Top - Frame;
                bool isWall = spot.X < belfry.X + Frame || spot.X > belfry.Right - Frame;
                bool isDoor = !isFloor && spot.Y < belfry.Y + Frame + DoorHeight;
                Put(spot, isFloor || isRoof || isWall && !isDoor ? BlockKind.Frame : BlockKind.None);
            }

            int left = belfry.X + Frame, floor = plan.BelfryFloor.Y;
            LayPlatform(new Area(left + 4, floor + 2, 4, 1));
            LayPlatform(new Area(left + 20, floor + 2, 4, 1));
            foreach ((int x, int y) in new[] { (5, 6), (13, 5), (22, 6) })
                plan.Finds.Add(new Find(FindKind.Hook, new Spot(left + x, floor + y)));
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
                Put(spot, spot.Y == house.Top || isSide && !isDoor ? BlockKind.Timber : BlockKind.None);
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
            int beds = Pick(chance, recipe.SiltBeds);
            for (int i = 0; i < beds; i++)
            {
                Area floor = lower[i].Inside;
                int width = Pick(chance, recipe.SiltWidth);
                var bed = new Area(chance.Range(floor.X, floor.Right - width + 1), floor.Y - recipe.SiltDepth, width, recipe.SiltDepth);
                foreach (Spot spot in SpotsOf(bed))
                    Change(spot, BlockKind.Silt);
                plan.SiltBeds.Add(bed);
            }

            LayStreamBeds(chance, lower);

            for (int i = Pick(chance, recipe.RubblePatches); i > 0; i--)
                foreach (Spot spot in Patch(chance, "a patch of rubble", Pick(chance, recipe.RubbleSize), () => NextToAir(chance), CanBeRubble))
                    Change(spot, BlockKind.Rubble);
        }

        // Dry beds on the floor. They change no Block, and hold the flat stones, one in a Spot.
        private void LayStreamBeds(Chance chance, List<Chamber> lower)
        {
            int stones = recipe.Finds[FindKind.FlatStone].Most;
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
            foreach (int width in widths)
                plan.StreamBeds.Add(PickStreamBed(chance, lower, width));
        }

        private Area PickStreamBed(Chance chance, List<Chamber> lower, int width)
        {
            foreach (Chamber chamber in lower)
            {
                Area floor = chamber.Inside;
                if (plan.StreamBeds.Exists(bed => bed.Y == floor.Y && floor.HasColumn(bed.X)))
                    continue;
                int? x = PickColumn(chance, floor.X, floor.Right - width + 1,
                    from => !plan.SiltBeds.Exists(silt => silt.ColumnsFrom(new Area(from, floor.Y, width, 1)) < 0));
                if (x != null)
                    return new Area(x.Value, floor.Y, width, 1);
            }
            throw new NoRoom("a stream bed");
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
            if (chance.Range(0, 2) == 0)
            {
                int x = chance.Range(recipe.Edge, recipe.Width - 1 - recipe.Edge);
                return new Spot(x, plan.Surface[x] - chance.Range(1, 3));
            }
            var chambers = new List<Chamber>(OpenChambers());
            Area inside = chambers[chance.Range(0, chambers.Count - 1)].Inside;
            return chance.Range(0, 2) switch
            {
                0 => new Spot(inside.X - chance.Range(1, 2), chance.Range(inside.Y, inside.Top)),
                1 => new Spot(inside.Right + chance.Range(1, 2), chance.Range(inside.Y, inside.Top)),
                _ => new Spot(chance.Range(inside.X, inside.Right), inside.Y - chance.Range(1, 2))
            };
        }

        private bool CanBeRubble(Spot spot) => IsFreeStone(spot) && world[new Spot(spot.X, spot.Y - 1)].IsSolid;

        /// <summary>Natural stone that a step may turn into something else.</summary>
        private bool IsFreeStone(Spot spot) =>
            world[spot].Kind == BlockKind.Stone && !IsReserved(spot) && !IsAboveAChamber(spot);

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
                    spot => world[spot].Kind == BlockKind.HardStone);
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
