using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// One leap through the air, the attack: up, over and down on somebody. It hurts only on the way down and in the
    /// moment of landing. A Block in its way stops it, and it falls there. It goes in steps of its own, so that every PC
    /// with the same Blocks sees the same.
    /// </summary>
    public sealed class Leap
    {
        /// <summary>It leaps at nobody who stands higher over it, nor where the ground is deeper under it.</summary>
        public const float MostAbove = 2, MostBelow = 4;

        /// <summary>One step of its own, in seconds.</summary>
        private const double Step = 0.01;

        private readonly float width, height, toX;
        private readonly double pull;
        private readonly HashSet<int> hurt = new HashSet<int>();
        // Where its body was on the way down, in the last Passes: from each step to the next.
        private readonly List<(float Left, float Bottom, float Right, float Top)> danger = new List<(float, float, float, float)>();
        // The middle and the feet, and how fast they go to the right and up.
        private double x, feet, across, up;
        private double left;

        public Body Body => new Body((float)x, (float)feet + height / 2, width, height);

        public bool IsOver { get; private set; }

        /// <summary>How much of the last Passes there was after it had landed.</summary>
        internal double Left => left;

        /// <summary>Whether it comes down now, and hurts.</summary>
        public bool IsFalling => !IsOver && up < 0;

        /// <summary>To a place Target gave.</summary>
        public Leap(LeapShape shape, Body from, float toX, float toFeet)
        {
            width = from.Width;
            height = from.Height;
            this.toX = toX;
            x = from.X;
            feet = from.Y - from.Height / 2;
            pull = Arc.PullFor(shape.High, shape.Takes);
            var arc = new Arc(shape.High, pull, toFeet - feet);
            up = pull * arc.Rises;
            across = (toX - x) / arc.Seconds;
        }

        /// <summary>Whether a Mob here begins its warning because of this player: so near, and with ground to land on.</summary>
        public static bool MayBegin(World world, LeapShape shape, Body mob, Body player) =>
            Math.Abs(player.X - mob.X) <= shape.Far
            && player.Y - player.Height / 2 <= mob.Y - mob.Height / 2 + MostAbove + Body.Touch
            && MobSight.IsClear(world, mob.X, mob.Y, player.X, player.Y)
            && Target(world, shape, mob, player) != null;

        /// <summary>
        /// Where it comes down when it leaps now, at the end of its warning: where the player's feet are, or on the
        /// ground under them; no further off than it leaps. Null if there is no ground: then it does not leap.
        /// </summary>
        public static (float X, float Feet)? Target(World world, LeapShape shape, Body mob, Body player)
        {
            float there = Math.Max(mob.X - shape.Far, Math.Min(mob.X + shape.Far, player.X));
            float own = mob.Y - mob.Height / 2;
            int column = (int)Math.Floor(there);
            int row = (int)Math.Ceiling(player.Y - player.Height / 2 - Body.Touch);
            while (row >= own - MostBelow && !world[new Spot(column, row - 1)].CarriesFeet)
                row--;
            return row >= own - MostBelow - Body.Touch && row <= own + MostAbove + Body.Touch ? (there, row) : ((float, float)?)null;
        }

        public void Passes(World world, double seconds)
        {
            danger.Clear();
            left += seconds;
            // A hair, so that ten steps of 0.01 are 0.1.
            while (!IsOver && left >= Step - 1e-9)
            {
                left -= Step;
                double was = feet;
                Across(world);
                UpOrDown(world);
                if (up < 0)
                    danger.Add(((float)x - width / 2, (float)feet, (float)x + width / 2, (float)was + height));
            }
        }

        private int First => (int)Math.Floor(x - width / 2 + CellCast.Hair);

        private int Last => (int)Math.Ceiling(x + width / 2 - CellCast.Hair) - 1;

        private void Across(World world)
        {
            if (across == 0)
                return;
            double was = x;
            x = across > 0 ? Math.Min(x + across * Step, toX) : Math.Max(x + across * Step, toX);
            int column = across > 0 ? Last : First;
            if (IsFree(world, column, feet))
                return;
            // Beside it, unless it was further back already.
            x = across > 0 ? Math.Max(was, column - width / 2) : Math.Min(was, column + 1 + width / 2);
            across = 0;
        }

        private void UpOrDown(World world)
        {
            double to = feet + up * Step - pull * Step * Step / 2;
            up -= pull * Step;
            if (to > feet)
            {
                for (int column = First; column <= Last; column++)
                    if (!IsFree(world, column, to))
                    {
                        // Its head is at the roof, and from now on it falls.
                        feet = Math.Max(feet, Math.Ceiling(to + height - CellCast.Hair) - 1 - height);
                        up = 0;
                        return;
                    }
                feet = to;
                return;
            }
            for (int row = (int)Math.Floor(feet + CellCast.Hair); row >= to; row--)
                for (int column = First; column <= Last; column++)
                    if (world[new Spot(column, row - 1)].CarriesFeet)
                    {
                        feet = row;
                        IsOver = true;
                        return;
                    }
            feet = to;
        }

        private bool IsFree(World world, int column, double low)
        {
            for (int row = (int)Math.Floor(low + CellCast.Hair); row < low + height - CellCast.Hair; row++)
                if (world[new Spot(column, row)].IsSolid)
                    return false;
            return true;
        }

        /// <summary>True once for each player whom it came down on in the last Passes.</summary>
        public bool TryHit(int player, Body body) => Meets(body) && hurt.Add(player);

        /// <summary>Whether it came down on this body in the last Passes.</summary>
        internal bool Meets(Body body)
        {
            foreach ((float Left, float Bottom, float Right, float Top) one in danger)
                if (body.Overlaps(one.Left, one.Bottom, one.Right, one.Top))
                    return true;
            return false;
        }
    }
}
