using System;

namespace Lantern.Rules
{
    /// <summary>
    /// On ice one slides and keeps one's speed: docs/sandbox/world.md, "Ice". It is the Block under the feet that does
    /// it, in whatever land it lies.
    /// </summary>
    public static class Ice
    {
        /// <summary>So much of the usual speeding up and slowing down is left to a player.</summary>
        public const float SpeedingUp = 0.25f, Slowing = 0.06f;

        /// <summary>A Mob on its feet slides on so far after it stops, in Blocks.</summary>
        public const float MobSlides = 1f;

        /// <summary>A rush goes so many times as far.</summary>
        public const float RushGoes = 1.5f;

        public static bool IsIce(BlockKind kind) => kind == BlockKind.Ice || kind == BlockKind.ClearIce;

        /// <summary>
        /// Whether these feet slide: they stand on ice and on nothing else. With one foot on grass one has a hold.
        /// Ask only for somebody who stands: over a slope it says so up to a Block too early, and in the air nothing slides.
        /// </summary>
        public static bool IsUnder(World world, Body body)
        {
            float bottom = body.Y - body.Height / 2f;
            bool isOnIce = false;
            for (int column = (int)Math.Floor(body.X - body.Width / 2f + Body.Touch); column < body.X + body.Width / 2f - Body.Touch; column++)
            {
                if (!(Stride.GroundIn(world, column, bottom) is BlockKind ground))
                    continue;
                if (!IsIce(ground))
                    return false;
                isOnIce = true;
            }
            return isOnIce;
        }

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
        /// never slides over an edge. Not on ice it stays.
        /// </summary>
        public static float MobStopsAt(World world, Body body, bool right) =>
            IsUnder(world, body) ? Stride.End(world, body, right, grounded: true, MobSlides) : body.X;
    }
}
