using System;

namespace Lantern.Rules
{
    /// <summary>What Little Uncle is. The numbers will be sent: never change one.</summary>
    public enum LittleShape : byte
    {
        /// <summary>On flat ground, and out of every hole that is like none of the others.</summary>
        Hill = 0,
        Guard = 1,
        Bridge = 2,
        Ball = 3
    }

    /// <summary>
    /// What Little Uncle finds where he is poured: docs/sandbox/uncle-weapons.md, section 4. He measures it like water, row
    /// by row from below. This is not the rule of his great-uncle, UncleHole.
    /// </summary>
    public readonly struct LittleHole : IEquatable<LittleHole>
    {
        /// <summary>He fills no row that is wider, and no more rows than that.</summary>
        public const int MostWide = 6, MostDeep = 12;
        /// <summary>So far from the middle of its player he can be poured.</summary>
        public const float Within = 8f;

        internal const float Hair = 0.001f;
        public const float GuardWide = 1f, GuardHigh = 3f, BallSize = 1.5f;

        /// <summary>The free Spot above the ground where he was poured.</summary>
        public readonly Spot From;
        /// <summary>How many rows hold him, and how wide the widest of them is; 0 on flat ground.</summary>
        public readonly int Deep, Wide;
        /// <summary>The highest row that holds him: its first Spot and how many it has.</summary>
        public readonly Spot Mouth;
        public readonly int MouthWide;
        public readonly LittleShape Shape;

        private LittleHole(World world, Spot from, int deep, int wide, Spot mouth, int mouthWide)
        {
            From = from;
            Deep = deep;
            Wide = wide;
            Mouth = mouth;
            MouthWide = mouthWide;
            Shape = LittleShape.Hill;
            LittleShape fits = ShapeOf(wide, deep);
            if (fits == LittleShape.Guard && IsFree(world, Above(GuardWide, GuardHigh))
                || fits == LittleShape.Ball && IsFree(world, Above(BallSize, BallSize)) || fits == LittleShape.Bridge)
                Shape = fits;
        }

        /// <summary>What a hole of this size makes of him.</summary>
        public static LittleShape ShapeOf(int wide, int deep)
        {
            if (wide >= 1 && wide <= 2 && deep >= 3)
                return LittleShape.Guard;
            if (wide >= 2 && wide <= 3 && deep == wide)
                return LittleShape.Ball;
            return wide >= 3 && wide <= MostWide ? LittleShape.Bridge : LittleShape.Hill;
        }

        /// <summary>A body of this size in the middle of the mouth, on him who fills the hole.</summary>
        public Body Above(float width, float height) => new Body(Mouth.X + MouthWide / 2f, Mouth.Y + 1 + height / 2f, width, height);

        /// <summary>from: a free Spot. Platforms are no ground to him and no wall.</summary>
        public static LittleHole Measure(World world, Spot from)
        {
            int left = from.X, right = from.X, wide = 0, deep = 0, seed = from.X;
            // The first row lies on ground alone.
            int heldFrom = 0, heldTo = -1;
            for (int row = from.Y; deep < MostDeep; row++)
            {
                int first = seed, last = seed;
                while (last - first < MostWide && IsFree(world, first - 1, row))
                    first--;
                while (last - first < MostWide && IsFree(world, last + 1, row))
                    last++;
                bool holds = last - first < MostWide;
                for (int x = first; x <= last && holds; x++)
                    holds = !IsFree(world, x, row - 1) || x >= heldFrom && x <= heldTo;
                if (!holds)
                    break;
                (left, right, heldFrom, heldTo) = (first, last, first, last);
                wide = Math.Max(wide, last - first + 1);
                deep++;
                if (!(Next(world, from.X, first, last, row + 1) is int next))
                    break;
                seed = next;
            }
            return new LittleHole(world, from, deep, wide, new Spot(left, from.Y + Math.Max(deep - 1, 0)), right - left + 1);
        }

        // Where he rises on: nearest to where he was poured. Null under a roof.
        private static int? Next(World world, int from, int first, int last, int row)
        {
            int? next = null;
            for (int x = first; x <= last; x++)
                if (IsFree(world, x, row) && !(next is int best && Math.Abs(best - from) <= Math.Abs(x - from)))
                    next = x;
            return next;
        }

        /// <summary>
        /// Where he is poured by somebody who points at this place; null if there is no such place. Without a mouse the
        /// place is GrumpyBoxes.Along. Any ground carries him, also loose; into the air he falls to it.
        /// </summary>
        public static Spot? Where(World world, Body player, float x, float y)
        {
            int column = (int)Math.Floor(x), row = (int)Math.Floor(y), pointed = row;
            if (!world.Contains(new Spot(column, row)))
                return null;
            if (IsFree(world, column, row))
                while (IsFree(world, column, row - 1))
                    row--;
            else
                do
                    row++;
                while (row <= pointed + GrumpyBoxes.Higher && !IsFree(world, column, row));
            return CanPour(world, player, new Spot(column, row)) ? new Spot(column, row) : (Spot?)null;
        }

        /// <summary>Whether the Host lets him be poured into this Spot. slack: how much further the player may be by now.</summary>
        public static bool CanPour(World world, Body player, Spot spot, float slack = 0f) =>
            IsFree(world, spot.X, spot.Y) && spot.Y > 0 && !IsFree(world, spot.X, spot.Y - 1)
            && player.IsWithin(Within + slack, spot.X + 0.5f, spot.Y + 0.5f);

        /// <summary>
        /// Where he is after somebody dug or built: down to the ground, or up out of a Block. Null if there is no way up.
        /// </summary>
        internal static Spot? Settle(World world, Spot from)
        {
            int row = from.Y;
            while (IsFree(world, from.X, row) && IsFree(world, from.X, row - 1))
                row--;
            while (!IsFree(world, from.X, row) && row <= from.Y + MostDeep)
                row++;
            return IsFree(world, from.X, row) ? new Spot(from.X, row) : (Spot?)null;
        }

        // Nothing is free outside the World.
        private static bool IsFree(World world, int x, int y) => !world[new Spot(x, y)].IsSolid;

        private static bool IsFree(World world, Body body)
        {
            for (int x = (int)Math.Floor(body.X - body.Width / 2f + Body.Touch); x < body.X + body.Width / 2f - Body.Touch; x++)
                for (int y = (int)Math.Floor(body.Y - body.Height / 2f + Body.Touch); y < body.Y + body.Height / 2f - Body.Touch; y++)
                    if (!IsFree(world, x, y))
                        return false;
            return true;
        }

        public bool Equals(LittleHole other) => From.Equals(other.From) && Deep == other.Deep && Wide == other.Wide
            && Mouth.Equals(other.Mouth) && MouthWide == other.MouthWide && Shape == other.Shape;

        public override bool Equals(object other) => other is LittleHole hole && Equals(hole);

        public override int GetHashCode() => (From, Deep, Wide, Shape).GetHashCode();
    }
}
