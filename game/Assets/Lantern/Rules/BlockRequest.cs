namespace Lantern.Rules
{
    /// <summary>
    /// What a player's PC asks the Host: to dig out a Block, or to place one. Anything may stand in it, because it
    /// comes from another PC.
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

        /// <summary>For digging: the stage of the pick, and the Block they saw.</summary>
        public readonly int Pick;
        public readonly Block Seen;

        public bool IsDig => Kind == BlockKind.None;

        private BlockRequest(int number, Spot spot, float fromX, float fromY, BlockKind kind, BlockShape shape, int pick, Block seen)
        {
            Number = number;
            Spot = spot;
            FromX = fromX;
            FromY = fromY;
            Kind = kind;
            Shape = shape;
            Pick = pick;
            Seen = seen;
        }

        public static BlockRequest Dig(int number, Spot spot, float fromX, float fromY, int pick, Block seen) =>
            new BlockRequest(number, spot, fromX, fromY, BlockKind.None, BlockShape.Full, pick, seen);

        public static BlockRequest Place(int number, Spot spot, float fromX, float fromY, BlockKind kind, BlockShape shape) =>
            new BlockRequest(number, spot, fromX, fromY, kind, shape, 0, default);
    }
}
