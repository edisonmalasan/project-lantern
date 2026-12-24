using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>When the Host tries to let a Mob come for one player. One for each player.</summary>
    public sealed class SpawnClock
    {
        /// <summary>Seconds between two, on the lit surface, in the Dim or underground, and deep down.</summary>
        public const double LitEvery = 15, DimEvery = 8, DeepEvery = 6;

        /// <summary>Where no place was found, the next try is this much later.</summary>
        public const double TryAgainAfter = 1;

        private double waited;
        private bool noPlace;

        /// <summary>
        /// So many seconds have passed. True: try now for players[player]. The wait counts only while they are below
        /// their number and have not stood still, and starts over when that is not so.
        /// </summary>
        public bool Passes(double seconds, int player, IReadOnlyList<PlayerThere> players, IEnumerable<Body> mobs)
        {
            if (players[player].HasStoodStill || !MobSpawning.HasRoom(player, players, mobs))
            {
                waited = 0;
                noPlace = false;
                return false;
            }
            waited += seconds;
            if (waited < (noPlace ? TryAgainAfter : Every(players[player])))
                return false;
            waited = 0;
            noPlace = false;
            return true;
        }

        /// <summary>The try found no Spot.</summary>
        public void FoundNoPlace() => noPlace = true;

        // On the surface the wait grows shorter evenly as the Dim falls.
        private static double Every(PlayerThere player) => player.Place switch
        {
            MobPlace.LitSurface => LitEvery,
            MobPlace.DimOrUnderground => LitEvery + (DimEvery - LitEvery) * player.Dimness,
            _ => DeepEvery
        };
    }
}
