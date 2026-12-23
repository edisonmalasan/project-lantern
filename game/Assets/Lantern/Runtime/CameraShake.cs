using UnityEngine;

namespace Lantern
{
    /// <summary>The player's choice whether the camera may shake. It is kept on this PC between games.</summary>
    public static class CameraShake
    {
        internal const string Key = "Lantern.CameraShake";

        /// <summary>On unless the player has turned it off.</summary>
        public static bool IsOn
        {
            get => PlayerPrefs.GetInt(Key, 1) != 0;
            set
            {
                PlayerPrefs.SetInt(Key, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }
    }
}
