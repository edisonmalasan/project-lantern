namespace Lantern.Rules
{
    /// <summary>A rectangle of Spots. X and Y are its lowest left one; Right and Top are still inside.</summary>
    public readonly struct Area
    {
        public readonly int X, Y, Width, Height;

        public Area(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public int Right => X + Width - 1;
        public int Top => Y + Height - 1;

        public bool Contains(Spot spot) => HasColumn(spot.X) && spot.Y >= Y && spot.Y <= Top;
        public bool HasColumn(int x) => x >= X && x <= Right;

        /// <summary>How many columns lie between the two. Below 0 when they share columns.</summary>
        public int ColumnsFrom(Area other) => other.X > X ? other.X - Right - 1 : X - other.Right - 1;

        /// <summary>The same, larger by this many Spots on every side.</summary>
        public Area Around(int spots) => Around(spots, spots);

        /// <summary>The same, larger by so many Spots to each side, and up and down.</summary>
        public Area Around(int across, int up) => new Area(X - across, Y - up, Width + 2 * across, Height + 2 * up);

        public override string ToString() => $"({X}, {Y}) to ({Right}, {Top})";
    }
}
