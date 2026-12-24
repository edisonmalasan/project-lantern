using System;

namespace Lantern.Rules
{
    /// <summary>How a Ghost moves in a World that can be dug: through all ground but Frame, and never far from a friend.</summary>
    public static class GhostFloat
    {
        /// <summary>From the nearest standing friend, from middle to middle, in Blocks.</summary>
        public const float StaysWithin = 20f;

        /// <summary>So fast it is drawn along when that friend is further away, in Blocks a second.</summary>
        public const float DrawnAt = 30f;

        /// <summary>
        /// Where a Ghost gets to in this time that wants its middle to be at (toX, toY): first across, then up or down, each
        /// until Frame or the edge of the World. friend is the nearest one who stands, or null if there is none. It stays
        /// where it is if a number is none.
        /// </summary>
        public static Body Move(World world, Body ghost, float toX, float toY, Body? friend, float seconds)
        {
            if (seconds != 0 || !float.IsFinite(toX) || !float.IsFinite(toY) || !float.IsFinite(ghost.X) || !float.IsFinite(ghost.Y))
                return ghost;
            if (friend is Body near && !near.IsWithin(StaysWithin, toX, toY))
                (toX, toY) = Drawn(ghost, toX, toY, near, seconds);
            float x = Furthest(world, ghost.X, toX, ghost.Width / 2f, ghost.Y, ghost.Height / 2f, across: true);
            float y = Furthest(world, ghost.Y, toY, ghost.Height / 2f, x, ghost.Width / 2f, across: false);
            return new Body(x, y, ghost.Width, ghost.Height);
        }

        private static (float X, float Y) Drawn(Body ghost, float toX, float toY, Body friend, float seconds)
        {
            // The nearest point to where it wants to go that is near enough.
            (float x, float y) = Towards(friend.X, friend.Y, toX, toY, StaysWithin);
            // It glides there, and no faster, unless it was that near already.
            return friend.IsWithin(StaysWithin, ghost.X, ghost.Y) ? (x, y) : Towards(ghost.X, ghost.Y, x, y, DrawnAt * seconds);
        }

        private static (float X, float Y) Towards(float fromX, float fromY, float toX, float toY, float atMost)
        {
            float across = toX - fromX, up = toY - fromY, away = MathF.Sqrt(across * across + up * up);
            return away <= atMost ? (toX, toY) : (fromX + across / away * atMost, fromY + up / away * atMost);
        }

        // One way only. half is its half size that way, side and sideHalf are its middle and half size the other way.
        private static float Furthest(World world, float from, float to, float half, float side, float sideHalf, bool across)
        {
            int spots = across ? world.Width : world.Height, way = to < from ? -1 : 1;
            int first = Cell(side - sideHalf + Body.Touch), last = Cell(side + sideHalf - Body.Touch);
            float front = from + way * (half - Body.Touch);
            // Every column or row that its front goes into, one after the other, so that no Frame is jumped over.
            int end = Math.Clamp(Cell(Math.Clamp(to + way * (half - Body.Touch), -1f, spots)), -1, spots);
            for (int at = Cell(front) + way; (end - at) * way >= 0; at += way)
                for (int beside = first; beside <= last; beside++)
                    if (IsFrame(world, across ? new Spot(at, beside) : new Spot(beside, at)))
                        return (way > 0 ? at : at + 1) - way * half;
            return to;
        }

        private static int Cell(float place) => (int)MathF.Floor(place);

        private static bool IsFrame(World world, Spot spot) => !world.Contains(spot) || world[spot].Kind == BlockKind.Frame;
    }
}
