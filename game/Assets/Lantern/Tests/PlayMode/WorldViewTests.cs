using System.Collections;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Lantern.Tests
{
    public sealed class WorldViewTests
    {
        private PlainLook look;
        private World world;
        private WorldObjects objects;
        private WorldLight light;
        private ChunkMesh mesh;

        [SetUp]
        public void Open()
        {
            look = PlainLook.Read(Resources.Load<TextAsset>("PlainBlocks").text);
            world = new World(96, 96);
            objects = new WorldObjects(world);
            light = new WorldLight(look, world);
        }

        [UnityTearDown]
        public IEnumerator Close()
        {
            mesh?.Dispose();
            light?.Dispose();
            yield return null;
        }

        [UnityTest]
        public IEnumerator OneMeshPerLayerAndTheFlameKeepsItsOwnLight()
        {
            var chunk = new Chunk(1, 1);
            world[new Spot(35, 35)] = new Block(BlockKind.Stone, BlockShape.RisesLeft, WallKind.BuiltTimber);
            objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(36, 35)));
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(40, 35), 4));
            var shapes = new ChunkShapes();
            new ChunkPainter(look, world, objects).Paint(chunk, shapes);
            mesh = new ChunkMesh(chunk, light);
            var buffer = new ChunkMesh.Buffer();
            mesh.Draw(shapes, buffer);
            Assert.AreEqual(new Vector3(32, 32, 0), mesh.Root.transform.position);
            MeshRenderer[] layers = mesh.Root.GetComponentsInChildren<MeshRenderer>();
            CollectionAssert.AreEquivalent(new[] { -100, -80, -70, -69, -60 }, layers.Select(layer => layer.sortingOrder));
            Assert.AreEqual(shapes.All.Sum(shape => shape.Corners), layers.Sum(layer => layer.GetComponent<MeshFilter>().sharedMesh.vertexCount));
            MeshRenderer flame = layers.Single(layer => layer.sortingOrder == -69);
            Assert.AreSame(light.Unlit, flame.sharedMaterial);
            Assert.AreEqual(3, flame.GetComponent<MeshFilter>().sharedMesh.vertexCount);
            Assert.IsTrue(layers.Where(layer => layer != flame).All(layer => layer.sharedMaterial == light.Lit));
            Mesh wall = layers.Single(layer => layer.sortingOrder == -100).GetComponent<MeshFilter>().sharedMesh;
            Assert.AreEqual(Brightness.ForBackWalls, wall.uv[0].x);
            Assert.AreEqual(1f, wall.uv[0].y);
            Assert.AreEqual(0, wall.uv2[0].x);
            Mesh ground = layers.Single(layer => layer.sortingOrder == -60).GetComponent<MeshFilter>().sharedMesh;
            Assert.AreEqual(Brightness.ForBlocks, ground.uv[0].x);
            Assert.AreEqual(0, ground.uv[0].y);
            Assert.AreEqual(1, ground.uv2[0].x);
            Assert.AreEqual(ChunkMesh.Linear(shapes.Blocks[0].Colour), ground.colors[0]);
            foreach (var layer in layers)
            {
                Mesh drawn = layer.GetComponent<MeshFilter>().sharedMesh;
                Vector3[] vertices = drawn.vertices;
                int[] indices = drawn.triangles;
                for (int i = 0; i < indices.Length; i += 3)
                {
                    Vector3 a = vertices[indices[i]];
                    Assert.Less(Vector3.Cross(vertices[indices[i + 1]] - a, vertices[indices[i + 2]] - a).z, 0f);
                }
            }
            shapes.Clear();
            mesh.Draw(shapes, buffer);
            Assert.IsTrue(layers.All(layer => !layer.enabled));
            mesh.Draw(new ChunkShapes(), buffer);
            mesh.Dispose();
            mesh = null;
            yield return null;
            Assert.IsTrue(wall == null && ground == null);
        }

        [Test]
        public void LightHasThreeLinearChannelsAndNoSecondUploadWhileStill()
        {
            var view = new Picture(48, 48);
            var friends = new[] { new ShiningPlayer(7, new Body(49, 48, 0.8f, 0.8f), 4, Vitals.MostLight) };
            var lamps = LightPicture.Lamps(world, objects);
            Assert.IsTrue(light.Update(view, friends, lamps));
            Texture2D texture = light.Texture;
            Assert.IsTrue(light.Lit.shader.isSupported);
            Assert.AreEqual(FilterMode.Bilinear, texture.filterMode);
            Assert.AreEqual(TextureWrapMode.Clamp, texture.wrapMode);
            Assert.AreEqual(1, texture.mipmapCount);
            Assert.AreSame(texture, light.Lit.GetTexture("_Cells"));
            Assert.IsFalse(light.Update(view, friends, lamps));
            world[new Spot(49, 51)] = new Block(BlockKind.Stone);
            Assert.IsTrue(light.Update(view, friends, lamps));
            Assert.AreSame(texture, light.Texture);
            CheckLight(view);
            view = new Picture(72, 48);
            Assert.IsTrue(light.Update(view, friends, lamps));
            CheckLight(view);
        }

        private void CheckLight(Picture view)
        {
            LightPicture picture = light.Picture;
            Vector4 area = light.Lit.GetVector("_Area");
            Assert.AreEqual(new Vector4(picture.Corner.X, picture.Corner.Y, 1f / picture.Width, 1f / picture.Height), area);
            Assert.Less(area.x, view.X - view.Width / 2);
            Assert.Less(area.y, view.Y - view.Height / 2);
            CollectionAssert.AreEqual(picture.Cells.Take(picture.Width * picture.Height * 3),
                light.Texture.GetRawTextureData());
        }

        [UnityTest]
        public IEnumerator TheCentreOfAStoneUsesTheSameLightAsTheRules()
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                Assert.Ignore("This check needs a graphics device.");

            var at = new Spot(48, 48);
            var chunk = Chunk.Of(at);
            world[at] = new Block(BlockKind.Stone);
            var shapes = new ChunkShapes();
            new ChunkPainter(look, world, objects).Paint(chunk, shapes);
            mesh = new ChunkMesh(chunk, light);
            mesh.Draw(shapes, new ChunkMesh.Buffer());
            light.Update(new Picture(48.5f, 48.5f), System.Array.Empty<ShiningPlayer>(),
                new[] { LightSource.Lamp(new Spot(51, 48)) });
            var cell = light.Picture[at];
            var multiplier = Brightness.Of(cell.Day / 255f, cell.Lamp / 255f, Brightness.ForBlocks, false, 0);
            Color stone = ChunkMesh.Linear(shapes.Blocks[0].Colour);
            var target = new RenderTexture(33, 33, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            var pixel = new Texture2D(1, 1, TextureFormat.RGBA32, false, true);
            var eye = new GameObject("Stone check").AddComponent<Camera>();
            try
            {
                eye.transform.position = new Vector3(48.5f, 48.5f, -10f);
                eye.orthographic = true;
                eye.orthographicSize = 0.5f;
                eye.allowMSAA = false;
                eye.clearFlags = CameraClearFlags.SolidColor;
                eye.backgroundColor = Color.magenta;
                eye.targetTexture = target;
                yield return null;
                yield return null;
                RenderTexture before = RenderTexture.active;
                try
                {
                    RenderTexture.active = target;
                    pixel.ReadPixels(new Rect(16, 16, 1, 1), 0, 0, false);
                }
                finally
                {
                    RenderTexture.active = before;
                }
                Color seen = pixel.GetPixel(0, 0);
                Assert.AreEqual(stone.r * multiplier.Red, seen.r, 2f / 255);
                Assert.AreEqual(stone.g * multiplier.Green, seen.g, 2f / 255);
                Assert.AreEqual(stone.b * multiplier.Blue, seen.b, 2f / 255);
            }
            finally
            {
                eye.targetTexture = null;
                Object.Destroy(eye.gameObject);
                Object.Destroy(pixel);
                Object.Destroy(target);
            }
        }

        [Test]
        public void FileColoursAreConvertedToLinearLightWithoutChangingAlpha()
        {
            Color c = ChunkMesh.Linear(0x8080807fu);
            Assert.AreEqual(0.216f, c.r, 0.001f);
            Assert.AreEqual(127f / 255, c.a, 0.0001f);
        }
    }
}
