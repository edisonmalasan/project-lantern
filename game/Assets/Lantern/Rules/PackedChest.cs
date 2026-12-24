using System;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// How a chest is written down, for sending and for saving: the letter C, version 1, whether it is "not for
    /// crafting", how many places are used, those places, and a check number. A thing is written as in a bag. Worlds
    /// are saved this way. To change it, write version 2 and go on reading version 1.
    /// </summary>
    internal static class PackedChest
    {
        private const byte Mark = (byte)'C', Version = 1;
        private const int CheckBytes = 4;

        public static byte[] Write(Chest chest)
        {
            using var packed = new MemoryStream();
            using var writer = new BinaryWriter(packed);
            int[] used = Enumerable.Range(0, Chest.Places).Where(place => !chest[place].IsNothing).ToArray();
            writer.Write(Mark);
            writer.Write(Version);
            writer.Write((byte)(chest.NotForCrafting ? 1 : 0));
            writer.Write((byte)used.Length);
            foreach (int place in used)
            {
                writer.Write((byte)place);
                writer.Write((ushort)chest[place].Count);
                PackedBag.Write(writer, chest[place].Thing);
            }
            writer.Write(PackedBag.CheckNumber(packed.ToArray(), (int)packed.Length));
            return packed.ToArray();
        }

        /// <summary>A new chest, so that a bad one changes nothing.</summary>
        public static Chest Read(byte[] packed)
        {
            if (packed == null)
                throw new ArgumentNullException(nameof(packed));
            int length = packed.Length - CheckBytes;
            if (length < 0 || BitConverter.ToUInt32(packed, length) != PackedBag.CheckNumber(packed, length))
                throw new InvalidDataException("This chest is damaged.");

            using var reader = new BinaryReader(new MemoryStream(packed, 0, length));
            try
            {
                if (reader.ReadByte() != Mark)
                    throw new InvalidDataException("This is not a chest.");
                byte version = reader.ReadByte();
                if (version != Version)
                    throw new InvalidDataException($"This chest is written in version {version}. This game reads {Version}.");
                byte notForCrafting = reader.ReadByte();
                if (notForCrafting > 1)
                    throw new InvalidDataException($"This chest has a mark this game does not know: {notForCrafting}.");

                var chest = new Chest();
                chest.SetNotForCrafting(notForCrafting == 1);
                int last = -1;
                for (int left = reader.ReadByte(); left > 0; left--)
                {
                    int place = reader.ReadByte(), count = reader.ReadUInt16();
                    // Each place once, in order, so there are never more than a chest has.
                    if (place <= last)
                        throw new InvalidDataException($"This chest has place {place} after place {last}.");
                    int partsLeft = Thing.MostPartsInAll;
                    chest.Put(place, new Stack(PackedBag.ReadThing(reader, ref partsLeft), count));
                    last = place;
                }
                if (reader.BaseStream.Position != length)
                    throw new InvalidDataException("This chest has more in it than it says.");
                return chest;
            }
            // Stack, Thing and Chest refuse what cannot be. Here that means: made by another game.
            catch (Exception wrong) when (wrong is ArgumentException or EndOfStreamException)
            {
                throw new InvalidDataException("This chest has something this game does not know: " + wrong.Message, wrong);
            }
        }
    }
}
