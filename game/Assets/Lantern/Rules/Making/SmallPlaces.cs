using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What a reserved place of the Small World is for. The numbers will be saved: never change one.</summary>
    public enum SmallKind : byte
    {
        Road = 0,
        /// <summary>A room or a drawing that stands there from step 3 on.</summary>
        Footprint = 1,
        /// <summary>Kept whole for a hall of a later step.</summary>
        LaterHall = 2,
        /// <summary>It stays dry in step 3.</summary>
        Basin = 3,
        /// <summary>The way into another place, which its For names.</summary>
        Approach = 4,
        /// <summary>Where a flame, a rare find or the second wick stands.</summary>
        Nook = 5,
        Wick = 6
    }

    /// <summary>From where a place is entered. The numbers will be saved: never change one.</summary>
    public enum SmallSide : byte
    {
        None = 0, West = 1, East = 2, Both = 3, Top = 4, Bottom = 5, Surface = 6, Sky = 7
    }

    /// <summary>What fills a basin later. The numbers will be saved: never change one.</summary>
    public enum BasinKind : byte
    {
        Water = 0, Molten = 1
    }

    /// <summary>One reserved rectangle of the Small World.</summary>
    public sealed class SmallPlace
    {
        public readonly string Name;
        public readonly SmallKind Kind;
        public readonly Area Bounds;
        public readonly SmallSide Side;
        /// <summary>The place it leads to or lies in, or null.</summary>
        public readonly string For;

        public SmallPlace(SmallKind kind, string name, Area bounds, SmallSide side, string isFor = null)
        {
            Name = name;
            Kind = kind;
            Bounds = bounds;
            Side = side;
            For = isFor;
        }

        /// <summary>The same in the World turned round.</summary>
        public SmallPlace Mirrored() =>
            new SmallPlace(Kind, Name, SmallPlaces.Mirrored(Bounds), SmallPlaces.Mirrored(Side), For);

        public override string ToString() => $"{Kind} {Name} {Bounds} {Side}" + (For == null ? "" : $" for {For}");
    }

    /// <summary>A basin with what will be filled of it: each fill is the inside up to and with its top row.</summary>
    public sealed class SmallBasin
    {
        /// <summary>The place that is its outline.</summary>
        public readonly string Name;
        public readonly BasinKind Kind;
        public readonly IReadOnlyList<Area> Fills;

        public SmallBasin(string name, BasinKind kind, params Area[] fills)
        {
            Name = name;
            Kind = kind;
            Fills = fills;
        }

        /// <summary>The same in the World turned round, its fills again from west to east.</summary>
        public SmallBasin Mirrored() => new SmallBasin(Name, Kind, Fills.Reverse().Select(fill => SmallPlaces.Mirrored(fill)).ToArray());

        public override string ToString() => $"{Name} {Kind} {string.Join(", ", Fills)}";
    }

    /// <summary>A land of the Small World by its columns. Only a name: some have no LandKind yet.</summary>
    public readonly struct SmallBand
    {
        public readonly string Name;
        public readonly int From, To;

        public SmallBand(string name, int from, int to)
        {
            Name = name;
            From = from;
            To = to;
        }

        public override string ToString() => $"{Name} {From}..{To}";
    }

    /// <summary>In which Spots the left foot of one nook may stand.</summary>
    public readonly struct NookWindow
    {
        public readonly string Name;
        public readonly Area Feet;

        public NookWindow(string name, Area feet)
        {
            Name = name;
            Feet = feet;
        }

        public override string ToString() => $"{Name} {Feet}";
    }

    /// <summary>
    /// What is reserved in every Small World before its seed says anything: docs/sandbox/ticket-small-world.md. It is a
    /// copy of docs/sandbox/maker/places.toml: change the sheet first, let tools/check_places.py look at it, then change
    /// this. A test holds each line to the sheet. All as in the World that is not turned round, with the Belfry to the
    /// east of the start.
    /// </summary>
    public static class SmallPlaces
    {
        public const int Width = 2000, Height = 600;
        /// <summary>So many columns at both ends and rows at the bottom are the World's edge.</summary>
        public const int Edge = 2;
        /// <summary>The highest ground Block where the surface is flat.</summary>
        public const int FlatRow = 420;
        /// <summary>A nook is this wide and high.</summary>
        public const int NookWidth = 4, NookHeight = 3;

        /// <summary>What is the Sunk City by its place.</summary>
        public static readonly Area City = new Area(682, 270, 426, 141);

        /// <summary>From west to east.</summary>
        public static readonly IReadOnlyList<SmallBand> Bands = new[]
        {
            new SmallBand("Edge", 0, 1),
            new SmallBand("Long Shore", 2, 151),
            new SmallBand("Locked Library", 152, 271),
            new SmallBand("Bad Orchard", 272, 461),
            new SmallBand("Whitewood", 462, 681),
            new SmallBand("Long Meadow", 682, 1107),
            new SmallBand("Singing Dunes", 1108, 1347),
            new SmallBand("Big Green", 1348, 1647),
            new SmallBand("Leaf Deep", 1648, 1867),
            new SmallBand("Short Shore", 1868, 1997),
            new SmallBand("Edge", 1998, 1999)
        };

        private const SmallKind Road = SmallKind.Road, Footprint = SmallKind.Footprint, LaterHall = SmallKind.LaterHall,
            Basin = SmallKind.Basin, Approach = SmallKind.Approach, Nook = SmallKind.Nook, Wick = SmallKind.Wick;

        private const SmallSide None = SmallSide.None, West = SmallSide.West, East = SmallSide.East, Both = SmallSide.Both,
            Top = SmallSide.Top, Bottom = SmallSide.Bottom, Surface = SmallSide.Surface, Sky = SmallSide.Sky;

        /// <summary>In the order of the sheet.</summary>
        public static readonly IReadOnlyList<SmallPlace> All = new[]
        {
            // Main roads and shafts.
            Place(Road, "road_street", 276, 350, 1588, 7, Both),
            Place(Road, "road_upper_caverns_west", 12, 250, 144, 7, East),
            Place(Road, "road_upper_caverns_library_drop", 152, 228, 96, 7, Both),
            Place(Road, "road_upper_caverns_east", 244, 250, 1744, 7, Both),
            Place(Road, "road_lower_caverns", 12, 140, 1976, 7, Both),
            Place(Road, "road_low_fires", 12, 56, 1976, 7, Both),
            Place(Road, "shaft_300", 300, 56, 4, 301, Top),
            Place(Road, "shaft_500", 500, 56, 4, 301, Top),
            Place(Road, "shaft_700", 700, 56, 4, 301, Top),
            Place(Road, "shaft_900", 900, 2, 4, 355, Top),
            Place(Road, "shaft_1100", 1100, 56, 4, 301, Top),
            Place(Road, "shaft_1300", 1300, 56, 4, 301, Top),
            Place(Road, "shaft_1500", 1500, 56, 4, 301, Top),
            Place(Road, "shaft_1700", 1700, 56, 4, 301, Top),
            Place(Approach, "library_drop_shaft_west", 152, 228, 4, 29, Both, "road_upper_caverns_library_drop"),
            Place(Approach, "library_drop_shaft_east", 244, 228, 4, 29, Both, "road_upper_caverns_library_drop"),

            // Named footprints and rooms.
            Place(Footprint, "snowy_approach", 462, 420, 34, 48, Both),
            Place(Road, "upper_ice_way", 480, 386, 202, 4, Both),
            Place(Footprint, "ice_hall", 520, 385, 40, 14, Both),
            Place(Footprint, "great_cave", 530, 139, 90, 58, Both),
            Place(Footprint, "old_mine", 710, 139, 90, 12, Both),
            Place(Approach, "old_mine_lift", 729, 151, 4, 100, Top, "old_mine"),
            Place(Footprint, "mother_lode", 1010, 82, 40, 24, Top),
            Place(Approach, "mother_lode_shaft", 1022, 106, 4, 35, Top, "mother_lode"),
            Place(Footprint, "wheelhouse", 914, 348, 64, 26, Both),
            Place(Footprint, "bad_orchard_bed", 310, 332, 80, 8, None),
            Place(Footprint, "bad_orchard_soft_1", 306, 416, 12, 7, Surface),
            Place(Footprint, "bad_orchard_soft_2", 338, 416, 12, 7, Surface),
            Place(Footprint, "bad_orchard_soft_3", 380, 416, 12, 7, Surface),
            Place(Footprint, "bad_orchard_wasp_1", 322, 415, 12, 6, Surface),
            Place(Footprint, "bad_orchard_wasp_2", 356, 415, 12, 6, Surface),
            Place(Footprint, "good_apples_gallery", 312, 400, 84, 14, Top),
            Place(Approach, "good_apples_shaft", 368, 400, 4, 21, Top, "good_apples_gallery"),
            Place(Footprint, "last_bite_hall", 340, 361, 48, 34, Both),
            Place(Approach, "last_bite_stalk", 362, 394, 4, 7, Top, "last_bite_hall"),
            Place(Approach, "last_bite_exit", 388, 350, 10, 15, East, "last_bite_hall"),
            Place(Footprint, "lampcap_cave_1", 340, 188, 64, 32, Top),
            Place(Approach, "lampcap_cave_1_skylight", 396, 190, 4, 61, Top, "lampcap_cave_1"),
            Place(Footprint, "lampcap_cave_2", 1520, 188, 64, 32, Top),
            Place(Approach, "lampcap_cave_2_skylight", 1576, 190, 4, 61, Top, "lampcap_cave_2"),
            Place(Approach, "lampcap_lake_shaft_west", 1514, 184, 8, 7, West, "lampcap_lake"),
            Place(Approach, "lampcap_lake_shaft_east", 1582, 184, 8, 7, East, "lampcap_lake"),
            Place(Footprint, "leaf_deep_walk", 1656, 396, 208, 6, Both),
            Place(Approach, "leaf_deep_stair_west", 1656, 350, 4, 71, Both, "leaf_deep_walk"),
            Place(Approach, "leaf_deep_stair_mid", 1780, 396, 4, 25, Top, "leaf_deep_walk"),
            Place(Approach, "leaf_deep_stair_east", 1860, 350, 4, 71, Both, "leaf_deep_walk"),
            Place(Footprint, "leaf_deep_roof_1", 1664, 402, 18, 23, Both),
            Place(Footprint, "leaf_deep_cellar_1", 1664, 381, 18, 10, Top),
            Place(Approach, "leaf_deep_cellar_1_shaft", 1671, 381, 4, 16, Top, "leaf_deep_cellar_1"),
            Place(Footprint, "leaf_deep_roof_2", 1752, 402, 18, 23, Both),
            Place(Footprint, "leaf_deep_cellar_2", 1752, 381, 18, 10, Top),
            Place(Approach, "leaf_deep_cellar_2_shaft", 1759, 381, 4, 16, Top, "leaf_deep_cellar_2"),
            Place(Footprint, "old_rustle", 1698, 397, 48, 44, Surface),
            Place(Footprint, "wrong_way_up", 1786, 421, 54, 30, Surface),
            Place(Footprint, "house_oak_west", 682, 420, 11, 24, Both),
            Place(Footprint, "house_oak_east", 1097, 420, 11, 24, Both),
            Place(Footprint, "shared_water_1", 1294, 417, 27, 24, Both),
            Place(Footprint, "shared_water_2", 1321, 417, 27, 24, Both),
            Place(Footprint, "tucked_in_tomb_steps", 1313, 421, 16, 3, Both),
            Place(Approach, "tucked_in_tomb_shaft", 1314, 386, 4, 38, Top, "tucked_in_tomb_stamp"),
            Place(Road, "upper_dunes_way", 1108, 386, 236, 4, Both),
            Place(Footprint, "tucked_in_tomb_stamp", 1302, 385, 40, 16, Both),
            Place(Approach, "tucked_in_tomb_way_down", 1320, 350, 4, 37, Bottom, "tucked_in_tomb_stamp"),
            Place(Footprint, "stopped_shrine_1", 422, 248, 28, 16, Both),
            Place(Footprint, "stopped_shrine_2", 1380, 138, 28, 16, Both),
            Place(Footprint, "hanging_rain", 1902, 138, 40, 26, Both),
            Place(Footprint, "the_webs", 620, 248, 40, 20, Both),
            Place(Footprint, "dark_square", 716, 348, 54, 22, Both),
            Place(Footprint, "sunk_ballroom", 1038, 348, 48, 28, Both),
            Place(Footprint, "glass_cave", 1150, 248, 40, 20, Both),
            Place(Footprint, "great_pipe", 816, 140, 20, 117, Both),

            // Traps and their side ways.
            Place(Footprint, "trap_pin_organ", 746, 306, 28, 11, Both),
            Place(Approach, "trap_pin_organ_way_west", 700, 306, 46, 4, West, "trap_pin_organ"),
            Place(Approach, "trap_pin_organ_way_east", 774, 306, 126, 4, East, "trap_pin_organ"),
            Place(Footprint, "trap_spring_plate", 958, 250, 24, 14, Both),
            Place(Footprint, "trap_hour_weight", 1200, 178, 32, 17, Both),
            Place(Approach, "trap_hour_weight_way_west", 1100, 181, 100, 4, West, "trap_hour_weight"),
            Place(Approach, "trap_hour_weight_way_east", 1232, 178, 68, 4, East, "trap_hour_weight"),
            Place(Footprint, "trap_steam_valve", 946, 350, 20, 8, Both, "wheelhouse"),
            Place(Footprint, "trap_popper_mine", 1540, 137, 24, 12, Both),

            // Dry basins and their shafts.
            Place(Basin, "basin_1", 180, 20, 40, 14, East),
            Place(Approach, "basin_1_landing", 220, 33, 6, 4, East, "basin_1"),
            Place(Approach, "basin_1_shaft", 222, 33, 4, 24, Top, "basin_1"),
            Place(Basin, "basin_2", 680, 20, 40, 14, East),
            Place(Approach, "basin_2_landing", 720, 33, 6, 4, East, "basin_2"),
            Place(Approach, "basin_2_shaft", 722, 33, 4, 24, Top, "basin_2"),
            Place(Basin, "basin_3", 1180, 20, 40, 14, East),
            Place(Approach, "basin_3_landing", 1220, 33, 6, 4, East, "basin_3"),
            Place(Approach, "basin_3_shaft", 1222, 33, 4, 24, Top, "basin_3"),
            Place(Basin, "basin_4", 1680, 20, 40, 14, East),
            Place(Approach, "basin_4_landing", 1720, 33, 6, 4, East, "basin_4"),
            Place(Approach, "basin_4_shaft", 1722, 33, 4, 24, Top, "basin_4"),
            Place(Basin, "lampcap_lake", 1520, 166, 64, 22, Both),

            // Kept clear for later halls.
            Place(LaterHall, "long_shore_sea", 4, 395, 140, 50, Surface),
            Place(LaterHall, "ice_hollow", 1066, 324, 10, 6, East),
            Place(Approach, "ice_hollow_approach", 1076, 324, 24, 4, East, "ice_hollow"),
            Place(LaterHall, "sea_gate", 1930, 400, 34, 46, Surface),
            Place(LaterHall, "library", 160, 238, 80, 230, Surface),
            Place(LaterHall, "reading_room", 180, 270, 28, 46, Top, "library"),
            Place(LaterHall, "front_steps", 188, 419, 44, 24, Surface, "library"),
            Place(LaterHall, "loading_ramp", 248, 420, 24, 10, Surface),
            Place(LaterHall, "fairground", 1420, 419, 54, 20, Surface),
            Place(LaterHall, "glass_hall", 1520, 360, 54, 48, West),
            Place(Approach, "glass_hall_approach", 1516, 350, 4, 16, West, "glass_hall"),
            Place(LaterHall, "exchange", 542, 270, 40, 26, West),
            Place(Approach, "exchange_approach", 538, 250, 4, 26, West, "exchange"),
            Place(LaterHall, "stitch_hall", 936, 294, 36, 24, West),
            Place(Approach, "stitch_hall_approach", 932, 250, 4, 50, West, "stitch_hall"),
            Place(LaterHall, "press_hall", 1200, 270, 40, 24, West),
            Place(Approach, "press_hall_approach", 1196, 250, 4, 26, West, "press_hall"),
            Place(LaterHall, "heartworks_tower_room", 996, 274, 40, 26, West),
            Place(Approach, "heartworks_tower_room_approach", 992, 250, 4, 30, West, "heartworks_tower_room"),
            Place(LaterHall, "cistern_tank", 1330, 194, 39, 20, West),
            Place(Approach, "cistern_tank_approach", 1326, 210, 4, 47, West, "cistern_tank"),
            Place(LaterHall, "star_machine", 1720, 158, 80, 80, West),
            Place(Approach, "star_machine_approach", 1716, 140, 4, 24, West, "star_machine"),
            Place(LaterHall, "windy_rods", 460, 490, 44, 26, Sky),
            Place(LaterHall, "first_tower", 218, 484, 64, 44, Sky),
            Place(LaterHall, "half_tower", 718, 484, 64, 44, Sky),
            Place(LaterHall, "third_tower", 1218, 484, 64, 44, Sky),
            Place(LaterHall, "hour_tower", 1718, 484, 64, 44, Sky),
            Place(LaterHall, "great_clock", 978, 554, 44, 28, Sky),
            Place(LaterHall, "all_about_me", 1050, 544, 52, 52, Sky),

            // The ways to rare 1 and rare 2.
            Place(Approach, "rare_1_shaft", 584, 386, 4, 17, Bottom, "rare_1"),
            Place(Approach, "rare_1_landing", 588, 399, 6, 4, West, "rare_1"),
            Place(Approach, "big_green_rare_2_shaft", 1600, 350, 4, 71, Both, "rare_2"),
            Place(Approach, "big_green_rare_2_landing", 1604, 399, 20, 4, West, "rare_2"),

            // The 23 nooks, here at their targets, and wick 1.
            Place(Wick, "wick_1", 743, 355, 1, 1, Both, "dark_square"),
            Place(Nook, "flame_1", 700, 400, 4, 3, West),
            Place(Nook, "flame_2", 1150, 400, 4, 3, West),
            Place(Nook, "flame_3", 540, 351, 4, 3, Both),
            Place(Nook, "flame_4", 854, 351, 4, 3, Both),
            Place(Nook, "flame_5", 1310, 351, 4, 3, Both),
            Place(Nook, "flame_6", 1470, 351, 4, 3, Both),
            Place(Nook, "flame_7", 282, 141, 4, 3, Both),
            Place(Nook, "flame_8", 480, 141, 4, 3, Both),
            Place(Nook, "flame_9", 870, 141, 4, 3, Both),
            Place(Nook, "flame_10", 1120, 141, 4, 3, Both),
            Place(Nook, "flame_11", 1460, 141, 4, 3, Both),
            Place(Nook, "flame_12", 1830, 141, 4, 3, Both),
            Place(Nook, "rare_1", 590, 400, 4, 3, West),
            Place(Nook, "rare_2", 1620, 400, 4, 3, West),
            Place(Nook, "rare_3", 430, 351, 4, 3, Both),
            Place(Nook, "rare_4", 1006, 351, 4, 3, Both),
            Place(Nook, "rare_5", 1390, 351, 4, 3, Both),
            Place(Nook, "rare_6", 1790, 351, 4, 3, Both),
            Place(Nook, "rare_7", 378, 141, 4, 3, Both),
            Place(Nook, "rare_8", 954, 141, 4, 3, Both),
            Place(Nook, "rare_9", 1260, 141, 4, 3, Both),
            Place(Nook, "rare_10", 1620, 141, 4, 3, Both),
            Place(Nook, "wick_2", 1970, 141, 4, 3, Both)
        };

        /// <summary>The fills of the basins. The Cistern's tank is a hall of a later step with water in it.</summary>
        public static readonly IReadOnlyList<SmallBasin> Basins = new[]
        {
            new SmallBasin("basin_1", BasinKind.Molten, new Area(182, 22, 36, 9)),
            new SmallBasin("basin_2", BasinKind.Molten, new Area(682, 22, 36, 9)),
            new SmallBasin("basin_3", BasinKind.Molten, new Area(1182, 22, 36, 9)),
            new SmallBasin("basin_4", BasinKind.Molten, new Area(1682, 22, 36, 9)),
            // The divider stands between the two, three columns wide.
            new SmallBasin("lampcap_lake", BasinKind.Water, new Area(1522, 168, 48, 16), new Area(1573, 168, 9, 16)),
            new SmallBasin("cistern_tank", BasinKind.Water, new Area(1332, 196, 35, 12))
        };

        /// <summary>Where each nook may stand, in the order in which they are placed.</summary>
        public static readonly IReadOnlyList<NookWindow> Windows = new[]
        {
            InACellar("flame_1", 660, 850),
            InACellar("flame_2", 1150, 1350),
            OnTheStreet("flame_3", 340, 620),
            OnTheStreet("flame_4", 760, 960),
            OnTheStreet("flame_5", 1240, 1359),
            OnTheStreet("flame_6", 1440, 1600),
            OnTheLowRoad("flame_7", 170, 380),
            OnTheLowRoad("flame_8", 480, 660),
            OnTheLowRoad("flame_9", 740, 940),
            OnTheLowRoad("flame_10", 1040, 1200),
            OnTheLowRoad("flame_11", 1300, 1560),
            OnTheLowRoad("flame_12", 1720, 1850),
            // Rare 1 and rare 2 have a way of their own, which leads to one Spot.
            new NookWindow("rare_1", new Area(590, 400, 1, 1)),
            new NookWindow("rare_2", new Area(1620, 400, 1, 1)),
            OnTheStreet("rare_3", 340, 700),
            OnTheStreet("rare_4", 900, 1150),
            OnTheStreet("rare_5", 1240, 1450),
            OnTheStreet("rare_6", 1700, 1850),
            OnTheLowRoad("rare_7", 300, 480),
            OnTheLowRoad("rare_8", 760, 980),
            OnTheLowRoad("rare_9", 1100, 1300),
            OnTheLowRoad("rare_10", 1440, 1650),
            OnTheLowRoad("wick_2", 1860, 1990)
        };

        public static Area Mirrored(Area area) => new Area(Width - area.X - area.Width, area.Y, area.Width, area.Height);
        public static Spot Mirrored(Spot spot) => new Spot(Width - 1 - spot.X, spot.Y);
        public static SmallSide Mirrored(SmallSide side) => side == West ? East : side == East ? West : side;

        private static SmallPlace Place(SmallKind kind, string name, int x, int y, int width, int height, SmallSide side,
            string isFor = null) =>
            new SmallPlace(kind, name, new Area(x, y, width, height), side, isFor);

        // The whole nook stands in these columns. On a road its feet are in the road's lowest free row: lower is the
        // road's floor, and higher nothing leads into it.
        private static NookWindow OnTheStreet(string name, int first, int last) => In(name, first, last, 351, 351);
        private static NookWindow OnTheLowRoad(string name, int first, int last) => In(name, first, last, 141, 141);
        private static NookWindow InACellar(string name, int first, int last) => In(name, first, last, 395, 415);

        private static NookWindow In(string name, int first, int last, int low, int high) =>
            new NookWindow(name, new Area(first, low, last - first + 2 - NookWidth, high - low + 1));
    }
}
