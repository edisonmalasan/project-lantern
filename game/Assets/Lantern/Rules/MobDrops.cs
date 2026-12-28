using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What one character may get from one Mob. The Host hands the lines to Loot.Roll once for each who took part,
    /// with that character's bad luck and Luck.
    /// </summary>
    public static class MobDrops
    {
        /// <summary>
        /// What a Cross Boot may give whoever took part, the first time that it is beaten in a Night. LinesOf has nothing of it,
        /// for beating it again gives nothing.
        /// </summary>
        public static readonly LootLine CalmedBoot = new LootLine(ItemKind.OtherBoot, 1, 1,
            Odds.OfSpecial(Item.Of(ItemKind.OtherBoot).Rarity, rareNight: true), Counter.Mob(ItemKind.OtherBoot));

        /// <summary>
        /// What the Lost Postman gives to each who has part in a letter that came to its door: his drops, with one stamp more.
        /// ofTheNight: whether he threw it in the Night of Lost Things, for then his bag comes twice as often. It counts for
        /// their bad luck as a win does.
        /// </summary>
        public static Loot Thanks(BadLuck badLuck, Rolls rolls, int luck, bool ofTheNight)
        {
            Mob line = Mob.Of(MobKind.LostPostman);
            Loot loot = Loot.Roll(LinesOf(MobKind.LostPostman).Select(one => one.Counter == null ? one
                : new LootLine(line.Special, 1, 1, Odds.OfSpecial(Item.Of(line.Special).Rarity, ofTheNight), Counter.Mob(line.Special))).ToList(),
                badLuck, rolls, luck);
            int stamps = loot.Things.FindIndex(one => one.Kind == line.Material);
            loot.Things[stamps] = new Stack(line.Material, loot.Things[stamps].Count + 1);
            return loot;
        }

        internal static void AddPackReward(Loot loot, BadLuck badLuck, Rolls rolls, int luck)
        {
            Mob line = Mob.Of(MobKind.NobodysTracks);
            loot.Things.Add(new Stack(line.Material, 2));
            if (badLuck.Happens(Odds.OfSpecial(Item.Of(line.Special).Rarity), Counter.Mob(line.Special), rolls, luck))
                loot.Things.Add(new Stack(line.Special, 1));
        }

        /// <summary>
        /// Coins, its material, its second thing if it has them, and its special thing, in this order. rareNight: its special
        /// thing comes twice as often (Odds.OfSpecial).
        /// </summary>
        public static IReadOnlyList<LootLine> LinesOf(MobKind kind, bool rareNight = false)
        {
            Mob mob = Mob.Of(kind);
            if (kind == MobKind.FourHump || kind == MobKind.CrossBoot || kind == MobKind.CrossUmbrella)
                return Array.Empty<LootLine>();
            // Nothing but what is in its case.
            if (kind == MobKind.SummerBeetle)
                return new[] { new LootLine(mob.Material, 1, 1, Odds.Always) };
            var lines = new List<LootLine>
            {
                LootLine.Coins(mob.Coins, mob.Coins)
            };
            if (mob.Material != ItemKind.None)
                lines.Add(new LootLine(mob.Material, mob.MaterialFrom, mob.MaterialTo, Odds.Always));
            if (mob.Second != ItemKind.None)
                lines.Add(new LootLine(mob.Second, mob.SecondCount, mob.SecondCount, Odds.SecondThing));
            // The pack rolls its special only at the third defeat.
            if (kind == MobKind.NobodysTracks)
                return lines;
            // For whoever caught it: surely, and nobody's bad luck counts.
            if (kind == MobKind.LuckyGulp)
                lines.Add(new LootLine(mob.Special, 1, 1, Odds.Always));
            else
                lines.Add(new LootLine(mob.Special, 1, 1, Odds.OfSpecial(Item.Of(mob.Special).Rarity), Counter.Mob(mob.Special)));
            if (mob.OtherSpecial != ItemKind.None)
                lines.Add(new LootLine(mob.OtherSpecial, 1, 1, Odds.OfSpecial(Item.Of(mob.OtherSpecial).Rarity), Counter.Mob(mob.OtherSpecial)));
            return lines;
        }

        /// <summary>
        /// The same for a Mob at this place. One that a trap or a Helper beat while every player near it had stood still
        /// leaves coins and nothing else, so that nobody wins by leaving the game on
        /// (docs/sandbox/mob-numbers.md).
        /// </summary>
        public static IReadOnlyList<LootLine> LinesOf(MobKind kind, bool byHelper, Body mob, IEnumerable<PlayerThere> players)
        {
            IReadOnlyList<LootLine> lines = LinesOf(kind);
            return LeavesCoinsOnly(byHelper, mob, players) ? new[] { lines[0] } : lines;
        }

        /// <summary>Whether this is such a Mob: then it leaves coins and nothing else.</summary>
        public static bool LeavesCoinsOnly(bool byHelper, Body mob, IEnumerable<PlayerThere> players) => byHelper && players
            .Where(one => MobSpawning.IsNear(one.Body, mob))
            .All(one => one.HasStoodStill);

        /// <summary>
        /// All that one character gets from this Mob: inside is what a Gulp has swallowed, trail how many coins a Lucky one
        /// has left behind. A pot's Light comes as lamp oil. coinsOnly as LeavesCoinsOnly says.
        /// </summary>
        public static Loot Roll(MobKind kind, Swallowed inside, int trail, BadLuck badLuck, Rolls rolls, int luck,
            bool coinsOnly = false)
        {
            if (trail < 0)
                throw new ArgumentOutOfRangeException(nameof(trail), trail, "It cannot have left fewer than none.");
            IReadOnlyList<LootLine> lines = LinesOf(kind);
            if (lines.Count == 0)
                return new Loot();
            Loot loot = Loot.Roll(coinsOnly ? new[] { lines[0] } : lines, badLuck, rolls, luck);
            if (kind == MobKind.LuckyGulp)
                loot.Coins = Math.Max(0, loot.Coins - trail);
            if (coinsOnly)
                return loot;
            if (kind == MobKind.LooseEnd && badLuck.Happens(Odds.SecondThing, null, rolls, luck))
                AddPot(Finds.Lands.Single(one => one.Land == LandKind.SingingDunes).Place, 2);
            if (kind == MobKind.Gulp)
            {
                if (inside == Swallowed.LostThing)
                    AddPot(Finds.Roofline, 1);
                else
                    loot.Things.Add(GulpInside.Of(inside).Gives);
            }
            return loot;

            void AddPot(FindPlace place, int step)
            {
                Loot pot = Finds.Pot(place, step, lightIsFull: true, rolls, luck);
                loot.Coins += pot.Coins;
                loot.Things.AddRange(pot.Things);
            }
        }
    }
}
