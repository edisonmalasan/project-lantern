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

        private PictureSheet(string name)
        {
            var contents = JsonUtility.FromJson<Contents>(Resources.Load<TextAsset>(Folder + name).text);
            sprites = Cut(Resources.Load<Texture2D>(Folder + name), contents.parts, contents.pixelsPerUnit, contents.height);
        }

        /// <summary>One drawing. The point it was drawn around is the one it is placed and turned by.</summary>
        public Sprite this[string part] => sprites[part];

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
