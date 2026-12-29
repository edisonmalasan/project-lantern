using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What Crumb's "What now?" tells for a World: docs/sandbox/ticket-ask-crumb.md, section 6.
    /// The numbers are sent and saved in SavedWorld.Been: never change one, add new ones at the end.
    /// </summary>
    public enum AdviceLine : byte
    {
        Room = 1,
        Forge = 2,
        OldHush = 3,
        RingingWood = 4,
        Sandglass = 5,
        AllTold = 6,
        CaveUnderSnow = 7,
        CaveUnderSand = 8
    }

    /// <summary>
    /// Which Mobs and bosses one character has met (taken part in beating, or got a prize from):
    /// docs/sandbox/ticket-ask-crumb.md, section 2 (#100, slice 2). Saved with the character and never taken back.
    /// A number that this game does not know is kept and passed over: a new Mob must not make a character unreadable.
    /// </summary>
    public sealed class Met
    {
        private const char Mark = 'E';

        // Their numbers, also those that this game does not know.
        private SortedSet<byte> mobs = new SortedSet<byte>();
        private SortedSet<ushort> bosses = new SortedSet<ushort>();

        /// <summary>Those that this game knows.</summary>
        public IReadOnlyCollection<MobKind> Mobs => mobs.Select(number => (MobKind)number).Where(Mob.IsKnown).ToArray();
        /// <summary>Those that this game knows.</summary>
        public IReadOnlyCollection<int> Bosses => bosses.Select(number => (int)number).Where(IsKnownBoss).ToArray();

        public bool Has(MobKind mob) => Mob.IsKnown(mob) && mobs.Contains((byte)mob);
        public bool HasBoss(int boss) => IsKnownBoss(boss) && bosses.Contains((ushort)boss);

        internal bool Add(MobKind mob)
        {
            Mob.Of(mob);
            return mobs.Add((byte)mob);
        }

        internal bool AddBoss(int boss)
        {
            if (!IsKnownBoss(boss))
                throw new ArgumentOutOfRangeException(nameof(boss), boss, "This game does not know such a boss.");
            return bosses.Add((ushort)boss);
        }

        internal void Join(Met other)
        {
            mobs.UnionWith(other.mobs);
            bosses.UnionWith(other.bosses);
        }

        /// <summary>A PackedRecord with the letter E: sorted Mob numbers, then sorted boss numbers.</summary>
        public byte[] Pack() => PackedRecord.Write(Mark, writer =>
        {
            writer.Write(mobs.Count);
            foreach (byte mob in mobs)
                writer.Write(mob);
            writer.Write(bosses.Count);
            foreach (ushort boss in bosses)
                writer.Write(boss);
        });

        /// <summary>Throws InvalidDataException, and changes nothing, if the bytes are not what Pack writes.</summary>
        public void Unpack(byte[] packed) => (mobs, bosses) = PackedRecord.Read(packed, Mark, reader =>
        {
            var readMobs = new SortedSet<byte>();
            int lastMob = 0;
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
            {
                byte number = reader.ReadByte();
                if (number <= lastMob)
                    throw new InvalidDataException($"Mob {number} is there twice or not in order.");
                readMobs.Add(number);
                lastMob = number;
            }
            var readBosses = new SortedSet<ushort>();
            int lastBoss = 0;
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
            {
                ushort number = reader.ReadUInt16();
                if (number <= lastBoss)
                    throw new InvalidDataException($"Boss {number} is there twice or not in order.");
                readBosses.Add(number);
                lastBoss = number;
            }
            return (readMobs, readBosses);
        });

        private static bool IsKnownBoss(int boss) => BossPrize.All.Any(prize => prize.Boss == boss);
    }

    /// <summary>
    /// Which of the places to be found somebody has stood in at least once in this World:
    /// docs/sandbox/ticket-ask-crumb.md, sections 6 and 11 (#100, slice 2). Filled by slice 4.
    /// </summary>
    public sealed class WorldBeen
    {
        private const char Mark = 'P';

        private SortedSet<AdviceLine> places = new SortedSet<AdviceLine>();

        public IReadOnlyCollection<AdviceLine> Places => places;

        public bool Has(AdviceLine place) => places.Contains(place);

        public bool Visit(AdviceLine place) => IsPlace(place)
            ? places.Add(place)
            : throw new ArgumentOutOfRangeException(nameof(place), place, "Only a place to be found can be visited.");

        /// <summary>A PackedRecord with the letter P: sorted AdviceLine numbers of places found.</summary>
        public byte[] Pack() => PackedRecord.Write(Mark, writer =>
        {
            writer.Write(places.Count);
            foreach (AdviceLine place in places)
                writer.Write((byte)place);
        });

        /// <summary>Throws InvalidDataException, and changes nothing, if the bytes are not what Pack writes.</summary>
        public void Unpack(byte[] packed) => places = PackedRecord.Read(packed, Mark, reader =>
        {
            var read = new SortedSet<AdviceLine>();
            int last = 0;
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
            {
                byte number = reader.ReadByte();
                if (number <= last || !IsPlace((AdviceLine)number))
                    throw new InvalidDataException($"Place {number} is unknown, twice or not in order.");
                read.Add((AdviceLine)number);
                last = number;
            }
            return read;
        });

        private static bool IsPlace(AdviceLine place) => place == AdviceLine.RingingWood || place == AdviceLine.Sandglass
            || place == AdviceLine.CaveUnderSnow || place == AdviceLine.CaveUnderSand;
    }
}
