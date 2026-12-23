using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Shakes this PC's camera at the three heaviest moments of the fight, and at nothing else: a Slam landing,
    /// the Clapper breaking and the final blow. BellBoss adds it to itself.
    /// </summary>
    [RequireComponent(typeof(BellBoss))]
    public sealed class BellShake : MonoBehaviour
    {
        // Somebody who joins during a Slam sees no shake for a landing long past.
        private const float LateSeconds = 0.25f;

        private BellBoss boss;
        private bool watching;
        private BellPhase phase;
        private int landed;

        private void Awake() => boss = GetComponent<BellBoss>();

        private void Update()
        {
            if (!boss.IsSpawned || !boss.IsClientInitialized)
            {
                watching = false;
                return;
            }

            BellSettings settings = BellSettings.Current;
            BellPhase before = phase;
            phase = boss.Phase;
            if (watching && phase != before)
            {
                if (phase == BellPhase.Breaking)
                    Shake(settings.clapperShake, settings.clapperShakeSeconds);
                else if (phase == BellPhase.Defeated)
                    Shake(settings.finalShake, settings.finalShakeSeconds);
            }
            watching = true;

            if (boss.Pattern is SlamPattern slam && slam.Order.Number != landed && boss.PatternTime >= slam.Lands)
            {
                landed = slam.Order.Number;
                if (boss.PatternTime < slam.Lands + LateSeconds)
                    Shake(settings.slamShake, settings.slamShakeSeconds);
            }
        }

        private void Shake(float strength, float seconds)
        {
            // The tests run a Host and a Guest in one game: only the camera of this side's player.
            foreach (FollowCamera view in FollowCamera.All)
                if (view.Target != null && view.Target.NetworkManager == boss.NetworkManager)
                    view.Shake(strength, seconds);
        }
    }
}
