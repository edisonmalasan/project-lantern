using FishNet.Managing;
using FishNet.Object;
using UnityEngine;

namespace Lantern
{
    /// <summary>Keeps the camera on this player's own Lantern Spirit, never on a friend's.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class FollowCamera : MonoBehaviour
    {
        /// <summary>Whose game this camera belongs to. Left empty, any network running here.</summary>
        public NetworkManager Network { get; set; }

        /// <summary>The Lantern Spirit being followed, once there is one.</summary>
        public LanternSpirit Target { get; private set; }

        private void LateUpdate()
        {
            bool found = false;
            if (Target == null || !Target.IsOwner)
            {
                Target = FindOwnSpirit();
                found = Target != null;
            }
            if (Target == null)
                return;

            MovementSettings settings = Target.Movement.Settings;
            Vector3 goal = Target.transform.position + Vector3.up * settings.cameraHeightOffset;
            goal.z = transform.position.z;
            // Jump straight there the first time, then close the same share of the gap per second at any frame rate.
            float share = found ? 1f : 1f - Mathf.Exp(-settings.cameraSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, goal, share);
            GetComponent<Camera>().orthographicSize = settings.cameraSize;
        }

        private LanternSpirit FindOwnSpirit()
        {
            if (Network != null)
                return OwnSpiritIn(Network);

            // Each game makes a new network, so look again instead of remembering one.
            foreach (NetworkManager network in NetworkManager.Instances)
            {
                LanternSpirit spirit = OwnSpiritIn(network);
                if (spirit != null)
                    return spirit;
            }
            return null;
        }

        private static LanternSpirit OwnSpiritIn(NetworkManager network)
        {
            if (!network.IsClientStarted)
                return null;

            foreach (NetworkObject spawned in network.ClientManager.Objects.Spawned.Values)
                if (spawned.IsOwner && spawned.TryGetComponent(out LanternSpirit spirit))
                    return spirit;
            return null;
        }
    }
}
