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

        public LuckyPhase Phase => LuckyPhase.Waits;

        /// <summary>How many coins it has left behind. MobDrops takes them off what it gives.</summary>
        public int CoinsLeft => 0;

        /// <summary>It begins a hop. True if a coin stays there.</summary>
        public bool Hopped() => false;

        public void Passes(double seconds, bool seesSomebody) { }
    }
}
