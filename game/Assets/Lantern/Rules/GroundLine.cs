using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The tops of the ground as a boss's attack finds them: steps, slopes and holes. A Platform is no ground, for
    /// everybody can stand under it.
    /// </summary>
    internal static class GroundLine
    {
        /// <summary>
        /// One strip for each column from left to right: from the first ground under top that the attack cannot break up to
        /// top. In a hole it goes down to its bottom.
        /// </summary>
        public static List<DangerStrip> Fill(World world, float left, float right, float top)
        {
            var strips = new List<DangerStrip>();
            for (int x = (int)Math.Floor(left); x < right; x++)
            {
                int row = (int)Math.Floor(top);
                while (!Stays(world, new Spot(x, row)))
                    row--;
                (float atLeft, float atRight) = Top(world, x, row);
                if (Math.Min(atLeft, atRight) < top)
                    strips.AddRange(DangerStrip.Cut(new[]
                    {
                        new DangerStrip(x, x + 1, Math.Min(atLeft, top), Math.Min(atRight, top), top, top)
                    }, left, right));
            }
            return strips;
        }

        /// <summary>
        /// What runs along the ground from one place to another, this high: up every step and down into every hole, but
        /// never above highest: where the ground is closed up to there, it ends. isGone names the Blocks that will be broken
        /// when it starts.
        /// </summary>
        public static List<DangerStrip> Run(World world, float from, float to, float start, int highest, float height, Predicate<Spot> isGone)
        {
            bool IsGround(Spot spot) => world[spot].IsSolid && !isGone(spot);

            var strips = new List<DangerStrip>();
            int step = to > from ? 1 : -1;
            // A place exactly between two columns belongs to the one it runs into.
            int x = step > 0 ? (int)Math.Floor(from) : (int)Math.Ceiling(from) - 1;
            for (float level = start; step > 0 ? x < to : x + 1 > to; x += step)
            {
                int row = (int)Math.Floor(level);
                if (IsGround(new Spot(x, row)))
                    while (row <= highest && IsGround(new Spot(x, row + 1)))
                        row++;
                else
                    while (!IsGround(new Spot(x, row)))
                        row--;
                if (row >= highest)
                    break;
                DangerStrip over = Over(world, new Spot(x, row), height);
                strips.AddRange(DangerStrip.Cut(new[] { over }, Math.Min(from, to), Math.Max(from, to)));
                level = step > 0 ? over.BottomRight : over.BottomLeft;
            }
            return strips;
        }

        /// <summary>What lies so high on one Block.</summary>
        public static DangerStrip Over(World world, Spot ground, float height)
        {
            (float left, float right) = Top(world, ground.X, ground.Y);
            return new DangerStrip(ground.X, ground.X + 1, left, right, left + height, right + height);
        }

        /// <summary>What a player placed breaks when a boss touches it.</summary>
        private static bool Stays(World world, Spot spot) => world[spot].IsSolid && !world[spot].IsPlaced;

        private static (float Left, float Right) Top(World world, int x, int row) => world[new Spot(x, row)].Shape switch
        {
            BlockShape.RisesRight => (row, row + 1),
            BlockShape.RisesLeft => (row + 1, row),
            BlockShape.Half => (row + 0.5f, row + 0.5f),
            _ => (row + 1, row + 1)
        };
    }
}
