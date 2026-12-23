using FishNet.Managing;
using FishNet.Object;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// The room the Bell is fought in: BossArena.prefab. Its own position is the middle of the floor. The
    /// walls, floor and ledges are part of the prefab; the boss is networked, so the Host adds it.
    /// </summary>
    public sealed class BossArena : MonoBehaviour
    {
        /// <summary>Height of the rail the Bell slides along, above the floor.</summary>
        public const float RailHeight = 12f;

        private void Awake() => gameObject.AddComponent<RoomLook>();

        /// <summary>The space inside the walls, from the floor to the rail, for a camera to stay within.</summary>
        public Bounds Bounds
        {
            get
            {
                float width = 2f * BellSettings.Current.arenaHalfWidth;
                return new Bounds(transform.position + Vector3.up * (RailHeight / 2f),
                    new Vector3(width, RailHeight, 0f));
            }
        }

        /// <summary>
        /// Host only: put the Bell into this room, for everyone. It waits until StartFight. Calling it again
        /// returns the same one.
        /// </summary>
        public BellBoss SpawnBell(NetworkManager host)
        {
            if (!host.IsServerStarted)
                return null;
            if (Bell != null && Bell.IsSpawned)
                return Bell;

            var prefab = Resources.Load<NetworkObject>("BellBoss");
            NetworkObject instance = Instantiate(prefab, transform.position, Quaternion.identity);
            host.ServerManager.Spawn(instance);
            return Bell = instance.GetComponent<BellBoss>();
        }

        /// <summary>Host only: the boss put here by SpawnBell.</summary>
        public BellBoss Bell { get; private set; }
    }
}
