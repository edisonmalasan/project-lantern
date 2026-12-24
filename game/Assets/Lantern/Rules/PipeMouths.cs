using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// How a Downpipe gets about. The mouths of one chamber belong together: the caller knows which, from the maker's
    /// Plan. docs/sandbox/mob-numbers.md, "Pipe mouths".
    /// </summary>
    public static class PipeMouths
    {
        /// <summary>No way from mouth to mouth takes less, in seconds.</summary>
        public const float ShortestWay = 0.5f;

        /// <summary>A Block in the Spot of a mouth shuts it. What one passes through does not.</summary>
        public static bool IsShut(World world, Spot mouth) => world[mouth].IsSolid;

        /// <summary>
        /// The mouth it looks out of next: the free one nearest to the player, but not the last one again while
        /// another is free. Null when the player is further from it than this, or none is free: it stays in.
        /// </summary>
        public static Spot? Choose(World world, IEnumerable<Spot> group, Body player, float within, Spot? last)
        {
            Spot? best = null, again = null;
            float bestAway = 0;
            foreach (Spot mouth in group)
            {
                if (IsShut(world, mouth))
                    continue;
                if (mouth == last)
                {
                    again = mouth;
                    continue;
                }
                float away = Squared(mouth, player);
                if (best is Spot other && (away > bestAway || away == bestAway
                    && (mouth.X > other.X || mouth.X == other.X && mouth.Y > other.Y)))
                    continue;
                best = mouth;
                bestAway = away;
            }
            Spot? chosen = best ?? again;
            return chosen is Spot spot && Squared(spot, player) <= within * within ? chosen : null;
        }

        public static float SecondsBetween(Spot from, Spot to, float speed)
        {
            float x = to.X - from.X, y = to.Y - from.Y;
            return Math.Max(ShortestWay, (float)Math.Sqrt(x * x + y * y) / speed);
        }

        // From the middle of the mouth to the middle of the player.
        private static float Squared(Spot mouth, Body player)
        {
            float x = mouth.X + 0.5f - player.X, y = mouth.Y + 0.5f - player.Y;
            return x * x + y * y;
        }
    }
}
