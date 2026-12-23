using System;
using System.Collections.Generic;
using FishNet.Object;
using UnityEngine;

namespace Lantern
{
    public enum SwingDirection
    {
        Left,
        Right,
        Up,
        Down
    }

    /// <summary>
    /// The blade. The attacker's PC finds what a swing touched, shows it at once and reports it. The Host
    /// checks the report and decides the damage and the Light.
    /// </summary>
    [RequireComponent(typeof(LanternVitals))]
    public sealed class LanternBlade : NetworkBehaviour
    {
        private const float AimDeadZone = 0.2f;
        // A diagonal on the keyboard or stick reads about 0.7 each way, and counts as up or down.
        private const float UpOrDownAim = 0.5f;

        // Host only: the newest swing reported, and the enemies it has already hit.
        private readonly HashSet<Damageable> counted = new();
        private int countedSwing;

        // Owning player only.
        private readonly HashSet<Damageable> touched = new();
        // The enemies this swing has hurt. A boss and its Boss Part are one.
        private readonly HashSet<Damageable> struck = new();
        private readonly List<Collider2D> overlaps = new();
        private float nextSwingAt, swingEndsAt;
        private bool swinging, bounced, landed, clinked;
        private SwingDirection swingDirection;

        private LanternVitals vitals;

        /// <summary>Every side: this Lantern Spirit swung.</summary>
        public event Action<SwingDirection> Swung;

        /// <summary>Owning player only: the blade touched this, as seen on their screen.</summary>
        public event Action<Damageable> Landed;

        /// <summary>Owning player only: a down hit; give the Lantern Spirit this upward speed.</summary>
        public event Action<float> Bounced;

        /// <summary>Owning player only: counts this player's swings.</summary>
        public int SwingNumber { get; private set; }

        private static CombatSettings Settings => CombatSettings.Current;

        /// <summary>
        /// Which swing the player means. Down only works in the air; with no aim up or down, it swings
        /// forward, the way the player is facing or aiming.
        /// </summary>
        public static SwingDirection DirectionFor(Vector2 aim, bool facingRight, bool grounded)
        {
            if (aim.y > UpOrDownAim)
                return SwingDirection.Up;
            if (aim.y < -UpOrDownAim && !grounded)
                return SwingDirection.Down;
            if (Mathf.Abs(aim.x) > AimDeadZone)
                facingRight = aim.x > 0f;
            return facingRight ? SwingDirection.Right : SwingDirection.Left;
        }

        private void Awake() => vitals = GetComponent<LanternVitals>();

        public override void OnStartNetwork()
        {
            counted.Clear();
            countedSwing = SwingNumber = 0;
            nextSwingAt = 0f;
            swinging = false;
        }

        /// <summary>
        /// Owning player only. False if they cannot swing now: too soon after the last swing, healing or fallen.
        /// </summary>
        public bool Swing(SwingDirection direction)
        {
            if (!IsOwner || vitals.IsFallen || vitals.ShouldStandStill || Time.time < nextSwingAt)
                return false;

            nextSwingAt = Time.time + 1f / Settings.swingsPerSecond;
            swingEndsAt = Time.time + Settings.swingActiveSeconds;
            swingDirection = direction;
            swinging = true;
            bounced = landed = clinked = false;
            touched.Clear();
            struck.Clear();
            SwingNumber++;

            Swung?.Invoke(direction);
            SendSwing(direction);
            TouchWhatIsInReach();
            return true;
        }

        internal void ReportHit(int swing, Damageable target) => CountHitOnHost(swing, target);

        private void Update()
        {
            if (swinging)
            {
                TouchWhatIsInReach();
                swinging = Time.time < swingEndsAt;
            }
        }

        private void TouchWhatIsInReach()
        {
            (Vector2 offset, Vector2 size) = Area(swingDirection);
            gameObject.scene.GetPhysicsScene2D().OverlapBox((Vector2)transform.position + offset, size, 0f,
                new ContactFilter2D { useTriggers = true }, overlaps);

            Collider2D shielded = null;
            foreach (Collider2D found in overlaps)
            {
                Damageable target = found.GetComponentInParent<Damageable>();
                // The tests run a Host and a Guest in one game, so only look at this side's copies.
                if (target == null || target.NetworkManager != NetworkManager)
                    continue;
                if (target.CanBeHurtBy(this))
                {
                    // Both at the same moment: the Boss Part is the one hurt.
                    if (!ReachesPartOf(target) && touched.Add(target) && struck.Add(target.Enemy))
                        Land(target);
                }
                else if (target.Clinks)
                {
                    shielded = found;
                    // Met shielded, so this swing leaves it alone even if the shield drops meanwhile.
                    touched.Add(target);
                }
            }

            // Once a swing, and only for one that has hit nothing else.
            if (shielded != null && !clinked && !landed)
            {
                clinked = true;
                Feedback.Clink(shielded.ClosestPoint(transform.position));
            }
        }

        /// <summary>Whether the swing is also touching a Boss Part of this that it can hurt.</summary>
        private bool ReachesPartOf(Damageable boss)
        {
            foreach (Collider2D found in overlaps)
            {
                Damageable part = found.GetComponentInParent<Damageable>();
                if (part != null && part.PartOf == boss && !touched.Contains(part) && part.CanBeHurtBy(this))
                    return true;
            }
            return false;
        }

        private HitFeedback Feedback =>
            TryGetComponent(out HitFeedback feedback) ? feedback : gameObject.AddComponent<HitFeedback>();

        private void Land(Damageable target)
        {
            landed = true;
            HitFlash.Show(target.gameObject);
            Feedback.Hit(target.gameObject);
            Landed?.Invoke(target);

            if (swingDirection == SwingDirection.Down && !bounced)
            {
                bounced = true;
                Bounced?.Invoke(Settings.downHitBounceSpeed);
            }
            ReportHit(SwingNumber, target);
        }

        private static (Vector2 offset, Vector2 size) Area(SwingDirection direction)
        {
            Vector2 aim = direction switch
            {
                SwingDirection.Left => Vector2.left,
                SwingDirection.Right => Vector2.right,
                SwingDirection.Up => Vector2.up,
                _ => Vector2.down
            };
            Vector2 size = aim.x != 0f
                ? new Vector2(Settings.bladeReach, Settings.bladeWidth)
                : new Vector2(Settings.bladeWidth, Settings.bladeReach);
            return (aim * (Settings.bladeReach / 2f), size);
        }

        [ServerRpc]
        private void SendSwing(SwingDirection direction) => ShowOnOtherScreens(direction);

        [ObserversRpc(ExcludeOwner = true)]
        private void ShowOnOtherScreens(SwingDirection direction) => Swung?.Invoke(direction);

        [ServerRpc]
        private void CountHitOnHost(int swing, Damageable target)
        {
            // An older swing than one already reported is a late copy: messages arrive in the order sent.
            if (target == null || vitals.IsFallen || swing < countedSwing)
                return;

            if (swing > countedSwing)
            {
                countedSwing = swing;
                counted.Clear();
            }
            if (target.DistanceFrom(transform.position) > Settings.hostHitDistance || !counted.Add(target.Enemy))
                return;

            if (target.TakeHit(Settings.bladeDamage, this))
                vitals.AddLight(Settings.lightPerHit);
        }
    }
}
