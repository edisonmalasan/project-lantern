using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// How the objects of one Chunk are written down, for sending and for saving: the letter O, version, how many,
    /// each of them, and a check number. Of each: its kind, the column and row of its lowest left Spot in the Chunk,
    /// its height, its marks, the Thing a player put down, who placed it, and its chest. Version 2 also saves the
    /// batch of each Brewing Shelf. Version 3 carries the session number and deadline on the wire.
    /// Chunks without Shelves still use version 1.
    /// </summary>
    internal static class PackedObjects
    {
        private const byte Mark = (byte)'O', Version = 1, WithShelves = 2, Live = 3;
        internal enum Format { Wire, OldSave, Save }
        private const int CheckBytes = 4;

        /// <summary>The marks of an object.</summary>
        private const byte OfAPlayer = 1, Open = 2, Named = 4, EveryMark = 7;

        /// <summary>
        /// Those that belong to one Chunk, always in the same order. The names of who placed the chests are for the
        /// World's own file: no Guest needs the id of somebody else's character.
        /// </summary>
        public static byte[] Write(IEnumerable<WorldObject> objects, bool withNames)
        {
            WorldObject[] sorted = objects.OrderBy(it => it.Spot.Y).ThenBy(it => it.Spot.X).ToArray();
            using var packed = new MemoryStream();
            using var writer = new BinaryWriter(packed);
            writer.Write(Mark);
            writer.Write(sorted.Any(it => it.Shelf != null) ? withNames ? WithShelves : Live : Version);
            writer.Write((ushort)sorted.Length);
            foreach (WorldObject it in sorted)
            {
                bool named = withNames && it.PlacedBy != Guid.Empty;
                writer.Write((byte)it.Kind);
                writer.Write((byte)(it.Spot.X % Chunk.Size));
                writer.Write((byte)(it.Spot.Y % Chunk.Size));
                writer.Write((byte)it.Height);
                writer.Write((byte)((it.IsOfTheWorld ? 0 : OfAPlayer) | (it.IsOpen ? Open : 0) | (named ? Named : 0)));
                if (!it.IsOfTheWorld)
                    PackedBag.Write(writer, it.Thing);
                if (named)
                    writer.Write(it.PlacedBy.ToByteArray());
                if (it.Chest != null)
                    SaveFile.WritePart(writer, it.Chest.Pack());
                if (it.Shelf != null)
                {
                    if (it.IsOfTheWorld)
                        throw new InvalidDataException("Only players place Brewing Shelves.");
                    it.Shelf.Write(writer, live: !withNames);
                }
            }
            writer.Write(PackedBag.CheckNumber(packed.ToArray(), (int)packed.Length));
            return packed.ToArray();
        }

        /// <summary>Throws InvalidDataException. Whether they fit into the World is for WorldObjects to ask.</summary>
        public static List<WorldObject> Read(Chunk chunk, byte[] packed, Format format)
        {
            if (packed == null)
                throw new ArgumentNullException(nameof(packed));
            int length = packed.Length - CheckBytes;
            if (length < 0 || BitConverter.ToUInt32(packed, length) != PackedBag.CheckNumber(packed, length))
                throw new InvalidDataException("These objects are damaged.");

            using var reader = new BinaryReader(new MemoryStream(packed, 0, length));
            try
            {
                if (reader.ReadByte() != Mark)
                    throw new InvalidDataException("These are not objects.");
                byte version = reader.ReadByte();
                if (version != Version && !(format == Format.Save && version == WithShelves || format == Format.Wire && version == Live))
                    throw new InvalidDataException($"Unexpected object version {version} for {format}.");

                var read = new List<WorldObject>();
                int last = -1;
                for (int left = reader.ReadUInt16(); left > 0; left--)
                {
                    WorldObject it = ReadOne(reader, chunk, out int at);
                    if (it.Shelf != null)
                    {
                        if (it.IsOfTheWorld || version == Version)
                            throw new InvalidDataException("No placed Brewing Shelf belongs in this record.");
                        it.Shelf.Read(reader, live: version == Live);
                    }
                    // In order. Two in one Spot are in each other's way, and WorldObjects refuses that.
                    if (at < last)
                        throw new InvalidDataException($"{it} comes too late.");
                    read.Add(it);
                    last = at;
                }
                if (reader.BaseStream.Position != length)
                    throw new InvalidDataException("There are more objects than it says.");
                return read;
            }
            // Thing, Chest and WorldObject refuse what cannot be. Here that means: made by another game.
            catch (Exception wrong) when (wrong is ArgumentException or EndOfStreamException)
            {
                throw new InvalidDataException("There is an object this game does not know: " + wrong.Message, wrong);
            }
        }

        private static WorldObject ReadOne(BinaryReader reader, Chunk chunk, out int at)
        {
            var kind = (ObjectKind)reader.ReadByte();
            int x = reader.ReadByte(), y = reader.ReadByte(), height = reader.ReadByte(), marks = reader.ReadByte();
            at = y * Chunk.Size + x;
            bool isOfAPlayer = (marks & OfAPlayer) != 0, isOpen = (marks & Open) != 0, isNamed = (marks & Named) != 0;
            if (x >= Chunk.Size || y >= Chunk.Size || marks > EveryMark
                || isOpen && kind != ObjectKind.Door || isNamed && (kind != ObjectKind.Chest || !isOfAPlayer))
                throw new InvalidDataException($"{kind} cannot be at {x}, {y} with the marks {marks}.");

            var spot = new Spot(chunk.Corner.X + x, chunk.Corner.Y + y);
            int partsLeft = Thing.MostPartsInAll;
            Thing thing = isOfAPlayer ? PackedBag.ReadThing(reader, ref partsLeft) : null;
            Guid placedBy = isNamed ? new Guid(reader.ReadBytes(16)) : Guid.Empty;
            WorldObject it = isOfAPlayer ? new WorldObject(thing, spot, placedBy)
                : new WorldObject(kind, spot, ObjectType.Of(kind).IsAsHighAsMade ? height : 1);
            if (it.Kind != kind || it.Height != height)
                throw new InvalidDataException($"{it} is written as {kind}, {height} high.");
            it.IsOpen = isOpen;
            it.Chest?.Unpack(SaveFile.ReadPart(reader));
            return it;
        }
    }
}
