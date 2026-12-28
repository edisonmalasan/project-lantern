namespace Lantern.Rules
{
    /// <summary>
    /// The numbers of the boss Old Hush. Distances are in Blocks and heights are above the floor of his hall, times in
    /// seconds. They are those of docs/sandbox/bosses-and-their-weapons.md, section 10, and tools/balance.json, and of
    /// today's BellSettings.asset; tests read them there.
    /// </summary>
    public static class Hush
    {
        /// <summary>His number among all bosses, in what Host and Guests tell each other. Never change it.</summary>
        public const int Number = 1;

        /// <summary>Alone, in Normal, without the Clapper.</summary>
        public const int Health = 1050;

        /// <summary>The bell, and how high its lower edge hangs.</summary>
        public const float Width = 2.4f, Height = 3.2f, HangHeight = 5;

        public const float Margin = Boss.Margin;

        /// <summary>So long he waits when nobody stands in his hall: for BossFight.</summary>
        public const float HealsAfter = 3;

        public const float SlamWarning = 0.7f, SlamRaise = 1.5f, SlamDrop = 0.15f, SlamImpact = 0.05f, SlamStuck = 1.2f,
            SlamRise = 0.4f, SlamStuckHeight = 0.4f, WaveSpeed = 11, WaveWidth = 0.6f, WaveHeight = 0.5f;

        public const float SweepWarning = 0.6f, SweepSpeed = 20, SweepHeight = 0.1f, SweepRise = 0.4f,
            SweepFasterWithoutClapper = 1.2f;

        public const float TollWarning = 0.9f, RingSpacing = 0.6f, RingSpeed = 8, RingThickness = 0.5f, RingReach = 18,
            GapDegrees = 45;

        public const float FirstSnare = 10, SnareAgainAfter = 20;

        /// <summary>
        /// For WorldHost.GivePrize, at each win. A new weapon of his is one more in this list: two that a character does not
        /// have are drawn from it.
        /// </summary>
        public static readonly BossPrize Prize = new BossPrize(Number, new Stack(ItemKind.BellBronze, 24),
            new[] { ItemKind.Doorknocker, ItemKind.SleepyBells, ItemKind.BellPull, ItemKind.UnderGlass }, remembered: ItemKind.Reel);

        public static int HealthFor(int players) => Boss.HealthFor(Health, players);

        /// <summary>The Clapper has a quarter of his health, and grows in the same way.</summary>
        public static int ClapperFor(int players) => (Health * Boss.ThirdsFor(players) + 6) / 12;
    }
}
