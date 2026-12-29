using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Who goes where on the grid of Blocks. It was made as a careful test player: docs/sandbox/first-world-maker.md,
    /// section 3. That one asks less than real players can do, so what it reaches, they reach. Mobs walk with it too,
    /// with their own moves. Falling never hurts.
    /// </summary>
    public sealed class Walker
    {
        /// <summary>The stage of the pick a player starts with.</summary>
        private const int FirstPick = 1;

        /// <summary>What somebody can do on their way, in Blocks.</summary>
        internal sealed class Gait
        {
            /// <summary>Up, onto what is no further than JumpAcross.</summary>
            public int JumpUp, JumpAcross;
            /// <summary>Further than that, to ground no higher than where the leap begins.</summary>
            public int DashAcross;
            /// <summary>0: no thread.</summary>
            public int ThreadLength, SwingAcross;
            /// <summary>A leap further than JumpAcross is only taken over a gap, never over ground.</summary>
            public bool FarOnlyOverGaps;
            /// <summary>Over no more places in a row without ground than this.</summary>
            public int GapsAcross = int.MaxValue;
            /// <summary>Of two ways with as many moves, the one that begins with the longer move.</summary>
            public bool FarthestFirst;
        }

        private static readonly Gait Player = new Gait { JumpAcross = 5, DashAcross = 9, JumpUp = 3, ThreadLength = 6, SwingAcross = 5 };

        private readonly Gait gait;
        // How many free rows whoever goes needs.
        private readonly int high;
        // Where in the World the Spots looked at begin, and how many there are.
        private readonly int left, bottom, width, height;
        private readonly bool[] isSolid, isAir, holdsThread, opens;

        public Walker(World world, IEnumerable<Find> finds)
        {
            gait = Player;
            high = 2;
            width = world.Width;
            height = world.Height;
            isSolid = new bool[width * height];
            isAir = new bool[width * height];
            holdsThread = new bool[width * height];
            opens = new bool[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    Block block = world[new Spot(x, y)];
                    int at = y * width + x;
                    isSolid[at] = block.IsSolid;
                    isAir[at] = !block.CarriesFeet;
                    holdsThread[at] = block.HoldsThread;
                    opens[at] = !block.IsSolid || Digging.SecondsFor(block, FirstPick) != null;
                }
            foreach (Find find in finds)
                if (find.Kind == FindKind.Hook)
                    holdsThread[find.Spot.Y * width + find.Spot.X] = true;
        }

        /// <summary>
        /// For somebody wide Spots wide and high Spots high, who does not dig. Only the Spots of area are looked at,
        /// which must lie in the World; beside and above it is as a wall. A place is named by the left one of its
        /// Spots.
        /// </summary>
        internal Walker(World world, Area area, int wide, int high, Gait gait)
        {
            this.gait = gait;
            this.high = high;
            left = area.X;
            bottom = area.Y;
            width = area.Width;
            height = area.Height;
            isSolid = new bool[width * height];
            isAir = new bool[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    bool solid = false, air = true;
                    for (int side = 0; side < wide; side++)
                    {
                        Block block = world[new Spot(left + x + side, bottom + y)];
                        solid |= block.IsSolid;
                        air &= !block.CarriesFeet;
                    }
                    isSolid[y * width + x] = solid;
                    isAir[y * width + x] = air;
                }
        }

        /// <summary>Whether a player can stand there: two free rows, and something under the feet.</summary>
        public static bool IsStanding(World world, Spot spot) =>
            !world[spot].IsSolid && !world[new Spot(spot.X, spot.Y + 1)].IsSolid && world[new Spot(spot.X, spot.Y - 1)].CarriesFeet;

        /// <summary>Goes everywhere it can from here. Digging, it uses the first pick and leaves the World as it is.</summary>
        public Walk From(Spot start, bool digs)
        {
            var reached = new bool[width * height];
            // For each place reached, a chain of the places it was reached from.
            var chain = new int[width * height];
            var from = new List<int> { 0 };
            var next = new List<int> { 0 };

            int first = (start.Y - bottom) * width + start.X - left;
            var order = new List<int> { first };
            reached[first] = true;
            // For each place reached, the one it was first reached from: the way there in the fewest moves.
            var via = new int[width * height];
            var moves = new Moves(this);
            for (int i = 0; i < order.Count; i++)
            {
                foreach (int to in moves.From(order[i], digs))
                {
                    from.Add(order[i]);
                    next.Add(chain[to]);
                    chain[to] = from.Count - 1;
                    if (reached[to])
                        continue;
                    reached[to] = true;
                    via[to] = order[i];
                    order.Add(to);
                }
            }

            // Backwards from the start: whoever is met here can come home.
            var comesHome = new bool[width * height];
            var back = new List<int> { first };
            comesHome[first] = true;
            for (int i = 0; i < back.Count; i++)
                for (int link = chain[back[i]]; link != 0; link = next[link])
                    if (!comesHome[from[link]])
                    {
                        comesHome[from[link]] = true;
                        back.Add(from[link]);
                    }
            return new Walk(left, bottom, width, height, reached, comesHome, order, via);
        }

        private bool IsSolid(int x, int y) => x < 0 || x >= width || y < 0 || y >= height || isSolid[y * width + x];

        private bool HasRoom(int x, int y)
        {
            for (int row = y; row < y + high; row++)
                if (IsSolid(x, row))
                    return false;
            return true;
        }

        private bool Opens(int x, int y) => x >= 0 && x < width && y >= 0 && y < height && opens[y * width + x];
        private bool IsAir(int x, int y) => y < 0 ? bottom > 0 : x >= 0 && x < width && y < height && isAir[y * width + x];

        /// <summary>Everywhere one move leads, each place once.</summary>
        private sealed class Moves
        {
            private readonly Walker walker;
            private readonly List<int> found = new List<int>();
            // Which place each Spot was last found from.
            private readonly int[] foundFrom;
            private readonly int JumpAcross, DashAcross, JumpUp, ThreadLength, SwingAcross;
            // How many rows above where it started a move may run.
            private readonly int rows;
            // How far a thread carries to each side while the player is this many rows above where they started.
            private readonly int[] swingLeft, swingRight;
            private int source;

            public Moves(Walker walker)
            {
                this.walker = walker;
                Gait gait = walker.gait;
                JumpAcross = gait.JumpAcross;
                DashAcross = gait.DashAcross;
                JumpUp = gait.JumpUp;
                ThreadLength = gait.ThreadLength;
                SwingAcross = gait.SwingAcross;
                rows = Math.Max(ThreadLength, JumpUp + 1);
                swingLeft = new int[rows];
                swingRight = new int[rows];
                foundFrom = new int[walker.width * walker.height];
                Array.Fill(foundFrom, -1);
            }

            public List<int> From(int place, bool digs)
            {
                found.Clear();
                source = place;
                int x = place % walker.width, y = place / walker.width;
                Swing(x, y);
                // Up the column, then along a row, then down a column: every cell and those above it, as high as whoever
                // goes, must be free. Along looks at those above, in this column too.
                for (int up = 0; up < rows && !walker.IsSolid(x, y + up); up++)
                {
                    Along(x, y, up, 1, swingRight[up]);
                    Along(x, y, up, -1, swingLeft[up]);
                }
                if (digs)
                    Dig(x, y);
                if (walker.gait.FarthestFirst)
                    found.Reverse();
                return found;
            }

            private void Along(int x, int y, int up, int side, int swing)
            {
                int farthest = Math.Max(swing, up <= JumpUp ? DashAcross : -1);
                int gap = 0;
                for (int across = 0; across <= farthest; across++)
                {
                    int to = x + side * across;
                    gap = walker.IsAir(to, y - 1) ? gap + 1 : 0;
                    if (gap > walker.gait.GapsAcross)
                        return;
                    if (!walker.HasRoom(to, y + up))
                        return;
                    // A dash jump leads no higher than it began. Neither do the others lead higher than a jump.
                    int highest = across <= swing || across <= JumpAcross && up <= JumpUp ? y + JumpUp
                        : up <= JumpUp ? y : -1;
                    for (int row = y + up; !walker.IsSolid(to, row); row--)
                        if (row <= highest && !walker.IsAir(to, row - 1))
                            Find(to, row);
                    // Ground on the way ends a leap that is only for gaps.
                    if (walker.gait.FarOnlyOverGaps && across > 0 && across >= JumpAcross && !walker.IsAir(to, y - 1))
                        return;
                }
            }

            private void Swing(int x, int y)
            {
                Array.Fill(swingLeft, -1);
                Array.Fill(swingRight, -1);
                for (int up = 2; up <= ThreadLength && !walker.IsSolid(x, y + up - 1); up++)
                    foreach (int side in new[] { 1, -1 })
                        for (int across = 0; across * across + up * up <= ThreadLength * ThreadLength; across++)
                        {
                            int anchor = x + side * across;
                            if (walker.IsSolid(anchor, y + up - 1))
                                break;
                            if (anchor < 0 || anchor >= walker.width || y + up >= walker.height || !walker.holdsThread[(y + up) * walker.width + anchor])
                                continue;
                            for (int row = 0; row <= up - 2; row++)
                            {
                                swingRight[row] = Math.Max(swingRight[row], side * across + SwingAcross);
                                swingLeft[row] = Math.Max(swingLeft[row], SwingAcross - side * across);
                            }
                        }
            }

            private void Dig(int x, int y)
            {
                foreach (int side in new[] { 1, -1 })
                {
                    int to = x + side;
                    if (!walker.Opens(to, y + 1))
                        continue;
                    // The sheet's move "one over and one down" is this one, and then straight down.
                    if (walker.Opens(to, y))
                        Land(to, y);
                    if (walker.Opens(to, y + 2) && walker.Opens(x, y + 2))
                        Land(to, y + 1);
                }
                if (walker.IsSolid(x, y - 1) && walker.Opens(x, y - 1))
                    Land(x, y - 1);
            }

            private void Land(int x, int y)
            {
                while (walker.IsAir(x, y - 1))
                    y--;
                Find(x, y);
            }

            private void Find(int x, int y)
            {
                int place = y * walker.width + x;
                if (foundFrom[place] == source)
                    return;
                foundFrom[place] = source;
                found.Add(place);
            }
        }
    }

    /// <summary>Where a Walker came.</summary>
    public sealed class Walk
    {
        private readonly int left, bottom, width, height;
        private readonly bool[] reached, comesHome;
        // The places reached, fewest moves first, and for each the one before it. The first is the start.
        private readonly List<int> order;
        private readonly int[] via;

        internal Walk(int left, int bottom, int width, int height, bool[] reached, bool[] comesHome, List<int> order, int[] via)
        {
            this.left = left;
            this.bottom = bottom;
            this.width = width;
            this.height = height;
            this.reached = reached;
            this.comesHome = comesHome;
            this.order = order;
            this.via = via;
        }

        // These three are for a Walk over a whole World.

        public bool Reaches(Spot spot) => IsInside(spot) && reached[spot.Y * width + spot.X];

        /// <summary>There from the start, and from there back to it.</summary>
        public bool ReachesAndReturns(Spot spot) => Reaches(spot) && comesHome[spot.Y * width + spot.X];

        /// <summary>Somewhere it came to and could not leave again for the start, if there is one.</summary>
        public Spot? Trap
        {
            get
            {
                for (int i = 0; i < reached.Length; i++)
                    if (reached[i] && !comesHome[i])
                        return new Spot(i % width, i / width);
                return null;
            }
        }

        /// <summary>All places it came to, the start too.</summary>
        internal IEnumerable<Spot> Places
        {
            get
            {
                foreach (int place in order)
                    yield return SpotOf(place);
            }
        }

        /// <summary>
        /// The first place on the way, in the fewest moves, to a place that will do: the start itself if that one
        /// does. Null if no place reached will do.
        /// </summary>
        internal Spot? TowardsOne(Predicate<Spot> willDo)
        {
            foreach (int place in order)
                if (willDo(SpotOf(place)))
                    return FirstStep(place);
            return null;
        }

        /// <summary>
        /// The first place on the way to the place for which away is smallest, of all it can reach and come back from.
        /// </summary>
        internal Spot TowardsNearest(Func<Spot, float> away)
        {
            int best = order[0];
            float bestAway = away(SpotOf(best));
            foreach (int place in order)
            {
                if (!comesHome[place])
                    continue;
                float here = away(SpotOf(place));
                if (here >= bestAway)
                    continue;
                best = place;
                bestAway = here;
            }
            return FirstStep(best);
        }

        private Spot FirstStep(int place)
        {
            while (place != order[0] && via[place] != order[0])
                place = via[place];
            return SpotOf(place);
        }

        private Spot SpotOf(int place) => new Spot(left + place % width, bottom + place / width);

        private bool IsInside(Spot spot) => spot.X >= 0 && spot.X < width && spot.Y >= 0 && spot.Y < height;
    }
}
