using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// The words after a lost attempt: how close it was, and one thing the players did for each other. They come
    /// with the fade to black and stay a while over the restarted room, where play has already begun again, so they
    /// stand under the boss bar, above the hanging Bell. It is drawn with OnGUI, as the black is: nothing else can be
    /// in front of that. It is switched off, and costs nothing, while there is nothing to say.
    /// </summary>
    public sealed class LossLine : MonoBehaviour
    {
        // Seconds over the restarted room.
        private const float StaySeconds = 4f;
        private const float AppearSeconds = 0.25f, GoSeconds = 0.4f;
        // On a screen of 1920 by 1080, like everything in HudParts.
        private const float Top = 124f, LineHeight = 44f, WordSize = 34f, ShadowOffset = 2f;
        // In front of GhostView's black, which is at -100. Lower is nearer.
        private const int Depth = -200;

        private readonly GUIContent words = new();
        private GUIStyle style;
        private float from, restartsAt, until;
        private int lines;
        // The boss's and its Clapper's health in the last frame, to notice a hit, and what the boss began with.
        private int health, fullHealth;

        /// <summary>The words on the screen, or nothing.</summary>
        public string Says => enabled && !PauseMenu.IsCovering ? words.text : "";

        // Real time, like the fade itself.
        private static float Now => Time.unscaledTime;

        private void Awake() => enabled = false;

        // A player who leaves takes the words along.
        private void OnDisable() => words.text = "";

        /// <summary>Call when the attempt is lost, just before the fade.</summary>
        internal void Show(string text)
        {
            if (text.Length == 0)
            {
                enabled = false;
                return;
            }

            words.text = text;
            lines = text.IndexOf('\n') >= 0 ? 2 : 1;
            from = Now;
            restartsAt = Now + FallSettings.Current.fadeOutSeconds + FallSettings.Current.blackSeconds;
            until = restartsAt + StaySeconds;
            fullHealth = -1;
            enabled = true;
        }

        /// <summary>Called every frame. A hit means the players are back in the fight, so the words make way.</summary>
        internal void Watch(BellBoss bell)
        {
            if (!enabled)
                return;

            if (bell != null && bell.IsSpawned)
            {
                int now = bell.Health + bell.Clapper.Health;
                // A late hit of the lost attempt does not count. Nor does a restart with less health, because a
                // friend has left: then what the boss began with has changed too.
                if (Now >= restartsAt && bell.FullHealth == fullHealth && now < health)
                    until = Mathf.Min(until, Now + GoSeconds);
                health = now;
                fullHealth = bell.FullHealth;
            }
            if (Now >= until)
                enabled = false;
        }

        private void OnGUI()
        {
            GUI.depth = Depth;
            if (PauseMenu.IsCovering || Event.current.type != EventType.Repaint)
                return;

            float scale = HudParts.ScaleIn(Screen.width, Screen.height);
            style ??= new GUIStyle { font = HudParts.Font, alignment = TextAnchor.MiddleCenter };
            // Written at its true size instead of being stretched, so that it is sharp on every screen.
            style.fontSize = Mathf.RoundToInt(WordSize * scale);

            float strength = Mathf.Clamp01(Mathf.Min((Now - from) / AppearSeconds, (until - Now) / GoSeconds));
            Rect place = PlaceIn(Screen.width, Screen.height, lines);
            float offset = Mathf.Max(1f, ShadowOffset * scale);
            Write(new Rect(place.x + offset, place.y + offset, place.width, place.height), Color.black, strength);
            Write(place, HudParts.Paper, strength);
        }

        /// <summary>Where the words go in a window of this size, measured from its top left corner.</summary>
        internal static Rect PlaceIn(float width, float height, int lines)
        {
            float scale = HudParts.ScaleIn(width, height);
            return new Rect(0f, Top * scale, width, lines * LineHeight * scale);
        }

        private void Write(Rect place, Color colour, float strength)
        {
            colour.a = strength;
            style.normal.textColor = colour;
            GUI.Label(place, words, style);
        }
    }
}
