using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// When and where the Lost Postman comes in the Night of Lost Things (docs/sandbox/ticket-postman.md, section 6).
    /// In step 2 he comes at no other time, so he is in no list of MobLists.
    /// </summary>
    public static class NightPostman
    {
        /// <summary>
        /// In seconds: after the stall has opened, in the first Night of a World and in every later one, after the last one was
        /// gone, and the end of the Dim in which none comes.
        /// </summary>
        public const double InTheFirstNight = 180, FirstAfter = 60, NextAfter = 45, NoneInTheLast = 60;

        /// <summary>Who is no further from the stall than this may meet him, in Blocks.</summary>
        public const float NearStall = 48;

        /// <summary>So long the Host waits where nobody could meet him or no Spot was free, in seconds.</summary>
        internal const double TriesAgain = 1;

        /// <summary>Whether he may come to somebody with this body: on the surface, and near the stall.</summary>
        public static bool MayMeet(World world, Area plot, Body player)
        {
            Area stall = WorldNight.StallOf(plot);
            float across = Math.Max(0, Math.Max(stall.X - player.X, player.X - stall.Right - 1));
            float up = Math.Max(0, Math.Max(stall.Y - player.Y, player.Y - stall.Top - 1));
            var feet = new Spot((int)Math.Floor(player.X), (int)Math.Floor(player.Y - player.Height / 2 + Body.Touch));
            return LandTable.IsSurface(world, feet) && across * across + up * up <= NearStall * NearStall;
        }

        /// <summary>
        /// All Spots on the surface where he may appear to this player now. They must be able to meet him themself: a friend
        /// who can does not count for them, but he stays off every friend's screen. lamps are those that are lit. The Mobs that are
        /// about do not matter: he takes nobody's place.
        /// </summary>
        public static IReadOnlyList<Spot> Places(World world, Area plot, PlayerThere player, IReadOnlyList<PlayerThere> players,
            IReadOnlyCollection<Spot> lamps)
        {
            Mob him = Mob.Of(MobKind.LostPostman);
            var places = new List<Spot>();
            int middle = (int)Math.Floor(player.Body.X), far = (int)MobSpawning.AppearAcross;
            for (int x = Math.Max(0, middle - far); x <= Math.Min(world.Width - 1, middle + far); x++)
            {
                var at = new Spot(x, FourHump.Surface(world, x));
                if (at.Y < 0)
                    continue;
                Body body = him.BodyAt(at);
                if (MobSpawning.Meets(player, body) && !body.Overlaps(plot.X, plot.Y, plot.Right + 1, plot.Top + 1)
                    && MobSpawning.MayAppear(world, him, at, players, Enumerable.Empty<Body>(), lamps))
                    places.Add(at);
            }
            return places;
        }
    }
}
