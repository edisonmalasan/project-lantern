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

        public readonly double SlowedUntil;

        // The point outlives its player. Keep it past the end for attacks already warned.
        internal readonly (double From, double Until, double Again, float X, float Y) Decoy;
        public double MisledUntil => Decoy.Until;
        public bool IsMisled(double now) => now >= Decoy.From && now < MisledUntil;

        internal Lasting(double burnsUntil, int burnsBy, double stuckUntil = 0, double slowedUntil = 0,
            (double From, double Until, double Again, float X, float Y) decoy = default)
        {
            BurnsUntil = burnsUntil;
            BurnsBy = burnsBy;
            StuckUntil = stuckUntil;
            SlowedUntil = slowedUntil;
            Decoy = decoy;
        }

        internal Lasting Burning(double until, int by) => new Lasting(until, by, StuckUntil, SlowedUntil, Decoy);

        internal Lasting Stuck(double until) => new Lasting(BurnsUntil, BurnsBy, until, SlowedUntil, Decoy);

        public Lasting Slowed(double until) => new Lasting(BurnsUntil, BurnsBy, StuckUntil, Math.Max(until, SlowedUntil), Decoy);

        internal Lasting Misled(Body point, double now, double seconds, double wait) =>
            new Lasting(BurnsUntil, BurnsBy, StuckUntil, SlowedUntil, (now, now + seconds, now + wait, point.X, point.Y));

        public bool IsSlowed(double now) => now < SlowedUntil;

        /// <summary>Only voluntary travel. Never scale the clock of an attack or a forced move.</summary>
        public float TravelFactor(double now, bool held = false) =>
            (held ? 0.5f : 1f) * (IsSlowed(now) ? 2f / 3 : 1);

        public bool Burns(double now) => now < BurnsUntil;

        public bool IsStuck(double now) => now < StuckUntil;

        public bool Equals(Lasting other) => BurnsUntil == other.BurnsUntil && BurnsBy == other.BurnsBy && StuckUntil == other.StuckUntil && SlowedUntil == other.SlowedUntil && Decoy == other.Decoy;
        public override bool Equals(object other) => other is Lasting lasting && Equals(lasting);
        public override int GetHashCode() => (BurnsUntil, BurnsBy, StuckUntil, SlowedUntil, Decoy).GetHashCode();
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
