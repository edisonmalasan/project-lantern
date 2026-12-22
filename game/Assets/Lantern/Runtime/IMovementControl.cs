using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Takes over a Lantern Spirit's movement for a while (see LanternMovement.TakeControl).
    /// Walls and floors still block it.
    /// </summary>
    public interface IMovementControl
    {
        /// <summary>
        /// Called once per physics step instead of running, jumping, gravity and dashing.
        /// Change the velocity as you like. Return false to give control back after this step.
        /// </summary>
        bool Step(ref Vector2 velocity, in MovementInput input, float deltaTime);

        /// <summary>Something else took control away, such as a knockback. Let go cleanly.</summary>
        void Cancelled()
        {
        }
    }
}
