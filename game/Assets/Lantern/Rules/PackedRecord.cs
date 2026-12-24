using System;
using System.IO;

namespace Lantern.Rules
{
    /// <summary>
    /// The frame of a small record: a letter for what it is, version 1, what it holds, and a check number. To change
    /// what one holds, write version 2 and go on reading version 1.
    /// </summary>
    internal static class PackedRecord
    {
        private const byte Version = 1;
        private const int CheckBytes = 4;

        public static byte[] Write(char mark, Action<BinaryWriter> holds)
        {
            using var packed = new MemoryStream();
            using var writer = new BinaryWriter(packed);
            writer.Write((byte)mark);
            writer.Write(Version);
            holds(writer);
            writer.Write(PackedBag.CheckNumber(packed.ToArray(), (int)packed.Length));
            return packed.ToArray();
        }

        /// <summary>
        /// Gives what was read, or throws InvalidDataException. Whoever reads only puts it in place afterwards, so that
        /// a bad record changes nothing.
        /// </summary>
        public static T Read<T>(byte[] packed, char mark, Func<BinaryReader, T> holds)
        {
            if (packed == null)
                throw new ArgumentNullException(nameof(packed));
            int length = packed.Length - CheckBytes;
            if (length < 0 || BitConverter.ToUInt32(packed, length) != PackedBag.CheckNumber(packed, length))
                throw new InvalidDataException("This record is damaged.");

            using var reader = new BinaryReader(new MemoryStream(packed, 0, length));
            T read;
            try
            {
                if (reader.ReadByte() != (byte)mark || reader.ReadByte() != Version)
                    throw new InvalidDataException($"This is no record of '{mark}' that this game reads.");
                read = holds(reader);
            }
            catch (Exception wrong) when (wrong is ArgumentException or EndOfStreamException)
            {
                throw new InvalidDataException("This record has something this game does not know: " + wrong.Message, wrong);
            }
            if (reader.BaseStream.Position != length)
                throw new InvalidDataException("There is more in this record than it says.");
            return read;
        }

        /// <summary>Somebody, or some World, and a Spot.</summary>
        public static void Write(BinaryWriter writer, Guid id, Spot spot)
        {
            writer.Write(id.ToByteArray());
            writer.Write(spot.X);
            writer.Write(spot.Y);
        }

        public static (Guid, Spot) ReadPlace(BinaryReader reader) =>
            (new Guid(reader.ReadBytes(16)), new Spot(reader.ReadInt32(), reader.ReadInt32()));
    }
}
