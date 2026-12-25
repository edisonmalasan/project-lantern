using System;

namespace Lantern.Rules
{
    /// <summary>The same mouth, buttons, rope and hoof marks on the Host and every player's PC.</summary>
    public static class Camel
    {
        public const float Range = 5, Flight = 14, Pull = 5, Stop = 0.5f;
        public const double TightFor = 1.2, KickAfter = 0.6, BlindFor = 3;
        public const byte Buttons = 1, Rope = 2;

        /// <summary>From the loop on, and the whole of the kick: nothing pushes it then.</summary>
        public static bool IsAttack(MobAct act) => act == MobAct.Noose || act == MobAct.Tight || act == MobAct.Kicks;

        public static Body Head(MobState it) => new Body(it.X + (it.FacesRight ? 1 : -1) * (it.Line.Width / 2 - 0.4f),
            it.Y - it.Line.Height / 2 + 1.5f, 0.8f, 0.8f);

        public static (float X, float Y) Mouth(MobState it) =>
            (it.X + (it.FacesRight ? 1 : -1) * it.Line.Width / 2, Head(it).Y);

        internal static Body Stripe(MobState it) => new Body(it.X, it.Y, 0.5f, it.Line.Height);

        public static HitTarget? Touches(int id, MobState it, Body blow, Body? friend = null)
        {
            bool Meets(Body part) => blow.Overlaps(part.X - part.Width / 2, part.Y - part.Height / 2,
                part.X + part.Width / 2, part.Y + part.Height / 2);
            if (it.Form != MobForm.Back && Meets(Stripe(it)))
                return HitTarget.Mob(id, Buttons);
            if (it.Act == MobAct.Tight && friend is Body caught
                && First(blow, Mouth(it), (caught.X, caught.Y), 0.15f) <= 1)
                return HitTarget.Mob(id, Rope);
            return Meets(it.Room) ? HitTarget.Mob(id) : (HitTarget?)null;
        }

        // Sweep a circle against a rectangle. Two strips and the four round corners.
        internal static float First(Body box, (float X, float Y) a, (float X, float Y) b, float radius)
        {
            double x = a.X - box.X, y = a.Y - box.Y, dx = b.X - a.X, dy = b.Y - a.Y;
            double w = box.Width / 2, h = box.Height / 2, square = dx * dx + dy * dy;
            double best = double.PositiveInfinity;
            Strip(w + radius, h);
            Strip(w, h + radius);
            if (radius > 0)
            {
                Corner(w, h);
                Corner(w, -h);
                Corner(-w, h);
                Corner(-w, -h);
            }
            return (float)best;

            void Strip(double halfWidth, double halfHeight)
            {
                double start = 0, end = 1;
                if (Clip(x, dx, halfWidth) && Clip(y, dy, halfHeight))
                    best = Math.Min(best, start);

                bool Clip(double from, double change, double half)
                {
                    if (change == 0)
                        return Math.Abs(from) <= half;
                    double one = (-half - from) / change, two = (half - from) / change;
                    start = Math.Max(start, Math.Min(one, two));
                    end = Math.Min(end, Math.Max(one, two));
                    return start <= end;
                }
            }

            void Corner(double cx, double cy)
            {
                double u = x - cx, v = y - cy, dot = u * dx + v * dy;
                double gap = u * u + v * v - radius * radius;
                if (gap <= 0)
                    best = 0;
                else if (dot < 0 && dot * dot >= square * gap)
                {
                    double at = (-dot - Math.Sqrt(dot * dot - square * gap)) / square;
                    if (at <= 1)
                        best = Math.Min(best, at);
                }
            }
        }

        internal static float Blocked(World world, WorldObjects objects, (float X, float Y) a, (float X, float Y) b, float radius)
        {
            float at = CellCast.First(world, a.X, a.Y, b.X, b.Y, radius, platformsStop: false)?.Along ?? float.PositiveInfinity;
            for (int x = (int)Math.Floor(Math.Min(a.X, b.X) - radius); x <= Math.Max(a.X, b.X) + radius; x++)
                for (int y = (int)Math.Floor(Math.Min(a.Y, b.Y) - radius); y <= Math.Max(a.Y, b.Y) + radius; y++)
                    if (objects.IsShutDoor(new Spot(x, y)))
                        at = Math.Min(at, First(new Body(x + 0.5f, y + 0.5f, 1, 1), a, b, radius));
            return at;
        }

        // Sweep the owner's whole body, including the shoulders. Stop just short of contact.
        internal static Body Move(World world, WorldObjects objects, ArrivedChunks ground, Body body, (float X, float Y) mouth,
            double seconds, out bool blocked)
        {
            float dx = mouth.X - body.X, dy = mouth.Y - body.Y, distance = (float)Math.Sqrt(dx * dx + dy * dy);
            blocked = false;
            if (distance <= Stop || seconds <= 0)
                return body;
            float step = Math.Min(distance - Stop, (float)seconds * Pull) / distance;
            float toX = body.X + dx * step, toY = body.Y + dy * step, along = 1;
            for (int x = (int)Math.Floor(Math.Min(body.X, toX) - body.Width / 2); x <= Math.Max(body.X, toX) + body.Width / 2; x++)
                for (int y = (int)Math.Floor(Math.Min(body.Y, toY) - body.Height / 2); y <= Math.Max(body.Y, toY) + body.Height / 2; y++)
                {
                    var spot = new Spot(x, y);
                    if (!world[spot].IsSolid && !objects.IsShutDoor(spot) && ground?.IsUnknown(spot) != true)
                        continue;
                    float high = world[spot].Shape == BlockShape.Half ? 0.5f : 1;
                    var wall = new Body(x + 0.5f, y + high / 2, 1 + body.Width - CellCast.Hair, high + body.Height - CellCast.Hair);
                    along = Math.Min(along, First(wall, (body.X, body.Y), (toX, toY), 0));
                }
            blocked = along < 1;
            return new Body(body.X + dx * step * along, body.Y + dy * step * along, body.Width, body.Height);
        }

        public static Body Kick(MobState it, World world, WorldObjects objects, bool right)
        {
            float foot = it.Y - it.Line.Height / 2;
            int way = right ? 1 : -1;
            float edge = it.X + way * it.Line.Width / 2, reach = it.Form == MobForm.Back ? 1.5f : 2;
            for (int x = right ? (int)Math.Floor(edge) : (int)Math.Ceiling(edge) - 1; ; x += way)
            {
                float far = right ? x - edge : edge - x - 1;
                if (far >= reach)
                    break;
                for (int y = (int)Math.Floor(foot); y < foot + 1.4f; y++)
                    if (world[new Spot(x, y)].IsSolid || objects.IsShutDoor(new Spot(x, y)))
                        reach = Math.Max(0, far);
            }
            return new Body(edge + way * reach / 2, foot + 0.7f, reach, 1.4f);
        }
    }
}
