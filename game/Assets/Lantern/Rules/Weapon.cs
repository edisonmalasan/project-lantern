using System;

namespace Lantern.Rules
{
    /// <summary>How the button works a weapon.</summary>
    public enum HandStyle : byte
    {
        /// <summary>A press swings; holding repeats.</summary>
        Swing,
        /// <summary>Holding winds, letting go shoots.</summary>
        Wound,
        /// <summary>A tap throws; holding on readies a second.</summary>
        Candle
    }

    /// <summary>What a blow of one strength does.</summary>
    public readonly struct Power
    {
        public readonly int Damage;
        /// <summary>How long a swing is, or how far a shot goes.</summary>
        public readonly float Reach;
        /// <summary>Blocks a second, and seconds, of a shot. 0 for a swing.</summary>
        public readonly float Speed, Life;
        /// <summary>What a shot falls, in Blocks a second, each second.</summary>
        public readonly float Falls;

        public Power(int damage, float reach, float speed = 0f, float life = 0f, float falls = 0f)
        {
            Damage = damage;
            Reach = reach;
            Speed = speed;
            Life = life;
            Falls = falls;
        }
    }

    /// <summary>One weapon's numbers: docs/sandbox/first-weapons.md. Times are seconds.</summary>
    public sealed class Weapon
    {
        public readonly ItemKind Kind;
        public readonly HandStyle Style;
        public readonly double Start, Hit, Rest;

        private readonly Power[] powers;

        public Weapon(ItemKind kind, HandStyle style, double start, double hit, double rest, params Power[] powers)
        {
            if (!(start >= 0 && hit >= 0 && rest >= 0 && start + hit + rest > 0))
                throw new ArgumentOutOfRangeException(nameof(rest), rest, "A use takes time, and no part of it less than none.");
            if (powers == null || powers.Length == 0)
                throw new ArgumentException("A weapon has a strength.", nameof(powers));
            Kind = kind;
            Style = style;
            Start = start;
            Hit = hit;
            Rest = rest;
            this.powers = (Power[])powers.Clone();
        }

        /// <summary>How many strengths it has: the beat of the Stray Hand, the clicks of the bow.</summary>
        public int Strengths => powers.Length;

        /// <summary>What a blow of this strength does, from 1.</summary>
        public Power Of(int strength) => strength >= 1 && strength <= Strengths
            ? powers[strength - 1]
            : throw new ArgumentOutOfRangeException(nameof(strength), strength, $"{Kind} has strengths 1 to {Strengths}.");

        /// <summary>Its strengths are the swings of the beat: the first, the second and the third.</summary>
        public static readonly Weapon StrayHand = new Weapon(ItemKind.StrayHand, HandStyle.Swing, 0, 0.10, 0.23,
            new Power(10, 1.6f), new Power(10, 1.6f), new Power(10, 2.6f));

        public static readonly Weapon Springbow = StrayHand, PocketCandle = StrayHand;

        /// <summary>The numbers of a weapon, or null if the game has none for it yet.</summary>
        public static Weapon Find(ItemKind kind) => throw new NotImplementedException();
    }
}
