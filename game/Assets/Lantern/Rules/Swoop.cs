using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// One swoop of a flying Mob, its attack: down along a curve, through the place it was aimed at, and up again on the
    /// other side as high as it was. A Block in its curve ends it. It goes in steps of its own, from two places alone, so
    /// that every PC with the same Blocks sees the same (Of).
    /// </summary>
    public sealed class Swoop
    {
        /// <summary>It begins one only so high over somebody, and so far to one side of them: at the ends of its circle.</summary>
        public const float LeastOver = 3, LeastAside = 2;

        /// <summary>One step of its own, in seconds.</summary>
        private const double Step = 0.01;

        // At the bottom of a steep curve it all but stands still across: no step skips more of the curve than this.
        private const double MostOfTheCurve = 0.05;

        private readonly SwoopShape shape;
        private readonly float width, height;
        private readonly double fromX, fromY, aimX, aimY;
        private readonly HashSet<int> hurt = new HashSet<int>();
        // Where its body was in the last Passes, step by step.
        private readonly List<Body> danger = new List<Body>();
        // How much of the curve it has flown, from 0 to 1; at a half it is where it aimed.
        private double along;
        private double left;

        public Body Body { get; private set; }

        /// <summary>It has flown its whole curve, or run into something.</summary>
        public bool IsOver { get; private set; }

        /// <summary>A Block was in its way: it is beside it now, and falls to the ground.</summary>
        public bool HasBumped { get; private set; }

        /// <summary>To a place Aim gave.</summary>
        public Swoop(SwoopShape shape, Body from, float aimX, float aimY)
        {
            this.shape = shape ?? throw new ArgumentNullException(nameof(shape));
            width = from.Width;
            height = from.Height;
            fromX = from.X;
            fromY = from.Y;
            this.aimX = aimX;
            this.aimY = aimY;
            Body = from;
        }

        /// <summary>The swoop of a Mob that Strikes, as the Host said it. Make it once, when that act is heard of.</summary>
        public static Swoop Of(MobState mob)
        {
            Mob its = Mob.Of(mob.Kind);
            return new Swoop((SwoopShape)its.Attack, new Body(mob.FromX, mob.FromY, its.Width, its.Height), mob.AimX, mob.AimY);
        }

        /// <summary>Whether a Mob here begins its warning because of this player. Under a roof there is no free line.</summary>
        public static bool MayBegin(World world, Body mob, Body player) =>
            mob.Y - player.Y >= LeastOver && Math.Abs(mob.X - player.X) >= LeastAside
            && MobSight.IsClear(world, mob.X, mob.Y, player.X, player.Y);

        /// <summary>Where it goes when its warning ends now: through the middle of the player, no further to the side than it swoops.</summary>
        public static (float X, float Y) Aim(SwoopShape shape, Body mob, Body player) =>
            (Math.Max(mob.X - shape.Far, Math.Min(mob.X + shape.Far, player.X)), player.Y);

        public void Passes(World world, double seconds)
        {
            danger.Clear();
            left += seconds;
            // A hair, so that ten steps of 0.01 are 0.1.
            while (!IsOver && left >= Step - 1e-9)
            {
                left -= Step;
                // As steep as it is in the middle of this step.
                along += Share(along + Share(along) / 2);
                if (along >= 1)
                {
                    along = 1;
                    IsOver = true;
                }
                double fromTheMiddle = 2 * along - 1;
                var next = new Body((float)(fromX + 2 * (aimX - fromX) * along),
                    (float)(aimY + (fromY - aimY) * fromTheMiddle * fromTheMiddle), width, height);
                if (!FreeAir.HasRoom(world, next))
                {
                    IsOver = HasBumped = true;
                    return;
                }
                Body = next;
                danger.Add(next);
            }
        }

        // How much of the curve it flies in one step, where it is as steep as there.
        private double Share(double there)
        {
            double across = 2 * (aimX - fromX), up = 4 * (fromY - aimY) * (2 * there - 1);
            return Math.Min(MostOfTheCurve, shape.Speed * Step / Math.Sqrt(across * across + up * up));
        }

        /// <summary>True once for each player whom it flew into in the last Passes. It is as wide as its shape says, whatever its body is.</summary>
        public bool TryHit(int player, Body body)
        {
            foreach (Body one in danger)
                if (body.Overlaps(one.X - shape.Wide / 2, one.Y - one.Height / 2, one.X + shape.Wide / 2, one.Y + one.Height / 2))
                    return hurt.Add(player);
            return false;
        }
    }

    /// <summary>What the air has room for.</summary>
    internal static class FreeAir
    {
        /// <summary>Whether no solid Block is in this body. A slope fills its Spot, as for all Mobs.</summary>
        public static bool HasRoom(World world, Body body)
        {
            for (int x = (int)Math.Floor(body.X - body.Width / 2 + Body.Touch); x <= (int)Math.Floor(body.X + body.Width / 2 - Body.Touch); x++)
                for (int y = (int)Math.Floor(body.Y - body.Height / 2 + Body.Touch); y <= (int)Math.Floor(body.Y + body.Height / 2 - Body.Touch); y++)
                    if (world[new Spot(x, y)].IsSolid)
                        return false;
            return true;
        }

        /// <summary>
        /// This body, sunk to so far over what carries feet under it. It never rises. Where there is nothing under it for
        /// MobSpawning.NearUp it stays where it is.
        /// </summary>
        public static Body Sunk(World world, Body body, float over)
        {
            int first = (int)Math.Floor(body.X - body.Width / 2 + Body.Touch), last = (int)Math.Floor(body.X + body.Width / 2 - Body.Touch);
            float feet = body.Y - body.Height / 2;
            for (int row = (int)Math.Floor(feet + Body.Touch); row >= feet - MobSpawning.NearUp; row--)
                for (int x = first; x <= last; x++)
                    if (world[new Spot(x, row - 1)].CarriesFeet)
                        return new Body(body.X, Math.Min(feet, row + over) + body.Height / 2, body.Width, body.Height);
            return body;
        }
    }
}
