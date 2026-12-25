using System;

namespace Lantern.Rules
{
    /// <summary>The four masks, by the figure each was drawn for. The numbers are saved and sent: never change one.</summary>
    public enum MaskShape : byte
    {
        Wick = 0,
        Reed = 1,
        Tallow = 2,
        Glim = 3
    }

    /// <summary>The four shapes of a flame. Each fits behind every mask. The numbers are saved and sent: never change one.</summary>
    public enum FlameShape : byte
    {
        Wick = 0,
        Reed = 1,
        Tallow = 2,
        Glim = 3
    }

    /// <summary>
    /// The colour of a flame. No two players in one World have the same: as many as players. The numbers are saved and
    /// sent: never change one.
    /// </summary>
    public enum FlameColour : byte
    {
        Gold = 0,
        Green = 1,
        CandleWhite = 2,
        Blue = 3
    }

    /// <summary>What was chosen when the character was made (#88). Any of the three goes with any other.</summary>
    public readonly struct Face : IEquatable<Face>
    {
        public readonly MaskShape Mask;
        public readonly FlameShape Flame;
        public readonly FlameColour Colour;

        /// <summary>Throws for a kind that this game does not know.</summary>
        public Face(MaskShape mask, FlameShape flame, FlameColour colour)
        {
            if (mask > MaskShape.Glim)
                throw new ArgumentOutOfRangeException(nameof(mask), mask, "There is no such mask.");
            if (flame > FlameShape.Glim)
                throw new ArgumentOutOfRangeException(nameof(flame), flame, "There is no such flame.");
            if (colour > FlameColour.Blue)
                throw new ArgumentOutOfRangeException(nameof(colour), colour, "There is no flame of this colour.");
            Mask = mask;
            Flame = flame;
            Colour = colour;
        }

        public Face With(FlameColour colour) => new Face(Mask, Flame, colour);

        public bool Equals(Face other) => Mask == other.Mask && Flame == other.Flame && Colour == other.Colour;
        public override bool Equals(object other) => other is Face face && Equals(face);
        public override int GetHashCode() => HashCode.Combine(Mask, Flame, Colour);
        public override string ToString() => $"mask {Mask}, flame {Flame}, {Colour}";
    }
}
