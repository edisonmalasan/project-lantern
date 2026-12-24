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
        /// <summary>Coins, its material, its second thing if it has them, and its special thing, in this order.</summary>
        public static IReadOnlyList<LootLine> LinesOf(MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            var lines = new List<LootLine>
            {
                LootLine.Coins(mob.Coins, mob.Coins)
            };
            if (mob.Material != ItemKind.None)
                lines.Add(new LootLine(mob.Material, Mob.LeastMaterial, Mob.MostMaterial, Odds.Always));
            if (mob.Second != ItemKind.None)
                lines.Add(new LootLine(mob.Second, 1, 1, Odds.SecondThing));
            // For whoever caught it: surely, and nobody's bad luck counts.
            if (kind == MobKind.LuckyGulp)
                lines.Add(new LootLine(mob.Special, 1, 1, Odds.Always));
            else
                lines.Add(new LootLine(mob.Special, 1, 1, Odds.OfSpecial(Item.Of(mob.Special).Rarity), Counter.Mob(mob.Special)));
            return lines;
        }

        /// <summary>
        /// The same for a Mob at this place. One that a trap or a Helper beat while every player near it had stood still
        /// leaves coins and nothing else, so that nobody wins by leaving the game on
        /// (docs/sandbox/mob-numbers.md).
        /// </summary>
        public static IReadOnlyList<LootLine> LinesOf(MobKind kind, bool byHelper, Body mob, IEnumerable<PlayerThere> players)
        {
            bool left = byHelper && players
                .Where(one => MobSpawning.IsNear(one.Body, mob))
                .All(one => one.HasStoodStill);
            IReadOnlyList<LootLine> lines = LinesOf(kind);
            return left ? new[] { lines[0] } : lines;
        }

        /// <summary>
        /// All that one character gets from this Mob: inside is what a Gulp has swallowed, trail how many coins a Lucky one
        /// has left behind. A pot's Light comes as lamp oil.
        /// </summary>
        public static Loot Roll(MobKind kind, Swallowed inside, int trail, BadLuck badLuck, Rolls rolls, int luck)
        {
            if (trail < 0)
                throw new ArgumentOutOfRangeException(nameof(trail), trail, "It cannot have left fewer than none.");
            Loot loot = Loot.Roll(LinesOf(kind), badLuck, rolls, luck);
            if (kind == MobKind.LuckyGulp)
                loot.Coins = Math.Max(0, loot.Coins - trail);
            if (kind != MobKind.Gulp)
                return loot;
            if (inside == Swallowed.LostThing)
            {
                Loot pot = Finds.Pot(Finds.Roofline, 1, lightIsFull: true, rolls, luck);
                loot.Coins += pot.Coins;
                loot.Things.AddRange(pot.Things);
            }
            else
                loot.Things.Add(GulpInside.Of(inside).Gives);
            return loot;
        }
    }
}
