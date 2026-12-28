using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// A shape of one colour with 3 or 4 corners, which go clockwise with y up, as Unity takes a face. In Blocks from the
    /// lower left corner of its Chunk; it may reach over the Chunk's edge, as a tree's crown does.
    /// </summary>
    public readonly struct LookShape
    {
        private readonly float x0, y0, x1, y1, x2, y2, x3, y3;
        public readonly int Corners;

        /// <summary>As 0xRRGGBBAA.</summary>
        public readonly uint Colour;

        /// <summary>It shines by itself: the dark does not take it.</summary>
        public readonly bool Glows;

        /// <summary>Use the warmer of the two unlit colours in Brightness.</summary>
        public readonly bool IsBrown;

        private LookShape(int corners, uint colour, bool glows,
            float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3, bool brown = false)
        {
            IsBrown = brown;
            Corners = corners;
            Colour = colour;
            Glows = glows;
            this.x0 = x0;
            this.y0 = y0;
            this.x1 = x1;
            this.y1 = y1;
            this.x2 = x2;
            this.y2 = y2;
            this.x3 = x3;
            this.y3 = y3;
        }

        public (float X, float Y) Corner(int i) => i switch
        {
            0 => (x0, y0),
            1 => (x1, y1),
            2 => (x2, y2),
            3 when Corners == 4 => (x3, y3),
            _ => throw new ArgumentOutOfRangeException(nameof(i), i, "It has no such corner.")
        };

        internal static LookShape Box(float left, float bottom, float right, float top, uint colour, bool glows = false) =>
            new LookShape(4, colour, glows, left, bottom, left, top, right, top, right, bottom);

        // Four corners in an order that goes round, either way.
        internal static LookShape Four((float X, float Y) a, (float X, float Y) b, (float X, float Y) c, (float X, float Y) d,
            uint colour, bool glows = false) =>
            Turns(a, b, c) + Turns(a, c, d) <= 0
                ? new LookShape(4, colour, glows, a.X, a.Y, b.X, b.Y, c.X, c.Y, d.X, d.Y)
                : new LookShape(4, colour, glows, a.X, a.Y, d.X, d.Y, c.X, c.Y, b.X, b.Y);

        internal static LookShape Three((float X, float Y) a, (float X, float Y) b, (float X, float Y) c, uint colour, bool glows = false) =>
            Turns(a, b, c) <= 0
                ? new LookShape(3, colour, glows, a.X, a.Y, b.X, b.Y, c.X, c.Y, 0, 0)
                : new LookShape(3, colour, glows, a.X, a.Y, c.X, c.Y, b.X, b.Y, 0, 0);

        // Above 0 if the way from a by b to c goes against the clock.
        private static float Turns((float X, float Y) a, (float X, float Y) b, (float X, float Y) c) =>
            (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);

        internal LookShape Brown() => new LookShape(Corners, Colour, Glows, x0, y0, x1, y1, x2, y2, x3, y3, true);

        internal LookShape WithColour(uint colour) =>
            new LookShape(Corners, colour, Glows, x0, y0, x1, y1, x2, y2, x3, y3, IsBrown);

        // Moved by so much, after its height is stretched from the ground line 0.
        internal LookShape Moved(float across, float up, float stretch = 1) => new LookShape(Corners, Colour, Glows,
            x0 + across, y0 * stretch + up, x1 + across, y1 * stretch + up, x2 + across, y2 * stretch + up,
            x3 + across, y3 * stretch + up, IsBrown);
    }

    /// <summary>
    /// What one Chunk looks like, as four layers from the back to the front, in the order of the pictures' list
    /// (first-world.json): the ground lies over the feet of what stands on it. Draw each layer of all Chunks before the
    /// next: a tree's crown reaches over the edge of its Chunk. In a layer, draw in the order of the list.
    /// </summary>
    public sealed class ChunkShapes
    {
        /// <summary>Back walls.</summary>
        public readonly List<LookShape> Walls = new List<LookShape>();

        /// <summary>What stands behind the other objects, as a tree does.</summary>
        public readonly List<LookShape> Behind = new List<LookShape>();

        /// <summary>All other objects.</summary>
        public readonly List<LookShape> Objects = new List<LookShape>();

        public readonly List<LookShape> Blocks = new List<LookShape>();

        public IEnumerable<LookShape> All => Walls.Concat(Behind).Concat(Objects).Concat(Blocks);

        public void Clear()
        {
            Walls.Clear();
            Behind.Clear();
            Objects.Clear();
            Blocks.Clear();
        }
    }
}
