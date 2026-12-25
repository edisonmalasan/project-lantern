using System;

namespace Lantern.Rules
{
    /// <summary>
    /// What is true for every back wall of one kind. A new one needs its number in WallKind, Block.NewestWall and one line
    /// here; every rule reads it from here.
    /// </summary>
    public sealed class WallType
    {
        // In the order of the numbers in WallKind.
        private static readonly WallType[] all =
        {
            new WallType(WallKind.None, letsDaylightThrough: true),
            new WallType(WallKind.Stone),
            new WallType(WallKind.FrozenSoil),
            new WallType(WallKind.Sandstone),
            new WallType(WallKind.BuiltStone, ItemKind.StoneWall, ItemKind.Stone),
            new WallType(WallKind.BuiltTimber, ItemKind.TimberWall, ItemKind.Timber),
            new WallType(WallKind.BuiltBrick, ItemKind.BrickWall, ItemKind.Brick),
            new WallType(WallKind.BuiltGlass, ItemKind.GlassWall, ItemKind.Glass, letsDaylightThrough: true)
        };

        /// <summary>One Block makes so many.</summary>
        public const int FromOneBlock = 4;

        public readonly WallKind Kind;

        /// <summary>What puts it up, and what it gives when it is taken down. None for a natural one.</summary>
        public readonly ItemKind Item;

        /// <summary>The Block, as it lies in the bag, that becomes FromOneBlock of it. None for a natural one.</summary>
        public readonly ItemKind MadeFrom;

        /// <summary>Above the ground the sky shines in through it. Below, nothing lets the sky in.</summary>
        public readonly bool LetsDaylightThrough;

        /// <summary>A player put it up. No Mob appears in front of it.</summary>
        public bool IsBuilt => Item != ItemKind.None;

        private WallType(WallKind kind, ItemKind item = ItemKind.None, ItemKind madeFrom = ItemKind.None, bool letsDaylightThrough = false)
        {
            Kind = kind;
            Item = item;
            MadeFrom = madeFrom;
            LetsDaylightThrough = letsDaylightThrough;
        }

        internal static bool IsKnown(WallKind kind) => (int)kind < all.Length;

        /// <summary>Throws for a kind this game does not know. No wall has a line too.</summary>
        public static WallType Of(WallKind kind) => IsKnown(kind)
            ? all[(int)kind]
            : throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such back wall.");
    }
}
