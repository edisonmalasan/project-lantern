using FishNet.Object;

namespace Lantern
{
    /// <summary>What the players did for each other in one attempt.</summary>
    public enum TeamDeed
    {
        /// <summary>Nothing to tell, as always when alone.</summary>
        None,
        /// <summary>A friend freed from the Snare. Helper and Helped say who.</summary>
        SnareFreed,
        /// <summary>A Ghost revived.</summary>
        Revived,
        /// <summary>Light passed through the Tether. Count is how much Light.</summary>
        LightPassed
    }

    /// <summary>The facts about an attempt that has just been lost, the same on every PC. See BellBoss.Lost.</summary>
    public readonly struct FightLoss
    {
        public FightLoss(int hitsLeft, float healthShareLeft, TeamDeed deed, int count,
            NetworkObject helper, NetworkObject helped)
        {
            HitsLeft = hitsLeft;
            HealthShareLeft = healthShareLeft;
            Deed = deed;
            Count = count;
            Helper = helper;
            Helped = helped;
        }

        /// <summary>How many normal hits would still have beaten the boss. At least 1.</summary>
        public int HitsLeft { get; }

        /// <summary>The boss's health left, from above 0 to 1.</summary>
        public float HealthShareLeft { get; }

        public TeamDeed Deed { get; }

        /// <summary>How many times, or how much Light. 0 with no deed.</summary>
        public int Count { get; }

        /// <summary>
        /// For SnareFreed: this screen's Lantern Spirit of the player who did the freeing. IsOwner says whether
        /// that is this PC's player. Otherwise none.
        /// </summary>
        public NetworkObject Helper { get; }

        /// <summary>For SnareFreed: the player who was freed. Otherwise none.</summary>
        public NetworkObject Helped { get; }
    }
}
