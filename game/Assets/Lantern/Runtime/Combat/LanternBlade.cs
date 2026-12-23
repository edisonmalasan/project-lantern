using System;
using System.Collections.Generic;
using FishNet.Connection;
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

        // Host only: the newest swing reported, and what it has already hit.
        private readonly HashSet<Damageable> counted = new();
        private int countedSwing;

        // Owning player only.
        private readonly HashSet<Damageable> touched = new();
        private readonly List<Collider2D> overlaps = new();
        private float nextSwingAt, swingEndsAt;
        private bool swinging, bounced, landed, clinked;
        private SwingDirection swingDirection;

        private LanternVitals vitals;
        private SpriteRenderer arc;
        private float arcHiddenAt;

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
            SwingNumber++;

            Show(direction);
            SendSwing(direction);
            TouchWhatIsInReach();
            return true;
        }

        internal void ReportHit(int swing, Damageable target) => CountHitOnHost(swing, target);

        /// <summary>Host only: the swing being counted does not hurt this after all.</summary>
        internal void Spare(Damageable thing)
        {
            counted.Add(thing);
            // The swing may still be out on the attacker's screen: it must not flash or pause there either.
            // This reaches a Guest before the news that the thing can now be hurt.
            if (IsOwner)
                touched.Add(thing);
            else if (Owner.IsActive)
                SpareOnOwnersScreen(Owner, countedSwing, thing);
        }

        [TargetRpc]
        private void SpareOnOwnersScreen(NetworkConnection owner, int swing, Damageable thing)
        {
            if (swing == SwingNumber && thing != null)
                touched.Add(thing);
        }

        private void Update()
        {
            if (swinging)
            {
                TouchWhatIsInReach();
                swinging = Time.time < swingEndsAt;
            }
            if (arc != null && Time.time >= arcHiddenAt)
                arc.enabled = false;
        }

        private void TouchWhatIsInReach()
        {
            (Vector2 offset, Vector2 size) = Area(swingDirection);
            Physics2D.OverlapBox((Vector2)transform.position + offset, size, 0f,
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
                    if (touched.Add(target))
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

        /// <summary>A pale shape where the blade is, for as long as the swing lasts.</summary>
        private void Show(SwingDirection direction)
        {
            if (arc == null && TryGetComponent(out SpriteRenderer body))
            {
                arc = new GameObject("SwingArc").AddComponent<SpriteRenderer>();
                arc.transform.SetParent(transform, false);
                arc.sprite = body.sprite;
                arc.sharedMaterial = body.sharedMaterial;
                arc.color = new Color(1f, 1f, 1f, 0.45f);
                arc.sortingOrder = body.sortingOrder + 1;
            }
            if (arc != null)
            {
                (Vector2 offset, Vector2 size) = Area(direction);
                // Undo the Lantern Spirit's own scale, so the shape matches what the blade can touch.
                Vector2 scale = transform.lossyScale;
                arc.transform.localPosition = offset / scale;
                arc.transform.localScale = size / scale;
                arc.enabled = true;
                arcHiddenAt = Time.time + Settings.swingActiveSeconds;
            }
            Swung?.Invoke(direction);
        }

        [ServerRpc]
        private void SendSwing(SwingDirection direction) => ShowOnOtherScreens(direction);

        [ObserversRpc(ExcludeOwner = true)]
        private void ShowOnOtherScreens(SwingDirection direction) => Show(direction);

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
            if (target.DistanceFrom(transform.position) > Settings.hostHitDistance || !counted.Add(target))
                return;

            if (target.TakeHit(Settings.bladeDamage, this))
                vitals.AddLight(Settings.lightPerHit);
        }
    }
}
