using System;
using System.Collections.Generic;
using System.Linq;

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
        private readonly World world;
        private readonly WorldObjects objects;
        private readonly Predicate<Spot> isKept, isLent;

        public Painting(World world, WorldObjects objects, Predicate<Spot> isKept = null, Predicate<Spot> isLent = null)
        {
            this.world = world;
            this.objects = objects;
            this.isKept = isKept;
            this.isLent = isLent;
        }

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

        // The Host knows only the Spots of a stroke. A brush can cover the same ground as a roller.
        public static bool HasTool(Bag bag, byte colour) => colour == 0
            ? bag.CountOf(ItemKind.Scraper) > 0
            : bag.CountOf(ItemKind.Brush) > 0 || bag.CountOf(ItemKind.PaintRoller) > 0;

        private bool IsProtected(Spot spot) => !WallPlacing.IsInside(world, spot) || objects.IsWallProtected(spot)
            || isKept?.Invoke(spot) == true || isLent?.Invoke(spot) == true;

        /// <summary>
        /// Lay a stroke once, from below and from the left. Check the tool before asking about the ground.
        /// A stroke may run dry halfway through. Only Spots that really changed are returned.
        /// </summary>
        public (Refusal Refusal, IReadOnlyList<Spot> Changed) Apply(SavedCharacter who, Body player, IEnumerable<Spot> spots,
            PaintSide side, byte colour) => Apply((who.Bag, who.PaintPots), player, spots, side, colour,
                at => world[at], (at, block) => world[at] = block);

        // A Guest predicts on a copy of the supplies and the Spots still waiting for an answer.
        internal (Refusal Refusal, IReadOnlyList<Spot> Changed) Apply((Bag Bag, PaintPots PaintPots) who, Body player,
            IEnumerable<Spot> spots, PaintSide side, byte colour, Func<Spot, Block> read, Action<Spot, Block> put)
        {
            if (colour > Block.LastColour)
                throw new ArgumentOutOfRangeException(nameof(colour));
            if (side > PaintSide.Wall)
                throw new ArgumentOutOfRangeException(nameof(side));
            if (!HasTool(who.Bag, colour))
                return (Refusal.NotInTheBag, Array.Empty<Spot>());

            var changed = new List<Spot>();
            // Only what is in reach has a say: a far kept place is not told, and a far open one excuses nothing.
            bool anyProtected = false, anyOpen = false;
            foreach (Spot spot in spots.OrderBy(at => at.Y).ThenBy(at => at.X))
            {
                if (!player.Reaches(spot))
                    continue;
                if (IsProtected(spot))
                {
                    anyProtected = true;
                    continue;
                }
                anyOpen = true;
                Block block = read(spot);
                if (!Takes(block, side))
                    continue;
                byte was = side == PaintSide.Block ? block.Paint : block.WallPaint;
                if (was == colour)
                    continue;
                if (colour != 0 && !who.PaintPots.Spend(who.Bag, colour))
                    return (changed.Count == 0 ? Refusal.NotInTheBag : Refusal.None, changed);
                put(spot, side == PaintSide.Block ? block.Painted(colour) : block.WallPainted(colour));
                changed.Add(spot);
            }
            return (anyProtected && !anyOpen ? Refusal.Protected : Refusal.None, changed);
        }
    }
}
