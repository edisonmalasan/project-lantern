using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Lantern.Rules
{
    /// <summary>
    /// How a Chunk is written down, for sending and for saving:
    /// version, World size, Chunk coordinates, compressed rows and check number.
    /// Version 2 adds Block and wall paint after the six rows of version 1. Liquids will be version 3.
    /// </summary>
    internal static class PackedChunk
    {
        internal const byte Version = 2;
        private const int Spots = Chunk.Size * Chunk.Size;
        private const int CheckBytes = 4;

        /// <summary>No packed Chunk is shorter: what stands before the Blocks, and the check number.</summary>
        public const int FewestBytes = 9 + CheckBytes;

        /// <summary>Of the World it needs only the size, so it may work on any thread.</summary>
        public static byte[] Write(World world, int index, Block[] blocks)
        {
            Chunk chunk = world.ChunkAt(index);
            using var packed = new MemoryStream();
            using (var writer = new BinaryWriter(packed, Encoding.UTF8, leaveOpen: true))
            {
                writer.Write(Version);
                writer.Write((ushort)world.Width);
                writer.Write((ushort)world.Height);
                writer.Write((ushort)chunk.X);
                writer.Write((ushort)chunk.Y);
            }

            // One byte of every Block, then the next byte of every Block: long rows of one number squeeze well.
            var plain = new byte[Spots * 8];
            for (int i = 0; i < Spots; i++)
            {
                Block block = blocks[i];
                plain[i] = (byte)block.Kind;
                plain[i + Spots] = (byte)((ushort)block.Kind >> 8);
                plain[i + Spots * 2] = (byte)block.Wall;
                plain[i + Spots * 3] = (byte)((ushort)block.Wall >> 8);
                plain[i + Spots * 4] = (byte)block.Shape;
                plain[i + Spots * 5] = block.Marks;
                plain[i + Spots * 6] = block.Paint;
                plain[i + Spots * 7] = block.WallPaint;
            }
            using (var squeezer = new DeflateStream(packed, CompressionLevel.Fastest, leaveOpen: true))
                squeezer.Write(plain, 0, plain.Length);

            packed.Write(BitConverter.GetBytes(CheckNumber(packed.GetBuffer(), (int)packed.Length)), 0, CheckBytes);
            return packed.ToArray();
        }

        public static Chunk Read(World world, byte[] packed, Chunk? only = null)
        {
            if (packed == null)
                throw new ArgumentNullException(nameof(packed));
            int length = packed.Length - CheckBytes;
            if (length < FewestBytes - CheckBytes || BitConverter.ToUInt32(packed, length) != CheckNumber(packed, length))
                throw new InvalidDataException("This Chunk is damaged.");

            using var reader = new BinaryReader(new MemoryStream(packed, 0, length));
            byte version = reader.ReadByte();
            if (version != 1 && version != Version)
                throw new InvalidDataException($"Unknown Chunk version {version}.");
            int width = reader.ReadUInt16(), height = reader.ReadUInt16();
            if (width != world.Width || height != world.Height)
                throw new InvalidDataException($"This Chunk is of a World of {width} x {height}, not {world.Width} x {world.Height}.");
            var chunk = new Chunk(reader.ReadUInt16(), reader.ReadUInt16());
            if (!world.Contains(chunk.Corner))
                throw new InvalidDataException($"{chunk} is outside the World.");
            if (only is Chunk wanted && chunk != wanted)
                throw new InvalidDataException($"This is {chunk}, not {wanted}.");

            // Everything is read and checked before the World is touched.
            Block[] blocks = ReadBlocks(reader.BaseStream, version == Version);
            for (int i = 0; i < Spots; i++)
                if (world.Contains(SpotAt(chunk, i)))
                    world[SpotAt(chunk, i)] = blocks[i];
            return chunk;
        }

        private static Block[] ReadBlocks(Stream squeezed, bool hasPaint)
        {
            var plain = new byte[Spots * (hasPaint ? 8 : 6)];
            using (var opener = new DeflateStream(squeezed, CompressionMode.Decompress))
            {
                int have = 0, more;
                while (have < plain.Length && (more = opener.Read(plain, have, plain.Length - have)) > 0)
                    have += more;
                if (have < plain.Length || opener.ReadByte() >= 0)
                    throw new InvalidDataException("This Chunk has the wrong number of Blocks.");
            }

            var blocks = new Block[Spots];
            for (int i = 0; i < Spots; i++)
            {
                var kind = (BlockKind)(plain[i] | plain[i + Spots] << 8);
                var wall = (WallKind)(plain[i + Spots * 2] | plain[i + Spots * 3] << 8);
                var shape = (BlockShape)plain[i + Spots * 4];
                byte marks = plain[i + Spots * 5];
                if (!BlockType.IsKnown(kind) || wall > Block.NewestWall || shape > Block.NewestShape || marks > Block.EveryMark)
                    throw new InvalidDataException($"This Chunk has a Block this game does not know: {kind} {shape}, wall {wall}, marks {marks}.");
                byte paint = hasPaint ? plain[i + Spots * 6] : (byte)0;
                byte wallPaint = hasPaint ? plain[i + Spots * 7] : (byte)0;
                if (paint > Block.LastColour || wallPaint > Block.LastColour)
                    throw new InvalidDataException("Unknown paint in a Chunk.");
                blocks[i] = new Block(kind, shape, wall, marks, paint, wallPaint);
            }
            return blocks;
        }

        private static Spot SpotAt(Chunk chunk, int i) =>
            new Spot(chunk.Corner.X + i % Chunk.Size, chunk.Corner.Y + i / Chunk.Size);

        /// <summary>FNV-1a. Any one changed byte gives another number. It finds damage, not cheating.</summary>
        private static uint CheckNumber(byte[] bytes, int count)
        {
            uint number = 2166136261;
            for (int i = 0; i < count; i++)
                number = unchecked((number ^ bytes[i]) * 16777619);
            return number;
        }
    }
}
