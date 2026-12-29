using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What lies or stands in a World besides Blocks. The numbers are saved with it: never change one.</summary>
    public enum FindKind : byte
    {
        Start = 0,
        /// <summary>A lamp that is lit already.</summary>
        Lamp = 1,
        /// <summary>A fixed hook for the thread.</summary>
        Hook = 2,
        Tree = 3,
        ScrapHeap = 4,
        Glowbud = 5,
        Bed = 6,
        Lampcap = 7,
        FlatStone = 8,
        Pot = 9,
        Chest = 10,
        SpareFlame = 11,
        /// <summary>The buried Street Lamp, inside a Block of stone.</summary>
        StreetLamp = 12,
        PipeMouth = 13,
        /// <summary>Where Crumb waits to be found, in the larger World.</summary>
        Crumb = 14,
        /// <summary>The plot of the cottage that Great-Uncle Gulp has swallowed: its lowest left Spot.</summary>
        EmptyPlot = 15,
        /// <summary>His lamp, which nobody has lit yet.</summary>
        UnlitLamp = 16,
        /// <summary>At a border of the Long Meadow.</summary>
        Signpost = 17,
        /// <summary>Where Peg waits to be found, in a cellar under the City.</summary>
        Peg = 18,
        /// <summary>In the Whitewood. It has a height, as a tree has one, and so have a palm and a cactus.</summary>
        Fir = 19,
        Palm = 20,
        Cactus = 21,
        FrostMint = 22,
        Saltwort = 23
    }

    /// <summary>One object and its Spot. For a tree or a cactus that is its lowest one, and Size is how many it is high.</summary>
    public readonly struct Find
    {
        public readonly FindKind Kind;
        public readonly Spot Spot;
        public readonly int Size;

        public Find(FindKind kind, Spot spot, int size = 1)
        {
            Kind = kind;
            Spot = spot;
            Size = size;
        }

        public override string ToString() => $"{Kind} at {Spot}";
    }

    /// <summary>A cave cut for swinging, or one of the two small rooms.</summary>
    public sealed class Chamber
    {
        public readonly Area Inside;
        /// <summary>Which column of slots, from the left, and whether it is in the upper half of the rows.</summary>
        public readonly int Slot;
        public readonly bool IsUpper;
        /// <summary>The Lampcap Cellar or the Lamplighter's Room.</summary>
        public readonly bool IsSmallRoom;
        /// <summary>None in the first World.</summary>
        public ChamberKind Kind { get; internal set; }
        /// <summary>A drawn place that stands where a chamber would. Nothing is strewn in it.</summary>
        public bool IsGreatPlace => Kind >= ChamberKind.IceHall;
        /// <summary>Rows of platforms. A player stands one row above.</summary>
        public readonly List<Area> Ledges = new List<Area>();

        public Chamber(Area inside, int slot, bool isUpper, bool isSmallRoom)
        {
            Inside = inside;
            Slot = slot;
            IsUpper = isUpper;
            IsSmallRoom = isSmallRoom;
        }

        /// <summary>The row in which a player on the floor stands.</summary>
        public int Floor => Inside.Y;
        public int Middle => Inside.X + Inside.Width / 2;
    }

    /// <summary>A tunnel or a shaft, as the space that was cut.</summary>
    public readonly struct Way
    {
        public readonly Area Space;
        public readonly bool IsShaft;

        public Way(Area space, bool isShaft)
        {
            Space = space;
            IsShaft = isShaft;
        }
    }

    /// <summary>What the World maker knows and the Blocks do not say. It is saved with the World.</summary>
    public sealed class WorldPlan
    {
        public ulong Seed;
        /// <summary>From 0. Everything before it failed a check.</summary>
        public int Attempt;

        /// <summary>For each column the row of its highest ground Block, and the lowest row of the Roofline.</summary>
        public int[] Surface, LayerBorder;
        /// <summary>
        /// The lowest row that sees the sky: daylight is born from here up (Light), and a hole in a back wall shows the
        /// city (ViewBehind).
        /// </summary>
        public int SkyFrom => Surface.Min() + 1;

        public Spot Start;
        public Area Belfry;
        /// <summary>Where a player stands who has walked into the Belfry.</summary>
        public Spot BelfryFloor;
        public readonly List<Area> Houses = new List<Area>();
        /// <summary>Handmade places, the start and the houses too. Nothing is cut, filled or strewn inside.</summary>
        public readonly List<Area> Reserved = new List<Area>();
        public readonly List<Area> Entrances = new List<Area>();
        /// <summary>Flat ground for Mobs, one row high.</summary>
        public readonly List<Area> MobStretches = new List<Area>();
        public readonly List<Chamber> Chambers = new List<Chamber>();
        public readonly List<Way> Ways = new List<Way>();
        public readonly List<Area> SiltBeds = new List<Area>(), StreamBeds = new List<Area>();
        public readonly List<Find> Finds = new List<Find>();
        /// <summary>The chests that hold Grumpy Box and the Low Note.</summary>
        public Spot GrumpyBoxChest, LowNoteChest;
        /// <summary>
        /// Where everything of a Small World is or will be, of the same seed and attempt. Null in every other World.
        /// </summary>
        public SmallPlan Small;

        /// <summary>Everything in the Plan, in this order.</summary>
        internal void Write(BinaryWriter writer)
        {
            void WriteSpot(Spot spot)
            {
                writer.Write(spot.X);
                writer.Write(spot.Y);
            }
            void WriteArea(Area area)
            {
                writer.Write(area.X);
                writer.Write(area.Y);
                writer.Write(area.Width);
                writer.Write(area.Height);
            }
            void WriteAreas(List<Area> areas)
            {
                writer.Write(areas.Count);
                foreach (Area area in areas)
                    WriteArea(area);
            }
            void WriteRows(int[] rows)
            {
                writer.Write(rows.Length);
                foreach (int row in rows)
                    writer.Write(row);
            }

            writer.Write(Seed);
            writer.Write(Attempt);
            WriteRows(Surface);
            WriteRows(LayerBorder);
            WriteSpot(Start);
            WriteArea(Belfry);
            WriteSpot(BelfryFloor);
            WriteAreas(Houses);
            WriteAreas(Reserved);
            WriteAreas(Entrances);
            WriteAreas(MobStretches);
            WriteAreas(SiltBeds);
            WriteAreas(StreamBeds);
            writer.Write(Chambers.Count);
            foreach (Chamber chamber in Chambers)
            {
                WriteArea(chamber.Inside);
                writer.Write(chamber.Slot);
                writer.Write(chamber.IsUpper);
                writer.Write(chamber.IsSmallRoom);
                WriteAreas(chamber.Ledges);
            }
            writer.Write(Ways.Count);
            foreach (Way way in Ways)
            {
                WriteArea(way.Space);
                writer.Write(way.IsShaft);
            }
            writer.Write(Finds.Count);
            foreach (Find find in Finds)
            {
                writer.Write((byte)find.Kind);
                WriteSpot(find.Spot);
                writer.Write(find.Size);
            }
            WriteSpot(GrumpyBoxChest);
            WriteSpot(LowNoteChest);
        }

        /// <summary>Whether its chambers have kinds, which come after everything else.</summary>
        internal bool HasKinds => Chambers.Exists(chamber => chamber.Kind != ChamberKind.None);

        internal void WriteKinds(BinaryWriter writer)
        {
            foreach (Chamber chamber in Chambers)
                writer.Write((byte)chamber.Kind);
        }

        internal void ReadKinds(BinaryReader reader)
        {
            foreach (Chamber chamber in Chambers)
            {
                chamber.Kind = (ChamberKind)reader.ReadByte();
                if (!Enum.IsDefined(typeof(ChamberKind), chamber.Kind))
                    throw new InvalidDataException($"The Plan has a kind of chamber this game does not know: {chamber.Kind}.");
            }
        }

        /// <summary>What Write wrote, of a World so many columns wide. Throws if it cannot be one.</summary>
        internal static WorldPlan Read(BinaryReader reader, int columns)
        {
            Spot ReadSpot() => new Spot(reader.ReadInt32(), reader.ReadInt32());
            Area ReadArea() => new Area(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
            void ReadAreas(List<Area> areas)
            {
                for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
                    areas.Add(ReadArea());
            }
            int[] ReadRows()
            {
                // Asked before the memory is taken.
                if (reader.ReadInt32() != columns)
                    throw new InvalidDataException("The Plan is of a World of another width.");
                var rows = new int[columns];
                for (int x = 0; x < columns; x++)
                    rows[x] = reader.ReadInt32();
                return rows;
            }

            var plan = new WorldPlan
            {
                Seed = reader.ReadUInt64(), Attempt = reader.ReadInt32(), Surface = ReadRows(), LayerBorder = ReadRows(),
                Start = ReadSpot(), Belfry = ReadArea(), BelfryFloor = ReadSpot()
            };
            ReadAreas(plan.Houses);
            ReadAreas(plan.Reserved);
            ReadAreas(plan.Entrances);
            ReadAreas(plan.MobStretches);
            ReadAreas(plan.SiltBeds);
            ReadAreas(plan.StreamBeds);
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
            {
                var chamber = new Chamber(ReadArea(), reader.ReadInt32(), PackedRecord.ReadYesOrNo(reader), PackedRecord.ReadYesOrNo(reader));
                ReadAreas(chamber.Ledges);
                plan.Chambers.Add(chamber);
            }
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
                plan.Ways.Add(new Way(ReadArea(), PackedRecord.ReadYesOrNo(reader)));
            for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
            {
                var kind = (FindKind)reader.ReadByte();
                if (!Enum.IsDefined(typeof(FindKind), kind))
                    throw new InvalidDataException($"The Plan has a find this game does not know: {kind}.");
                plan.Finds.Add(new Find(kind, ReadSpot(), reader.ReadInt32()));
            }
            plan.GrumpyBoxChest = ReadSpot();
            plan.LowNoteChest = ReadSpot();
            return plan;
        }
    }
}
