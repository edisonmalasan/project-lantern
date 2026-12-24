using System;
using System.Linq;
using Lantern.Rules;

namespace Lantern.Tests.Rules
{
    /// <summary>A World from letters, the highest row first, as docs/sandbox/first-world-maker.md draws them.</summary>
    internal sealed class DrawnWorld
    {
        public readonly World World;
        public readonly WorldPlan Plan = new WorldPlan();

        public DrawnWorld(params string[] rows)
        {
            World = new World(rows[0].Length, rows.Length);
            for (int x = 0; x < World.Width; x++)
                for (int y = 0; y < World.Height; y++)
                {
                    var spot = new Spot(x, y);
                    char letter = rows[rows.Length - 1 - y][x];
                    World[spot] = letter == '-' ? new Block(BlockKind.Timber, BlockShape.Platform) : new Block(BlockOf(letter));
                    char below = y == 0 ? ' ' : rows[rows.Length - y][x];
                    if (letter == 'T' && below == 'T')
                        continue;
                    int size = letter == 'T' ? Enumerable.Range(0, World.Height - y).TakeWhile(up => rows[rows.Length - 1 - y - up][x] == 'T').Count() : 1;
                    if (FindOf(letter) is FindKind kind)
                        Plan.Finds.Add(new Find(kind, spot, size));
                    if (letter == 'S')
                        Plan.Start = spot;
                }
        }

        public Walk Walk(bool digs = false) => new Walker(World, Plan.Finds).From(Plan.Start, digs);

        private static BlockKind BlockOf(char letter) => letter switch
        {
            '#' => BlockKind.Stone, 'W' => BlockKind.Stone, 't' => BlockKind.Timber, 'v' => BlockKind.BrassOre,
            'r' => BlockKind.Rubble, 's' => BlockKind.Silt, 'h' => BlockKind.HardStone, 'i' => BlockKind.ColdIronOre,
            '=' => BlockKind.Frame, 'E' => BlockKind.Frame, _ => BlockKind.None
        };

        private static FindKind? FindOf(char letter) => letter switch
        {
            'S' => FindKind.Start, 'L' => FindKind.Lamp, 'o' => FindKind.Hook, 'c' => FindKind.Chest, 'F' => FindKind.SpareFlame,
            'p' => FindKind.Pot, 'T' => FindKind.Tree, 'H' => FindKind.ScrapHeap, 'B' => FindKind.Bed, 'f' => FindKind.FlatStone,
            'm' => FindKind.Lampcap, 'g' => FindKind.Glowbud, 'P' => FindKind.PipeMouth, 'W' => FindKind.StreetLamp, _ => (FindKind?)null
        };
    }
}
