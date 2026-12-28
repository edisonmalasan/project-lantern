using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>One sweep from the hand. Step the same rays on the player's PC and on the Host.</summary>
    public sealed class LongSting
    {
        private const int Last = 120;
        /// <summary>What its mark adds to a hit of its owner's Helpers.</summary>
        internal const int Percent = 15;
        private static readonly double Duration = Weapon.LongSting.Hit;
        private static readonly float Reach = Weapon.LongSting.Of(1).Reach;
        public Blow Blow { get; }
        public double Until => Blow.Time + Duration;
        private int next;
        private readonly Dictionary<int, (WeaponHit Hit, int Rank)> first = new Dictionary<int, (WeaponHit, int)>();

        private readonly Dictionary<int, (int Ray, float Distance)> tips = new Dictionary<int, (int, float)>();

        /// <summary>
        /// The enemies that the tip has touched, by their numbers, the last one first. A hit with the haft can still reach the
        /// tip on a later ray.
        /// </summary>
        public IEnumerable<int> Tips => tips.OrderByDescending(t => t.Value.Ray).ThenByDescending(t => t.Value.Distance)
            .ThenBy(t => t.Key).Select(t => t.Key);

        public LongSting(Blow blow) => Blow = blow;

        private (float X, float Y) Ray(int ray)
        {
            if (ray < 0 || ray > Last)
                throw new ArgumentOutOfRangeException(nameof(ray));
            double angle = Math.Atan2(Blow.DirY, Blow.DirX) + (60 - ray) * (Blow.DirX < 0 ? -1 : 1) * Math.PI / 180;
            return (Blow.X + Reach * (float)Math.Cos(angle), Blow.Y + Reach * (float)Math.Sin(angle));
        }

        private CellHit? Cover(World world, WorldObjects objects, (float X, float Y) end) =>
            CellCast.First(world, Blow.X, Blow.Y, end.X, end.Y, 0, platformsStop: false, objects: objects);

        /// <summary>Where to draw the end of ray 0 to 120, clipped at the first Block or shut door.</summary>
        public (float X, float Y) EndOf(int ray, World world, WorldObjects objects = null)
        {
            var end = Ray(ray);
            return Cover(world, objects, end) is CellHit hit ? (hit.X, hit.Y) : end;
        }

        /// <summary>Give linked parts the same enemy number. Send the returned contacts through WorldGuest.Hit.</summary>
        public IReadOnlyList<WeaponHit> Step(World world, WorldObjects objects,
            IReadOnlyList<(HitTarget Target, int Enemy, Body Body)> targets, double through)
        {
            var hits = new List<WeaponHit>();
            var along = new List<(float Entry, int Enemy, HitTarget Target)>();
            for (; next <= Last; next++)
            {
                double at = Blow.Time + Duration * next / Last;
                if (at > through + 1e-9)
                    break;
                var end = Ray(next);
                float stop = Cover(world, objects, end)?.Along ?? float.PositiveInfinity;
                along.Clear();
                foreach (var target in targets)
                {
                    float entry = Camel.First(target.Body, (Blow.X, Blow.Y), end, 0);
                    if (entry < stop)
                    {
                        along.Add((entry, target.Enemy, target.Target));
                        // Only the last Block of it stings. The same ray can meet two parts of one body.
                        const float tip = 5f;
                        var five = (Blow.X + (end.X - Blow.X) * tip / Reach, Blow.Y + (end.Y - Blow.Y) * tip / Reach);
                        float distance = tip + Camel.First(target.Body, five, end, 0) * (Reach - tip);
                        if (distance < stop * Reach && (!tips.TryGetValue(target.Enemy, out var before)
                            || next > before.Ray || distance > before.Distance))
                            tips[target.Enemy] = (next, distance);
                    }
                }
                foreach (var one in along.OrderBy(t => t.Entry).ThenBy(t => t.Enemy).ThenBy(t => t.Target.Part))
                {
                    if (first.ContainsKey(one.Enemy))
                        continue;
                    var hit = new WeaponHit(Blow.Player, Blow.Use, one.Target, at);
                    first.Add(one.Enemy, (hit, first.Count));
                    hits.Add(hit);
                }
            }
            return hits;
        }

        internal int Damage(int enemy, WeaponHit hit)
        {
            if (!first.TryGetValue(enemy, out var contact) || !contact.Hit.Target.Equals(hit.Target) || hit.Time + 1e-6 < contact.Hit.Time)
                return 0;
            return contact.Rank switch { 0 => Weapon.LongSting.Of(1).Damage, 1 => 11, 2 => 8, _ => 5 };
        }
    }
}
