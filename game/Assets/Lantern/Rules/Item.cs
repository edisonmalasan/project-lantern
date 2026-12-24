using System;

namespace Lantern.Rules
{
    /// <summary>
    /// Everything that can lie in a bag. The numbers are in saved characters and Worlds: never change one, and never
    /// use one again for another kind. Add new kinds at the end, here and in the table in Item.
    /// </summary>
    public enum ItemKind : ushort
    {
        None = 0,
        Stone = 1,
        Rubble = 2,
        Silt = 3,
        Timber = 4,
        BrassOre = 5,
        Lamp = 6,
        StrayHand = 7,
        HardStone = 8,
        ColdIronOre = 9
    }

    /// <summary>The pages of the bag, in the order in which sorting puts them.</summary>
    public enum ItemGroup
    {
        Weapon,
        /// <summary>What you place: Blocks and lamps.</summary>
        Block,
        Material,
        Potion,
        Other
    }

    /// <summary>What is true for every thing of one kind.</summary>
    public sealed class Item
    {
        private const int Many = 999, Some = 99;

        // In the order of the numbers in ItemKind.
        private static readonly Item[] all =
        {
            null,
            new Item(ItemKind.Stone, "Stone", ItemGroup.Block, 1, Many, BlockKind.Stone),
            new Item(ItemKind.Rubble, "Rubble", ItemGroup.Block, 1, Many, BlockKind.Rubble),
            new Item(ItemKind.Silt, "Silt", ItemGroup.Block, 1, Many, BlockKind.Silt),
            new Item(ItemKind.Timber, "Timber", ItemGroup.Block, 1, Many, BlockKind.Timber),
            new Item(ItemKind.BrassOre, "Brass ore", ItemGroup.Material, 2, Many, BlockKind.BrassOre),
            new Item(ItemKind.Lamp, "Lamp", ItemGroup.Block, 1, Many),
            new Item(ItemKind.StrayHand, "Stray Hand", ItemGroup.Weapon, 1, Some),
            new Item(ItemKind.HardStone, "Hard stone", ItemGroup.Block, 1, Many, BlockKind.HardStone),
            new Item(ItemKind.ColdIronOre, "Cold iron ore", ItemGroup.Material, 3, Many, BlockKind.ColdIronOre)
        };

        public readonly ItemKind Kind;
        public readonly string Name;
        public readonly ItemGroup Group;
        public readonly int Stage;

        /// <summary>How many fit in one place.</summary>
        public readonly int Largest;

        /// <summary>The Block it places, which gives it back when dug. None if it is not a Block.</summary>
        public readonly BlockKind Block;

        private Item(ItemKind kind, string name, ItemGroup group, int stage, int largest, BlockKind block = BlockKind.None)
        {
            Kind = kind;
            Name = name;
            Group = group;
            Stage = stage;
            Largest = largest;
            Block = block;
        }

        /// <summary>Throws for None and for a kind this game does not know.</summary>
        public static Item Of(ItemKind kind) => kind != ItemKind.None && (int)kind < all.Length
            ? all[(int)kind]
            : throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such item.");

        /// <summary>
        /// What a Block gives when it is dug, whatever its shape and marks. Air and Frame give nothing.
        /// Only the Host asks, after it has said yes to the dig.
        /// </summary>
        public static Stack Dug(Block block)
        {
            if (block.Kind != BlockKind.None)
                foreach (Item item in all)
                    if (item != null && item.Block == block.Kind)
                        return new Stack(item.Kind, 1);
            return default;
        }
    }
}
