using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Passing Light to a friend by holding heal while the Tether is on them. The holder's PC asks; the Host
    /// times it and moves the Light in one step, so none is lost or made.
    /// </summary>
    public sealed partial class LanternTether
    {
        // On every PC: Light is on its way along this player's thread.
        private readonly SyncVar<bool> passingLight = new(new SyncTypeSettings(0f));

        // Owning player only: this press of heal belongs to the Tether, until it is let go.
        private bool lightPress;

        // Host only: the link the Light is going along, and when it arrives.
        private uint lightLink;
        private float lightArrivesAt;

        /// <summary>
        /// Heal, held while the thread is on a standing friend, passes Light instead of healing. The press stays
        /// taken until it is let go, even if the thread drops, so that nobody heals by accident. Combat reads the
        /// input after this, because it starts listening later.
        /// </summary>
        private void ReadHealForLight(ref MovementInput input)
        {
            if (!input.HealHeld)
            {
                if (lightPress && IsSpawned)
                    StopLight();
                lightPress = false;
                return;
            }

            if (!lightPress)
            {
                if (heldFriend == null || heldAsGhost)
                    return;

                lightPress = true;
                StartLight(attachment);
            }
            input.HealHeld = false;
        }

        [ServerRpc]
        private void StartLight(uint id)
        {
            if (!link.Value.Attached || link.Value.Id != id)
                return;

            // With nothing to pass, or no room for it, the thread does not turn gold.
            LanternTether friend = FriendOf(link.Value);
            if (friend == null || LightToPass(friend) <= 0)
                return;

            lightLink = id;
            lightArrivesAt = Time.time + settings.lightPassSeconds;
            passingLight.Value = true;
        }

        [ServerRpc]
        private void StopLight() => passingLight.Value = false;

        private int LightToPass(LanternTether friend) => Mathf.Min(settings.lightPassAmount, vitals.Light,
            CombatSettings.Current.maxLight - friend.vitals.Light);

        /// <summary>Host only: called every frame.</summary>
        private void HostPassLight()
        {
            if (!passingLight.Value)
                return;

            LanternTether friend = link.Value.Id == lightLink ? FriendOf(link.Value) : null;
            // Anything that ends the thread, or makes either a Ghost, moves nothing. So does a friend who has
            // filled up, or a giver who has run out, on the way.
            bool broken = friend == null || friend.IsFallen || IsFallen || LightToPass(friend) <= 0;
            if (!broken && Time.time < lightArrivesAt)
                return;

            passingLight.Value = false;
            if (broken)
                return;

            int amount = LightToPass(friend);
            vitals.AddLight(-amount);
            friend.vitals.AddLight(amount);
            FightDirector.For(NetworkManager).Tally.AddLight(amount);
        }
    }
}
