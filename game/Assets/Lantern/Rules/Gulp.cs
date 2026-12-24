using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>What a Gulp has swallowed. The numbers are sent: never change one. Every land's Gulps use it.</summary>
    public enum Swallowed : byte
    {
        Nothing = 0,
        FlowerBed = 1,
        GardenGate = 2,
        StoneWall = 3,
        Beehive = 4,
        LampPost = 5,
        LostThing = 6,
        /// <summary>The Lucky Gulp's.</summary>
        WishingWell = 7
    }

    /// <summary>What is true for a Gulp with this in it: docs/sandbox/meadow-mobs.md, "It is what it ate".</summary>
    public sealed class GulpInside
    {
        public readonly Swallowed What;
        /// <summary>How many of 100 have it.</summary>
        public readonly int Share;
        public readonly int Health;
        public readonly LeapShape Leap;
        /// <summary>How far its landing pushes whom it hurts, in Blocks.</summary>
        public readonly float Pushes;
        /// <summary>What lies there when it is beaten. Nothing for a lost thing: MobDrops rolls that as a pot.</summary>
        public readonly Stack Gives;

        /// <summary>A Gulp's number of health if nothing changes it is Mob's.</summary>
        private GulpInside(Swallowed what, int share, Stack gives, int health = 0, LeapShape leap = null, float pushes = 0)
        {
            What = what;
            Share = share;
            Gives = gives;
            Health = health;
            Leap = leap;
            Pushes = pushes;
        }

        public static readonly IReadOnlyList<GulpInside> All = new GulpInside[0];

        public static GulpInside Of(Swallowed what) => new GulpInside(what, 0, default);

        /// <summary>What a Gulp of the Meadow has in it when it comes. The Host's.</summary>
        public static Swallowed Draw(Rolls rolls) => Swallowed.Nothing;
    }

    /// <summary>What is the Gulp's own. How it gets about is Hopping, how it attacks Leap, when Temper.</summary>
    public static class Gulp
    {
        /// <summary>How far a hit pushes it, in Blocks.</summary>
        public const int PushedOnGround = 1, PushedInTheAir = 3;

        /// <summary>How far the lamp post in it shines.</summary>
        public const int LampReach = 4;
    }

    /// <summary>
    /// The gate in a Gulp, the Host's: it guards one side, always turned to whom it is cross with, and takes its time to
    /// turn.
    /// </summary>
    public sealed class GardenGate
    {
        /// <summary>For half a round.</summary>
        public const double TurnsIn = 0.8;

        public bool GuardsRight => false;

        public GardenGate(bool guardsRight)
        {
        }

        /// <summary>nearest: where the nearest player it is cross with is; null while it is calm.</summary>
        public void Passes(double seconds, Body gulp, Body? nearest) { }

        /// <summary>Whether a hit from there does nothing. From above and from below it always counts.</summary>
        public bool Stops(Body gulp, Body from) => false;
    }
}
