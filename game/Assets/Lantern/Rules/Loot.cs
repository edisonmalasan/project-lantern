using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public readonly struct LootLine
    {
        public LootLine(ItemKind item, int least, int most, Odds odds, Counter? counter = null)
        {
        }

        public static LootLine Coins(int least, int most) => default;
    }

    public sealed class Loot
    {
        public int Coins { get; private set; }
        public readonly List<Stack> Things = new List<Stack>();

        public static Loot Roll(IEnumerable<LootLine> lines, BadLuck badLuck, Rolls rolls, int luck) =>
            throw new NotImplementedException();
    }
}
