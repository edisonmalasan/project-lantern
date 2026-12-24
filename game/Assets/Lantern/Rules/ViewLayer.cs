namespace Lantern.Rules
{
    /// <summary>
    /// One picture of the view behind the World that repeats. The numbers are the table in docs/sandbox/look.md, "The
    /// layers, from far to near". The great clock never repeats: ViewBehind.ClockAt. The mist moves with the layer
    /// behind it, and the lit windows with the City.
    /// </summary>
    public sealed class ViewLayer
    {
        public static readonly ViewLayer
            Wave = new ViewLayer("wave", 0.97, 60),
            CityFar = new ViewLayer("city-far", 0.85, 40),
            City = new ViewLayer("city", 0.7, 48),
            Roofs = new ViewLayer("roofs", 0.45, 64),
            CaveFar = new ViewLayer("cave-far", 0.85, 32, 16),
            CaveNear = new ViewLayer("cave-near", 0.6, 32, 16);

        public readonly string Name;
        /// <summary>How much it goes along with the camera: 1 stays with it, 0 stays in the World.</summary>
        public readonly double Follows;
        /// <summary>After how many Blocks it comes again, sideways and upwards. Height 0: not upwards.</summary>
        public readonly int Width, Height;

        private ViewLayer(string name, double follows, int width, int height = 0)
        {
            Name = name;
            Follows = follows;
            Width = width;
            Height = height;
        }

        public override string ToString() => Name;
    }
}
