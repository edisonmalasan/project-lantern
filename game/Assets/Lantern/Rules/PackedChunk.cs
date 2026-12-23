using System.IO;
using System.IO.Compression;

namespace Lantern.Rules
{
    /// <summary>
    /// How a Chunk is written down, for sending and for saving:
    /// version 1, width and height of the World, X and Y of the Chunk, then the Blocks, squeezed.
    /// </summary>
    internal static class PackedChunk
    {
        private const byte Version = 1;
        private const int BytesOfABlock = 5;

        public static byte[] Write(World world, Chunk chunk)
        {
            using var packed = new MemoryStream();
            using (var writer = new BinaryWriter(packed, System.Text.Encoding.UTF8, leaveOpen: true))
            {
                writer.Write(Version);
                writer.Write((ushort)world.Width);
                writer.Write((ushort)world.Height);
                writer.Write((ushort)chunk.X);
                writer.Write((ushort)chunk.Y);
            }
            using (var squeezed = new DeflateStream(packed, CompressionLevel.Fastest, leaveOpen: true))
            {
                // Each of the five bytes for all Blocks before the next one: long rows of the same number squeeze well.
                var bytes = new byte[Chunk.Size * Chunk.Size * BytesOfABlock];
                for (int i = 0; i < Chunk.Size * Chunk.Size; i++)
                {
                    Block block = world[SpotAt(chunk, i)];
                    bytes[i] = (byte)block.Kind;
                    bytes[i + 1024] = (byte)((ushort)block.Kind >> 8);
                    bytes[i + 2048] = (byte)block.Wall;
                    bytes[i + 3072] = (byte)((ushort)block.Wall >> 8);
                    bytes[i + 4096] = (byte)block.Shape;
                }
                squeezed.Write(bytes, 0, bytes.Length);
            }
            return packed.ToArray();
        }

        public static Chunk Read(World world, byte[] packed)
        {
            using var reader = new BinaryReader(new MemoryStream(packed));
            reader.ReadByte();
            reader.ReadUInt16();
            reader.ReadUInt16();
            var chunk = new Chunk(reader.ReadUInt16(), reader.ReadUInt16());
            using var squeezed = new DeflateStream(reader.BaseStream, CompressionMode.Decompress);
            using var all = new MemoryStream();
            squeezed.CopyTo(all);
            byte[] bytes = all.ToArray();
            for (int i = 0; i < Chunk.Size * Chunk.Size; i++)
                if (world.Contains(SpotAt(chunk, i)))
                    world[SpotAt(chunk, i)] = new Block(
                        (BlockKind)(bytes[i] | bytes[i + 1024] << 8),
                        (BlockShape)bytes[i + 4096],
                        (WallKind)(bytes[i + 2048] | bytes[i + 3072] << 8));
            return chunk;
        }

        private static Spot SpotAt(Chunk chunk, int i) =>
            new Spot(chunk.Corner.X + i % Chunk.Size, chunk.Corner.Y + i / Chunk.Size);
    }
}
