using System;

namespace Lantern.Rules
{
    /// <summary>
    /// What a Block is made of. The numbers are in saved Worlds: never change one, and never use one again for
    /// another kind. Add new kinds at the end, here and in the table in BlockType.
    /// </summary>
    public enum BlockKind : ushort
    {
        /// <summary>Air.</summary>
        None = 0,
        /// <summary>The shell of a handmade place. Nobody can dig it. All round the World is Frame too.</summary>
        Frame = 1,
        Stone = 2,
        /// <summary>Loose: it falls when undercut.</summary>
        Rubble = 3,
        /// <summary>Loose, but it holds its shape.</summary>
        Silt = 4,
        Timber = 5,
        BrassOre = 6,
        /// <summary>Hard ground: its hardness is 3.</summary>
        HardStone = 7,
        /// <summary>Lies in hard ground, and is as hard.</summary>
        ColdIronOre = 8,
        /// <summary>The walls and roofs of the houses that the World maker sets: Timber in all but its picture.</summary>
        HouseTimber = 9,
        Brick = 10,
        /// <summary>Light goes through it.</summary>
        Glass = 11,
        /// <summary>The ground of the Long Meadow, grass on top. Below ground it is what makes a place the Meadow.</summary>
        MeadowSoil = 12,
        /// <summary>Loose, but it holds its shape.</summary>
        Snow = 13,
        FrozenSoil = 14,
        Ice = 15,
        /// <summary>Loose: it falls when undercut.</summary>
        Sand = 16,
        /// <summary>The raw ground of the Singing Dunes.</summary>
        Sandstone = 17,
        /// <summary>Sand that holds its shape, where a boss needs level ground. Only the World maker sets it.</summary>
        PackedSand = 18,
        /// <summary>What towers and tombs are made of: handmade, so it counts for no land.</summary>
        CutSandstone = 19,
        /// <summary>It closes a niche in the Whitewood, and one sees through it. No pick opens it, only a Summer Beetle.</summary>
        ClearIce = 20
    }

    /// <summary>What is behind a Spot, seen when no Block is in front of it. The numbers are saved, as above.</summary>
    public enum WallKind : ushort
    {
        None = 0,
        Stone = 1,
        FrozenSoil = 2,
        Sandstone = 3,
        // What players put up. What is true for each is in the table in WallType.
        BuiltStone = 4,
        BuiltTimber = 5,
        BuiltBrick = 6,
        /// <summary>A window: daylight comes in as if it were not there.</summary>
        BuiltGlass = 7
    }

    /// <summary>Which part of its Spot a Block fills. The numbers are saved, as above.</summary>
    public enum BlockShape : byte
    {
        Full = 0,
        /// <summary>Ground that climbs to the right: solid below the slope.</summary>
        RisesRight = 1,
        /// <summary>Ground that climbs to the left.</summary>
        RisesLeft = 2,
        /// <summary>A ceiling that climbs to the right: solid above the slope.</summary>
        CeilingRisesRight = 3,
        /// <summary>A ceiling that climbs to the left.</summary>
        CeilingRisesLeft = 4,
        /// <summary>The bottom half.</summary>
        Half = 5,
        /// <summary>A thin board at the top: you stand on it, jump up through it, and no thread holds.</summary>
        Platform = 6
    }

    /// <summary>What has turned a Block. It keeps its kind. The numbers are saved, as above.</summary>
    public enum Sickness : byte
    {
        None = 0,
        Hush = 1,
        Crumble = 2,
        Hurry = 3
    }

    /// <summary>Eight bytes at one Spot, including the separate colours of the Block and the wall behind it.</summary>
    public readonly struct Block : IEquatable<Block>
    {
        internal const WallKind NewestWall = WallKind.BuiltGlass;
        internal const BlockShape NewestShape = BlockShape.Platform;
        internal const Sickness NewestSickness = Sickness.Hurry;

        public readonly BlockKind Kind;
        public readonly WallKind Wall;
        public readonly BlockShape Shape;
        public readonly byte Paint, WallPaint;
        public const byte LastColour = 27;

        /// <summary>1 and 2 are the sickness, 4 is switched off, 8 is placed. Saved like this.</summary>
        internal readonly byte Marks;
        internal const byte EveryMark = 15;
        private const int SickBits = 3, OffBit = 4, PlacedBit = 8;

        public Sickness Sickness => (Sickness)(Marks & SickBits);

        /// <summary>A machine made it see-through and passable. It is still there, and counts for its Biome.</summary>
        public bool IsOff => (Marks & OffBit) != 0;

        /// <summary>A player put it here, so no spreading evil may take it.</summary>
        public bool IsPlaced => (Marks & PlacedBit) != 0;

        /// <summary>Nobody walks or falls into it. A Platform lets everybody through, except feet from above.</summary>
        internal bool IsSolid => CarriesFeet && Shape != BlockShape.Platform;

        /// <summary>One can stand on it.</summary>
        internal bool CarriesFeet => Kind != BlockKind.None && !IsOff;

        /// <summary>The Tether can take hold of it.</summary>
        public bool HoldsThread => !IsOff && Shape != BlockShape.Platform && Digging.GroundOf(Kind) >= Ground.Firm;

        /// <summary>A natural Block, as the World maker puts it. What a player builds comes from Placed.</summary>
        public Block(BlockKind kind, BlockShape shape = BlockShape.Full, WallKind wall = WallKind.None)
            : this(kind, shape, wall, 0) { }

        internal Block(BlockKind kind, BlockShape shape, WallKind wall, int marks, byte paint = 0, byte wallPaint = 0)
        {
            // Air has a wall behind it and nothing else.
            bool air = kind == BlockKind.None;
            Kind = kind;
            Shape = air ? BlockShape.Full : shape;
            Wall = wall;
            Marks = air ? (byte)0 : (byte)marks;
            Paint = air ? (byte)0 : paint;
            WallPaint = wall == WallKind.None ? (byte)0 : wallPaint;
        }

        // What can happen to a Block. Each gives the changed Block and keeps everything it does not name.

        /// <summary>Air, with the same wall behind it.</summary>
        public Block Dug() => new Block(BlockKind.None, BlockShape.Full, Wall, 0, 0, WallPaint);

        /// <summary>A new Block that a player puts here, in front of the same wall.</summary>
        public Block Placed(BlockKind kind, BlockShape shape = BlockShape.Full) => new Block(kind, shape, Wall, PlacedBit, 0, WallPaint);

        /// <summary>The same Block turned by an evil, or healed with Sickness.None.</summary>
        public Block Turned(Sickness sickness) => sickness <= NewestSickness
            ? new Block(Kind, Shape, Wall, Marks & ~SickBits | (int)sickness, 0, WallPaint)
            : throw new ArgumentOutOfRangeException(nameof(sickness), sickness, "There is no such sickness.");

        /// <summary>The same Block switched off or on by a machine.</summary>
        public Block Switched(bool off) => new Block(Kind, Shape, Wall, off ? Marks | OffBit : Marks & ~OffBit, Paint, WallPaint);

        /// <summary>The same Block in another shape. Air has none.</summary>
        public Block Shaped(BlockShape shape) => new Block(Kind, shape, Wall, Marks, Paint, WallPaint);

        /// <summary>The same Block or air with another wall behind it, or with none.</summary>
        public Block Walled(WallKind wall) => new Block(Kind, Shape, wall, Marks, Paint);

        internal Block InFrontOf(Block there) => new Block(Kind, Shape, there.Wall, Marks, Paint, there.WallPaint);

        public Block Painted(byte colour) => colour <= LastColour
            ? new Block(Kind, Shape, Wall, Marks, colour, WallPaint)
            : throw new ArgumentOutOfRangeException(nameof(colour));

        public Block WallPainted(byte colour) => colour <= LastColour
            ? new Block(Kind, Shape, Wall, Marks, Paint, colour)
            : throw new ArgumentOutOfRangeException(nameof(colour));

        public bool Equals(Block other) => Kind == other.Kind && Wall == other.Wall && Shape == other.Shape && Marks == other.Marks
            && Paint == other.Paint && WallPaint == other.WallPaint;
        public override bool Equals(object other) => other is Block block && Equals(block);
        public override int GetHashCode() => HashCode.Combine(Kind, Wall, Shape, Marks, Paint, WallPaint);
        public static bool operator ==(Block a, Block b) => a.Equals(b);
        public static bool operator !=(Block a, Block b) => !a.Equals(b);
        public override string ToString() => $"{Kind} {Shape}, wall {Wall}, sickness {Sickness}{(IsOff ? ", off" : "")}{(IsPlaced ? ", placed" : "")}";
    }
}
