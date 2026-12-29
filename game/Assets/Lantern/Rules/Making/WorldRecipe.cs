using System.Collections.Generic;
using System.Linq;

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

        /// <summary>
        /// The World of step 2, 800 x 240: docs/sandbox/first-world-maker.md, section 11, with the lands of
        /// ticket-lands-maker.md. So far its size, its areas, the Long Meadow, the chambers, loose ground, ores and finds. The
        /// numbers that are not set here are the first World's, or are not read for it yet.
        /// </summary>
        public static WorldRecipe Larger => new WorldRecipe
        {
            Width = 800, Height = 240,
            // The faces of a bank and the edges of the pond are 3 high.
            SurfaceRows = new Amount(186, 196), FlatRow = 190, SteepestStep = 3,
            StartColumn = 400, StartFlat = new Amount(380, 419),
            LayerBorderRows = new Amount(157, 163), HardBandRows = new Amount(30, 38),
            BelfryFromStart = new Amount(90, 90),
            SlotColumns = 16, FirstSlot = 16,
            SlotRows = new[] { new Amount(48, 68), new Amount(84, 104), new Amount(120, 140), new Amount(156, 174) },
            MobStretches = 8,
            Cellars = 3, CitySlots = new Amount(4, 11), PegSlots = new[] { 4, 5, 10, 11 }, PegRow = 143,
            Crossings = new Amount(6, 10), RoadRow = 120,
            // The sides are filled with stone first. Which land each of them is, the seed says later: WorldMaker.SideLands.
            Areas = new[]
            {
                new LandArea(new Amount(2, 207), BlockKind.Stone, 108),
                new LandArea(new Amount(208, 591), BlockKind.MeadowSoil, 177),
                new LandArea(new Amount(592, 797), BlockKind.Stone, 108)
            },
            SunkCity = new Area(208, 80, 384, 97),
            HouseWidth = new Amount(8, 8),
            RubblePatches = new Amount(80, 120), SiltBeds = new Amount(16, 24), StreamBeds = new Amount(12, 20),
            BrassVeins = 64, BrassLowestRow = 42, Brass = new Amount(640, 768), ColdIronVeins = 20, ColdIron = new Amount(160, 220),
            // The trees have TreeCells instead. The lampcaps are those of each Cellar.
            Finds =
            {
                [FindKind.ScrapHeap] = new Amount(60, 72), [FindKind.Glowbud] = new Amount(32, 40), [FindKind.Bed] = new Amount(6, 6),
                [FindKind.FlatStone] = new Amount(90, 110), [FindKind.Pot] = new Amount(520, 580), [FindKind.Chest] = new Amount(20, 20),
                [FindKind.SpareFlame] = new Amount(2, 2), [FindKind.PipeMouth] = new Amount(48, 72),
                // As many firs and cacti as there is room for.
                [FindKind.Fir] = new Amount(12, 40), [FindKind.Cactus] = new Amount(8, 40), [FindKind.Palm] = new Amount(2, 2),
                [FindKind.FrostMint] = new Amount(16, 20), [FindKind.Saltwort] = new Amount(16, 20)
            },
            // One more each is in a den, on the White Stair, in the Leaning Tower, in the ice hall and in the tomb.
            UpperChests = 3, LowerChests = 8, PipeChambers = new Amount(16, 24),
            CrumbPocket = new Area(397, 180, 7, 7), Crumb = new Spot(400, 182)
        };

        /// <summary>Draw a Plan before making the 2000 x 600 World. Not offered to players yet.</summary>
        public static WorldRecipe Small => new WorldRecipe
        {
            IsSmall = true, Width = SmallPlaces.Width, Height = SmallPlaces.Height, FlatRow = SmallPlaces.FlatRow
        };

        internal bool IsSmall { get; private set; }
        /// <summary>For tests and measurements. Null leaves the side to step 56.</summary>
        public bool? MirrorSmall;

        /// <summary>The ground and layouts for this Plan, in its orientation.</summary>
        public static WorldRecipe SmallFor(SmallPlan plan)
        {
            WorldRecipe recipe = Larger;
            recipe.IsSmall = true;
            recipe.Width = SmallPlaces.Width;
            recipe.Height = SmallPlaces.Height;
            recipe.Edge = SmallPlaces.Edge;
            recipe.FlatRow = SmallPlaces.FlatRow;
            recipe.SurfaceRows = new Amount(416, 426);
            recipe.LayerBorderRows = recipe.SideLandsUnder = new Amount(293, 300);
            recipe.BurrowRows = new Amount(411, 413);
            // Where one stands on the street.
            recipe.RoadRow = SmallShaft.Street + 1;
            recipe.SlotColumns = SmallChambers.Slots;
            // Where one stands in the rows of chambers: in the Caverns, over the upper road, and in the City's own row.
            recipe.SlotRows = new[] { new Amount(191, 204), new Amount(305, 318), new Amount(387, 400) };
            // Over its highest row, 380, five rows of stone and the floor of the chamber.
            recipe.PegSlots = new[] { 14, 15 };
            recipe.PegRow = 373;
            recipe.CitySlots = plan.Mirrored ? new Amount(18, 26) : new Amount(14, 22);
            recipe.StartColumn = plan.Start.X;
            // Of the 40 level columns the start is the 21st, or the 20th when turned round.
            int first = plan.Start.X - (plan.Mirrored ? 19 : 20);
            recipe.StartFlat = new Amount(first, first + 39);
            recipe.Crumb = plan.Crumb;
            recipe.CrumbPocket = plan.CrumbPocket;
            recipe.SunkCity = plan.Mirrored ? SmallPlaces.Mirrored(SmallPlaces.City) : SmallPlaces.City;
            recipe.Areas = SmallPlaces.Bands.Where(band => band.Name != "Edge")
                .Select(band => SmallArea(band, plan.Mirrored)).OrderBy(area => area.Columns.Least).ToArray();
            // In Small the drawings end at the Meadow. There are no eight level columns after them.
            recipe.SideNearer -= recipe.SideGrows.Least;
            recipe.SideGrows = new Amount(0, 185);
            return recipe;
        }

        /// <summary>Highest feet row leaving two Blocks over the cut, including the surface Block.</summary>
        public int HighestBurrowFeet(int surface, int height) => System.Math.Min(BurrowRows.Most, surface - height - 1);

        private static LandArea SmallArea(SmallBand band, bool mirrored)
        {
            Amount columns = mirrored ? new Amount(SmallPlaces.Width - 1 - band.To, SmallPlaces.Width - 1 - band.From)
                : new Amount(band.From, band.To);
            if (band.Name == "Long Meadow")
                return new LandArea(columns, BlockKind.MeadowSoil, 407);
            // The side lands start as stone, until their own ground is laid over it.
            return new LandArea(columns, BlockKind.Stone, band.Name == "Whitewood" || band.Name == "Singing Dunes" ? 293 : 0);
        }

        /// <summary>From the outer end of this side towards the Meadow, in the order of planting.</summary>
        public IEnumerable<int> PlantingColumns(SideLayout side)
        {
            int outer = side.IsEast ? Width - 1 : 0;
            if (Width == SmallPlaces.Width)
                outer = side.IsEast ? side.Parts.Last().Right : side.Parts.First().X;
            for (int i = SideGrows.Least; i <= SideGrows.Most; i++)
                yield return side.IsEast ? outer - i : outer + i;
        }

        /// <summary>
        /// The lands from west to east. None in the first World, which has
        /// its own steps and its own checks.
        /// </summary>
        public LandArea[] Areas = System.Array.Empty<LandArea>();
        /// <summary>So many columns from the next land on, a land is that land wherever one stands.</summary>
        public int LandHoldsFrom = 32;
        /// <summary>The fixed place under the Meadow. The Belfry is one too.</summary>
        public Area SunkCity;
        /// <summary>How high the Meadow's rolling hills are, and the hill of its mill.</summary>
        public Amount HillHigh = new Amount(4, 6);
        public int MillHigh = 6;
        /// <summary>The stone in the Meadow's soil: never more than one Block in five.</summary>
        public Amount StonePatches = new Amount(30, 40), StonePatchWidth = new Amount(3, 6), StonePatchHeight = new Amount(1, 3);
        /// <summary>The lowest rows of the side lands, how deep the snow and the sand lie, and how far a border strays to each side.</summary>
        public Amount SideLandsUnder = new Amount(108, 116), SnowDeep = new Amount(3, 6), SandDeep = new Amount(2, 8);
        public int BorderStrays = 8;
        /// <summary>In which rows one stands at the doors of the ice hall, in the burrow under the tomb and in the Old Mine.</summary>
        public Amount HallRows = new Amount(156, 165), TombRows = new Amount(156, 161), MineRows = new Amount(48, 61);
        /// <summary>And in the room of the Mother Lode, deep in the hard band.</summary>
        public int LodeRow = 15;
        /// <summary>In the ground of each side land. With the ore never more than one Block in five that does not count for it.</summary>
        public Amount SideStonePatches = new Amount(100, 140), IcePatches = new Amount(60, 80), IcePatchWidth = new Amount(4, 9);
        /// <summary>Nothing is cut or strewn in the pocket. Crumb waits in it, one Block wide and two high.</summary>
        public Area CrumbPocket;
        public Spot Crumb;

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
        /// The rows of chambers, from the lowest: a chamber's inside fits between them. The sheet says 18 to 40 and 44 to
        /// 64. A way from an upper to a lower chamber runs in rows 41 to 43, so two rows stay whole above and below it.
        /// </summary>
        public Amount[] SlotRows = { new Amount(18, 38), new Amount(46, 64) };
        /// <summary>Of a larger World: how many Lampcap Cellars it has, and in which slot columns they may be.</summary>
        public int Cellars = 1;
        public Amount CitySlots;
        /// <summary>The slot columns that may have Peg's cellar, and the lowest row of its walls.</summary>
        public int[] PegSlots;
        public int PegRow;

        /// <summary>Which row of slots a chamber is in, or -1.</summary>
        public int SlotRowOf(Chamber chamber) => SlotRowAt(chamber.Floor);
        public int SlotRowAt(int feet) => System.Array.FindIndex(SlotRows, rows => rows.Contains(feet));
        public Amount ChamberWidth = new Amount(20, 40), ChamberHeight = new Amount(8, 14);
        public Amount LedgeWidth = new Amount(5, 8);
        public int LedgeStep = 3, LedgeReach = 4, LedgeLevels = 3;
        public int TwoLedgesFromWidth = 28, HookFromWidth = 30, HookRow = 5;
        public int CellarWidth = 24, CellarHeight = 8, RoomWidth = 10, RoomHeight = 6;

        /// <summary>
        /// Of the kinds of chambers: how thick the ice of a wide crevasse is, how many niches of clear ice the Whitewood has with
        /// the one under the frozen fall, and how many pots a jar cellar has, a narrow one and a wide one.
        /// </summary>
        public Amount IceWallWidth = new Amount(4, 6), ClearNiches = new Amount(4, 6), JarsInACellar = new Amount(6, 9);

        // Ways
        public int TunnelHeight = 3, ShaftWidth = 4;
        /// <summary>So many rows under the upper row of chambers runs the way to the lower one.</summary>
        public int CrossingUnder = 5;
        public Amount Crossings = new Amount(4, 6);
        public Amount EntranceFromStart = new Amount(15, 40);
        /// <summary>The larger World has none: the ways down of its side lands are where SideLayout says.</summary>
        public int[] EntranceSlots = { 1, 6 };
        /// <summary>
        /// The road below each side land: the row one stands in on it, 0 for none, and how high it is. In each of its
        /// chambers there is a place so wide and so high with nothing in it.
        /// </summary>
        public int RoadRow, RoadHeight = 6, RoadRoomWidth = 6, RoadRoomHeight = 8;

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
        /// <summary>DarkTreeHeight is that of the trees round the dead one.</summary>
        public Amount TreeHeight = new Amount(4, 7), DarkTreeHeight = new Amount(6, 8);
        /// <summary>
        /// The trees of the Meadow, how many columns from one to the next, and how many Spots of timber they hold
        /// together at least: what four players need (C65). An oak to swing from is so far from the next one.
        /// </summary>
        public Amount MeadowTreeHeight = new Amount(5, 8), MeadowTreesApart = new Amount(3, 4), OaksApart = new Amount(7, 9);
        public int TreeCells = 177;
        /// <summary>
        /// Counted from the World's edge (in Small, from the outermost drawn column): where something may grow, from which column on it is the half nearer
        /// to the Meadow, and how many columns from one to the next.
        /// </summary>
        public Amount SideGrows = new Amount(14, 207), FirHeight = new Amount(6, 12), PalmHeight = new Amount(6, 9);
        public int SideNearer = 105, SideTreesApart = 5, HerbsApart = 4, CactusHeight = 3, CactusFromHook = 3;
        /// <summary>
        /// Under the Meadow: the rows in which one stands in a burrow, how many columns it is level before it goes one up or
        /// down, and its dens.
        /// </summary>
        public Amount BurrowRows = new Amount(178, 181), BurrowLevel = new Amount(3, 8), Dens = new Amount(3, 4);
        public int DenWidth = 8, DenHeight = 5, DensApart = 4;
        public int TreesApart = 4, TreeFromStart = 3;
        public int BedsInAHouse = 2, PotsInAHouse = 2, PotsInAChamber = 2, ChestsApart = 30, FlameFromStart = 80, FlamesApart = 150;
        /// <summary>Chests in chambers, besides the one under the near way down and the two with a fixed thing.</summary>
        public int UpperChests = 2, LowerChests = 2;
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

    /// <summary>One land of a larger World: its columns, and what its ground is made of from the surface down to a row.</summary>
    public readonly struct LandArea
    {
        public readonly Amount Columns;
        public readonly BlockKind Ground;
        /// <summary>The lowest row of its own ground. Below lies stone, as everywhere.</summary>
        public readonly int Down;

        public LandArea(Amount columns, BlockKind ground, int down = 0)
        {
            Columns = columns;
            Ground = ground;
            Down = down;
        }
    }
}
