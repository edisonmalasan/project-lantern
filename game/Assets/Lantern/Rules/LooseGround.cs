using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>A part of a column of loose ground that comes down as one.</summary>
    public sealed class FallingPiece
    {
        /// <summary>Its lowest Spot, before it falls.</summary>
        public readonly Spot From;
        /// <summary>The row its lowest Block comes to.</summary>
        public readonly int Landing;
        /// <summary>From the bottom up, without a wall: that stays where it is.</summary>
        public readonly IReadOnlyList<Block> Blocks;

        internal FallingPiece(Spot from, int landing, IReadOnlyList<Block> blocks)
        {
            From = from;
            Landing = landing;
            Blocks = blocks;
        }
    }

    /// <summary>
    /// What falls when a Spot becomes empty: the loose ground straight over it (ticket-lands-maker.md, ticket 2d). The
    /// Host asks for that one Spot when it was dug, broken or a Platform taken; nothing is ever scanned.
    /// </summary>
    public static class LooseGround
    {
        /// <summary>So many Blocks come down as one piece at most; the rest follows.</summary>
        public const int Largest = 16;

        /// <summary>
        /// The pieces, the lowest first; none if nothing falls. Looking changes nothing. isProtected names further Spots
        /// that stay as they are, as BlockHost takes it.
        /// </summary>
        public static IReadOnlyList<FallingPiece> Above(World world, Spot emptied, WorldObjects objects = null,
            Predicate<Spot> isProtected = null)
        {
            if (world == null)
                throw new ArgumentNullException(nameof(world));
            var pieces = new List<FallingPiece>();
            if (!IsEmpty(world, emptied, objects))
                return pieces;
            int landing = emptied.Y;
            while (IsEmpty(world, new Spot(emptied.X, landing - 1), objects))
                landing--;

            var falling = new List<Block>();
            for (var spot = new Spot(emptied.X, emptied.Y + 1);; spot = new Spot(spot.X, spot.Y + 1))
            {
                Block block = world[spot];
                if (!BlockType.Of(block.Kind).Falls || block.IsOff || isProtected != null && isProtected(spot)
                    || objects != null && objects.Keeps(spot))
                    break;
                // It keeps no slope on the way, and leaves the wall behind.
                BlockShape shape = block.Shape == BlockShape.Half ? BlockShape.Half : BlockShape.Full;
                falling.Add(new Block(block.Kind, shape, WallKind.None, block.Marks, block.Paint));
            }
            for (int first = 0; first < falling.Count; first += Largest)
                pieces.Add(new FallingPiece(new Spot(emptied.X, emptied.Y + 1 + first), landing + first,
                    falling.GetRange(first, Math.Min(Largest, falling.Count - first))));
            return pieces;
        }

        // Outside the World is Frame, so nothing is empty there. A pipe mouth is: what lands in it shuts it.
        internal static bool IsEmpty(World world, Spot spot, WorldObjects objects) =>
            world[spot].Kind == BlockKind.None
            && (objects == null || objects.IsFree(spot) || objects[spot]?.Kind == ObjectKind.PipeMouth);
    }
}
