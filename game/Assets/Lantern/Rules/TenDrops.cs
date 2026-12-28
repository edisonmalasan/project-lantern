using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>How the drops of one throw are shared out: docs/sandbox/uncle-weapons.md, section 2.</summary>
    public static class TenDrops
    {
        public const int Count = 10;
        public const int Extra = 5;
        public const double Every = 0.3;

        // A short list leaves the remaining plain drops without targets.
        internal static int Many(Blow blow) => Math.Max(Count, blow.Aims.Count);
        /// <summary>No more of one throw for the same target.</summary>
        public const int MostOnOne = 6;
        // A Mob has one allowance shared by every hit box. A boss and a Boss Part have one each.
        internal static HitTarget CountAs(HitTarget target) => target.On == HitOn.Mob ? HitTarget.Mob(target.Number) : target;

        /// <summary>They leave in a fan so wide round the aim.</summary>
        public const double FanDegrees = 60;

        /// <summary>
        /// Whom each drop is to follow, for the Aims of the Blow: the nearest first, then round again. seen is all that can
        /// be hit, where this PC has it. Only who is within reach, in the half that is aimed at, with a clear way.
        /// </summary>
        public static HitTarget[] Aim(World world, float x, float y, float dirX, float dirY, IEnumerable<(HitTarget Target, Body Body)> seen, int lit = 0)
        {
            if (lit < 0 || lit > Extra)
                throw new ArgumentOutOfRangeException(nameof(lit));
            HitTarget[] near = seen.Select(one => (one.Target, one.Body, Away: WeaponHost.Gap(one.Body, x, y)))
                .Where(one => one.Away <= Weapon.TenDrops.Of(1).Reach
                    && (one.Body.X - x) * dirX + (one.Body.Y - y) * dirY >= 0
                    && CellCast.First(world, x, y, one.Body.X, one.Body.Y, Shot.Radius, false) == null)
                .OrderBy(one => one.Away).GroupBy(one => CountAs(one.Target)).Select(group => group.First().Target).ToArray();
            var aims = new HitTarget[Count + lit];
            for (int drop = 0; drop < aims.Length && drop < near.Length * MostOnOne; drop++)
                aims[drop] = near[drop % near.Length];
            return aims;
        }
    }

    /// <summary>One drop on its way.</summary>
    public sealed class FlyingDrop
    {
        /// <summary>Whom it follows; nobody if it flies straight on.</summary>
        public HitTarget Follows { get; internal set; }
        public float X { get; internal set; }
        public float Y { get; internal set; }
        public bool Gone { get; internal set; }

        // The way it goes now, 1 long, and the one in which it left.
        internal float WayX, WayY, LeftX, LeftY;
        internal double Until;
    }

    /// <summary>
    /// The drops of one throw. Every PC flies them from the same Blow, each after the targets as it sees them. Only what
    /// the thrower's PC says of hits counts.
    /// </summary>
    public sealed class DropThrow
    {
        private const double Step = 0.02;
        // So long they take to turn from their fan to their targets, in seconds.
        private const double Turns = 0.15;

        private readonly Power power;
        private readonly FlyingDrop[] drops;
        private readonly Dictionary<HitTarget, int> landed = new Dictionary<HitTarget, int>();
        private double age;

        public DropThrow(Blow blow)
        {
            Weapon weapon = Weapon.Find(blow.Weapon);
            if (weapon == null || weapon.Style != HandStyle.Scatter)
                throw new ArgumentException($"{blow.Weapon} throws no drops.");
            Blow = blow;
            power = weapon.Of(blow.Strength);
            drops = new FlyingDrop[TenDrops.Many(blow)];
            for (int i = 0; i < drops.Length; i++)
            {
                HitTarget follows = i < blow.Aims.Count ? blow.Aims[i] : default;
                drops[i] = new FlyingDrop { Follows = follows, X = blow.X, Y = blow.Y, Until = follows.IsNobody ? power.Reach / power.Speed : power.Life };
            }
            // Those with a target and those without each fill the whole fan.
            foreach (IGrouping<bool, FlyingDrop> alike in drops.GroupBy(drop => drop.Follows.IsNobody))
                Spread(alike.ToArray());
        }

        public Blow Blow { get; }

        /// <summary>In the order of the pieces.</summary>
        public IReadOnlyList<FlyingDrop> Drops => drops;

        public bool Gone => Array.TrueForAll(drops, drop => drop.Gone);

        /// <summary>
        /// Flies them on until now, network time. seen is all that can be hit, where this PC has it now. Gives the hits, to
        /// tell the Host if the throw is this player's own.
        /// </summary>
        public IReadOnlyList<WeaponHit> FlyTo(World world, double now, IReadOnlyList<(HitTarget Target, Body Body)> seen)
        {
            var hits = new List<WeaponHit>();
            double end = now - Blow.Time;
            while (age < end && !Gone)
            {
                double step = Math.Min(Step, end - age);
                age += step;
                for (int i = 0; i < drops.Length; i++)
                    if (!drops[i].Gone && Fly(world, drops[i], step, seen) is HitTarget hit)
                        hits.Add(new WeaponHit(Blow.Player, Blow.Use, hit, Blow.Time + age, i));
            }
            return hits;
        }

        // Whom it hits in this step.
        private HitTarget? Fly(World world, FlyingDrop drop, double step, IReadOnlyList<(HitTarget Target, Body Body)> seen)
        {
            int own = -1;
            for (int i = 0; i < seen.Count && own < 0 && !drop.Follows.IsNobody; i++)
                if (seen[i].Target.Equals(drop.Follows))
                    own = i;
            if (own >= 0)
                Bend(drop, seen[own].Body);
            else
                // Its target is no more: from now on it is like the others.
                drop.Follows = default;

            // Not a step too far at the end.
            float far = power.Speed * (float)Math.Min(step, drop.Until - (age - step));
            CellHit? wall = Ahead(world, drop, far);
            if (wall != null && own >= 0)
            {
                // The ground at the thrower's feet, in the way of the fan only: whoever got one can be seen from the hand.
                Straight(drop, seen[own].Body);
                wall = Ahead(world, drop, far);
            }
            drop.X = wall?.X ?? drop.X + drop.WayX * far;
            drop.Y = wall?.Y ?? drop.Y + drop.WayY * far;
            drop.Gone = wall != null || age >= drop.Until;
            for (int i = 0; i < seen.Count; i++)
            {
                (HitTarget target, Body body) = seen[i];
                // One that follows somebody goes past the others.
                HitTarget whole = TenDrops.CountAs(target);
                landed.TryGetValue(whole, out int count);
                if (own >= 0 && i != own || count >= TenDrops.MostOnOne || !body.Touches(drop.X, drop.Y, WeaponHost.TargetRadius))
                    continue;
                landed[whole] = count + 1;
                drop.Gone = true;
                return target;
            }
            return null;
        }

        private static CellHit? Ahead(World world, FlyingDrop drop, float far) =>
            CellCast.First(world, drop.X, drop.Y, drop.X + drop.WayX * far, drop.Y + drop.WayY * far, Shot.Radius, false);

        // As if it had left the hand in this way.
        private static void Straight(FlyingDrop drop, Body to)
        {
            (float x, float y) = ShotPath.Way(to.X - drop.X, to.Y - drop.Y);
            if (x != 0 || y != 0)
                (drop.WayX, drop.WayY, drop.LeftX, drop.LeftY) = (x, y, x, y);
        }

        private void Bend(FlyingDrop drop, Body to)
        {
            (float x, float y) = ShotPath.Way(to.X - drop.X, to.Y - drop.Y);
            float turned = (float)Math.Min(1, age / Turns);
            (float wayX, float wayY) = ShotPath.Way(drop.LeftX * (1 - turned) + x * turned, drop.LeftY * (1 - turned) + y * turned);
            // Right on its middle, or just opposite: it goes on as it was.
            if (wayX != 0 || wayY != 0)
                (drop.WayX, drop.WayY) = (wayX, wayY);
        }

        private void Spread(FlyingDrop[] alike)
        {
            double aim = Math.Atan2(Blow.DirY, Blow.DirX);
            for (int i = 0; i < alike.Length; i++)
            {
                double aside = alike.Length == 1 ? 0 : (double)i / (alike.Length - 1) - 0.5, angle = aim + aside * TenDrops.FanDegrees * Math.PI / 180;
                alike[i].WayX = alike[i].LeftX = (float)Math.Cos(angle);
                alike[i].WayY = alike[i].LeftY = (float)Math.Sin(angle);
            }
        }
    }
}
