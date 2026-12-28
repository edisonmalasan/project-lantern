using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// One of the things that a boss with several of them has in its fight: a body, a bulge, what lies on the ground. What
    /// Kind means is written in the boss's own code.
    /// </summary>
    public readonly struct BossPart : IEquatable<BossPart>
    {
        /// <summary>So many of one boss at most.</summary>
        public const int Most = 16;

        public readonly byte Kind;

        /// <summary>
        /// From 1. Take the next one for each new part, and after 255 begin at 1 again: a hit that comes late must not land
        /// on another part.
        /// </summary>
        public readonly byte Number;

        /// <summary>0 for what has none, or is broken.</summary>
        public readonly int Health;

        /// <summary>Only on the house's calm and spent seat markers, including after a player leaves.</summary>
        public readonly int? Sitter;

        /// <summary>
        /// Where it is while it rests. What hops or rolls is played from its order; say this when it has arrived.
        /// </summary>
        public readonly float X, Y;

        public BossPart(byte kind, byte number, int health, float x, float y, int? sitter = null)
        {
            if (number == 0)
                throw new ArgumentOutOfRangeException(nameof(number), "The parts are counted from 1.");
            if (health < 0)
                throw new ArgumentOutOfRangeException(nameof(health), health, "Less than none.");
            if (!float.IsFinite(x) || !float.IsFinite(y))
                throw new ArgumentException("It is nowhere.", nameof(x));
            Kind = kind;
            Number = number;
            Health = health;
            Sitter = sitter;
            X = x;
            Y = y;
        }

        /// <summary>The same list, if one boss can have it.</summary>
        internal static BossPart[] Checked(IEnumerable<BossPart> parts)
        {
            BossPart[] all = parts.ToArray();
            if (all.Length > Most)
                throw new ArgumentException($"More than {Most} parts.", nameof(parts));
            // One that nobody made is all zeros.
            if (all.Any(part => part.Number == 0) || all.Select(part => part.Number).Distinct().Count() < all.Length)
                throw new ArgumentException("Each part has a number of its own.", nameof(parts));
            return all;
        }

        /// <summary>Whether at most its health is another, which may wait a moment. Not if it broke.</summary>
        internal bool IsOnlyHurtSince(BossPart told) =>
            Sitter == told.Sitter && (Kind, Number, X, Y, Health == 0) == (told.Kind, told.Number, told.X, told.Y, told.Health == 0);

        public bool Equals(BossPart other) => (Kind, Number, Health, X, Y, Sitter) == (other.Kind, other.Number, other.Health, other.X, other.Y, other.Sitter);

        public override bool Equals(object other) => other is BossPart part && Equals(part);

        public override int GetHashCode() => HashCode.Combine(Kind, Number, Health, X, Y, Sitter);

        public override string ToString() => $"part {Number} of kind {Kind} at {X}, {Y} with {Health}";
    }
}
