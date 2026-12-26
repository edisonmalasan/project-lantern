using System.Collections.Generic;
using Lantern.Rules;
using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// The pictures of one player with a mask, cut out of Resources/Figures, and the moves all of them share. They are
    /// three sheets, because the mask, the shape of the fire and the colour are chosen apart: coat and limbs, mask and
    /// hands, and the fire. The files are made by docs/design-system/tools/build-parts.mjs: change the drawing there and
    /// run it, never the files.
    /// </summary>
    public sealed class SpiritPictures
    {
        private const string Folder = "Figures/", MotionFile = "mask-motion";
        // A colour has the name of the player it belongs to on the sheets. In the order of FlameColour.
        private static readonly string[] Colours = { "wick", "reed", "tallow", "glim" };

        /// <summary>One sheet, with its parts cut out. Two players who have it share it.</summary>
        private sealed class Sheet
        {
            public SpiritRig.Sheet Contents;
            public Dictionary<string, Sprite> Sprites;
        }

        private static readonly Dictionary<string, Sheet> sheets = new();
        private static readonly Dictionary<(MaskShape, FlameShape, FlameColour), SpiritPictures> looks = new();
        private static SpiritMotion motion;
        private static Shader shader;

        private readonly Sheet body, face, fire;

        private SpiritPictures(Face look, Sheet body, Sheet face, Sheet fire)
        {
            Mask = Name(look.Mask);
            this.body = body;
            this.face = face;
            this.fire = fire;
            Rig = new SpiritRig(body.Contents.rig, fire.Contents.tongues);
        }

        public SpiritRig Rig { get; }

        /// <summary>The sheets' name of the mask.</summary>
        public string Mask { get; }

        /// <summary>One part, with its hinge as the point it turns about.</summary>
        public Sprite this[string part] =>
            body.Sprites.TryGetValue(part, out Sprite sprite) || face.Sprites.TryGetValue(part, out sprite)
                ? sprite
                : fire.Sprites[part];

        public static string Name(MaskShape mask) => mask.ToString().ToLowerInvariant();

        public static string Name(FlameShape flame) => flame.ToString().ToLowerInvariant();

        public static string Name(FlameColour colour) => Colours[(int)colour];

        public static SpiritMotion Motion =>
            motion ??= JsonUtility.FromJson<SpiritMotion>(Resources.Load<TextAsset>(Folder + MotionFile).text);

        /// <summary>A material whose _Flash turns what it draws white, or a copy of the plain one if its shader is missing.</summary>
        public static Material NewMaterial(Material plain)
        {
            if (Shader != null)
                return new Material(Shader);
            Debug.LogError($"Resources/{Folder}Figure is missing, so hits do not flash.");
            return new Material(plain);
        }

        public static Shader Shader => shader != null ? shader : shader = Resources.Load<Shader>(Folder + "Figure");

        /// <summary>The pictures of somebody who looks like this, or nothing if any of them is missing.</summary>
        public static SpiritPictures For(Face look)
        {
            var key = (look.Mask, look.Flame, look.Colour);
            if (looks.TryGetValue(key, out SpiritPictures pictures))
                return pictures;

            string colour = Name(look.Colour);
            Sheet body = Load($"body-{Name(look.Mask)}-{colour}");
            Sheet face = Load($"face-{Name(look.Mask)}-{colour}");
            Sheet fire = Load($"fire-{Name(look.Flame)}-{colour}");
            if (body != null && face != null && fire != null)
                pictures = new SpiritPictures(look, body, face, fire);
            looks.Add(key, pictures);
            return pictures;
        }

        /// <summary>Whether this sheet is here. The first time it is asked for and missing, that is said as an error.</summary>
        public static bool Has(string sheet) => Load(sheet) != null;

        private static Sheet Load(string name)
        {
            if (sheets.TryGetValue(name, out Sheet sheet))
                return sheet;

            TextAsset list = Resources.Load<TextAsset>(Folder + name);
            Texture2D picture = Resources.Load<Texture2D>(Folder + name);
            if (Resources.Load<TextAsset>(Folder + MotionFile) == null || list == null || picture == null)
            {
                Debug.LogError($"No pictures of \"{name}\" in Resources/{Folder}. A plain shape is drawn instead.");
            }
            else
            {
                SpiritRig.Sheet contents = JsonUtility.FromJson<SpiritRig.Sheet>(list.text);
                sheet = new Sheet
                {
                    Contents = contents,
                    Sprites = PictureSheet.Cut(picture, contents.parts, contents.pixelsPerUnit, contents.height),
                };
            }
            sheets.Add(name, sheet);
            return sheet;
        }

        // Entering Play mode does not reset static fields.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastRun()
        {
            sheets.Clear();
            looks.Clear();
            motion = null;
            shader = null;
        }
    }
}
