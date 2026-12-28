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
            writer.Write(PackedBag.CheckNumber(packed.GetBuffer(), (int)packed.Length));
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

        /// <summary>Bytes of their own inside something: how many, and they.</summary>
        public static void WritePart(BinaryWriter writer, byte[] part)
        {
            writer.Write(part.Length);
            writer.Write(part);
        }

        /// <summary>Every length that was read from bytes is asked about here before anything is made of it.</summary>
        public static byte[] ReadPart(BinaryReader reader)
        {
            int length = reader.ReadInt32();
            // Asked first, or a forged character could fill the memory of the Host.
            if (length < 0 || length > reader.BaseStream.Length - reader.BaseStream.Position)
                throw new EndOfStreamException("A part of it is longer than what is there.");
            return reader.ReadBytes(length);
        }

        /// <summary>How many of something follow. Never fewer than none.</summary>
        public static int ReadCount(BinaryReader reader)
        {
            int count = reader.ReadInt32();
            return count >= 0 ? count : throw new InvalidDataException($"There cannot be {count} of them.");
        }

        /// <summary>What BinaryWriter wrote of a bool: 1 or 0. BinaryReader takes every other byte for a yes.</summary>
        public static bool ReadYesOrNo(BinaryReader reader)
        {
            byte read = reader.ReadByte();
            return read <= 1 ? read == 1 : throw new InvalidDataException($"{read} is neither yes nor no.");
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
