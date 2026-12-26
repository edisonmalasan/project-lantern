using System;

namespace Lantern.Rules
{
    /// <summary>
    /// The Trip thread (docs/sandbox/step-3-numbers.md, 3C): a line from one end to the other, along the middle of a row or
    /// a column of cells, the two cells of its ends too. Coming to it counts, being there does not.
    /// </summary>
    public static class TripThread
    {
        /// <summary>How far apart its ends may be, in Blocks, and how long after it fired it is ready again, in seconds.</summary>
        public const int Longest = 16;
        public const double ResetsFor = 1;

        public static bool MayStretch(Spot from, Spot to)
        {
            long across = Math.Abs((long)to.X - from.X), up = Math.Abs((long)to.Y - from.Y);
            return (across == 0) != (up == 0) && across + up <= Longest;
        }

        /// <summary>
        /// Whether somebody who goes straight from the one place to the other crosses it. Whoever was put somewhere, by a
        /// lamp, a door or a load, went no way: give the same place twice.
        /// </summary>
        public static bool Crosses(Spot from, Spot to, Body was, Body now) =>
            !Meets(from, to, was, was) && Meets(from, to, was, now);

        private static bool Meets(Spot from, Spot to, Body was, Body now)
        {
            bool upright = from.X == to.X;
            double line = (upright ? from.X : from.Y) + 0.5;
            double low = upright ? Math.Min(from.Y, to.Y) : Math.Min(from.X, to.X);
            double high = (upright ? Math.Max(from.Y, to.Y) : Math.Max(from.X, to.X)) + 1;
            var a = new Sides(was, upright);
            var b = new Sides(now, upright);
            if (!double.IsFinite(a.Sum + b.Sum))
                return false;
            double first = 0, last = 1;
            PinOrgan.Narrow(a.Near - line, b.Near - line, ref first, ref last);
            PinOrgan.Narrow(line - a.Far, line - b.Far, ref first, ref last);
            PinOrgan.Narrow(a.Bottom - high + CellCast.Hair, b.Bottom - high + CellCast.Hair, ref first, ref last);
            PinOrgan.Narrow(low - a.Top + CellCast.Hair, low - b.Top + CellCast.Hair, ref first, ref last);
            return first <= last;
        }

        // A body as the line sees it: its two sides towards the line, and how far it reaches along it.
        private readonly struct Sides
        {
            public readonly double Near, Far, Bottom, Top;
            public double Sum => Near + Far + Bottom + Top;

            public Sides(Body body, bool upright)
            {
                double x = body.X, y = body.Y, wide = body.Width / 2.0, high = body.Height / 2.0;
                Near = upright ? x - wide : y - high;
                Far = upright ? x + wide : y + high;
                Bottom = upright ? y - high : x - wide;
                Top = upright ? y + high : x + wide;
            }
        }
    }
}
