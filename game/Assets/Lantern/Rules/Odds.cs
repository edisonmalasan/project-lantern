using System;

namespace Lantern.Rules
{
    /// <summary>A chance of A in B, and the try at which it is certain.</summary>
    public readonly struct Odds
    {
        public readonly int A, B;

        /// <summary>After so many misses in a row less one it is certain. 0 if bad luck has no end.</summary>
        public readonly int SureAt;

        public Odds(int a, int b, int sureAt = 0)
        {
            A = a;
            B = b;
            SureAt = sureAt;
        }

        public static readonly Odds Always = new Odds(1, 1), SecondThing = new Odds(1, 1);

        public static Odds OfSpecial(Rarity rarity) => throw new NotImplementedException();
    }

    /// <summary>What a row of misses is counted for. The numbers are in character files: never change one.</summary>
    public readonly struct Counter : IEquatable<Counter>
    {
        private readonly byte what;
        private readonly ushort which;

        private Counter(byte what, ushort which)
        {
            this.what = what;
            this.which = which;
        }

        public static Counter Mob(ItemKind special) => new Counter(1, (ushort)special);
        public static readonly Counter ChestSpecial = new Counter(2, 0);
        public static Counter Look(int place) => new Counter(3, (ushort)place);
        public static readonly Counter BentFarthing = new Counter(4, 0);

        public bool Equals(Counter other) => what == other.what && which == other.which;
        public override bool Equals(object other) => other is Counter counter && Equals(counter);
        public override int GetHashCode() => HashCode.Combine(what, which);
        public override string ToString() => $"{what}:{which}";
    }
}
