using System;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// What this player chose under Settings: how loud music and effects are, and whether the camera shakes.
    /// Kept on this PC only and never sent to anyone. This is the only place that stores them: whatever makes
    /// a sound or shakes the camera reads them here, and listens to Changed if it has to act at once.
    /// </summary>
    public static class GameOptions
    {
        public const int Loudest = 10;
        public const int DefaultLevel = 8;

        private const string MusicKey = "Lantern.MusicLevel", EffectsKey = "Lantern.EffectsLevel",
            ShakeKey = "Lantern.CameraShake";

        // Tests put their own word here, so that they never touch what the developer chose.
        private static string prefix = "";
        private static bool loaded;
        private static int music, effects;
        private static bool shake;

        /// <summary>Raised after any of them changes. Let go of it again in OnDestroy or OnDisable.</summary>
        public static event Action Changed;

        /// <summary>0 (silent) to 10, as the player sees it.</summary>
        public static int MusicLevel
        {
            get { Load(); return music; }
            set => Set(ref music, Mathf.Clamp(value, 0, Loudest), MusicKey);
        }

        /// <summary>0 (silent) to 10, as the player sees it.</summary>
        public static int EffectsLevel
        {
            get { Load(); return effects; }
            set => Set(ref effects, Mathf.Clamp(value, 0, Loudest), EffectsKey);
        }

        public static bool CameraShake
        {
            get { Load(); return shake; }
            set
            {
                Load();
                if (value == shake)
                    return;

                shake = value;
                Store(ShakeKey, value ? 1 : 0);
            }
        }

        /// <summary>0 to 1, to multiply the volume of music by.</summary>
        public static float MusicVolume => Volume(MusicLevel);

        /// <summary>0 to 1, to multiply the volume of every other sound by.</summary>
        public static float EffectsVolume => Volume(EffectsLevel);

        // Ears judge loudness unevenly. Squared, each step sounds like about the same change.
        private static float Volume(int level) => (float)(level * level) / (Loudest * Loudest);

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun()
        {
            Changed = null;
            prefix = "";
            loaded = false;
        }

        /// <summary>For tests: reads everything again, from under another name.</summary>
        internal static void ReadAgain(string storedUnder)
        {
            prefix = storedUnder;
            loaded = false;
        }

        /// <summary>For tests: removes what is stored under the name in use.</summary>
        internal static void Erase()
        {
            foreach (string key in new[] { MusicKey, EffectsKey, ShakeKey })
                PlayerPrefs.DeleteKey(prefix + key);
            loaded = false;
        }

        private static void Load()
        {
            if (loaded)
                return;

            loaded = true;
            music = Mathf.Clamp(PlayerPrefs.GetInt(prefix + MusicKey, DefaultLevel), 0, Loudest);
            effects = Mathf.Clamp(PlayerPrefs.GetInt(prefix + EffectsKey, DefaultLevel), 0, Loudest);
            shake = PlayerPrefs.GetInt(prefix + ShakeKey, 1) != 0;
        }

        private static void Set(ref int level, int value, string key)
        {
            Load();
            if (value == level)
                return;

            level = value;
            Store(key, value);
        }

        private static void Store(string key, int value)
        {
            PlayerPrefs.SetInt(prefix + key, value);
            // Written now, so that a crash or a power cut does not lose it.
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }
}
