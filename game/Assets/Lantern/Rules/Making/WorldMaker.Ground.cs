using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // Steps 3, 1 and 2: where the places on the surface are, the line of the ground, and what it is made of.
    public sealed partial class WorldMaker
    {
        private bool belfryIsLeft;
        private int lampColumn, cellarSlot, roomSlot;

        private const int BelfryWidth = 32, BelfryHeight = 17;

        private int StandingRow => recipe.FlatRow + 1;

        private void ChoosePlaces(Chance chance)
        {
            belfryIsLeft = chance.Range(0, 1) == 0;
            int away = belfryIsLeft ? 1 : -1;
            int wall = Pick(chance, recipe.BelfryFromStart);
            int belfry = belfryIsLeft ? recipe.StartColumn - wall - BelfryWidth + 1 : recipe.StartColumn + wall;
            plan.Belfry = new Area(belfry, recipe.FlatRow - 1, BelfryWidth, BelfryHeight);
            plan.BelfryFloor = new Spot(belfry + BelfryWidth / 2, StandingRow);
            plan.Start = new Spot(recipe.StartColumn, StandingRow);
            lampColumn = recipe.StartColumn + away * Pick(chance, recipe.LampFromStart);

            int lampReach = recipe.LampFromStart.Most;
            plan.Reserved.Add(plan.Belfry);
            plan.Reserved.Add(new Area(recipe.StartColumn - lampReach, recipe.FlatRow, 2 * lampReach + 1, recipe.StartSky + 1));

            ChooseEntrances(chance, away);

            var taken = new List<Area> { plan.Belfry, StartFlat };
            taken.AddRange(plan.Entrances);
            for (int left = Pick(chance, recipe.Houses); left > 0; left--)
            {
                int width = Pick(chance, recipe.HouseWidth);
                int side = recipe.Edge + recipe.PlacesApart;
                Area house = FindRoom(chance, "a house", taken, recipe.PlacesApart,
                    () => new Area(chance.Range(side, recipe.Width - side - width), recipe.FlatRow, width, recipe.HouseHeight));
                taken.Add(house);
                plan.Houses.Add(house);
                plan.Reserved.Add(house);
            }

            var slots = new List<int>();
            for (int slot = 0; slot < recipe.SlotColumns; slot++)
                if (!plan.Entrances.Exists(entrance => SlotOf(entrance.X) == slot))
                    slots.Add(slot);
            Shuffle(chance, slots);
            cellarSlot = slots[0];
            roomSlot = slots[1];
        }

        private void ChooseEntrances(Chance chance, int away)
        {
            var taken = new List<Area> { plan.Belfry };
            void Add(int least, int most)
            {
                Area entrance = FindRoom(chance, "an entrance", taken, recipe.PlacesApart,
                    () => new Area(chance.Range(least, most - recipe.ShaftWidth + 1), recipe.FlatRow, recipe.ShaftWidth, 1));
                plan.Entrances.Add(entrance);
            }

            Amount far = recipe.EntranceFromStart;
            int start = recipe.StartColumn;
            Add(away > 0 ? start + far.Least : start - far.Most, away > 0 ? start + far.Most : start - far.Least);
            foreach (int slot in recipe.EntranceSlots)
                Add(SlotStart(slot) + recipe.SlotMargin, SlotStart(slot + 1) - 1 - recipe.SlotMargin);
        }

        private Area StartFlat => new Area(recipe.StartFlat.Least, recipe.FlatRow, recipe.StartFlat.Most - recipe.StartFlat.Least + 1, 1);
        private int SlotStart(int slot) => recipe.FirstSlot + slot * recipe.SlotWidth;
        private int SlotOf(int x) => (x - recipe.FirstSlot) / recipe.SlotWidth;

        /// <summary>The first of many tries that keeps so many columns away from everything taken.</summary>
        private static Area FindRoom(Chance chance, string forWhat, List<Area> taken, int apart, Func<Area> next)
        {
            for (int i = 0; i < Tries; i++)
            {
                Area area = next();
                if (!taken.Exists(other => area.ColumnsFrom(other) < apart))
                    return area;
            }
            throw new NoRoom(forWhat);
        }

        private void LaySurface(Chance chance)
        {
            // The row of each column that is fixed, or 0.
            var isFixed = new int[recipe.Width];
            var flats = new List<Area>();
            void Flatten(int from, int to, int row)
            {
                for (int x = from; x <= to; x++)
                    isFixed[x] = row;
                flats.Add(new Area(from, row, to - from + 1, 1));
            }

            Flatten(recipe.StartFlat.Least, recipe.StartFlat.Most, recipe.FlatRow);
            Flatten(plan.Belfry.X - recipe.BelfryFlat, plan.Belfry.Right + recipe.BelfryFlat, recipe.FlatRow);
            foreach (Area house in plan.Houses)
                Flatten(house.X - recipe.HouseFlat, house.Right + recipe.HouseFlat, recipe.FlatRow);
            foreach (Area entrance in plan.Entrances)
                Flatten(entrance.X, entrance.Right, recipe.FlatRow);

            // Two flats of any height can be joined if this many columns lie between them.
            int apart = (recipe.SurfaceRows.Most - recipe.SurfaceRows.Least) / recipe.SteepestStep;
            for (int i = 0; i < recipe.MobStretches; i++)
            {
                int width = Pick(chance, recipe.MobStretchWidth), row = Pick(chance, recipe.SurfaceRows);
                Area stretch = FindRoom(chance, "a flat stretch for Mobs", flats, apart, () =>
                {
                    bool isLeft = chance.Range(0, 1) == 0;
                    int from = isLeft ? recipe.Edge : recipe.StartColumn + recipe.MobStretchFromStart + 1;
                    int to = isLeft ? recipe.StartColumn - recipe.MobStretchFromStart - 1 : recipe.Width - 1 - recipe.Edge;
                    return new Area(chance.Range(from, to - width + 1), row, width, 1);
                });
                Flatten(stretch.X, stretch.Right, row);
                plan.MobStretches.Add(stretch);
            }

            plan.Surface = new int[recipe.Width];
            for (int x = 0; x < recipe.Width; x++)
                plan.Surface[x] = isFixed[x] > 0 ? isFixed[x] : NextRow(chance, x, isFixed);
        }

        /// <summary>One column on, never steeper than allowed, and always so that the next flat can still be reached.</summary>
        private int NextRow(Chance chance, int x, int[] isFixed)
        {
            int least = recipe.SurfaceRows.Least, most = recipe.SurfaceRows.Most;
            int next = x;
            while (next < recipe.Width && isFixed[next] == 0)
                next++;
            if (next < recipe.Width)
            {
                least = Math.Max(least, isFixed[next] - recipe.SteepestStep * (next - x));
                most = Math.Min(most, isFixed[next] + recipe.SteepestStep * (next - x));
            }
            if (x == 0)
                return chance.Range(least, most);

            int before = plan.Surface[x - 1];
            least = Math.Max(least, before - recipe.SteepestStep);
            most = Math.Min(most, before + recipe.SteepestStep);
            // Mostly level, so that it looks like hills and not like a saw.
            int step = chance.Range(1, 8) switch { 1 => -2, 2 => -1, 3 => -1, 6 => 1, 7 => 1, 8 => 2, _ => 0 };
            return Math.Min(Math.Max(before + step, least), most);
        }

        private void FillGround(Chance chance)
        {
            plan.LayerBorder = WavyLine(chance, recipe.LayerBorderRows);
            int[] hardBand = WavyLine(chance, recipe.HardBandRows);
            for (int x = 0; x < recipe.Width; x++)
                for (int y = 0; y < recipe.Height; y++)
                {
                    bool isEdge = x < recipe.Edge || x >= recipe.Width - recipe.Edge || y < recipe.Edge;
                    BlockKind kind = isEdge ? BlockKind.Frame
                        : y > plan.Surface[x] ? BlockKind.None
                        : y <= hardBand[x] ? BlockKind.HardStone
                        : BlockKind.Stone;
                    world[new Spot(x, y)] = new Block(kind, wall: y <= plan.Surface[x] ? WallKind.Stone : WallKind.None);
                }
        }

        /// <summary>
        /// Never more than one step between neighbours. In the hard band this is needed: whoever digs down to it
        /// must be able to climb out of every dent.
        /// </summary>
        private int[] WavyLine(Chance chance, Amount rows)
        {
            var line = new int[recipe.Width];
            line[0] = Pick(chance, rows);
            for (int x = 1; x < line.Length; x++)
                line[x] = Math.Min(Math.Max(line[x - 1] + chance.Range(-1, 1), rows.Least), rows.Most);
            return line;
        }
    }
}
