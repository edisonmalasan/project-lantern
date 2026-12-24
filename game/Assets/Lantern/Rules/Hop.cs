using System;

namespace Lantern.Rules
{
    /// <summary>The numbers of a Mob's hop: how many Blocks far and high, and how long in the air and on the ground.</summary>
    public sealed class HopShape
    {
        public readonly int Far;
        public readonly float High;
        /// <summary>In seconds. In the air: a hop on level ground with nothing over it.</summary>
        public readonly float Air, Ground;

        public HopShape(int far, float high, float air, float ground)
        {
            Far = far;
            High = high;
            Air = air;
            Ground = ground;
        }

        /// <summary>From one hop to the next.</summary>
        public float Every => Air + Ground;
    }

    /// <summary>
    /// One hop from place to place. It is worked out from the Blocks and the two places alone, so every PC draws the
    /// same. It goes the way MobWalking found free: up, across and down. For a body no more than 1.5 high.
    /// </summary>
    public sealed class Hop
    {
        public readonly Spot From, To;

        /// <summary>How long it is in the air.</summary>
        public double Seconds => 0;

        /// <summary>How high its feet come over where they were.</summary>
        public double High => 0;

        public Hop(World world, Mob mob, Spot from, Spot to)
        {
            From = from;
            To = to;
        }

        /// <summary>The body, so many seconds after the hop began.</summary>
        public Body At(double since) => default;
    }

    public enum HopStep
    {
        Nothing,
        Landed,
        /// <summary>A Block came in its way. It is where it was last, and falls from there with its next hop.</summary>
        Stopped
    }

    /// <summary>
    /// Where one hopping Mob is, the Host's. When IsReady, ask MobWalking for a way and Start the hop there; say Hops to
    /// the others then, and what Passes gives.
    /// </summary>
    public sealed class Hopping
    {
        /// <summary>Where it stands, or where its hop began.</summary>
        public Spot At { get; private set; }

        /// <summary>The hop it is in; null on the ground.</summary>
        public Hop Now => null;

        public bool IsReady => false;

        public Body Body => default;

        public Hopping(Mob mob, Spot at) => At = at;

        /// <summary>False if it is not ready, or is there already.</summary>
        public bool Start(World world, Spot to) => false;

        /// <summary>isHeld: a thread is tied to it, and it gets about half as fast.</summary>
        public HopStep Passes(World world, double seconds, bool isHeld = false) => HopStep.Nothing;

        /// <summary>It is here now, as after a leap or a pull: on the ground, and rests as after a hop.</summary>
        public void Put(Spot at) { }

        /// <summary>A hit pushes it so many Blocks, as far as there is room. It ends its hop.</summary>
        public void Push(World world, bool right, int blocks) { }
    }
}
