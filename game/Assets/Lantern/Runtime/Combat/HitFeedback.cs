using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// What the attacker alone notices on a hit: a sound, and the pictures of the attacker and the thing hit
    /// holding still for a moment on this screen. Only still copies of the pictures are shown meanwhile; game
    /// time, physics, input and the network carry on, so nothing else and no other player is slowed.
    /// </summary>
    public sealed class HitFeedback : MonoBehaviour
    {
        private const int SampleRate = 44100;

        private static AudioClip sound;

        private readonly List<(SpriteRenderer real, SpriteRenderer still)> held = new();
        private AudioSource speaker;
        private double pausedUntil;

        public bool IsPaused => held.Count > 0;

        public int SoundsPlayed { get; private set; }

        /// <summary>A short, falling thud with some crackle, made here so no sound file is needed.</summary>
        public static AudioClip Sound => sound != null ? sound : sound = MakeSound(CombatSettings.Current);

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun() => sound = null;

        public void Hit(GameObject target)
        {
            CombatSettings settings = CombatSettings.Current;

            if (speaker == null)
                speaker = gameObject.AddComponent<AudioSource>();
            speaker.PlayOneShot(Sound, settings.hitSoundVolume);
            SoundsPlayed++;

            // The real clock, not Time.unscaledTime, which lags behind during a physics step on a slow frame.
            // A second hit during the pause moves the end later; pauses do not add up.
            pausedUntil = Time.realtimeSinceStartupAsDouble + settings.hitPauseSeconds;
            Hold(gameObject);
            Hold(target);
        }

        /// <summary>Shows a still copy of each picture in place of the real one.</summary>
        private void Hold(GameObject thing)
        {
            foreach (SpriteRenderer real in thing.GetComponentsInChildren<SpriteRenderer>())
            {
                // One already held is hidden this way.
                if (!real.enabled || real.forceRenderingOff)
                    continue;

                var still = new GameObject("Held picture").AddComponent<SpriteRenderer>();
                still.transform.SetPositionAndRotation(real.transform.position, real.transform.rotation);
                still.transform.localScale = real.transform.lossyScale;
                still.sprite = real.sprite;
                still.sharedMaterial = real.sharedMaterial;
                still.color = real.color;
                still.flipX = real.flipX;
                still.flipY = real.flipY;
                still.sortingLayerID = real.sortingLayerID;
                still.sortingOrder = real.sortingOrder;

                real.forceRenderingOff = true;
                held.Add((real, still));
            }
        }

        private void LateUpdate()
        {
            if (held.Count > 0 && Time.realtimeSinceStartupAsDouble >= pausedUntil)
                LetGo();
        }

        private void OnDisable() => LetGo();

        private void LetGo()
        {
            foreach ((SpriteRenderer real, SpriteRenderer still) in held)
            {
                if (real != null)
                    real.forceRenderingOff = false;
                if (still != null)
                    Destroy(still.gameObject);
            }
            held.Clear();
        }

        private static AudioClip MakeSound(CombatSettings settings)
        {
            var samples = new float[Mathf.CeilToInt(SampleRate * settings.hitSoundSeconds)];
            var noise = new System.Random(1);
            float phase = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float done = (float)i / samples.Length;
                phase += 2f * Mathf.PI * settings.hitSoundPitch * (1f - 0.6f * done) / SampleRate;
                float crackle = (float)(noise.NextDouble() * 2.0 - 1.0);
                samples[i] = (0.7f * Mathf.Sin(phase) + 0.3f * crackle) * (1f - done) * (1f - done);
            }

            AudioClip clip = AudioClip.Create("Hit", samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
