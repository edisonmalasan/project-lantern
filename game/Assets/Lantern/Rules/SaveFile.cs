using System;
using System.IO;
using System.Linq;
using System.Text;

namespace Lantern.Rules
{
    /// <summary>These numbers are in every file. They never change their meaning.</summary>
    internal enum SavedKind : byte
    {
        World = 1,
        Character = 2,
    }

    /// <summary>
    /// The bytes of one World or character file. Every version, for ever, begins with the same 40: LNTN, World or
    /// character, version, known kinds, id, save number, time of saving. And every version ends with a check number.
    /// So a game can tell a newer file from a damaged one without reading the rest.
    /// To add something, write it at the end under the next version and go on reading the older ones as "has none of it".
    /// Version 2 has the visits: in a World everybody who was there, in a character the last one.
    /// Version 3 has, in a World, the row where the sky begins, all its objects with what is in the chests,
    /// and the World maker's Plan.
    /// Version 4 has, in a character, the spare flames and the bad luck, what bosses gave, what is owed and the coins, and
    /// in a World what each character has found and what lies loose.
    /// Version 5 has, in a World, the lamps that each character touched last.
    /// Version 6 has, in a World, its lowest ground and its fixed places. Older ones are the Sunk City everywhere.
    /// Version 7 has, in a World, the time of its clock, what lasts of its bosses, and the ground where a boss fought that has
    /// not gone back yet. Older ones begin with their first Bright, and nobody was beaten there.
    /// Version 8 has, in a World, what a boss has swallowed or left there, which stands again after the fight.
    /// Version 9 has, in a character, their face. Older ones have the first of each: Wick's.
    /// Version 10 has, in a World, who lives in which room. Nobody does in older ones.
    /// ResidentVersion appends the Residents and their last completed steps. Older Worlds use the Plan and objects.
    /// Version 12 adds unexpired personal chests. Older Worlds have none.
    /// PaintVersion adds two colours to each Spot, including a boss's ground, and open pots after a character's coins.
    /// ShopVersion appends, in a World, what was bought in its shops, and in a character the kinds they have held. An
    /// older character knows what is in the bag, on them, owed to them and what bosses gave.
    /// TrapVersion appends, in a World, its traps. Older Worlds have none.
    /// AskVersion (18) appends, in a character, whom they have met, and in a World which places somebody has found.
    /// No game that was given to anybody wrote 16 or 17; read here, they bring nothing new. A file of version 18 has nothing
    /// of theirs, so a part that comes after this one needs a number above 18.
    /// NightVersion appends, in a World, the Night of Lost Things schedule and phase. Older Worlds have none.
    /// MapVersion (21) appends, in a World, the chests that map letters have named. Older Worlds have none. Version 20
    /// is the accessory places, in the bag.
    /// BedVersion (22) appends, in a World, the bed in which each character rested last. Older Worlds have none.
    /// CaveVersion (25) lets a World name the Great Cave among the places that somebody has found. No bytes are new.
    /// A new Block or Item needs no new version, but the next number in Saves.KnownKinds.
    /// </summary>
    internal sealed class SaveFile
    {
        private const uint Mark = 0x4E544E4C; // "LNTN"
        private const byte ResidentVersion = 11;
        private const byte PersonalVersion = 12;
        private const byte PaintVersion = 13;
        private const byte ShopVersion = 14;
        private const byte TrapVersion = 15;
        // Version 16 adds nothing to these sections. Version 17 adds Peg and the Quests together.
        private const byte QuestVersion = 17;
        private const byte AskVersion = 18;
        private const byte NightVersion = 19;
        // Version 20 introduces PackedBag v4.
        private const byte MapVersion = 21;
        private const byte BedVersion = 22;
        // The Great Cave adds place numbers to Been without adding a section.
        private const byte CaveVersion = 25;
        private const byte Version = CaveVersion;
        private const int HeadBytes = 40, CheckBytes = 4;

        // The first number of Saves.KnownKinds with a hammer in it.
        private const ushort WithHammers = 5;

        /// <summary>
        /// The first save is 1. Nobody saves this often, and it leaves room above: a number that ran over would lose
        /// to every older copy.
        /// </summary>
        public const long HighestNumber = 1L << 48;

        /// <summary>
        /// Whether it is all there and begins as it should. If not, nothing else here means anything. Open makes it
        /// false if the rest cannot be read.
        /// </summary>
        public bool IsWhole { get; private set; }
        public readonly bool IsNewer;
        public readonly Guid Id;
        public readonly long Number;
        public readonly DateTime SavedAt;

        /// <summary>The file as it is.</summary>
        public readonly byte[] Bytes;

        private readonly SavedKind kind;
        private readonly byte version;
        private readonly ushort kinds;

        /// <summary>Two files with the same key are the same.</summary>
        public (Guid, long, uint, int) Key => (Id, Number, BitConverter.ToUInt32(Bytes, Bytes.Length - CheckBytes), Bytes.Length);

        /// <summary>
        /// Looks at the beginning and the check number. Open reads the rest. With an expected id, a file of another one
        /// counts as damaged: somebody gave it a wrong name. Only a character on a visit may never have been saved and
        /// have the number 0.
        /// </summary>
        public SaveFile(byte[] bytes, SavedKind kind, Guid? expected = null, long lowestNumber = 1)
        {
            Bytes = bytes;
            this.kind = kind;
            int length = bytes.Length - CheckBytes;
            if (length < HeadBytes || BitConverter.ToUInt32(bytes, length) != CheckNumber(bytes, length))
                return;

            using var reader = new BinaryReader(new MemoryStream(bytes, 0, length));
            if (reader.ReadUInt32() != Mark || reader.ReadByte() != (byte)kind)
                return;
            version = reader.ReadByte();
            kinds = reader.ReadUInt16();
            Id = new Guid(reader.ReadBytes(16));
            Number = reader.ReadInt64();
            long time = reader.ReadInt64();
            if (version == 0 || kinds == 0 || expected != null && expected != Id)
                return;
            // Until the two intervening formats are merged, we cannot read them.
            IsNewer = version > Version || version == 23 || version == 24 || kinds > Saves.KnownKinds;
            if (!IsNewer)
            {
                if (Number < lowestNumber || Number > HighestNumber || time < 0 || time > DateTime.MaxValue.Ticks)
                    return;
                SavedAt = new DateTime(time, DateTimeKind.Utc);
            }
            IsWhole = true;
        }

        /// <summary>The whole file. body is what BodyOf gave for the moment that is saved.</summary>
        public static byte[] Write(Saved it, byte[] body, long number, DateTime now)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes, Encoding.UTF8);
            writer.Write(Mark);
            writer.Write((byte)KindOf(it));
            writer.Write(Version);
            writer.Write(Saves.KnownKinds);
            writer.Write(it.Id.ToByteArray());
            writer.Write(number);
            writer.Write(now.Ticks);
            writer.Write(body);
            writer.Write(CheckNumber(bytes.GetBuffer(), (int)bytes.Length));
            return bytes.ToArray();
        }

        /// <summary>What comes after the first 40 bytes, as it is now.</summary>
        public static byte[] BodyOf(Saved it, bool forDisk = true)
        {
            if (it is SavedWorld world)
            {
                world.Packed.Renew();
                return BodyOf(StartOf(world), world.Packed, RestOf(world));
            }
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes, Encoding.UTF8);
            writer.Write(StartOf(it));
            var character = (SavedCharacter)it;
            WritePart(writer, PackedBag.Write(character.Bag, forDisk));
            // Nobody writes the coming one into a character's file before the World is on the disk: Saves sees to that.
            writer.Write(character.Latest.ToByteArray());
            WritePart(writer, character.Finds.Pack());
            WritePart(writer, character.Gifts.Pack());
            WritePart(writer, character.Owed.Pack());
            writer.Write(character.Coins);
            character.PaintPots.Write(writer);
            Write(writer, character.Face);
            WritePart(writer, character.PackKnown());
            WritePart(writer, character.Met.Pack());
            return bytes.ToArray();
        }

        /// <summary>The same for a World whose Chunks are packed already, with what RestOf gave. On any thread.</summary>
        public static byte[] BodyOf(byte[] start, PackedWorld packed, byte[] rest)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes, Encoding.UTF8);
            writer.Write(start);
            writer.Write((ushort)packed.World.Width);
            writer.Write((ushort)packed.World.Height);
            foreach (byte[] chunk in packed.Chunks)
                WritePart(writer, chunk);
            writer.Write(rest);
            return bytes.ToArray();
        }

        /// <summary>
        /// All of a World but its Blocks, as it is now: the visits, the sky, the objects, the Plan, the finds, what lies
        /// loose, the last lamps, the lands, the hour, the bosses and who lives in which room. It must be of the same moment as the Blocks, or something could be both on
        /// the ground and in a bag.
        /// </summary>
        public static byte[] RestOf(SavedWorld world)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes, Encoding.UTF8);
            writer.Write(world.Visits.Pack());
            writer.Write((ushort)world.World.SkyFrom);
            world.Objects.WriteAll(writer);
            // The way in which this Plan is written: 1, or 2 with the kinds of its chambers after it. Another way gets another number.
            bool hasKinds = world.Plan != null && world.Plan.HasKinds;
            writer.Write((byte)(world.Plan == null ? 0 : hasKinds ? 2 : 1));
            world.Plan?.Write(writer);
            if (hasKinds)
                world.Plan.WriteKinds(writer);
            WritePart(writer, world.Finds.Pack());
            WritePart(writer, world.Loose.Pack());
            WritePart(writer, world.Lamps.Pack());
            world.World.WriteLands(writer);
            writer.Write(world.Clock.Time);
            WritePart(writer, world.Bosses.Pack());
            world.Bosses.WriteGrounds(writer);
            world.Bosses.WriteToStand(writer);
            WritePart(writer, world.Rooms.Pack());
            WritePart(writer, world.Residents.Pack());
            world.Personal.Write(writer);
            WritePart(writer, world.Shop.Pack());
            WritePart(writer, world.Traps.Pack());
            WritePart(writer, world.Quests.Pack());
            WritePart(writer, world.Been.Pack());
            WritePart(writer, world.Night.Pack());
            WritePart(writer, world.Named.Pack());
            WritePart(writer, world.Beds.Pack());
            return bytes.ToArray();
        }

        /// <summary>Its name and the time played, as they are now.</summary>
        public static byte[] StartOf(Saved it)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes, Encoding.UTF8);
            writer.Write(it.Name);
            writer.Write(it.SecondsPlayed);
            return bytes.ToArray();
        }

        public static SavedKind KindOf(Saved it) => it is SavedWorld ? SavedKind.World : SavedKind.Character;

        /// <summary>
        /// Name, time played and size, without the rest of the file. Null if they cannot be read; then neither can
        /// the rest.
        /// </summary>
        public SaveInfo Summary()
        {
            try
            {
                using BinaryReader reader = Rest();
                string name = reader.ReadString();
                long seconds = reader.ReadInt64();
                if (!Saved.IsName(name) || seconds < 0)
                    return null;
                (int width, int height) = kind == SavedKind.World ? ReadSize(reader) : (0, 0);
                return new SaveInfo(Id, name, seconds, SavedAt, width, height);
            }
            catch (Exception wrong) when (wrong is IOException or FormatException or ArgumentException)
            {
                return null;
            }
        }

        private BinaryReader Rest() =>
            new BinaryReader(new MemoryStream(Bytes, HeadBytes, Bytes.Length - CheckBytes - HeadBytes), Encoding.UTF8);

        /// <summary>What was saved. Throws SaveRefusedException.</summary>
        public Saved Open()
        {
            if (!IsWhole)
                throw new SaveRefusedException(SaveRefusal.Damaged, "It is damaged.");
            if (IsNewer)
                throw new SaveRefusedException(SaveRefusal.NewerGame, "It was made by a newer game.");

            using BinaryReader reader = Rest();
            try
            {
                Saved it = ReadRest(reader);
                if (reader.BaseStream.Position != reader.BaseStream.Length)
                    throw new InvalidDataException("There is more in it than there should be.");
                it.Number = Number;
                return it;
            }
            // Its beginning says that this game can read it. So it is not newer, but broken.
            catch (Exception wrong) when (wrong is ArgumentException or IOException or InvalidDataException or FormatException or SaveRefusedException)
            {
                IsWhole = false;
                throw new SaveRefusedException(SaveRefusal.Damaged, "It cannot be read: " + wrong.Message, wrong);
            }
        }

        /// <summary>
        /// Everybody has a hammer, and whoever made the Snipper axe has its hammer too (decision 45). They are given once, to
        /// characters from before there were hammers: at every opening, whoever puts theirs into a chest would get another.
        /// It is put on and lies in no place, so that a full bag opens as well.
        /// </summary>
        private static void GiveHammer(SavedCharacter character)
        {
            Bag bag = character.Bag;
            ItemKind[] theirs = bag.Gear.Select(one => one.Value)
                .Concat(Enumerable.Range(1, Bag.Places - 1).Where(place => !bag[place].IsNothing).Select(place => bag[place].Thing))
                .Concat(character.Owed.Things.Select(stack => stack.Thing)).Select(thing => thing.Kind).ToArray();
            if (theirs.Contains(ItemKind.SnipperAxe) && !theirs.Contains(ItemKind.SnipperHammer))
                bag.PutOn(ItemKind.SnipperHammer);
            else if (theirs.All(kind => Item.Of(kind).Tool != Tool.Hammer))
                bag.PutOn(ItemKind.Hammer);
        }

        // A file from before the kinds were kept.
        private static void KnowWhatTheyHave(SavedCharacter character)
        {
            character.LearnBag();
            foreach (Stack stack in character.Owed.Things)
                character.Knows(stack.Kind);
            foreach (ItemKind kind in character.Gifts.Given)
                character.Knows(kind);
        }

        // A file from before whom they met was kept: no Mob, and bosses from Given or open Cards (never the Reel).
        private static void MetOldBosses(SavedCharacter character)
        {
            foreach (BossPrize prize in BossPrize.All)
                if (prize.Weapons.Any(weapon => character.Gifts.Given.Contains(weapon) || character.Gifts.Cards.Contains(weapon))
                    || prize.First != ItemKind.None && character.Gifts.Given.Contains(prize.First))
                    character.Met.AddBoss(prize.Boss);
        }

        private Saved ReadRest(BinaryReader reader)
        {
            string name = reader.ReadString();
            long seconds = reader.ReadInt64();
            if (kind == SavedKind.Character)
            {
                var bag = new Bag();
                bag.Unpack(ReadPart(reader));
                Guid visit = version < 2 ? Guid.Empty : new Guid(reader.ReadBytes(16));
                var character = new SavedCharacter(Id, name, bag, seconds) { Visit = visit };
                if (version >= 4)
                {
                    character.Finds.Unpack(ReadPart(reader));
                    character.Gifts.Unpack(ReadPart(reader));
                    character.Owed.Unpack(ReadPart(reader));
                    character.Coins = reader.ReadInt32();
                }
                if (version >= PaintVersion)
                    character.PaintPots.Read(reader);
                if (version >= 9)
                    character.Face = ReadFace(reader);
                if (version >= ShopVersion)
                    character.UnpackKnown(ReadPart(reader));
                if (version >= AskVersion)
                    character.Met.Unpack(ReadPart(reader));
                if (kinds < WithHammers)
                    GiveHammer(character);
                if (version < ShopVersion)
                    KnowWhatTheyHave(character);
                if (version < AskVersion)
                    MetOldBosses(character);
                return character;
            }

            (int width, int height) = ReadSize(reader);
            var world = new World(width, height);
            var saved = new SavedWorld(Id, name, world, seconds);
            for (int i = 0; i < world.ChunkCount; i++)
            {
                byte[] part = ReadPart(reader);
                if (world.Unpack(part) != world.ChunkAt(i))
                    throw new InvalidDataException($"{world.ChunkAt(i)} is not where it should be.");
                // A version 1 Chunk must be rewritten even when nobody changes it before the next save.
                if (part[0] == PackedChunk.Version)
                    saved.Packed.Remember(i, world.VersionAt(i), part);
            }
            if (version >= 2)
                saved.Visits.Read(reader);
            world.SkyFrom = version >= 3 ? reader.ReadUInt16() : LowestOpenRow(world);
            if (version >= 3)
            {
                saved.Objects.ReadAll(reader);
                byte plan = reader.ReadByte();
                if (plan > 2)
                    throw new InvalidDataException($"The Plan is written in a way this game does not know: {plan}.");
                if (plan == 1 || plan == 2)
                    saved.Plan = WorldPlan.Read(reader, width);
                if (plan == 2)
                    saved.Plan.ReadKinds(reader);
            }
            if (version >= 4)
            {
                saved.Finds.Unpack(ReadPart(reader));
                if (!saved.Finds.AreIn(world))
                    throw new InvalidDataException("Somebody has found something outside this World.");
                saved.Loose.Unpack(ReadPart(reader), world);
            }
            if (version >= 5)
            {
                saved.Lamps.Unpack(ReadPart(reader));
                if (!saved.Lamps.AreIn(world))
                    throw new InvalidDataException("Somebody has touched a lamp outside this World.");
            }
            if (version >= 6)
                world.ReadLands(reader);
            else
                world.MakeAllSunkCity();
            if (version >= 7)
            {
                saved.Clock.StartAt(reader.ReadDouble());
                saved.Bosses.Unpack(ReadPart(reader));
                saved.Bosses.ReadGrounds(reader, world, saved.Objects, saved.Loose, version >= PaintVersion);
            }
            if (version >= 8)
                saved.Bosses.ReadToStand(reader, world, saved.Objects, saved.Loose);
            if (version >= 10)
                saved.Rooms.Unpack(ReadPart(reader));
            saved.Residents = version >= ResidentVersion ? WorldResidents.Open(saved, ReadPart(reader), version >= QuestVersion)
                : WorldResidents.From(saved.Plan, world, saved.Objects, saved.Rooms);
            if (version >= PersonalVersion)
                saved.Personal.Read(reader, world);
            if (version >= ShopVersion)
                saved.Shop.Unpack(ReadPart(reader));
            if (version >= TrapVersion)
                saved.Traps.Unpack(ReadPart(reader));
            if (version >= QuestVersion)
                saved.Quests.Unpack(ReadPart(reader), world);
            if (version >= AskVersion)
                saved.Been.Unpack(ReadPart(reader));
            if (version < CaveVersion && (saved.Been.Has(AdviceLine.CaveUnderSnow) || saved.Been.Has(AdviceLine.CaveUnderSand)))
                throw new InvalidDataException("This version did not know the Great Cave.");
            if (version >= NightVersion)
                saved.Night.Unpack(ReadPart(reader));
            if (version >= MapVersion)
            {
                saved.Named.Unpack(ReadPart(reader));
                if (!saved.Named.AreAmong(saved.Objects))
                    throw new InvalidDataException("A letter names a chest that is none of this World's.");
            }
            if (version >= BedVersion)
            {
                saved.Beds.Unpack(ReadPart(reader));
                if (!saved.Beds.AreIn(world))
                    throw new InvalidDataException("Somebody has rested outside this World.");
            }
            return saved;
        }

        // Older files do not say where the sky begins. No daylight below the lowest row that one can see from above.
        private static int LowestOpenRow(World world)
        {
            int lowest = world.Height;
            for (int x = 0; x < world.Width; x++)
            {
                int y = world.Height;
                while (y > 0 && !world[new Spot(x, y - 1)].IsSolid && world[new Spot(x, y - 1)].Wall == WallKind.None)
                    y--;
                lowest = Math.Min(lowest, y);
            }
            return lowest;
        }

        // Asked before a World takes its memory: can it be, and can so many Chunks be in what is left?
        private static (int Width, int Height) ReadSize(BinaryReader reader)
        {
            int width = reader.ReadUInt16(), height = reader.ReadUInt16();
            long chunks = (long)((width + Chunk.Size - 1) / Chunk.Size) * ((height + Chunk.Size - 1) / Chunk.Size);
            if (!World.CanBe(width, height) || chunks * (4 + PackedChunk.FewestBytes) > reader.BaseStream.Length - reader.BaseStream.Position)
                throw new EndOfStreamException($"No World of {width} x {height} is in this file.");
            return (width, height);
        }

        internal static void Write(BinaryWriter writer, Face face)
        {
            writer.Write((byte)face.Mask);
            writer.Write((byte)face.Flame);
            writer.Write((byte)face.Colour);
        }

        internal static Face ReadFace(BinaryReader reader) =>
            new Face((MaskShape)reader.ReadByte(), (FlameShape)reader.ReadByte(), (FlameColour)reader.ReadByte());

        internal static void WritePart(BinaryWriter writer, byte[] part) => PackedRecord.WritePart(writer, part);

        internal static byte[] ReadPart(BinaryReader reader) => PackedRecord.ReadPart(reader);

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
