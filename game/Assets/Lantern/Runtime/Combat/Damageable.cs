using System;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// The one way anything can be hurt by the blade: the training dummy now; later the boss, its Boss Parts
    /// and the snare. Only the Host changes its health. Give it a Collider2D (on itself or a child) so the
    /// blade can touch it, and call ResetHealth on the Host when it appears.
    /// </summary>
    public class Damageable : NetworkBehaviour
    {
        private readonly SyncVar<int> health = new();
        private readonly SyncVar<bool> shielded = new();

        /// <summary>Host only: it lost this much health. The attacker is empty if no blade did it.</summary>
        public event Action<int, LanternBlade> Hurt;

        /// <summary>Host only: its health reached zero.</summary>
        public event Action Broken;

        public int Health => health.Value;

        public bool CanBeHurt => IsSpawned && health.Value > 0 && !shielded.Value;

        /// <summary>
        /// Whether this blade's swing can hurt it, asked on the attacker's PC and on the Host. Override it
        /// for a thing that some players cannot hurt.
        /// </summary>
        public virtual bool CanBeHurtBy(LanternBlade attacker) => CanBeHurt;

        /// <summary>
        /// There, but shielded for the moment, such as the Bell while it waits: a swing that touches it clinks
        /// instead of looking like a miss.
        /// </summary>
        public virtual bool Clinks => IsSpawned && health.Value > 0 && shielded.Value;

        /// <summary>What holds still on the attacker's screen when this is hit, with everything under it.</summary>
        public virtual Transform Picture => transform;

        /// <summary>
        /// For a Boss Part: the boss it belongs to. The two count as one enemy, so one swing hurts only one of them.
        /// Set it on every PC.
        /// </summary>
        public Damageable PartOf { get; internal set; }

        /// <summary>What a swing may hurt only once: the boss for a Boss Part, itself for anything else.</summary>
        internal Damageable Enemy => PartOf != null ? PartOf : this;

        /// <summary>Host only.</summary>
        public void ResetHealth(int amount)
        {
            if (IsServerInitialized)
                health.Value = Mathf.Max(0, amount);
        }

        /// <summary>Host only. While shielded nothing hurts it, for example a weak point that is shut.</summary>
        public void SetShielded(bool value)
        {
            if (IsServerInitialized)
                shielded.Value = value;
        }

        /// <summary>Host only. False if nothing happened. Override it to change the damage, for example to double it.</summary>
        public virtual bool TakeHit(int damage, LanternBlade attacker)
        {
            if (!IsServerInitialized || !CanBeHurtBy(attacker) || damage <= 0)
                return false;

            health.Value = Mathf.Max(0, health.Value - damage);
            ShowHit(attacker != null ? attacker.NetworkObject : null);
            Hurt?.Invoke(damage, attacker);
            if (health.Value == 0)
                Broken?.Invoke();
            return true;
        }

        /// <summary>How far a point is from the nearest part of this thing that is switched on.</summary>
        public float DistanceFrom(Vector2 point)
        {
            float nearest = float.MaxValue;
            foreach (Collider2D part in GetComponentsInChildren<Collider2D>())
            {
                // A switched-off collider would answer with the point itself, as if it were touching.
                // A child with its own Damageable, such as a Boss Part, is a different thing.
                if (part.enabled && part.GetComponentInParent<Damageable>() == this)
                    nearest = Mathf.Min(nearest, Vector2.Distance(point, part.ClosestPoint(point)));
            }
            return nearest;
        }

        [ObserversRpc]
        private void ShowHit(NetworkObject attacker)
        {
            // The attacker's own PC already flashed it when the blade touched it.
            if (attacker == null || !attacker.IsOwner)
                HitFlash.Show(gameObject);
        }
    }
}
