using System.Collections.Generic;
using FishNet.Component.Transforming;
using FishNet.Connection;
using FishNet.Object;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lantern
{
    /// <summary>
    /// A player character. The owning player's PC moves it; everyone else is shown where it was sent
    /// (ADR 0001).
    /// </summary>
    [RequireComponent(typeof(LanternMovement), typeof(NetworkTransform))]
    public sealed class LanternSpirit : NetworkBehaviour
    {
        private DeviceInput devices;

        public LanternMovement Movement => GetComponent<LanternMovement>();

        /// <summary>Called on each PC for every player in this World, after the session is ready.</summary>
        public void EnterWorld(Rules.WorldGuest me, int player, IReadOnlyDictionary<int, LanternSpirit> players)
        {
            GetComponent<LanternTether>().EnterWorld(me, player, players);
            Movement.UseGround(me);
        }

        public void LeaveWorld() => GetComponent<LanternTether>().LeaveWorld();

        public override void OnStartClient() => ApplyOwnership();

        public override void OnOwnershipClient(NetworkConnection previousOwner) => ApplyOwnership();

        public override void OnStopClient() => ReleaseDevices();

        // A game that is torn down may destroy this without stopping it first.
        private void OnDestroy() => ReleaseDevices();

        private void ApplyOwnership()
        {
            LanternMovement movement = Movement;
            var body = GetComponent<Rigidbody2D>();
            GetComponent<NetworkTransform>().SetInterpolation((ushort)movement.Settings.remoteSmoothingTicks);

            if (IsOwner)
            {
                devices ??= new DeviceInput(InputSystem.actions);
                movement.InputSource = devices;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
            }
            else
            {
                ReleaseDevices();
                // The network moves the transform directly; physics must not smooth over it.
                body.interpolation = RigidbodyInterpolation2D.None;
            }
            movement.enabled = IsOwner;

            if (!TryGetComponent(out SpiritLook look))
                look = gameObject.AddComponent<SpiritLook>();
            // With two players the one that is not the Host's is the Guest's, so each PC knows who is who by itself.
            // More players need a character for each, which the Host must then hand out.
            look.Show(isOwn: IsOwner, isHosts: IsOwner == IsServerStarted);
        }

        private void ReleaseDevices()
        {
            devices?.Dispose();
            devices = null;
            Movement.InputSource = null;
        }
    }
}
