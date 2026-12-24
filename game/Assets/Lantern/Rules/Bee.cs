using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum BeeStep
    {
        Nothing,
        /// <summary>Now it flies: where to is fixed.</summary>
        Leaves,
        /// <summary>It is no more: at a Block, at the end of its way, back before a flame, or it has stung.</summary>
        Over
    }

    /// <summary>One bee out of a Gulp, after whoever hit it. The Host's, and it outlives the Gulp.</summary>
    public sealed class Bee
    {
        /// <summary>So many for each hit, one after the other.</summary>
        public const int EachHit = 3;

        /// <summary>How long the first one warns, and how long after it the next leaves.</summary>
        public const double Warning = 0.6, Apart = 0.2;

        public const int Hurt = 10;

        /// <summary>A lit flame this near sends it back.</summary>
        public const float FlamesKeepOff = 2;

        public static readonly FanShape Flight = new FanShape(shots: 1, degrees: 0, speed: 8, far: 8, across: 0.4f);

        public readonly int Player;

        public bool IsFlying => false;
        public bool IsOver => false;
        public float X => 0;
        public float Y => 0;
        /// <summary>Where it flies to, once it does.</summary>
        public float ToX => 0;
        public float ToY => 0;

        /// <summary>The number-th of its hit, from 0. It waits there until it leaves.</summary>
        public Bee(int player, float x, float y, int number) => Player = player;

        /// <summary>player: whom it is after, or null when they have fallen or gone. flames: all that burn near.</summary>
        public BeeStep Passes(World world, double seconds, Body? player, IEnumerable<(float X, float Y)> flames) => BeeStep.Nothing;

        /// <summary>True when it stings this player now. Then it is over.</summary>
        public bool Stings(int player, Body body) => false;
    }
}
