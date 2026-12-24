using System;

namespace Lantern.Rules
{
    /// <summary>How a Ghost moves in a World that can be dug: through all ground but Frame, and never far from a friend.</summary>
    public static class GhostFloat
    {
        /// <summary>From the nearest standing friend, from middle to middle, in Blocks.</summary>
        public const float StaysWithin = 20f;

        /// <summary>From one shove of a Ghost's to the next, in seconds.</summary>
        public const double ShovesEvery = 6;

        /// <summary>So fast it is drawn along when that friend is further away, in Blocks a second.</summary>
        public const float DrawnAt = 30f;

        /// <summary>
        /// Where a Ghost gets to in this time that wants its middle to be at (toX, toY): first across, then up or down, each
        /// until Frame or the edge of the World. One that is a little in Frame is put beside it first. friend is the nearest
        /// one who stands, or null if there is none. It stays where it is if a number is none.
        /// </summary>
        public static Body Move(World world, Body ghost, float toX, float toY, Body? friend, float seconds)
        {
            if (!IsPlace(toX, toY) || !IsPlace(ghost.X, ghost.Y) || friend is Body one && !IsPlace(one.X, one.Y)
                || !float.IsFinite(seconds) || seconds < 0)
                return ghost;
            if (friend is Body near)
                (toX, toY) = Drawn(ghost, toX, toY, near, seconds);
            // The floor or ceiling that it is a little in is no wall, so its feet and head are left out the first time.
            float x = Beside(world, ghost.X, ghost.Width / 2f, ghost.Y, ghost.Height / 2f - LittleInFrame, across: true);
            float y = Beside(world, ghost.Y, ghost.Height / 2f, x, ghost.Width / 2f, across: false);
            x = Furthest(world, x, toX, ghost.Width / 2f, y, ghost.Height / 2f, across: true);
            y = Furthest(world, y, toY, ghost.Height / 2f, x, ghost.Width / 2f, across: false);
            return new Body(x, y, ghost.Width, ghost.Height);
        }

        private const float LittleInFrame = 0.35f;

        private static bool IsPlace(float x, float y) => float.IsFinite(x) && float.IsFinite(y);

        private static (float X, float Y) Drawn(Body ghost, float toX, float toY, Body friend, float seconds)
        {
            // The nearest point to where it wants to go that is near enough.
            (float x, float y) = Towards(friend.X, friend.Y, toX, toY, StaysWithin);
            // One that is further away glides there, and no faster.
            return friend.IsWithin(StaysWithin, ghost.X, ghost.Y) ? (x, y) : Towards(ghost.X, ghost.Y, x, y, DrawnAt * seconds);
        }

        private static (float X, float Y) Towards(float fromX, float fromY, float toX, float toY, float atMost)
        {
            // In double, for a place may be so far away that its square is no float.
            double across = (double)toX - fromX, up = (double)toY - fromY, away = Math.Sqrt(across * across + up * up);
            return away <= atMost ? (toX, toY) : ((float)(fromX + across / away * atMost), (float)(fromY + up / away * atMost));
        }

        // One way only, as in Furthest: out of the Frame that one of its sides is in, but its middle is not.
        private static float Beside(World world, float from, float half, float side, float sideHalf, bool across)
        {
            int middle = Cell(from);
            if (IsFrameAt(world, middle, side, sideHalf, across))
                return from;
            for (int at = middle - 1; at >= Cell(from - half + Body.Touch); at--)
                if (IsFrameAt(world, at, side, sideHalf, across))
                    return at + 1 + half;
            for (int at = middle + 1; at <= Cell(from + half - Body.Touch); at++)
                if (IsFrameAt(world, at, side, sideHalf, across))
                    return at - half;
            return from;
        }

        // One way only. half is its half size that way, side and sideHalf are its middle and half size the other way.
        private static float Furthest(World world, float from, float to, float half, float side, float sideHalf, bool across)
        {
            int spots = across ? world.Width : world.Height, way = to < from ? -1 : 1;
            float front = from + way * (half - Body.Touch);
            // Deep in Frame, it goes no deeper.
            if (IsFrameAt(world, Cell(front), side, sideHalf, across))
                return from;
            // Every column or row that its front goes into, one after the other, so that no Frame is jumped over.
            int end = Math.Clamp(Cell(Math.Clamp(to + way * (half - Body.Touch), -1f, spots)), -1, spots);
            for (int at = Cell(front) + way; (end - at) * way >= 0; at += way)
                if (IsFrameAt(world, at, side, sideHalf, across))
                    return (way > 0 ? at : at + 1) - way * half;
            return to;
        }

        // Whether there is Frame in this column, or row, where a body of that size is.
        private static bool IsFrameAt(World world, int at, float side, float sideHalf, bool across)
        {
            int last = Cell(side + sideHalf - Body.Touch);
            for (int beside = Cell(side - sideHalf + Body.Touch); beside <= last; beside++)
                if (IsFrame(world, across ? new Spot(at, beside) : new Spot(beside, at)))
                    return true;
            return false;
        }

        private static int Cell(float place) => (int)MathF.Floor(place);

        private static bool IsFrame(World world, Spot spot) => world[spot].Kind == BlockKind.Frame;
    }
}
