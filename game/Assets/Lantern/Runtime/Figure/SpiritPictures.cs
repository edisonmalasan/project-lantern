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

        private readonly Dictionary<string, Sprite> sprites;

        public SpiritRig Rig { get; }

        /// <summary>One part, with its hinge as the point it turns about.</summary>
        public Sprite this[string part] => sprites[part];

        public static SpiritMotion Motion =>
            motion ??= JsonUtility.FromJson<SpiritMotion>(Resources.Load<TextAsset>(Folder + "motion").text);

        public static Shader Shader => shader != null ? shader : shader = Resources.Load<Shader>(Folder + "Figure");

        private SpiritPictures(string name)
        {
            Rig = JsonUtility.FromJson<SpiritRig>(Resources.Load<TextAsset>(Folder + name).text);
            sprites = PictureSheet.Cut(Resources.Load<Texture2D>(Folder + name), Rig.parts, Rig.pixelsPerUnit, Rig.height);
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
