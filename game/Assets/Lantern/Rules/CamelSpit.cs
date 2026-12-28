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
                shot.FlyTo(world, Math.Min(start + Shot.Piece, end), objects);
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
