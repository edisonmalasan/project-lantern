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
        /// <summary>A drop of 2 or more under all of it: a gap wider than itself, or an edge. It falls as any walking Mob does.</summary>
        Gap
    }

    /// <summary>
    /// One rush along the ground, the Host's (mob-numbers.md, "How far a walking Mob jumps"): straight on, jumping over
    /// nothing. It steps up 1 and down 1 as when it walks, rolls over a gap narrower than itself and stops at what is
    /// solid. On ice it goes further. It reads the World as it is at every call. When it is over, tell the Mob's MobAttack how long it rests.
    /// </summary>
    public sealed class Rush
    {
        private readonly RushShape shape;
        private readonly float width, height;
        // Right is 1, left -1.
        private readonly int way;
        private readonly HashSet<int> hurt = new HashSet<int>();
        // Where the last Passes ran: one stretch for each row it was on.
        private readonly List<(float From, float To, int Row)> swept = new List<(float, float, int)>();
        // The middle, and the row of its feet.
        private float x, gone;
        private int row;

        /// <summary>from is the Mob's body, standing where the rush begins.</summary>
        public Rush(RushShape shape, Body from, bool right)
        {
            this.shape = shape ?? throw new ArgumentNullException(nameof(shape));
            width = from.Width;
            height = from.Height;
            way = right ? 1 : -1;
            x = from.X;
            row = (int)Math.Ceiling(from.Y - from.Height / 2 - Body.Touch);
        }

        public Body Body => new Body(x, row + height / 2, width, height);

        public RushEnd End { get; private set; }

        public bool IsOver => End != RushEnd.None;

        private int Rows => (int)Math.Ceiling(height);

        public RushEnd Passes(World world, double seconds)
        {
            swept.Clear();
            if (IsOver)
                return End;
            float left = (float)(shape.Speed * seconds);
            while (left > 0 && shape.Far - gone > CellCast.Hair)
            {
                float nose = x + way * width / 2;
                // The column its nose is in or comes to: also one that it leans into by a hair, or that was just filled.
                int ahead = way > 0 ? (int)Math.Floor(nose + CellCast.Hair) : (int)Math.Ceiling(nose - CellCast.Hair) - 1;
                if (!TryGoOn(world, ahead))
                    return End = RushEnd.Wall;
                // As far as the next side of a column that its nose or its back comes to.
                float step = Math.Min(left, Math.Min(ToSide(nose), ToSide(x - way * width / 2)));
                // On the way there the same columns are under it all along.
                float middle = x + way * step / 2;
                if (!IsCarried(world, middle, row))
                {
                    // 1 down is a step, which it runs down. With nothing there either, it falls.
                    if (!IsCarried(world, middle, row - 1))
                    {
                        step = Math.Min(step, shape.Far - gone);
                        gone += step / 2;
                        RunTo(x + way * step / 2);
                        return End = RushEnd.Gap;
                    }
                    row--;
                }
                // On ice each Block takes less of what it has left.
                float further = Ice.IsUnder(world, new Body(middle, row + height / 2, width, height)) ? Ice.RushGoes : 1;
                step = Math.Min(step, (shape.Far - gone) * further);
                RunTo(x + way * step);
                gone += step / further;
                left -= step;
            }
            if (gone >= shape.Far - CellCast.Hair)
                End = RushEnd.Far;
            return End;
        }

        /// <summary>
        /// True once for each player: this body was in the way of the last Passes. Ask after each. A rush that does not
        /// move hurts nobody.
        /// </summary>
        public bool TryHit(int player, Body body)
        {
            foreach ((float from, float to, int on) in swept)
                if (body.Overlaps(Math.Min(from, to) - width / 2, on, Math.Max(from, to) + width / 2, on + height))
                    return hurt.Add(player);
            return false;
        }

        private void RunTo(float to)
        {
            int last = swept.Count - 1;
            if (last >= 0 && swept[last].Row == row)
                swept[last] = (swept[last].From, to, row);
            else
                swept.Add((x, to, row));
            x = to;
        }

        // How far an edge there goes to the next side of a column: more than nothing, and one Block at the most.
        private float ToSide(float edge) => way > 0
            ? (float)Math.Floor(edge + CellCast.Hair) + 1 - edge
            : edge - (float)Math.Ceiling(edge - CellCast.Hair) + 1;

        private int First(float middle) => (int)Math.Floor(middle - width / 2 + CellCast.Hair);

        private int Last(float middle) => (int)Math.Ceiling(middle + width / 2 - CellCast.Hair) - 1;

        // Something under one of the columns it touches. A column it only meets with its side counts too, so that a gap
        // just as wide as itself does not catch it.
        private bool IsCarried(World world, float middle, int onRow)
        {
            for (int column = (int)Math.Floor(middle - width / 2 - CellCast.Hair); column <= (int)Math.Floor(middle + width / 2 + CellCast.Hair); column++)
                if (world[new Spot(column, onRow - 1)].CarriesFeet)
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
