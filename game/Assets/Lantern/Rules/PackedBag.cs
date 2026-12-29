using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// B, version, used places, open Accessory count and hidden bits, worn things with their places, check number.
    /// Versions 1–3 have no Accessory places. Version 2 has only tools and version 1 gets the first tools.
    /// </summary>
    internal static class PackedBag
    {
        private const byte Mark = (byte)'B', Version = 4;
        private const int CheckBytes = 4;

        public static byte[] Write(Bag bag, bool forDisk = false)
        {
            using var packed = new MemoryStream();
            using var writer = new BinaryWriter(packed);
            int[] used = Enumerable.Range(0, Bag.Places).Where(place => !bag[place].IsNothing
                && (!forDisk || !Item.IsBun(bag[place].Kind))).ToArray();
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
            writer.Write((byte)bag.AccessoryPlaces);
            writer.Write(bag.HiddenAccessories);
            writer.Write((byte)bag.Gear.Count);
            foreach (KeyValuePair<WearPlace, Thing> one in bag.Gear)
            {
                writer.Write((byte)one.Key.Kind);
                writer.Write((byte)one.Key.Number);
                Write(writer, one.Value);
            }
            writer.Write(CheckNumber(packed.ToArray(), (int)packed.Length));
            return packed.ToArray();
        }

        internal static void Write(BinaryWriter writer, Thing thing)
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
                if (version == 0 || version > Version)
                    throw new InvalidDataException($"This bag is written in version {version}. This game reads up to {Version}.");

                var bag = new Bag();
                int last = 0;
                for (int left = reader.ReadByte(); left > 0; left--)
                {
                    int place = reader.ReadByte(), favourite = reader.ReadByte(), count = reader.ReadUInt16();
                    if (place <= last || favourite > 1)
                        throw new InvalidDataException($"This bag has a place this game does not know: {place}, mark {favourite}.");
                    int partsLeft = Thing.MostPartsInAll;
                    bag.Put(place, new Stack(ReadThing(reader, ref partsLeft), count), favourite == 1);
                    last = place;
                }
                if (version >= 4)
                {
                    int count = reader.ReadByte(), hidden = reader.ReadByte();
                    if (count < Bag.DefaultAccessoryPlaces || count > Bag.MostAccessoryPlaces || hidden >> count != 0)
                        throw new InvalidDataException("Invalid Accessory places.");
                    bag.OpenAccessoryPlaces(count);
                    for (int i = 0; i < count; i++)
                        if ((hidden & (1 << i)) != 0)
                            bag.SetHidden(new WearPlace(WearKind.Accessory, i), true);
                }
                if (version == 1)
                    bag.PutOnTheFirstTools();
                else if (version == 2)
                    ReadTools(reader, bag);
                else
                    ReadGear(reader, bag, version);
                if (reader.BaseStream.Position != length)
                    throw new InvalidDataException("This bag has more in it than it says.");
                if (version < 4)
                    WearOldFinds(bag);
                return bag;
            }
            // Stack, Thing and Bag refuse what cannot be. Here that means: made by another game.
            catch (Exception wrong) when (wrong is ArgumentException or EndOfStreamException)
            {
                throw new InvalidDataException("This bag has something this game does not know: " + wrong.Message, wrong);
            }
        }

        private static void ReadTools(BinaryReader reader, Bag bag)
        {
            Tool last = Tool.None;
            for (int left = reader.ReadByte(); left > 0; left--)
            {
                int partsLeft = Thing.MostPartsInAll;
                Thing thing = ReadThing(reader, ref partsLeft);
                Tool tool = Item.Of(thing.Kind).Tool;
                // Each once, in order. What is no tool is not worn.
                if (tool <= last)
                    throw new InvalidDataException($"This bag has {thing} worn after {last}.");
                bag.PutOn(thing);
                last = tool;
            }
        }

        // The three finds with earlier effects get first choice, in bag order. One of each name.
        private static void WearOldFinds(Bag bag)
        {
            var worn = new HashSet<ItemKind>();
            void Fill(bool active)
            {
                for (int place = 1; place < Bag.Places; place++)
                {
                    Stack stack = bag[place];
                    if (stack.IsNothing || Item.Of(stack.Kind).Worn != WearKind.Accessory)
                        continue;
                    bool first = stack.Kind is ItemKind.SoftLanding or ItemKind.ParasolHat or ItemKind.ThumbSkates;
                    if (active == first && worn.Add(stack.Kind) && !bag.Wear(place, stack.Thing))
                        return;
                }
            }
            Fill(true);
            Fill(false);
        }

        private static void ReadGear(BinaryReader reader, Bag bag, byte version)
        {
            var last = new WearPlace(WearKind.None);
            for (int left = reader.ReadByte(); left > 0; left--)
            {
                var where = new WearPlace((WearKind)reader.ReadByte(), reader.ReadByte());
                // Each place once, in order.
                if (where.CompareTo(last) <= 0 || version < 4 && where.Kind == WearKind.Accessory)
                    throw new InvalidDataException($"This bag has {where} worn after {last}.");
                int partsLeft = Thing.MostPartsInAll;
                bag.PutOn(where, ReadThing(reader, ref partsLeft));
                last = where;
            }
        }

        internal static Thing ReadThing(BinaryReader reader, ref int partsLeft)
        {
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
                read[i] = ReadThing(reader, ref partsLeft);
            return new Thing(kind, stage, tuning, colour, read);
        }

        /// <summary>FNV-1a, as in PackedChunk. It finds damage, not cheating.</summary>
        internal static uint CheckNumber(byte[] bytes, int count)
        {
            uint number = 2166136261;
            for (int i = 0; i < count; i++)
                number = unchecked((number ^ bytes[i]) * 16777619);
            return number;
        }
    }
}
