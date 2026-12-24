using System;

namespace Lantern.Rules
{
    /// <summary>Which copies of a layer fill the screen.</summary>
    public readonly struct ViewCopies
    {
        /// <summary>
        /// Where the first copy stands: its left end, and the height of the street in its picture. For the cave, which
        /// repeats upwards too, its lower end.
        /// </summary>
        public readonly double X, Y;
        /// <summary>How many copies stand side by side, and how many on top of each other.</summary>
        public readonly int Across, Up;

        public ViewCopies(double x, double y, int across, int up)
        {
            X = x;
            Y = y;
            Across = across;
            Up = up;
        }

        public override string ToString() => $"{Across} x {Up} from ({X}, {Y})";
    }

    /// <summary>
    /// Where the pictures behind the World stand, in Blocks, for a place of the camera (the middle of the screen). It
    /// remembers nothing: a camera that jumps gets the same answer as one that walked. Each PC asks for its own camera.
    /// </summary>
    public sealed class ViewBehind
    {
        // The heights in the sheet are true for a camera this far above the street.
        private const double CameraAboveStreet = 5;
        private const double ClockAboveStreet = 7.5, ClockFollowsUp = 0.95, ClockMostAside = 6;
        // A hole shows the cave this many rows below the lowest row that sees the sky. Between them one fades into the other.
        private const double FadeRows = 6;

        private readonly double middle;
        private readonly int street, skyFrom;

        /// <summary>street is the row of the street, 80 in the first World. skyFrom is WorldPlan.SkyFrom, as for Light.</summary>
        public ViewBehind(int worldWidth, int street, int skyFrom)
        {
            if (worldWidth <= 0)
                throw new ArgumentOutOfRangeException(nameof(worldWidth), worldWidth, "A World has a width.");
            middle = worldWidth / 2.0;
            this.street = street;
            this.skyFrom = skyFrom;
        }

        /// <summary>
        /// Where one copy of the layer stands, the same one for every camera: X is its left end, Y the height of the
        /// street in its picture. For the cave Y is its lower end.
        /// </summary>
        public (double X, double Y) PlaceOf(ViewLayer layer, double cameraX, double cameraY)
        {
            double x = middle + (cameraX - middle) * layer.Follows;
            // The cave repeats upwards, for any depth. It is set out from half way up to the street.
            double cave = street / 2.0;
            return layer.Height > 0
                ? (x, cave + (cameraY - cave) * layer.Follows)
                : (x, street + AboveUsual(cameraY) * layer.Follows);
        }

        /// <summary>The copies that fill a screen of this many Blocks, and none that is not seen.</summary>
        public ViewCopies CopiesFor(ViewLayer layer, double cameraX, double cameraY, double viewWidth, double viewHeight)
        {
            CheckSize(nameof(viewWidth), viewWidth);
            CheckSize(nameof(viewHeight), viewHeight);
            var place = PlaceOf(layer, cameraX, cameraY);
            var (x, across) = Fill(place.X, layer.Width, cameraX, viewWidth);
            var (y, up) = layer.Height > 0 ? Fill(place.Y, layer.Height, cameraY, viewHeight) : (place.Y, 1);
            return new ViewCopies(x, y, across, up);
        }

        /// <summary>
        /// The middle of the great clock. It stands to the other side of the screen's middle than the camera is of the
        /// World's, so it always points the way home, and never leaves the screen, not even
        /// for a camera that is outside the World for a moment.
        /// </summary>
        public (double X, double Y) ClockAt(double cameraX, double cameraY) =>
            (cameraX - ClockMostAside * Math.Max(-1, Math.Min(1, (cameraX - middle) / middle)),
                street + ClockAboveStreet + AboveUsual(cameraY) * ClockFollowsUp);

        /// <summary>
        /// What is seen where the World has no back wall in this row: 1 is the city, 0 the far cave, and between them one
        /// fades into the other. The row in the World decides, not the camera.
        /// </summary>
        public double CityAt(double row) => Math.Max(0, Math.Min(1, 1 - (skyFrom - row) / FadeRows));

        private double AboveUsual(double cameraY) => cameraY - street - CameraAboveStreet;

        private static (double First, int Count) Fill(double place, int size, double camera, double view)
        {
            double from = camera - view / 2, to = camera + view / 2;
            double first = place + Math.Floor((from - place) / size) * size;
            return (first, (int)Math.Ceiling((to - first) / size));
        }

        private static void CheckSize(string name, double size)
        {
            if (!(size > 0) || double.IsInfinity(size))
                throw new ArgumentOutOfRangeException(name, size, "A screen shows some Blocks.");
        }
    }
}
