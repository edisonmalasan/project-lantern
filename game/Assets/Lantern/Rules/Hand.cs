using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum HandEventKind : byte
    {
        /// <summary>A use begins.</summary>
        Started,
        /// <summary>It strikes, or the shot leaves.</summary>
        Blow,
        /// <summary>It can hurt no longer.</summary>
        Over,
        /// <summary>The rest has ended.</summary>
        Ready,
        /// <summary>A dash or a knockback broke off the start: there is no blow.</summary>
        BrokenOff
    }

    public readonly struct HandEvent
    {
        public readonly HandEventKind Kind;
        /// <summary>When it was due, which may be a little before now.</summary>
        public readonly double At;
        public readonly int Use, Strength;

        public HandEvent(HandEventKind kind, double at, int use, int strength)
        {
            Kind = kind;
            At = at;
            Use = use;
            Strength = strength;
        }

        public override string ToString() => $"{Kind} {Use}/{Strength} at {At}";
    }

    /// <summary>The hand of a weapon: button, beat and rest.</summary>
    public sealed class Hand
    {
        /// <summary>A press this long before the end of the rest is remembered.</summary>
        public const double Remember = 0;
        /// <summary>The rest after a start that was broken off.</summary>
        public const double BrokenRest = 0;
        /// <summary>A press this long before to this long after the end of the rest is on the beat.</summary>
        public const double BeatEarly = 0, BeatLate = 0;

        public Hand(Weapon weapon, Func<int> nextUse = null)
        {
        }

        public IReadOnlyList<HandEvent> Press(double at) => throw new NotImplementedException();
        public IReadOnlyList<HandEvent> Release(double at) => throw new NotImplementedException();
        public IReadOnlyList<HandEvent> Dash(double at) => throw new NotImplementedException();
        public IReadOnlyList<HandEvent> Break(double at) => throw new NotImplementedException();
        public IReadOnlyList<HandEvent> Advance(double now) => throw new NotImplementedException();
    }
}
