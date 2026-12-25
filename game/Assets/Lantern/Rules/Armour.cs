using System;

namespace Lantern.Rules
{
    /// <summary>
    /// What Armour takes off a hit: docs/sandbox/weapons-and-rarity.md, "Armour". Only the Host works it out. More of it
    /// always helps, and nobody ever becomes safe.
    /// </summary>
    public static class Armour
    {
        /// <summary>A hit costs at least so many hundredths of full health, however much Armour somebody wears.</summary>
        public const int LeastOfAMob = 5, LeastOfABoss = 10;

        /// <summary>
        /// What is left of a hit. Halves are rounded up, and the least that it costs is rounded up too. A hit that is
        /// smaller than that least stays as it is: Armour never makes one worse.
        /// </summary>
        public static int Leaves(int hit, int armour, int fullHealth, bool isBoss)
        {
            if (armour < 0)
                throw new ArgumentOutOfRangeException(nameof(armour), armour, "Nobody wears less than nothing.");
            if (fullHealth <= 0)
                throw new ArgumentOutOfRangeException(nameof(fullHealth), fullHealth, "Nobody has no health when they are whole.");
            if (hit <= 0)
                return 0;
            long parts = 100L + armour;
            long left = (200L * hit + parts) / (2 * parts);
            long least = ((long)fullHealth * (isBoss ? LeastOfABoss : LeastOfAMob) + 99) / 100;
            return (int)Math.Min(hit, Math.Max(left, least));
        }
    }
}
