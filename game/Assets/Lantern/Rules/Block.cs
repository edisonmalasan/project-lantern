using System;

namespace Lantern.Rules
{
    /// <summary>
    /// What a Block is made of. The numbers are in saved Worlds: never change one, and never use one again for
    /// another kind. Add new kinds at the end, and let Block.NewestKind follow.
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
        BrassOre = 6
    }

    /// <summary>What is behind a Spot, seen when no Block is in front of it. The numbers are saved, as above.</summary>
    public enum WallKind : ushort
    {
        None = 0,
        Stone = 1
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
        CeilingRisesLeft = 4
    }

    /// <summary>What is at one Spot: a Block or air, and the wall behind it. Six bytes.</summary>
    public readonly struct Block : IEquatable<Block>
    {
        internal const BlockKind NewestKind = BlockKind.BrassOre;
        internal const WallKind NewestWall = WallKind.Stone;
        internal const BlockShape NewestShape = BlockShape.CeilingRisesLeft;

        public readonly BlockKind Kind;
        public readonly WallKind Wall;
        public readonly BlockShape Shape;

        public Block(BlockKind kind, BlockShape shape = BlockShape.Full, WallKind wall = WallKind.None)
        {
            Kind = kind;
            Shape = kind == BlockKind.None ? BlockShape.Full : shape;
            Wall = wall;
        }

        /// <summary>
        /// Another kind here, as a full Block, with the same wall behind it. With(BlockKind.None) digs it out.
        /// </summary>
        public Block With(BlockKind kind) => new Block(kind, BlockShape.Full, Wall);

        public bool Equals(Block other) => Kind == other.Kind && Wall == other.Wall && Shape == other.Shape;
        public override bool Equals(object other) => other is Block block && Equals(block);
        public override int GetHashCode() => HashCode.Combine(Kind, Wall, Shape);
        public static bool operator ==(Block a, Block b) => a.Equals(b);
        public static bool operator !=(Block a, Block b) => !a.Equals(b);
        public override string ToString() => $"{Kind} {Shape}, wall {Wall}";
    }
}
