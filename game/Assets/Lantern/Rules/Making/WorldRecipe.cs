using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Every size, count and limit of a World, as data: docs/sandbox/first-world-maker.md, section 2. Change a number
    /// there and here together. Lengths are in Blocks, places in columns and rows.
    /// </summary>
    public sealed class WorldRecipe
    {
        /// <summary>The first World, 400 x 120.</summary>
        public static WorldRecipe First => new WorldRecipe();

        public int Width = 400, Height = 120, Edge = 2;
        /// <summary>A drawn World of the tests has no chambers, no Belfry of full size and no surface line.</summary>
        public bool IsFull = true;

        // Ground
        public Amount SurfaceRows = new Amount(76, 86);
        public int SteepestStep = 2;
        /// <summary>The row of the ground at the start, the Belfry, the houses and the entrances.</summary>
        public int FlatRow = 80;
        public int StartColumn = 200;
        public Amount StartFlat = new Amount(180, 219);
        /// <summary>So many rows above the start's flat ground hold nothing solid.</summary>
        public int StartSky = 15;
        public Amount LampFromStart = new Amount(3, 6);
        public int MobStretches = 4;
        public Amount MobStretchWidth = new Amount(12, 20);
        /// <summary>Mob stretches lie more than this many columns from the start.</summary>
        public int MobStretchFromStart = 40;
        public Amount LayerBorderRows = new Amount(67, 73);
        public Amount HardBandRows = new Amount(10, 14);

        // Reserved places
        public Amount BelfryFromStart = new Amount(60, 110);
        public int BelfryFlat = 4;
        public Amount Houses = new Amount(5, 7);
        public Amount HouseWidth = new Amount(8, 12);
        public int HouseHeight = 6, HouseFlat = 2;
        /// <summary>Between any two places on the surface.</summary>
        public int PlacesApart = 4;

        // Chambers
        public int SlotColumns = 8, FirstSlot = 8, SlotWidth = 48, SlotMargin = 3;
        /// <summary>
        /// The sheet says 44 to 64 and 18 to 40. A way from an upper to a lower chamber runs in rows 41 to 43, so two
        /// rows stay whole above and below it.
        /// </summary>
        public Amount UpperRows = new Amount(46, 64), LowerRows = new Amount(18, 38);
        public Amount ChamberWidth = new Amount(20, 40), ChamberHeight = new Amount(8, 14);
        public Amount LedgeWidth = new Amount(5, 8);
        public int LedgeStep = 3, LedgeReach = 4, LedgeLevels = 3;
        public int TwoLedgesFromWidth = 28, HookFromWidth = 30, HookRow = 5;
        public int CellarWidth = 24, CellarHeight = 8, RoomWidth = 10, RoomHeight = 6;

        // Ways
        public int TunnelHeight = 3, ShaftWidth = 4, CrossingRow = 41;
        public Amount Crossings = new Amount(4, 6);
        public Amount EntranceFromStart = new Amount(15, 40);
        public int[] EntranceSlots = { 1, 6 };

        // Rough walls and loose ground
        public int RoughenOneIn = 4;
        public Amount RubblePatches = new Amount(20, 30), RubbleSize = new Amount(3, 8);
        public Amount SiltBeds = new Amount(4, 6), SiltWidth = new Amount(10, 14);
        public int SiltDepth = 3;
        public Amount StreamBeds = new Amount(3, 5), StreamWidth = new Amount(6, 10);

        // Ores
        public int BrassVeins = 16, BrassVeinsNear = 3, BrassLowestRow = 15;
        public Amount BrassVeinSize = new Amount(10, 12), Brass = new Amount(160, 192);
        public int ColdIronVeins = 5;
        public Amount ColdIronVeinSize = new Amount(8, 11), ColdIron = new Amount(40, 55);
        /// <summary>At least this many brass Blocks lie within so many columns of the start.</summary>
        public int BrassNear = 24, BrassNearColumns = 60;

        // Finds. The order is the order in which they are counted, nothing else.
        public Dictionary<FindKind, Amount> Finds = new Dictionary<FindKind, Amount>
        {
            { FindKind.Tree, new Amount(40, 46) },
            { FindKind.ScrapHeap, new Amount(30, 36) },
            { FindKind.Glowbud, new Amount(16, 20) },
            { FindKind.Bed, new Amount(8, 10) },
            { FindKind.Lampcap, new Amount(28, 34) },
            { FindKind.FlatStone, new Amount(30, 36) },
            { FindKind.Pot, new Amount(130, 145) },
            { FindKind.Chest, new Amount(8, 8) },
            { FindKind.SpareFlame, new Amount(1, 1) },
            { FindKind.StreetLamp, new Amount(1, 1) },
            { FindKind.PipeMouth, new Amount(12, 18) },
            { FindKind.Lamp, new Amount(2, 2) },
        };
        public Amount TreeHeight = new Amount(4, 7);
        public int TreesApart = 4, TreeFromStart = 3;
        public int BedsInAHouse = 2, PotsInAHouse = 2, PotsInAChamber = 2, ChestsApart = 30, FlameFromStart = 80;
        public int GlowbudsAtLamp = 4, GlowbudFromLamp = 12;
        public Amount StreetLampDepth = new Amount(3, 10), StreetLampFromStart = new Amount(40, 100);
        public Amount PipeChambers = new Amount(4, 6);
        public int PipesInAChamber = 3;
        /// <summary>Within so many columns of the start a player finds at least this much without digging.</summary>
        public int NearColumns = 40, TreeCellsNear = 24, HeapsNear = 6, GlowbudsNear = 4;

        /// <summary>Cutting corners off floors waits for the trial #26.</summary>
        public bool FloorSlopes = false;

        public int Attempts = 20;
    }
}
