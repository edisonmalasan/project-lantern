using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum RushEnd
    {
        /// <summary>It still runs.</summary>
        None,
        /// <summary>It has run as far as it goes.</summary>
        Far,
        /// <summary>Into something solid.</summary>
        Wall,
        /// <summary>Nothing carries it: a gap wider than itself, or an edge. It falls as any walking Mob does.</summary>
        Gap
    }

    /// <summary>
    /// One rush along the ground, the Host's (mob-numbers.md, "How far a walking Mob jumps"): straight on, jumping over
    /// nothing. It steps up 1 as when it walks, rolls over a gap narrower than itself and stops at what is solid. It
    /// reads the World as it is at every call. When it is over, tell the Mob's MobAttack how long it rests.
    /// </summary>
    public sealed class Rush
    {
        private readonly RushShape shape;
        private readonly float width, height;
        // Right is 1, left -1.
        private readonly int way;
        private readonly HashSet<int> hurt = new HashSet<int>();
        // The middle, and the row of its feet; and both as they were before the last step.
        private float x, wasX, gone;
        private int row, wasRow;

        /// <summary>from is the Mob's body, standing where the rush begins.</summary>
        public Rush(RushShape shape, Body from, bool right)
        {
            this.shape = shape ?? throw new ArgumentNullException(nameof(shape));
            width = from.Width;
            height = from.Height;
            way = right ? 1 : -1;
            x = wasX = from.X;
            row = wasRow = (int)Math.Ceiling(from.Y - from.Height / 2 - Body.Touch);
        }

        public Body Body => new Body(x, row + height / 2, width, height);

        public RushEnd End { get; private set; }

        public bool IsOver => End != RushEnd.None;

        private int Rows => (int)Math.Ceiling(height);

        public RushEnd Passes(World world, double seconds)
        {
            wasX = x;
            wasRow = row;
            if (IsOver)
                return End;
            float left = (float)Math.Min(shape.Speed * seconds, shape.Far - gone);
            while (left > 0)
            {
                // With its nose on the side of a column, it looks into that one.
                float nose = x + way * width / 2;
                int side = (int)Math.Round(nose);
                if (Math.Abs(nose - side) < CellCast.Hair && !TryGoOn(world, way > 0 ? side : side - 1))
                    return End = RushEnd.Wall;
                // As far as the next side of a column that its nose or its back comes to.
                float step = Math.Min(left, Math.Min(ToSide(nose), ToSide(x - way * width / 2)));
                // On the way there the same columns are under it all along.
                float middle = x + way * step / 2;
                if (!IsCarried(world, middle))
                {
                    gone += step / 2;
                    x = middle;
                    return End = RushEnd.Gap;
                }
                x += way * step;
                gone += step;
                left -= step;
            }
            if (gone >= shape.Far - CellCast.Hair)
                End = RushEnd.Far;
            return End;
        }

        /// <summary>
        /// True once for each player: this body was in the way of the last step. Ask after each Passes. A rush that does
        /// not move hurts nobody.
        /// </summary>
        public bool TryHit(int player, Body body) =>
            x != wasX
            && body.Overlaps(Math.Min(x, wasX) - width / 2, Math.Min(row, wasRow),
                Math.Max(x, wasX) + width / 2, Math.Max(row, wasRow) + height)
            && hurt.Add(player);

        // How far an edge there goes to the next side of a column: more than nothing, and one Block at the most.
        private float ToSide(float edge) => way > 0
            ? (float)Math.Floor(edge + CellCast.Hair) + 1 - edge
            : edge - (float)Math.Ceiling(edge - CellCast.Hair) + 1;

        private int First(float middle) => (int)Math.Floor(middle - width / 2 + CellCast.Hair);

        private int Last(float middle) => (int)Math.Ceiling(middle + width / 2 - CellCast.Hair) - 1;

        // Something under one of the columns it touches. A column it only meets with its side counts too, so that a gap
        // just as wide as itself does not catch it.
        private bool IsCarried(World world, float middle)
        {
            for (int column = (int)Math.Floor(middle - width / 2 - CellCast.Hair); column <= (int)Math.Floor(middle + width / 2 + CellCast.Hair); column++)
                if (world[new Spot(column, row - 1)].CarriesFeet)
                    return true;
            return false;
        }

        private bool IsFree(World world, int column, int lowest)
        {
            for (int y = lowest; y < lowest + Rows; y++)
                if (world[new Spot(column, y)].IsSolid)
                    return false;
            return true;
        }

        // Whether it can go on into this column, a Block higher if need be.
        private bool TryGoOn(World world, int column)
        {
            if (IsFree(world, column, row))
                return true;
            for (int under = First(x); under <= Last(x); under++)
                if (!IsFree(world, under, row + 1))
                    return false;
            if (!IsFree(world, column, row + 1))
                return false;
            row++;
            return true;
        }
    }
}
