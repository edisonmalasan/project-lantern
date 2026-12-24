using System;

namespace Lantern.Rules
{
    /// <summary>
    /// Great-Uncle Gulp on his way: as a hill he hops in his rests, and out of his hole he climbs. He hurts nobody then. Every
    /// PC works it out from the same order, UncleOrders.Walks.
    /// </summary>
    public readonly struct UncleWalk
    {
        /// <summary>The middle of his box, or of one of the three, at the start and at the end.</summary>
        public readonly float FromX, ToX;

        /// <summary>In seconds.</summary>
        public readonly float Takes;

        internal UncleWalk(float fromX, float toX, float takes)
        {
            FromX = fromX;
            ToX = toX;
            Takes = takes;
        }

        // On a Guest's PC the order may come before it begins, and a hop to where he stands takes no time.
        public float XAt(float time) => time <= 0 ? FromX : time >= Takes ? ToX : FromX + (ToX - FromX) * time / Takes;

        /// <summary>
        /// Where he hops to within so many seconds, UncleChooser.HopsFor: towards the nearest player, and no further than over
        /// them.
        /// </summary>
        public static float Hop(UncleGreen green, int thingsOut, float x, float toPlayer, float seconds)
        {
            float far = Math.Min(Math.Abs(toPlayer - x), Uncle.HopSpeed[thingsOut] * seconds);
            return green.AtMost(toPlayer > x ? x + far : x - far, Uncle.Hill[thingsOut].Wide);
        }

        /// <summary>
        /// Where he stands once he has climbed out of the hole that is open in this column. If it is so narrow that it carries
        /// him, over it. Else beside it: on the side of the nearest player, or on the other one if a garden wall is too near.
        /// </summary>
        public static float OutOf(World world, UncleGreen green, int column, UncleForm form, float toPlayer)
        {
            bool IsOpen(int x) => green.Inside.HasColumn(x) && !world[new Spot(x, green.Grass)].IsSolid;

            int wide = form.Box.Wide, left = column, right = column;
            while (IsOpen(left - 1))
                left--;
            while (IsOpen(right + 1))
                right++;
            float middle = (left + right + 1) / 2f;
            if (UncleForm.IsRooted(form.Shape) || !IsOpen(column))
                return form.Middle(green, column + 0.5f);
            // The ball drops into a hole that is a little narrower than himself.
            if (right - left + 1 < (form.Shape == UncleShape.Ball ? Uncle.StopsWide : wide))
                return green.AtMost(middle, wide);

            float atRight = right + 1 + wide / 2f, atLeft = left - wide / 2f;
            float near = toPlayer >= middle ? atRight : atLeft, far = toPlayer >= middle ? atLeft : atRight;
            return green.AtMost(near, wide) == near ? near : green.AtMost(far, wide) == far ? far : green.AtMost(middle, wide);
        }
    }
}
