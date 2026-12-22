using System.Collections.Generic;
using System.Linq;
using FishNet.Object;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Every player's health and Light in the top left corner, this player first. It is added to the owning
    /// player's own Lantern Spirit. A simple stand-in until the game has real art.
    /// </summary>
    public sealed class CombatHud : MonoBehaviour
    {
        private LanternVitals own;

        private void Awake() => own = GetComponent<LanternVitals>();

        /// <summary>What the display says, one line for each player.</summary>
        public string[] Lines() => Players()
            .Select(player => $"{(player == own ? "You" : "Friend")}: " +
                $"Health {player.Health}/{CombatSettings.Current.maxHealth}, " +
                $"Light {player.Light}/{CombatSettings.Current.maxLight}")
            .ToArray();

        private IEnumerable<LanternVitals> Players()
        {
            if (!own.IsClientInitialized)
                return Enumerable.Empty<LanternVitals>();

            return own.NetworkManager.ClientManager.Objects.Spawned.Values
                .Select(spawned => spawned.GetComponent<LanternVitals>())
                .Where(player => player != null)
                .OrderBy(player => player != own)
                .ThenBy(player => player.ObjectId);
        }

        private void OnGUI()
        {
            // Sized for a 720-line screen and scaled with the window.
            float scale = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            string[] lines = Lines();
            LanternVitals[] players = Players().ToArray();
            for (int i = 0; i < players.Length; i++)
            {
                float top = 12f + i * 56f;
                GUI.color = Color.white;
                GUI.Box(new Rect(12f, top, 270f, 50f), GUIContent.none);
                GUI.Label(new Rect(20f, top + 2f, 260f, 22f), lines[i]);
                for (int point = 0; point < CombatSettings.Current.maxHealth; point++)
                    Bar(new Rect(20f + point * 20f, top + 24f, 16f, 10f), point < players[i].Health, Color.red);
                for (int point = 0; point < CombatSettings.Current.maxLight; point++)
                    Bar(new Rect(20f + point * 20f, top + 37f, 16f, 7f), point < players[i].Light, Color.yellow);
            }
            GUI.color = Color.white;
        }

        private static void Bar(Rect where, bool full, Color colour)
        {
            GUI.color = full ? colour : new Color(1f, 1f, 1f, 0.15f);
            GUI.DrawTexture(where, Texture2D.whiteTexture);
        }
    }
}
