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

        public Power(int damage, float reach, float speed = 0f, float life = 0f)
        {
            Damage = damage;
            Reach = reach;
            Speed = speed;
            Life = life;
        }
    }

    /// <summary>One weapon's numbers: docs/sandbox/first-weapons.md. Times are seconds.</summary>
    public sealed class Weapon
    {
        public readonly ItemKind Kind;
        public readonly HandStyle Style;
        public readonly double Start, Hit, Rest;

        public Weapon(ItemKind kind, HandStyle style, double start, double hit, double rest, params Power[] powers)
        {
        }

        /// <summary>How many strengths it has: the beat of the Stray Hand, the clicks of the bow.</summary>
        public int Strengths => 0;

        /// <summary>What a blow of this strength does, from 1.</summary>
        public Power Of(int strength) => throw new NotImplementedException();
    }
}
