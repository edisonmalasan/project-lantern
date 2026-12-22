using FishNet.Managing;
using FishNet.Object;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Keeps the camera on this player's own Lantern Spirit, never on a friend's. It glides after it,
    /// cuts straight there after an instant move, and never shows anything outside the room (RoomBounds).
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class FollowCamera : MonoBehaviour
    {
        /// <summary>Whose game this camera belongs to. Left empty, any network running here.</summary>
        public NetworkManager Network { get; set; }

        /// <summary>The Lantern Spirit being followed, once there is one.</summary>
        public LanternSpirit Target { get; private set; }

        private Vector2 targetWas;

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
            var view = GetComponent<Camera>();
            view.orthographicSize = settings.cameraSize;

            // Too far for any movement in one frame: a teleport or a respawn. Noticed here, so that
            // whatever moves a player does not have to tell the camera.
            Vector2 target = Target.transform.position;
            bool cut = found || Vector2.Distance(target, targetWas) > settings.cameraCutDistance;
            targetWas = target;

            Vector3 goal = InsideRoom(target + Vector2.up * settings.cameraHeightOffset, target, view);
            // Otherwise close the same share of the gap per second at any frame rate.
            float share = cut ? 1f : 1f - Mathf.Exp(-settings.cameraSharpness * Time.deltaTime);
            Vector3 next = Vector2.Lerp(transform.position, goal, share);
            next = InsideRoom(next, target, view);
            next.z = transform.position.z;
            transform.position = next;
        }

        /// <summary>The nearest place for the camera where its whole view is inside the room.</summary>
        private static Vector3 InsideRoom(Vector2 centre, Vector2 target, Camera view)
        {
            RoomBounds room = RoomBounds.Around(target);
            if (room == null)
                return centre;

            Rect area = room.Area;
            float halfHeight = view.orthographicSize;
            float halfWidth = halfHeight * view.aspect;
            return new Vector3(
                Fit(centre.x, area.xMin, area.xMax, halfWidth),
                Fit(centre.y, area.yMin, area.yMax, halfHeight));
        }

        // A room smaller than the view is shown centred.
        private static float Fit(float centre, float low, float high, float half) =>
            high - low <= 2f * half ? (low + high) / 2f : Mathf.Clamp(centre, low + half, high - half);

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
