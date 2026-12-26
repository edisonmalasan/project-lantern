using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed class ChunkViews
    {
        public ChunkViews(World world, WorldObjects objects, Func<Chunk, bool> has = null) { }
        public IReadOnlyCollection<Chunk> Made => Array.Empty<Chunk>();
        public void Look(Picture picture, int most, List<Chunk> draw, List<Chunk> free) { }
    }
}
