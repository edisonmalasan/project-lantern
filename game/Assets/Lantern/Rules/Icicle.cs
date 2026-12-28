using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The Icicle: docs/sandbox/ticket-land-weapons.md, section 1. Every fourth hit on the same body breaks it off, and a
    /// splinter stays in there for the next blow to drive in. Its player holds a stump until it has grown back. Who has what
    /// is in HitMarks.
    /// </summary>
    public static class Icicle
    {
        public const int BreaksAt = 4;
        /// <summary>So many splinters are in one body at the most, whoever's they are.</summary>
        public const int MostInOne = 3;
        /// <summary>So long a splinter sticks, and so long it takes to grow back: sooner on ice and snow. In seconds.</summary>
        public const double Sticks = 4, Regrows = 2, RegrowsInTheCold = 1;
        /// <summary>What a driven splinter adds to a hit of whoever left it there, and to a friend's.</summary>
        public const int DrivenIn = 16, DrivenInByAFriend = 24;

        // Between two places of the target that are looked at.
        private const float Look = 0.25f;

        /// <summary>For the Blow of a swing that strikes then: 1, or 2 with the stump. marks: WorldGuest.Marks.</summary>
        public static int StrengthAt(HitMarks marks, int player, double time) => marks.IsGrowing(player, ItemKind.Icicle, time) ? 2 : 1;

        /// <summary>
        /// Whether this swing touches that body, for its player's PC: before them, or all round them on a thread
        /// (WorldGuest.OnThread first), and not through Blocks.
        /// </summary>
        public static bool Touches(World world, Blow swing, Body target) => Meets(world, swing, target,
            Weapon.Icicle.Of(swing.Strength).Reach * swing.Size, swing.Thread.IsNothing ? ShotPath.Way(swing.DirX, swing.DirY) : (0f, 0f));

        // The Host allows for the earlier picture seen by the attacker.
        internal static bool IsInView(World world, Blow swing, Body room, IEnumerable<Body> places) =>
            SeesAny(world, swing, room, places, Weapon.Icicle.Of(swing.Strength).Reach * swing.Size);

        internal static bool SeesAny(World world, Blow swing, Body room, IEnumerable<Body> places, float reach, WorldObjects objects = null)
        {
            foreach (Body body in WeaponHost.BodiesForCover(room, places))
                if (Meets(world, swing, body, reach + WeaponHost.Beyond, (0f, 0f), objects))
                    return true;
            return false;
        }

        // Whether anything of the box is within reach, on that side of the player, and in view. No way: all round.
        // objects: whose shut doors hide it too.
        internal static bool Meets(World world, Blow swing, Body target, float reach, (float X, float Y) way, WorldObjects objects = null)
        {
            // All from the player's middle.
            float left = target.X - target.Width / 2 - swing.X, right = left + target.Width;
            float bottom = target.Y - target.Height / 2 - swing.Y, top = bottom + target.Height;
            bool Sees(float x, float y) => x * x + y * y <= reach * reach + 1e-4f && x * way.X + y * way.Y >= -1e-4f
                && CellCast.First(world, swing.X, swing.Y, swing.X + x, swing.Y + y, 0f, platformsStop: false, objects: objects) == null;

            // The nearest of it. If that is behind them, the nearest may be on the line between before and behind.
            if (Sees(Within(0, left, right), Within(0, bottom, top)))
                return true;
            if (Crosses(left, right, bottom, top, -way.Y, way.X) is float along && Sees(-way.Y * along, way.X * along))
                return true;
            // Something may hide that and not the rest.
            left = Math.Max(left, -reach);
            right = Math.Min(right, reach);
            bottom = Math.Max(bottom, -reach);
            top = Math.Min(top, reach);
            if (!(left <= right && bottom <= top))
                return false;
            int across = (int)Math.Ceiling((right - left) / Look), up = (int)Math.Ceiling((top - bottom) / Look);
            for (int i = 0; i <= across; i++)
                for (int j = 0; j <= up; j++)
                    if (Sees(Math.Min(right, left + i * Look), Math.Min(top, bottom + j * Look)))
                        return true;
            return false;
        }

        private static float Within(float value, float least, float most) => Math.Max(least, Math.Min(most, value));

        // Where the line through the player's middle is nearest to them inside the box. Null if it misses the box.
        private static float? Crosses(float left, float right, float bottom, float top, float dirX, float dirY)
        {
            float from = float.NegativeInfinity, to = float.PositiveInfinity;
            foreach ((float low, float high, float dir) in new[] { (left, right, dirX), (bottom, top, dirY) })
            {
                if (Math.Abs(dir) < 1e-6f)
                {
                    if (low > 0 || high < 0)
                        return null;
                    continue;
                }
                from = Math.Max(from, Math.Min(low / dir, high / dir));
                to = Math.Min(to, Math.Max(low / dir, high / dir));
            }
            return from <= to && !float.IsInfinity(from) ? Within(0, from, to) : (float?)null;
        }
    }
}
