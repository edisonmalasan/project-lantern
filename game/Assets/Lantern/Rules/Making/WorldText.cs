using System.Text;

namespace Lantern.Rules
{
    /// <summary>A World as text, one letter for each Spot, in the letters of docs/sandbox/first-world-maker.md.</summary>
    public static class WorldText
    {
        /// <summary>One line for each row, the highest first.</summary>
        public static string Draw(World world, WorldPlan plan)
        {
            var lines = new char[world.Height][];
            for (int y = 0; y < world.Height; y++)
            {
                lines[y] = new char[world.Width];
                for (int x = 0; x < world.Width; x++)
                    lines[y][x] = LetterOf(world, plan, new Spot(x, y));
            }
            foreach (Find find in plan.Finds)
                for (int up = 0; up < find.Size; up++)
                    lines[find.Spot.Y + up][find.Spot.X] = LetterOf(find.Kind);

            var text = new StringBuilder();
            for (int y = world.Height - 1; y >= 0; y--)
                text.Append(lines[y]).Append('\n');
            return text.ToString();
        }

        private static char LetterOf(World world, WorldPlan plan, Spot spot)
        {
            Block block = world[spot];
            if (block.Shape == BlockShape.Platform)
                return '-';
            // The shell of the Belfry looks different from the edge of the World.
            return block.Kind == BlockKind.Frame && plan.Belfry.Contains(spot) ? '=' : BlockType.Of(block.Kind).Letter;
        }

        private static char LetterOf(FindKind kind) => kind switch
        {
            FindKind.Start => 'S',
            FindKind.Lamp => 'L',
            FindKind.Hook => 'o',
            FindKind.Tree => 'T',
            FindKind.ScrapHeap => 'H',
            FindKind.Glowbud => 'g',
            FindKind.Bed => 'B',
            FindKind.Lampcap => 'm',
            FindKind.FlatStone => 'f',
            FindKind.Pot => 'p',
            FindKind.Chest => 'c',
            FindKind.SpareFlame => 'F',
            FindKind.StreetLamp => 'W',
            FindKind.PipeMouth => 'P',
            FindKind.Crumb => 'C',
            FindKind.EmptyPlot => '_',
            FindKind.UnlitLamp => 'l',
            FindKind.Signpost => 'Y',
            FindKind.Peg => 'Q',
            FindKind.Fir => 'X',
            FindKind.Palm => 'V',
            FindKind.Cactus => 'K',
            FindKind.FrostMint => 'e',
            FindKind.Saltwort => 'y',
            _ => '?'
        };
    }
}
