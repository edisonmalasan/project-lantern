using System;
using System.Collections.Generic;
using System.Linq;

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
    /// One hole in his way, as docs/sandbox/boss-fights.md measures it: by the box round all that his water reaches from its
    /// mouth, at its widest and at its deepest.
    /// </summary>
    public sealed class UncleHole
    {
        /// <summary>Less than this wide or deep is no hole: he runs over it.</summary>
        public const int Least = 2;

        public const int TowerWide = 3, TowerDeep = 5, PancakeWide = 7, PancakeDeep = 3, BallLeast = 4, BallMost = 6;

        /// <summary>That box: from its bottom up to the grass.</summary>
        public readonly Area Area;

        /// <summary>At least two thirds of the box are free. Out of any other hole he comes as a hill.</summary>
        public readonly bool IsNeat;

        /// <summary>A player put a Block in it. What was never dug out is no notch.</summary>
        public readonly bool HasNotch;

        /// <summary>The first column where his water comes in, and every Spot it reaches.</summary>
        internal int Mouth { get; }
        internal IReadOnlyCollection<Spot> Water { get; }

        internal UncleHole(Area area, int mouth, IReadOnlyCollection<Spot> water, bool hasNotch)
        {
            Mouth = mouth;
            Water = water;
            Area = area;
            IsNeat = 3 * water.Count >= 2 * area.Width * area.Height;
            HasNotch = hasNotch;
        }

        /// <summary>What this hole alone makes of him.</summary>
        public UncleShape Shape
        {
            get
            {
                int wide = Area.Width, deep = Area.Height;
                if (!IsNeat)
                    return UncleShape.Hill;
                if (wide <= TowerWide && deep >= TowerDeep)
                    return UncleShape.Tower;
                if (wide >= PancakeWide && deep <= PancakeDeep)
                    return UncleShape.Pancake;
                return IsLikeABall(wide) && IsLikeABall(deep) ? UncleShape.Ball : UncleShape.Hill;
            }
        }

        private static bool IsLikeABall(int size) => size >= BallLeast && size <= BallMost;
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
        /// The heap he is over his hole while he sets, or three of them: what can be hit, and where the bulge is. Without a
        /// hole he lies where the wave stopped.
        /// </summary>
        public IReadOnlyList<Body> Heaps(UncleGreen green, float stoppedAt)
        {
            Body Heap(float x, float wide) => new Body(green.AtMost(x, wide), green.Floor + Uncle.HeapHigh / 2f, wide, Uncle.HeapHigh);
            if (Holes.Count == 0)
                return new[] { Heap(stoppedAt, Uncle.HeapLeast) };
            return Holes.Select(hole => Heap(hole.Area.X + hole.Area.Width / 2f,
                Shape == UncleShape.Three ? Uncle.LittleSize : Math.Max(Uncle.HeapLeast, hole.Area.Width + Uncle.HeapWider))).ToList();
        }

        /// <summary>
        /// place: his green, whose columns no hole goes beyond. grass: the row of its highest Blocks. from: the first column
        /// that the wave runs over, and far: how many columns it runs, with that one. leaves: the first column and the width
        /// of the hole he stood in until now. It does not count, however large it is by now.
        /// </summary>
        public static UncleMould Of(World world, Area place, int grass, int from, bool right, int far, (int X, int Wide) leaves = default)
        {
            var holes = new List<UncleHole>();
            var seen = new HashSet<Spot>();
            for (int x = leaves.X; x < leaves.X + leaves.Wide; x++)
                HoleAt(world, place, new Spot(x, grass), seen);
            for (int gone = 0; gone < far && holes.Count < 3; gone++)
                if (HoleAt(world, place, new Spot(right ? from + gone : from - gone, grass), seen) is UncleHole hole)
                    holes.Add(hole);
            if (holes.Count == 0)
                return new UncleMould(UncleShape.Hill, false, holes);

            UncleHole nearest = holes[0];
            if (nearest.Shape == UncleShape.Hill && holes.Count == 3 && AreClose(holes))
                return new UncleMould(UncleShape.Three, false, holes);
            return new UncleMould(nearest.Shape, nearest.HasNotch && nearest.Shape != UncleShape.Hill, new[] { nearest });
        }

        private static bool AreClose(List<UncleHole> holes) =>
            holes.Max(hole => hole.Area.Right) - holes.Min(hole => hole.Area.X) < ThreeWithin;

        // All that his water reaches from this mouth. Null where there is none, where he has been, or if it is no hole.
        private static UncleHole HoleAt(World world, Area place, Spot mouth, HashSet<Spot> seen)
        {
            bool IsFree(Spot spot) => place.HasColumn(spot.X) && spot.Y <= mouth.Y && !world[spot].IsSolid;

            if (!IsFree(mouth) || !seen.Add(mouth))
                return null;
            int left = mouth.X, right = mouth.X, bottom = mouth.Y;
            var water = new List<Spot>();
            var next = new Queue<Spot>();
            next.Enqueue(mouth);
            while (next.Count > 0)
            {
                Spot at = next.Dequeue();
                water.Add(at);
                left = Math.Min(left, at.X);
                right = Math.Max(right, at.X);
                bottom = Math.Min(bottom, at.Y);
                foreach (var beside in new[] { new Spot(at.X - 1, at.Y), new Spot(at.X + 1, at.Y), new Spot(at.X, at.Y - 1), new Spot(at.X, at.Y + 1) })
                    if (IsFree(beside) && seen.Add(beside))
                        next.Enqueue(beside);
            }

            var area = new Area(left, bottom, right - left + 1, mouth.Y - bottom + 1);
            bool isHole = area.Width >= UncleHole.Least && area.Height >= UncleHole.Least;
            return isHole ? new UncleHole(area, mouth.X, water, HasBlockPutIn(world, area)) : null;
        }

        private static bool HasBlockPutIn(World world, Area area)
        {
            for (int x = area.X; x <= area.Right; x++)
                for (int y = area.Y; y <= area.Top; y++)
                    if (world[new Spot(x, y)] is { IsSolid: true, IsPlaced: true })
                        return true;
            return false;
        }
    }
}
