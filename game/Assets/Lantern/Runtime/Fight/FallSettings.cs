using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Every number about falling and getting up, in one file: Assets/Lantern/Resources/FallSettings.asset.
    /// Change it in the Inspector; no code needs to change. Distances are in units (a Lantern Spirit is 1 tall).
    /// </summary>
    [CreateAssetMenu(menuName = "Lantern/Fall Settings", fileName = "FallSettings")]
    public sealed class FallSettings : ScriptableObject
    {
        [Header("Ghost movement")]
        [Tooltip("Fastest a Ghost floats, in any direction. A living player runs much faster.")]
        [Min(0)] public float ghostSpeed = 3.5f;

        [Tooltip("How quickly a Ghost reaches its speed, and stops.")]
        [Min(0)] public float ghostAcceleration = 20f;

        [Tooltip("A Ghost stays inside the outer edges of everything solid. In a room with no tall walls, it may still float this far above the lowest floor.")]
        [Min(1)] public float minimumRoomHeight = 8f;

        [Header("Ghost shove")]
        [Tooltip("Seconds between one shove and the next.")]
        [Min(0)] public float shoveCooldownSeconds = 6f;

        [Tooltip("How far a shove reaches, measured from the middle of the Ghost.")]
        [Min(0)] public float shoveRadius = 2.5f;

        [Tooltip("Seconds the ring of a shove is shown.")]
        [Min(0.01f)] public float shoveShowSeconds = 0.25f;

        [Header("Revive")]
        [Tooltip("A living friend this close to a Ghost revives it.")]
        [Min(0)] public float reviveDistance = 1.5f;

        [Tooltip("Seconds the friend has to stay close. Being hit starts it again.")]
        [Min(0.01f)] public float reviveSeconds = 2.5f;

        [Tooltip("Health after being revived.")]
        [Min(1)] public int reviveHealth = 2;

        [Tooltip("Seconds after being revived in which nothing can hurt the player.")]
        [Min(0)] public float safeSecondsAfterRevive = 2f;

        [Header("Everyone down")]
        [Tooltip("Seconds the screen takes to go black.")]
        [Range(0, 2)] public float fadeOutSeconds = 0.8f;

        [Tooltip("Seconds it stays black before everyone is put back, so the jump is never seen. Fade and this together are how long the fallen wait: keep that well under 3.")]
        [Range(0, 0.5f)] public float blackSeconds = 0.15f;

        [Tooltip("Seconds the screen takes to clear afterwards. Players already have control meanwhile.")]
        [Range(0, 2)] public float fadeInSeconds = 0.5f;

        private static FallSettings current;

        /// <summary>The one data file the game uses. Tests put a copy with shorter waits here.</summary>
        public static FallSettings Current
        {
            get => current != null ? current : current = Resources.Load<FallSettings>("FallSettings");
            internal set => current = value;
        }

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun() => current = null;
    }
}
