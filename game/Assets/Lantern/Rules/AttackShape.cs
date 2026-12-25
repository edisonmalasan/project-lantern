using System;

namespace Lantern.Rules
{
    /// <summary>
    /// What an attack looks like: a shape and its numbers, named in the Mob's line of the table. Distances are in
    /// Blocks, speeds in Blocks a second. How long it warns and rests stays with Mob and MobAttack.
    /// </summary>
    public abstract class AttackShape
    {
        /// <summary>How far it goes: how high a burst, how far shots fly or a rush runs.</summary>
        public readonly float Far;
        /// <summary>0 for what does not move.</summary>
        public readonly float Speed;
        /// <summary>
        /// How long the danger of MobAttack lasts. 0: nothing more is the Mob's once it is done. Infinite: until the Host
        /// says that it is over.
        /// </summary>
        public readonly float LastsFor;

        private protected AttackShape(float far, float speed, float lasts)
        {
            Far = Above0(far, nameof(far));
            Speed = speed;
            LastsFor = lasts;
        }

        // A number that no Mob could use is a slip in the table: it says so there and not in play.
        private protected static float Above0(float value, string name) =>
            value > 0 ? value : throw new ArgumentOutOfRangeException(name, value, "Must be more than 0.");
    }

    /// <summary>Up out of the ground all at once, so many columns wide and so high: Burst.</summary>
    public sealed class BurstShape : AttackShape
    {
        public readonly int Wide;
        /// <summary>It comes up through nothing that somebody built, and neither does its burst go there.</summary>
        public readonly bool SparesBuilt;

        public BurstShape(int wide, float high, float lasts, bool sparesBuilt = false) : base(high, 0, Above0(lasts, nameof(lasts)))
        {
            Wide = (int)Above0(wide, nameof(wide));
            SparesBuilt = sparesBuilt;
        }
    }

    /// <summary>Shots fanned out, flying straight: MothFan.</summary>
    public sealed class FanShape : AttackShape
    {
        public readonly int Shots;
        /// <summary>How wide the fan opens, and how large each shot is.</summary>
        public readonly float Degrees, Across;

        public FanShape(int shots, float degrees, float speed, float far, float across)
            : base(far, Above0(speed, nameof(speed)), 0)
        {
            Shots = (int)Above0(shots, nameof(shots));
            Degrees = degrees >= 0 ? degrees : throw new ArgumentOutOfRangeException(nameof(degrees));
            Across = Above0(across, nameof(across));
        }
    }

    /// <summary>A run along the ground that cannot stop: Rush.</summary>
    public sealed class RushShape : AttackShape
    {
        /// <summary>
        /// Only what it holds out before it hurts, so far ahead of its body and so high, its middle at half the height
        /// of the body: a lance. 0 if the body itself hurts.
        /// </summary>
        public readonly float Ahead, High;

        public RushShape(float far, float speed) : base(far, Above0(speed, nameof(speed)), float.PositiveInfinity) { }

        public RushShape(float far, float speed, float ahead, float high) : this(far, speed)
        {
            Ahead = Above0(ahead, nameof(ahead));
            High = Above0(high, nameof(high));
        }
    }

    /// <summary>An arm that unwinds straight out from the body, stopped by Blocks.</summary>
    public sealed class ArmShape : AttackShape
    {
        public readonly float High;

        public ArmShape(float far, float high, float lasts) : base(far, far / Above0(lasts, nameof(lasts)), lasts) =>
            High = Above0(high, nameof(high));
    }

    /// <summary>A swing to one side: Swing.</summary>
    public sealed class SwingShape : AttackShape
    {
        public SwingShape(float far, float lasts) : base(far, 0, Above0(lasts, nameof(lasts))) { }
    }

    /// <summary>Down along a curve through somebody, and up again on the other side: Swoop.</summary>
    public sealed class SwoopShape : AttackShape
    {
        public readonly float Wide;

        /// <summary>far: to each side.</summary>
        public SwoopShape(float far, float speed, float wide) : base(far, Above0(speed, nameof(speed)), float.PositiveInfinity) =>
            Wide = Above0(wide, nameof(wide));
    }

    /// <summary>Two things thrown one after the other: RollingBalls says when, and SnowBall how each flies.</summary>
    public sealed class ThrowShape : AttackShape
    {
        /// <summary>Its danger lasts from the first throw to the second.</summary>
        public ThrowShape(float far, float speed, float between) : base(far, Above0(speed, nameof(speed)), Above0(between, nameof(between))) { }
    }

    /// <summary>Straight down on whoever is under it: Plunge. It hurts until it is down.</summary>
    public sealed class FallShape : AttackShape
    {
        /// <summary>So far to each side of it somebody still sets it off. Far is how far down.</summary>
        public readonly float Aside;

        public FallShape(float aside, float down, float speed) : base(down, Above0(speed, nameof(speed)), float.PositiveInfinity) =>
            Aside = Above0(aside, nameof(aside));
    }

    /// <summary>A leap at somebody, up and down again: Leap. It hurts on the way down, until it has landed.</summary>
    public sealed class LeapShape : AttackShape
    {
        /// <summary>How high it rises over its start, and how long a leap on level ground takes.</summary>
        public readonly float High, Takes;

        public LeapShape(float far, float high, float takes) : base(far, far / Above0(takes, nameof(takes)), float.PositiveInfinity)
        {
            High = Above0(high, nameof(high));
            Takes = takes;
        }
    }
}
