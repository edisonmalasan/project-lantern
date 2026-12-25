namespace Lantern.Rules
{
    /// <summary>
    /// What a player's PC asks the Host: to dig out a Block or to place one, or to take down the back wall there or to put
    /// one up. Anything may stand in it, because it comes from another PC.
    /// </summary>
    public readonly struct BlockRequest
    {
        /// <summary>Each request of a player has a higher number than the one before.</summary>
        public readonly int Number;
        public readonly Spot Spot;
        /// <summary>The middle of the player on their own PC as they asked. The Host sees them there only later.</summary>
        public readonly float FromX, FromY;

        /// <summary>The Block to place, or None to dig.</summary>
        public readonly BlockKind Kind;
        public readonly BlockShape Shape;

        /// <summary>It is about the back wall and not about the Block. Wall: the one to put up, or None to take it down.</summary>
        public readonly bool IsWall;
        public readonly WallKind Wall;

        /// <summary>For digging: the power of the pick, or of the hammer, and what they saw there.</summary>
        public readonly int Pick;
        public readonly Block Seen;

        public bool IsDig => !IsWall && Kind == BlockKind.None;

        private BlockRequest(int number, Spot spot, float fromX, float fromY, BlockKind kind, BlockShape shape, int pick, Block seen,
            bool isWall = false, WallKind wall = WallKind.None)
        {
            Number = number;
            Spot = spot;
            FromX = fromX;
            FromY = fromY;
            Kind = kind;
            Shape = shape;
            Pick = pick;
            Seen = seen;
            IsWall = isWall;
            Wall = wall;
        }

        public static BlockRequest Dig(int number, Spot spot, float fromX, float fromY, int pick, Block seen) =>
            new BlockRequest(number, spot, fromX, fromY, BlockKind.None, BlockShape.Full, pick, seen);

        public static BlockRequest Place(int number, Spot spot, float fromX, float fromY, BlockKind kind, BlockShape shape) =>
            new BlockRequest(number, spot, fromX, fromY, kind, shape, 0, default);

        public static BlockRequest BreakWall(int number, Spot spot, float fromX, float fromY, int hammer, WallKind seen) =>
            new BlockRequest(number, spot, fromX, fromY, BlockKind.None, BlockShape.Full, hammer, default(Block).Walled(seen), isWall: true);

        public static BlockRequest PlaceWall(int number, Spot spot, float fromX, float fromY, WallKind wall) =>
            new BlockRequest(number, spot, fromX, fromY, BlockKind.None, BlockShape.Full, 0, default, isWall: true, wall: wall);
    }
}
