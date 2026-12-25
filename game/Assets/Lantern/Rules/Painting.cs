using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum PaintSide : byte
    {
        Block = 0,
        Wall = 1
    }

    /// <summary>One side and one colour for a whole stroke. Colour zero scrapes that side bare.</summary>
    public sealed class Painting
    {
        /// <summary>Outside build mode, ask once where the stroke begins.</summary>
        public static PaintSide SideAt(Block first) => first.Kind == BlockKind.None ? PaintSide.Wall : PaintSide.Block;

        public static bool Takes(Block block, PaintSide side) => side switch
        {
            PaintSide.Block => BlockType.Of(block.Kind).TakesPaint && block.Sickness == Sickness.None,
            PaintSide.Wall => block.Wall != WallKind.None
                && (block.IsOff || block.Shape != BlockShape.Full || BlockType.Of(block.Kind).LetsLightThrough),
            _ => throw new ArgumentOutOfRangeException(nameof(side))
        };

        /// <summary>The tool's footprint before reach and the ground are checked. A stroke can cover several footprints.</summary>
        public static IEnumerable<Spot> At(ItemKind tool, Spot centre)
        {
            int radius = tool switch
            {
                ItemKind.Brush or ItemKind.Scraper => 0,
                ItemKind.PaintRoller => 1,
                _ => throw new ArgumentOutOfRangeException(nameof(tool))
            };
            for (int y = -radius; y <= radius; y++)
                for (int x = -radius; x <= radius; x++)
                    yield return new Spot(centre.X + x, centre.Y + y);
        }
    }
}
