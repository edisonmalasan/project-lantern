using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// A careful test player on the grid of Blocks: docs/sandbox/first-world-maker.md, section 3. It asks less than
    /// real players can do, so what it reaches, they reach. Falling never hurts it.
    /// </summary>
    public sealed class Walker
    {
        private const int JumpAcross = 5, DashAcross = 9, JumpUp = 3, ThreadLength = 6, SwingAcross = 5;
        /// <summary>The stage of the pick a player starts with.</summary>
        private const int FirstPick = 1;

        private readonly int width, height;
        private readonly bool[] isSolid, isAir, holdsThread, opens;

        /// <summary>isProtected names Spots that nobody digs.</summary>
        public Walker(World world, IEnumerable<Find> finds, Predicate<Spot> isProtected = null)
        {
            width = world.Width;
            height = world.Height;
            isSolid = new bool[width * height];
            isAir = new bool[width * height];
            holdsThread = new bool[width * height];
            opens = new bool[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    var spot = new Spot(x, y);
                    Block block = world[spot];
                    int at = y * width + x;
                    isSolid[at] = block.IsSolid;
                    isAir[at] = block.Kind == BlockKind.None;
                    holdsThread[at] = block.HoldsThread;
                    opens[at] = !block.IsSolid || Digging.SecondsFor(block, FirstPick) != null && isProtected?.Invoke(spot) != true;
                }
            foreach (Find find in finds)
                if (find.Kind == FindKind.Hook)
                    holdsThread[find.Spot.Y * width + find.Spot.X] = true;
        }

        /// <summary>Whether a player can stand there: two free rows, and something under the feet.</summary>
        public static bool IsStanding(World world, Spot spot) =>
            !world[spot].IsSolid && !world[new Spot(spot.X, spot.Y + 1)].IsSolid && world[new Spot(spot.X, spot.Y - 1)].Kind != BlockKind.None;

        /// <summary>Goes everywhere it can from here. Digging, it uses the first pick and leaves the World as it is.</summary>
        public Walk From(Spot start, bool digs)
        {
            var reached = new bool[width * height];
            // For each place reached, a chain of the places it was reached from.
            var chain = new int[width * height];
            var from = new List<int> { 0 };
            var next = new List<int> { 0 };

            int first = start.Y * width + start.X;
            var order = new List<int> { first };
            reached[first] = true;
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
            return new Walk(width, height, reached, comesHome);
        }

        private bool IsSolid(int x, int y) => x < 0 || x >= width || y < 0 || y >= height || isSolid[y * width + x];
        private bool Opens(int x, int y) => x >= 0 && x < width && y >= 0 && y < height && opens[y * width + x];
        private bool IsAir(int x, int y) => x >= 0 && x < width && y >= 0 && y < height && isAir[y * width + x];

        /// <summary>Everywhere one move leads, each place once.</summary>
        private sealed class Moves
        {
            private readonly Walker walker;
            private readonly List<int> found = new List<int>();
            // Which place each Spot was last found from.
            private readonly int[] foundFrom;
            // How far a thread carries to each side while the player is this many rows above where they started.
            private readonly int[] swingLeft = new int[ThreadLength], swingRight = new int[ThreadLength];
            private int source;

            public Moves(Walker walker)
            {
                this.walker = walker;
                foundFrom = new int[walker.width * walker.height];
                Array.Fill(foundFrom, -1);
            }

            public List<int> From(int place, bool digs)
            {
                found.Clear();
                source = place;
                int x = place % walker.width, y = place / walker.width;
                Swing(x, y);
                // Up the column, then along a row, then down a column: every cell and the one above it must be free.
                // Along looks at the one above, in this column too.
                for (int up = 0; up < ThreadLength && !walker.IsSolid(x, y + up); up++)
                {
                    Along(x, y, up, 1, swingRight[up]);
                    Along(x, y, up, -1, swingLeft[up]);
                }
                if (digs)
                    Dig(x, y);
                return found;
            }

            private void Along(int x, int y, int up, int side, int swing)
            {
                int farthest = Math.Max(swing, up <= JumpUp ? DashAcross : -1);
                for (int across = 0; across <= farthest; across++)
                {
                    int to = x + side * across;
                    if (walker.IsSolid(to, y + up) || walker.IsSolid(to, y + up + 1))
                        return;
                    // A dash jump leads no higher than it began. Neither do the others lead higher than a jump.
                    int highest = across <= swing || across <= JumpAcross && up <= JumpUp ? y + JumpUp
                        : up <= JumpUp ? y : -1;
                    for (int row = y + up; !walker.IsSolid(to, row); row--)
                        if (row <= highest && !walker.IsAir(to, row - 1))
                            Find(to, row);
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
        private readonly int width, height;
        private readonly bool[] reached, comesHome;

        internal Walk(int width, int height, bool[] reached, bool[] comesHome)
        {
            this.width = width;
            this.height = height;
            this.reached = reached;
            this.comesHome = comesHome;
        }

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

        private bool IsInside(Spot spot) => spot.X >= 0 && spot.X < width && spot.Y >= 0 && spot.Y < height;
    }
}
