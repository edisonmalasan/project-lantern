using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>A mouth of a pipe in a side wall. It looks out of its Spot, away from the wall.</summary>
    public readonly struct PipeMouth
    {
        /// <summary>Its own Spot, and the one right in front of it.</summary>
        public readonly Spot At, Front;

        public PipeMouth(Spot at, bool looksRight)
        {
            At = at;
            Front = at;
        }

        public bool LooksRight => Front.X > At.X;
    }

    /// <summary>
    /// How a Downpipe gets about. The mouths of one chamber belong together: the caller knows which, from the maker's
    /// Plan. docs/sandbox/mob-numbers.md, "Pipe mouths".
    /// </summary>
    public static class PipeMouths
    {
        /// <summary>No way from mouth to mouth takes less, in seconds.</summary>
        public const float ShortestWay = 0.5f;

        public static IReadOnlyList<PipeMouth[]> GroupsIn(WorldPlan plan) => new List<PipeMouth[]>();

        public static bool IsShut(World world, PipeMouth mouth) => world[mouth.At].IsSolid;

        public static Body LeaningOut(PipeMouth mouth) => default;

        /// <summary>
        /// The mouth it looks out of next: the free one nearest to the player, but not the last one again while
        /// another is free. Null when the player is further from it than this, or none is free: it stays in.
        /// </summary>
        public static PipeMouth? Choose(World world, IEnumerable<PipeMouth> group, Body player, float within, Spot? last)
        {
            PipeMouth? best = null, again = null;
            float bestAway = 0;
            foreach (PipeMouth mouth in group)
            {
                if (IsShut(world, mouth))
                    continue;
                if (mouth.At == last)
                {
                    again = mouth;
                    continue;
                }
                float away = Squared(mouth.At, player);
                if (best is PipeMouth other && (away > bestAway || away == bestAway
                    && (mouth.At.X > other.At.X || mouth.At.X == other.At.X && mouth.At.Y > other.At.Y)))
                    continue;
                best = mouth;
                bestAway = away;
            }
            PipeMouth? chosen = best ?? again;
            return chosen is PipeMouth taken && Squared(taken.At, player) <= within * within ? chosen : null;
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
