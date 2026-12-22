using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Every combat number, in one file: Assets/Lantern/Resources/CombatSettings.asset.
    /// Change it in the Inspector; no code needs to change. Distances are in units (a Lantern Spirit is 1 tall).
    /// </summary>
    [CreateAssetMenu(menuName = "Lantern/Combat Settings", fileName = "CombatSettings")]
    public sealed class CombatSettings : ScriptableObject
    {
        [Header("Health")]
        [Tooltip("Health a Lantern Spirit starts with and can never exceed.")]
        [Min(1)] public int maxHealth = 5;

        [Tooltip("Seconds after being hit in which nothing can hurt the player.")]
        [Min(0)] public float protectedSeconds = 1f;

        [Tooltip("The Host forgives this much when a message arrives a little early because of the connection: in the protected time after a hit, and between one heal and the next.")]
        [Min(0)] public float hostGraceSeconds = 0.1f;

        [Tooltip("Sideways speed of the knockback when hit.")]
        [Min(0)] public float knockbackSpeed = 8f;

        [Tooltip("Upward speed of the knockback when hit.")]
        [Min(0)] public float knockbackUpSpeed = 8f;

        [Tooltip("Seconds a knockback lasts, during which the player cannot steer.")]
        [Min(0)] public float knockbackSeconds = 0.18f;

        [Header("Light and healing")]
        [Tooltip("Most Light a Lantern Spirit can hold.")]
        [Min(0)] public int maxLight = 9;

        [Tooltip("Light gained for each hit.")]
        [Min(0)] public int lightPerHit = 1;

        [Tooltip("Light one heal costs. It is only spent when the heal finishes.")]
        [Min(0)] public int healCost = 3;

        [Tooltip("Seconds a heal takes, while standing almost still.")]
        [Min(0)] public float healSeconds = 0.8f;

        [Tooltip("Health one heal restores.")]
        [Min(1)] public int healAmount = 1;

        [Header("Blade")]
        [Tooltip("Damage of one hit with the blade.")]
        [Min(0)] public int bladeDamage = 1;

        [Tooltip("How many swings a player can make each second.")]
        [Min(0.1f)] public float swingsPerSecond = 3f;

        [Tooltip("Seconds a swing can touch things.")]
        [Min(0)] public float swingActiveSeconds = 0.1f;

        [Tooltip("How far a swing reaches, measured from the middle of the Lantern Spirit.")]
        [Min(0)] public float bladeReach = 1.6f;

        [Tooltip("How wide a swing is, across the direction it points.")]
        [Min(0)] public float bladeWidth = 1f;

        [Tooltip("Upward speed given by hitting something with a down swing.")]
        [Min(0)] public float downHitBounceSpeed = 13f;

        [Tooltip("The Host refuses a hit on something further than this from the attacker. Keep it generous: the Host sees a Guest slightly late.")]
        [Min(0)] public float hostHitDistance = 4f;

        [Header("Hit feedback")]
        [Tooltip("Seconds something flashes white when hit.")]
        [Min(0)] public float flashSeconds = 0.1f;

        [Tooltip("A hit on the same thing sooner than this after a bright flash shows a softer one. A third of a second keeps bright flashes to three a second.")]
        [Min(0)] public float brightFlashGapSeconds = 0.333f;

        [Tooltip("How white the softer flash is: 0 is invisible, 1 is as bright as the full flash.")]
        [Range(0, 1)] public float softFlashStrength = 0.35f;

        [Tooltip("Seconds the pictures of the attacker and the thing hit hold still, on the attacker's screen only. Nothing else pauses.")]
        [Min(0)] public float hitPauseSeconds = 0.05f;

        [Tooltip("Length of the generated hit sound, in seconds.")]
        [Min(0.01f)] public float hitSoundSeconds = 0.09f;

        [Tooltip("Pitch of the generated hit sound, in hertz. It drops while the sound plays.")]
        [Min(20)] public float hitSoundPitch = 320f;

        [Tooltip("Loudness of the hit sound, from 0 to 1.")]
        [Range(0, 1)] public float hitSoundVolume = 0.5f;

        [Header("Training dummy")]
        [Tooltip("Health of the training dummy.")]
        [Min(1)] public int dummyHealth = 10;

        [Tooltip("The dummy refills its health after this many seconds without being hit.")]
        [Min(0)] public float dummyResetSeconds = 3f;

        [Tooltip("Health the dummy's attack costs.")]
        [Min(0)] public int dummyAttackDamage = 1;

        [Tooltip("Seconds of warning before the dummy's attack hurts.")]
        [Min(0)] public float dummyWarningSeconds = 1f;

        [Tooltip("Seconds the dummy's attack can hurt.")]
        [Min(0)] public float dummyStrikeSeconds = 0.25f;

        [Tooltip("Seconds the dummy waits between attacks.")]
        [Min(0)] public float dummyRestSeconds = 2.5f;

        [Tooltip("Width and height of the area the dummy's attack covers, centred on the dummy.")]
        public Vector2 dummyStrikeSize = new Vector2(5f, 1.2f);

        [Tooltip("A player with no health left gets full health back after this many seconds. Only until Ghosts exist.")]
        [Min(0)] public float dummyRecoverSeconds = 3f;

        [Tooltip("Where the Host puts a training dummy in the game room.")]
        public Vector2 roomDummyPosition = new Vector2(-11f, -0.5f);

        [Tooltip("Whether the dummy in the game room attacks now and then, so that being hit can be tried.")]
        public bool roomDummyAttacks = true;

        private static CombatSettings current;

        /// <summary>The one data file the game uses.</summary>
        public static CombatSettings Current =>
            current != null ? current : current = Resources.Load<CombatSettings>("CombatSettings");

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun() => current = null;
    }
}
