using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// Many drawings on one picture, cut out of Resources/Drawn. The files are made by
    /// docs/design-system/tools/build-sheets.mjs: change the drawing there and run it, never the files.
    /// </summary>
    public sealed class PictureSheet
    {
        [Serializable]
        private sealed class Contents
        {
            public int pixelsPerUnit, height;
            public SpiritRig.Part[] parts;
        }

        private const string Folder = "Drawn/";

        private static readonly Dictionary<string, PictureSheet> loaded = new();

        private readonly Dictionary<string, Sprite> sprites;
        private readonly string name;
        private bool complained;

        private PictureSheet(string name)
        {
            this.name = name;
            var list = Resources.Load<TextAsset>(Folder + name);
            var picture = Resources.Load<Texture2D>(Folder + name);
            Contents contents = list != null ? JsonUtility.FromJson<Contents>(list.text) : null;
            sprites = contents?.parts != null && picture != null
                ? Cut(picture, contents.parts, contents.pixelsPerUnit, contents.height)
                : new Dictionary<string, Sprite>();
            IsHere = sprites.Count > 0;
        }

        /// <summary>False when its files are missing or damaged.</summary>
        public bool IsHere { get; }

        /// <summary>
        /// One drawing. The point it was drawn around is the one it is placed and turned by. If it is missing, a plain
        /// shape takes its place, so that a danger is still seen.
        /// </summary>
        public Sprite this[string part] => sprites.TryGetValue(part, out Sprite sprite) ? sprite : Replace(part);

        private Sprite Replace(string part)
        {
            if (!complained)
                Debug.LogError($"No picture \"{part}\" in Resources/{Folder}{name}. Plain shapes are drawn instead.");
            complained = true;
            Sprite plain = PlainShapes.For(part);
            sprites.Add(part, plain);
            return plain;
        }

        public static PictureSheet For(string name)
        {
            if (!loaded.TryGetValue(name, out PictureSheet sheet))
                loaded.Add(name, sheet = new PictureSheet(name));
            return sheet;
        }

        internal static Dictionary<string, Sprite> Cut(
            Texture2D texture, SpiritRig.Part[] parts, int pixelsPerUnit, int height)
        {
            var sprites = new Dictionary<string, Sprite>();
            foreach (SpiritRig.Part part in parts)
            {
                // The list counts down from the top, and Unity up from the bottom.
                var area = new Rect(part.x, height - part.y - part.height, part.width, part.height);
                var hinge = new Vector2(part.hingeX / part.width, 1f - part.hingeY / part.height);
                Sprite sprite = Sprite.Create(texture, area, hinge, pixelsPerUnit, 0, SpriteMeshType.FullRect);
                sprite.name = part.name;
                sprites.Add(part.name, sprite);
            }
            return sprites;
        }

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun() => loaded.Clear();
    }
}
