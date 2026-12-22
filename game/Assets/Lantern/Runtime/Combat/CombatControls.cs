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

        private bool healWasHeld;
        private Vector2 knock;
        private int knockStepsLeft;
        private bool knockStarting;

        private void Awake()
        {
            movement = GetComponent<LanternMovement>();
            vitals = GetComponent<LanternVitals>();
            blade = GetComponent<LanternBlade>();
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
        }

        /// <summary>One physics step's input, before movement uses it.</summary>
        private void OnInput(ref MovementInput input)
        {
            // One press gives one heal; letting go early stops it.
            if (input.HealHeld != healWasHeld)
                vitals.SetHealing(input.HealHeld);
            healWasHeld = input.HealHeld;

            if (input.AttackPressed)
            {
                blade.Swing(LanternBlade.DirectionFor(
                    new Vector2(input.Move, input.Vertical), movement.Facing > 0f, movement.IsGrounded));
            }

            if (vitals.ShouldStandStill || vitals.IsFallen)
            {
                input.Move = 0f;
                input.JumpHeld = input.JumpPressed = input.DashPressed = false;
            }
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
