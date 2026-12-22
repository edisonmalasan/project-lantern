using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Runs, jumps and dashes a Lantern Spirit. It only runs on the owning player's PC (ADR 0001),
    /// in fixed physics steps, so the result does not depend on frame rate.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class LanternMovement : MonoBehaviour
    {
        [SerializeField] private MovementSettings settings;

        public MovementSettings Settings => settings;
        public ILanternInput InputSource { get; set; }
        public Vector2 Velocity { get; private set; }
        public Vector2 Position => GetComponent<Rigidbody2D>().position;
        public bool IsGrounded { get; private set; }
        public bool IsDashing { get; private set; }

        /// <summary>Adds a one-off push, such as knockback. It also ends a dash.</summary>
        public void AddVelocity(Vector2 change)
        {
        }

        /// <summary>Hands movement to other code until it returns false or is released.</summary>
        public void TakeControl(IMovementControl control)
        {
        }

        /// <summary>Gives control back, if this is still the code in control.</summary>
        public void ReleaseControl(IMovementControl control)
        {
        }

        /// <summary>Moves instantly to a new place and stops.</summary>
        public void Teleport(Vector2 position)
        {
        }
    }
}
