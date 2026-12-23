using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// What is drawn when a picture is missing: a plain block, as large as what hurts or can be hit and in the same
    /// colour. Pictures that only decorate are left out.
    /// </summary>
    internal static class PlainShapes
    {
        private const int PixelsPerUnit = 20;

        private static readonly Color32 Red = new(243, 68, 59, 255), Pink = new(233, 80, 177, 255);
        private static readonly Color32 Violet = new(195, 144, 255, 255), Orange = new(254, 125, 29, 255);
        private static readonly Color32 Metal = new(158, 128, 77, 255), Light = new(99, 226, 255, 255);

        // Left, bottom, width and height round the point it is placed by.
        private static readonly Dictionary<string, (Rect Box, Color32 Colour)> known = new()
        {
            ["body"] = (new Rect(-1.2f, -1.6f, 2.4f, 3.2f), Metal),
            ["lip"] = (new Rect(-1.2f, -0.3f, 2.4f, 0.3f), Metal),
            ["lip-half"] = (new Rect(0f, -0.3f, 1.2f, 0.3f), Metal),
            ["clapper"] = (new Rect(-0.4f, -0.9f, 0.8f, 0.9f), Metal),
            ["tooth"] = (new Rect(-0.15f, -0.45f, 0.3f, 0.45f), Red),
            ["hand"] = (new Rect(0f, -0.15f, 1.85f, 0.3f), Pink),
            ["wound"] = (new Rect(-0.15f, -1.1f, 0.3f, 0.6f), Light),
            ["wound-open"] = (new Rect(-0.3f, -1.3f, 0.6f, 1f), Light),
            ["ready"] = (new Rect(-0.25f, -0.45f, 0.5f, 0.9f), Light),
            ["wave"] = (new Rect(-0.3f, 0f, 0.6f, 0.5f), Red),
            ["strike-fall"] = (new Rect(-1.2f, -1.6f, 2.4f, 3.2f), Red),
            ["strike-sweep"] = (new Rect(-1.2f, -1.6f, 2.4f, 3.2f), Pink),
            ["slam-tooth"] = (new Rect(-0.2f, 0f, 0.4f, 0.5f), Red),
            ["slam-column"] = (new Rect(-1.2f, 0f, 2.4f, 0.4f), Red),
            ["sweep-edge"] = (new Rect(-0.2f, -0.1f, 0.4f, 0.1f), Pink),
            ["sweep-hand"] = (new Rect(-0.5f, -0.1f, 1.2f, 0.2f), Pink),
            ["ring"] = (new Rect(-0.25f, -0.2f, 0.5f, 0.35f), Violet),
            ["ring-hour"] = (new Rect(-0.25f, -0.2f, 0.5f, 0.35f), Violet),
            ["ring-end"] = (new Rect(-0.25f, -0.05f, 0.5f, 0.1f), Violet),
            ["origin"] = (new Rect(-0.2f, -0.1f, 0.4f, 0.2f), Violet),
            ["snare-mark"] = (new Rect(-0.4f, 0.4f, 0.8f, 0.15f), Orange),
            ["snare-band"] = (new Rect(-0.6f, -0.1f, 1.2f, 0.2f), Orange),
            ["own-marker"] = (new Rect(-0.15f, 0f, 0.3f, 0.3f), Color.white),
            ["flat"] = (new Rect(-0.08f, -0.08f, 0.16f, 0.16f), Color.white),
            // The thread of light, which must always be seen.
            ["beam"] = (new Rect(-0.2f, -0.16f, 0.4f, 0.32f), Color.white)
        };

        public static Sprite For(string part)
        {
            (Rect box, Color32 colour) = known.TryGetValue(part, out (Rect, Color32) found)
                ? found
                : (new Rect(-0.1f, -0.1f, 0.2f, 0.2f), new Color32(0, 0, 0, 0));
            int width = Mathf.Max(1, Mathf.RoundToInt(box.width * PixelsPerUnit));
            int height = Mathf.Max(1, Mathf.RoundToInt(box.height * PixelsPerUnit));
            var texture = new Texture2D(width, height) { name = "Plain " + part };
            var pixels = new Color32[width * height];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = colour;
            texture.SetPixels32(pixels);
            texture.Apply();

            var hinge = new Vector2(-box.x / box.width, -box.y / box.height);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), hinge, PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = part;
            return sprite;
        }
    }
}
