using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Connects this player's controls and movement to combat: attack and heal buttons, standing still while
    /// healing or fallen, the bounce of a down hit and the knockback of being hit.
    /// It is added to the owning player's own Lantern Spirit only.
    /// </summary>
    [RequireComponent(typeof(LanternMovement), typeof(LanternVitals), typeof(LanternBlade))]
    public sealed class CombatControls : MonoBehaviour, IMovementControl
    {
        private LanternMovement movement;
        private LanternVitals vitals;
        private LanternBlade blade;
        private LanternTether tether;

        private bool healWasHeld;
        // A press made a little too early, kept until the blade is ready again or this time has passed.
        private SwingDirection? waitingSwing;
        private float waitingUntil;
        private Vector2 knock;
        private int knockStepsLeft;
        private bool knockStarting;

        private void Awake()
        {
            movement = GetComponent<LanternMovement>();
            vitals = GetComponent<LanternVitals>();
            blade = GetComponent<LanternBlade>();
            tether = GetComponent<LanternTether>();
        }

        private void OnEnable()
        {
            movement.InputRead += OnInput;
            blade.Bounced += movement.Bounce;
            vitals.KnockedBack += KnockBack;
        }

        private void OnDisable()
        {
            movement.InputRead -= OnInput;
            blade.Bounced -= movement.Bounce;
            vitals.KnockedBack -= KnockBack;
            movement.ReleaseControl(this);
            waitingSwing = null;
        }

        /// <summary>One physics step's input, before movement uses it.</summary>
        private void OnInput(ref MovementInput input)
        {
            // A press still waiting as the pause menu opens must not act behind it, nor once it is closed.
            if (PauseMenu.IsCovering)
            {
                waitingSwing = null;
                movement.ForgetPresses();
                input = default;
            }

            // One press gives one heal; letting go early stops it. Healing means almost standing still, so a
            // friend's pull holds the button back: a Heal still held afterwards starts again from zero.
            bool heal = input.HealHeld && !(tether != null && tether.IsPulled);
            if (heal != healWasHeld)
                vitals.SetHealing(heal);
            healWasHeld = heal;

            if (input.AttackPressed)
                Attack(LanternBlade.DirectionFor(
                    new Vector2(input.Move, input.Vertical), movement.Facing > 0f, movement.IsGrounded));
            else if (waitingSwing.HasValue)
                SwingLate(waitingSwing.Value);

            if (vitals.ShouldStandStill || vitals.IsFallen)
            {
                waitingSwing = null;
                movement.ForgetPresses();
                input.Move = 0f;
                input.JumpHeld = input.JumpPressed = input.DashPressed = false;
            }
        }

        /// <summary>
        /// Swings if the blade is ready. A press just before that is kept for a moment. One made while the
        /// picture is held by a hit is kept for as long as it takes: the wait between swings covers the whole pause.
        /// </summary>
        private void Attack(SwingDirection direction)
        {
            if (blade.Swing(direction))
                waitingSwing = null;
            else
            {
                bool paused = TryGetComponent(out HitFeedback feedback) && feedback.IsPaused;
                float until = paused ? float.PositiveInfinity : Time.time + CombatSettings.Current.swingBufferSeconds;
                // The newest press chooses the direction, but never shortens the wait of an earlier one.
                waitingUntil = waitingSwing.HasValue ? Mathf.Max(waitingUntil, until) : until;
                waitingSwing = direction;
            }
        }

        private void SwingLate(SwingDirection direction)
        {
            // Landed since the press: there is no down swing on the ground.
            if (direction == SwingDirection.Down && movement.IsGrounded)
                direction = movement.Facing > 0f ? SwingDirection.Right : SwingDirection.Left;
            if (Time.time > waitingUntil || blade.Swing(direction))
                waitingSwing = null;
        }

        /// <summary>Takes over movement for a moment, so that neither steering nor air slowing cancels the push.</summary>
        private void KnockBack(Vector2 push)
        {
            knock = push;
            knockStarting = true;
            knockStepsLeft = Mathf.Max(1, Mathf.RoundToInt(CombatSettings.Current.knockbackSeconds / Time.fixedDeltaTime));
            movement.TakeControl(this);
        }

        bool IMovementControl.Step(ref Vector2 velocity, in MovementInput input, float deltaTime)
        {
            float up = knockStarting
                ? knock.y
                : Mathf.Max(velocity.y - movement.Settings.RiseGravity * deltaTime, -movement.Settings.maxFallSpeed);
            velocity = new Vector2(knock.x, up);
            knockStarting = false;
            return --knockStepsLeft > 0;
        }
    }
}
