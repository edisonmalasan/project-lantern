using System;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// How a bag is written down, for sending and for saving: the letter B, version 1, how many places are used, those
    /// places, and a check number. Characters are saved this way. To change it, write version 2 and go on reading
    /// version 1.
    /// </summary>
    internal static class PackedBag
    {
        private const byte Mark = (byte)'B', Version = 1;
        private const int CheckBytes = 4;

        public static byte[] Write(Bag bag)
        {
            using var packed = new MemoryStream();
            using var writer = new BinaryWriter(packed);
            int[] used = Enumerable.Range(0, Bag.Places).Where(place => !bag[place].IsNothing).ToArray();
            writer.Write(Mark);
            writer.Write(Version);
            writer.Write((byte)used.Length);
            foreach (int place in used)
            {
                writer.Write((byte)place);
                writer.Write((byte)(bag.IsFavourite(place) ? 1 : 0));
                writer.Write((ushort)bag[place].Count);
                Write(writer, bag[place].Thing);
            }
            writer.Write(CheckNumber(packed.ToArray(), (int)packed.Length));
            return packed.ToArray();
        }

        private static void Write(BinaryWriter writer, Thing thing)
        {
            writer.Write((ushort)thing.Kind);
            writer.Write((byte)thing.Stage);
            writer.Write((byte)thing.Tuning);
            writer.Write(thing.Colour);
            writer.Write((byte)thing.Parts.Count);
            foreach (Thing part in thing.Parts)
                Write(writer, part);
        }

        /// <summary>A new bag, so that a bad one changes nothing.</summary>
        public static Bag Read(byte[] packed)
        {
            if (packed == null)
                throw new ArgumentNullException(nameof(packed));
            int length = packed.Length - CheckBytes;
            if (length < 0 || BitConverter.ToUInt32(packed, length) != CheckNumber(packed, length))
                throw new InvalidDataException("This bag is damaged.");

            using var reader = new BinaryReader(new MemoryStream(packed, 0, length));
            try
            {
                if (reader.ReadByte() != Mark)
                    throw new InvalidDataException("This is not a bag.");
                byte version = reader.ReadByte();
                if (version != Version)
                    throw new InvalidDataException($"This bag is written in version {version}. This game reads {Version}.");

                var bag = new Bag();
                int last = 0;
                for (int left = reader.ReadByte(); left > 0; left--)
                {
                    int place = reader.ReadByte(), favourite = reader.ReadByte(), count = reader.ReadUInt16();
                    if (place <= last || favourite > 1)
                        throw new InvalidDataException($"This bag has a place this game does not know: {place}, mark {favourite}.");
                    int partsLeft = Thing.MostPartsInAll;
                    bag.Put(place, new Stack(ReadThing(reader, 0, ref partsLeft), count), favourite == 1);
                    last = place;
                }
                if (reader.BaseStream.Position != length)
                    throw new InvalidDataException("This bag has more in it than it says.");
                return bag;
            }
            // Stack, Thing and Bag refuse what cannot be. Here that means: made by another game.
            catch (Exception wrong) when (wrong is ArgumentException or EndOfStreamException)
            {
                throw new InvalidDataException("This bag has something this game does not know: " + wrong.Message, wrong);
            }
        }

        private static Thing ReadThing(BinaryReader reader, int joins, ref int partsLeft)
        {
            if (joins > Thing.MostJoins)
                throw new InvalidDataException("This bag has a thing joined too often.");
            var kind = (ItemKind)reader.ReadUInt16();
            byte stage = reader.ReadByte();
            var tuning = (Tuning)reader.ReadByte();
            byte colour = reader.ReadByte(), parts = reader.ReadByte();
            if (stage == 0)
                throw new InvalidDataException("This bag has a thing of stage 0.");
            // Counted before anything is made of them, or a forged bag could fill the memory of the Host.
            partsLeft -= parts;
            if (partsLeft < 0)
                throw new InvalidDataException("This bag has a thing with too many parts.");
            var read = new Thing[parts];
            for (int i = 0; i < parts; i++)
                read[i] = ReadThing(reader, joins + 1, ref partsLeft);
            return new Thing(kind, stage, tuning, colour, read);
        }

        /// <summary>FNV-1a, as in PackedChunk. It finds damage, not cheating.</summary>
        private static uint CheckNumber(byte[] bytes, int count)
        {
            uint number = 2166136261;
            for (int i = 0; i < count; i++)
                number = unchecked((number ^ bytes[i]) * 16777619);
            return number;
        }
    }
}
