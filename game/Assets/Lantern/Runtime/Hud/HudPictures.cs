using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>
    /// The pictures of the display. A picture in Resources/Hud with the right name is used as it is, in its own
    /// colours. Until there is one, a plain shape stands in, in the colour given. So a picture can be added or
    /// taken away without touching code. The names:
    ///
    /// flame-wick, flame-out-wick, lamp-wick, lamp-out-wick and the same four for reed, tallow and glim;
    /// bead, bead-out, bead-third, bead-third-out; boss-frame, or boss-rivet alone.
    ///
    /// A flame is 28 by 44, a lamp 84 by 112, a small bead 14, a third bead 22 and the frame 840 by 48, on a
    /// screen of 1920 by 1080. Draw them at least twice that size, and fill the picture up to its edges.
    /// </summary>
    internal static class HudPictures
    {
        public enum Shape { Square, Flame, LostFlame, Bead, EmptyBead, RoundLamp, TallLamp }

        private const string Folder = "Hud/";
        private const int Size = 64;
        // Each point is looked at this many times in both directions, which makes the edges smooth.
        private const int Samples = 4;

        // None is remembered too, so that a missing picture is looked for only once.
        private static readonly Dictionary<string, Sprite> drawn = new();
        private static readonly Dictionary<Shape, Sprite> shapes = new();

        /// <summary>Shows the picture with this name, or else the plain shape in this colour.</summary>
        public static void Put(Image image, string picture, Shape standIn, Color colour)
        {
            Sprite sprite = Find(picture);
            image.sprite = sprite != null ? sprite : Plain(standIn);
            image.color = sprite != null ? Color.white : colour;
        }

        /// <summary>The picture with this name, or none.</summary>
        public static Sprite Find(string picture)
        {
            if (drawn.TryGetValue(picture, out Sprite known))
                return known;

            var sprite = Resources.Load<Sprite>(Folder + picture);
            // Works however the picture was imported.
            if (sprite == null && Resources.Load<Texture2D>(Folder + picture) is { } texture && texture != null)
                sprite = Whole(texture);
            drawn[picture] = sprite;
            return sprite;
        }

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun()
        {
            drawn.Clear();
            shapes.Clear();
        }

        private static Sprite Plain(Shape shape)
        {
            if (shapes.TryGetValue(shape, out Sprite made) && made != null)
                return made;

            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, true)
            {
                name = shape.ToString(),
                wrapMode = TextureWrapMode.Clamp
            };
            var points = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                    points[y * Size + x] = new Color32(255, 255, 255, Coverage(shape, x, y));
            texture.SetPixels32(points);
            texture.Apply(true, true);
            return shapes[shape] = Whole(texture);
        }

        private static Sprite Whole(Texture2D texture) =>
            Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));

        private static byte Coverage(Shape shape, int x, int y)
        {
            int inside = 0;
            for (int i = 0; i < Samples; i++)
                for (int j = 0; j < Samples; j++)
                    if (Covers(shape, At(x, i), At(y, j)))
                        inside++;
            return (byte)(255 * inside / (Samples * Samples));
        }

        /// <summary>From -1 at one edge of the picture to 1 at the other.</summary>
        private static float At(int point, int sample) => (point + (sample + 0.5f) / Samples) / Size * 2f - 1f;

        private static bool Covers(Shape shape, float x, float y) => shape switch
        {
            Shape.Flame => InFlame(x, y),
            // Hollow and struck through, so that it does not only differ by colour.
            Shape.LostFlame => (InFlame(x, y) && !InFlame(x / 0.62f, (y + 0.33f) / 0.62f - 0.33f))
                || (Math.Abs(0.6f * (y + 0.33f) - 0.8f * x) < 0.11f && x * x + (y + 0.33f) * (y + 0.33f) < 0.75f),
            Shape.Bead => Math.Abs(x) + Math.Abs(y) < 1f,
            Shape.EmptyBead => Math.Abs(x) + Math.Abs(y) is < 1f and > 0.6f,
            Shape.RoundLamp => x * x + (y + 0.3f) * (y + 0.3f) < 0.49f
                || x * x + (y - 0.55f) * (y - 0.55f) is < 0.16f and > 0.07f,
            Shape.TallLamp => y < 0.2f ? Math.Abs(x) < 0.5f + 0.1f * y : Math.Abs(x) < 0.75f * (1f - y) / 0.8f,
            _ => true
        };

        /// <summary>A drop: round below, pointed on top.</summary>
        private static bool InFlame(float x, float y)
        {
            float up = (y + 1f) / 2f;
            return up is > 0f and < 1f && Math.Abs(x) < 2.4f * Mathf.Sqrt(up) * (1f - up);
        }
    }
}
