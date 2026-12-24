using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>Every Chunk of a World as it was last packed, so that only those that changed are packed again.</summary>
    internal sealed class PackedWorld
    {
        public readonly World World;

        // By the number of the Chunk. Version 0: never packed.
        private readonly byte[][] chunks;
        private readonly int[] versions;

        // Memory of earlier copies, used again. Else the clean-up of it would stop the game for some milliseconds.
        // Taken while a World is copied and given back while it is packed: never both at once.
        private const int MostSpare = 1024;
        private readonly Stack<Block[]> spare = new Stack<Block[]>();

        public PackedWorld(World world)
        {
            World = world;
            chunks = new byte[world.ChunkCount][];
            versions = new int[world.ChunkCount];
        }

        public IReadOnlyList<byte[]> Chunks => chunks;

        public bool IsOld(int chunk) => versions[chunk] != World.VersionAt(chunk);

        public Block[] TakeSpare() => spare.Count > 0 ? spare.Pop() : new Block[Chunk.Size * Chunk.Size];

        public void GiveBack(Block[] blocks)
        {
            if (spare.Count < MostSpare)
                spare.Push(blocks);
        }

        public void Remember(int chunk, int version, byte[] packed)
        {
            chunks[chunk] = packed;
            versions[chunk] = version;
        }

        /// <summary>Packs all that changed, here and now.</summary>
        public void Renew()
        {
            var blocks = new Block[Chunk.Size * Chunk.Size];
            for (int i = 0; i < chunks.Length; i++)
                if (IsOld(i))
                {
                    World.CopyOut(i, blocks);
                    Remember(i, World.VersionAt(i), PackedChunk.Write(World, i, blocks));
                }
        }
    }

    /// <summary>
    /// A World as it was at one moment, taken a little at a time. The World goes on changing: before a Block changes
    /// in a Chunk that was not copied yet, the World lets it be copied as it was.
    /// </summary>
    internal sealed class WorldMoment
    {
        private readonly PackedWorld packed;
        private readonly bool[] isMissing;
        private readonly List<(int Chunk, int Version, Block[] Blocks)> copies = new List<(int, int, Block[])>();
        private int next;

        /// <summary>The moment is now.</summary>
        public WorldMoment(PackedWorld packed)
        {
            this.packed = packed;
            packed.World.Hold(this);
            isMissing = new bool[packed.World.ChunkCount];
            for (int i = 0; i < isMissing.Length; i++)
                if (packed.IsOld(i))
                {
                    isMissing[i] = true;
                    Left++;
                }
            LetGoIfWhole();
        }

        /// <summary>How many Chunks are still to be copied.</summary>
        public int Left { get; private set; }

        public void Copy(int most)
        {
            for (; most > 0 && Left > 0; next++)
                if (isMissing[next])
                {
                    Keep(next);
                    most--;
                }
        }

        /// <summary>The World says: this Chunk is about to change.</summary>
        public void Keep(int chunk)
        {
            if (!isMissing[chunk])
                return;
            Block[] blocks = packed.TakeSpare();
            packed.World.CopyOut(chunk, blocks);
            copies.Add((chunk, packed.World.VersionAt(chunk), blocks));
            isMissing[chunk] = false;
            Left--;
            LetGoIfWhole();
        }

        private void LetGoIfWhole()
        {
            if (Left == 0)
                packed.World.Hold(null);
        }

        /// <summary>On any thread, once nothing is left: it does not look at the World's Blocks.</summary>
        public PackedWorld Pack()
        {
            foreach ((int chunk, int version, Block[] blocks) in copies)
            {
                packed.Remember(chunk, version, PackedChunk.Write(packed.World, chunk, blocks));
                packed.GiveBack(blocks);
            }
            return packed;
        }
    }
}
