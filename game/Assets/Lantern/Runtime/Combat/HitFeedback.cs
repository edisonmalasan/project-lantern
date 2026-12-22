using System;
using System.Collections;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// What the attacker alone notices on a hit: a sound, and their screen holding still for a moment.
    /// Only the picture holds. Game time, physics and the network carry on, so no other player is slowed.
    /// </summary>
    public sealed class HitFeedback : MonoBehaviour
    {
        private const int SampleRate = 44100;

        private static AudioClip sound;

        private AudioSource speaker;
        private Texture2D heldPicture;
        private Coroutine holding;
        private float pausedUntil;

        public bool IsPaused => Time.unscaledTime < pausedUntil;

        public int SoundsPlayed { get; private set; }

        /// <summary>A short, falling thud with some crackle, made here so no sound file is needed.</summary>
        public static AudioClip Sound => sound != null ? sound : sound = MakeSound(CombatSettings.Current);

        public void Hit()
        {
            CombatSettings settings = CombatSettings.Current;

            if (speaker == null)
                speaker = gameObject.AddComponent<AudioSource>();
            speaker.PlayOneShot(Sound, settings.hitSoundVolume);
            SoundsPlayed++;

            pausedUntil = Time.unscaledTime + settings.hitPauseSeconds;
            // Without a window there is no picture to hold (automated runs).
            if (holding == null && !Application.isBatchMode)
                holding = StartCoroutine(HoldPicture(settings.hitPauseSeconds));
        }

        private IEnumerator HoldPicture(float seconds)
        {
            yield return new WaitForEndOfFrame();
            heldPicture = ScreenCapture.CaptureScreenshotAsTexture();
            // Taking the picture takes a moment itself, so count from now.
            pausedUntil = Time.unscaledTime + seconds;
            while (IsPaused)
                yield return null;
            DropPicture();
        }

        private void OnGUI()
        {
            if (heldPicture == null)
                return;

            GUI.depth = -100;
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), heldPicture, ScaleMode.StretchToFill, false);
        }

        private void OnDisable() => DropPicture();

        private void DropPicture()
        {
            if (heldPicture != null)
                Destroy(heldPicture);
            heldPicture = null;
            holding = null;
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
