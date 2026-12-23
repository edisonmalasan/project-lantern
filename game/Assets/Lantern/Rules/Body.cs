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

        /// <summary>False too for a place that is no number, as a broken message could bring.</summary>
        internal bool IsWithin(float distance, float x, float y) => (x - X) * (x - X) + (y - Y) * (y - Y) <= distance * distance;
    }
}
