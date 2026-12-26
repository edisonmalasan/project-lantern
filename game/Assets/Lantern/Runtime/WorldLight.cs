using System;
using System.Collections.Generic;
using Lantern.Rules;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Lantern
{
    /// <summary>One linear texture per PC. Its origin is the lower left edge of the first cell.</summary>
    internal sealed class WorldLight : IDisposable
    {
        internal LightPicture Picture { get; }
        internal Texture2D Texture { get; private set; }
        internal Material Lit { get; }
        internal Material Unlit { get; }

        internal WorldLight(PlainLook look, World world, Func<Chunk, bool> has = null)
        {
            Picture = new LightPicture(world, has);
            Shader shader = Resources.Load<Shader>("WorldGround");
            Lit = new Material(shader) { name = "World light" };
            Lit.SetVector("_Day", Rgb(Brightness.Bright));
            Lit.SetVector("_Lamp", Rgb(Brightness.Lamp));
            Lit.SetVector("_Dark", Rgb(Brightness.Unlit));
            Lit.SetVector("_Brown", Rgb(Brightness.UnlitBrown));
            Lit.SetVector("_Ink", ChunkMesh.Linear(look.DeepInk));
            // Ordinary vertex colour, without the sprite-specific transforms of a SpriteRenderer.
            Unlit = new Material(shader) { name = "Own light" };
            Unlit.EnableKeyword("OWN_LIGHT");
        }

        private static Vector4 Rgb((float R, float G, float B) colour) =>
            new Vector4(colour.R, colour.G, colour.B, 1);

        internal bool Update(Picture view, IReadOnlyList<ShiningPlayer> players, IEnumerable<LightSource> lamps)
        {
            var change = Picture.Update(view, players, lamps, Rules.Light.DaylightInTheBright);
            if (change.Width == 0)
                return false;

            int width = Picture.Width, height = Picture.Height;
            if (Texture == null || Texture.width != width || Texture.height != height)
            {
                if (Texture != null)
                    Object.Destroy(Texture);
                Texture = new Texture2D(width, height, TextureFormat.RGB24, false, true)
                {
                    name = "Day, lamp, depth",
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp
                };
                Lit.SetTexture("_Cells", Texture);
            }
            Spot corner = Picture.Corner;
            Lit.SetVector("_Area", new Vector4(corner.X, corner.Y, 1f / width, 1f / height));
            // Write only the changed rows of the CPU copy. Apply uploads the small texture as a whole.
            var pixels = Texture.GetPixelData<byte>(0);
            int left = change.Corner.X - corner.X, bottom = change.Corner.Y - corner.Y;
            for (int y = bottom; y < bottom + change.Height; y++)
            {
                int first = (y * width + left) * 3;
                int end = first + change.Width * 3;
                for (int i = first; i < end; i++)
                    pixels[i] = Picture.Cells[i];
            }
            Texture.Apply(false, false);
            return true;
        }

        public void Dispose()
        {
            Object.Destroy(Lit);
            Object.Destroy(Unlit);
            if (Texture != null)
                Object.Destroy(Texture);
        }
    }
}
