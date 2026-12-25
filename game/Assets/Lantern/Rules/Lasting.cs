using System;

namespace Lantern.Rules
{
    /// <summary>
    /// The lasting effects that something has, for its picture: docs/sandbox/weapons-and-rarity.md. Each says until when, by
    /// the Host's clock, so nobody is told that one is over. What Burning does is Fires' matter.
    /// </summary>
    public readonly struct Lasting : IEquatable<Lasting>
    {
        public readonly double BurnsUntil;
        /// <summary>Whose fire it is: the flames have their colour.</summary>
        public readonly int BurnsBy;
        /// <summary>Until then it does not go, hop or fly on, but it can attack.</summary>
        public readonly double StuckUntil;

        internal Lasting(double burnsUntil, int burnsBy, double stuckUntil = 0)
        {
            BurnsUntil = burnsUntil;
            BurnsBy = burnsBy;
            StuckUntil = stuckUntil;
        }

        internal Lasting Burning(double until, int by) => new Lasting(until, by, StuckUntil);

        internal Lasting Stuck(double until) => new Lasting(BurnsUntil, BurnsBy, until);

        public bool Burns(double now) => now < BurnsUntil;

        public bool IsStuck(double now) => now < StuckUntil;

        public bool Equals(Lasting other) => BurnsUntil == other.BurnsUntil && BurnsBy == other.BurnsBy && StuckUntil == other.StuckUntil;
        public override bool Equals(object other) => other is Lasting lasting && Equals(lasting);
        public override int GetHashCode() => (BurnsUntil, BurnsBy, StuckUntil).GetHashCode();
    }

    /// <summary>A boss, or a body of one, that burns. A Mob's is in MobState.Lasting. Whether it is Stuck is not said here: WorldHost.BossSticks.</summary>
    public readonly struct BossFire
    {
        public readonly HitTarget Target;
        public readonly Lasting Lasting;

        internal BossFire(HitTarget target, Lasting lasting)
        {
            Target = target;
            Lasting = lasting;
        }
    }
}
