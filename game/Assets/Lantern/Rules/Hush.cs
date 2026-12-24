using System;

namespace Lantern.Rules
{
    /// <summary>
    /// The numbers of the boss Old Hush. Distances are in Blocks and heights are above the floor of his hall, times in
    /// seconds. They are those of docs/sandbox/bosses-and-their-weapons.md, section 10, and tools/balance.json, and of
    /// today's BellSettings.asset; tests read them there.
    /// </summary>
    public static class Hush
    {
        public const int MostPlayers = 4;

        /// <summary>His number among all bosses, in what Host and Guests tell each other. Never change it.</summary>
        public const int Number = 1;

        /// <summary>Alone, in Normal, without the Clapper.</summary>
        public const int Health = 1050;

        // A boss has 1, 1 1/3, 2 and 2 2/3 times its health for one to four players (decision 47). In thirds.
        private static readonly int[] Thirds = { 3, 4, 6, 8 };

        /// <summary>The bell, and how high its lower edge hangs.</summary>
        public const float Width = 2.4f, Height = 3.2f, HangHeight = 5;

        /// <summary>It hurts so much less far than it looks, on every side, so that a near miss is a miss.</summary>
        public const float Margin = 0.15f;

        public const float SlamWarning = 0.7f, SlamRaise = 1.5f, SlamDrop = 0.15f, SlamImpact = 0.05f, SlamStuck = 1.2f,
            SlamRise = 0.4f, SlamStuckHeight = 0.4f, WaveSpeed = 11, WaveWidth = 0.6f, WaveHeight = 0.5f;

        public const float SweepWarning = 0.6f, SweepSpeed = 20, SweepHeight = 0.1f, SweepRise = 0.4f,
            SweepFasterWithoutClapper = 1.2f;

        public const float TollWarning = 0.9f, RingSpacing = 0.6f, RingSpeed = 8, RingThickness = 0.5f, RingReach = 18,
            GapDegrees = 45;

        public const float FirstSnare = 10, SnareAgainAfter = 20;

        public static int HealthFor(int players) => Health * ThirdsFor(players) / 3;

        /// <summary>The Clapper has a quarter of his health, and grows in the same way.</summary>
        public static int ClapperFor(int players) => (Health * ThirdsFor(players) + 6) / 12;

        private static int ThirdsFor(int players) => players >= 1 && players <= MostPlayers
            ? Thirds[players - 1]
            : throw new ArgumentOutOfRangeException(nameof(players), players, $"One to {MostPlayers} players fight a boss.");
    }
}
