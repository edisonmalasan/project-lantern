using System;

namespace Lantern.Rules
{
    /// <summary>A place in a World, counted in Blocks: X from the left, Y upwards from the bottom.</summary>
    public readonly struct Spot : IEquatable<Spot>
    {
        public readonly int X, Y;

        public Spot(int x, int y)
        {
            X = x;
            Y = y;
        }

        public bool Equals(Spot other) => X == other.X && Y == other.Y;
        public override bool Equals(object other) => other is Spot spot && Equals(spot);
        public override int GetHashCode() => HashCode.Combine(X, Y);
        public static bool operator ==(Spot a, Spot b) => a.Equals(b);
        public static bool operator !=(Spot a, Spot b) => !a.Equals(b);
        public override string ToString() => $"({X}, {Y})";
    }
}
