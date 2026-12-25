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
    /// solid. It reads the World as it is at every call. When it is over, tell the Mob's MobAttack how long it rests.
    /// </summary>
    public sealed class Rush
    {
        private readonly RushShape shape;
        private readonly float width;
        private float height;
        // Over its body, as the oak of a Hill Ram: it needs room and hurts nobody.
        private readonly float above;
        // Right is 1, left -1.
        private readonly int way;
        private readonly HashSet<int> hurt = new HashSet<int>();
        // Where the last Passes ran: one stretch for each row it was on, and how far its lance came in it.
        private readonly List<(float From, float To, int Row, float Tip)> swept = new List<(float, float, int, float)>();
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

        /// <summary>The rush of this Mob, which needs room for what it carries too.</summary>
        public Rush(Mob mob, Body from, bool right) : this((RushShape)mob.Attack, from, right) => above = mob.Above;

        /// <summary>It is lower from now on and runs on: a drift that has lost its fourth coat. line is its MobState.Line.</summary>
        public void Becomes(Mob line) => height = line.Height;

        /// <summary>
        /// Whether this body was in the way of the last Passes: another ram, whose horns then meet its own. Stun both.
        /// </summary>
        public bool Meets(Body other)
        {
            foreach ((float from, float to, int on, float _) in swept)
                if (other.Overlaps(Math.Min(from, to) - width / 2, on, Math.Max(from, to) + width / 2, on + height))
                    return true;
            return false;
        }

        public Body Body => new Body(x, row + height / 2, width, height);

        public RushEnd End { get; private set; }

        public bool IsOver => End != RushEnd.None;

        private int Rows => (int)Math.Ceiling(height + above);

        public RushEnd Passes(World world, double seconds)
        {
            swept.Clear();
            if (IsOver)
                return End;
            float left = (float)Math.Min(shape.Speed * seconds, shape.Far - gone);
            while (left > 0)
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
                        gone += step / 2;
                        RunTo(world, middle);
                        return End = RushEnd.Gap;
                    }
                    row--;
                }
                RunTo(world, x + way * step);
                gone += step;
                left -= step;
            }
            if (gone >= shape.Far - CellCast.Hair)
                End = RushEnd.Far;
            return End;
        }

        /// <summary>
        /// True once for each player: this body was in the way of the last Passes, or of the lance if it has one. Ask
        /// after each. A rush that does not move hurts nobody.
        /// </summary>
        public bool TryHit(int player, Body body) => (shape.Ahead > 0 ? LanceMeets(body) : Meets(body)) && hurt.Add(player);

        private bool LanceMeets(Body body)
        {
            foreach ((float from, float _, int on, float tip) in swept)
            {
                float nose = from + way * width / 2, low = on + (height - shape.High) / 2;
                if (body.Overlaps(Math.Min(nose, tip), low, Math.Max(nose, tip), low + shape.High))
                    return true;
            }
            return false;
        }

        // Where the lance ends with its body there: at the first Block in its way, so that nobody behind a wall is hurt.
        private float TipAt(World world, float middle)
        {
            float nose = middle + way * width / 2, tip = nose + way * shape.Ahead;
            float low = row + (height - shape.High) / 2;
            int column = way > 0 ? (int)Math.Floor(nose + CellCast.Hair) : (int)Math.Ceiling(nose - CellCast.Hair) - 1;
            for (; way > 0 ? column < tip : column + 1 > tip; column += way)
                for (int y = (int)Math.Floor(low); y < low + shape.High; y++)
                    if (world[new Spot(column, y)].IsSolid)
                        return way > 0 ? column : column + 1;
            return tip;
        }

        private void RunTo(World world, float to)
        {
            int last = swept.Count - 1;
            float tip = TipAt(world, to);
            if (last >= 0 && swept[last].Row == row)
                swept[last] = (swept[last].From, to, row, tip);
            else
                swept.Add((x, to, row, tip));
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
