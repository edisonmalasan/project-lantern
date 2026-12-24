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

    public static class LooseGround
    {
        public static IReadOnlyList<FallingPiece> Above(World world, Spot emptied, WorldObjects objects = null,
            Predicate<Spot> isProtected = null) => new FallingPiece[0];
    }
}
