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
        public ViewBehind(int worldWidth, int street, int skyFrom)
        {
        }

        public (double X, double Y) PlaceOf(ViewLayer layer, double cameraX, double cameraY) => default;

        public ViewCopies CopiesFor(ViewLayer layer, double cameraX, double cameraY, double viewWidth, double viewHeight) => default;

        public (double X, double Y) ClockAt(double cameraX, double cameraY) => default;

        public double CityAt(double row) => default;
    }
}
