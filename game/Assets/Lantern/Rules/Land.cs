using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The lands a World is made of. The numbers are in saved Worlds and are sent: never change one, and add new ones
    /// at the end, with a line in LandTable.
    /// </summary>
    public enum LandKind : byte
    {
        None = 0,
        /// <summary>Under the ground, where no other land is.</summary>
        Caverns = 1,
        LongMeadow = 2,
        /// <summary>The old clockwork city. It is never counted: the World maker says where it is.</summary>
        SunkCity = 3,
        /// <summary>High over the ground.</summary>
        OpenSky = 4,
        Whitewood = 5,
        SingingDunes = 6
    }

    /// <summary>Which lands go before others when several reach their number.</summary>
    public enum LandLine
    {
        Small,
        Large,
        /// <summary>The land that is there when nothing else is.</summary>
        Meadow
    }

    /// <summary>What is true for one land. A new land is one line in LandTable and no code.</summary>
    public sealed class Land
    {
        public readonly LandKind Kind;
        public readonly LandLine Line;

        /// <summary>So many must be in the window. 0 if this land is not counted.</summary>
        public readonly int Needed;

        /// <summary>The raw ground that counts for it, and the objects. Never what one builds with.</summary>
        public readonly IReadOnlyList<BlockKind> Blocks;
        public readonly IReadOnlyList<ObjectKind> Things;

        public Land(LandKind kind, LandLine line = LandLine.Large, int needed = 0, BlockKind[] blocks = null, ObjectKind[] things = null)
        {
            Kind = kind;
            Line = line;
            Needed = needed;
            Blocks = blocks ?? Array.Empty<BlockKind>();
            Things = things ?? Array.Empty<ObjectKind>();
        }
    }

    /// <summary>
    /// What a place is: its land, and an evil on top of it, or None. A Whitewood with an evil is both at once.
    /// </summary>
    public readonly struct LandHere : IEquatable<LandHere>
    {
        public readonly LandKind Land;
        public readonly Sickness Evil;

        public LandHere(LandKind land, Sickness evil = Sickness.None)
        {
            Land = land;
            Evil = evil;
        }

        public bool Equals(LandHere other) => Land == other.Land && Evil == other.Evil;
        public override bool Equals(object other) => other is LandHere here && Equals(here);
        public override int GetHashCode() => HashCode.Combine(Land, Evil);
        public override string ToString() => Evil == Sickness.None ? $"{Land}" : $"{Land} with {Evil}";
    }

    /// <summary>A place whose land stays what it is, whatever is dug or built there. The World maker sets it.</summary>
    public readonly struct FixedPlace
    {
        public readonly LandKind Land;
        public readonly Area Area;

        public FixedPlace(LandKind land, Area area)
        {
            Land = land;
            Area = area;
        }

        public override string ToString() => $"{Land} {Area}";
    }
}
