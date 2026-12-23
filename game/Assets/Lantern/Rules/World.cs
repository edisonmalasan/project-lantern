namespace Lantern.Rules
{
    public sealed class World
    {
        public World(int width, int height)
        {
        }

        public Block this[Spot spot] => default;
    }

    public enum BlockKind : ushort { None, Stone = 2 }

    public readonly struct Block
    {
        public BlockKind Kind => BlockKind.Stone;
    }

    public readonly struct Spot
    {
        public Spot(int x, int y)
        {
        }
    }
}
