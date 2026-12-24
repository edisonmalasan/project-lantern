using System;

namespace Lantern.Rules
{
    /// <summary>
    /// One leap through the air, the attack: up, over and down on somebody. It hurts only on the way down and in the
    /// moment of landing. A Block in its way stops it, and it falls there. It goes in steps of its own, so that every PC
    /// with the same Blocks sees the same.
    /// </summary>
    public sealed class Leap
    {
        /// <summary>It leaps at nobody who stands higher over it, nor where the ground is deeper under it.</summary>
        public const float MostAbove = 2, MostBelow = 4;

        public Body Body => default;

        public bool IsOver => false;

        /// <summary>Whether it comes down now, and hurts.</summary>
        public bool IsFalling => false;

        /// <summary>To a place Target gave.</summary>
        public Leap(LeapShape shape, Body from, float toX, float toFeet)
        {
        }

        /// <summary>Whether a Mob here begins its warning because of this player: so near, and with ground to land on.</summary>
        public static bool MayBegin(World world, LeapShape shape, Body mob, Body player) => false;

        /// <summary>
        /// Where it comes down when it leaps now, at the end of its warning: where the player's feet are, or on the
        /// ground under them; no further off than it leaps. Null if there is no ground: then it does not leap.
        /// </summary>
        public static (float X, float Feet)? Target(World world, LeapShape shape, Body mob, Body player) => null;

        public void Passes(World world, double seconds) { }

        /// <summary>True once for each player whom it came down on in the last Passes.</summary>
        public bool TryHit(int player, Body body) => false;
    }
}
