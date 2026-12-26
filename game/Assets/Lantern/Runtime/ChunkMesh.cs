using System;
using System.Collections.Generic;
using Lantern.Rules;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Lantern
{
    /// <summary>One renderer per occupied layer. The feet of a thing go behind the ground, including across Chunks.</summary>
    internal sealed class ChunkMesh : IDisposable
    {
        internal GameObject Root { get; }
        private readonly WorldLight light;
        private readonly Dictionary<int, MeshRenderer> layers = new();
        private readonly List<Mesh> owned = new();

        internal ChunkMesh(Chunk chunk, WorldLight light)
        {
            this.light = light;
            Root = new GameObject(chunk.ToString());
            Root.transform.position = new Vector3(chunk.Corner.X, chunk.Corner.Y, 0);
        }

        internal static Color Linear(uint rgba)
        {
            Color file = new Color32((byte)(rgba >> 24), (byte)(rgba >> 16), (byte)(rgba >> 8), (byte)rgba);
            return file.linear;
        }

        // Shared across every layer of every Chunk in this view. Mesh.Set... copies the lists.
        internal sealed class Buffer
        {
            private readonly List<Vector3> vertices = new();
            private readonly List<Color> colours = new();
            private readonly List<Vector2> light = new(), ground = new();
            private readonly List<int> triangles = new();

            internal bool Fill(List<LookShape> shapes, bool glows, bool wall, bool block)
            {
                vertices.Clear();
                colours.Clear();
                light.Clear();
                ground.Clear();
                triangles.Clear();
                foreach (LookShape shape in shapes)
                {
                    if (shape.Glows != glows)
                        continue;
                    int first = vertices.Count;
                    Color colour = Linear(shape.Colour);
                    var shade = new Vector2(wall ? Brightness.ForBackWalls : Brightness.ForBlocks, shape.IsBrown ? 1 : 0);
                    for (int i = 0; i < shape.Corners; i++)
                    {
                        var corner = shape.Corner(i);
                        vertices.Add(new Vector3(corner.X, corner.Y, 0));
                        colours.Add(colour);
                        light.Add(shade);
                        ground.Add(block ? Vector2.right : Vector2.zero);
                        if (i >= 2)
                        {
                            triangles.Add(first);
                            triangles.Add(first + i - 1);
                            triangles.Add(first + i);
                        }
                    }
                }
                return vertices.Count > 0;
            }

            internal void Write(Mesh mesh)
            {
                mesh.Clear();
                mesh.SetVertices(vertices);
                mesh.SetColors(colours);
                mesh.SetUVs(0, light);
                mesh.SetUVs(1, ground);
                mesh.SetTriangles(triangles, 0);
            }
        }

        internal void Draw(ChunkShapes shapes, Buffer buffer)
        {
            DrawLayer(shapes.Walls, -100, wall: true);
            DrawLayer(shapes.Behind, -80);
            DrawLayer(shapes.Objects, -70);
            DrawLayer(shapes.Blocks, -60, block: true);

            void DrawLayer(List<LookShape> parts, int order, bool wall = false, bool block = false)
            {
                DrawPart(parts, order, false, wall, block);
                DrawPart(parts, order + 1, true, wall, block);
            }

            void DrawPart(List<LookShape> parts, int order, bool glows, bool wall, bool block)
            {
                layers.TryGetValue(order, out MeshRenderer renderer);
                if (!buffer.Fill(parts, glows, wall, block))
                {
                    if (renderer != null)
                        renderer.enabled = false;
                    return;
                }
                if (renderer == null)
                {
                    var layer = new GameObject("Layer " + order);
                    layer.transform.SetParent(Root.transform, false);
                    var mesh = new Mesh { name = Root.name + " " + order };
                    owned.Add(mesh);
                    mesh.MarkDynamic();
                    layer.AddComponent<MeshFilter>().sharedMesh = mesh;
                    renderer = layer.AddComponent<MeshRenderer>();
                    renderer.sortingOrder = order;
                    renderer.sharedMaterial = glows ? light.Unlit : light.Lit;
                    layers.Add(order, renderer);
                }
                buffer.Write(renderer.GetComponent<MeshFilter>().sharedMesh);
                renderer.enabled = true;
            }
        }

        public void Dispose()
        {
            // During scene teardown the root can disappear before the player's component.
            if (Root != null)
            {
                Root.SetActive(false);
                Object.Destroy(Root);
            }
            foreach (Mesh mesh in owned)
                Object.Destroy(mesh);
            owned.Clear();
        }
    }
}
