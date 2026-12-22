using System;
using System.Collections.Generic;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// A Lantern Spirit's health and Light. The Host owns both numbers. The owning player's PC decides when
    /// it has been hit and when the player wants to heal, shows that at once, and reports it (ADR 0001).
    /// </summary>
    public sealed class LanternVitals : NetworkBehaviour
    {
        private readonly SyncVar<int> health = new();
        private readonly SyncVar<int> light = new();

        // Host only.
        private readonly HashSet<(AttackSource, int)> countedAttacks = new();
        private float hostProtectedUntil, hostHealDoneAt;

        // Owning player only.
        private readonly HashSet<(AttackSource, int)> touchedAttacks = new();
        private float protectedUntil, healDoneAt;

        /// <summary>Owning player only: push the Lantern Spirit away at this velocity.</summary>
        public event Action<Vector2> KnockedBack;

        /// <summary>Host only: this player lost health.</summary>
        public event Action WasHit;

        public int Health => health.Value;
        public int Light => light.Value;

        /// <summary>No health left. A fallen Lantern Spirit cannot swing, heal or be hurt.</summary>
        public bool IsFallen => health.Value <= 0;

        /// <summary>Owning player only: true while healing, when movement should be nearly still.</summary>
        public bool ShouldStandStill => healDoneAt > 0f;

        /// <summary>The space the Lantern Spirit takes up, for attacks to test against.</summary>
        public Bounds Body => TryGetComponent(out Collider2D shape)
            ? shape.bounds
            : new Bounds(transform.position, Vector3.one);

        private bool CanHeal =>
            !IsFallen && Light >= Settings.healCost && Health < Settings.maxHealth;

        private static CombatSettings Settings => CombatSettings.Current;

        public override void OnStartNetwork()
        {
            countedAttacks.Clear();
            touchedAttacks.Clear();
            hostProtectedUntil = hostHealDoneAt = protectedUntil = healDoneAt = 0f;
        }

        public override void OnStartServer()
        {
            health.Value = Settings.maxHealth;
            light.Value = 0;
        }

        public override void OnStartClient()
        {
            if (IsOwner && !TryGetComponent(out CombatControls _))
            {
                gameObject.AddComponent<CombatControls>();
                gameObject.AddComponent<CombatHud>();
            }
        }

        /// <summary>
        /// Owning player only: start healing while the player holds the button, stop when they let go.
        /// Returns whether a heal is under way. One call to start gives at most one heal.
        /// </summary>
        public bool SetHealing(bool wanted)
        {
            if (!IsOwner)
                return false;

            if (!wanted && ShouldStandStill)
            {
                healDoneAt = 0f;
                StopHealOnHost();
            }
            else if (wanted && !ShouldStandStill && CanHeal)
            {
                healDoneAt = Time.time + Settings.healSeconds;
                RequestHeal();
            }
            return ShouldStandStill;
        }

        /// <summary>
        /// Owning player only: an attack touched this Lantern Spirit on this screen. Call it for as long as
        /// they overlap; each numbered attack hurts once. False if it did nothing.
        /// </summary>
        public bool Touched(AttackSource source, int attack, Vector2 from)
        {
            if (!IsOwner || IsFallen || Time.time < protectedUntil || !touchedAttacks.Add((source, attack)))
                return false;

            ReactToBeingHit();
            float away = transform.position.x >= from.x ? 1f : -1f;
            KnockedBack?.Invoke(new Vector2(away * Settings.knockbackSpeed, Settings.knockbackUpSpeed));
            ReportBeingHit(source, attack);
            return true;
        }

        /// <summary>
        /// Host only: damage the Host decides by itself, such as the snare. False if nothing happened,
        /// because the player is fallen or still protected.
        /// </summary>
        public bool Hurt(int damage) => IsServerInitialized && TakeDamage(damage, ownerAlreadyShowedIt: false);

        /// <summary>Host only: give or take Light. It stays between zero and the most that can be held.</summary>
        public void AddLight(int amount)
        {
            if (IsServerInitialized)
                light.Value = Mathf.Clamp(light.Value + amount, 0, Settings.maxLight);
        }

        /// <summary>Host only: full health again.</summary>
        public void Restore()
        {
            if (IsServerInitialized)
                health.Value = Settings.maxHealth;
        }

        /// <summary>Host only: back up after falling, with this much health, and safe from harm for a while.</summary>
        public void Revive(int withHealth, float safeSeconds)
        {
            if (!IsServerInitialized)
                return;

            health.Value = Mathf.Clamp(withHealth, 1, Settings.maxHealth);
            hostHealDoneAt = 0f;
            hostProtectedUntil = Time.time + safeSeconds;
            ResetOwnTimers(Owner, safeSeconds);
        }

        /// <summary>Host only: as at the start of a fight, with full health and no Light.</summary>
        public void StartAgain()
        {
            if (!IsServerInitialized)
                return;

            Restore();
            light.Value = 0;
            hostHealDoneAt = hostProtectedUntil = 0f;
            ResetOwnTimers(Owner, 0f);
        }

        internal void ReportBeingHit(AttackSource source, int attack) => CountAttackOnHost(source, attack);

        internal void RequestHeal() => StartHealOnHost();

        private void Update()
        {
            if (healDoneAt > 0f && Time.time >= healDoneAt)
                healDoneAt = 0f;

            if (IsServerInitialized && hostHealDoneAt > 0f && Time.time >= hostHealDoneAt)
                FinishHealOnHost();
        }

        private void FinishHealOnHost()
        {
            hostHealDoneAt = 0f;
            if (CanHeal)
            {
                light.Value -= Settings.healCost;
                health.Value = Mathf.Min(Settings.maxHealth, health.Value + Settings.healAmount);
            }
        }

        private void ReactToBeingHit()
        {
            protectedUntil = Time.time + Settings.protectedSeconds;
            healDoneAt = 0f;
            HitFlash.Show(gameObject);
        }

        private bool TakeDamage(int damage, bool ownerAlreadyShowedIt)
        {
            if (IsFallen || damage <= 0 || Time.time < hostProtectedUntil)
                return false;

            health.Value = Mathf.Max(0, health.Value - damage);
            hostProtectedUntil = Time.time + Settings.protectedSeconds - Settings.hostGraceSeconds;
            hostHealDoneAt = 0f;
            ShowHurt(ownerAlreadyShowedIt);
            WasHit?.Invoke();
            return true;
        }

        [TargetRpc]
        private void ResetOwnTimers(NetworkConnection owner, float safeSeconds)
        {
            protectedUntil = Time.time + safeSeconds;
            healDoneAt = 0f;
        }

        [ServerRpc]
        private void StartHealOnHost()
        {
            // The owner only asks again once its last heal is over, so one that is nearly done here is done.
            if (hostHealDoneAt > 0f && hostHealDoneAt - Time.time <= Settings.hostGraceSeconds)
                FinishHealOnHost();
            if (hostHealDoneAt <= 0f && CanHeal)
                hostHealDoneAt = Time.time + Settings.healSeconds;
        }

        [ServerRpc]
        private void StopHealOnHost() => hostHealDoneAt = 0f;

        [ServerRpc]
        private void CountAttackOnHost(AttackSource source, int attack)
        {
            // Nothing to do if the source is gone, made no such attack, or this attack was already counted.
            if (source == null || !source.TryGetDamage(attack, out int damage) || !countedAttacks.Add((source, attack)))
                return;

            // The owner's PC has already cancelled its heal on its own screen, so the Host must agree, even
            // when its protected time refuses the damage.
            hostHealDoneAt = 0f;
            TakeDamage(damage, ownerAlreadyShowedIt: true);
        }

        [ObserversRpc]
        private void ShowHurt(bool ownerAlreadyShowedIt)
        {
            if (!IsOwner)
                HitFlash.Show(gameObject);
            else if (!ownerAlreadyShowedIt)
                ReactToBeingHit();
        }
    }
}
