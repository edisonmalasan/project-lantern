using System;
using System.IO;

namespace Lantern.Rules
{
    /// <summary>
    /// What a Guest gets of one Chunk, in one piece: how many bytes its Blocks are, its Blocks, and its objects. So
    /// neither is ever there without the other. It is only sent, never saved.
    /// </summary>
    internal static class SentChunk
    {
        private const int LengthBytes = 4;

        public static byte[] Join(byte[] blocks, byte[] objects)
        {
            var joined = new byte[LengthBytes + blocks.Length + objects.Length];
            BitConverter.GetBytes(blocks.Length).CopyTo(joined, 0);
            blocks.CopyTo(joined, LengthBytes);
            objects.CopyTo(joined, LengthBytes + blocks.Length);
            return joined;
        }

        /// <summary>Throws InvalidDataException if it cannot be two parts. Whether they are whole, each part knows itself.</summary>
        public static (byte[] Blocks, byte[] Objects) Split(byte[] joined)
        {
            if (joined == null)
                throw new ArgumentNullException(nameof(joined));
            int length = joined.Length < LengthBytes ? -1 : BitConverter.ToInt32(joined, 0);
            if (length < 0 || length > joined.Length - LengthBytes)
                throw new InvalidDataException("This is not a Chunk with its objects.");
            var blocks = new byte[length];
            var objects = new byte[joined.Length - LengthBytes - length];
            Array.Copy(joined, LengthBytes, blocks, 0, length);
            Array.Copy(joined, LengthBytes + length, objects, 0, objects.Length);
            return (blocks, objects);
        }
    }
}
