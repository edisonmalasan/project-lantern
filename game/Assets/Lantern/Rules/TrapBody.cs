using System;

namespace Lantern.Rules
{
    /// <summary>What a trap can tell apart.</summary>
    public enum TrapBodyKind : byte
    {
        Player,
        Mob,
        /// <summary>Something thrown, or the end of a thread: it sets a trap off and nothing more.</summary>
        Thing,
        Ghost,
        SmallAnimal
    }

    /// <summary>Somebody or something near a trap, in one step: where it was and where it is now.</summary>
    public readonly struct TrapBody
    {
        public readonly TrapBodyKind Kind;
        /// <summary>Tells them apart, also after a load: a character's id. Empty for what a trap never hurts.</summary>
        public readonly Guid Id;
        public readonly Body From, To;
        /// <summary>Only a player's counts.</summary>
        public readonly int FullHealth, ArmourPoints;

        public TrapBody(TrapBodyKind kind, Guid id, Body from, Body to, int fullHealth = 0, int armourPoints = 0)
        {
            Kind = kind;
            Id = id;
            From = from;
            To = to;
            FullHealth = fullHealth;
            ArmourPoints = armourPoints;
        }
    }
}
