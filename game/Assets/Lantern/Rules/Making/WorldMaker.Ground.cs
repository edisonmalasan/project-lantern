using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // Steps 3, 1 and 2: where the places on the surface are, the line of the ground, and what it is made of.
    public sealed partial class WorldMaker
    {
        private bool belfryIsLeft;
        private int lampColumn;
        // The slots of the small rooms, as column and row.
        private readonly List<(int Slot, int Row)> cellars = new List<(int Slot, int Row)>();
        private (int Slot, int Row) room;
        // Of the larger World only.
        private int pegSlot = -1;

        private int StandingRow => recipe.FlatRow + 1;

        private void ChoosePlaces(Chance chance)
        {
            belfryIsLeft = chance.Range(0, 1) == 0;
            int away = belfryIsLeft ? 1 : -1;
            int wall = Pick(chance, recipe.BelfryFromStart);
            int belfry = belfryIsLeft ? recipe.StartColumn - wall - BelfryDrawing.Width + 1 : recipe.StartColumn + wall;
            plan.Belfry = new Area(belfry, recipe.FlatRow - 1, BelfryDrawing.Width, BelfryDrawing.Height);
            plan.BelfryFloor = new Spot(belfry + BelfryDrawing.Width / 2, StandingRow);
            plan.Start = new Spot(recipe.StartColumn, StandingRow);
            lampColumn = recipe.StartColumn + away * Pick(chance, recipe.LampFromStart);

            Reserve(plan.Belfry);
            Reserve(StartZone);

            ChooseEntrances(chance, away);

            var taken = new List<Area> { plan.Belfry, StartFlat };
            taken.AddRange(plan.Entrances);
            for (int left = Pick(chance, recipe.Houses); left > 0; left--)
            {
                int width = Pick(chance, recipe.HouseWidth);
                int side = recipe.Edge + recipe.PlacesApart;
                Area HouseAt(int x) => new Area(x, recipe.FlatRow, width, recipe.HouseHeight);
                Area house = HouseAt(PickColumn(chance, side, recipe.Width - side - width,
                    x => IsApart(HouseAt(x), taken)) ?? throw new NoRoom("a house"));
                taken.Add(house);
                plan.Houses.Add(house);
                Reserve(house);
            }

            var slots = new List<int>();
            for (int slot = 0; slot < recipe.SlotColumns; slot++)
                if (!plan.Entrances.Exists(entrance => SlotOf(entrance.X) == slot))
                    slots.Add(slot);
            Shuffle(chance, slots);
            cellars.Add((slots[0], 1));
            room = (slots[1], 0);
        }

        private void ChooseEntrances(Chance chance, int away)
        {
            var taken = new List<Area> { plan.Belfry };
            void Add(int least, int most)
            {
                Area EntranceAt(int x) => new Area(x, recipe.FlatRow, recipe.ShaftWidth, 1);
                plan.Entrances.Add(EntranceAt(PickColumn(chance, least, most - recipe.ShaftWidth + 1,
                    x => IsApart(EntranceAt(x), taken)) ?? throw new NoRoom("an entrance")));
            }

            Amount far = recipe.EntranceFromStart;
            int start = recipe.StartColumn;
            Add(away > 0 ? start + far.Least : start - far.Most, away > 0 ? start + far.Most : start - far.Least);
            foreach (int slot in recipe.EntranceSlots)
                Add(SlotStart(slot), SlotStart(slot + 1) - 1);
        }

        private bool IsApart(Area area, List<Area> taken) => !taken.Exists(other => area.ColumnsFrom(other) < recipe.PlacesApart);

        // The start and as far as its lamp can be, with the sky over them.
        private Area StartZone => new Area(recipe.StartColumn - recipe.LampFromStart.Most, recipe.FlatRow,
            2 * recipe.LampFromStart.Most + 1, recipe.StartSky + 1);
        private Area StartFlat => new Area(recipe.StartFlat.Least, recipe.FlatRow, recipe.StartFlat.Most - recipe.StartFlat.Least + 1, 1);
        private int SlotStart(int slot) => recipe.FirstSlot + slot * recipe.SlotWidth;
        private int SlotOf(int x) => (x - recipe.FirstSlot) / recipe.SlotWidth;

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

            for (int i = 0; i < recipe.MobStretches; i++)
            {
                Area stretch = PickStretch(chance, flats);
                Flatten(stretch.X, stretch.Right, stretch.Y);
                plan.MobStretches.Add(stretch);
            }

            plan.Surface = new int[recipe.Width];
            for (int x = 0; x < recipe.Width; x++)
                plan.Surface[x] = isFixed[x] > 0 ? isFixed[x] : NextRow(chance, x, isFixed);
        }

        /// <summary>A shorter one if the length that was drawn fits nowhere.</summary>
        private Area PickStretch(Chance chance, List<Area> flats)
        {
            for (int width = Pick(chance, recipe.MobStretchWidth); width >= recipe.MobStretchWidth.Least; width--)
            {
                int? x = PickColumn(chance, recipe.Edge, recipe.Width - recipe.Edge - width, from =>
                {
                    var stretch = new Area(from, 0, width, 1);
                    bool isFar = stretch.Right < recipe.StartColumn - recipe.MobStretchFromStart || from > recipe.StartColumn + recipe.MobStretchFromStart;
                    if (!isFar || flats.Exists(flat => flat.ColumnsFrom(stretch) < 1))
                        return false;
                    // Its neighbours may be too far apart in height for anything between them.
                    Amount rows = RowsBetween(flats, stretch);
                    return rows.Least <= rows.Most;
                });
                if (x != null)
                    return new Area(x.Value, Pick(chance, RowsBetween(flats, new Area(x.Value, 0, width, 1))), width, 1);
            }
            throw new NoRoom("a flat stretch for Mobs");
        }

        /// <summary>How low and high a stretch may be so that no step to its neighbours is too steep. Least is above most if none fits.</summary>
        private Amount RowsBetween(List<Area> flats, Area stretch)
        {
            int least = recipe.SurfaceRows.Least, most = recipe.SurfaceRows.Most;
            foreach (Area flat in flats)
            {
                int reach = recipe.SteepestStep * (flat.ColumnsFrom(stretch) + 1);
                least = Math.Max(least, flat.Y - reach);
                most = Math.Min(most, flat.Y + reach);
            }
            return new Amount(least, most);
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
            var (border, hardBand) = GroundLines(chance, recipe);
            plan.LayerBorder = border;
            for (int x = 0; x < recipe.Width; x++)
                for (int y = 0; y < recipe.Height; y++)
                {
                    bool isEdge = x < recipe.Edge || x >= recipe.Width - recipe.Edge || y < recipe.Edge;
                    BlockKind kind = isEdge ? BlockKind.Frame
                        : y > plan.Surface[x] ? BlockKind.None
                        : y <= hardBand[x] ? BlockKind.HardStone
                        : GroundAt(x, y);
                    world[new Spot(x, y)] = new Block(kind, wall: y <= plan.Surface[x] ? WallKind.Stone : WallKind.None);
                }
        }

        private BlockKind GroundAt(int x, int y)
        {
            // Until the Meadow is laid the Small surface is level stone.
            if (recipe.IsSmall)
                return BlockKind.Stone;
            foreach (LandArea land in recipe.Areas)
                if (x >= land.Columns.Least && x <= land.Columns.Most && y >= land.Down)
                    return land.Ground;
            return BlockKind.Stone;
        }

        // Replaying this step also lets the check distinguish stone from hard stone inside a reservation.
        internal static (int[], int[]) GroundLines(Chance chance, WorldRecipe recipe) =>
            (WavyLine(chance, recipe.LayerBorderRows, recipe.Width), WavyLine(chance, recipe.HardBandRows, recipe.Width));

        private int[] WavyLine(Chance chance, Amount rows) => WavyLine(chance, rows, recipe.Width);

        /// <summary>
        /// Never more than one step between neighbours. In the hard band this is needed: whoever digs down to it
        /// must be able to climb out of every dent.
        /// </summary>
        private static int[] WavyLine(Chance chance, Amount rows, int width)
        {
            var line = new int[width];
            line[0] = Pick(chance, rows);
            for (int x = 1; x < line.Length; x++)
                line[x] = Math.Min(Math.Max(line[x - 1] + chance.Range(-1, 1), rows.Least), rows.Most);
            return line;
        }
    }
}
