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

        /// <summary>A material whose _Flash turns what it draws white, or a copy of the plain one if its shader is missing.</summary>
        public static Material NewMaterial(Material plain)
        {
            if (Shader != null)
                return new Material(Shader);
            Debug.LogError($"Resources/{Folder}Figure is missing, so hits do not flash.");
            return new Material(plain);
        }

        public static Shader Shader => shader != null ? shader : shader = Resources.Load<Shader>(Folder + "Figure");

        private SpiritPictures(string name)
        {
            Rig = JsonUtility.FromJson<SpiritRig>(Resources.Load<TextAsset>(Folder + name).text);
            sprites = PictureSheet.Cut(Resources.Load<Texture2D>(Folder + name), Rig.parts, Rig.pixelsPerUnit, Rig.height);
        }

        /// <summary>The pictures of this character, or nothing if they are missing.</summary>
        public static SpiritPictures For(string name)
        {
            if (loaded.TryGetValue(name, out SpiritPictures pictures))
                return pictures;

            if (Resources.Load<TextAsset>(Folder + "motion") == null || Resources.Load<TextAsset>(Folder + name) == null
                || Resources.Load<Texture2D>(Folder + name) == null)
                Debug.LogError($"No pictures of \"{name}\" in Resources/{Folder}. A plain shape is drawn instead.");
            else
                pictures = new SpiritPictures(name);
            loaded.Add(name, pictures);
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
