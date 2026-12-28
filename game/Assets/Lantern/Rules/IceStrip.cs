using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The ice that a Frost Gulp leaves where it slid: a skin on the ground, no Block, and in no file. A Spot of it goes when
    /// its ground goes or somebody builds on it. The Host says so.
    /// </summary>
    public readonly struct IceStrip : IEquatable<IceStrip>
    {
        /// <summary>So long it lies there, in seconds.</summary>
        public const double LiesFor = 20;

        /// <summary>It lies on the Blocks under this row.</summary>
        public readonly int Row;
        public readonly float Left, Right;
        /// <summary>When it came to lie there.</summary>
        public readonly double At;
        /// <summary>Zero for a Mob's slide. A player's strip has a shorter life.</summary>
        public readonly int Maker;
        public readonly double Duration;
        // One bit for each column that has lost its ice, from the left.
        internal readonly byte Lost;

        internal IceStrip(int row, float left, float right, double at, byte lost = 0, int maker = 0, double duration = LiesFor)
        {
            Row = row;
            Left = left;
            Right = right;
            At = at;
            Lost = lost;
            Maker = maker;
            Duration = duration;
        }

        /// <summary>The columns it lies in: five at the most.</summary>
        public int First => (int)Math.Floor(Left + CellCast.Hair);
        public int Last => (int)Math.Ceiling(Right - CellCast.Hair) - 1;

        /// <summary>Whether there is still ice in this column.</summary>
        public bool IsIn(int column) => column >= First && column <= Last && (Lost & 1 << (column - First)) == 0;

        // ---- The Host's

        /// <summary>The ice that this slide leaves. Null if it did not get away.</summary>
        internal static IceStrip? Of(Slide slide, double at)
        {
            (float left, float right) = slide.Under;
            return right - left > CellCast.Hair ? new IceStrip(slide.Row, left, right, at) : (IceStrip?)null;
        }

        /// <summary>The same strip with the Blocks as they are now; null if nothing is left of it.</summary>
        internal IceStrip? Now(World world, double now)
        {
            if (now >= At + Duration)
                return null;
            byte lost = Lost;
            bool isThere = false;
            for (int column = First; column <= Last; column++)
                if (!world[new Spot(column, Row - 1)].CarriesFeet || world[new Spot(column, Row)].Kind != BlockKind.None)
                    lost |= (byte)(1 << (column - First));
                else
                    isThere |= IsIn(column);
            return isThere ? new IceStrip(Row, Left, Right, At, lost, Maker, Duration) : (IceStrip?)null;
        }

        public bool Equals(IceStrip other) => (Row, Left, Right, At, Lost, Maker, Duration) == (other.Row, other.Left, other.Right, other.At, other.Lost, other.Maker, other.Duration);
        public override bool Equals(object other) => other is IceStrip strip && Equals(strip);
        public override int GetHashCode() => (Row, Left, Right, At, Lost, Maker, Duration).GetHashCode();
    }

    /// <summary>
    /// Whether somebody stands on ice: a Block of it, or a strip. How far a player slides there is movement, and not here.
    /// </summary>
    public static class Slippery
    {
        /// <summary>
        /// What counts is the ground under the middle of the body, or what is nearest to that if it hangs over an edge.
        /// strips: WorldGuest.Ice, or WorldHost.Ice. hasThumbSkates: with them ice is like grass.
        /// </summary>
        public static bool IsUnder(World world, IEnumerable<IceStrip> strips, Body stands, bool hasThumbSkates = false) =>
            !hasThumbSkates && Ground(world, stands) is (Spot ground, float at)
            && (world[ground].Kind is BlockKind.Ice or BlockKind.ClearIce || HasStrip(strips, ground, at));

        /// <summary>Whether the ice under this body is slippery, taking worn Thumb Skates into account.</summary>
        public static bool IsUnder(World world, IEnumerable<IceStrip> strips, Body stands, Bag bag) =>
            IsUnder(world, strips, stands, bag?.IsWearing(ItemKind.ThumbSkates) ?? false);

        /// <summary>The same for what grows on ice and snow, whatever they wear: Ice, Clear Ice, Snow or a strip.</summary>
        public static bool IsInTheCold(World world, IEnumerable<IceStrip> strips, Body stands) =>
            Ground(world, stands) is (Spot ground, float at)
            && (world[ground].Kind is BlockKind.Ice or BlockKind.ClearIce or BlockKind.Snow || HasStrip(strips, ground, at));

        /// <summary>Whether it lies on Snow alone, by the same choice.</summary>
        internal static bool IsOnSnow(World world, Body lies) => Ground(world, lies) is (Spot ground, float _) && world[ground].Kind == BlockKind.Snow;

        // What they stand on nearest to their middle, the left one of two, and where on it that is. Null in the air.
        private static (Spot Ground, float At)? Ground(World world, Body stands)
        {
            float feet = stands.Y - stands.Height / 2;
            int row = (int)Math.Round(feet);
            if (Math.Abs(feet - row) > 2 * Body.Touch)
                return null;
            float nearest = float.MaxValue, at = 0;
            int under = 0;
            for (int column = (int)Math.Floor(stands.X - stands.Width / 2 + Body.Touch); column <= (int)Math.Floor(stands.X + stands.Width / 2 - Body.Touch); column++)
            {
                float x = Math.Max(column, Math.Min(column + 1, stands.X)), away = Math.Abs(x - stands.X);
                if (away >= nearest || !world[new Spot(column, row - 1)].CarriesFeet)
                    continue;
                nearest = away;
                at = x;
                under = column;
            }
            return nearest == float.MaxValue ? ((Spot, float)?)null : (new Spot(under, row - 1), at);
        }

        private static bool HasStrip(IEnumerable<IceStrip> strips, Spot ground, float at)
        {
            foreach (IceStrip strip in strips)
                if (strip.Row == ground.Y + 1 && strip.IsIn(ground.X) && at >= strip.Left - CellCast.Hair && at <= strip.Right + CellCast.Hair)
                    return true;
            return false;
        }
    }
}
