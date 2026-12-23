namespace Lantern.Rules
{
    public enum BlockKind : ushort { None, Frame = 1, Stone = 2 }

    /// <summary>What is at one Spot.</summary>
    public readonly struct Block
    {
        public readonly BlockKind Kind;

        public Block(BlockKind kind) => Kind = kind;
    }
}
