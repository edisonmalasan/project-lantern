using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// A snared player's movement, on their own PC (ADR 0001): bound where they are, and dropping to the floor
    /// if they were in the air. A friend's pull takes over from it.
    /// </summary>
    public sealed class SnareHold : IMovementControl
    {
        public LanternMovement Movement { get; set; }

        public bool Step(ref Vector2 velocity, in MovementInput input, float deltaTime)
        {
            MovementSettings settings = Movement.Settings;
            float gravity = settings.RiseGravity * settings.fallGravityMultiplier;
            float fall = Mathf.Min(velocity.y, 0f) - gravity * deltaTime;
            velocity = new Vector2(0f, Mathf.Max(fall, -settings.maxFallSpeed));
            return true;
        }
    }
}
