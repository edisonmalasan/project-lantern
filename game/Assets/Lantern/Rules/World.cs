using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Every Block of one World, as plain numbers: six bytes each. The Host's World is the true one; a Guest has
    /// their own copy. It knows what is where, not who may change it.
    /// Use it from one thread.
    /// </summary>
    public sealed class World
    {
        /// <summary>240 MB. The largest World we plan, 5000 x 1200, has 6 million.</summary>
        private const int MostBlocks = 40_000_000;

        public readonly int Width, Height;

        private readonly int chunksWide, chunksHigh;
        private readonly Block[] blocks;
        private readonly int[] versions;

        /// <summary>A World full of air.</summary>
        public World(int width, int height)
        {
            if (width < 1 || width > ushort.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(width), width, "A World is 1 to 65535 Blocks wide.");
            if (height < 1 || height > ushort.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(height), height, "A World is 1 to 65535 Blocks high.");
            if ((long)width * height > MostBlocks)
                throw new ArgumentOutOfRangeException(nameof(height), height, $"A World has at most {MostBlocks} Blocks, and {width} x {height} is more.");

            Width = width;
            Height = height;
            blocks = new Block[width * height];
            Chunk last = Chunk.Of(new Spot(width - 1, height - 1));
            chunksWide = last.X + 1;
            chunksHigh = last.Y + 1;
            versions = new int[chunksWide * chunksHigh];
            Array.Fill(versions, 1);
        }

        public bool Contains(Spot spot) => spot.X >= 0 && spot.X < Width && spot.Y >= 0 && spot.Y < Height;

        /// <summary>
        /// What is at a Spot. Reading outside the World gives Frame, so nobody has to look at the edges first.
        /// Writing there throws: ask Contains before using a Spot that came from another PC.
        /// </summary>
        public Block this[Spot spot]
        {
            get => Contains(spot) ? blocks[IndexOf(spot)] : new Block(BlockKind.Frame);
            set
            {
                if (!Contains(spot))
                    throw new ArgumentOutOfRangeException(nameof(spot), spot, "Outside the World.");
                int index = IndexOf(spot);
                if (blocks[index] == value)
                    return;
                blocks[index] = value;
                versions[IndexOf(Chunk.Of(spot))]++;
            }
        }

        /// <summary>Every Chunk, those at the right and top edges too, which may be only partly inside.</summary>
        public IEnumerable<Chunk> Chunks
        {
            get
            {
                for (int y = 0; y < chunksHigh; y++)
                    for (int x = 0; x < chunksWide; x++)
                        yield return new Chunk(x, y);
            }
        }

        /// <summary>
        /// A number above 0 that changes whenever anything in the Chunk does. Colliders, pictures, light and saving
        /// each remember the last one they worked with, and work again when it is another.
        /// </summary>
        public int VersionOf(Chunk chunk) => versions[IndexOf(chunk)];

        /// <summary>
        /// The Chunk as bytes, to be sent to a Guest or written to a file. They hold their own place, so they cannot
        /// be unpacked at a wrong one.
        /// </summary>
        public byte[] Pack(Chunk chunk)
        {
            IndexOf(chunk); // Throws outside the World, where the place would be written down as another one's.
            return PackedChunk.Write(this, chunk);
        }

        /// <summary>
        /// Puts a packed Chunk in its place and says which it was. Throws InvalidDataException, and changes nothing,
        /// if the bytes are damaged, belong to a World of another size or were made by a newer game.
        /// </summary>
        public Chunk Unpack(byte[] packed) => PackedChunk.Read(this, packed);

        /// <summary>The same, and refused in the same way too if the bytes are of another Chunk than this.</summary>
        public void Unpack(byte[] packed, Chunk chunk) => PackedChunk.Read(this, packed, chunk);

        private int IndexOf(Spot spot) => spot.Y * Width + spot.X;

        private int IndexOf(Chunk chunk) => chunk.X >= 0 && chunk.X < chunksWide && chunk.Y >= 0 && chunk.Y < chunksHigh
            ? chunk.Y * chunksWide + chunk.X
            : throw new ArgumentOutOfRangeException(nameof(chunk), chunk, "Outside the World.");
    }
}
