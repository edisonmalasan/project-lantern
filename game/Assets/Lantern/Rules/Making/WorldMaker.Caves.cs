using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // Steps 4 and 5: chambers to swing in, and the tunnels and shafts that join them.
    public sealed partial class WorldMaker
    {
        private void CutChambers(Chance chance)
        {
            bool isLarger = recipe.Areas.Length > 0;
            for (int row = 0; row < recipe.SlotRows.Length; row++)
                for (int slot = 0; slot < recipe.SlotColumns; slot++)
                {
                    if (taken.Contains((slot, row)))
                        continue;
                    bool isCellar = cellars.Contains((slot, row)), isRoom = room == (slot, row);
                    bool isSmall = isCellar || isRoom;
                    int width = isCellar ? recipe.CellarWidth : isRoom ? recipe.RoomWidth : Pick(chance, recipe.ChamberWidth);
                    int height = isCellar ? recipe.CellarHeight : isRoom ? recipe.RoomHeight : Pick(chance, recipe.ChamberHeight);
                    // The outer wall of a small room stays inside the margin too.
                    int margin = recipe.SlotMargin + (isSmall ? 1 : 0);
                    bool isOnTheRoad = IsOnTheRoad(slot, row);
                    // The road goes through its chambers on one level.
                    Amount rows = isOnTheRoad ? new Amount(recipe.RoadRow, recipe.RoadRow + height - 1) : recipe.SlotRows[row];
                    int least = SlotStart(slot) + margin, most = SlotStart(slot + 1) - margin - width;
                    var inside = new Area(
                        isLarger && !isSmall && IsOverTheMine(slot, row)
                            ? PickColumn(chance, least, most, left => MayHaveALift(left + width / 2)) ?? throw new NoRoom("a chamber over the Old Mine")
                            : chance.Range(least, most),
                        chance.Range(rows.Least, rows.Most - height + 1), width, height);

                    var chamber = new Chamber(inside, slot, isUpper: row >= recipe.SlotRows.Length / 2, isSmall);
                    plan.Chambers.Add(chamber);
                    Cut(inside);
                    if (isSmall)
                        Reserve(inside.Around(1));
                    if (!isLarger)
                        LayLedges(chance, chamber, row);
                }
            if (!isLarger)
                return;
            // A kind looks at the chambers beside it, and some kinds have ledges of their own.
            ChooseKinds(ChanceOf(51));
            foreach (Chamber chamber in plan.Chambers)
                LayLedges(chance, chamber, recipe.SlotRowOf(chamber));
        }

        private void LayLedges(Chance chance, Chamber chamber, int row)
        {
            if (cellars.Contains((chamber.Slot, row)))
                AddCellarLedges(chamber);
            // Its ledges are drawn.
            else if (!chamber.IsGreatPlace && room != (chamber.Slot, row))
            {
                bool isOnTheRoad = IsOnTheRoad(chamber.Slot, row);
                AddLedgesOf(chance, chamber);
                for (int i = 0; isOnTheRoad && !HasRoomOverTheRoad(chamber); i++)
                {
                    if (i == RoomTries)
                        throw new NoRoom("the road through a chamber");
                    chamber.Ledges.Clear();
                    AddLedgesOf(chance, chamber);
                }
                AddHook(chamber);
                if (recipe.IsSmall)
                    LeaveShaftsFree(chamber);
            }
            foreach (Area ledge in chamber.Ledges)
                LayPlatform(ledge);
        }

        // A wide chamber mostly has a ledge in the way, so it is asked often. That costs next to nothing.
        private const int RoomTries = 2000;

        // The road below runs through the chambers of one row, under the side lands only: docs/sandbox/ticket-lands-places.md.
        private bool IsOnTheRoad(int slot, int row) =>
            recipe.RoadRow > 0 && recipe.SlotRows[row].Contains(recipe.RoadRow) && !recipe.CitySlots.Contains(slot);

        // Not where a way from above may come down through the chamber, with its Platforms.
        private bool HasRoomOverTheRoad(Chamber chamber) => RoomOverTheRoad(chamber) != null;

        private Area? RoomOverTheRoad(Chamber chamber)
        {
            var shaft = new Area(ShaftAround(chamber.Middle), chamber.Floor, recipe.ShaftWidth, recipe.RoadRoomHeight);
            for (int x = chamber.Inside.X; x + recipe.RoadRoomWidth - 1 <= chamber.Inside.Right; x++)
            {
                var room = new Area(x, chamber.Floor, recipe.RoadRoomWidth, recipe.RoadRoomHeight);
                if (room.ColumnsFrom(shaft) >= 0 && !chamber.Ledges.Exists(ledge => ledge.Y <= room.Top && room.ColumnsFrom(ledge) < 0))
                    return room;
            }
            return null;
        }

        private void AddLedges(Chance chance, Chamber chamber)
        {
            Area inside = chamber.Inside;
            // The long wall of a painted hall stays open.
            int each = inside.Width >= recipe.TwoLedgesFromWidth && chamber.Kind != ChamberKind.PaintedHall ? 2 : 1;
            bool hasPipes = chamber.Kind == ChamberKind.PipeWorks, wasLeft = false;
            for (int level = 1; level <= recipe.LedgeLevels; level++)
            {
                // Who stands on it needs two free rows.
                int standing = chamber.Floor + level * recipe.LedgeStep;
                if (standing + 1 > inside.Top)
                    return;
                List<Area> below = chamber.Ledges.FindAll(ledge => ledge.Y == standing - 1 - recipe.LedgeStep);
                // The lowest ones mostly touch a side wall, where a pipe mouth can be reached from them.
                bool isLeft = chance.Range(0, 1) == 0;
                // In the pipe works the second lies over the first, for mouths over the door.
                if (hasPipes && level == 2)
                    isLeft = wasLeft;
                wasLeft = isLeft;
                var row = new List<Area>();
                // The first may stand in the only place that the second could have had. Then both are placed anew.
                for (int i = 0; row.Count < each; i++)
                {
                    if (i == Tries)
                        throw new NoRoom("a ledge");
                    bool isAtWall = level == 1 && !chance.OneIn(8) || hasPipes && level <= 2;
                    Area? ledge = PickLedge(chance, chamber, standing - 1, isAtWall, isLeft == (row.Count == 0), row, below);
                    if (ledge == null)
                        row.Clear();
                    else
                        row.Add(ledge.Value);
                }
                chamber.Ledges.AddRange(row);
            }
        }

        /// <summary>A shorter one if the length that was drawn fits nowhere.</summary>
        private Area? PickLedge(Chance chance, Chamber chamber, int row, bool isAtWall, bool isLeft, List<Area> beside, List<Area> below)
        {
            Area inside = chamber.Inside;
            for (int width = Pick(chance, recipe.LedgeWidth); width >= recipe.LedgeWidth.Least; width--)
            {
                int last = inside.Right - width + 1;
                int? x = PickColumn(chance, isAtWall && !isLeft ? last : inside.X, isAtWall && isLeft ? inside.X : last, from =>
                {
                    var ledge = new Area(from, row, width, 1);
                    return !beside.Exists(other => other.ColumnsFrom(ledge) < 1)
                        && (below.Count == 0 || below.Exists(other => other.ColumnsFrom(ledge) <= recipe.LedgeReach));
                });
                if (x != null)
                    return new Area(x.Value, row, width, 1);
            }
            return null;
        }

        // Two low ledges and a high one between them.
        private static void AddCellarLedges(Chamber cellar)
        {
            Area inside = cellar.Inside;
            cellar.Ledges.Add(new Area(inside.X + 2, inside.Y + 2, 8, 1));
            cellar.Ledges.Add(new Area(inside.X + 14, inside.Y + 2, 8, 1));
            cellar.Ledges.Add(new Area(inside.X + 8, inside.Y + 5, 8, 1));
        }

        private void AddHook(Chamber chamber)
        {
            if (chamber.Inside.Width < recipe.HookFromWidth && chamber.Kind != ChamberKind.ClockPit && chamber.Kind != ChamberKind.TallShaft)
                return;
            var hook = new Spot(chamber.Middle, chamber.Floor + recipe.HookRow);
            // In a Small World a shaft may go through the chamber, with Platforms already.
            while (chamber.Ledges.Exists(ledge => ledge.Contains(hook)) || world[hook].Shape == BlockShape.Platform)
                hook = new Spot(hook.X, hook.Y + 1);
            Record(new Find(FindKind.Hook, hook));
        }

        private void CutWays(Chance chance)
        {
            for (int row = 0; row < recipe.SlotRows.Length; row++)
                for (int slot = 0; slot + 1 < recipe.SlotColumns; slot++)
                    if (IsOnTheRoad(slot, row) || IsOnTheRoad(slot + 1, row))
                        LayRoad(ChamberAt((slot, row)), ChamberAt((slot + 1, row)));
                    else if (!AreOneGreatPlace(ChamberAt((slot, row)), ChamberAt((slot + 1, row))))
                        JoinNeighbours(ChamberAt((slot, row)), ChamberAt((slot + 1, row)));

            for (int row = 1; row < recipe.SlotRows.Length; row++)
            {
                var slots = new List<int>();
                for (int slot = 0; slot < recipe.SlotColumns; slot++)
                    if (!ChamberAt((slot, row)).IsSmallRoom && !ChamberAt((slot, row - 1)).IsSmallRoom
                        && !(row == recipe.SlotRows.Length - 1 && slot == pegSlot)
                        && !(row == 1 && (slot == liftSlot || AreOneGreatPlace(ChamberAt((slot, row)), ChamberAt((slot, row - 1))))))
                        slots.Add(slot);
                Shuffle(chance, slots);
                // Whoever comes down into a side land finds the road right below.
                if (recipe.RoadRow > 0 && row == recipe.SlotRows.Length - 1)
                    foreach (int slot in plan.Entrances.ConvertAll(entrance => SlotOf(entrance.X)).FindAll(slot => !recipe.CitySlots.Contains(slot)))
                    {
                        slots.Remove(slot);
                        slots.Insert(0, slot);
                    }
                int crossings = Pick(chance, recipe.Crossings);
                for (int i = 0; i < crossings; i++)
                    JoinUpperToLower(ChamberAt((slots[i], row)), ChamberAt((slots[i], row - 1)), recipe.SlotRows[row].Least - recipe.CrossingUnder);
            }

            for (int i = 0; i < plan.Entrances.Count; i++)
            {
                Area entrance = plan.Entrances[i];
                Chamber chamber = ChamberUnder(entrance);
                // The near one is an open hole, so that nobody walks over it without seeing it.
                CutShaft(entrance.X, chamber.Floor, entrance.Y, hasTop: i > 0);
                Area inside = chamber.Inside;
                if (entrance.X < inside.X)
                    CutTunnel(entrance.X, inside.X - 1, chamber.Floor);
                else if (entrance.Right > inside.Right)
                    CutTunnel(inside.Right + 1, entrance.Right, chamber.Floor);
                // Its lowest Platform is one jump over its floor, which the way to the next chamber may have taken away.
                for (int x = entrance.X; recipe.Areas.Length > 0 && x <= entrance.Right; x++)
                    if (world[new Spot(x, chamber.Floor - 1)].Kind == BlockKind.None)
                        LayPlatform(new Area(x, chamber.Floor - 1, 1, 1));
            }
        }

        private Chamber ChamberAt((int Slot, int Row) place) =>
            plan.Chambers.Find(chamber => chamber.Slot == place.Slot && recipe.SlotRowOf(chamber) == place.Row);

        private Chamber ChamberUnder(Area entrance) => ChamberAt((SlotOf(entrance.X), recipe.SlotRows.Length - 1));

        private void JoinNeighbours(Chamber left, Chamber right)
        {
            int from = left.Inside.Right + 1, to = right.Inside.X - 1;
            if (left.Floor == right.Floor)
            {
                CutTunnel(from, to, left.Floor);
                return;
            }
            int shaft = ShaftAround((from + to) / 2);
            CutTunnel(from, shaft + recipe.ShaftWidth - 1, left.Floor);
            CutTunnel(shaft, to, right.Floor);
            int low = Math.Min(left.Floor, right.Floor), high = Math.Max(left.Floor, right.Floor);
            CutShaft(shaft, low, high - 1);
        }

        // Between two of its chambers it is level. Where the City begins it climbs to the City's floor, at that chamber's wall.
        private void LayRoad(Chamber left, Chamber right)
        {
            int from = left.Inside.Right + 1, to = right.Inside.X - 1;
            if (left.Floor == right.Floor)
            {
                CutTunnel(from, to, recipe.RoadRow, recipe.RoadHeight);
                return;
            }
            bool isCityRight = recipe.CitySlots.Contains(right.Slot);
            int city = isCityRight ? right.Floor : left.Floor;
            // One column from its wall, which may be that of a small room.
            int shaft = isCityRight ? to - recipe.ShaftWidth : from + 1;
            if (isCityRight)
                CutTunnel(from, shaft + recipe.ShaftWidth - 1, recipe.RoadRow, recipe.RoadHeight);
            else
                CutTunnel(shaft, to, recipe.RoadRow, recipe.RoadHeight);
            CutTunnel(isCityRight ? shaft : from, isCityRight ? to : shaft + recipe.ShaftWidth - 1, city, recipe.TunnelHeight);
            CutShaft(shaft, recipe.RoadRow, city - 1);
        }

        private void JoinUpperToLower(Chamber upper, Chamber lower, int crossingRow)
        {
            int from = ShaftAround(upper.Middle), to = ShaftAround(lower.Middle);
            CutTunnel(Math.Min(from, to), Math.Max(from, to) + recipe.ShaftWidth - 1, crossingRow);
            CutShaft(from, crossingRow, upper.Floor - 1);
            // Into the Great Cave it goes on down to the floor.
            CutShaft(to, lower.Kind == ChamberKind.GreatCave ? recipe.SlotRows[0].Least : lower.Floor, crossingRow - 1);
        }

        private int ShaftAround(int column) => column - 1;

        private void CutTunnel(int from, int to, int floor) => CutTunnel(from, to, floor, recipe.TunnelHeight);

        private void CutTunnel(int from, int to, int floor, int height)
        {
            var space = new Area(from, floor, to - from + 1, height);
            Cut(space);
            plan.Ways.Add(new Way(space, isShaft: false));
        }

        /// <summary>
        /// From the row in which a player stands at the bottom to the platform at the top, if it has one. The others are
        /// counted from below, so that in a chamber they lie in the same rows as its ledges.
        /// </summary>
        private void CutShaft(int x, int floor, int top, bool hasTop = true)
        {
            var space = new Area(x, floor, recipe.ShaftWidth, top - floor + 1);
            Cut(space);
            plan.Ways.Add(new Way(space, isShaft: true));
            for (int y = floor + recipe.LedgeStep - 1; y < top; y += recipe.LedgeStep)
                LayPlatform(new Area(x, y, recipe.ShaftWidth, 1));
            if (hasTop)
                LayPlatform(new Area(x, top, recipe.ShaftWidth, 1));
        }

        /// <summary>Takes the ground out and leaves the wall behind it. Platforms that are there already stay.</summary>
        private void Cut(Area area)
        {
            for (int x = area.X; x <= area.Right; x++)
                for (int y = area.Y; y <= area.Top; y++)
                {
                    var spot = new Spot(x, y);
                    if (world[spot].IsSolid)
                        world[spot] = world[spot].Dug();
                }
        }

        // Laid by nature, so to say: it does not count as built by a player.
        private void LayPlatform(Area area)
        {
            for (int x = area.X; x <= area.Right; x++)
            {
                var spot = new Spot(x, area.Y);
                if (!hooks.Contains(spot))
                    world[spot] = new Block(BlockKind.Timber, BlockShape.Platform, world[spot].Wall);
            }
        }
    }
}
