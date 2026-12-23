using System.Collections.Generic;
using FishNet.Object;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Who and what is in this PC's game, for everything drawn over it. The one place that searches for them. A
    /// search makes a little garbage, so it happens only when something came or went, and once a second.
    /// </summary>
    internal sealed class FightFacts
    {
        private const float SearchAgainSeconds = 1f;

        private readonly LanternVitals own;
        private readonly List<LanternVitals> players = new();
        private int thingsSeen = -1;
        private float searchAgainAt;

        public FightFacts(LanternVitals own) => this.own = own;

        /// <summary>This PC's own player first. Empty while they are not in a game.</summary>
        public List<LanternVitals> Players => players;

        /// <summary>The other player, or none.</summary>
        public LanternVitals Friend => players.Count > 1 ? players[1] : null;

        /// <summary>The boss, or none.</summary>
        public BellBoss Bell { get; private set; }

        /// <summary>Search at the next Read, whatever has changed.</summary>
        public void Forget() => thingsSeen = -1;

        public void Read()
        {
            if (!own.IsClientInitialized || !own.IsOwner)
            {
                players.Clear();
                Bell = null;
                thingsSeen = -1;
                return;
            }

            IReadOnlyDictionary<int, NetworkObject> spawned = own.NetworkManager.ClientManager.Objects.Spawned;
            if (spawned.Count == thingsSeen && Time.unscaledTime < searchAgainAt && AllStillHere())
                return;

            thingsSeen = spawned.Count;
            searchAgainAt = Time.unscaledTime + SearchAgainSeconds;
            players.Clear();
            Bell = null;
            foreach (NetworkObject thing in spawned.Values)
            {
                if (thing.TryGetComponent(out LanternVitals player))
                    players.Add(player);
                else if (thing.TryGetComponent(out BellBoss bell))
                    Bell = bell;
            }
            players.Sort((one, other) => one == own ? -1 : other == own ? 1 : one.ObjectId.CompareTo(other.ObjectId));
        }

        // Something destroyed reads as null, but is not the same as never having been there.
        private bool AllStillHere()
        {
            foreach (LanternVitals player in players)
                if (player == null || !player.IsSpawned)
                    return false;
            return Bell is null || (Bell != null && Bell.IsSpawned);
        }
    }
}
