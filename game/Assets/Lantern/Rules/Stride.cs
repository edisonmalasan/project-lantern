using System;

namespace Lantern.Rules
{
    /// <summary>
    /// The step behind the third swing, to the left or the right: docs/sandbox/first-weapons.md, section 3. It stops at
    /// a wall, and with the ground under one's feet the front of the body stays short of its edge: a weapon never
    /// throws anybody into a hole. There is none on a thread: the caller does not ask.
    /// </summary>
    public static class Stride
    {
        public const float Length = 1f, Seconds = 0.06f, BeforeAnEdge = 0.1f;

        /// <summary>Where the middle of the body is across after the step.</summary>
        public static float End(World world, Body body, bool right, bool grounded) => End(world, body, right, grounded, Length);

        /// <summary>The same for a step of another length.</summary>
        internal static float End(World world, Body body, bool right, bool grounded, float length)
        {
            if (world == null)
                throw new ArgumentNullException(nameof(world));
            int way = right ? 1 : -1;
            float half = body.Width / 2f, bottom = body.Y - body.Height / 2f, top = body.Y + body.Height / 2f;
            float front = body.X + way * half, goal = front + way * length;

            // Column by column from the one the front is in, as far as an edge could still matter.
            int column = right ? (int)Math.Floor(front) : (int)Math.Ceiling(front) - 1;
            for (; (Face(column, right) - goal) * way < BeforeAnEdge; column += way)
            {
                float limit;
                if (IsWall(world, column, bottom, top))
                    limit = Face(column, right);
                else if (grounded && GroundIn(world, column, bottom) == null)
                    limit = Face(column, right) - way * BeforeAnEdge;
                else
                    continue;
                if ((limit - goal) * way < 0)
                    goal = limit;
                break;
            }
            // Never backwards.
            if ((goal - front) * way < 0)
                goal = front;
            return goal - way * half;
        }

        // The side of a column that is met first.
        private static float Face(int column, bool right) => right ? column : column + 1;

        private static bool IsWall(World world, int column, float bottom, float top)
        {
            for (int row = (int)Math.Floor(bottom + Body.Touch); row < top - Body.Touch; row++)
            {
                Block block = world[new Spot(column, row)];
                // A slope counts as a full Block.
                if (block.IsSolid && row + (block.Shape == BlockShape.Half ? 0.5f : 1f) > bottom + Body.Touch)
                    return true;
            }
            return false;
        }

        // Something in the row under the feet, or a ramp that goes on one row lower. A Platform whose board is above
        // the feet does not carry them.
        internal static BlockKind? GroundIn(World world, int column, float bottom)
        {
            int row = (int)Math.Floor(bottom - Body.Touch);
            Block under = world[new Spot(column, row)];
            if (under.CarriesFeet && (under.Shape != BlockShape.Platform || row + 1 <= bottom + Body.Touch))
                return under.Kind;
            Block below = world[new Spot(column, row - 1)];
            return below.CarriesFeet && (below.Shape == BlockShape.RisesRight || below.Shape == BlockShape.RisesLeft) ? below.Kind : (BlockKind?)null;
        }
    }
}
