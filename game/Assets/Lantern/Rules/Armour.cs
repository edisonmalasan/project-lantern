using System;

namespace Lantern.Rules
{
    /// <summary>Pieces that belong together. Whoever wears all three has the rule of the set.</summary>
    public enum ArmourSet
    {
        None,
        /// <summary>Near a lamp that a player put down, a heal costs 2 Light.</summary>
        Lamplighter
    }

    /// <summary>
    /// What Armour takes off a hit: docs/sandbox/weapons-and-rarity.md, "Armour". Only the Host works it out. More of it
    /// always helps, and nobody ever becomes safe.
    /// </summary>
    public static class Armour
    {
        /// <summary>A hit costs at least so many hundredths of full health, however much Armour somebody wears.</summary>
        public const int LeastOfAMob = 5, LeastOfABoss = 10;

        /// <summary>With the whole Lamplighter set: what a heal costs near a lamp, and how near, in Blocks, middle to middle.</summary>
        public const int LamplighterHealCosts = 2, LampIsNear = 8;

        // By the stage of the piece: docs/sandbox/gear-and-growing.md, section 3. Boots have as much as a cage.
        private static readonly int[] cageOrBoots = { 0, 1, 3, 6, 9, 15, 21, 25, 30 }, coat = { 0, 2, 4, 8, 12, 20, 28, 35, 40 };

        /// <summary>The Armour of one piece at its stage. 0 for nothing, and for what is no Armour.</summary>
        public static int Of(Thing piece) => piece == null ? 0 : Item.Of(piece.Kind).Worn switch
        {
            WearKind.Cage or WearKind.Boots => cageOrBoots[piece.Stage],
            WearKind.Coat => coat[piece.Stage],
            _ => 0
        };

        /// <summary>The set to which this belongs, at any stage.</summary>
        public static ArmourSet SetOf(ItemKind kind) => kind switch
        {
            ItemKind.LamplighterCage or ItemKind.LamplighterCoat or ItemKind.LamplighterBoots => ArmourSet.Lamplighter,
            _ => ArmourSet.None
        };

        /// <summary>
        /// What a heal costs that begins here and now, in Light. A lamp counts that any player put down, also a planted
        /// Street Lamp. The Host asks it to decide, and the player's own PC to show it at once.
        /// </summary>
        public static int HealCosts(Bag bag, WorldObjects objects, Body player) =>
            bag.WornSet == ArmourSet.Lamplighter && objects.HasPlayersLampNear(player, LampIsNear) ? LamplighterHealCosts : Vitals.HealCosts;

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
