using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// On ice one slides and keeps one's speed: docs/sandbox/world.md, "Ice". Ask Slippery.IsUnder first.
    /// </summary>
    public static class Ice
    {
        /// <summary>So much of the usual speeding up and slowing down is left to a player.</summary>
        public const float SpeedingUp = 0.25f, Slowing = 0.06f;

        /// <summary>A Mob on its feet slides on so far after it stops, in Blocks.</summary>
        public const float MobSlides = 1f;

        /// <summary>
        /// A player's speed across after so long on ice. wish is the speed they push for, 0 if they let go; the other two
        /// are what the ground gives elsewhere. Whoever is faster than that and pushes on loses nothing.
        /// </summary>
        public static float SpeedAfter(float speed, float wish, float speedingUp, float slowing, float seconds)
        {
            if (wish != 0 && Math.Sign(wish) == Math.Sign(speed) && Math.Abs(speed) >= Math.Abs(wish))
                return speed;
            float change = (wish == 0 ? slowing * Slowing : speedingUp * SpeedingUp) * seconds;
            return Math.Abs(wish - speed) <= change ? wish : speed + Math.Sign(wish - speed) * change;
        }

        /// <summary>
        /// Where the middle of a Mob on its feet is across, when it has stopped here and slid on. It stops at a wall, and
        /// never slides over an edge. Off ice it stays. Pass WorldHost.Ice or WorldGuest.Ice for the Frost Gulp's strips.
        /// </summary>
        public static float MobStopsAt(World world, Body body, bool right, IEnumerable<IceStrip> strips = null) =>
            Slippery.IsUnder(world, strips ?? Array.Empty<IceStrip>(), body) ? Stride.End(world, body, right, grounded: true, MobSlides) : body.X;
    }
}
