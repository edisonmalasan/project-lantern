using System;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Runs, jumps and dashes a Lantern Spirit. It only runs on the owning player's PC (ADR 0001),
    /// in fixed physics steps, so the result does not depend on frame rate.
    /// It moves a kinematic body itself and stops at colliders on the Ground layer.
    ///
    /// Other code changes movement in two ways, both on the owning player's PC only:
    /// AddVelocity for a one-off push, TakeControl to drive it for a while.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class LanternMovement : MonoBehaviour
    {
        private const string SolidLayer = "Ground";
        // Casts use a box this much smaller on each side, so touching a floor does not snag running along it.
        private const float Skin = 0.02f;
        private const float GroundProbe = 0.05f;
        private const long Never = long.MinValue / 2;

        [SerializeField] private MovementSettings settings;

        private readonly RaycastHit2D[] hits = new RaycastHit2D[32];
        private Rigidbody2D body;
        private BoxCollider2D box;
        private ContactFilter2D solid;

        /// <summary>TRIAL (#26): what is solid for this player.</summary>
        public LayerMask SolidMask { get => solid.layerMask; set => solid.SetLayerMask(value); }
        /// <summary>TRIAL (#26): walks up slopes and over single steps.</summary>
        public bool WalksSlopes { get; set; }
        private const float StepUp = 1.02f;

        private IMovementControl control;
        private Vector2 velocity, pushed;
        private float facing = 1f;
        // Time is counted in whole physics steps, so grace windows are exact.
        private long step, jumpPressedAt, groundedAt, dashPressedAt, dashStartedAt;
        private int dashStepsLeft;
        private bool risingFromJump, airDashUsed;
        // While rising from a jump, a dash waits until this height, so that it does not flatten the jump at once.
        private float dashFromHeight = float.NegativeInfinity;

        /// <summary>Sees each step's input before movement uses it, and may hold parts of it back.</summary>
        public delegate void InputHandler(ref MovementInput input);

        public event InputHandler InputRead;

        /// <summary>Sees what is left after every InputRead handler has held back what it will.</summary>
        public event InputHandler InputFiltered;

        public MovementSettings Settings => settings;
        public ILanternInput InputSource { get; set; }
        /// <summary>-1 when facing left, 1 when facing right.</summary>
        public float Facing => facing;
        public Vector2 Velocity => velocity;
        /// <summary>Where the Lantern Spirit is in physics. The drawn shape trails it by under one step.</summary>
        public Vector2 Position => Body.position;
        public bool IsGrounded { get; private set; }
        public bool IsDashing => dashStepsLeft > 0;

        private Rigidbody2D Body => body != null ? body : body = GetComponent<Rigidbody2D>();

        /// <summary>Adds a one-off push, such as knockback. It also ends a dash.</summary>
        public void AddVelocity(Vector2 change) => pushed += change;

        /// <summary>Sends the Lantern Spirit upwards at this speed, however fast it was falling.</summary>
        public void Bounce(float upSpeed)
        {
            keptSpeedDrag = 0f;
            Pushed?.Invoke();
            velocity = new Vector2(Mathf.Clamp(velocity.x, -settings.runSpeed, settings.runSpeed), upSpeed);
            pushed.y = 0f;
            dashStepsLeft = 0;
            LeaveGround();
        }

        /// <summary>
        /// Hands movement to other code until it returns false or is released. Code that was in control
        /// is told through Cancelled.
        /// </summary>
        public void TakeControl(IMovementControl newControl)
        {
            IMovementControl previous = control;
            control = newControl;
            dashStepsLeft = 0;
            risingFromJump = false;
            if (previous != newControl)
                previous?.Cancelled();
        }

        /// <summary>Gives control back, if this is still the code in control.</summary>
        public void ReleaseControl(IMovementControl oldControl)
        {
            if (control == oldControl)
                control = null;
        }

        /// <summary>Moves instantly to a new place and stops.</summary>
        public void Teleport(Vector2 position)
        {
            Body.position = position;
            transform.position = new Vector3(position.x, position.y, transform.position.z);
            ResetMotion();
            Teleported?.Invoke();
        }

        /// <summary>Raised after an instant move, so that a friend's Tether can let go.</summary>
        public event Action Teleported;

        // Speed kept from a swing: while above zero, it replaces normal air slowing.
        private float keptSpeedDrag;

        /// <summary>Raised when a push or a bounce is applied, so that a Tether can let go.</summary>
        public event Action Pushed;

        /// <summary>True while other code is driving.</summary>
        public bool IsControlled => control != null;

        /// <summary>Where the Lantern Spirit last stood on something solid.</summary>
        public Vector2 LastGroundedPosition { get; private set; }

        /// <summary>Turns to face left (below zero) or right (above zero).</summary>
        public void Face(float direction)
        {
            if (direction != 0f)
                facing = Mathf.Sign(direction);
        }

        /// <summary>Allows one more dash before landing.</summary>
        public void RefreshAirDash() => airDashUsed = false;

        /// <summary>Drops a jump or dash pressed a moment too early, for code that makes the player stand still.</summary>
        public void ForgetPresses() => jumpPressedAt = dashPressedAt = Never;

        /// <summary>
        /// For a swing that lets go in the air: the speed carries on, losing only airDrag each second,
        /// instead of the normal quick air slowing. Holding the other way still turns as quickly as usual.
        /// It lasts until landing, a wall, a dash or a push. upSpeed adds a jump on the way out.
        /// speedCap limits the speed carried out; falling afterwards is ordinary falling.
        /// </summary>
        public void KeepMomentum(float airDrag, float speedCap, float upSpeed = 0f)
        {
            if (upSpeed > 0f)
            {
                velocity.y = Mathf.Max(velocity.y, 0f) + upSpeed;
                risingFromJump = false;
            }
            velocity = Vector2.ClampMagnitude(velocity, speedCap);
            keptSpeedDrag = airDrag;
            Face(velocity.x);
        }

        /// <summary>Where a move of this size would end, stopping at anything solid as movement does.</summary>
        public Vector2 Reachable(Vector2 change)
        {
            Vector2 position = Body.position;
            if (change.x != 0f)
            {
                var direction = new Vector2(Mathf.Sign(change.x), 0f);
                position += direction * Clearance(position, direction, Mathf.Abs(change.x));
            }
            if (change.y != 0f)
            {
                var direction = new Vector2(0f, Mathf.Sign(change.y));
                position += direction * Clearance(position, direction, Mathf.Abs(change.y));
            }
            return position;
        }

        private void Awake()
        {
            box = GetComponent<BoxCollider2D>();
            solid = new ContactFilter2D { useTriggers = false };
            solid.SetLayerMask(LayerMask.GetMask(SolidLayer));
        }

        private void OnEnable() => ResetMotion();

        private void ResetMotion()
        {
            velocity = pushed = Vector2.zero;
            IMovementControl previous = control;
            control = null;
            previous?.Cancelled();
            dashStepsLeft = 0;
            jumpPressedAt = groundedAt = dashPressedAt = dashStartedAt = Never;
            risingFromJump = airDashUsed = false;
            IsGrounded = false;
            keptSpeedDrag = 0f;
            dashFromHeight = float.NegativeInfinity;
        }

        private void FixedUpdate()
        {
            float deltaTime = Time.fixedDeltaTime;
            MovementInput input = InputSource?.Read() ?? default;
            InputRead?.Invoke(ref input);
            InputFiltered?.Invoke(ref input);
            step++;
            if (input.JumpPressed)
                jumpPressedAt = step;
            if (input.DashPressed)
                dashPressedAt = step;

            Vector2 position = Body.position;
            IsGrounded = velocity.y <= 0f && Clearance(position, Vector2.down, GroundProbe) < GroundProbe;
            if (IsGrounded)
            {
                groundedAt = step;
                LastGroundedPosition = position;
                airDashUsed = false;
                risingFromJump = false;
            }

            ApplyPush();

            float verticalMove;
            if (control != null)
            {
                keptSpeedDrag = 0f;
                // A dash must not burst out once a knockback, a pull or a Snare is over.
                dashPressedAt = Never;
                dashFromHeight = float.NegativeInfinity;
                IMovementControl current = control;
                if (!current.Step(ref velocity, input, deltaTime))
                    ReleaseControl(current);
                verticalMove = velocity.y * deltaTime;
            }
            else
            {
                float direction = Mathf.Abs(input.Move) > settings.stickThreshold ? Mathf.Sign(input.Move) : 0f;
                if (direction != 0f && !IsDashing)
                    facing = direction;

                if (step - dashPressedAt <= Steps(settings.dashBufferTime))
                {
                    // A jump would cancel the dash and waste its cooldown, and a dash would flatten a jump that has
                    // only just begun. So the jump goes first, and the press is kept meanwhile.
                    if (JumpIsDue || (velocity.y > 0f && position.y < dashFromHeight))
                        dashPressedAt++;
                    else
                        TryDash();
                }
                TryJump(input.JumpHeld);

                if (IsDashing)
                {
                    velocity = new Vector2(facing * settings.dashSpeed, 0f);
                    verticalMove = 0f;
                }
                else
                {
                    Run(direction, deltaTime);
                    verticalMove = Fall(input.JumpHeld, deltaTime);
                }
            }

            Move(position, new Vector2(velocity.x * deltaTime, verticalMove));

            if (IsDashing && --dashStepsLeft == 0)
                velocity.x = facing * Mathf.Min(settings.runSpeed, settings.dashSpeed);
        }

        private void ApplyPush()
        {
            if (pushed == Vector2.zero)
                return;

            keptSpeedDrag = 0f;
            Pushed?.Invoke();
            velocity += pushed;
            dashStepsLeft = 0;
            if (pushed.y > 0f)
                LeaveGround();
            pushed = Vector2.zero;
        }

        /// <summary>No jumping from here, and releasing jump must not cut the upward speed short.</summary>
        private void LeaveGround()
        {
            IsGrounded = false;
            groundedAt = Never;
            risingFromJump = false;
            dashFromHeight = float.NegativeInfinity;
        }

        private void TryDash()
        {
            bool cooledDown = step - dashStartedAt >= Steps(settings.dashCooldown);
            if (IsDashing || !cooledDown || (!IsGrounded && airDashUsed))
                return;

            dashPressedAt = Never;
            dashStartedAt = step;
            dashStepsLeft = Mathf.Max(1, Steps(settings.dashTime));
            airDashUsed = !IsGrounded;
            risingFromJump = false;
            keptSpeedDrag = 0f;
        }

        /// <summary>Jump was pressed, and the ground is or was just now underfoot.</summary>
        private bool JumpIsDue =>
            step - jumpPressedAt <= Steps(settings.jumpBufferTime) && step - groundedAt <= Steps(settings.coyoteTime);

        private void TryJump(bool jumpHeld)
        {
            if (JumpIsDue)
            {
                velocity.y = settings.JumpSpeed;
                jumpPressedAt = groundedAt = Never;
                dashStepsLeft = 0;
                IsGrounded = false;
                risingFromJump = true;
                dashFromHeight = Body.position.y + settings.dashLiftHeight;
            }

            // Letting go early makes a low jump. A buffered tap is already released when it fires.
            if (risingFromJump && !jumpHeld && velocity.y > 0f)
            {
                velocity.y *= settings.jumpReleaseMultiplier;
                risingFromJump = false;
            }
        }

        /// <summary>Slows speed kept from a swing. False when normal running should apply instead.</summary>
        private bool SlowKeptSpeed(float direction, float deltaTime)
        {
            if (keptSpeedDrag <= 0f)
                return false;
            if (IsGrounded || velocity.x == 0f)
            {
                keptSpeedDrag = 0f;
                return false;
            }

            bool against = direction * velocity.x < 0f;
            bool speedingUp = direction != 0f && Mathf.Abs(velocity.x) <= settings.runSpeed;
            if (against || speedingUp)
                return false;

            velocity.x = Mathf.MoveTowards(velocity.x, direction * settings.runSpeed, keptSpeedDrag * deltaTime);
            return true;
        }

        private void Run(float direction, float deltaTime)
        {
            if (SlowKeptSpeed(direction, deltaTime))
                return;

            bool turningOrStopping = direction == 0f || direction * velocity.x < 0f;
            float speedingUp = IsGrounded ? settings.groundAcceleration : settings.airAcceleration;
            float slowing = IsGrounded ? settings.groundDeceleration : settings.airDeceleration;
            float rate = direction == 0f ? slowing : turningOrStopping ? Mathf.Max(speedingUp, slowing) : speedingUp;
            velocity.x = Mathf.MoveTowards(velocity.x, direction * settings.runSpeed, rate * deltaTime);
        }

        /// <summary>Applies gravity and returns how far to move vertically this step.</summary>
        private float Fall(bool jumpHeld, float deltaTime)
        {
            float before = velocity.y;
            float gravity = settings.RiseGravity * (before > 0f ? 1f : settings.fallGravityMultiplier);
            velocity.y = Mathf.Max(before - gravity * deltaTime, -settings.maxFallSpeed);
            // The average of the two speeds makes a full jump reach exactly the chosen height.
            return (before + velocity.y) * 0.5f * deltaTime;
        }

        private void Move(Vector2 position, Vector2 change)
        {
            if (change.x != 0f)
            {
                var direction = new Vector2(Mathf.Sign(change.x), 0f);
                float wanted = Mathf.Abs(change.x);
                float free = Clearance(position, direction, wanted);
                position += direction * free;
                bool walking = WalksSlopes && IsGrounded && control == null && change.y <= 0f;
                if (free < wanted && walking)
                {
                    // First as little as a slope needs, then a whole step.
                    foreach (float rise in new[] { wanted + 0.05f, StepUp })
                    {
                        float up = Clearance(position, Vector2.up, rise);
                        Vector2 raised = position + Vector2.up * up;
                        float further = Clearance(raised, direction, wanted - free);
                        if (further <= 0.001f)
                            continue;
                        raised += direction * further;
                        position = raised + Vector2.down * Clearance(raised, Vector2.down, up);
                        free += further;
                        break;
                    }
                }
                else if (walking)
                {
                    // Down a slope without leaving it. On flat ground there is nothing to find.
                    float down = Clearance(position, Vector2.down, wanted + 0.05f);
                    if (down < wanted + 0.05f)
                        position += Vector2.down * down;
                }
                if (free < wanted - (WalksSlopes ? 0.001f : 0f))
                    velocity.x = 0f;
            }

            if (change.y != 0f)
            {
                var direction = new Vector2(0f, Mathf.Sign(change.y));
                float wanted = Mathf.Abs(change.y);
                float free = Clearance(position, direction, wanted);
                position += direction * free;
                if (free < wanted)
                {
                    velocity.y = 0f;
                    risingFromJump = false;
                }
            }

            Body.MovePosition(position);
        }

        /// <summary>How far the box can travel that way before touching something solid, up to the distance.</summary>
        private float Clearance(Vector2 position, Vector2 direction, float distance)
        {
            Vector2 size = Vector2.Scale(box.size, transform.lossyScale);
            int count = Physics2D.BoxCast(position, size - Vector2.one * (2f * Skin), 0f, direction, solid,
                hits, distance + Skin);

            for (int i = 0; i < count; i++)
                if (Vector2.Dot(hits[i].normal, direction) < -0.5f)
                    distance = Mathf.Min(distance, Mathf.Max(0f, hits[i].distance - Skin));
            return distance;
        }

        private static int Steps(float seconds) => Mathf.RoundToInt(seconds / Time.fixedDeltaTime);
    }
}
