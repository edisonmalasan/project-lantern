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
            if (a < 0)
                throw new ArgumentOutOfRangeException(nameof(a), a, "A chance is never below 0.");
            if (b < 1)
                throw new ArgumentOutOfRangeException(nameof(b), b, "A chance is something in 1 or more.");
            if (sureAt < 0)
                throw new ArgumentOutOfRangeException(nameof(sureAt), sureAt, "0 means never sure.");
            A = a;
            B = b;
            SureAt = sureAt;
        }

        /// <summary>A Mob's material, and its second thing.</summary>
        public static readonly Odds Always = new Odds(1, 1), SecondThing = new Odds(1, 3);

        /// <summary>
        /// A Mob's special thing, by its Rarity: certain at twice the odds (docs/sandbox/weapons-and-rarity.md,
        /// section 6). Quiet things are never one. rareNight: twice the odds, and certain after half as many tries
        /// (docs/sandbox/ticket-postman.md, section 6).
        /// </summary>
        public static Odds OfSpecial(Rarity rarity, bool rareNight = false)
        {
            int b = rarity switch
            {
                Rarity.Ticking => 10,
                Rarity.Chiming => 25,
                Rarity.Striking => 50,
                Rarity.Midnight => 100,
                Rarity.PastMidnight => 200,
                _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "No special thing has this Rarity.")
            };
            return rareNight ? new Odds(2, b, b) : new Odds(1, b, 2 * b);
        }
    }

    /// <summary>What a row of misses is counted for. The numbers are in character files: never change one.</summary>
    public readonly struct Counter : IEquatable<Counter>
    {
        internal const byte Kinds = 4;

        /// <summary>Some count one thing only, and name nothing: theirs is 0.</summary>
        internal bool Exists => What >= 1 && What <= Kinds && (Which == 0 || What != ChestSpecial.What && What != BentFarthing.What);
        internal readonly byte What;
        internal readonly ushort Which;

        internal Counter(byte what, ushort which)
        {
            What = what;
            Which = which;
        }

        /// <summary>The kills of a Mob without its special thing. The thing tells the Mobs apart.</summary>
        public static Counter Mob(ItemKind special) => new Counter(1, (ushort)special);

        /// <summary>Ordinary chests without something special.</summary>
        public static readonly Counter ChestSpecial = new Counter(2, 0);

        /// <summary>Chests of one place without its look.</summary>
        public static Counter Look(int place) => new Counter(3, (ushort)place);

        public static readonly Counter BentFarthing = new Counter(4, 0);

        public bool Equals(Counter other) => What == other.What && Which == other.Which;
        public override bool Equals(object other) => other is Counter counter && Equals(counter);
        public override int GetHashCode() => HashCode.Combine(What, Which);
        public override string ToString() => $"{What}:{Which}";
    }
}
