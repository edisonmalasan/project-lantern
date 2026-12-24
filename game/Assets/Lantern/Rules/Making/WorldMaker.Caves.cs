using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // Steps 4 and 5: chambers to swing in, and the tunnels and shafts that join them.
    public sealed partial class WorldMaker
    {
        private void CutChambers(Chance chance)
        {
            foreach (bool isUpper in new[] { false, true })
                for (int slot = 0; slot < recipe.SlotColumns; slot++)
                {
                    bool isCellar = isUpper && slot == cellarSlot, isRoom = !isUpper && slot == roomSlot;
                    bool isSmall = isCellar || isRoom;
                    int width = isCellar ? recipe.CellarWidth : isRoom ? recipe.RoomWidth : Pick(chance, recipe.ChamberWidth);
                    int height = isCellar ? recipe.CellarHeight : isRoom ? recipe.RoomHeight : Pick(chance, recipe.ChamberHeight);
                    // The outer wall of a small room stays inside the margin too.
                    int margin = recipe.SlotMargin + (isSmall ? 1 : 0);
                    Amount rows = isUpper ? recipe.UpperRows : recipe.LowerRows;
                    var inside = new Area(
                        chance.Range(SlotStart(slot) + margin, SlotStart(slot + 1) - margin - width),
                        chance.Range(rows.Least, rows.Most - height + 1), width, height);

                    var chamber = new Chamber(inside, slot, isUpper, isSmall);
                    plan.Chambers.Add(chamber);
                    Cut(inside);
                    if (isSmall)
                        plan.Reserved.Add(inside.Around(1));
                    if (isCellar)
                        AddCellarLedges(chamber);
                    else if (!isRoom)
                    {
                        AddLedges(chance, chamber);
                        AddHook(chamber);
                    }
                    foreach (Area ledge in chamber.Ledges)
                        LayPlatform(ledge);
                }
        }

        private void AddLedges(Chance chance, Chamber chamber)
        {
            Area inside = chamber.Inside;
            int each = inside.Width >= recipe.TwoLedgesFromWidth ? 2 : 1;
            for (int level = 1; level <= recipe.LedgeLevels; level++)
            {
                // Who stands on it needs two free rows.
                int standing = chamber.Floor + level * recipe.LedgeStep;
                if (standing + 1 > inside.Top)
                    return;
                for (int i = 0; i < each; i++)
                {
                    int width = Pick(chance, recipe.LedgeWidth);
                    int least = inside.X, most = inside.Right - width + 1;
                    bool isAtWall = false;
                    if (level == 1)
                        // Every second one touches a side wall, where a pipe mouth can be reached from it.
                        isAtWall = chance.Range(0, 1) == 0;
                    else
                    {
                        Area below = chamber.Ledges[chamber.Ledges.Count - each];
                        least = Math.Max(least, below.X - recipe.LedgeReach - width);
                        most = Math.Min(most, below.Right + recipe.LedgeReach + 1);
                    }
                    var sameRow = chamber.Ledges.FindAll(other => other.Y == standing - 1);
                    chamber.Ledges.Add(FindRoom(chance, "a ledge", sameRow, 1, () =>
                        new Area(isAtWall ? (chance.Range(0, 1) == 0 ? least : most) : chance.Range(least, most), standing - 1, width, 1)));
                }
            }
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
            if (chamber.Inside.Width < recipe.HookFromWidth)
                return;
            var hook = new Spot(chamber.Middle, chamber.Floor + recipe.HookRow);
            while (chamber.Ledges.Exists(ledge => ledge.Contains(hook)))
                hook = new Spot(hook.X, hook.Y + 1);
            plan.Finds.Add(new Find(FindKind.Hook, hook));
        }

        private void CutWays(Chance chance)
        {
            foreach (bool isUpper in new[] { false, true })
                for (int slot = 0; slot + 1 < recipe.SlotColumns; slot++)
                    JoinNeighbours(ChamberAt(slot, isUpper), ChamberAt(slot + 1, isUpper));

            var slots = new List<int>();
            for (int slot = 0; slot < recipe.SlotColumns; slot++)
                if (slot != cellarSlot && slot != roomSlot)
                    slots.Add(slot);
            Shuffle(chance, slots);
            int crossings = Pick(chance, recipe.Crossings);
            for (int i = 0; i < crossings; i++)
                JoinUpperToLower(ChamberAt(slots[i], true), ChamberAt(slots[i], false));

            foreach (Area entrance in plan.Entrances)
            {
                Chamber chamber = ChamberAt(SlotOf(entrance.X), true);
                CutShaft(entrance.X, chamber.Floor, entrance.Y);
                Area inside = chamber.Inside;
                if (entrance.X < inside.X)
                    CutTunnel(entrance.X, inside.X - 1, chamber.Floor);
                else if (entrance.Right > inside.Right)
                    CutTunnel(inside.Right + 1, entrance.Right, chamber.Floor);
            }
        }

        private Chamber ChamberAt(int slot, bool isUpper) =>
            plan.Chambers.Find(chamber => chamber.Slot == slot && chamber.IsUpper == isUpper);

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

        private void JoinUpperToLower(Chamber upper, Chamber lower)
        {
            int from = ShaftAround(upper.Middle), to = ShaftAround(lower.Middle);
            CutTunnel(Math.Min(from, to), Math.Max(from, to) + recipe.ShaftWidth - 1, recipe.CrossingRow);
            CutShaft(from, recipe.CrossingRow, upper.Floor - 1);
            CutShaft(to, lower.Floor, recipe.CrossingRow - 1);
        }

        private int ShaftAround(int column) => column - 1;

        private void CutTunnel(int from, int to, int floor)
        {
            var space = new Area(from, floor, to - from + 1, recipe.TunnelHeight);
            Cut(space);
            plan.Ways.Add(new Way(space, isShaft: false));
        }

        /// <summary>
        /// From the row in which a player stands at the bottom to the platform at the top. The platforms between are
        /// counted from below, so that in a chamber they lie in the same rows as its ledges.
        /// </summary>
        private void CutShaft(int x, int floor, int top)
        {
            var space = new Area(x, floor, recipe.ShaftWidth, top - floor + 1);
            Cut(space);
            plan.Ways.Add(new Way(space, isShaft: true));
            for (int y = floor + recipe.LedgeStep - 1; y < top; y += recipe.LedgeStep)
                LayPlatform(new Area(x, y, recipe.ShaftWidth, 1));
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
                if (!plan.Finds.Exists(find => find.Kind == FindKind.Hook && find.Spot == spot))
                    world[spot] = new Block(BlockKind.Timber, BlockShape.Platform, world[spot].Wall);
            }
        }
    }
}
