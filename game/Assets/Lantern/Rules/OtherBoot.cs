using System;

namespace Lantern.Rules
{
    /// <summary>
    /// The kick of The Other Boot: docs/sandbox/ticket-boot.md, section 1. Its player's PC and the Host work it out by the
    /// same rules here.
    /// </summary>
    public static class OtherBoot
    {
        /// <summary>From the middle of the player, and across that, in Blocks.</summary>
        public const float Reach = 1.4f, Wide = 1;
        /// <summary>So far a kick pushes a small Mob to the side at the most.</summary>
        public const float Pushes = 0.25f;

        /// <summary>Which of the four ways a kick with this aim goes: a slanting one to the side it leans to, else level. (0, 0) for no aim.</summary>
        public static (float X, float Y) Way(float dirX, float dirY)
        {
            (float x, float y) = ShotPath.Way(dirX, dirY);
            return Math.Abs(y) > Math.Abs(x) ? (0f, Math.Sign(y)) : (Math.Sign(x), 0f);
        }

        /// <summary>
        /// Whether this kick touches that body, for its player's PC: before them, or all round them on a thread
        /// (WorldGuest.OnThread first), and not through Blocks or a shut door.
        /// </summary>
        public static bool Touches(World world, WorldObjects objects, Blow kick, Body target)
        {
            if (!kick.Thread.IsNothing)
                return Icicle.Meets(world, kick, target, Reach, (0f, 0f), objects);
            (float x, float y) = Way(kick.DirX, kick.DirY);
            if (x == 0 && y == 0)
                return false;
            // The part of it that is in the box of the kick.
            float side = Wide / 2;
            float left = Math.Max(target.X - target.Width / 2, kick.X + (x == 0 ? -side : Math.Min(0, x * Reach)));
            float right = Math.Min(target.X + target.Width / 2, kick.X + (x == 0 ? side : Math.Max(0, x * Reach)));
            float bottom = Math.Max(target.Y - target.Height / 2, kick.Y + (y == 0 ? -side : Math.Min(0, y * Reach)));
            float top = Math.Min(target.Y + target.Height / 2, kick.Y + (y == 0 ? side : Math.Max(0, y * Reach)));
            return left <= right && bottom <= top
                && Icicle.Meets(world, kick, new Body((left + right) / 2, (bottom + top) / 2, right - left, top - bottom), Reach + side, (0f, 0f), objects);
        }

        /// <summary>Whether its player bounces off this hit: the first one of a kick downwards. before: how many this kick has hit already.</summary>
        public static bool Bounces(Blow kick, int before) => before == 0 && Way(kick.DirX, kick.DirY).Y < 0;

        // The Host's: it sees a late picture, so only whether something of the room that it was in is in view.
        internal static bool IsInView(World world, WorldObjects objects, Blow kick, Body room) =>
            Icicle.Meets(world, kick, room, Reach + WeaponHost.Beyond, (0f, 0f), objects);
    }
}
