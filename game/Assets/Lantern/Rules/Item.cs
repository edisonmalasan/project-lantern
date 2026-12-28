using System;

namespace Lantern.Rules
{
    /// <summary>
    /// Everything that can lie in a bag. The numbers are in saved characters and Worlds: never change one, and never
    /// use one again for another kind. Add new kinds at the end, here and in the table in Item.
    /// </summary>
    public enum ItemKind : ushort
    {
        None = 0,
        Stone = 1,
        Rubble = 2,
        Silt = 3,
        Timber = 4,
        BrassOre = 5,
        Lamp = 6,
        StrayHand = 7,
        HardStone = 8,
        ColdIronOre = 9,
        FlatStone = 10,
        CandleWax = 11,
        BedSpring = 12,
        LampOil = 13,
        Lampcap = 14,
        Scrap = 15,
        SnipperIron = 16,
        LeadPipe = 17,
        SiltPearl = 18,
        PaperWing = 19,
        Button = 20,
        Felt = 21,
        ThreadWax = 22,
        BellBronze = 23,
        Workbench = 24,
        Platform = 25,
        Springbow = 26,
        PocketCandle = 27,
        WalkingKettle = 28,
        NineSkips = 29,
        Chest = 30,
        Door = 31,
        Table = 32,
        Chair = 33,
        Bed = 34,
        PracticeDummy = 35,
        Forge2 = 36,
        BrassBar = 37,
        Glass = 38,
        Brick = 39,
        Hook = 40,
        LampPost = 41,
        PaperLantern = 42,
        PearlLamp = 43,
        SnipperAxe = 44,
        SnipperHammer = 45,
        RopeShot = 46,
        BellPick = 47,
        Popper = 48,
        DinnerBell = 49,
        ScrapPick = 50,
        Axe = 51,
        StreetLamp = 52,
        LowNote = 53,
        GrumpyBox = 54,
        FeltSoles = 55,
        SecondKnot = 56,
        SpareFuse = 57,
        PorchLight = 58,
        ButtonMice = 59,
        LamplighterCage = 60,
        Doorknocker = 61,
        Jelly = 62,
        FlowerSeed = 63,
        Honey = 64,
        BouncingBoots = 65,
        Glowbud = 66,
        MeadowSoil = 67,
        // The Hill Ram's, the Crowcoat's and the Chimney Mole's things, and acorns.
        MossWool = 68,
        RootHorn = 69,
        HardHead = 70,
        PatchCloth = 71,
        TurnipLantern = 72,
        TurnipGrin = 73,
        Velvet = 74,
        DirtyFingernails = 75,
        Acorn = 76,
        // What Great-Uncle Gulp gives: what is worn, and his four weapons. And what stays in the World after his first defeat there.
        SoftLanding = 77,
        PondOnAStick = 78,
        StayThere = 79,
        TenDrops = 80,
        LittleUncle = 81,
        Boat = 82,
        AppleTree = 83,
        LamplighterCoat = 84,
        LamplighterBoots = 85,
        RestPotion = 86,
        SleepyBells = 87,
        /// <summary>Never in a bag: a character has it or not, SavedCharacter.HasReel.</summary>
        Reel = 88,
        /// <summary>The first one: everybody has it, for nothing.</summary>
        Hammer = 89,
        Snow = 90,
        FrozenSoil = 91,
        Ice = 92,
        Sand = 93,
        Sandstone = 94,
        CutSandstone = 95,
        FirCone = 96,
        Cactus = 97,
        FrostMint = 98,
        Saltwort = 99,
        DandelionDown = 100,
        RoundEyes = 101,
        // 102 to 109 are given out as well.
        Fur = 110,
        OneMoreCoat = 111,
        SnowRoller = 112,
        WhiteHide = 113,
        Claw = 114,
        HoldYourBreath = 115,
        SummerGem = 116,
        ThumbSkates = 117,
        Icicle = 118,
        // 119 is given out as well.
        BucketAndSpade = 120,
        Bandage = 121,
        ShoppingList = 122,
        StoneWall = 123,
        TimberWall = 124,
        BrickWall = 125,
        GlassWall = 126,
        Bone = 127,
        ThighBone = 128,
        StripedSkin = 129,
        LongBone = 130,
        ParasolHat = 131,
        BellPull = 132,
        UnderGlass = 133,
        Sacking = 134,
        WoodenHead = 135,
        CamelSpit = 136,
        Bun = 137,
        ColdBun = 138,
        PaintPot = 139,
        Brush = 140,
        PaintRoller = 141,
        Scraper = 142,
        Stamp = 143,
        MapLetter = 144,
        ReturnedPost = 145,
        OtherBoot = 146,
        Forge3 = 147,
        ColdIronBar = 148,
        Chestnut = 149,
        Conker = 150,
        ColdNose = 151,
        LongSting = 152,
        ClaimTicket = 153,
        HouseNail = 154,
        Latchkey = 155,
        HouseDoor = 156,
        HouseTable = 157,
        HouseChair = 158,
        HouseBed = 159,
        HouseChest = 160,
        HouseLamp = 161,
        TurnipLamp = 162,
        ConeLamp = 163,
        ShadeLamp = 164,
        // 165 and 166 are given out as well.
        BrewingShelf = 167
    }

    /// <summary>What is worn beside the bag, one of each. The right one comes out by itself.</summary>
    public enum Tool
    {
        None,
        Pick,
        Axe,
        Hammer
    }

    /// <summary>The pages of the bag, in the order in which sorting puts them.</summary>
    public enum ItemGroup
    {
        Weapon,
        /// <summary>What you place: Blocks and lamps.</summary>
        Block,
        Material,
        Potion,
        Other
    }

    /// <summary>What is true for every thing of one kind.</summary>
    public sealed class Item
    {
        // How many go to a place: Blocks, materials and special shots Many, for they are used up by the hundred. A lamp
        // lies with the Blocks. Buns and paint tools go one to a place. Everything else that is the same in every way Some.
        private const int Many = 999, Some = 99;

        // In the order of the numbers in ItemKind.
        private static readonly Item[] all =
        {
            null,
            new Item(ItemKind.Stone, "Stone", ItemGroup.Block, 1, Many, BlockKind.Stone),
            new Item(ItemKind.Rubble, "Rubble", ItemGroup.Block, 1, Many, BlockKind.Rubble),
            new Item(ItemKind.Silt, "Silt", ItemGroup.Block, 1, Many, BlockKind.Silt),
            new Item(ItemKind.Timber, "Timber", ItemGroup.Block, 1, Many, BlockKind.Timber),
            new Item(ItemKind.BrassOre, "Brass ore", ItemGroup.Material, 2, Many, BlockKind.BrassOre),
            new Item(ItemKind.Lamp, "Lamp", ItemGroup.Block, 1, Many, placesObject: true),
            new Item(ItemKind.StrayHand, "Stray Hand", ItemGroup.Weapon, 1, Some),
            new Item(ItemKind.HardStone, "Hard stone", ItemGroup.Block, 1, Many, BlockKind.HardStone),
            new Item(ItemKind.ColdIronOre, "Cold iron ore", ItemGroup.Material, 3, Many, BlockKind.ColdIronOre),
            new Item(ItemKind.FlatStone, "Flat stone", ItemGroup.Material, 1, Many),
            new Item(ItemKind.CandleWax, "Candle wax", ItemGroup.Material, 1, Many),
            new Item(ItemKind.BedSpring, "Bed spring", ItemGroup.Material, 1, Many),
            new Item(ItemKind.LampOil, "Lamp oil", ItemGroup.Material, 1, Many),
            new Item(ItemKind.Lampcap, "Lampcap", ItemGroup.Material, 1, Many),
            new Item(ItemKind.Scrap, "Scrap", ItemGroup.Material, 1, Many),
            new Item(ItemKind.SnipperIron, "Snipper iron", ItemGroup.Material, 2, Many),
            new Item(ItemKind.LeadPipe, "Lead pipe", ItemGroup.Material, 2, Many),
            new Item(ItemKind.SiltPearl, "Silt pearl", ItemGroup.Material, 2, Many),
            new Item(ItemKind.PaperWing, "Paper wing", ItemGroup.Material, 2, Many),
            new Item(ItemKind.Button, "Button", ItemGroup.Material, 2, Many),
            new Item(ItemKind.Felt, "Felt", ItemGroup.Material, 1, Many),
            new Item(ItemKind.ThreadWax, "Thread wax", ItemGroup.Material, 2, Many),
            new Item(ItemKind.BellBronze, "Bell bronze", ItemGroup.Material, 3, Many),
            new Item(ItemKind.Workbench, "Workbench", ItemGroup.Block, 1, Some, placesObject: true),
            new Item(ItemKind.Platform, "Platform", ItemGroup.Block, 1, Many, BlockKind.Timber, shape: BlockShape.Platform),
            new Item(ItemKind.Springbow, "Springbow", ItemGroup.Weapon, 1, Some),
            new Item(ItemKind.PocketCandle, "Pocket Candle", ItemGroup.Weapon, 1, Some),
            new Item(ItemKind.WalkingKettle, "Walking Kettle", ItemGroup.Weapon, 1, Some),
            new Item(ItemKind.NineSkips, "Nine Skips", ItemGroup.Weapon, 1, Some),
            new Item(ItemKind.Chest, "Chest", ItemGroup.Block, 1, Some, placesObject: true),
            new Item(ItemKind.Door, "Door", ItemGroup.Block, 1, Some, placesObject: true),
            new Item(ItemKind.Table, "Table", ItemGroup.Block, 1, Some, placesObject: true),
            new Item(ItemKind.Chair, "Chair", ItemGroup.Block, 1, Some, placesObject: true),
            new Item(ItemKind.Bed, "Bed", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.PracticeDummy, "Practice dummy", ItemGroup.Block, 1, Some, placesObject: true),
            new Item(ItemKind.Forge2, "Forge 2", ItemGroup.Block, 1, Some, placesObject: true),
            new Item(ItemKind.BrassBar, "Brass bar", ItemGroup.Material, 2, Many),
            new Item(ItemKind.Glass, "Glass", ItemGroup.Block, 1, Many, BlockKind.Glass),
            new Item(ItemKind.Brick, "Brick", ItemGroup.Block, 1, Many, BlockKind.Brick),
            new Item(ItemKind.Hook, "Hook", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.LampPost, "Lamp post", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.PaperLantern, "Paper lantern", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.PearlLamp, "Pearl lamp", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.SnipperAxe, "Snipper axe", ItemGroup.Other, 2, Some, tool: Tool.Axe, power: 2),
            new Item(ItemKind.SnipperHammer, "Snipper hammer", ItemGroup.Other, 2, Some, tool: Tool.Hammer, power: 2),
            new Item(ItemKind.RopeShot, "Rope shot", ItemGroup.Other, 2, Many),
            new Item(ItemKind.BellPick, "Bell pick", ItemGroup.Other, 3, Some, tool: Tool.Pick, power: 3),
            new Item(ItemKind.Popper, "Popper", ItemGroup.Other, 2, Some, placesObject: true),
            new Item(ItemKind.DinnerBell, "Dinner bell", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.ScrapPick, "Scrap pick", ItemGroup.Other, 1, Some, tool: Tool.Pick, power: 1),
            new Item(ItemKind.Axe, "Axe", ItemGroup.Other, 1, Some, tool: Tool.Axe, power: 1),
            new Item(ItemKind.StreetLamp, "Street Lamp", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.LowNote, "Low Note", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.GrumpyBox, "Grumpy Box", ItemGroup.Weapon, 2, Some),
            // The Mobs' special things, all Ticking: worn, but for the Porch Light and Button Mice, which are weapons.
            new Item(ItemKind.FeltSoles, "Felt Soles", ItemGroup.Other, 1, Some),
            new Item(ItemKind.SecondKnot, "Second Knot", ItemGroup.Other, 2, Some),
            new Item(ItemKind.SpareFuse, "Spare Fuse", ItemGroup.Other, 2, Some),
            new Item(ItemKind.PorchLight, "Porch Light", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.ButtonMice, "Button Mice", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.LamplighterCage, "Lamplighter brow plate", ItemGroup.Other, 2, Some),
            new Item(ItemKind.Doorknocker, "Doorknocker", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.Jelly, "Jelly", ItemGroup.Material, 1, Many),
            new Item(ItemKind.FlowerSeed, "Flower seed", ItemGroup.Material, 1, Many),
            new Item(ItemKind.Honey, "Honey", ItemGroup.Material, 1, Many),
            new Item(ItemKind.BouncingBoots, "Bouncing Boots", ItemGroup.Other, 1, Some),
            new Item(ItemKind.Glowbud, "Glowbud", ItemGroup.Material, 1, Many),
            new Item(ItemKind.MeadowSoil, "Meadow soil", ItemGroup.Block, 1, Many, BlockKind.MeadowSoil),
            new Item(ItemKind.MossWool, "Moss wool", ItemGroup.Material, 1, Many),
            new Item(ItemKind.RootHorn, "Root horn", ItemGroup.Material, 1, Many),
            new Item(ItemKind.HardHead, "Hard Head", ItemGroup.Other, 1, Some),
            new Item(ItemKind.PatchCloth, "Patch cloth", ItemGroup.Material, 1, Many),
            new Item(ItemKind.TurnipLantern, "Turnip lantern", ItemGroup.Material, 1, Many),
            new Item(ItemKind.TurnipGrin, "Turnip Grin", ItemGroup.Other, 1, Some),
            new Item(ItemKind.Velvet, "Velvet", ItemGroup.Material, 1, Many),
            new Item(ItemKind.DirtyFingernails, "Dirty Fingernails", ItemGroup.Other, 1, Some),
            new Item(ItemKind.Acorn, "Acorn", ItemGroup.Material, 1, Many),
            new Item(ItemKind.SoftLanding, "Soft Landing", ItemGroup.Other, 2, Some),
            new Item(ItemKind.PondOnAStick, "Pond on a Stick", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.StayThere, "Stay There", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.TenDrops, "Ten Drops", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.LittleUncle, "Little Uncle", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.Boat, "Boat", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.AppleTree, "Apple tree", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.LamplighterCoat, "Lamplighter coat", ItemGroup.Other, 2, Some),
            new Item(ItemKind.LamplighterBoots, "Lamplighter boots", ItemGroup.Other, 2, Some),
            new Item(ItemKind.RestPotion, "Rest potion", ItemGroup.Potion, 1, Some),
            new Item(ItemKind.SleepyBells, "Sleepy Bells", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.Reel, "Reel", ItemGroup.Other, 2, Some),
            new Item(ItemKind.Hammer, "Hammer", ItemGroup.Other, 1, Some, tool: Tool.Hammer, power: 1),
            new Item(ItemKind.Snow, "Snow", ItemGroup.Block, 1, Many, BlockKind.Snow),
            new Item(ItemKind.FrozenSoil, "Frozen soil", ItemGroup.Block, 1, Many, BlockKind.FrozenSoil),
            new Item(ItemKind.Ice, "Ice", ItemGroup.Block, 1, Many, BlockKind.Ice),
            new Item(ItemKind.Sand, "Sand", ItemGroup.Block, 1, Many, BlockKind.Sand),
            new Item(ItemKind.Sandstone, "Raw sandstone", ItemGroup.Block, 1, Many, BlockKind.Sandstone),
            new Item(ItemKind.CutSandstone, "Cut sandstone", ItemGroup.Block, 1, Many, BlockKind.CutSandstone),
            new Item(ItemKind.FirCone, "Fir cone", ItemGroup.Material, 2, Many),
            new Item(ItemKind.Cactus, "Cactus", ItemGroup.Material, 2, Many),
            new Item(ItemKind.FrostMint, "Frost mint", ItemGroup.Material, 3, Many),
            new Item(ItemKind.Saltwort, "Saltwort", ItemGroup.Material, 3, Many),
            new Item(ItemKind.DandelionDown, "Dandelion down", ItemGroup.Material, 1, Many),
            new Item(ItemKind.RoundEyes, "Round Eyes", ItemGroup.Other, 1, Some),
            // Not here yet: 102 to 109.
            null, null, null, null, null, null, null, null,
            new Item(ItemKind.Fur, "Fur", ItemGroup.Material, 2, Many),
            new Item(ItemKind.OneMoreCoat, "One More Coat", ItemGroup.Other, 2, Some),
            new Item(ItemKind.SnowRoller, "Snow Roller", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.WhiteHide, "White hide", ItemGroup.Material, 2, Many),
            new Item(ItemKind.Claw, "Claw", ItemGroup.Material, 2, Many),
            new Item(ItemKind.HoldYourBreath, "Hold Your Breath", ItemGroup.Other, 2, Some),
            new Item(ItemKind.SummerGem, "Summer gem", ItemGroup.Material, 2, Many),
            new Item(ItemKind.ThumbSkates, "Thumb Skates", ItemGroup.Other, 2, Some),
            new Item(ItemKind.Icicle, "Icicle", ItemGroup.Weapon, 2, Some),
            // Not here yet: 119.
            null,
            new Item(ItemKind.BucketAndSpade, "Bucket and Spade", ItemGroup.Other, 2, Some),
            new Item(ItemKind.Bandage, "Bandage", ItemGroup.Material, 2, Many),
            new Item(ItemKind.ShoppingList, "Shopping List", ItemGroup.Other, 2, Some),
            new Item(ItemKind.StoneWall, "Stone back wall", ItemGroup.Block, 1, Many, wall: WallKind.BuiltStone),
            new Item(ItemKind.TimberWall, "Timber back wall", ItemGroup.Block, 1, Many, wall: WallKind.BuiltTimber),
            new Item(ItemKind.BrickWall, "Brick back wall", ItemGroup.Block, 1, Many, wall: WallKind.BuiltBrick),
            new Item(ItemKind.GlassWall, "Glass back wall", ItemGroup.Block, 1, Many, wall: WallKind.BuiltGlass),
            new Item(ItemKind.Bone, "Bone", ItemGroup.Material, 2, Many),
            new Item(ItemKind.ThighBone, "Thigh Bone", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.StripedSkin, "Striped skin", ItemGroup.Material, 2, Many),
            new Item(ItemKind.LongBone, "Long bone", ItemGroup.Material, 2, Many),
            new Item(ItemKind.ParasolHat, "Parasol Hat", ItemGroup.Other, 2, Some),
            new Item(ItemKind.BellPull, "Bell Pull", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.UnderGlass, "Under Glass", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.Sacking, "Sacking", ItemGroup.Material, 2, Many),
            new Item(ItemKind.WoodenHead, "Wooden Head", ItemGroup.Other, 2, Some),
            new Item(ItemKind.CamelSpit, "Camel Spit", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.Bun, "Bun", ItemGroup.Other, 2, 1),
            new Item(ItemKind.ColdBun, "Cold bun", ItemGroup.Other, 2, 1),
            new Item(ItemKind.PaintPot, "Pot of paint", ItemGroup.Other, 2, Some),
            new Item(ItemKind.Brush, "Paintbrush", ItemGroup.Other, 2, 1),
            new Item(ItemKind.PaintRoller, "Paint roller", ItemGroup.Other, 2, 1),
            new Item(ItemKind.Scraper, "Scraper", ItemGroup.Other, 2, 1),
            new Item(ItemKind.Stamp, "Stamp", ItemGroup.Material, 3, Many),
            new Item(ItemKind.MapLetter, "Map letter", ItemGroup.Potion, 3, Some),
            new Item(ItemKind.ReturnedPost, "Returned Post", ItemGroup.Weapon, 3, Some),
            new Item(ItemKind.OtherBoot, "The Other Boot", ItemGroup.Weapon, 3, Some),
            new Item(ItemKind.Forge3, "Forge 3", ItemGroup.Block, 3, Some, placesObject: true),
            new Item(ItemKind.ColdIronBar, "Cold iron", ItemGroup.Material, 3, Many),
            new Item(ItemKind.Chestnut, "Chestnut", ItemGroup.Material, 1, Many),
            new Item(ItemKind.Conker, "Conker", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.ColdNose, "Cold Nose", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.LongSting, "Long Sting", ItemGroup.Weapon, 2, Some),
            new Item(ItemKind.ClaimTicket, "Claim ticket", ItemGroup.Material, 3, Many),
            new Item(ItemKind.HouseNail, "House nail", ItemGroup.Material, 2, Many),
            new Item(ItemKind.Latchkey, "Latchkey", ItemGroup.Other, 2, Some),
            new Item(ItemKind.HouseDoor, "House door", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.HouseTable, "House table", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.HouseChair, "House chair", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.HouseBed, "House bed", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.HouseChest, "House chest", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.HouseLamp, "House lamp", ItemGroup.Block, 2, Some, placesObject: true),
            new Item(ItemKind.TurnipLamp, "Turnip lamp", ItemGroup.Block, 1, Many, placesObject: true),
            new Item(ItemKind.ConeLamp, "Cone lamp", ItemGroup.Block, 2, Many, placesObject: true),
            new Item(ItemKind.ShadeLamp, "Shade lamp", ItemGroup.Block, 2, Many, placesObject: true),
            // Not here yet: 165 and 166.
            null, null,
            new Item(ItemKind.BrewingShelf, "Brewing Shelf", ItemGroup.Block, 2, Some, placesObject: true)
        };

        public readonly ItemKind Kind;
        public readonly string Name;
        public readonly ItemGroup Group;
        public readonly int Stage;

        /// <summary>Quiet, unless a sheet gives it another.</summary>
        public Rarity Rarity => Kind switch
        {
            ItemKind.NineSkips or ItemKind.StreetLamp or ItemKind.LowNote or ItemKind.GrumpyBox
                or ItemKind.PorchLight or ItemKind.ButtonMice or ItemKind.LamplighterCage
                or ItemKind.FeltSoles or ItemKind.SecondKnot or ItemKind.SpareFuse or ItemKind.Doorknocker
                or ItemKind.BouncingBoots or ItemKind.SleepyBells or ItemKind.HardHead
                or ItemKind.SoftLanding or ItemKind.PondOnAStick or ItemKind.StayThere or ItemKind.TenDrops
                or ItemKind.LittleUncle or ItemKind.BucketAndSpade or ItemKind.ShoppingList or ItemKind.ParasolHat or ItemKind.DirtyFingernails or ItemKind.RoundEyes or ItemKind.ThumbSkates => Rarity.Ticking,
            ItemKind.TurnipGrin or ItemKind.OneMoreCoat or ItemKind.SnowRoller
                or ItemKind.HoldYourBreath or ItemKind.Icicle or ItemKind.ThighBone
                or ItemKind.UnderGlass or ItemKind.WoodenHead or ItemKind.CamelSpit or ItemKind.OtherBoot or ItemKind.ReturnedPost => Rarity.Chiming,
            ItemKind.BellPull => Rarity.Striking,
            _ => Rarity.Quiet
        };

        /// <summary>The kind of place in which it is worn. None if it is not.</summary>
        public WearKind Worn => Kind switch
        {
            ItemKind.LamplighterCage => WearKind.Cage,
            ItemKind.LamplighterCoat => WearKind.Coat,
            ItemKind.LamplighterBoots => WearKind.Boots,
            ItemKind.FeltSoles or ItemKind.SecondKnot or ItemKind.SpareFuse or ItemKind.BouncingBoots
                or ItemKind.HardHead or ItemKind.TurnipGrin or ItemKind.DirtyFingernails or ItemKind.SoftLanding
                or ItemKind.RoundEyes or ItemKind.OneMoreCoat or ItemKind.HoldYourBreath or ItemKind.ThumbSkates
                or ItemKind.BucketAndSpade or ItemKind.ShoppingList or ItemKind.ParasolHat or ItemKind.WoodenHead
                or ItemKind.Latchkey => WearKind.Accessory,
            _ => WearPlace.Of(Tool).Kind
        };

        /// <summary>How many fit in one place.</summary>
        public readonly int Largest;

        /// <summary>The Block it places, which gives it back when dug. None if it is not a Block.</summary>
        public readonly BlockKind Block;

        /// <summary>The back wall it puts up. None if it is not one.</summary>
        public readonly WallKind Wall;

        /// <summary>Platform if it places the Block only so and comes from no other shape. Else the player chooses.</summary>
        public readonly BlockShape Shape;

        /// <summary>It is put down as a thing of its own, not as a Block: a lamp, a chest, a station.</summary>
        public readonly bool PlacesObject;

        /// <summary>None if it is no tool.</summary>
        public readonly Tool Tool;

        /// <summary>Of a pick, the hardness it digs. Of any tool, more is better. 0 if it is none.</summary>
        public readonly int Power;

        private Item(ItemKind kind, string name, ItemGroup group, int stage, int largest, BlockKind block = BlockKind.None,
            bool placesObject = false, BlockShape shape = BlockShape.Full, Tool tool = Tool.None, int power = 0,
            WallKind wall = WallKind.None)
        {
            Kind = kind;
            Name = name;
            Group = group;
            Stage = stage;
            Largest = largest;
            Block = block;
            PlacesObject = placesObject;
            Shape = shape;
            Tool = tool;
            Power = power;
            Wall = wall;
        }

        public static bool IsBun(ItemKind kind) => kind == ItemKind.Bun || kind == ItemKind.ColdBun;

        /// <summary>Throws for None and for a kind this game does not know.</summary>
        public static Item Of(ItemKind kind) => (int)kind < all.Length && all[(int)kind] != null
            ? all[(int)kind]
            : throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such item.");

        /// <summary>
        /// What a Block gives when it is dug, whatever its marks: what its line in BlockType says.
        /// Only the Host asks, after it has said yes to the dig.
        /// </summary>
        public static Stack Dug(Block block)
        {
            ItemKind gives = BlockType.Of(block.Kind).GivesAs(block.Shape);
            return gives == ItemKind.None ? default : new Stack(gives, 1);
        }
    }
}
