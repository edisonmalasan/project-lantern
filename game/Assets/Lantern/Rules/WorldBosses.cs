using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What lasts of the bosses in one World, whatever happens to its fights: SavedWorld.Bosses, in the World's file. Only the
    /// Host has this. Bosses are told apart by their numbers, such as Uncle.Number.
    /// </summary>
    public sealed class WorldBosses
    {
        private const char Mark = 'V';

        private sealed class Lasting
        {
            public long? BeatenOn;
            public bool HasLeft;
            // What only this boss has, as it was read. A later game may know more bosses than this one, so it stays as it is.
            public byte[] Own = Array.Empty<byte>();
        }

        private readonly WorldClock clock;
        private SortedDictionary<int, Lasting> bosses = new SortedDictionary<int, Lasting>();

        // By the number of the boss who fought there. All that has not gone back yet is in the file too.
        private Dictionary<int, BossGround> grounds = new Dictionary<int, BossGround>();

        /// <summary>clock: that of the same World. No day here may be one that it has not come to.</summary>
        public WorldBosses(WorldClock clock) => this.clock = clock ?? throw new ArgumentNullException(nameof(clock));

        /// <summary>What Great-Uncle Gulp has eaten: UnclePond's.</summary>
        internal UncleMeals Meals { get; private set; } = new UncleMeals();

        /// <summary>This boss is beaten now. True if it is the first time in this World.</summary>
        public bool IsBeaten(int boss)
        {
            if (boss < 0 || boss > ushort.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(boss), boss, "There is no such boss.");
            if (!bosses.TryGetValue(boss, out Lasting it))
                bosses.Add(boss, it = new Lasting());
            bool isFirst = it.BeatenOn == null;
            it.BeatenOn = clock.Day;
            if (isFirst && boss == Hush.Number && clock.IsDim)
                it.Own = new byte[] { it.Own.Length > 0 ? it.Own[0] : (byte)0, 1 };
            return isFirst;
        }

        internal bool FirstWonInDim(int boss) => bosses.TryGetValue(boss, out Lasting it) && it.Own.Length >= 2 && it.Own[1] != 0;

        /// <summary>Whether it was ever beaten in this World.</summary>
        public bool WasBeaten(int boss) => BeatenOn(boss) != null;

        /// <summary>The day on which it was beaten last. Null if it never was.</summary>
        public long? BeatenOn(int boss) => bosses.TryGetValue(boss, out Lasting it) ? it.BeatenOn : null;

        /// <summary>
        /// Its first win leaves something in this World that has still to come, such as the cottage of Great-Uncle Gulp: that
        /// waits until nobody stands on its plot.
        /// </summary>
        public bool IsStillToLeave(int boss) => bosses.TryGetValue(boss, out Lasting it) && it.BeatenOn != null && !it.HasLeft;

        /// <summary>That stands now, and never comes again.</summary>
        public void HasLeft(int boss)
        {
            if (!IsStillToLeave(boss))
                throw new InvalidOperationException("It has nothing to leave here.");
            bosses[boss].HasLeft = true;
        }

        /// <summary>That of the same World.</summary>
        internal WorldClock Clock => clock;

        /// <summary>
        /// Whether somebody has had a fight with this one here: then it wakes at any hour. The first byte of its own part.
        /// </summary>
        public bool HasMet(int boss) => bosses.TryGetValue(boss, out Lasting it) && it.Own.Length > 0 && it.Own[0] != 0;

        public void Met(int boss)
        {
            if (HasMet(boss))
                return;
            if (!bosses.TryGetValue(boss, out Lasting it))
                bosses.Add(boss, it = new Lasting());
            it.Own = it.Own.Length >= 2 ? new byte[] { 1, it.Own[1] } : new byte[] { 1 };
        }

        // ---- The ground of fights in open land

        /// <summary>By the number of the boss. Only WorldHost lets it go back.</summary>
        public IReadOnlyDictionary<int, BossGround> Grounds => grounds;

        /// <summary>The same for every fight of this boss, for some of it may still wait.</summary>
        internal BossGround GroundOf(int boss, World world, WorldObjects objects, LooseItems loose)
        {
            if (!grounds.TryGetValue(boss, out BossGround ground))
                grounds.Add(boss, ground = new BossGround(world, objects, loose));
            return ground;
        }

        // ---- The file

        /// <summary>
        /// A PackedRecord with the letter V: how many bosses, and for each, in order, its number, the day on which it was beaten
        /// last or -1, whether what its first win leaves is there, and what only that boss has, with its length.
        /// </summary>
        public byte[] Pack() => PackedRecord.Write(Mark, writer =>
        {
            int[] all = bosses.Keys.Union(Meals.IsNothing ? new int[0] : new[] { Uncle.Number }).OrderBy(boss => boss).ToArray();
            writer.Write((ushort)all.Length);
            foreach (int boss in all)
            {
                Lasting it = bosses.TryGetValue(boss, out Lasting there) ? there : new Lasting();
                writer.Write((ushort)boss);
                writer.Write(it.BeatenOn ?? -1);
                writer.Write(it.HasLeft);
                PackedRecord.WritePart(writer, boss == Uncle.Number ? Meals.Pack() : it.Own);
            }
        });

        /// <summary>Throws InvalidDataException, and changes nothing, if the bytes are not what Pack writes.</summary>
        public void Unpack(byte[] packed) => (bosses, Meals) = PackedRecord.Read(packed, Mark, reader =>
        {
            var read = new SortedDictionary<int, Lasting>();
            var meals = new UncleMeals();
            int last = -1;
            for (int left = reader.ReadUInt16(); left > 0; left--)
            {
                int boss = reader.ReadUInt16();
                if (boss <= last)
                    throw new InvalidDataException($"Boss {boss} is there twice or not in order.");
                last = boss;
                long day = reader.ReadInt64();
                var it = new Lasting { BeatenOn = day == -1 ? (long?)null : day, HasLeft = PackedRecord.ReadYesOrNo(reader), Own = PackedRecord.ReadPart(reader) };
                if (day < -1 || day > clock.Day || it.HasLeft && it.BeatenOn == null)
                    throw new InvalidDataException($"Boss {boss} was never beaten like that.");
                if (boss == Uncle.Number)
                    meals = UncleMeals.Unpack(it.Own, clock.Day);
                read.Add(boss, it);
            }
            return (read, meals);
        });

        /// <summary>
        /// Every Spot where a boss fought that is not as it was when it woke and has not gone back yet: how many bosses, and for
        /// each its number, how many Spots, and those with the Block that was there. Of the same moment as the Blocks, the
        /// objects and what lies loose, or a Block would be there twice.
        /// </summary>
        internal void WriteGrounds(BinaryWriter writer)
        {
            var open = grounds.Select(one => (one.Key, Changed: one.Value.Changed().ToArray())).Where(one => one.Changed.Length > 0).ToArray();
            writer.Write((ushort)open.Length);
            foreach ((int boss, (Spot Spot, Block Was)[] changed) in open)
            {
                writer.Write((ushort)boss);
                writer.Write(changed.Length);
                foreach ((Spot spot, Block was) in changed)
                {
                    writer.Write((ushort)spot.X);
                    writer.Write((ushort)spot.Y);
                    Messages.Write(writer, was);
                }
            }
        }

        /// <summary>Into a World that was just opened. It changes no Block: WorldHost lets the ground go back as it begins.</summary>
        internal void ReadGrounds(BinaryReader reader, World world, WorldObjects objects, LooseItems loose, bool hasPaint)
        {
            var read = new Dictionary<int, BossGround>();
            for (int left = reader.ReadUInt16(); left > 0; left--)
            {
                int boss = reader.ReadUInt16();
                var before = new Dictionary<Spot, Block>();
                for (int spots = PackedRecord.ReadCount(reader); spots > 0; spots--)
                {
                    var spot = new Spot(reader.ReadUInt16(), reader.ReadUInt16());
                    var kind = (BlockKind)reader.ReadUInt16();
                    var wall = (WallKind)reader.ReadUInt16();
                    var shape = (BlockShape)reader.ReadByte();
                    byte marks = reader.ReadByte();
                    byte paint = hasPaint ? Messages.ReadUpTo(reader, Block.LastColour) : (byte)0;
                    byte wallPaint = hasPaint ? Messages.ReadUpTo(reader, Block.LastColour) : (byte)0;
                    if (!world.Contains(spot) || !BlockType.IsKnown(kind) || wall > Block.NewestWall || shape > Block.NewestShape
                        || marks > Block.EveryMark || !before.TryAdd(spot, new Block(kind, shape, wall, marks, paint, wallPaint)))
                        throw new InvalidDataException($"That cannot have been at {spot}, or it is there twice.");
                }
                if (!read.TryAdd(boss, new BossGround(world, objects, loose, before)))
                    throw new InvalidDataException($"The ground of boss {boss} is there twice.");
            }
            grounds = read;
        }

        /// <summary>
        /// What stands in the World again after a fight: how many bosses have some, and for each its number, how many, and those
        /// by the number of the Item with the Spot. Behind the grounds, of the same moment.
        /// </summary>
        internal void WriteToStand(BinaryWriter writer)
        {
            var some = grounds.Where(one => one.Value.ToStand.Count > 0).ToArray();
            writer.Write((ushort)some.Length);
            foreach (KeyValuePair<int, BossGround> one in some)
            {
                writer.Write((ushort)one.Key);
                writer.Write(one.Value.ToStand.Count);
                foreach ((ItemKind kind, Spot spot) in one.Value.ToStand)
                {
                    writer.Write((ushort)kind);
                    writer.Write((ushort)spot.X);
                    writer.Write((ushort)spot.Y);
                }
            }
        }

        /// <summary>Behind ReadGrounds.</summary>
        internal void ReadToStand(BinaryReader reader, World world, WorldObjects objects, LooseItems loose)
        {
            for (int left = reader.ReadUInt16(); left > 0; left--)
            {
                BossGround ground = GroundOf(reader.ReadUInt16(), world, objects, loose);
                if (ground.ToStand.Count > 0)
                    throw new InvalidDataException("One boss is there twice.");
                for (int things = PackedRecord.ReadCount(reader); things > 0; things--)
                {
                    var kind = (ItemKind)reader.ReadUInt16();
                    var spot = new Spot(reader.ReadUInt16(), reader.ReadUInt16());
                    if (ObjectType.Of(kind) == null || !world.Contains(spot))
                        throw new InvalidDataException($"{kind} cannot stand at {spot}.");
                    ground.Leaves(kind, spot);
                }
                if (ground.ToStand.Count == 0)
                    throw new InvalidDataException("Nothing is to stand there.");
            }
        }
    }

    /// <summary>What Great-Uncle Gulp has eaten in one World. UnclePond changes it.</summary>
    internal sealed class UncleMeals
    {
        public readonly HashSet<ItemKind> Eaten = new HashSet<ItemKind>();
        /// <summary>The day on which he had what he has Eaten.</summary>
        public long Day;
        public bool IsFed;

        public bool IsNothing => Eaten.Count == 0 && !IsFed;

        /// <summary>The day, whether he is fed, how many things he has had, and those by their numbers.</summary>
        public byte[] Pack()
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write(Day);
            writer.Write(IsFed);
            writer.Write((byte)Eaten.Count);
            foreach (ItemKind kind in Eaten.OrderBy(kind => kind))
                writer.Write((ushort)kind);
            return bytes.ToArray();
        }

        public static UncleMeals Unpack(byte[] packed, long today)
        {
            using var reader = new BinaryReader(new MemoryStream(packed));
            var read = new UncleMeals { Day = reader.ReadInt64(), IsFed = PackedRecord.ReadYesOrNo(reader) };
            int count = reader.ReadByte();
            for (int left = count; left > 0; left--)
                // Throws for None and for what this game does not know.
                read.Eaten.Add(Item.Of((ItemKind)reader.ReadUInt16()).Kind);
            if (read.Day < 0 || read.Day > today || read.Eaten.Count != count || count >= Uncle.Meals || read.IsFed && count > 0 || reader.BaseStream.Position != packed.Length)
                throw new InvalidDataException("Great-Uncle Gulp never ate like that.");
            return read;
        }
    }
}
