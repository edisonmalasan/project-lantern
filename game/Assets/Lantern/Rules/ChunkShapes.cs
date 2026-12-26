using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public readonly struct LookShape
    {
        public readonly int Corners;
        public readonly uint Colour;
        public readonly bool Glows;
        public (float X, float Y) Corner(int i) => throw new NotImplementedException();
    }

    public sealed class ChunkShapes
    {
        public readonly List<LookShape> Walls = new List<LookShape>(), Behind = new List<LookShape>(),
            Blocks = new List<LookShape>(), Front = new List<LookShape>();

        public IEnumerable<LookShape> All => Walls;
    }

    public sealed class ChunkPainter
    {
        public ChunkPainter(PlainLook look, World world, WorldObjects objects, Func<Chunk, bool> has = null) { }
        public void Paint(Chunk chunk, ChunkShapes into) { }
    }
}
