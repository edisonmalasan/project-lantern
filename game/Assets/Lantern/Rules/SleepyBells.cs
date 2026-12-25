using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>What one bell is doing, as it is shown. The numbers are sent: never change one.</summary>
    public enum BellMood : byte
    {
        /// <summary>It sleeps under the ceiling, or floats where there is none.</summary>
        Hangs = 0,
        /// <summary>It comes along to where it should hang.</summary>
        Glides = 1,
        /// <summary>It has seen somebody, and lets go in a moment.</summary>
        Wakes = 2,
        Falls = 3,
        /// <summary>It has hit something, and hops back up.</summary>
        Returns = 4
    }

    /// <summary>One of the three, for a picture.</summary>
    public readonly struct SleepyBell
    {
        /// <summary>Its middle.</summary>
        public readonly float X, Y;
        public readonly BellMood Mood;
        /// <summary>By the Host's clock, since when.</summary>
        public readonly double Since;
        /// <summary>There is no ceiling for it: it is unhappy, and does less.</summary>
        public readonly bool Floats;

        public SleepyBell(float x, float y, BellMood mood, double since, bool floats)
        {
            X = x;
            Y = y;
            Mood = mood;
            Since = since;
            Floats = floats;
        }
    }

    /// <summary>
    /// The Sleepy Bells of one player: three that sleep under the ceiling and drop on what walks below
    /// (docs/sandbox/weapons-by-step.md, "Sleepy Bells, exactly"). The Host alone steps them.
    /// </summary>
    public sealed class SleepyBells
    {
        public const int Many = 3;
        /// <summary>From one bell's place to the next, across.</summary>
        public const float Apart = 2f;
        /// <summary>How far over your head a ceiling may be, and how far down a bell sees.</summary>
        public const float Ceiling = 12f, Sees = 12f;
        /// <summary>Without a ceiling it floats so high over your head.</summary>
        public const float FloatsAbove = 3f;
        public const int Damage = 8, FloatingDamage = 5;
        /// <summary>Further than this from its place it glides there, so fast.</summary>
        public const float Follows = 1.5f, GlideSpeed = 12f;
        /// <summary>How far to the side it sees and bends; and how far once somebody has rung it.</summary>
        public const float Bends = 1.5f, BendsRung = 4f;
        public const float FallSpeed = 20f;
        public const double Wakes = 0.40, HangsAgain = 1.4, WakesEvery = 2, RingsEvery = 3;
        /// <summary>Whoever swings by with their body this near rings it.</summary>
        public const float RingNear = 0.6f;
        /// <summary>Half as wide and as high as it is. The game's own guess.</summary>
        public const float Radius = 0.3f;

        internal SleepyBells(int owner) => Owner = owner;

        public int Owner { get; }

        /// <summary>The one over its player, the left and the right one; none before the first step.</summary>
        public IReadOnlyList<SleepyBell> Bells => Array.Empty<SleepyBell>();

        /// <summary>Its player hit this enemy with a baton: whichever bell sees it takes it first.</summary>
        public void Mark(int enemy) { }

        /// <summary>
        /// Somebody who swings on a thread touched one: all that hang drop at once. False if none that hangs is so near, or
        /// they were rung too short a time ago.
        /// </summary>
        public bool Ring(Body swinger, double now) => false;

        /// <summary>
        /// Goes on by dt seconds, to the time now. enemies: all that can be hit, where the Host has them. stands: their
        /// player is no Ghost. What they hit, and with how much.
        /// </summary>
        public IReadOnlyList<(int Enemy, int Damage)> Step(World world, Body owner, bool stands,
            IReadOnlyList<(int Enemy, Body Body)> enemies, double now, double dt) => Array.Empty<(int, int)>();
    }
}
