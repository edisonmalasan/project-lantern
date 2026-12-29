using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>Keep one while this weapon is in hand. The idle spit is only a picture, never a use.</summary>
    public sealed class CamelSpit
    {
        public const int Every = 3;
        public const double Slows = 2, Misleads = 2, Wait = 8, Idle = 20, Life = 0.6;
        private double next;

        public CamelSpit(double equipped) => Used(equipped);

        public void Used(double now) => next = now + Idle;

        public SeenPlayer? IdleAt(double now, int owner, Body hand, IEnumerable<SeenPlayer> players)
        {
            if (now < next)
                return null;
            SeenPlayer? best = null;
            double nearest = double.PositiveInfinity;
            foreach (SeenPlayer player in players)
            {
                if (player.Id == owner || player.HasFallen)
                    continue;
                double x = player.Body.X - hand.X, y = player.Body.Y - hand.Y;
                double distance = x * x + y * y;
                if (distance < nearest || distance == nearest && player.Id < best.Value.Id)
                {
                    best = player;
                    nearest = distance;
                }
            }
            if (best.HasValue)
                next = double.PositiveInfinity;
            return best;
        }

        /// <summary>When the spark reaches a live end, it starts there along the thread. No second use or charge.</summary>
        public static Blow AtEnd(Blow blow, float x, float y)
        {
            double dx = x - blow.X, dy = y - blow.Y;
            double at = blow.Time + Math.Sqrt(dx * dx + dy * dy) / ThreadSpark.Speed;
            var way = dx == 0 && dy == 0 ? Direction(blow) : ShotPath.Way(x - blow.X, y - blow.Y);
            return new Blow(blow.Player, blow.Use, blow.Held, blow.Weapon, x, y, way.X, way.Y, at, isBig: blow.IsBig);
        }

        private static (float X, float Y) Direction(Blow blow) =>
            blow.DirX == 0 && blow.DirY == 0 ? (blow.FacesLeft ? -1f : 1f, 0f) : ShotPath.Way(blow.DirX, blow.DirY);

        /// <summary>Use the centre, including on the edge. Cover is tested separately for each target.</summary>
        public static bool InCone(World world, WorldObjects objects, Blow blow, Body body)
        {
            var aim = Direction(blow);
            double dx = body.X - blow.X, dy = body.Y - blow.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);
            return distance <= Weapon.CamelSpit.Big.Power.Reach
                && dx * aim.X + dy * aim.Y >= distance * Math.Cos(Math.PI / 6) - 1e-6
                && CellCast.First(world, blow.X, blow.Y, body.X, body.Y, 0, false, objects: objects) == null;
        }

        /// <summary>Look down on the near side of cover and grow the ice only across unbroken support.</summary>
        internal static IceStrip? Frost(World world, WorldObjects objects, Blow blow)
        {
            var aim = Direction(blow);
            float reach = Weapon.CamelSpit.Big.Power.Reach;
            float x = blow.X + aim.X * reach, y = blow.Y + aim.Y * reach;
            if (CellCast.First(world, blow.X, blow.Y, x, y, 0, false, objects: objects) is CellHit hit)
            {
                x = hit.X - aim.X * CellCast.Hair;
                y = hit.Y - aim.Y * CellCast.Hair;
            }
            int middle = (int)Math.Floor(x);
            for (int row = (int)Math.Floor(y); row >= y - 3; row--)
            {
                bool Free(int col) => world[new Spot(col, row)].Kind == BlockKind.None
                    && !objects.IsShutDoor(new Spot(col, row));
                bool Fits(int col) => Free(col) && world[new Spot(col, row - 1)].CarriesFeet;
                if (!Free(middle))
                    break;
                if (!Fits(middle))
                    continue;
                float left = x - 1.5f, right = x + 1.5f;
                for (int col = middle - 1; col + 1 > left; col--)
                    if (!Fits(col))
                        left = col + 1;
                for (int col = middle + 1; col < right; col++)
                    if (!Fits(col))
                        right = col;
                return new IceStrip(row, left, right, blow.Time, maker: blow.Player, duration: 4);
            }
            return null;
        }

        /// <summary>First swept contact up to network time now. A solid cell or shut door wins a tie.</summary>
        public static WeaponHit? First(World world, WorldObjects objects, Blow blow,
            IReadOnlyList<(HitTarget Target, Body Body)> targets, double now)
        {
            var shot = new Shot(blow);
            double end = Math.Min(Life, now - blow.Time);
            while (!shot.Gone && shot.Age < end)
            {
                var from = (shot.X, shot.Y);
                double start = shot.Age;
                shot.FlyTo(world, Math.Min(start + Shot.Piece, end), objects: objects);
                float best = float.PositiveInfinity;
                HitTarget target = default;
                foreach (var one in targets)
                {
                    float at = Camel.First(one.Body, from, (shot.X, shot.Y), shot.Power.Round);
                    if (at > 1 || at >= 1 && shot.Stuck.HasValue)
                        continue;
                    if (at < best || at == best && one.Target.Number < target.Number)
                        (best, target) = (at, one.Target);
                }
                if (!target.IsNobody)
                {
                    double age = start + best * (shot.Age - start);
                    if (age < Life)
                        return new WeaponHit(blow.Player, blow.Use, target, blow.Time + age);
                }
            }
            return null;
        }
    }
}
