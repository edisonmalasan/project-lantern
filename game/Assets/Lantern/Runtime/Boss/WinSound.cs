using UnityEngine;

namespace Lantern
{
    /// <summary>Three rising bell notes for a win, made here so no sound file is needed.</summary>
    public static class WinSound
    {
        private const int SampleRate = 44100;
        private const float Seconds = 1.4f;
        private const float NoteGap = 0.18f;
        private static readonly float[] Notes = { 523.25f, 659.25f, 783.99f };

        private static AudioClip clip;

        public static AudioClip Clip => clip != null ? clip : clip = Make();

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun() => clip = null;

        private static AudioClip Make()
        {
            var samples = new float[Mathf.CeilToInt(SampleRate * Seconds)];
            for (int note = 0; note < Notes.Length; note++)
            {
                int start = Mathf.RoundToInt(SampleRate * NoteGap * note);
                for (int i = start; i < samples.Length; i++)
                {
                    float done = (float)(i - start) / (samples.Length - start);
                    float time = (float)(i - start) / SampleRate;
                    // Each note starts quickly and dies away, without a click at either end.
                    samples[i] += Mathf.Sin(2f * Mathf.PI * Notes[note] * time) / Notes.Length
                        * Mathf.Min(1f, time * 100f) * (1f - done) * (1f - done);
                }
            }

            AudioClip made = AudioClip.Create("Win", samples.Length, 1, SampleRate, false);
            made.SetData(samples, 0);
            return made;
        }
    }
}
