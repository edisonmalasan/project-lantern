using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>What Great-Uncle Gulp has become. The numbers will be sent: never change one.</summary>
    public enum UncleShape : byte
    {
        /// <summary>As he always is, and what he is out of a hole that is like none of the others.</summary>
        Hill = 0,
        Tower = 1,
        Pancake = 2,
        Ball = 3,
        /// <summary>Three little uncles, one out of each hole.</summary>
        Three = 4
    }

    /// <summary>
    /// One hole in his way, as docs/sandbox/boss-fights.md measures it: by its widest and its deepest place, however ragged
    /// it is between them.
    /// </summary>
    public sealed class UncleHole
    {
        /// <summary>Less than this wide or deep is no hole: he runs over it.</summary>
        public const int Least = 2;

        public const int TowerWide = 3, TowerDeep = 5, PancakeWide = 7, PancakeDeep = 3, BallLeast = 4, BallMost = 6;

        /// <summary>From its widest place on the left to its widest on the right, and from its bottom up to the grass.</summary>
        public readonly Area Area;

        /// <summary>A player put a Block in it. What was never dug out is no notch.</summary>
        public readonly bool HasNotch;

        internal UncleHole(Area area, bool hasNotch)
        {
            Area = area;
            HasNotch = hasNotch;
        }

        /// <summary>What this hole alone makes of him.</summary>
        public UncleShape Shape => throw new NotImplementedException();
    }

    /// <summary>
    /// Which shape the holes in his way give him: read once by the Host, from the Blocks at the moment his wave arrives.
    /// The nearest hole decides, always. Only if that one makes nothing of him, and the next two are close to it, does he
    /// come out as three.
    /// </summary>
    public sealed class UncleMould
    {
        /// <summary>For three little ones: from the first edge of the first hole to the last edge of the third.</summary>
        public const int ThreeWithin = 12;

        public readonly UncleShape Shape;

        /// <summary>The tower breaks at it, the ball limps, the pancake has a step.</summary>
        public readonly bool HasNotch;

        /// <summary>Where he climbs out: one hole, or three, the nearest first. None: he found no hole.</summary>
        public readonly IReadOnlyList<UncleHole> Holes;

        private UncleMould(UncleShape shape, bool hasNotch, IReadOnlyList<UncleHole> holes)
        {
            Shape = shape;
            HasNotch = hasNotch;
            Holes = holes;
        }

        /// <summary>
        /// place: his green, whose columns no hole goes beyond. grass: the row of its highest Blocks. from: the first column
        /// that the wave runs over, and far: how many columns it runs, with that one.
        /// </summary>
        public static UncleMould Of(World world, Area place, int grass, int from, bool right, int far) =>
            throw new NotImplementedException();
    }
}
