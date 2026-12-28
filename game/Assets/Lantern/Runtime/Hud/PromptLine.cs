using UnityEngine;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>The line of help on the screen: key caps and a few words, at the bottom, over the floor.</summary>
    internal sealed class PromptLine
    {
        private const float Height = 56f, CapHeight = 40f, CapPadding = 12f, Gap = 10f, Padding = 18f;
        private const int WordSize = 28, CapSize = 24;

        private static readonly Color Ink = new Color32(0x0b, 0x11, 0x1b, 0xff);

        private readonly Image backing;
        private readonly Text words;
        private readonly Image[] caps;
        private readonly Text[] names;
        private Prompt shown;
        private DeviceKind device;

        public PromptLine(Transform parent, float aboveBottom = 10f)
        {
            backing = HudParts.Picture(parent, "Prompt", HudParts.Bottom, new Vector2(0f, aboveBottom),
                new Vector2(0f, Height), HudParts.Backing);
            words = HudParts.Words(backing.transform, "Words", HudParts.Left, Vector2.zero, new Vector2(0f, Height),
                WordSize, TextAnchor.MiddleLeft);

            int most = 0;
            foreach (Prompt prompt in Prompt.All)
                most = Mathf.Max(most, prompt.Keys.Length);
            caps = new Image[most];
            names = new Text[most];
            for (int i = 0; i < most; i++)
            {
                caps[i] = HudParts.Picture(backing.transform, "Key", HudParts.Left, Vector2.zero,
                    new Vector2(CapHeight, CapHeight), HudParts.Paper);
                names[i] = HudParts.Words(caps[i].transform, "Name", HudParts.Middle, Vector2.zero,
                    new Vector2(CapHeight, CapHeight), CapSize, TextAnchor.MiddleCenter);
                names[i].color = Ink;
            }
            HudParts.Show(backing, false);
        }

        /// <summary>What the line says, such as "[F] Hold to heal", or nothing. For tests: it makes garbage.</summary>
        public string Says
        {
            get
            {
                if (shown == null)
                    return "";

                string says = "";
                for (int i = 0; i < shown.Keys.Length; i++)
                    says += $"[{names[i].text}] ";
                return says + words.text;
            }
        }

        /// <summary>Called every frame with the line to show, or none.</summary>
        public void Show(Prompt prompt, DeviceKind on)
        {
            if (prompt == shown && on == device)
                return;

            shown = prompt;
            device = on;
            HudParts.Show(backing, prompt != null);
            if (prompt == null)
                return;

            float right = Padding;
            for (int i = 0; i < caps.Length; i++)
            {
                bool used = i < prompt.Keys.Length;
                HudParts.Show(caps[i], used);
                if (!used)
                    continue;

                names[i].text = prompt.Keys[i].On(on);
                float width = Mathf.Max(CapHeight, names[i].preferredWidth + 2f * CapPadding);
                caps[i].rectTransform.sizeDelta = new Vector2(width, CapHeight);
                caps[i].rectTransform.anchoredPosition = new Vector2(right, 0f);
                right += width + Gap;
            }
            words.text = prompt.Words;
            words.rectTransform.anchoredPosition = new Vector2(right, 0f);
            backing.rectTransform.sizeDelta = new Vector2(right + words.preferredWidth + Padding, Height);
        }
    }
}
