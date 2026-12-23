using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Every number you can tune for moving a Lantern Spirit. Distances are in world units
    /// (the Lantern Spirit is 0.8 units wide), times in seconds. Edit the Movement asset, not this file.
    /// </summary>
    [CreateAssetMenu(menuName = "Lantern/Movement Settings", fileName = "Movement")]
    public sealed class MovementSettings : ScriptableObject
    {
        [Header("Running")]
        [Tooltip("Top running speed, in units per second.")]
        [Min(0f)] public float runSpeed = 9f;
        [Tooltip("How quickly you speed up on the ground. Higher feels snappier. Speed gained per second.")]
        [Min(0f)] public float groundAcceleration = 90f;
        [Tooltip("How quickly you stop on the ground when you let go. Higher means less sliding.")]
        [Min(0f)] public float groundDeceleration = 110f;
        [Tooltip("How quickly you can speed up or turn while in the air. Higher means more air control.")]
        [Min(0f)] public float airAcceleration = 65f;
        [Tooltip("How quickly you slow down in the air when you let go.")]
        [Min(0f)] public float airDeceleration = 65f;

        [Header("Jumping and falling")]
        [Tooltip("How high a jump goes when the jump button is held all the way up.")]
        [Min(0.1f)] public float jumpHeight = 3.5f;
        [Tooltip("Seconds from leaving the ground to the top of a full jump. Smaller feels faster and heavier.")]
        [Min(0.05f)] public float timeToApex = 0.36f;
        [Tooltip("When you let go of jump while still rising, upward speed is multiplied by this. " +
                 "Smaller makes short taps lower. 1 turns short jumps off.")]
        [Range(0f, 1f)] public float jumpReleaseMultiplier = 0.45f;
        [Tooltip("How much stronger gravity is while falling than while rising. 1 means the same.")]
        [Min(1f)] public float fallGravityMultiplier = 1.7f;
        [Tooltip("The fastest you can ever fall, in units per second.")]
        [Min(1f)] public float maxFallSpeed = 20f;
        [Tooltip("Coyote time: how long after walking off a ledge you can still jump.")]
        [Min(0f)] public float coyoteTime = 0.1f;
        [Tooltip("Jump buffering: a jump pressed this long before landing still happens when you land.")]
        [Min(0f)] public float jumpBufferTime = 0.12f;

        [Header("Dashing")]
        [Tooltip("Speed during a dash, in units per second.")]
        [Min(0f)] public float dashSpeed = 22f;
        [Tooltip("How long a dash lasts. Dash distance is roughly speed times this. Gravity is off meanwhile.")]
        [Min(0.02f)] public float dashTime = 0.16f;
        [Tooltip("Shortest time from the start of one dash to the start of the next. " +
                 "You also get only one dash in the air until you land again.")]
        [Min(0f)] public float dashCooldown = 0.35f;
        [Tooltip("Dash buffering: a dash pressed this long before you can dash again, or before you land, " +
                 "still happens as soon as you can. 0 turns it off.")]
        [Min(0f)] public float dashBufferTime = 0.12f;
        [Tooltip("A dash pressed together with a jump, or just after it, waits until the jump has lifted you this high. " +
                 "Keep it above a Slam's wave, which is 0.5 high.")]
        [Min(0f)] public float dashLiftHeight = 0.6f;

        [Header("Controls")]
        [Tooltip("How far a controller stick must be pushed sideways before you run. Running is always full speed.")]
        [Range(0.05f, 0.95f)] public float stickThreshold = 0.25f;

        [Header("Camera")]
        [Tooltip("How much of the room you see: half the screen height, in units.")]
        [Min(1f)] public float cameraSize = 7f;
        [Tooltip("How fast the camera catches up with you. Higher is tighter, lower is floatier.")]
        [Min(0.1f)] public float cameraSharpness = 10f;
        [Tooltip("How far above your Lantern Spirit the camera aims.")]
        public float cameraHeightOffset = 1f;
        [Tooltip("If your Lantern Spirit moves further than this between two frames, it was moved instantly " +
                 "and the camera cuts straight to it instead of sliding.")]
        [Min(1f)] public float cameraCutDistance = 5f;

        [Header("Other players")]
        [Tooltip("How many network ticks (30 per second) other players are shown in the past. " +
                 "Higher is smoother on a bad connection but shows them later.")]
        [Range(1, 10)] public int remoteSmoothingTicks = 2;

        /// <summary>Gravity while rising, worked out from the jump height and time to apex.</summary>
        public float RiseGravity => 2f * jumpHeight / (timeToApex * timeToApex);

        /// <summary>The upward speed a jump starts with.</summary>
        public float JumpSpeed => RiseGravity * timeToApex;
    }
}
