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
        // From a Guest. All from Dig on are requests, and begin as Messages.WriteRequest says.
        Hello = 1,
        ChunkAgain = 2,
        Dig = 3,
        Place = 4,
        PutObject = 5,
        TakeObject = 6,
        UseDoor = 7,
        MoveInChest = 8,
        SendToOtherSide = 9,
        WholeChest = 10,
        MoveInBag = 11,
        Mark = 12,
        Wear = 13,
        SortBag = 14,
        Make = 15,
        Upgrade = 16,
        Throw = 17,
        PickUp = 18,
        Hold = 19,
        LetGo = 20,
        Pull = 21,
        ShakeOff = 22,
        ChooseCard = 23,

        // From the Host.
        Welcome = 64,
        Refused = 65,
        Chunk = 66,
        Changed = 67,
        BlockAnswer = 68,
        Bag = 69,
        Objects = 70,
        Done = 71,
        Loose = 72,
        VisitSaved = 73,
        Character = 74,
        Mob = 75,
        MobsMoved = 76,
        MobGone = 77,
        Got = 78,
        Thread = 79,
        Pulled = 80,
        PullOver = 81,
        Boss = 82,
        BossAttack = 83,
        BossAttackOver = 84,
        BossPartGone = 85,
        Snared = 86,
        SnareOver = 87,
        BossLost = 88,
        Bee = 89,
        BeeOver = 90,
        Coin = 91,
        CoinGone = 92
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
        public const ushort Version = 7;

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

        /// <summary>What every request begins with: the stay, its number, and where the player was on their own PC.</summary>
        public static byte[] WriteRequest(MessageKind kind, ushort stay, int number, float fromX, float fromY, Action<BinaryWriter> holds) =>
            Write(kind, writer =>
            {
                writer.Write(stay);
                writer.Write(number);
                writer.Write(fromX);
                writer.Write(fromY);
                holds(writer);
            });

        /// <summary>One of the first so many. Everything else is another game's.</summary>
        public static byte ReadUpTo(BinaryReader reader, int last)
        {
            byte read = reader.ReadByte();
            return read <= last ? read : throw new InvalidDataException($"{read} is more than {last}.");
        }

        public static void Write(BinaryWriter writer, Place place)
        {
            writer.Write(place.IsInChest);
            writer.Write((byte)place.Number);
        }

        public static Place ReadPlace(BinaryReader reader) =>
            PackedRecord.ReadYesOrNo(reader) ? Place.InChest(reader.ReadByte()) : Place.InBag(reader.ReadByte());

        /// <summary>A Thing, or null for an empty place.</summary>
        public static void WriteSeen(BinaryWriter writer, Thing seen)
        {
            writer.Write(seen != null);
            if (seen != null)
                PackedBag.Write(writer, seen);
        }

        public static Thing ReadSeen(BinaryReader reader) => PackedRecord.ReadYesOrNo(reader) ? ReadThing(reader) : null;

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

        public static void Write(BinaryWriter writer, ThreadEnd end)
        {
            writer.Write((byte)end.To);
            if (end.To == ThreadTo.Block || end.To == ThreadTo.Object)
                Write(writer, end.Spot);
            if (end.To == ThreadTo.Block)
                writer.Write((byte)end.Side);
            if (end.To == ThreadTo.Player || end.To == ThreadTo.Mob)
                writer.Write(end.Id);
        }

        public static ThreadEnd ReadThreadEnd(BinaryReader reader) => (ThreadTo)ReadUpTo(reader, (int)ThreadTo.Mob) switch
        {
            ThreadTo.Block => ThreadEnd.OnBlock(ReadSpot(reader), (CellSide)ReadUpTo(reader, (int)CellSide.Slope)),
            ThreadTo.Object => ThreadEnd.OnObject(ReadSpot(reader)),
            ThreadTo.Player => ThreadEnd.OnPlayer(reader.ReadInt32()),
            ThreadTo.Mob => ThreadEnd.OnMob(reader.ReadInt32()),
            _ => default
        };

        /// <summary>Only a friend or a Mob can be pulled.</summary>
        public static ThreadEnd ReadPulled(BinaryReader reader)
        {
            ThreadEnd end = ReadThreadEnd(reader);
            return end.To == ThreadTo.Player || end.To == ThreadTo.Mob ? end : throw new InvalidDataException("That cannot be pulled.");
        }

        /// <summary>A number that is one.</summary>
        public static float ReadNumber(BinaryReader reader)
        {
            float read = reader.ReadSingle();
            return float.IsFinite(read) ? read : throw new InvalidDataException("That is no number.");
        }

        /// <summary>By the Host's clock.</summary>
        public static double ReadTime(BinaryReader reader)
        {
            double read = reader.ReadDouble();
            return double.IsFinite(read) ? read : throw new InvalidDataException("That is no time.");
        }

        public static void Write(BinaryWriter writer, BeeState bee)
        {
            writer.Write(bee.Mob);
            writer.Write(bee.Player);
            writer.Write(bee.FromX);
            writer.Write(bee.FromY);
            writer.Write(bee.ToX);
            writer.Write(bee.ToY);
            writer.Write(bee.Leaves);
            writer.Write(bee.Flies);
        }

        public static BeeState ReadBee(BinaryReader reader) => new BeeState(reader.ReadInt32(), reader.ReadInt32(),
            ReadNumber(reader), ReadNumber(reader), ReadNumber(reader), ReadNumber(reader), ReadTime(reader), PackedRecord.ReadYesOrNo(reader));

        public static void Write(BinaryWriter writer, MobState mob)
        {
            writer.Write((byte)mob.Kind);
            writer.Write(mob.X);
            writer.Write(mob.Y);
            writer.Write(mob.FacesRight);
            writer.Write((byte)mob.Act);
            writer.Write(mob.Since);
            writer.Write(mob.AimX);
            writer.Write(mob.AimY);
            writer.Write((ushort)mob.Health);
            writer.Write(mob.Carries);
            writer.Write((byte)mob.Inside);
            writer.Write(mob.FromX);
            writer.Write(mob.FromY);
        }

        public static MobState ReadMob(BinaryReader reader)
        {
            // Throws if there is no such Mob.
            MobKind kind = Mob.Of((MobKind)reader.ReadByte()).Kind;
            float x = ReadNumber(reader), y = ReadNumber(reader);
            bool facesRight = PackedRecord.ReadYesOrNo(reader);
            var act = (MobAct)ReadUpTo(reader, (int)MobAct.Thing);
            double since = ReadTime(reader);
            float aimX = ReadNumber(reader), aimY = ReadNumber(reader);
            int health = reader.ReadUInt16();
            bool carries = PackedRecord.ReadYesOrNo(reader);
            var inside = (Swallowed)ReadUpTo(reader, (int)Swallowed.WishingWell);
            if (!GulpInside.MayBeIn(kind, inside))
                throw new InvalidDataException("That Mob cannot have swallowed that.");
            return new MobState(kind, x, y, facesRight, act, since, aimX, aimY, health, carries, inside, ReadNumber(reader), ReadNumber(reader));
        }

        public static void Write(BinaryWriter writer, BossState boss)
        {
            writer.Write((ushort)boss.Boss);
            writer.Write((ushort)boss.Place.X);
            writer.Write((ushort)boss.Place.Y);
            writer.Write((ushort)boss.Place.Width);
            writer.Write((ushort)boss.Place.Height);
            writer.Write((byte)boss.Phase);
            writer.Write(boss.Since);
            writer.Write((byte)boss.Players);
            writer.Write(boss.Health);
            writer.Write(boss.PartHealth);
        }

        // What these are made of throws for what cannot be, which ReadAll knows.
        public static BossState ReadBoss(BinaryReader reader) => new BossState(reader.ReadUInt16(),
            new Area(reader.ReadUInt16(), reader.ReadUInt16(), reader.ReadUInt16(), reader.ReadUInt16()),
            (BossPhase)reader.ReadByte(), reader.ReadDouble(), reader.ReadByte(), reader.ReadInt32(), reader.ReadInt32());

        public static void Write(BinaryWriter writer, BossAttack attack)
        {
            writer.Write(attack.Number);
            writer.Write((byte)attack.Move);
            writer.Write(attack.Target);
            writer.Write(attack.Begins);
            writer.Write(attack.FromX);
            writer.Write((byte)attack.Details.Count);
            foreach (float detail in attack.Details)
                writer.Write(detail);
        }

        public static BossAttack ReadBossAttack(BinaryReader reader)
        {
            int number = reader.ReadInt32(), move = reader.ReadByte(), target = reader.ReadInt32();
            double begins = reader.ReadDouble();
            float fromX = reader.ReadSingle();
            var details = new float[reader.ReadByte()];
            for (int i = 0; i < details.Length; i++)
                details[i] = reader.ReadSingle();
            return new BossAttack(number, move, target, begins, fromX, details);
        }

        public static void Write(BinaryWriter writer, BossLoss loss)
        {
            writer.Write(loss.HitsLeft);
            writer.Write(loss.HealthShareLeft);
            writer.Write((byte)loss.Deed);
            writer.Write(loss.Count);
            writer.Write(loss.Helper);
            writer.Write(loss.Helped);
        }

        public static BossLoss ReadBossLoss(BinaryReader reader) => new BossLoss(reader.ReadInt32(), reader.ReadSingle(),
            reader.ReadByte(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());

        public static Block ReadBlock(BinaryReader reader)
        {
            var kind = (BlockKind)reader.ReadUInt16();
            var wall = (WallKind)reader.ReadUInt16();
            var shape = (BlockShape)reader.ReadByte();
            byte marks = reader.ReadByte();
            if (!BlockType.IsKnown(kind) || wall > Block.NewestWall || shape > Block.NewestShape || marks > Block.EveryMark)
                throw new InvalidDataException("There is no such Block.");
            return new Block(kind, shape, wall, marks);
        }
    }
}
