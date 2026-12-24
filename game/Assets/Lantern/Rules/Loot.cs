using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>One line of what somebody may get: so many of a thing, or coins, with these odds.</summary>
    public readonly struct LootLine
    {
        /// <summary>None for coins.</summary>
        public readonly ItemKind Item;
        public readonly int Least, Most;
        public readonly Odds Odds;

        /// <summary>What counts the misses, or null where nobody counts.</summary>
        public readonly Counter? Counter;

        public LootLine(ItemKind item, int least, int most, Odds odds, Counter? counter = null)
        {
            if (least < 1)
                throw new ArgumentOutOfRangeException(nameof(least), least, "A line gives at least 1.");
            if (most < least)
                throw new ArgumentOutOfRangeException(nameof(most), most, $"At least {least}.");
            Item = item;
            Least = least;
            Most = most;
            Odds = odds;
            Counter = counter;
        }

        public static LootLine Coins(int least, int most) => new LootLine(ItemKind.None, least, most, Odds.Always);
    }

    /// <summary>
    /// What one character got. Every drop and find is rolled here, for each character by itself: a Mob's material,
    /// second thing and special thing are three lines.
    /// </summary>
    public sealed class Loot
    {
        public int Coins { get; internal set; }

        /// <summary>Light for the lamp. It is no thing and takes no place in the bag.</summary>
        public int Light { get; internal set; }
        public readonly List<Stack> Things = new List<Stack>();

        /// <summary>
        /// Rolls the lines one after the other, with this character's Luck and bad luck. Luck helps each chance and
        /// each number; only the Host asks.
        /// </summary>
        public static Loot Roll(IEnumerable<LootLine> lines, BadLuck badLuck, Rolls rolls, int luck)
        {
            if (lines == null)
                throw new ArgumentNullException(nameof(lines));
            if (badLuck == null)
                throw new ArgumentNullException(nameof(badLuck));
            if (rolls == null)
                throw new ArgumentNullException(nameof(rolls));

            var loot = new Loot();
            foreach (LootLine line in lines)
            {
                if (!badLuck.Happens(line.Odds, line.Counter, rolls, luck))
                    continue;
                int many = rolls.HowMany(line.Least, line.Most, luck);
                if (line.Item == ItemKind.None)
                    loot.Coins += many;
                else
                    loot.Things.Add(new Stack(line.Item, many));
            }
            return loot;
        }
    }
}
