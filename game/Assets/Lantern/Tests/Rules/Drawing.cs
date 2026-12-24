using Lantern.Rules;

namespace Lantern.Tests.Rules
{
    /// <summary>Small Worlds drawn in the test, and players to stand in them.</summary>
    internal static class Drawing
    {
        // Highest row first. '#' stone, 's' silt, 'r' rubble, '-' platform.
        public static World Draw(params string[] rows)
        {
            var world = new World(rows[0].Length, rows.Length);
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[0].Length; x++)
                {
                    char letter = rows[rows.Length - 1 - y][x];
                    var spot = new Spot(x, y);
                    if (letter == '#')
                        world[spot] = new Block(BlockKind.Stone);
                    if (letter == 's')
                        world[spot] = new Block(BlockKind.Silt);
                    if (letter == 'r')
                        world[spot] = new Block(BlockKind.Rubble);
                    if (letter == '-')
                        world[spot] = new Block(BlockKind.Timber, BlockShape.Platform);
                }
            return world;
        }

        /// <summary>Open air over a floor of stone, which is row 0.</summary>
        public static World Hall(int width = 40, int height = 16)
        {
            var world = new World(width, height);
            for (int x = 0; x < width; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
            return world;
        }

        /// <summary>A player one Block wide and two high, with their feet at the bottom of the Spot.</summary>
        public static SeenPlayer On(int x, int y, int id = 1, int light = 0, bool healing = false, bool facesRight = true,
            bool fallen = false) =>
            new SeenPlayer(id, new Body(x + 0.5f, y + 1, 1, 2), light, 100, healing, facesRight, fallen);
    }
}
