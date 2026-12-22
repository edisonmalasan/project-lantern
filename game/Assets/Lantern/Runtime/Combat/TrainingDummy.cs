using System.Collections.Generic;
using FishNet.Object;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// A practice target. It takes hits and refills itself. If allowed to, it also attacks: a low area
    /// around it grows and turns from orange to red before it hurts, so there is time to get out.
    /// </summary>
    [RequireComponent(typeof(Damageable))]
    public sealed class TrainingDummy : AttackSource
    {
        [SerializeField, Tooltip("Whether this dummy attacks now and then, to practise dodging. The Host's setting counts.")]
        private bool attacks;

        [SerializeField] private SpriteRenderer strikeShape;

        private Damageable damageable;
        private SpriteRenderer body;
        private Color bodyColour;

        // Host only.
        private readonly Dictionary<LanternVitals, float> fallenSince = new();
        private int lastAttack;
        private float nextAttackAt, refillAt;

        // Every side: the attack being shown.
        private int shownAttack;
        private float shownAt;

        public bool Attacks
        {
            get => attacks;
            set => attacks = value;
        }

        public bool IsWarning => shownAttack > 0 && Time.time < shownAt + Settings.dummyWarningSeconds;

        public bool IsStriking => shownAttack > 0 && !IsWarning
            && Time.time < shownAt + Settings.dummyWarningSeconds + Settings.dummyStrikeSeconds;

        private static CombatSettings Settings => CombatSettings.Current;

        private void Awake()
        {
            damageable = GetComponent<Damageable>();
            body = GetComponent<SpriteRenderer>();
            bodyColour = body.color;
        }

        public override void OnStartNetwork()
        {
            // lastAttack keeps counting up: players remember which numbers have hurt them.
            shownAttack = 0;
            refillAt = 0f;
            fallenSince.Clear();
        }

        public override void OnStartServer()
        {
            damageable.ResetHealth(Settings.dummyHealth);
            damageable.Hurt += OnHurt;
            nextAttackAt = Time.time + Settings.dummyRestSeconds;
        }

        public override void OnStopServer() => damageable.Hurt -= OnHurt;

        /// <summary>Host only: attack now. Returns the attack's number.</summary>
        public int StartAttack()
        {
            if (!IsServerInitialized)
                return 0;

            ShowAttack(++lastAttack);
            return lastAttack;
        }

        public override bool TryGetDamage(int attack, out int damage)
        {
            damage = Settings.dummyAttackDamage;
            // The one before the newest counts too: its report may still be on the way.
            return attack >= 1 && attack <= lastAttack && attack >= lastAttack - 1;
        }

        private void Update()
        {
            if (IsServerInitialized)
                RunOnHost();
            if (IsClientInitialized && IsStriking)
                TouchOwnPlayer();
            Draw();
        }

        private void RunOnHost()
        {
            if (refillAt > 0f && Time.time >= refillAt)
            {
                refillAt = 0f;
                damageable.ResetHealth(Settings.dummyHealth);
            }

            if (attacks && Time.time >= nextAttackAt)
            {
                StartAttack();
                nextAttackAt = Time.time + Settings.dummyWarningSeconds + Settings.dummyStrikeSeconds
                    + Settings.dummyRestSeconds;
            }

            // Until Ghosts exist, give a fallen player their health back, so practice can go on.
            foreach (NetworkObject spawned in ServerManager.Objects.Spawned.Values)
            {
                if (!spawned.TryGetComponent(out LanternVitals player))
                    continue;

                if (!player.IsFallen)
                    fallenSince.Remove(player);
                else if (!fallenSince.TryGetValue(player, out float since))
                    fallenSince[player] = Time.time;
                else if (Time.time - since >= Settings.dummyRecoverSeconds)
                    player.Restore();
            }
        }

        /// <summary>Each player's PC decides whether the attack touched its own Lantern Spirit.</summary>
        private void TouchOwnPlayer()
        {
            var area = new Bounds(transform.position,
                new Vector3(Settings.dummyStrikeSize.x, Settings.dummyStrikeSize.y, 1f));

            foreach (NetworkObject owned in ClientManager.Connection.Objects)
            {
                if (owned.TryGetComponent(out LanternVitals player) && area.Intersects(player.Body))
                    player.Touched(this, shownAttack, transform.position);
            }
        }

        private void Draw()
        {
            float health = Mathf.Clamp01((float)damageable.Health / Settings.dummyHealth);
            body.color = damageable.Health > 0 ? Color.Lerp(Color.red, bodyColour, health) : Color.gray;

            if (strikeShape == null)
                return;

            strikeShape.enabled = IsWarning || IsStriking;
            if (!strikeShape.enabled)
                return;

            float grown = IsStriking ? 1f : Mathf.Lerp(0.2f, 1f, (Time.time - shownAt) / Settings.dummyWarningSeconds);
            strikeShape.transform.localScale =
                new Vector3(Settings.dummyStrikeSize.x, Settings.dummyStrikeSize.y * grown, 1f);
            strikeShape.color = IsStriking ? new Color(1f, 0.1f, 0.1f, 0.8f) : new Color(1f, 0.6f, 0.1f, 0.4f);
        }

        private void OnHurt(int damage, LanternBlade attacker) => refillAt = Time.time + Settings.dummyResetSeconds;

        [ObserversRpc]
        private void ShowAttack(int attack)
        {
            shownAttack = attack;
            shownAt = Time.time;
        }
    }
}
