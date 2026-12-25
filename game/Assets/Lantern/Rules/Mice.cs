using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// What only the Button Mice do: docs/sandbox/weapons-by-step.md, "Button Mice, exactly". How they run and bite is
    /// Helper's, with the numbers of HelperKind.ButtonMice.
    /// </summary>
    public static class Mice
    {
        /// <summary>At so many bites on one Mob they have one more of its material.</summary>
        public const int BitesToUnscrew = 8;

        /// <summary>So near to their player they fetch what lies about.</summary>
        public const float FetchFar = 10;
        /// <summary>So long they leave a thing alone that one of them got stuck on the way to.</summary>
        public const double LeftAlone = 10;

        /// <summary>So near a friend must be to be sent something, and so far from you they may go until it comes back.</summary>
        public const float SendFar = 15, LostFar = 24;
        /// <summary>So near to a friend the mouse points at them, and within so many degrees the right stick does.</summary>
        public const float PointNear = 1;
        public const double PointWithin = 20;

        /// <summary>
        /// The friend at whom the mouse points, there in the World, or null: for WorldGuest.Throw. friends: those who stand.
        /// </summary>
        public static int? FriendAt(Body player, float x, float y, IEnumerable<(int Player, Body Body)> friends)
        {
            int? nearest = null;
            float best = PointNear;
            foreach ((int friend, Body body) in friends)
            {
                float gap = WeaponHost.Gap(body, x, y);
                if (gap > best || nearest != null && gap == best || !IsNear(player, body, SendFar))
                    continue;
                best = gap;
                nearest = friend;
            }
            return nearest;
        }

        /// <summary>The friend towards whom the right stick is held, or null.</summary>
        public static int? FriendToward(Body player, float dirX, float dirY, IEnumerable<(int Player, Body Body)> friends)
        {
            (float wayX, float wayY) = ShotPath.Way(dirX, dirY);
            if ((wayX, wayY) == (0f, 0f))
                return null;
            int? nearest = null;
            double best = PointWithin;
            foreach ((int friend, Body body) in friends)
            {
                float x = body.X - player.X, y = body.Y - player.Y;
                double off = Math.Abs(Math.Atan2(wayX * y - wayY * x, wayX * x + wayY * y)) * 180 / Math.PI;
                if (off > best || nearest != null && off == best || !IsNear(player, body, SendFar))
                    continue;
                best = off;
                nearest = friend;
            }
            return nearest;
        }

        /// <summary>Whether the middles of the two are no further apart than this.</summary>
        internal static bool IsNear(Body one, Body other, float far)
        {
            float x = one.X - other.X, y = one.Y - other.Y;
            return x * x + y * y <= far * far;
        }
    }

    /// <summary>
    /// How often the mice of each character have bitten each Mob, all three counted together. The Host's. It outlasts the
    /// mice, for one Mob gives a character this only once.
    /// </summary>
    public sealed class MouseBites
    {
        private readonly Dictionary<int, Dictionary<Guid, int>> all = new Dictionary<int, Dictionary<Guid, int>>();

        /// <summary>One more bite. True if this is the one that unscrews something.</summary>
        public bool Bite(int mob, Guid character)
        {
            if (!all.TryGetValue(mob, out Dictionary<Guid, int> bites))
                all.Add(mob, bites = new Dictionary<Guid, int>());
            bites.TryGetValue(character, out int before);
            bites[character] = before + 1;
            return before + 1 == Mice.BitesToUnscrew;
        }

        /// <summary>The Mob is no longer there.</summary>
        public void Gone(int mob) => all.Remove(mob);
    }
}
