using System;

namespace Lantern.Rules
{
    public sealed class World
    {
        private readonly int width, height;
        private readonly Block[] blocks;

        public World(int width, int height)
        {
            if (width < 1 || width > ushort.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(width), width, "A World is 1 to 65535 Blocks wide.");
            if (height < 1 || height > ushort.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(height), height, "A World is 1 to 65535 Blocks high.");
            this.width = width;
            this.height = height;
            blocks = new Block[width * height];
        }

        public bool Contains(Spot spot) => spot.X >= 0 && spot.X < width && spot.Y >= 0 && spot.Y < height;

        public Block this[Spot spot]
        {
            get => Contains(spot) ? blocks[spot.Y * width + spot.X] : new Block(BlockKind.Frame);
            set
            {
                if (!Contains(spot))
                    throw new ArgumentOutOfRangeException(nameof(spot), spot, "Outside the World.");
                blocks[spot.Y * width + spot.X] = value;
            }
        }
    }
}
