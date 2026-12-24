using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>Where a Ghost gets up when a friend has brought it back.</summary>
    public static class GettingUp
    {
        /// <summary>A friend this near brings a Ghost back, from middle to middle, in Blocks.</summary>
        public const float Near = 1.5f;

        /// <summary>So long it takes, in seconds: with the friend's thread on the Ghost it is quicker.</summary>
        public const double Takes = 2.5, TakesOnThread = 1.5;

        /// <summary>No further from the friend, from middle to middle.</summary>
        public const float Within = 12f;

        /// <summary>
        /// The nearest free place beside the friend that a body gets to from there, without a wall between. If the friend
        /// hangs over a hole, it is beside their last safe ground, or on it. If there is none, it is where the friend is.
        /// width and height are the body's that gets up, isUnknown is as for Footing: ground that has not arrived is no place.
        /// </summary>
        public static Body Place(World world, WorldObjects objects, Body friend, Body lastSafe, float width, float height,
            Func<Spot, bool> isUnknown = null)
        {
            var footing = new Footing(world, objects, width, height, isUnknown);
            Spot own = Footing.FeetOf(friend);
            // On half a Block or a slope, the feet are in the Spot that carries them.
            bool hangs = !world[own].IsSolid && !footing.HasGround(own);
            Spot from = hangs ? Footing.FeetOf(lastSafe) : own;
            if (hangs && footing.IsGood(from))
                return footing.At(from);

            Spot? best = null;
            float bestAway = Within * Within;
            var seen = new HashSet<Spot> { from };
            var next = new Queue<Spot>();
            next.Enqueue(from);
            while (next.Count > 0)
                foreach (Spot spot in Footing.Beside(next.Dequeue()))
                {
                    float across = spot.X - from.X, up = spot.Y - from.Y, away = across * across + up * up;
                    if (away > Within * Within || !seen.Add(spot) || !footing.Fits(spot))
                        continue;
                    next.Enqueue(spot);
                    if (!footing.IsGood(spot) || best != null && away >= bestAway)
                        continue;
                    best = spot;
                    bestAway = away;
                }
            return best is Spot feet
                ? footing.At(feet)
                : new Body(friend.X, friend.Y - friend.Height / 2f + height / 2f, width, height);
        }
    }
}
