using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>A throw and the path it has actually flown. Step it towards the moving hand, then ask Meets for hits.</summary>
    public sealed class ThighBone
    {
        public const float Sweep = 1.5f, Run = 8, Delivery = 1;
        public const double Fetch = 2, Opens = 1.5;
        public const int CatchesAt = 3;
        private static Power Power => Weapon.ThighBone.Of(1);

        public readonly Blow Blow;
        public float X { get; private set; }
        public float Y { get; private set; }
        public double At { get; private set; }
        public bool Returning { get; private set; }
        public bool Ended { get; private set; }
        public int? Carrier { get; private set; }
        public double Until => Carrier.HasValue ? At + Fetch : Blow.Time + Power.Life;

        // At most two seconds. Keep the turns, since the Host can hear of a hit after the return.
        private readonly List<(double At, float X, float Y)> path = new List<(double, float, float)>();

        public ThighBone(Blow blow) : this(blow, blow.Time, blow.X, blow.Y, false, null) { }

        internal ThighBone(Blow blow, double at, float x, float y, bool returning, int? carrier)
        {
            Blow = blow;
            Returning = returning;
            Carrier = carrier;
            Move(at, x, y);
        }

        private void Move(double at, float x, float y)
        {
            At = at;
            X = x;
            Y = y;
            path.Add((at, x, y));
        }

        /// <summary>The hand can move on either leg. Only the way back follows it.</summary>
        public void Step(World world, WorldObjects objects, Body hand, double now)
        {
            if (Ended || Carrier.HasValue || now <= At)
                return;
            double end = Math.Min(now, Until);
            if (!Returning)
            {
                double turn = Blow.Time + (double)Power.Reach / Power.Speed;
                double to = Math.Min(end, turn);
                var way = ShotPath.Way(Blow.DirX, Blow.DirY);
                float far = (float)((to - Blow.Time) * Power.Speed);
                bool blocked = !Fly(world, objects, to, Blow.X + way.X * far, Blow.Y + way.Y * far);
                Returning = blocked || to >= turn;
            }
            if (Returning && At < end)
            {
                double dx = hand.X - X, dy = hand.Y - Y;
                double distance = Math.Sqrt(dx * dx + dy * dy);
                if (distance <= Power.Round)
                {
                    Ended = true;
                    return;
                }
                double catchAt = At + (distance - Power.Round) / Power.Speed;
                double to = Math.Min(end, catchAt);
                double fraction = (to - At) * Power.Speed / distance;
                Ended = !Fly(world, objects, to, (float)(X + dx * fraction), (float)(Y + dy * fraction)) || to >= catchAt;
            }
            Ended |= end >= Until;
        }

        private bool Fly(World world, WorldObjects objects, double to, float x, float y)
        {
            if (CellCast.First(world, X, Y, x, y, Power.Round, platformsStop: false, objects: objects) is CellHit wall)
            {
                // Leave the centre just clear of the wall so it can fly away from it.
                var way = ShotPath.Way(x - X, y - Y);
                float back = wall.Along == 0 ? 0 : CellCast.Hair;
                Move(At + (to - At) * wall.Along, wall.X - way.X * back, wall.Y - way.Y * back);
                return false;
            }
            Move(to, x, y);
            return true;
        }

        /// <summary>First contact in this interval, including the optional sweep on a live thread.</summary>
        public double? Meets(World world, WorldObjects objects, Body body, double from, double to)
        {
            if (Carrier.HasValue || from > to || from >= Until)
                return null;
            float startRadius = Blow.Thread.IsNothing ? Power.Round : Sweep;
            if (from <= Blow.Time && to >= Blow.Time && WeaponHost.Gap(body, Blow.X, Blow.Y) <= startRadius)
            {
                float x = Math.Clamp(Blow.X, body.X - body.Width / 2, body.X + body.Width / 2);
                float y = Math.Clamp(Blow.Y, body.Y - body.Height / 2, body.Y + body.Height / 2);
                if (CellCast.First(world, Blow.X, Blow.Y, x, y, 0, platformsStop: false, objects: objects) == null)
                    return Blow.Time;
            }
            for (int i = 1; i < path.Count; i++)
            {
                var a = path[i - 1];
                var b = path[i];
                if (b.At < from || a.At > to || b.At <= a.At)
                    continue;
                double start = Math.Max(a.At, from), finish = Math.Min(b.At, to);
                (float X, float Y) Point(double time)
                {
                    double part = (time - a.At) / (b.At - a.At);
                    return ((float)(a.X + part * (b.X - a.X)), (float)(a.Y + part * (b.Y - a.Y)));
                }
                float along = Camel.First(body, Point(start), Point(finish), Power.Round);
                if (along <= 1)
                {
                    double hit = start + (finish - start) * along;
                    if (hit < Until && (!Ended || hit < At))
                        return hit;
                }
            }
            return null;
        }
    }
}
