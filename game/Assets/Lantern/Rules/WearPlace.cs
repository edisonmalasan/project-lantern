using System;

namespace Lantern.Rules
{
    /// <summary>
    /// A kind of place in which something is worn. The numbers are saved: never change one, add new ones at the end.
    /// The places still to come: docs/sandbox/gear-and-growing.md, "Every place a player has".
    /// </summary>
    public enum WearKind : byte
    {
        /// <summary>It is not worn.</summary>
        None = 0,
        Cage = 1,
        Coat = 2,
        Boots = 3,
        Pick = 4,
        Axe = 5,
        Hammer = 6,
        Accessory = 7
    }

    /// <summary>One place in which something is worn: its kind, and which of them, counted from 0.</summary>
    public readonly struct WearPlace : IEquatable<WearPlace>, IComparable<WearPlace>
    {
        public readonly WearKind Kind;
        public readonly int Number;

        public WearPlace(WearKind kind, int number = 0)
        {
            Kind = kind;
            Number = number;
        }

        /// <summary>Whether this place can exist. Bag.IsOpen checks a particular character.</summary>
        public bool IsOpen => Kind == WearKind.Accessory ? Number >= 0 && Number < Bag.MostAccessoryPlaces
            : Kind > WearKind.None && Kind <= WearKind.Hammer && Number == 0;

        /// <summary>Where this tool is worn.</summary>
        public static WearPlace Of(Tool tool) => new WearPlace(tool switch
        {
            Tool.Pick => WearKind.Pick,
            Tool.Axe => WearKind.Axe,
            Tool.Hammer => WearKind.Hammer,
            _ => WearKind.None
        });

        /// <summary>The place is open, and this thing can be worn in it.</summary>
        public bool Fits(Thing thing) => IsOpen && Item.Of(thing.Kind).Worn == Kind;

        public bool Equals(WearPlace other) => Kind == other.Kind && Number == other.Number;
        public override bool Equals(object other) => other is WearPlace place && Equals(place);
        public static bool operator ==(WearPlace a, WearPlace b) => a.Equals(b);
        public static bool operator !=(WearPlace a, WearPlace b) => !a.Equals(b);
        public override int GetHashCode() => HashCode.Combine(Kind, Number);

        /// <summary>The order in which they are written down.</summary>
        public int CompareTo(WearPlace other) => Kind != other.Kind ? Kind.CompareTo(other.Kind) : Number.CompareTo(other.Number);

        public override string ToString() => $"{Kind} {Number}";
    }
}
