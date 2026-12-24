using System;
using System.IO;

namespace Lantern.Rules
{
    /// <summary>
    /// The first byte of everything WorldHost and WorldGuest say to each other. Never change the numbers of Hello and
    /// Refused, nor what they hold: by them two versions of the game find out that they do not fit. A new kind needs a
    /// number here and one place that reads it. Change Messages.Version with every change to what is said.
    /// </summary>
    internal enum MessageKind : byte
    {
        // From a Guest.
        Hello = 1,
        ChunkAgain = 2,
        Dig = 3,
        Place = 4,

        // From the Host.
        Welcome = 64,
        Refused = 65,
        Chunk = 66,
        Changed = 67,
        BlockAnswer = 68,
        Bag = 69
    }

    /// <summary>What can be done with a whole chest at once. The numbers are sent: never change one.</summary>
    public enum ChestWish : byte
    {
        AddToWhatIsHere = 1,
        PutAllIn = 2,
        TakeAll = 3,
        Sort = 4,
        NotForCrafting = 5,
        ForCrafting = 6
    }

    /// <summary>Why a Guest may not come in. The numbers are sent: never change one.</summary>
    public enum JoinRefusal : byte
    {
        None = 0,
        /// <summary>The two games speak different versions of the messages: one of them must be updated.</summary>
        OtherVersion = 1,
        /// <summary>That character is in this World already.</summary>
        AlreadyHere = 2,
        /// <summary>The character's bytes are damaged, or from a newer game.</summary>
        CharacterUnreadable = 3
    }

    /// <summary>
    /// How messages are written and read. Whoever reads gets InvalidDataException for every message that cannot be, and
    /// does nothing with it before all of it was read.
    /// </summary>
    internal static class Messages
    {
        public const ushort Version = 1;

        public static byte[] Write(MessageKind kind, Action<BinaryWriter> holds)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write((byte)kind);
            holds(writer);
            writer.Flush();
            return bytes.ToArray();
        }

        /// <summary>Opens a message behind its kind.</summary>
        public static BinaryReader Open(byte[] message) =>
            new BinaryReader(new MemoryStream(message, 1, message.Length - 1));

        /// <summary>Reads all the rest of a message. More or less than it should hold is no such message.</summary>
        public static T ReadAll<T>(BinaryReader reader, Func<BinaryReader, T> holds)
        {
            T read;
            try
            {
                read = holds(reader);
            }
            catch (EndOfStreamException wrong)
            {
                throw new InvalidDataException("This message is cut off.", wrong);
            }
            catch (ArgumentException wrong)
            {
                throw new InvalidDataException("This message names something this game does not know.", wrong);
            }
            if (reader.BaseStream.Position != reader.BaseStream.Length)
                throw new InvalidDataException("There is more in this message than belongs to it.");
            return read;
        }

        public static byte[] ReadRest(BinaryReader reader) =>
            reader.ReadBytes((int)(reader.BaseStream.Length - reader.BaseStream.Position));

        /// <summary>A Guid. ReadBytes gives fewer at the end, and says nothing.</summary>
        public static Guid ReadId(BinaryReader reader)
        {
            byte[] id = reader.ReadBytes(16);
            return id.Length == 16 ? new Guid(id) : throw new EndOfStreamException();
        }

        public static Thing ReadThing(BinaryReader reader)
        {
            int partsLeft = Thing.MostPartsInAll;
            return PackedBag.ReadThing(reader, ref partsLeft);
        }

        // A World is at most 65535 wide and high.
        public static void Write(BinaryWriter writer, Spot spot)
        {
            writer.Write((ushort)spot.X);
            writer.Write((ushort)spot.Y);
        }

        public static Spot ReadSpot(BinaryReader reader) => new Spot(reader.ReadUInt16(), reader.ReadUInt16());

        public static void Write(BinaryWriter writer, Chunk chunk)
        {
            writer.Write((ushort)chunk.X);
            writer.Write((ushort)chunk.Y);
        }

        public static Chunk ReadChunk(BinaryReader reader) => new Chunk(reader.ReadUInt16(), reader.ReadUInt16());

        public static void Write(BinaryWriter writer, Block block)
        {
            writer.Write((ushort)block.Kind);
            writer.Write((ushort)block.Wall);
            writer.Write((byte)block.Shape);
            writer.Write(block.Marks);
        }

        public static Block ReadBlock(BinaryReader reader)
        {
            var kind = (BlockKind)reader.ReadUInt16();
            var wall = (WallKind)reader.ReadUInt16();
            var shape = (BlockShape)reader.ReadByte();
            byte marks = reader.ReadByte();
            if (kind > Block.NewestKind || wall > Block.NewestWall || shape > Block.NewestShape || marks > Block.EveryMark)
                throw new InvalidDataException("There is no such Block.");
            return new Block(kind, shape, wall, marks);
        }
    }
}
