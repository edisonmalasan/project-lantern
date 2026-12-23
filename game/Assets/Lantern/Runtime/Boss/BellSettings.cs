using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Every number of the boss fight, in one file: Assets/Lantern/Resources/BellSettings.asset.
    /// Change it in the Inspector; no code needs to change. Distances are in units (a Lantern Spirit is
    /// 0.8 units tall), times in seconds. The Host and the Guest must have the same file.
    /// </summary>
    [CreateAssetMenu(menuName = "Lantern/Bell Settings", fileName = "BellSettings")]
    public sealed class BellSettings : ScriptableObject
    {
        [Header("Health")]
        [Tooltip("The boss's health when one player is in the fight.")]
        [Min(1)] public int soloHealth = 60;

        [Tooltip("The boss's health when two or more players are in the fight.")]
        [Min(1)] public int pairHealth = 80;

        [Tooltip("The Clapper's own health when one player is in the fight.")]
        [Min(1)] public int soloClapperHealth = 15;

        [Tooltip("The Clapper's own health when two or more players are in the fight.")]
        [Min(1)] public int pairClapperHealth = 20;

        [Tooltip("Seconds after the boss is beaten until it hangs again, ready for another fight.")]
        [Min(0)] public float defeatResetSeconds = 8f;

        [Header("Pace")]
        [Tooltip("Seconds between the start of the fight and the first attack.")]
        [Min(0)] public float firstAttackSeconds = 1.5f;

        [Tooltip("Seconds the boss waits after one attack is over before the next.")]
        [Min(0)] public float restSeconds = 1f;

        [Tooltip("The Host announces an attack this long before it starts, so it starts at the same moment on every PC. " +
                 "Make it longer than the time a message takes to reach the Guest. A Guest it reaches late " +
                 "starts the attack late, with the full warning.")]
        [Min(0)] public float announceSeconds = 0.25f;

        [Tooltip("A player still counts as dashing for this long after a dash ends, so dashing through a Sweep " +
                 "or a Toll ring does not need perfect timing. A ring or Sweep that meets a dashing player " +
                 "can no longer hurt them.")]
        [Min(0)] public float dashForgivenessSeconds = 0.1f;

        [Header("Shape and room")]
        [Tooltip("Half the width of the room inside its walls. Must match the BossArena prefab.")]
        [Min(5)] public float arenaHalfWidth = 14f;

        [Tooltip("Height of the bell's lower edge above the floor while it hangs from the rail.")]
        [Min(1)] public float hangHeight = 5f;

        [Tooltip("Width and height of the bell. Four players tall is 3.2.")]
        public Vector2 bellSize = new Vector2(2.4f, 3.2f);

        [Header("Slam")]
        [Tooltip("Seconds of warning: the bell rises, shakes and slides over its target.")]
        [Min(0)] public float slamWarningSeconds = 0.7f;

        [Tooltip("How far the bell rises during the warning.")]
        [Min(0)] public float slamRaise = 1.5f;

        [Tooltip("Seconds the fall takes.")]
        [Min(0.02f)] public float slamDropSeconds = 0.15f;

        [Tooltip("Seconds the bell stays stuck in the floor. The main chance to attack.")]
        [Min(0)] public float slamStuckSeconds = 1.2f;

        [Tooltip("Seconds the bell takes to get back up to the rail.")]
        [Min(0.02f)] public float slamRiseSeconds = 0.4f;

        [Tooltip("Height of the bell's lower edge above the floor while it is stuck.")]
        [Min(0)] public float slamStuckHeight = 0.4f;

        [Tooltip("Speed of the low wave that runs both ways after the bell lands.")]
        [Min(1)] public float waveSpeed = 11f;

        [Tooltip("Width and height of each wave. Keep it clearly lower than a small jump, which is about 1.")]
        public Vector2 waveSize = new Vector2(0.6f, 0.5f);

        [Tooltip("Health a Slam or its wave costs.")]
        [Min(0)] public int slamDamage = 1;

        [Header("Sweep")]
        [Tooltip("Seconds of warning: the bell moves to one side, tilts and drops low.")]
        [Min(0)] public float sweepWarningSeconds = 0.6f;

        [Tooltip("Speed of the bell as it swings across the room.")]
        [Min(1)] public float sweepSpeed = 20f;

        [Tooltip("Height of the bell's lower edge above the floor during the swing.")]
        [Min(0)] public float sweepHeight = 0.1f;

        [Tooltip("Seconds the bell takes to get back up to the rail afterwards.")]
        [Min(0.02f)] public float sweepRiseSeconds = 0.4f;

        [Tooltip("Sweep is this much faster once the Clapper is broken. 1.2 means 20% faster.")]
        [Min(0.1f)] public float sweepSpeedAfterClapper = 1.2f;

        [Tooltip("Health a Sweep costs.")]
        [Min(0)] public int sweepDamage = 1;

        [Header("Toll")]
        [Tooltip("Seconds of warning: the bell slides to the middle and glows from inside.")]
        [Min(0)] public float tollWarningSeconds = 0.9f;

        [Tooltip("Number of rings.")]
        [Min(1)] public int ringCount = 3;

        [Tooltip("Seconds between one ring leaving the bell and the next.")]
        [Min(0)] public float ringSpacingSeconds = 0.6f;

        [Tooltip("How fast a ring grows.")]
        [Min(1)] public float ringSpeed = 8f;

        [Tooltip("How thick a ring is.")]
        [Min(0.05f)] public float ringThickness = 0.5f;

        [Tooltip("A ring disappears when it is this far from the bell.")]
        [Min(1)] public float ringReach = 18f;

        [Tooltip("Width of the gap in each ring, in degrees.")]
        [Range(5, 180)] public float ringGapDegrees = 45f;

        [Tooltip("Each gap points in a random direction between these two, in degrees: -90 is straight down, " +
                 "-180 is left, 0 is right. X is the lowest, Y the highest.")]
        public Vector2 ringGapRange = new Vector2(-150f, -30f);

        [Tooltip("Health a Toll costs.")]
        [Min(0)] public int tollDamage = 1;

        [Header("Snare (two players only)")]
        [Tooltip("Seconds of warning: a mark over one player.")]
        [Min(0)] public float snareWarningSeconds = 1f;

        [Tooltip("Seconds a caught player is held before they take damage.")]
        [Min(0.1f)] public float snareHoldSeconds = 4f;

        [Tooltip("Health the Snare costs a player who was not freed.")]
        [Min(0)] public int snareDamage = 2;

        [Tooltip("Hits by the friend that break the Snare. Tapping the Tether on the held player frees them too.")]
        [Min(1)] public int snareHits = 3;

        [Tooltip("Seconds from one Snare until there can be another.")]
        [Min(0)] public float snareCooldownSeconds = 20f;

        [Tooltip("Seconds into the fight before the first Snare.")]
        [Min(0)] public float firstSnareSeconds = 10f;

        [Header("Clapper and weak point")]
        [Tooltip("Seconds the fight pauses when the Clapper breaks.")]
        [Min(0)] public float clapperBreakSeconds = 1f;

        [Tooltip("Seconds the weak point opens by itself after a Slam.")]
        [Min(0)] public float weakPointOpensSeconds = 1f;

        [Tooltip("Whether the weak point also opens by itself with two players standing, " +
                 "instead of only when one of them pulls it open with the Tether.")]
        public bool weakPointOpensByItselfForTwo;

        [Tooltip("The longest a player's Tether can hold the weak point open. It works once for each Slam.")]
        [Min(0.1f)] public float weakPointHeldSeconds = 2f;

        [Tooltip("Damage is multiplied by this while the weak point has opened by itself.")]
        [Min(1)] public int openDamageMultiplier = 1;

        [Tooltip("Damage is multiplied by this while a friend holds the weak point open. " +
                 "The friend holding it does not get the bonus.")]
        [Min(1)] public int heldDamageMultiplier = 2;

        [Tooltip("The Host still accepts a hit this long after the weak point shuts, " +
                 "because a Guest's hit arrives a little late.")]
        [Min(0)] public float hostGraceSeconds = 0.25f;

        [Header("Camera shake")]
        [Tooltip("How far the camera shakes, in units, when a Slam lands. 0 turns this one off.")]
        [Range(0, 1)] public float slamShake = 0.25f;

        [Tooltip("Seconds that shake takes to die away.")]
        [Range(0, 1)] public float slamShakeSeconds = 0.3f;

        [Tooltip("The same when the Clapper breaks.")]
        [Range(0, 1)] public float clapperShake = 0.3f;

        [Tooltip("Seconds that shake takes to die away.")]
        [Range(0, 1)] public float clapperShakeSeconds = 0.4f;

        [Tooltip("The same for the blow that beats the boss.")]
        [Range(0, 1)] public float finalShake = 0.4f;

        [Tooltip("Seconds that shake takes to die away.")]
        [Range(0, 1)] public float finalShakeSeconds = 0.6f;

        private static BellSettings loaded;

        /// <summary>Tests put their own copy here to shorten a fight, and take it out again.</summary>
        internal static BellSettings Override { get; set; }

        /// <summary>The one data file the game uses.</summary>
        public static BellSettings Current => Override != null ? Override
            : loaded != null ? loaded : loaded = Resources.Load<BellSettings>("BellSettings");

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun() => loaded = Override = null;
    }
}
