using System.Collections.Generic;
using FishNet.Object;

namespace Lantern
{
    /// <summary>Host only: counts what the players do for each other during one attempt.</summary>
    internal sealed class TeamTally
    {
        private readonly Dictionary<(NetworkObject helper, NetworkObject helped), int> frees = new();
        private int revives, light;

        public void Clear()
        {
            frees.Clear();
            revives = light = 0;
        }

        public void AddFree(NetworkObject helper, NetworkObject helped)
        {
            frees.TryGetValue((helper, helped), out int before);
            frees[(helper, helped)] = before + 1;
        }

        public void AddRevive() => revives++;

        public void AddLight(int amount) => light += amount;

        /// <summary>The one deed to tell: Snare frees, else revives, else Light passed.</summary>
        public (TeamDeed deed, int count, NetworkObject helper, NetworkObject helped) Best()
        {
            // Of the frees, those of the player who freed the same friend most often. Nobody who has left is named.
            (TeamDeed deed, int count, NetworkObject helper, NetworkObject helped) best = default;
            foreach (((NetworkObject helper, NetworkObject helped), int count) in frees)
                if (count > best.count && helper != null && helper.IsSpawned && helped != null && helped.IsSpawned)
                    best = (TeamDeed.SnareFreed, count, helper, helped);

            if (best.count > 0)
                return best;
            if (revives > 0)
                return (TeamDeed.Revived, revives, null, null);
            return light > 0 ? (TeamDeed.LightPassed, light, null, null) : default;
        }
    }
}
