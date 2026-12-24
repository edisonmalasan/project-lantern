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
    }
}
