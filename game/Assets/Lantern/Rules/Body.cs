using System;

namespace Lantern.Rules
{
    /// <summary>
    /// The room a player or Mob takes up, in Blocks: X and Y are its middle. The Spot (3, 2) reaches from 3 to 4
    /// across and from 2 to 3 upwards, so its middle is (3.5, 2.5).
    /// </summary>
    public readonly struct Body
    {
        public readonly float X, Y, Width, Height;

        public Body(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        /// <summary>How far a player digs and places, from their middle to the middle of the Spot.</summary>
        public const float Reach = 5f;

        public bool Reaches(Spot spot) => IsWithin(Reach, spot.X + 0.5f, spot.Y + 0.5f);

        // Somebody who stands on a Block or leans on it is not in it, though their numbers may say so by a hair.
        internal const float Touch = 0.02f;

        /// <summary>Whether a Block of this shape there would be inside this body. A slope counts as a full Block, and
        /// everybody passes through a Platform.</summary>
        internal bool IsIn(Spot spot, BlockShape shape)
        {
            if (shape == BlockShape.Platform)
                return false;
            float top = spot.Y + (shape == BlockShape.Half ? 0.5f : 1f);
            return X + Width / 2f > spot.X + Touch && X - Width / 2f < spot.X + 1f - Touch
                && Y + Height / 2f > spot.Y + Touch && Y - Height / 2f < top - Touch;
        }

        /// <summary>Whether it is in this rectangle by more than a touch of their edges.</summary>
        internal bool Overlaps(float left, float bottom, float right, float above) =>
            X + Width / 2f > left && X - Width / 2f < right && Y + Height / 2f > bottom && Y - Height / 2f < above;

        /// <summary>Whether a circle there reaches into it.</summary>
        internal bool Touches(float x, float y, float radius)
        {
            float across = Math.Max(Math.Abs(x - X) - Width / 2f, 0), up = Math.Max(Math.Abs(y - Y) - Height / 2f, 0);
            return across * across + up * up < radius * radius;
        }

        /// <summary>False too for a place that is no number, as a broken message could bring.</summary>
        internal bool IsWithin(float distance, float x, float y) => (x - X) * (x - X) + (y - Y) * (y - Y) <= distance * distance;
    }
}
