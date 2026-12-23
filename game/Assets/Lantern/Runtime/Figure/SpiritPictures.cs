using System.Collections.Generic;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// The pictures of one character, cut out of Resources/Figures, and the moves they share. The files are made by
    /// docs/design-system/tools/build-parts.mjs: change the drawing there and run it, never the files.
    /// </summary>
    public sealed class SpiritPictures
    {
        private const string Folder = "Figures/";

        private static readonly Dictionary<string, SpiritPictures> loaded = new();
        private static SpiritMotion motion;
        private static Shader shader;

        private readonly Dictionary<string, Sprite> sprites = new();

        public SpiritRig Rig { get; }

        /// <summary>One part, with its hinge as the point it turns about.</summary>
        public Sprite this[string part] => sprites[part];

        public static SpiritMotion Motion =>
            motion ??= JsonUtility.FromJson<SpiritMotion>(Resources.Load<TextAsset>(Folder + "motion").text);

        public static Shader Shader => shader != null ? shader : shader = Resources.Load<Shader>(Folder + "Figure");

        private SpiritPictures(string name)
        {
            Rig = JsonUtility.FromJson<SpiritRig>(Resources.Load<TextAsset>(Folder + name).text);
            var texture = Resources.Load<Texture2D>(Folder + name);
            foreach (SpiritRig.Part part in Rig.parts)
            {
                // The list counts down from the top, and Unity up from the bottom.
                var area = new Rect(part.x, Rig.height - part.y - part.height, part.width, part.height);
                var hinge = new Vector2(part.hingeX / part.width, 1f - part.hingeY / part.height);
                Sprite sprite = Sprite.Create(texture, area, hinge, Rig.pixelsPerUnit, 0, SpriteMeshType.FullRect);
                sprite.name = part.name;
                sprites.Add(part.name, sprite);
            }
        }

        public static SpiritPictures For(string name)
        {
            if (!loaded.TryGetValue(name, out SpiritPictures pictures))
                loaded.Add(name, pictures = new SpiritPictures(name));
            return pictures;
        }

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun()
        {
            loaded.Clear();
            motion = null;
            shader = null;
        }
    }
}
