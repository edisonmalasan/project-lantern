using System.Collections.Generic;
using FishNet.Managing;
using FishNet.Object;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Keeps the camera on this player's own Lantern Spirit, never on a friend's. It glides after it,
    /// cuts straight there after an instant move, and never shows anything outside the room (RoomBounds).
    /// It can shake for a moment, also without showing anything outside the room.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class FollowCamera : MonoBehaviour
    {
        /// <summary>Whose game this camera belongs to. Left empty, any network running here.</summary>
        public NetworkManager Network { get; set; }

        /// <summary>The Lantern Spirit being followed, once there is one.</summary>
        public LanternSpirit Target { get; private set; }

        /// <summary>How far the camera is shaking at this moment, in units. 0 when it is not.</summary>
        public float ShakeNow => shakeLeft > 0f ? shakeStrength * shakeLeft / shakeSeconds : 0f;

        internal static IReadOnlyList<FollowCamera> All => all;

        private static readonly List<FollowCamera> all = new();

        private Vector2 targetWas;
        // Where the camera would be without the shake.
        private Vector2 still;
        private float shakeStrength, shakeSeconds, shakeLeft;

        /// <summary>
        /// Shakes by up to this many units, dying away over this time. Does nothing if the player has turned it
        /// off (GameOptions), or during a stronger shake.
        /// </summary>
        public void Shake(float strength, float seconds)
        {
            if (!GameOptions.CameraShake || seconds <= 0f || strength <= ShakeNow)
                return;

            shakeStrength = strength;
            shakeSeconds = shakeLeft = seconds;
        }

        private void OnEnable() => all.Add(this);

        private void OnDisable()
        {
            all.Remove(this);
            shakeLeft = 0f;
        }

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
            still = InsideRoom(Vector2.Lerp(still, goal, share), target, view);
            Vector3 next = Shaken(target, view);
            next.z = transform.position.z;
            transform.position = next;
        }

        /// <summary>
        /// Where the shake puts the camera now. The view closes in by as much as it shakes: a room no taller than
        /// the view would otherwise leave it no space to move up or down.
        /// </summary>
        private Vector2 Shaken(Vector2 target, Camera view)
        {
            // Turned off during a shake: it ends at once.
            if (!GameOptions.CameraShake)
                shakeLeft = 0f;
            float size = ShakeNow;
            if (size <= 0f)
                return still;

            shakeLeft -= Time.deltaTime;
            view.orthographicSize -= size;
            var offset = new Vector2(Mathf.Sin(Time.time * 83f), Mathf.Sin(Time.time * 107f + 1f)) * size;
            return InsideRoom(still + offset, target, view);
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
