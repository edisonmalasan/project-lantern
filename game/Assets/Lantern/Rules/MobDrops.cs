using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// What one character may get from one Mob. The Host hands the lines to Loot.Roll once for each who took part,
    /// with that character's bad luck and Luck.
    /// </summary>
    public static class MobDrops
    {
        /// <summary>Coins, its material, its second thing and its special thing, in this order.</summary>
        public static IReadOnlyList<LootLine> LinesOf(MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            return new[]
            {
                LootLine.Coins(mob.Coins, mob.Coins),
                new LootLine(mob.Material, Mob.LeastMaterial, Mob.MostMaterial, Odds.Always),
                new LootLine(mob.Second, 1, 1, Odds.SecondThing),
                new LootLine(mob.Special, 1, 1, Odds.OfSpecial(Item.Of(mob.Special).Rarity), Counter.Mob(mob.Special))
            };
        }
    }
}
