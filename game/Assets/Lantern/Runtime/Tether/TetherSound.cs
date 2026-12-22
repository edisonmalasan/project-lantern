using UnityEngine;

namespace Lantern
{
    /// <summary>The short rising chime of a friend's thread taking hold, made here so no sound file is needed.</summary>
    public static class TetherSound
    {
        private const int SampleRate = 44100;
        private const float Seconds = 0.18f;
        private const float FromPitch = 520f;
        private const float ToPitch = 1040f;

        private static AudioClip clip;

        public static AudioClip Clip => clip != null ? clip : clip = Make();

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun() => clip = null;

        private static AudioClip Make()
        {
            var samples = new float[Mathf.CeilToInt(SampleRate * Seconds)];
            float phase = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float done = (float)i / samples.Length;
                phase += 2f * Mathf.PI * Mathf.Lerp(FromPitch, ToPitch, done) / SampleRate;
                // A quick start and a long tail, without a click at either end.
                samples[i] = Mathf.Sin(phase) * Mathf.Min(1f, done * 20f) * (1f - done);
            }

            AudioClip made = AudioClip.Create("Tether", samples.Length, 1, SampleRate, false);
            made.SetData(samples, 0);
            return made;
        }
    }
}
