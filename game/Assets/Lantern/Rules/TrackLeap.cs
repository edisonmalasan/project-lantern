using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>One leap of Nobody's Tracks. Every PC uses the start and landing sent at launch.</summary>
    public sealed class TrackLeap
    {
        /// <summary>Its body falls so fast when nothing carries it.</summary>
        internal const float FallSpeed = 20;

        private static Mob Line => Mob.Of(MobKind.NobodysTracks);
        private static LeapShape Shape => (LeapShape)Line.Attack;
        private readonly float x, y, toX, toY;
        private readonly HashSet<int> hit = new HashSet<int>();
        public readonly double Seconds;

        public TrackLeap(MobState strike)
        {
            x = strike.FromX;
            y = strike.FromY;
            toX = strike.AimX;
            toY = strike.AimY;
            Seconds = Math.Max(0.2, Math.Abs(toX - x) / Shape.Speed);
        }

        public Body At(double seconds)
        {
            float t = (float)Math.Clamp(seconds / Seconds, 0, 1);
            return new Body(x + (toX - x) * t, y + (toY - y) * t + 4 * Shape.High * t * (1 - t),
                Line.Width, Line.Height);
        }

        internal static bool OnLoose(World world, Body body)
        {
            float feet = body.Y - body.Height / 2;
            int row = (int)Math.Round(feet) - 1;
            if (Math.Abs(feet - row - 1) > Body.Touch)
                return false;
            bool supported = false;
            for (int column = (int)Math.Floor(body.X - body.Width / 2 + Body.Touch);
                column < body.X + body.Width / 2 - Body.Touch; column++)
            {
                Block block = world[new Spot(column, row)];
                if (!block.CarriesFeet)
                    continue;
                if (Digging.GroundOf(block.Kind) != Ground.Loose)
                    return false;
                supported = true;
            }
            return supported;
        }

        // The height at which something carries it, here or further down. A leap may end anywhere between two columns, so it
        // is held by whatever is under any part of it.
        internal static float LiesAt(World world, Body body)
        {
            float left = body.X - body.Width / 2, right = body.X + body.Width / 2;
            for (int row = (int)Math.Floor(body.Y - body.Height / 2 + Body.Touch) - 1; ; row--)
                for (int column = (int)Math.Floor(left + Body.Touch); column < right - Body.Touch; column++)
                    // Below the World everything carries.
                    if (world[new Spot(column, row)].CarriesFeet)
                        return row + 1 + body.Height / 2;
        }

        internal static MobState Launch(MobState it, Body target, double now) =>
            it.At(it.X, it.Y, target.X >= it.X).Doing(MobAct.Strikes, now, target.X,
                target.Y - target.Height / 2 + Line.Height / 2);

        internal static bool CanStart(World world, WorldObjects objects, MobState it, Body target)
        {
            if (Math.Abs(it.X - target.X) > Shape.Far || !OnLoose(world, target) || !OnLoose(world, it.Room))
                return false;
            // The endpoints can both be sand with a complete strip of planks between them.
            int row = (int)Math.Round(it.Y - Line.Height / 2) - 1;
            int firm = 0;
            for (int col = (int)Math.Floor(Math.Min(it.X, target.X)); col < Math.Max(it.X, target.X); col++)
            {
                Block below = world[new Spot(col, row)];
                firm = below.CarriesFeet && Digging.GroundOf(below.Kind) != Ground.Loose ? firm + 1 : 0;
                if (firm >= 3)
                    return false;
            }
            var leap = new TrackLeap(Launch(it, target, 0));
            return OnLoose(world, leap.At(leap.Seconds))
                && leap.ClearUntil(world, objects, 0, leap.Seconds) >= leap.Seconds;
        }

        // Check between ticks as well, including a late tick that would otherwise cross a whole wall.
        internal double ClearUntil(World world, WorldObjects objects, double from, double to)
        {
            double clear = from;
            for (double at = from; ; at = Math.Min(to, at + 0.005))
            {
                Body body = At(at);
                for (int col = (int)Math.Floor(body.X - body.Width / 2 + Body.Touch); col < body.X + body.Width / 2 - Body.Touch; col++)
                    for (int row = (int)Math.Floor(body.Y - body.Height / 2 + Body.Touch); row < body.Y + body.Height / 2 - Body.Touch; row++)
                    {
                        var spot = new Spot(col, row);
                        if (world[spot].IsSolid || objects != null && objects.IsShutDoor(spot))
                            return clear;
                    }
                clear = at;
                if (at >= to)
                    return clear;
            }
        }

        /// <summary>On the player's own PC. A hit anywhere in flight, once, never through cover.</summary>
        public bool TryHit(World world, int player, Body body, double since, WorldObjects objects = null)
        {
            if (since < 0 || since > Seconds)
                return false;
            Body here = At(since);
            return body.Overlaps(here.X - here.Width / 2, here.Y - here.Height / 2, here.X + here.Width / 2, here.Y + here.Height / 2)
                && MobSight.IsClear(world, here.X, here.Y, body.X, body.Y)
                && ClearUntil(world, objects, 0, since) >= since && hit.Add(player);
        }
    }
}
