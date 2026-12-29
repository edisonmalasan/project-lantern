using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// What sort of place a chamber is, so that no two beside each other look alike: docs/sandbox/ticket-chamber-kinds.md.
    /// The numbers are saved with a World: never change one.
    /// </summary>
    public enum ChamberKind : byte
    {
        /// <summary>The first World's, and the small rooms.</summary>
        None = 0,
        IcicleHall = 1,
        FrozenStore = 2,
        SnowCellar = 3,
        Crevasse = 4,
        SandFunnel = 5,
        PaintedHall = 6,
        JarCellar = 7,
        WellShaft = 8,
        Street = 9,
        PipeWorks = 10,
        Workshop = 11,
        StoreHouse = 12,
        /// <summary>One store house in a World has shelves full of pots.</summary>
        PotRun = 13,
        ClockPit = 14,
        Dripstone = 15,
        DryLake = 16,
        OldMine = 17,
        GemGrotto = 18,
        TallShaft = 19,
        RubbleSlope = 20,
        /// <summary>From here on the great places, each of them drawn whole: GreatPlace.</summary>
        IceHall = 21,
        /// <summary>The chamber is the burrow that goes by under it.</summary>
        Tomb = 22,
        /// <summary>The Old Mine, one gallery for two chambers. OldMine is a chamber like others.</summary>
        MineGallery = 23,
        /// <summary>One cave for four chambers. The upper two are only the ways' and have no floor.</summary>
        GreatCave = 24,
        /// <summary>The room of the Mother Lode lies under a chamber, in place of none. Its cave counts as its inside.</summary>
        MotherLode = 25
    }

    /// <summary>
    /// The things a kind adds to a chamber whose ledges, hook and ways are there already, as the letters of the sheet. A
    /// thing is cut short or left out where it would be in the way, never moved. Columns count from 0 at the left wall, rows
    /// from 1 where a player stands; row 0 is the floor.
    /// </summary>
    public sealed class ChamberThings
    {
        /// <summary>From so many columns on a chamber has twice as many things. And how high one is for a second row of icicles.</summary>
        public const int Wide = 28, High = 11;
        /// <summary>The first column of a niche from its side wall, and the size of a niche.</summary>
        private const int NicheFrom = 3, NicheWidth = 3, NicheDepth = 2;
        /// <summary>So many rows over the higher ledge a head comes when a player jumps across to it.</summary>
        private const int JumpHeight = 4;
        /// <summary>The row of the lowest ledges, and how many columns one jumps up to them.</summary>
        private const int LowestLedge = 3, JumpAcross = 5;

        private readonly ChamberKind kind;
        private readonly Area inside;
        private readonly IReadOnlyList<Area> ledges;
        private readonly int middle;
        private readonly List<(Spot Spot, char Letter)> things = new List<(Spot Spot, char Letter)>();

        /// <summary>The hook, if it has one.</summary>
        public Spot? Hook;
        /// <summary>On the road: where nothing may stand.</summary>
        public Area? RoadRoom;
        /// <summary>Whether a Spot belongs to a way.</summary>
        public Predicate<Spot> IsWay = _ => false;
        /// <summary>Whether this ground must stay whole, because of a way under it for example.</summary>
        public Predicate<Area> MustStay = _ => false;
        /// <summary>Whether a way runs somewhere under this column.</summary>
        public Predicate<int> HasWayUnder = _ => false;
        /// <summary>
        /// Whether a dip is cut short so that one still jumps from its rim to the lowest ledges. Without it a rare World of 800
        /// is thrown away, and those Worlds stay as they are.
        /// </summary>
        public bool KeepsLedgesInReach;
        /// <summary>A crevasse's: how thick its walls of ice are.</summary>
        public int LeftWall = 2, RightWall = 2;
        /// <summary>A rubble slope's: on which side the heap lies.</summary>
        public bool IsRight = true;
        /// <summary>Which niches of clear ice it has, the one at the left and the one at the right.</summary>
        public bool HasLeftNiche, HasRightNiche;

        public ChamberThings(ChamberKind kind, Area inside, IReadOnlyList<Area> ledges)
        {
            this.kind = kind;
            this.inside = inside;
            this.ledges = ledges;
            middle = inside.Width / 2;
        }

        /// <summary>
        /// Each Spot that changes, and to what: n snow, I ice, j clear ice, a sand, U cut sandstone, # stone, r rubble,
        /// w a crate, - a Platform, p a pot, and . for ground that is taken away. Asked once.
        /// </summary>
        public IReadOnlyList<(Spot Spot, char Letter)> All()
        {
            if (HasLeftNiche)
                AddNiche(NicheFrom);
            if (HasRightNiche)
                AddNiche(inside.Width - NicheFrom - NicheWidth);
            switch (kind)
            {
                case ChamberKind.IcicleHall:
                    Fill(0, inside.Width - 1, inside.Height + 1, inside.Height + 2, 'I');
                    for (int column = 3; column < inside.Width - 2; column += 4)
                        Hang(column, inside.Height < High ? 1 : 2, 'I');
                    break;
                case ChamberKind.SnowCellar:
                    Fill(0, inside.Width - 1, -2, 0, 'n');
                    if (RoadRoom == null)
                        BothSides(4, (from, _) =>
                        {
                            for (int i = 0; i < 4; i++)
                                Heap(from + i, i == 0 || i == 3 ? 1 : 2, 'n');
                        });
                    break;
                case ChamberKind.Crevasse:
                    AddIceWalls();
                    break;
                case ChamberKind.SandFunnel:
                    Dip(least: 9, deepest: 4, isSand: true);
                    break;
                case ChamberKind.JarCellar:
                    Fill(0, inside.Width - 1, 0, 0, 'U');
                    break;
                case ChamberKind.StoreHouse:
                    BothSides(2, (from, _) => AddCrate(from));
                    break;
                case ChamberKind.Dripstone:
                    for (int i = 0; 3 + 5 * i < inside.Width - 2; i++)
                        Hang(3 + 5 * i, new[] { 3, 1, 2 }[i % 3], '#');
                    for (int i = 0; 5 + 5 * i < inside.Width - 2; i++)
                        Heap(5 + 5 * i, 2 - i % 2, '#');
                    break;
                case ChamberKind.DryLake:
                    Dip(least: 7, deepest: 3, isSand: false);
                    break;
                case ChamberKind.GemGrotto:
                    foreach (int from in new[] { 3, inside.Width - 8 })
                        for (int i = 0; i < 5; i++)
                            Heap(from + i, 3 - Math.Abs(i - 2), '#');
                    break;
                case ChamberKind.RubbleSlope:
                    AddRubble();
                    break;
            }
            return things;
        }

        /// <summary>The ground round a niche, which nobody digs: else a spade gets in from the side.</summary>
        public Area NicheAt(bool isRight) =>
            new Area(inside.X + (isRight ? inside.Width - NicheFrom - NicheWidth : NicheFrom) - 1, inside.Y - NicheDepth - 2, NicheWidth + 2, NicheDepth + 2);

        private Spot At(int column, int row) => new Spot(inside.X + column, inside.Y + row - 1);

        private bool IsInTheMiddle(int column) => column >= middle - 1 && column <= middle + 2;

        // Air that no player needs: not in the middle, where ways come through, nor on or close to a ledge, round the hook, in
        // the road's place, in a way, or over a niche. The doors need no rule: no kind puts anything in the two columns beside a wall.
        private bool IsFree(int column, int row)
        {
            Spot spot = At(column, row);
            if (row > inside.Height || IsInTheMiddle(column) || IsWay(spot))
                return false;
            if (RoadRoom is Area room && room.Contains(spot))
                return false;
            if (Hook is Spot hook && Math.Abs(hook.X - spot.X) <= 1 && Math.Abs(hook.Y - spot.Y) <= 1)
                return false;
            if (row <= 3 && (HasLeftNiche && IsOverNiche(column, NicheFrom) || HasRightNiche && IsOverNiche(column, inside.Width - NicheFrom - NicheWidth)))
                return false;
            foreach (Area ledge in ledges)
                if (ledge.HasColumn(spot.X) && spot.Y >= ledge.Y - 1 && spot.Y <= ledge.Y + 2)
                    return false;
            return true;
        }

        private static bool IsOverNiche(int column, int from) => column >= from && column < from + NicheWidth;

        private void Add(int column, int row, char letter) => things.Add((At(column, row), letter));

        private void Fill(int from, int to, int down, int up, char letter)
        {
            for (int column = from; column <= to; column++)
                for (int row = down; row <= up; row++)
                    if (!IsWay(At(column, row)) && !(row <= 0 && (HasLeftNiche && NicheAt(false).Contains(At(column, row)) || HasRightNiche && NicheAt(true).Contains(At(column, row)))))
                        Add(column, row, letter);
        }

        // Ledges are Platforms, so one jumps up through a ledge that lies over another. Where the nearest lower one lies beside
        // it, one jumps across, and needs the air between the two.
        private bool IsInAJump(int column, int row)
        {
            Spot spot = At(column, row);
            foreach (Area ledge in ledges)
            {
                Area? nearest = null;
                foreach (Area lower in ledges)
                    if (lower.Y < ledge.Y && (nearest == null || lower.Y > nearest.Value.Y
                        || lower.Y == nearest.Value.Y && lower.ColumnsFrom(ledge) < nearest.Value.ColumnsFrom(ledge)))
                        nearest = lower;
                if (!(nearest is Area from) || from.ColumnsFrom(ledge) < 0 || spot.Y < from.Y || spot.Y > ledge.Y + JumpHeight)
                    continue;
                (int first, int last) = from.X > ledge.X ? (ledge.Right, from.X) : (from.Right, ledge.X);
                if (spot.X >= first && spot.X <= last)
                    return true;
            }
            return false;
        }

        // From the ceiling down.
        private void Hang(int column, int length, char letter)
        {
            for (int row = inside.Height; row > inside.Height - length && IsFree(column, row) && !IsInAJump(column, row); row--)
                Add(column, row, letter);
        }

        // From the floor up. How high it has become.
        private int Heap(int column, int height, char letter)
        {
            int row = 1;
            for (; row <= height && IsFree(column, row); row++)
                Add(column, row, letter);
            return row - 1;
        }

        // One thing so wide on each side of the middle, and two from Wide on: each is 6 columns from the next one.
        private void BothSides(int width, Action<int, bool> add)
        {
            for (int i = 0; i < (inside.Width < Wide ? 1 : 2); i++)
            {
                add(3 + 6 * i, false);
                add(inside.Width - 3 - 6 * i - width, true);
            }
        }

        private void AddCrate(int from)
        {
            int high = 0;
            while (high < 2 && IsFree(from, high + 1) && IsFree(from + 1, high + 1))
                high++;
            for (int row = 1; row <= high; row++)
                for (int column = from; column <= from + 1; column++)
                    Add(column, row, 'w');
            // The pot may stand close under a ledge, but not in it.
            Spot pot = At(from, high + 1);
            foreach (Area ledge in ledges)
                if (ledge.Contains(pot))
                    return;
            if (high > 0 && !IsWay(pot))
                Add(from, high + 1, 'p');
        }

        // The walls stand out over the doors. Its lowest bridge goes on under them.
        private void AddIceWalls()
        {
            for (int column = 0; column < inside.Width; column++)
            {
                if (column >= LeftWall && column < inside.Width - RightWall)
                    continue;
                if (!IsWay(At(column, 3)))
                    Add(column, 3, '-');
                for (int row = 4; row <= inside.Height; row++)
                    if (!IsWay(At(column, row)))
                        Add(column, row, 'I');
            }
        }

        // One deeper in each column, on each side of the middle that is wide enough.
        private void Dip(int least, int deepest, bool isSand)
        {
            foreach ((int first, int last) in new[] { (0, middle - 2), (middle + 3, inside.Width - 1) })
            {
                (int from, int to) = KeepsLedgesInReach ? WithLedgesInReach(first, last) : (first, last);
                int under = deepest + (isSand ? 1 : 0);
                if (to - from + 1 < least || MustStay(new Area(inside.X + from, inside.Y - 1 - under, to - from + 1, under + 1)))
                    continue;
                for (int column = from; column <= to; column++)
                {
                    int depth = Math.Min(deepest, Math.Min(column - from, to - column));
                    for (int row = 0; row > -depth; row--)
                        Add(column, row, '.');
                    for (int row = -depth; isSand && row > -depth - 2; row--)
                        Add(column, row, 'a');
                }
            }
        }

        // The rim that is nearer to a ledge out of reach comes up to it.
        private (int From, int To) WithLedgesInReach(int from, int to)
        {
            foreach (Area ledge in ledges)
            {
                int left = ledge.X - inside.X - JumpAcross, right = ledge.Right - inside.X + JumpAcross;
                if (ledge.Y != At(0, LowestLedge).Y || left <= from || right >= to)
                    continue;
                if (left - from <= to - right)
                    from = left;
                else
                    to = right;
            }
            return (from, to);
        }

        private void AddNiche(int from)
        {
            for (int column = from; column < from + NicheWidth; column++)
            {
                Add(column, 0, 'j');
                for (int row = -1; row >= -NicheDepth; row--)
                    Add(column, row, row == -NicheDepth && column == from + NicheWidth / 2 ? 'p' : '.');
            }
        }

        // One higher every second column away from the middle, and down again before the wall. It falls when someone digs under
        // it, so none lies over a way.
        private void AddRubble()
        {
            int from = middle + 3, to = inside.Width - 3;
            if (!IsRight)
                (from, to) = (middle - 2, 2);
            int step = IsRight ? 1 : -1, length = Math.Abs(to - from) + 1;
            for (int i = 0; i < length; i++)
            {
                int column = from + step * i;
                if (!HasWayUnder(inside.X + column))
                    Heap(column, Math.Min(3, Math.Min(1 + i / 2, length - i)), 'r');
            }
        }
    }
}
