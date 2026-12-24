using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>A friend as the arrows need one. Health counts in any unit, as long as both numbers use it.</summary>
    public readonly struct FriendThere
    {
        public readonly int Player, Health, FullHealth;
        public readonly Body Body;
        public readonly bool IsGhost;

        public FriendThere(int player, Body body, int health, int fullHealth, bool isGhost)
        {
            Player = player;
            Body = body;
            Health = health;
            FullHealth = fullHealth;
            IsGhost = isGhost;
        }
    }

    public sealed class FriendArrow
    {
        public int Player;

        /// <summary>The middle of its disc, in pixels of the picture.</summary>
        public float X, Y;

        /// <summary>From you to the friend: 0 is right, 90 is up.</summary>
        public float Degrees;

        /// <summary>From middle to middle, to the nearest whole Block.</summary>
        public int Blocks;

        public bool Droops, IsEmber;

        /// <summary>The disc with its two lines of words.</summary>
        public ScreenArea Box;
    }

    public sealed class PingMark
    {
        public Ping Ping;
        public float X, Y, Degrees;
        public int Blocks;
        public ScreenArea Box;
    }

    /// <summary>
    /// The arrows to friends and the marks of pings that stand at the edge of the picture, because what they are about
    /// is not in it: screens-two.md, "Arrows to friends, and pings at the edge". No two lie on each other or on what is
    /// kept free. Ask in every picture; the screen waits a moment before it shows a new arrow.
    /// </summary>
    public sealed class EdgeMarks
    {
        // All in pixels, from the sheet.
        private const float Inward = 60, FromTheSides = 144;
        private const float Disc = 36, InwardAtSides = 288, HalfAtTop = 120, InwardAtTop = 112;
        private const float ApartAtSides = 96, ApartAtTop = 252;
        private const float FromKeptFree = 12;
        private const float Close = 0.01f;

        public IReadOnlyList<FriendArrow> Arrows { get; private set; }
        public IReadOnlyList<PingMark> Pings { get; private set; }

        private enum Side { Top, Right, Bottom, Left }

        private static readonly Side[] Sides = { Side.Top, Side.Right, Side.Bottom, Side.Left };

        /// <summary>A spot on the edge: the side, and how far along it, to the right or down.</summary>
        private struct EdgeSpot
        {
            public Side Side;
            public float Along;

            public EdgeSpot(Side side, float along)
            {
                Side = side;
                Along = along;
            }
        }

        private sealed class Edge
        {
            private readonly float across, up;

            public Edge(Picture picture)
            {
                across = picture.PixelsAcross;
                up = picture.PixelsUp;
            }

            private static bool IsUpright(Side side) => side == Side.Left || side == Side.Right;

            private float Low(Side side) => IsUpright(side) ? Inward : FromTheSides;

            private float High(Side side) => IsUpright(side) ? up - Inward : across - FromTheSides;

            private float Length(Side side) => High(side) - Low(side);

            public float X(EdgeSpot at) => at.Side == Side.Left ? Inward : at.Side == Side.Right ? across - Inward : at.Along;

            public float Y(EdgeSpot at) => at.Side == Side.Top ? Inward : at.Side == Side.Bottom ? up - Inward : at.Along;

            public ScreenArea Box(EdgeSpot at)
            {
                float x = X(at), y = Y(at);
                switch (at.Side)
                {
                    case Side.Top: return new ScreenArea(x - HalfAtTop, y - Disc, 2 * HalfAtTop, Disc + InwardAtTop);
                    case Side.Bottom: return new ScreenArea(x - HalfAtTop, y - InwardAtTop, 2 * HalfAtTop, Disc + InwardAtTop);
                    case Side.Left: return new ScreenArea(x - Disc, y - Disc, Disc + InwardAtSides, 2 * Disc);
                    default: return new ScreenArea(x - InwardAtSides, y - Disc, Disc + InwardAtSides, 2 * Disc);
                }
            }

            /// <summary>Where the line from a point inside the picture to one outside leaves it, moved inward.</summary>
            public EdgeSpot Toward(float fromX, float fromY, float toX, float toY)
            {
                float dx = toX - fromX, dy = toY - fromY;
                float sideways = dx > 0 ? (across - fromX) / dx : dx < 0 ? -fromX / dx : float.PositiveInfinity;
                float upward = dy > 0 ? (up - fromY) / dy : dy < 0 ? -fromY / dy : float.PositiveInfinity;
                Side side = sideways <= upward ? (dx < 0 ? Side.Left : Side.Right) : (dy < 0 ? Side.Top : Side.Bottom);
                float along = IsUpright(side) ? fromY + dy * Math.Min(sideways, upward) : fromX + dx * Math.Min(sideways, upward);
                return new EdgeSpot(side, Math.Max(Low(side), Math.Min(High(side), along)));
            }

            // Between the end of the top or bottom and the end of a side.
            private const float Corner = FromTheSides - Inward;

            // Round the edge: the top to the right, the right side down, the bottom to the left, the left side up.
            private float Round(EdgeSpot at)
            {
                float top = Length(Side.Top) + Corner, right = Length(Side.Right) + Corner;
                switch (at.Side)
                {
                    case Side.Top: return at.Along - Low(at.Side);
                    case Side.Right: return top + at.Along - Low(at.Side);
                    case Side.Bottom: return top + right + High(at.Side) - at.Along;
                    default: return 2 * top + right + High(at.Side) - at.Along;
                }
            }

            private float Way(EdgeSpot from, EdgeSpot to)
            {
                float whole = 2 * (Length(Side.Top) + Length(Side.Right)) + 4 * Corner;
                float one = Math.Abs(Round(from) - Round(to));
                return Math.Min(one, whole - one);
            }

            /// <summary>The stretches of one side where a middle may not stand.</summary>
            private List<(float From, float To)> Taken(Side side, IReadOnlyList<ScreenArea> keptFree, List<EdgeSpot> marks)
            {
                var taken = new List<(float, float)>();
                ScreenArea box = Box(new EdgeSpot(side, 0));
                float half = IsUpright(side) ? Disc : HalfAtTop;

                void Keep(ScreenArea area, float margin)
                {
                    bool meets = IsUpright(side)
                        ? area.X - margin < box.Right - Close && area.Right + margin > box.X + Close
                        : area.Y - margin < box.Bottom - Close && area.Bottom + margin > box.Y + Close;
                    if (meets)
                        taken.Add(IsUpright(side)
                            ? (area.Y - margin - half, area.Bottom + margin + half)
                            : (area.X - margin - half, area.Right + margin + half));
                }

                foreach (ScreenArea area in keptFree)
                    Keep(area, FromKeptFree);
                float apart = IsUpright(side) ? ApartAtSides : ApartAtTop;
                foreach (EdgeSpot mark in marks)
                    if (mark.Side == side)
                        taken.Add((mark.Along - apart, mark.Along + apart));
                    else
                        Keep(Box(mark), 0);
                return taken;
            }

            private bool IsFree(EdgeSpot at, List<(float From, float To)> taken) =>
                at.Along >= Low(at.Side) - Close && at.Along <= High(at.Side) + Close
                && !taken.Any(one => at.Along > one.From + Close && at.Along < one.To - Close);

            /// <summary>The free place with the shortest way round the edge; of two as far, the one more right or down.</summary>
            public EdgeSpot? Nearest(EdgeSpot wanted, IReadOnlyList<ScreenArea> keptFree, List<EdgeSpot> marks)
            {
                EdgeSpot? best = null;
                float shortest = float.MaxValue;
                foreach (Side side in Sides)
                {
                    List<(float From, float To)> taken = Taken(side, keptFree, marks);
                    var tries = new List<float> { Low(side), High(side) };
                    if (side == wanted.Side)
                        tries.Add(wanted.Along);
                    foreach ((float from, float to) in taken)
                    {
                        tries.Add(from);
                        tries.Add(to);
                    }
                    foreach (float along in tries)
                    {
                        var at = new EdgeSpot(side, along);
                        if (!IsFree(at, taken))
                            continue;
                        float way = Way(wanted, at);
                        bool isBetter = way < shortest - 0.5f
                            || way <= shortest + 0.5f && best.HasValue && X(at) + Y(at) > X(best.Value) + Y(best.Value);
                        if (!isBetter)
                            continue;
                        best = at;
                        shortest = Math.Min(shortest, way);
                    }
                }
                return best;
            }

            /// <summary>
            /// Those that would stand on each other on one free stretch share it: in their order, spread about their
            /// true places. Whom a short stretch has no room for stays at their own place.
            /// </summary>
            public void Spread(EdgeSpot[] places, float[] order, IReadOnlyList<ScreenArea> keptFree)
            {
                var nothing = new List<EdgeSpot>();
                var stretches = new Dictionary<(Side, float, float), List<int>>();
                for (int i = 0; i < places.Length; i++)
                {
                    Side side = places[i].Side;
                    float from = Low(side), to = High(side), along = places[i].Along;
                    foreach ((float takenFrom, float takenTo) in Taken(side, keptFree, nothing))
                    {
                        if (takenTo <= along + Close)
                            from = Math.Max(from, takenTo);
                        if (takenFrom >= along - Close)
                            to = Math.Min(to, takenFrom);
                    }
                    var key = (side, from, to);
                    if (!stretches.TryGetValue(key, out List<int> there))
                        stretches.Add(key, there = new List<int>());
                    there.Add(i);
                }

                foreach (KeyValuePair<(Side, float, float), List<int>> stretch in stretches)
                {
                    (Side side, float from, float to) = stretch.Key;
                    float apart = IsUpright(side) ? ApartAtSides : ApartAtTop;
                    int[] line = stretch.Value.OrderBy(i => places[i].Along).ThenBy(i => order[i]).ThenBy(i => i).ToArray();
                    var groups = new List<(float Sum, int Count, float Start)>();
                    for (int n = 0; n < line.Length; n++)
                    {
                        (float sum, int count, float start) = (places[line[n]].Along, 1, 0f);
                        while (true)
                        {
                            start = Math.Max(from, Math.Min(to - (count - 1) * apart, sum / count));
                            if (groups.Count == 0 || groups[groups.Count - 1].Start + groups[groups.Count - 1].Count * apart <= start + Close)
                                break;
                            (float Sum, int Count, float Start) before = groups[groups.Count - 1];
                            groups.RemoveAt(groups.Count - 1);
                            // Each sum is of where the first of its group would have to stand.
                            sum = before.Sum + sum - count * before.Count * apart;
                            count += before.Count;
                        }
                        groups.Add((sum, count, start));
                    }

                    int next = 0;
                    foreach ((float _, int count, float start) in groups)
                        for (int k = 0; k < count; k++, next++)
                            if (start + k * apart <= to + Close)
                                places[line[next]].Along = start + k * apart;
                }
            }
        }

        public static EdgeMarks Place(Picture picture, Body you, IReadOnlyList<FriendThere> friends, IEnumerable<Ping> pings,
            IReadOnlyList<ScreenArea> keptFree)
        {
            if (friends == null)
                throw new ArgumentNullException(nameof(friends));
            if (pings == null)
                throw new ArgumentNullException(nameof(pings));
            if (keptFree == null)
                throw new ArgumentNullException(nameof(keptFree));

            var edge = new Edge(picture);
            bool youShow = picture.Shows(you.X, you.Y);
            float fromX = youShow ? picture.PixelX(you.X) : picture.PixelsAcross / 2;
            float fromY = youShow ? picture.PixelY(you.Y) : picture.PixelsUp / 2;
            EdgeSpot Toward(float x, float y) => edge.Toward(fromX, fromY, picture.PixelX(x), picture.PixelY(y));

            var marks = new List<EdgeSpot>();

            FriendThere[] away = friends.Where(friend => !picture.Shows(friend.Body)).ToArray();
            var wanted = new EdgeSpot[away.Length];
            var order = new float[away.Length];
            for (int i = 0; i < away.Length; i++)
            {
                EdgeSpot spot = Toward(away[i].Body.X, away[i].Body.Y);
                order[i] = spot.Along;
                wanted[i] = edge.Nearest(spot, keptFree, marks) ?? spot;
            }
            edge.Spread(wanted, order, keptFree);

            var arrows = new List<FriendArrow>();
            for (int i = 0; i < away.Length; i++)
            {
                FriendThere friend = away[i];
                // A friend is never left out, room or none.
                EdgeSpot at = edge.Nearest(wanted[i], keptFree, marks) ?? wanted[i];
                marks.Add(at);
                arrows.Add(new FriendArrow
                {
                    Player = friend.Player,
                    X = edge.X(at),
                    Y = edge.Y(at),
                    Box = edge.Box(at),
                    Degrees = Degrees(you, friend.Body.X, friend.Body.Y),
                    Blocks = Blocks(you, friend.Body.X, friend.Body.Y),
                    Droops = !friend.IsGhost && friend.Health * 5 <= friend.FullHealth * 2,
                    IsEmber = friend.IsGhost
                });
            }

            var shown = new List<PingMark>();
            foreach (Ping ping in pings.Where(ping => !picture.Shows(ping.X, ping.Y))
                .OrderByDescending(ping => ping.Left).ThenBy(ping => ping.Player))
            {
                EdgeSpot? free = edge.Nearest(Toward(ping.X, ping.Y), keptFree, marks);
                if (free == null)
                    continue;
                EdgeSpot at = free.Value;
                marks.Add(at);
                shown.Add(new PingMark
                {
                    Ping = ping,
                    X = edge.X(at),
                    Y = edge.Y(at),
                    Box = edge.Box(at),
                    Degrees = Degrees(you, ping.X, ping.Y),
                    Blocks = Blocks(you, ping.X, ping.Y)
                });
            }

            return new EdgeMarks { Arrows = arrows, Pings = shown };
        }

        private static float Degrees(Body from, float x, float y)
        {
            double degrees = Math.Atan2(y - from.Y, x - from.X) * 180 / Math.PI;
            return (float)(degrees < 0 ? degrees + 360 : degrees);
        }

        private static int Blocks(Body from, float x, float y) =>
            (int)Math.Round(Math.Sqrt((x - from.X) * (double)(x - from.X) + (y - from.Y) * (double)(y - from.Y)),
                MidpointRounding.AwayFromZero);
    }
}
