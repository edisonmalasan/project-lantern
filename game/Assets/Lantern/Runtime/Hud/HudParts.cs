using UnityEngine;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>
    /// Makes the parts of everything drawn over the game. Sizes are for a screen of 1920 by 1080 and grow and
    /// shrink with the window so that all of that always fits, as in the menus. A window of another shape shows more
    /// around it, never less.
    /// </summary>
    internal static class HudParts
    {
        // Under the menus, which are at 10.
        private const int Order = 5;

        /// <summary>The screen that every size and place is written for.</summary>
        private static readonly Vector2 MadeFor = new(1920f, 1080f);

        // From docs/design-system/tokens.json. None of them is a danger's colour.
        public static readonly Color Paper = new Color32(0xef, 0xe8, 0xd8, 0xff);
        public static readonly Color Mist = new Color32(0x9f, 0xb8, 0xbd, 0xff);
        public static readonly Color Light = new Color32(0xff, 0xcf, 0x5c, 0xff);
        /// <summary>Behind words and signs, so that they can be read over anything.</summary>
        public static readonly Color Backing = new Color32(0x08, 0x0c, 0x14, 0xa6);
        /// <summary>Behind a player's health and name, nearly solid: a name in colour must be read on snow too.</summary>
        public static readonly Color PlayerBacking = new Color32(0x08, 0x0c, 0x14, 0xe0);

        public static readonly Vector2 TopLeft = new(0f, 1f), Top = new(0.5f, 1f), Bottom = new(0.5f, 0f),
            Left = new(0f, 0.5f), Middle = new(0.5f, 0.5f);

        private static Font font;

        /// <summary>The one typeface of the display.</summary>
        public static Font Font => font != null
            ? font
            : font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        /// <summary>
        /// A layer over the whole screen that takes no clicks. It stands by itself, not under the player, whose
        /// place and size it must not follow: whoever makes it removes it.
        /// </summary>
        public static Canvas Layer(string name)
        {
            var layer = new GameObject(name, typeof(Canvas), typeof(CanvasScaler));
            var canvas = layer.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = Order;
            var scaler = layer.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = MadeFor;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            return canvas;
        }

        /// <summary>How much larger than written a layer is shown in a window of this size, for OnGUI to match.</summary>
        public static float ScaleIn(float width, float height) =>
            Mathf.Min(width / MadeFor.x, height / MadeFor.y);

        /// <summary>
        /// An empty part. corner is the point of its parent it is measured from, and also its own point that is
        /// put there; place is how far from it, right and up.
        /// </summary>
        public static RectTransform Part(Transform parent, string name, Vector2 corner, Vector2 place, Vector2 size)
        {
            var part = new GameObject(name, typeof(RectTransform));
            part.transform.SetParent(parent, false);
            var rect = (RectTransform)part.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = corner;
            rect.anchoredPosition = place;
            rect.sizeDelta = size;
            return rect;
        }

        /// <summary>A plain rectangle in one colour, to be given a picture with HudPictures.Put.</summary>
        public static Image Picture(Transform parent, string name, Vector2 corner, Vector2 place, Vector2 size,
            Color colour)
        {
            var image = Part(parent, name, corner, place, size).gameObject.AddComponent<Image>();
            image.color = colour;
            image.raycastTarget = false;
            return image;
        }

        // A shape as well as a colour identifies the selected button or place.
        public static RectTransform Corners(RectTransform parent)
        {
            var marks = Part(parent, "Corners", Middle, Vector2.zero, parent.sizeDelta + new Vector2(10, 10));
            foreach (var corner in new[] { Vector2.zero, TopLeft, Vector2.right, Vector2.one })
            {
                Picture(marks, "Horizontal", corner, Vector2.zero, new Vector2(14, 4), Light);
                Picture(marks, "Vertical", corner, Vector2.zero, new Vector2(4, 14), Light);
            }
            marks.gameObject.SetActive(false);
            return marks;
        }

        public static Text Words(Transform parent, string name, Vector2 corner, Vector2 place, Vector2 size,
            int fontSize, TextAnchor alignment)
        {
            var text = Part(parent, name, corner, place, size).gameObject.AddComponent<Text>();
            text.font = Font;
            text.fontSize = fontSize;
            text.color = Paper;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.supportRichText = false;
            text.raycastTarget = false;
            return text;
        }

        /// <summary>Changes nothing, and costs nothing, when it is already so.</summary>
        public static void Show(Component part, bool shown)
        {
            if (part.gameObject.activeSelf != shown)
                part.gameObject.SetActive(shown);
        }
    }
}
