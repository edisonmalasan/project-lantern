using System;

namespace Lantern.Rules
{
    /// <summary>
    /// A square of 32 by 32 Spots: the piece in which a World is sent, saved and shown. X and Y count Chunks.
    /// </summary>
    public readonly struct Chunk : IEquatable<Chunk>
    {
        public const int Size = 32;

        public readonly int X, Y;

        public Chunk(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <summary>The Chunk a Spot is in. Right for Spots left of and below the World too.</summary>
        public static Chunk Of(Spot spot) => new Chunk(spot.X >> 5, spot.Y >> 5);

        /// <summary>Its lowest Spot on the left.</summary>
        public Spot Corner => new Spot(X * Size, Y * Size);

        public bool Equals(Chunk other) => X == other.X && Y == other.Y;
        public override bool Equals(object other) => other is Chunk chunk && Equals(chunk);
        public override int GetHashCode() => HashCode.Combine(X, Y);
        public static bool operator ==(Chunk a, Chunk b) => a.Equals(b);
        public static bool operator !=(Chunk a, Chunk b) => !a.Equals(b);
        public override string ToString() => $"Chunk ({X}, {Y})";
    }
}
