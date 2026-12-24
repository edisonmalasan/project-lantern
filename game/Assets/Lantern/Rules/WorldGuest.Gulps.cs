using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // What the Host says of bees and of coins on the ground.
    public sealed partial class WorldGuest
    {
        private readonly Dictionary<int, BeeState> bees = new Dictionary<int, BeeState>();
        private readonly Dictionary<int, (float X, float Y)> coins = new Dictionary<int, (float X, float Y)>();

        /// <summary>The bees this player sees, by the Host's numbers.</summary>
        public IReadOnlyDictionary<int, BeeState> Bees => bees;

        /// <summary>The coins that lie near.</summary>
        public IReadOnlyDictionary<int, (float X, float Y)> Coins => coins;

        /// <summary>This coin is gone, and this player has it: null if nobody does.</summary>
        public event Action<int, int?> CoinGone;
    }
}
