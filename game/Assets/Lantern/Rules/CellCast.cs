using System;

namespace Lantern.Rules
{
    /// <summary>Which side of a cell. Slope is its slanted face. The numbers are sent: never change one.</summary>
    public enum CellSide : byte
    {
        Left = 0,
        Right = 1,
        Bottom = 2,
        Top = 3,
        Slope = 4
    }

    /// <summary>The first cell a circle met on its way.</summary>
    public readonly struct CellHit
    {
        public readonly Spot Spot;
        /// <summary>Where the middle of the circle was then, in Blocks.</summary>
        public readonly float X, Y;
        /// <summary>How far along its way that was, from 0 to 1.</summary>
        public readonly float Along;
        public readonly CellSide Side;

        public CellHit(Spot spot, float x, float y, float along, CellSide side)
        {
            Spot = spot;
            X = x;
            Y = y;
            Along = along;
            Side = side;
        }
    }

    /// <summary>
    /// The way of a circle through the cells of a World, each in its own shape: what a shot flies into, and what hides
    /// one place from another. A Platform is a thin board at the top of its Spot; a Block that a machine switched off
    /// lets through; outside the World is Frame.
    /// </summary>
    public static class CellCast
    {
        /// <summary>
        /// Even the thinnest thing is this wide on each side, so that it slips neither along the line where two Blocks
        /// touch nor through the corner where two touch.
        /// </summary>
        public const float Hair = 0.001f;

        /// <summary>
        /// The first solid cell that a circle of this radius comes within reach of, as its middle goes straight from
        /// the one place to the other; null if the whole way is free. platformsStop: a Platform stops it, from above
        /// and from below. A place that is no number meets something at once. With a Guest's ground, a missing
        /// Chunk stops the cast even if the old copy of its cells says air.
        /// </summary>
        public static CellHit? First(World world, float fromX, float fromY, float toX, float toY, float radius,
            bool platformsStop, ArrivedChunks ground = null, WorldObjects objects = null)
        {
            if (world == null)
                throw new ArgumentNullException(nameof(world));
            if (!(radius >= 0 && radius <= float.MaxValue))
                throw new ArgumentOutOfRangeException(nameof(radius), radius, "A circle has a radius of 0 or more.");

            double ax = fromX, ay = fromY, dx = toX - ax, dy = toY - ay;
            // Who is out there already is in the Frame, however far out.
            if (!(ax >= 0 && ax <= world.Width && ay >= 0 && ay <= world.Height
                    && float.IsFinite(toX) && float.IsFinite(toY)))
                return new CellHit(new Spot(Cell(ax, world.Width), Cell(ay, world.Height)), fromX, fromY, 0, Against(dx, dy));

            double reach = Math.Max(radius, Hair);
            int step = dx < 0 ? -1 : 1;
            // A cell reaches 1 further than its number, so on the lower side the column before counts too.
            int first = Cell(ax - step * reach - (step > 0 ? 1 : 0), world.Width);
            int last = Cell(toX + step * reach - (step < 0 ? 1 : 0), world.Width);
            double best = double.MaxValue;
            Spot spot = default;
            CellSide side = default;
            // Column by column in the order of the way, so that a long way costs no more than it is long.
            for (int x = first; step * (last - x) >= 0; x += step)
            {
                // The part of the way that is within reach of this column.
                double enters = 0, leaves = 1;
                if (dx != 0)
                {
                    double one = (x - reach - ax) / dx, other = (x + 1 + reach - ax) / dx;
                    enters = Math.Max(0, Math.Min(one, other));
                    leaves = Math.Min(1, Math.Max(one, other));
                }
                if (enters > leaves)
                    continue;
                if (enters > best)
                    break;
                double here = ay + dy * enters, there = ay + dy * leaves;
                int low = Cell(Math.Min(here, there) - reach - 1, world.Height);
                int high = Cell(Math.Max(here, there) + reach, world.Height);
                for (int y = low; y <= high; y++)
                {
                    var cell = new Spot(x, y);
                    Block block = ground != null && ground.IsUnknown(cell) || objects?.IsShutDoor(cell) == true
                        ? new Block(BlockKind.Frame) : world[cell];
                    if (!block.CarriesFeet || block.Shape == BlockShape.Platform && !platformsStop)
                        continue;
                    if (Meets(CellShape.Of(block.Shape), ax - x, ay - y, dx, dy, reach, out double along, out CellSide at)
                        && along < best)
                    {
                        best = along;
                        spot = new Spot(x, y);
                        side = at;
                    }
                }
            }
            return best > 1
                ? (CellHit?)null
                : new CellHit(spot, (float)(ax + dx * best), (float)(ay + dy * best), (float)best, side);
        }

        // The cell of a place along one direction, no further out than the Frame just outside the World.
        private static int Cell(double at, int size) =>
            double.IsNaN(at) ? -1 : (int)Math.Floor(Math.Max(-1, Math.Min(size, at)));

        // The side that whoever goes this way comes at first.
        private static CellSide Against(double dx, double dy) =>
            Math.Abs(dx) >= Math.Abs(dy)
                ? dx > 0 ? CellSide.Left : CellSide.Right
                : dy > 0 ? CellSide.Bottom : CellSide.Top;

        // When a circle first comes within radius of this shape; the place and the way are told from the cell's corner.
        private static bool Meets(CellShape shape, double px, double py, double dx, double dy, double radius,
            out double along, out CellSide side)
        {
            // In it, or near enough, before it moves.
            double nearest = double.MaxValue;
            side = default;
            bool inside = shape.Sides.Length > 2;
            foreach (CellShape.Side edge in shape.Sides)
            {
                double ex = edge.ToX - edge.X, ey = edge.ToY - edge.Y, rx = px - edge.X, ry = py - edge.Y;
                inside &= ex * ry - ey * rx >= 0;
                double s = Math.Max(0, Math.Min(1, (rx * ex + ry * ey) / (ex * ex + ey * ey)));
                double away = Math.Sqrt((rx - s * ex) * (rx - s * ex) + (ry - s * ey) * (ry - s * ey));
                if (away < nearest)
                {
                    nearest = away;
                    side = edge.Name;
                }
            }
            along = 0;
            if (inside || nearest <= radius)
                return true;

            along = double.MaxValue;
            double length = dx * dx + dy * dy;
            if (length == 0)
                return false;
            // Against the length of a side: the line that far out from it.
            foreach (CellShape.Side edge in shape.Sides)
            {
                double ex = edge.ToX - edge.X, ey = edge.ToY - edge.Y, size = Math.Sqrt(ex * ex + ey * ey);
                double nx = ey / size, ny = -ex / size;
                double closing = -(dx * nx + dy * ny);
                if (closing <= 0)
                    continue;
                double t = ((px - edge.X) * nx + (py - edge.Y) * ny - radius) / closing;
                if (t < 0 || t > 1 || t >= along)
                    continue;
                double s = ((px + dx * t - edge.X) * ex + (py + dy * t - edge.Y) * ey) / (size * size);
                if (s < 0 || s > 1)
                    continue;
                along = t;
                side = edge.Name;
            }
            // Against a corner: the circle round it.
            foreach (CellShape.Side edge in shape.Sides)
            {
                double rx = px - edge.X, ry = py - edge.Y;
                double half = rx * dx + ry * dy, under = half * half - length * (rx * rx + ry * ry - radius * radius);
                if (under < 0)
                    continue;
                double t = (-half - Math.Sqrt(under)) / length;
                if (t < 0 || t > 1 || t >= along)
                    continue;
                along = t;
                side = shape.FacingAt(edge.X, edge.Y, dx, dy);
            }
            return along <= 1;
        }
    }

    /// <summary>The sides of each shape of a Block, told from the lower left corner of its Spot.</summary>
    internal sealed class CellShape
    {
        /// <summary>One side, going round with the solid on its left.</summary>
        internal readonly struct Side
        {
            internal readonly CellSide Name;
            internal readonly double X, Y, ToX, ToY;

            internal Side(CellSide name, double x, double y, double toX, double toY)
            {
                Name = name;
                X = x;
                Y = y;
                ToX = toX;
                ToY = toY;
            }
        }

        internal readonly Side[] Sides;

        private CellShape(params Side[] sides) => Sides = sides;

        private static readonly CellShape Full = Box(1), Half = Box(0.5),
            RisesRight = new CellShape(new Side(CellSide.Bottom, 0, 0, 1, 0), new Side(CellSide.Right, 1, 0, 1, 1),
                new Side(CellSide.Slope, 1, 1, 0, 0)),
            RisesLeft = new CellShape(new Side(CellSide.Bottom, 0, 0, 1, 0), new Side(CellSide.Slope, 1, 0, 0, 1),
                new Side(CellSide.Left, 0, 1, 0, 0)),
            CeilingRisesRight = new CellShape(new Side(CellSide.Slope, 0, 0, 1, 1), new Side(CellSide.Top, 1, 1, 0, 1),
                new Side(CellSide.Left, 0, 1, 0, 0)),
            CeilingRisesLeft = new CellShape(new Side(CellSide.Slope, 0, 1, 1, 0), new Side(CellSide.Right, 1, 0, 1, 1),
                new Side(CellSide.Top, 1, 1, 0, 1)),
            // A board without thickness: its two faces.
            Platform = new CellShape(new Side(CellSide.Bottom, 0, 1, 1, 1), new Side(CellSide.Top, 1, 1, 0, 1));

        private static CellShape Box(double high) => new CellShape(new Side(CellSide.Bottom, 0, 0, 1, 0),
            new Side(CellSide.Right, 1, 0, 1, high), new Side(CellSide.Top, 1, high, 0, high),
            new Side(CellSide.Left, 0, high, 0, 0));

        internal static CellShape Of(BlockShape shape) => shape switch
        {
            BlockShape.Full => Full,
            BlockShape.Half => Half,
            BlockShape.RisesRight => RisesRight,
            BlockShape.RisesLeft => RisesLeft,
            BlockShape.CeilingRisesRight => CeilingRisesRight,
            BlockShape.CeilingRisesLeft => CeilingRisesLeft,
            BlockShape.Platform => Platform,
            _ => throw new ArgumentOutOfRangeException(nameof(shape), shape, "There is no such shape.")
        };

        /// <summary>Of the sides that meet in this corner, the one that faces whoever goes this way the most.</summary>
        internal CellSide FacingAt(double x, double y, double dx, double dy)
        {
            CellSide facing = default;
            double most = double.MaxValue;
            foreach (Side side in Sides)
            {
                if (!(side.X == x && side.Y == y || side.ToX == x && side.ToY == y))
                    continue;
                double ex = side.ToX - side.X, ey = side.ToY - side.Y;
                double towards = (dx * ey - dy * ex) / Math.Sqrt(ex * ex + ey * ey);
                if (towards < most)
                {
                    most = towards;
                    facing = side.Name;
                }
            }
            return facing;
        }
    }
}
