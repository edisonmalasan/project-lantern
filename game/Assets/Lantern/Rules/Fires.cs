using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>How something burns: so much damage in all, over so many seconds.</summary>
    public readonly struct Burn
    {
        /// <summary>It hurts so often, in seconds, the first time after one of these.</summary>
        public const double Every = 0.5;
        private const double Same = 1e-6;

        public readonly int Damage;
        public readonly double Lasts;

        public Burn(int damage, double lasts)
        {
            if (damage <= 0 || !(lasts >= Every))
                throw new ArgumentException("That is no fire.");
            Damage = damage;
            Lasts = lasts;
        }

        /// <summary>Pocket Candle's, of its Big Spark and of its leaping flame alike.</summary>
        public static readonly Burn Candle = new Burn(6, 4);

        /// <summary>Damage a second.</summary>
        public double Strength => Damage / Lasts;

        /// <summary>A boss burns as strongly for half the time.</summary>
        public Burn OnABoss => new Burn(Math.Max(1, Damage / 2), Lasts / 2);

        /// <summary>So burns whoever is Stuck when they are lit.</summary>
        public Burn OnTheStuck => new Burn(Damage * 2, Lasts);

        /// <summary>What it has done in all, so long after it was lit: whole points, rounded down, and in the end all of it.</summary>
        public int DoneAfter(double seconds)
        {
            int all = (int)Math.Round(Lasts / Every), steps = (int)Math.Floor(Math.Min(Lasts, Math.Max(0, seconds)) / Every + Same);
            return Damage * Math.Min(all, steps) / all;
        }
    }

    /// <summary>
    /// Only on the Host: what burns, and what that does (docs/sandbox/weapons-and-rarity.md, "Burning, exactly"). Each thing
    /// has one fire at most. That it is no hit is the caller's matter.
    /// </summary>
    public sealed class Fires
    {
        private const double Same = 1e-6;

        private sealed class Fire
        {
            public HitTarget Target;
            public int Owner, Done;
            public bool OwnerHasLeft;
            public Burn Burn;
            public double LitAt;
            public double Until => LitAt + Burn.Lasts;
        }

        // By HitTarget.Enemy.
        private readonly SortedDictionary<int, Fire> all = new SortedDictionary<int, Fire>();

        /// <summary>
        /// This player sets it on fire. As strong as the one it has or stronger, it begins anew, and what was left of the old
        /// one is gone. A weaker one does nothing: false.
        /// </summary>
        public bool Light(HitTarget target, int owner, Burn burn, double now)
        {
            if (all.TryGetValue(target.Enemy, out Fire old) && now < old.Until && burn.Strength < old.Burn.Strength - Same)
                return false;
            all[target.Enemy] = new Fire { Target = target, Owner = owner, Burn = burn, LitAt = now };
            return true;
        }

        /// <summary>
        /// What is due by now, and by whose fire; nobody's if they have left. A fire that has done all of it is out.
        /// </summary>
        public IReadOnlyList<(HitTarget Target, int? Owner, int Damage)> Step(double now)
        {
            var due = new List<(HitTarget, int?, int)>();
            foreach (KeyValuePair<int, Fire> one in all.ToArray())
            {
                Fire fire = one.Value;
                int done = fire.Burn.DoneAfter(now - fire.LitAt);
                if (done > fire.Done)
                    due.Add((fire.Target, fire.OwnerHasLeft ? (int?)null : fire.Owner, done - fire.Done));
                fire.Done = done;
                if (now >= fire.Until - Same)
                    all.Remove(one.Key);
            }
            return due;
        }

        /// <summary>It burns no longer: it is gone, or something put it out.</summary>
        public void Out(HitTarget target) => all.Remove(target.Enemy);

        /// <summary>Their fires burn on, but whoever gets their number has nothing to do with them.</summary>
        public void Forget(int player)
        {
            foreach (Fire fire in all.Values)
                fire.OwnerHasLeft |= fire.Owner == player;
        }

        /// <summary>The bosses that burn, for everybody to see.</summary>
        public BossFire[] OnBosses() => all.Values.Where(fire => fire.Target.IsBoss)
            .Select(fire => new BossFire(fire.Target, new Lasting(fire.Until, fire.Owner))).ToArray();
    }
}
