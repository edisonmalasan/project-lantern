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
            Front = new Spot(at.X + (looksRight ? 1 : -1), at.Y);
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

        /// <summary>
        /// The mouths of a World, those of one chamber together: each group has one Downpipe. Which way a mouth looks
        /// comes from the Plan, so it stays right when the wall behind it is dug away.
        /// </summary>
        public static IReadOnlyList<PipeMouth[]> GroupsIn(WorldPlan plan)
        {
            var groups = new List<PipeMouth[]>();
            foreach (Chamber chamber in plan.Chambers)
            {
                var mouths = new List<PipeMouth>();
                // A mouth lies in a side column of its chamber, or one further out, in a notch of the wall.
                foreach (Find find in plan.Finds)
                    if (find.Kind == FindKind.PipeMouth && chamber.Inside.Around(1).Contains(find.Spot))
                        mouths.Add(new PipeMouth(find.Spot, find.Spot.X <= chamber.Inside.X));
                if (mouths.Count > 0)
                    groups.Add(mouths.ToArray());
            }
            return groups;
        }

        /// <summary>A Block in the Spot of a mouth, or right in front of it, shuts it. What one passes through does not.</summary>
        public static bool IsShut(World world, PipeMouth mouth) => world[mouth.At].IsSolid || world[mouth.Front].IsSolid;

        /// <summary>
        /// What can be hit of a Downpipe that leans out of this mouth: 2 wide and 1 high, from the wall outwards. It
        /// leans out from the start of its warning to the end of its rest. For that long give this to Placing as one of
        /// the others, so that nobody places a Block in either Spot.
        /// </summary>
        public static Body LeaningOut(PipeMouth mouth) =>
            new Body((mouth.At.X + mouth.Front.X + 1) / 2f, mouth.At.Y + 0.5f, 2, 1);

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
