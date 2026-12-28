using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// When and where the Lost Postman comes in the Night of Lost Things (docs/sandbox/ticket-postman.md, section 6).
    /// In step 2 he comes at no other time, so he is in no list of MobLists.
    /// </summary>
    public static class NightPostman
    {
        /// <summary>In seconds: after the stall has opened, after the last one was gone, and the end of the Dim in which none comes.</summary>
        public const double FirstAfter = 60, NextAfter = 45, NoneInTheLast = 60;

        /// <summary>Who is no further from the stall than this may meet him, in Blocks.</summary>
        public const float NearStall = 48;

        /// <summary>So long the Host waits where nobody could meet him or no Spot was free, in seconds.</summary>
        internal const double TriesAgain = 1;

        /// <summary>Whether he may come to somebody with this body: on the surface, and near the stall.</summary>
        public static bool MayMeet(World world, Area plot, Body player) => false;

        /// <summary>
        /// All Spots on the surface where he may appear to this player now. lamps are those that are lit. The Mobs that are
        /// about do not matter: he takes nobody's place.
        /// </summary>
        public static IReadOnlyList<Spot> Places(World world, Area plot, Body player, IReadOnlyList<PlayerThere> players,
            IReadOnlyCollection<Spot> lamps) => Array.Empty<Spot>();
    }
}
