using System;

namespace Lantern.Rules
{
    /// <summary>What hurts a player. The numbers are sent: never change one.</summary>
    public enum HurtOf : byte
    {
        /// <summary>A Mob's strike. Which is MobState.Since of it, and Part 1 is its heavy hit.</summary>
        Mob = 1,
        /// <summary>A boss's attack. Which is BossAttack.Number, and Part the wave or ring of it.</summary>
        Boss = 2,
        /// <summary>A bee that was sent out.</summary>
        Bee = 3,
        /// <summary>The Host says so by itself, such as when the time in a Snare is up.</summary>
        Host = 4
    }

    /// <summary>
    /// By what a player was hurt: a kind, a number and which of its attacks. So a new Mob or boss changes nothing here.
    /// Each hurts a player once.
    /// </summary>
    public readonly struct HurtBy
    {
        public readonly HurtOf Of;
        public readonly int Number;
        public readonly double Which;
        public readonly byte Part;

        internal HurtBy(HurtOf of, int number, double which, byte part)
        {
            Of = of;
            Number = number;
            Which = which;
            Part = part;
        }

        /// <summary>mob is the Host's number of it, it is how this PC saw it strike.</summary>
        public static HurtBy Mob(int mob, MobState it, bool isHeavy = false) => new HurtBy(HurtOf.Mob, mob, it.Since, (byte)(isHeavy ? 1 : 0));
        public static HurtBy Boss(int boss, int attack, byte part = 0) => new HurtBy(HurtOf.Boss, boss, attack, part);
        public static HurtBy Bee(int bee) => new HurtBy(HurtOf.Bee, bee, 0, 0);
        /// <summary>Only the Host says so. From a Guest it counts for nothing.</summary>
        public static HurtBy Host => new HurtBy(HurtOf.Host, 0, 0, 0);

        /// <summary>The attack as a whole.</summary>
        internal HurtBy Whole => new HurtBy(Of, Number, Which, 0);
    }

    /// <summary>How a player is, as everybody hears it.</summary>
    public readonly struct LifeNow
    {
        public readonly LifeState State;
        public readonly int Health, Most, Light;
        /// <summary>When they fell, got up or woke, on the Host's clock; 0 if they never did.</summary>
        public readonly double Since;
        /// <summary>When the heal under way will be done.</summary>
        public readonly double? HealsAt;

        public LifeNow(LifeState state, int health, int most, int light, double since, double? healsAt)
        {
            if (state < LifeState.Stands || state > LifeState.Waits)
                throw new ArgumentOutOfRangeException(nameof(state), state, "Nobody is like that.");
            if (most <= 0 || most > ushort.MaxValue || health < 0 || health > most || light < 0 || light > Vitals.MostLight)
                throw new ArgumentOutOfRangeException(nameof(health), "Nobody has so much health or Light.");
            State = state;
            Health = health;
            Most = most;
            Light = light;
            Since = since;
            HealsAt = healsAt;
        }

        internal LifeNow(Vitals life) : this(life.State, life.Health, life.Most, life.Light, life.Since, life.HealsAt)
        {
        }
    }
}
