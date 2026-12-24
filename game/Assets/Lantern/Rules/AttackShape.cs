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
            Far = far;
            Speed = speed;
            LastsFor = lasts;
        }
    }

    /// <summary>Up out of the ground all at once, so many columns wide and so high: Burst.</summary>
    public sealed class BurstShape : AttackShape
    {
        public readonly int Wide;

        public BurstShape(int wide, float high, float lasts) : base(high, 0, lasts) => Wide = wide;
    }

    /// <summary>Shots fanned out, flying straight: MothFan.</summary>
    public sealed class FanShape : AttackShape
    {
        public readonly int Shots;
        /// <summary>How wide the fan opens, and how large each shot is.</summary>
        public readonly float Degrees, Across;

        public FanShape(int shots, float degrees, float speed, float far, float across) : base(far, speed, 0)
        {
            Shots = shots;
            Degrees = degrees;
            Across = across;
        }
    }

    /// <summary>A run along the ground that cannot stop: Rush.</summary>
    public sealed class RushShape : AttackShape
    {
        public RushShape(float far, float speed) : base(far, speed, float.PositiveInfinity) { }
    }

    /// <summary>A leap at somebody, up and down again: Leap. It hurts on the way down, until it has landed.</summary>
    public sealed class LeapShape : AttackShape
    {
        /// <summary>How high it rises over its start, and how long a leap on level ground takes.</summary>
        public readonly float High, Takes;

        public LeapShape(float far, float high, float takes) : base(far, far / takes, float.PositiveInfinity)
        {
            High = high;
            Takes = takes;
        }
    }
}
