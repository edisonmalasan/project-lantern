using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// What one character may get from one Mob. The Host hands the lines to Loot.Roll once for each who took part,
    /// with that character's bad luck and Luck.
    /// </summary>
    public static class MobDrops
    {
        /// <summary>Coins, its material, its second thing if it has one, and its special thing, in this order.</summary>
        public static IReadOnlyList<LootLine> LinesOf(MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            var lines = new List<LootLine>
            {
                LootLine.Coins(mob.Coins, mob.Coins),
                new LootLine(mob.Material, Mob.LeastMaterial, Mob.MostMaterial, Odds.Always)
            };
            if (mob.Second != ItemKind.None)
                lines.Add(new LootLine(mob.Second, 1, 1, Odds.SecondThing));
            lines.Add(new LootLine(mob.Special, 1, 1, Odds.OfSpecial(Item.Of(mob.Special).Rarity), Counter.Mob(mob.Special)));
            return lines;
        }

        /// <summary>
        /// All that one character gets from this Mob: inside is what a Gulp has swallowed, trail how many coins a Lucky one
        /// has left behind. A pot's Light comes as lamp oil.
        /// </summary>
        public static Loot Roll(MobKind kind, Swallowed inside, int trail, BadLuck badLuck, Rolls rolls, int luck) =>
            Loot.Roll(LinesOf(kind), badLuck, rolls, luck);
    }
}
