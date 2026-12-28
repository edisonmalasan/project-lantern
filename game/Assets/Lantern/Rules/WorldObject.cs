using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// One object of a World. Its lowest left Spot tells it apart from every other, for no two share a Spot.
    /// </summary>
    public sealed class WorldObject
    {
        /// <summary>The World maker's trees have at most 12. It keeps a broken file from filling the memory.</summary>
        internal const int HighestTree = 32;

        public readonly ObjectKind Kind;

        /// <summary>The lowest of its Spots, on the left.</summary>
        public readonly Spot Spot;
        public readonly int Height;

        /// <summary>What a player put down, and gets back just so. Null if the World maker set it.</summary>
        public readonly Thing Thing;

        /// <summary>What is in it. Null for everything but a chest.</summary>
        public readonly Chest Chest;

        /// <summary>What brews on it. Null for everything but a Brewing Shelf.</summary>
        public readonly Shelf Shelf;

        /// <summary>
        /// The id of the character who placed a chest, or empty. Nobody has any right by it. It is for the day when a
        /// newer game must build something where the chest stands (decision 60).
        /// </summary>
        public readonly Guid PlacedBy;

        /// <summary>Only a door opens.</summary>
        public bool IsOpen { get; internal set; }

        /// <summary>An object of the World maker's. The height is asked only for a tree or a cactus.</summary>
        public WorldObject(ObjectKind kind, Spot spot, int height = 1) : this(kind, spot, null, height, Guid.Empty) { }

        /// <summary>What a player puts down with this Thing.</summary>
        public WorldObject(Thing thing, Spot spot, Guid placedBy = default) : this(KindOf(thing), spot, thing, 1, placedBy) { }

        private WorldObject(ObjectKind kind, Spot spot, Thing thing, int height, Guid placedBy)
        {
            ObjectType type = ObjectType.Of(kind);
            if (height < 1 || height > HighestTree || !type.IsAsHighAsMade && height != 1)
                throw new ArgumentOutOfRangeException(nameof(height), height, $"A tree or a cactus is 1 to {HighestTree} high, and nothing else has a height of its own.");
            Kind = kind;
            Spot = spot;
            Thing = thing;
            Height = type.IsAsHighAsMade ? height : type.Height;
            if (kind == ObjectKind.Chest)
            {
                Chest = new Chest();
                PlacedBy = placedBy;
            }
            if (kind == ObjectKind.BrewingShelf)
                Shelf = new Shelf();
        }

        /// <summary>The same, but with a chest that is there already and becomes what its own chest is.</summary>
        internal WorldObject(WorldObject other, Chest chest)
        {
            Kind = other.Kind;
            Spot = other.Spot;
            Thing = other.Thing;
            Height = other.Height;
            PlacedBy = other.PlacedBy;
            Chest = chest;
            Chest.Become(other.Chest);
        }

        private static ObjectKind KindOf(Thing thing) => thing == null
            ? throw new ArgumentNullException(nameof(thing))
            : ObjectType.Of(thing.Kind)?.Kind ?? throw new ArgumentException($"{thing.Kind} does not stand in the World.", nameof(thing));

        public ObjectType Type => ObjectType.Of(Kind);

        /// <summary>Where a thread is tied to it: the middle of its highest Spot.</summary>
        public float ThreadX => Spot.X + Type.Width / 2f;
        public float ThreadY => Spot.Y + Height - 0.5f;

        /// <summary>The World maker set it.</summary>
        public bool IsOfTheWorld => Thing == null;

        public IEnumerable<Spot> Spots => SpotsOf(Spot, Type.Width, Height);

        internal static IEnumerable<Spot> SpotsOf(Spot corner, int width, int height)
        {
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    yield return new Spot(corner.X + x, corner.Y + y);
        }

        public override string ToString() => $"{Kind} at {Spot}";
    }
}
