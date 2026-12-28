using System;

namespace Lantern.Rules
{
    /// <summary>
    /// Everything that stands in a World and is no Block. The numbers are in saved Worlds: never change one, and never
    /// use one again for another kind. Add new kinds at the end, here and in the table in ObjectType.
    /// </summary>
    public enum ObjectKind : byte
    {
        None = 0,
        /// <summary>Where players appear. Nobody sees it, and nothing can be built there.</summary>
        Start = 1,
        Tree = 2,
        ScrapHeap = 3,
        Glowbud = 4,
        /// <summary>From an empty house, for its springs. Nobody sleeps in it.</summary>
        OldBed = 5,
        Lampcap = 6,
        FlatStone = 7,
        Pot = 8,
        SpareFlame = 9,
        /// <summary>Lies inside a Block until somebody digs it out.</summary>
        StreetLamp = 10,
        PipeMouth = 11,
        Chest = 12,
        Lamp = 13,
        Hook = 14,
        Workbench = 15,
        Forge2 = 16,
        Door = 17,
        Table = 18,
        Chair = 19,
        Bed = 20,
        PracticeDummy = 21,
        LampPost = 22,
        PaperLantern = 23,
        PearlLamp = 24,
        DinnerBell = 25,
        /// <summary>Put down first, lit later. What its blast does is not here.</summary>
        Popper = 26,
        /// <summary>Crumb the baker, waiting where the World maker put them until they are found.</summary>
        Crumb = 27,
        /// <summary>Great-Uncle Gulp's. One stands on it as on a Platform, and under it.</summary>
        Boat = 28,
        /// <summary>His too, with a hook at its top. It is never felled, and has no apples any more.</summary>
        AppleTree = 29,
        /// <summary>
        /// Where a cottage stood before Great-Uncle Gulp swallowed it: a doorstep, a chimney and a note, all in one, and
        /// nothing solid. While it is there nobody digs or builds on the whole plot.
        /// </summary>
        EmptyPlot = 30,
        /// <summary>A lamp of the World maker's that nobody has lit yet. Whoever walks past makes a Lamp of it.</summary>
        UnlitLamp = 31,
        /// <summary>At a border of the Long Meadow. It says what lies behind it.</summary>
        Signpost = 32,
        /// <summary>Peg the carpenter, waiting behind the door that fell until they are found.</summary>
        Peg = 33,
        Fir = 34,
        Palm = 35,
        /// <summary>It grows again by itself, Spot by Spot from below.</summary>
        Cactus = 36,
        FrostMint = 37,
        Saltwort = 38,
        /// <summary>Old Hush's, in his hall once he was beaten there. It gives the Reel, and nobody wakes at it.</summary>
        MemoryLamp = 39,
        /// <summary>A Forge 2 that was given Old Hush's bell bronze. It grew where it stood.</summary>
        Forge3 = 40,
        TurnipLamp = 41,
        ConeLamp = 42,
        ShadeLamp = 43,
        // 44 is given out as well.
        /// <summary>One batch for the whole World is brewed on it.</summary>
        BrewingShelf = 45
    }

    /// <summary>What an object holds on to. Without it a player's object falls.</summary>
    public enum Hold
    {
        /// <summary>Blocks or platforms under its whole width.</summary>
        Ground,
        /// <summary>Hangs from a Block above.</summary>
        Above,
        /// <summary>Ground, and a Block above.</summary>
        GroundAndAbove,
        /// <summary>One Block beside, below or above, or the back wall.</summary>
        Anything,
        /// <summary>One Block at its left or right.</summary>
        Beside
    }

    /// <summary>What is true for every object of one kind.</summary>
    public sealed class ObjectType
    {
        // In the order of the numbers in ObjectKind.
        private static readonly ObjectType[] all =
        {
            null,
            new ObjectType(ObjectKind.Start, 1, 2, Hold.Ground),
            // As high as the World maker made it.
            new ObjectType(ObjectKind.Tree, 1, 1, Hold.Ground, isUsedUp: true, isAsHighAsMade: true) { Head = PondHead.Round },
            new ObjectType(ObjectKind.ScrapHeap, 1, 1, Hold.Ground, isForEach: true),
            new ObjectType(ObjectKind.Glowbud, 1, 1, Hold.Ground, isUsedUp: true) { Head = PondHead.Shining },
            new ObjectType(ObjectKind.OldBed, 1, 1, Hold.Ground, isForEach: true) { Head = PondHead.Springy },
            new ObjectType(ObjectKind.Lampcap, 1, 1, Hold.Ground, isUsedUp: true, shines: 3) { Head = PondHead.Shining },
            new ObjectType(ObjectKind.FlatStone, 1, 1, Hold.Ground, isForEach: true),
            new ObjectType(ObjectKind.Pot, 1, 1, Hold.Ground, isUsedUp: true),
            new ObjectType(ObjectKind.SpareFlame, 1, 1, Hold.Ground, isForEach: true),
            new ObjectType(ObjectKind.StreetLamp, 1, 1, Hold.Ground, shines: 12, isForEach: true) { Head = PondHead.Shining },
            new ObjectType(ObjectKind.PipeMouth, 1, 1, Hold.Beside),
            new ObjectType(ObjectKind.Chest, 1, 1, Hold.Ground, ItemKind.Chest) { Head = PondHead.Plank },
            new ObjectType(ObjectKind.Lamp, 1, 1, Hold.Ground, ItemKind.Lamp, shines: 12) { Head = PondHead.Shining, IsRoomLight = true },
            new ObjectType(ObjectKind.Hook, 1, 1, Hold.Anything, ItemKind.Hook, holdsThread: true),
            new ObjectType(ObjectKind.Workbench, 2, 1, Hold.Ground, ItemKind.Workbench, isStation: true) { Head = PondHead.Plank },
            new ObjectType(ObjectKind.Forge2, 2, 2, Hold.Ground, ItemKind.Forge2, isStation: true) { Head = PondHead.Heavy },
            new ObjectType(ObjectKind.Door, 1, 2, Hold.GroundAndAbove, ItemKind.Door) { Head = PondHead.Plank },
            new ObjectType(ObjectKind.Table, 2, 1, Hold.Ground, ItemKind.Table) { Head = PondHead.Plank, IsRoomTable = true },
            new ObjectType(ObjectKind.Chair, 1, 1, Hold.Ground, ItemKind.Chair) { Head = PondHead.Plank, IsRoomChair = true },
            new ObjectType(ObjectKind.Bed, 2, 1, Hold.Ground, ItemKind.Bed) { Head = PondHead.Springy },
            new ObjectType(ObjectKind.PracticeDummy, 1, 1, Hold.Ground, ItemKind.PracticeDummy),
            new ObjectType(ObjectKind.LampPost, 1, 3, Hold.Ground, ItemKind.LampPost, shines: 12, holdsThread: true) { Head = PondHead.Shining, IsRoomLight = true },
            new ObjectType(ObjectKind.PaperLantern, 1, 1, Hold.Above, ItemKind.PaperLantern, shines: 8) { Head = PondHead.Shining, IsRoomLight = true },
            new ObjectType(ObjectKind.PearlLamp, 1, 1, Hold.Ground, ItemKind.PearlLamp, shines: 18) { Head = PondHead.Shining, IsRoomLight = true },
            new ObjectType(ObjectKind.DinnerBell, 1, 1, Hold.Ground, ItemKind.DinnerBell) { Head = PondHead.Heavy },
            new ObjectType(ObjectKind.Popper, 1, 1, Hold.Ground, ItemKind.Popper),
            new ObjectType(ObjectKind.Crumb, 1, 2, Hold.Ground),
            new ObjectType(ObjectKind.Boat, Uncle.BoatWide, Uncle.BoatHigh, Hold.Ground, ItemKind.Boat),
            new ObjectType(ObjectKind.AppleTree, Uncle.TreeWide, Uncle.TreeHook + 1, Hold.Ground, ItemKind.AppleTree, holdsThread: true) { Head = PondHead.Round },
            // As wide as the cottage that comes there, and as high as it is above the ground.
            new ObjectType(ObjectKind.EmptyPlot, 8, 5, Hold.Ground),
            new ObjectType(ObjectKind.UnlitLamp, 1, 1, Hold.Ground),
            new ObjectType(ObjectKind.Signpost, 1, 2, Hold.Ground),
            new ObjectType(ObjectKind.Peg, 1, 2, Hold.Ground),
            new ObjectType(ObjectKind.Fir, 1, 1, Hold.Ground, isUsedUp: true, isAsHighAsMade: true) { Head = PondHead.Round },
            new ObjectType(ObjectKind.Palm, 1, 1, Hold.Ground, isUsedUp: true, isAsHighAsMade: true) { Head = PondHead.Round },
            new ObjectType(ObjectKind.Cactus, 1, 1, Hold.Ground, isUsedUp: true, isAsHighAsMade: true),
            new ObjectType(ObjectKind.FrostMint, 1, 1, Hold.Ground, isUsedUp: true),
            new ObjectType(ObjectKind.Saltwort, 1, 1, Hold.Ground, isUsedUp: true),
            new ObjectType(ObjectKind.MemoryLamp, 1, 1, Hold.Ground, shines: 12) { Head = PondHead.Shining },
            new ObjectType(ObjectKind.Forge3, 2, 2, Hold.Ground, ItemKind.Forge3, isStation: true) { Head = PondHead.Heavy, GrownFrom = ObjectKind.Forge2 },
            new ObjectType(ObjectKind.TurnipLamp, 1, 1, Hold.Ground, ItemKind.TurnipLamp, shines: 12) { Head = PondHead.Shining, IsRoomLight = true },
            new ObjectType(ObjectKind.ConeLamp, 1, 1, Hold.Ground, ItemKind.ConeLamp, shines: 12) { Head = PondHead.Shining, IsRoomLight = true },
            new ObjectType(ObjectKind.ShadeLamp, 1, 1, Hold.Ground, ItemKind.ShadeLamp, shines: 12) { Head = PondHead.Shining, IsRoomLight = true },
            // Not here yet: 44.
            null,
            new ObjectType(ObjectKind.BrewingShelf, 2, 1, Hold.Ground, ItemKind.BrewingShelf, isStation: true) { Head = PondHead.Plank }
        };

        public readonly ObjectKind Kind;

        /// <summary>In Blocks. The Height counts only if not each one IsAsHighAsMade.</summary>
        public readonly int Width, Height;

        /// <summary>A tree or a cactus: each one has a height of its own.</summary>
        public readonly bool IsAsHighAsMade;
        public readonly Hold Hold;

        /// <summary>The Item a player places it from and gets back. None if only the World maker sets it.</summary>
        public readonly ItemKind Item;

        /// <summary>Recipes ask for it, by its Item.</summary>
        public readonly bool IsStation;

        /// <summary>The World maker sets it for players to take or break, once. What it gives is a line in Gather.</summary>
        public readonly bool IsUsedUp;

        /// <summary>
        /// Every player takes what it gives, once (WorldFinds.TakeOnce, of a spare flame CharacterFinds.TakeFlame), so it
        /// stays for the others: a friend can never take the last one away. What it gives is a line in Gather.
        /// </summary>
        public readonly bool IsForEach;

        /// <summary>How far it shines, in Blocks, from the highest of its Spots. 0 if it does not.</summary>
        public readonly int Shines;

        /// <summary>A thread can be tied to it.</summary>
        public readonly bool HoldsThread;

        /// <summary>The station that was made into this one where it stood, or None.</summary>
        public ObjectKind GrownFrom { get; private set; }

        /// <summary>What it makes of a Pond on a Stick that hits it.</summary>
        public PondHead Head { get; private set; }

        /// <summary>It is the light, the table or the chair that a room must have: RoomCheck.</summary>
        public bool IsRoomLight { get; private set; }
        public bool IsRoomTable { get; private set; }
        public bool IsRoomChair { get; private set; }

        private ObjectType(ObjectKind kind, int width, int height, Hold hold, ItemKind item = ItemKind.None,
            bool isStation = false, bool isUsedUp = false, int shines = 0, bool isForEach = false, bool holdsThread = false,
            bool isAsHighAsMade = false)
        {
            Kind = kind;
            Width = width;
            Height = height;
            Hold = hold;
            Item = item;
            IsStation = isStation;
            IsUsedUp = isUsedUp;
            Shines = shines;
            IsForEach = isForEach;
            HoldsThread = holdsThread;
            IsAsHighAsMade = isAsHighAsMade;
        }

        internal static bool IsKnown(ObjectKind kind) => (int)kind < all.Length && all[(int)kind] != null;

        /// <summary>Throws for None and for a kind this game does not know.</summary>
        public static ObjectType Of(ObjectKind kind) => IsKnown(kind)
            ? all[(int)kind]
            : throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such object.");

        /// <summary>Whether this station does the work of that one: it is that one, or was grown from it.</summary>
        public static bool DoesTheWorkOf(ItemKind station, ItemKind needed)
        {
            for (ObjectType type = Of(station); type != null; type = type.GrownFrom == ObjectKind.None ? null : Of(type.GrownFrom))
                if (type.Item == needed)
                    return true;
            return false;
        }

        /// <summary>What a player puts down with this Item in the hand, or null.</summary>
        public static ObjectType Of(ItemKind item) => item switch
        {
            ItemKind.None => null,
            ItemKind.HouseDoor => Of(ObjectKind.Door),
            ItemKind.HouseTable => Of(ObjectKind.Table),
            ItemKind.HouseChair => Of(ObjectKind.Chair),
            ItemKind.HouseBed => Of(ObjectKind.Bed),
            ItemKind.HouseChest => Of(ObjectKind.Chest),
            ItemKind.HouseLamp => Of(ObjectKind.Lamp),
            _ => Array.Find(all, type => type != null && type.Item == item)
        };
    }
}
