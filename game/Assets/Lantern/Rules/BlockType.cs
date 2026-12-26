using System;

namespace Lantern.Rules
{
    /// <summary>
    /// What is true for every Block of one kind. A new Block needs its number in BlockKind and one line here; every
    /// rule reads it from here. Its letter needs a colour in tools/world.py.
    /// </summary>
    public sealed class BlockType
    {
        // In the order of the numbers in BlockKind.
        private static readonly BlockType[] all =
        {
            new BlockType(BlockKind.None, '.', Ground.Air, null, letsLightThrough: true) { TakesPaint = false },
            new BlockType(BlockKind.Frame, 'E', Ground.Shell, null) { Head = PondHead.Heavy, TakesPaint = false },
            new BlockType(BlockKind.Stone, '#', Ground.Firm, 1, ItemKind.Stone, isNatural: true) { Head = PondHead.Heavy },
            new BlockType(BlockKind.Rubble, 'r', Ground.Loose, 1, ItemKind.Rubble, isNatural: true, falls: true) { Head = PondHead.Heavy },
            new BlockType(BlockKind.Silt, 's', Ground.Loose, 1, ItemKind.Silt, isNatural: true) { Head = PondHead.Sticky },
            new BlockType(BlockKind.Timber, 't', Ground.Firm, 1, ItemKind.Timber, ItemKind.Platform) { Head = PondHead.Plank },
            new BlockType(BlockKind.BrassOre, 'v', Ground.Firm, 1, ItemKind.BrassOre, isNatural: true) { Head = PondHead.Heavy },
            new BlockType(BlockKind.HardStone, 'h', Ground.Firm, 3, ItemKind.HardStone, isNatural: true) { Head = PondHead.Heavy },
            new BlockType(BlockKind.ColdIronOre, 'i', Ground.Firm, 3, ItemKind.ColdIronOre, isNatural: true) { Head = PondHead.Heavy },
            new BlockType(BlockKind.HouseTimber, 'w', Ground.Firm, 1, ItemKind.Timber, ItemKind.Platform) { Head = PondHead.Plank },
            new BlockType(BlockKind.Brick, 'b', Ground.Firm, 1, ItemKind.Brick) { Head = PondHead.Heavy },
            new BlockType(BlockKind.Glass, 'G', Ground.Firm, 1, ItemKind.Glass, letsLightThrough: true),
            new BlockType(BlockKind.MeadowSoil, 'd', Ground.Firm, 1, ItemKind.MeadowSoil, isNatural: true),
            new BlockType(BlockKind.Snow, 'n', Ground.Loose, 1, ItemKind.Snow, isNatural: true),
            new BlockType(BlockKind.FrozenSoil, 'z', Ground.Firm, 1, ItemKind.FrozenSoil, isNatural: true),
            new BlockType(BlockKind.Ice, 'I', Ground.Firm, 1, ItemKind.Ice, isNatural: true),
            new BlockType(BlockKind.Sand, 'a', Ground.Loose, 1, ItemKind.Sand, isNatural: true, falls: true),
            new BlockType(BlockKind.Sandstone, 'u', Ground.Firm, 1, ItemKind.Sandstone, isNatural: true),
            new BlockType(BlockKind.PackedSand, 'A', Ground.Loose, 1, ItemKind.Sand, isNatural: true),
            new BlockType(BlockKind.CutSandstone, 'U', Ground.Firm, 1, ItemKind.CutSandstone),
            new BlockType(BlockKind.ClearIce, 'j', Ground.Shell, null, letsLightThrough: true) { TakesPaint = false }
        };

        public readonly BlockKind Kind;

        /// <summary>In a drawing of a World (WorldText).</summary>
        public readonly char Letter;

        /// <summary>How firm it is: how fast it is dug, and whether the thread holds.</summary>
        public readonly Ground Ground;

        /// <summary>The power a pick needs where it is natural. Null if no pick opens it.</summary>
        public readonly int? Hardness;

        /// <summary>What it gives when it is dug, whatever its shape. None if nothing.</summary>
        public readonly ItemKind Gives;

        /// <summary>What it gives as a platform. None if there are no platforms of it.</summary>
        public readonly ItemKind GivesAsPlatform;

        /// <summary>It takes no more light than air does.</summary>
        public readonly bool LetsLightThrough;

        /// <summary>Whether a healthy Block of this kind takes paint on its face.</summary>
        public bool TakesPaint { get; private set; } = true;

        /// <summary>It comes down when the Spot under it becomes empty (LooseGround).</summary>
        public readonly bool Falls;

        /// <summary>The ground itself and what lies in it, whose corners the World maker cuts off.</summary>
        public readonly bool IsNatural;

        /// <summary>What it makes of a Pond on a Stick that hits it.</summary>
        public PondHead Head { get; private set; }

        private BlockType(BlockKind kind, char letter, Ground ground, int? hardness, ItemKind gives = ItemKind.None,
            ItemKind givesAsPlatform = ItemKind.None, bool letsLightThrough = false, bool isNatural = false, bool falls = false)
        {
            Kind = kind;
            Letter = letter;
            Ground = ground;
            Hardness = hardness;
            Gives = gives;
            GivesAsPlatform = givesAsPlatform;
            LetsLightThrough = letsLightThrough;
            IsNatural = isNatural;
            Falls = falls;
        }

        internal static bool IsKnown(BlockKind kind) => (int)kind < all.Length;

        /// <summary>Throws for a kind this game does not know. Air has a line too.</summary>
        public static BlockType Of(BlockKind kind) => IsKnown(kind)
            ? all[(int)kind]
            : throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such Block.");

        /// <summary>What one Block of this shape gives when it is dug. None if nothing.</summary>
        internal ItemKind GivesAs(BlockShape shape) => shape == BlockShape.Platform ? GivesAsPlatform : Gives;

        /// <summary>
        /// Whether players build with it in this shape: if the Item it gives places it again. The wall of a house gives
        /// Timber, which places Timber and never another house.
        /// </summary>
        internal bool IsBuiltWith(BlockShape shape)
        {
            ItemKind item = GivesAs(shape);
            return item != ItemKind.None && Item.Of(item).Block == Kind;
        }
    }
}
