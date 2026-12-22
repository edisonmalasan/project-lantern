using System;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// A pulled friend's movement, on their own PC: straight up until level with a point just above the player
    /// who tapped, then across. A straight line would catch under the edge of the ledge they stand on. One push
    /// could not do it: climbing 6 units needs more speed than anyone may have.
    /// </summary>
    public sealed class FriendPull : IMovementControl
    {
        private const float Level = 0.02f;

        private readonly LanternMovement movement;
        private readonly TetherSettings settings;
        // Both are taken once, as the pull starts.
        private readonly Vector2 holder, aim;
        private readonly Action<bool> over;
        private int stepsLeft;

        /// <param name="over">Called when the pull ends: true if it ran its course, false if cancelled.</param>
        public FriendPull(LanternMovement movement, TetherSettings settings, Vector2 holder, Action<bool> over)
        {
            this.movement = movement;
            this.settings = settings;
            this.holder = holder;
            this.over = over;
            aim = holder + Vector2.up * settings.pullAimHeight;
            stepsLeft = Mathf.RoundToInt(settings.pullTime / Time.fixedDeltaTime);
        }

        public bool Step(ref Vector2 velocity, in MovementInput input, float deltaTime)
        {
            Vector2 position = movement.Position;
            bool level = position.y >= aim.y - Level;
            // Near is only near once level: below the ledge's edge would be a fall back down.
            if (stepsLeft <= 0 || (level && Vector2.Distance(position, holder) <= settings.pullStop))
            {
                over(true);
                return false;
            }

            stepsLeft--;
            movement.Face(holder.x - position.x);
            velocity = level
                ? Vector2.ClampMagnitude((aim - position) / deltaTime, settings.pullSpeed)
                : new Vector2(0f, Mathf.Min(settings.pullSpeed, (aim.y - position.y) / deltaTime));
            return true;
        }

        public void Cancelled() => over(false);
    }
}
