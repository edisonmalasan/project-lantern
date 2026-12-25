using System;

namespace Lantern.Rules
{
    /// <summary>
    /// The lasting effects that something has, for its picture: docs/sandbox/weapons-and-rarity.md. Each says until when, by
    /// the Host's clock, so nobody is told that one is over. Only Burning exists here so far; what it does is Fires' matter.
    /// </summary>
    public readonly struct Lasting : IEquatable<Lasting>
    {
        public readonly double BurnsUntil;
        /// <summary>Whose fire it is: the flames have their colour.</summary>
        public readonly int BurnsBy;

        internal Lasting(double burnsUntil, int burnsBy)
        {
            BurnsUntil = burnsUntil;
            BurnsBy = burnsBy;
        }

        public bool Burns(double now) => now < BurnsUntil;

        public bool Equals(Lasting other) => BurnsUntil == other.BurnsUntil && BurnsBy == other.BurnsBy;
        public override bool Equals(object other) => other is Lasting lasting && Equals(lasting);
        public override int GetHashCode() => (BurnsUntil, BurnsBy).GetHashCode();
    }

    /// <summary>A boss, or a body of one, that burns. A Mob's is in MobState.Lasting.</summary>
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
