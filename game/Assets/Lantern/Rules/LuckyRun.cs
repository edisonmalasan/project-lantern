namespace Lantern.Rules
{
    public enum LuckyPhase
    {
        /// <summary>It has seen nobody yet.</summary>
        Waits,
        Hops,
        /// <summary>Into the ground. It can still be hit.</summary>
        Sinks,
        Gone
    }

    /// <summary>What a Lucky Gulp is about, one for each, the Host's: docs/sandbox/meadow-mobs.md.</summary>
    public sealed class LuckyRun
    {
        public const double HopsFor = 12, SinksFor = 3;

        /// <summary>One coin stays behind at each hop, no more than this.</summary>
        public const int MostCoins = 24;

        private bool hasSeen;
        private double since;

        public LuckyPhase Phase => !hasSeen ? LuckyPhase.Waits
            : since < HopsFor ? LuckyPhase.Hops
            : since < HopsFor + SinksFor ? LuckyPhase.Sinks : LuckyPhase.Gone;

        /// <summary>How many coins it has left behind. MobDrops takes them off what it gives.</summary>
        public int CoinsLeft { get; private set; }

        /// <summary>It begins a hop. True if a coin stays there.</summary>
        public bool Hopped()
        {
            if (Phase != LuckyPhase.Hops || CoinsLeft == MostCoins)
                return false;
            CoinsLeft++;
            return true;
        }

        public void Passes(double seconds, bool seesSomebody)
        {
            if (hasSeen)
                since += seconds;
            hasSeen |= seesSomebody;
        }
    }
}
