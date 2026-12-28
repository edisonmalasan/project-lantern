using System;

namespace Lantern.Rules
{
    /// <summary>One held turn, a flight, or all ten turns round a fixed point. Times are network times.</summary>
    public sealed class Conker
    {
        public const double Turn = 0.5, Lock = 1;
        public const float Radius = 0.25f, Speed = 14, Range = 8;
        public readonly Blow Blow;
        public readonly bool Flying;
        public readonly Spot? Anchor;
        public double At => Blow.Time;
        public double Until => At + (Flying ? Range / (double)Speed : Anchor.HasValue ? 10 * Turn : Turn);

        internal Conker(Blow blow, bool flying, Spot? anchor = null)
        {
            Blow = blow;
            Flying = flying;
            Anchor = anchor;
        }

        public static Conker Held(Blow blow) => new Conker(blow, false);
        public static Conker Thrown(Blow blow) => new Conker(blow, true);

        /// <summary>For a held turn pass the moving player's centre. The throw stays at the release point.</summary>
        public (float X, float Y) PlaceAt(double time, Body? hand = null)
        {
            (float x, float y) = ShotPath.Way(Blow.DirX, Blow.DirY);
            if (Flying)
            {
                float far = (float)(Speed * (time - At));
                return (Blow.X + x * far, Blow.Y + y * far);
            }
            double angle = Math.Atan2(y, x) - (time - At) * (2 * Math.PI / Turn);
            float reach = Weapon.Conker.Of(1).Reach;
            if (Anchor.HasValue)
                hand = null;
            return ((hand?.X ?? Blow.X) + reach * (float)Math.Cos(angle), (hand?.Y ?? Blow.Y) + reach * (float)Math.Sin(angle));
        }

        // The sagitta of a one-degree chord is under CellCast.Hair. Sweep each chord, even after a long step.
        public double? Meets(World world, WorldObjects objects, Body target, double from, double to, Body? hand = null)
        {
            if (Flying || Anchor.HasValue)
                hand = null;
            float x = hand?.X ?? Blow.X, y = hand?.Y ?? Blow.Y;
            if (!Flying && WeaponHost.Gap(target, x, y) > Weapon.Conker.Of(1).Reach + Radius)
                return null;
            double stops = Flying ? Flight(world, objects).Stops : Until;
            double end = Math.Min(to, stops);
            for (double start = Math.Max(from, At); start <= end && start < stops;)
            {
                double next = Flying ? end : Math.Min(start + Turn / 360, end);
                float fraction = Camel.First(target, PlaceAt(start, hand), PlaceAt(next, hand), Radius);
                if (fraction <= 1)
                {
                    double at = start + fraction * (next - start);
                    var point = PlaceAt(at, hand);
                    if (at < stops && CellCast.First(world, x, y, point.X, point.Y, Flying ? Radius : 0,
                        platformsStop: false, objects: objects) == null)
                        return at;
                }
                if (next == end || next <= start)
                    break;
                start = next;
            }
            return null;
        }

        // Both predictions and the Host sweep the whole string, including the instant it leaves the hand.
        public (double Stops, Conker Wound) Flight(World world, WorldObjects objects)
        {
            var end = PlaceAt(Until);
            CellHit? wall = CellCast.First(world, Blow.X, Blow.Y, end.X, end.Y, Radius, platformsStop: false, objects: objects);
            double stop = At + (wall?.Along ?? 1) * (Until - At);
            Conker best = null;
            double nearest = double.PositiveInfinity;
            // Only the cells swept by the string can hold a pivot. Tall trees offer each row separately.
            int right = (int)Math.Floor(Math.Max(Blow.X, end.X) + Radius);
            int top = (int)Math.Floor(Math.Max(Blow.Y, end.Y) + Radius);
            for (int column = (int)Math.Floor(Math.Min(Blow.X, end.X) - Radius); column <= right; column++)
            for (int row = (int)Math.Floor(Math.Min(Blow.Y, end.Y) - Radius); row <= top; row++)
            {
                WorldObject it = objects[new Spot(column, row)];
                if (it == null || it.Spot.X != column)
                    continue;
                if (it.Kind is ObjectKind.Hook or ObjectKind.LampPost)
                {
                    if (row != it.Spot.Y + it.Height - 1)
                        continue;
                }
                else if (!(it.Kind is ObjectKind.Tree or ObjectKind.Fir or ObjectKind.Palm or ObjectKind.AppleTree))
                    continue;
                float x = it.ThreadX;
                float y = row + 0.5f;
                float along = Camel.First(new Body(x, y, 0, 0), (Blow.X, Blow.Y), end, Radius);
                double at = At + along * (Until - At);
                if (!(at < stop) || best != null && at > best.At)
                    continue;
                double distance = (x - Blow.X) * (x - Blow.X) + (y - Blow.Y) * (y - Blow.Y);
                if (best != null && at == best.At && (distance, x, y).CompareTo((nearest, best.Blow.X, best.Blow.Y)) >= 0)
                    continue;
                if (CellCast.First(world, Blow.X, Blow.Y, x, y, 0, platformsStop: false, objects: objects) != null)
                    continue;
                var nut = PlaceAt(at);
                var way = ShotPath.Way(nut.X - x, nut.Y - y);
                if (way == (0f, 0f))
                    way = ShotPath.Way(Blow.DirX, Blow.DirY);
                var pivot = new Blow(Blow.Player, Blow.Use, Blow.Held, Blow.Weapon, x, y, way.X, way.Y, at, 1);
                best = new Conker(pivot, false, new Spot(it.Spot.X, row));
                nearest = distance;
            }
            return (best?.At ?? stop, best);
        }
    }
}
