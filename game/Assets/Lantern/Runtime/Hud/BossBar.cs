using UnityEngine;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>
    /// The boss's name and how much of it is left, at the top in the middle, for as long as the fight lasts.
    /// Before and after it, one line says how to begin or that it is won. What to say comes from BellLook.
    /// </summary>
    internal sealed class BossBar
    {
        private const float Width = 720f, Thickness = 12f, NameTop = 24f, BarTop = 72f;
        private const int Marks = 12;
        private static readonly Vector2 FrameSize = new(840f, 48f);

        private readonly RectTransform bar;
        private readonly RectTransform fill;
        private readonly Image hintBacking;
        private readonly Text hint;
        private BellBoss boss;
        private BellLook look;
        private float share = -1f;

        public BossBar(Transform parent)
        {
            bar = HudParts.Part(parent, "Boss bar", HudParts.Top, Vector2.zero, new Vector2(FrameSize.x, 120f));
            Text name = HudParts.Words(bar, "Name", HudParts.Top, new Vector2(0f, -NameTop), new Vector2(Width, 44f), 36,
                TextAnchor.MiddleCenter);
            name.text = HudText.TheBell;
            name.gameObject.AddComponent<Shadow>().effectColor = HudParts.Backing;

            HudParts.Picture(bar, "Backing", HudParts.Top, new Vector2(0f, -BarTop + 4f),
                new Vector2(Width + 8f, Thickness + 8f), HudParts.Backing);
            // It empties towards the left, away from its marks, which stay.
            Image left = HudParts.Picture(bar, "Fill", HudParts.TopLeft,
                new Vector2((FrameSize.x - Width) / 2f, -BarTop), new Vector2(Width, Thickness), HudParts.Paper);
            fill = left.rectTransform;
            Trim();
            HudParts.Show(bar, false);

            hintBacking = HudParts.Picture(parent, "Hint", HudParts.Top, new Vector2(0f, -NameTop),
                new Vector2(Width, 48f), HudParts.Backing);
            hint = HudParts.Words(hintBacking.transform, "Words", HudParts.Middle, Vector2.zero,
                new Vector2(Width, 48f), 30, TextAnchor.MiddleCenter);
            HudParts.Show(hintBacking, false);
        }

        /// <summary>How full the bar on the screen is, from 0 to 1, or less than 0 while there is none.</summary>
        public float Share => share;

        /// <summary>The line on the screen, or nothing.</summary>
        public string Hint => hintBacking.gameObject.activeSelf ? hint.text : "";

        /// <summary>Called every frame with the boss, or none.</summary>
        public void Show(BellBoss bell)
        {
            // Not !=: a boss that was removed reads the same as none.
            if (!ReferenceEquals(bell, boss))
            {
                boss = bell;
                look = bell != null ? bell.GetComponent<BellLook>() : null;
            }

            float now = look != null ? look.HealthShare : -1f;
            if (now != share)
            {
                share = now;
                HudParts.Show(bar, share >= 0f);
                fill.sizeDelta = new Vector2(Width * Mathf.Max(0f, share), Thickness);
            }

            string words = look != null ? look.Hint : "";
            HudParts.Show(hintBacking, words.Length > 0);
            // Does nothing when they are the same words.
            hint.text = words;
        }

        /// <summary>Minute marks under the bar and a rivet at each end, or the Artist's frame.</summary>
        private void Trim()
        {
            if (HudPictures.Find("boss-frame") != null)
            {
                Image frame = HudParts.Picture(bar, "Frame", HudParts.Top,
                    new Vector2(0f, -BarTop - Thickness / 2f + FrameSize.y / 2f), FrameSize, Color.white);
                HudPictures.Put(frame, "boss-frame", HudPictures.Shape.Square, Color.white);
                return;
            }

            for (int i = 0; i <= Marks; i++)
                HudParts.Picture(bar, "Mark", HudParts.Top,
                    new Vector2(Width * ((float)i / Marks - 0.5f), -BarTop - Thickness - 6f),
                    new Vector2(2f, i % 3 == 0 ? 12f : 7f), HudParts.Mist);
            for (int side = -1; side <= 1; side += 2)
                HudPictures.Put(
                    HudParts.Picture(bar, "Rivet", HudParts.Top,
                        new Vector2(side * (Width / 2f + 18f), -BarTop + 4f), new Vector2(20f, 20f), Color.white),
                    "boss-rivet", HudPictures.Shape.EmptyBead, HudParts.Mist);
        }
    }
}
