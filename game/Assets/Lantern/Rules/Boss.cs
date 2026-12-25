using System;

namespace Lantern.Rules
{
    /// <summary>What is the same for all bosses: docs/sandbox/boss-fights.md, "The same for all", and balance.md.</summary>
    public static class Boss
    {
        public const int MostPlayers = 4;

        /// <summary>From waking to its first warning, and from the end of each attack to the next. In seconds.</summary>
        public const float FirstAttack = 1.5f, Rest = 1, RestBelowHalf = 0.8f;

        /// <summary>It hurts so much less far than it looks, on every side, so that a near miss is a miss.</summary>
        public const float Margin = 0.15f;

        /// <summary>
        /// Whether whoever is held fast by this boss gets free by jumping: out of Great-Uncle Gulp, not out of Old Hush's
        /// Snare.
        /// </summary>
        public static bool IsLeftByJumping(int boss) => boss == Uncle.Number;

        // A boss has 1, 1 1/3, 2 and 2 2/3 times its health for one to four players (decision 47). In thirds.
        private static readonly int[] Thirds = { 3, 4, 6, 8 };

        /// <summary>health: alone, in Normal.</summary>
        public static int HealthFor(int health, int players) => health * ThirdsFor(players) / 3;

        internal static int ThirdsFor(int players) => players >= 1 && players <= MostPlayers
            ? Thirds[players - 1]
            : throw new ArgumentOutOfRangeException(nameof(players), players, $"One to {MostPlayers} players fight a boss.");
    }
}
