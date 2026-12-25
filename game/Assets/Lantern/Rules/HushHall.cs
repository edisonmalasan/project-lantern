using System;

namespace Lantern.Rules
{
    /// <summary>Old Hush's place in a World, the Belfry: a frame two thick with a doorway in both sides.</summary>
    public sealed class HushHall
    {
        private const int Frame = 2, DoorHeight = 3, MemoryColumn = 13;

        private readonly Area belfry;

        /// <summary>belfry is the whole place with its frame, as in the WorldPlan.</summary>
        public HushHall(Area belfry)
        {
            this.belfry = belfry;
            Inside = new Area(belfry.X + Frame, belfry.Y + Frame, belfry.Width - 2 * Frame, belfry.Height - 2 * Frame);
        }

        public Area Inside { get; }

        /// <summary>The height one stands at, and the middle, where he hangs.</summary>
        public float Floor => Inside.Y;
        public float Middle => Inside.X + Inside.Width / 2f;

        /// <summary>Where his memory lamp stands, on the floor.</summary>
        public Spot Memory => new Spot(Inside.X + MemoryColumn, Inside.Y);

        internal float LeftWall => Inside.X;
        internal float RightWall => Inside.Right + 1;

        /// <summary>He strikes no nearer to a wall than half his width.</summary>
        internal float AtMost(float x) => Math.Max(LeftWall + Hush.Width / 2f, Math.Min(RightWall - Hush.Width / 2f, x));

        /// <summary>Whether the middle of this body is in the hall or in a doorway: then he has not been left.</summary>
        public bool Holds(Body body) => body.X >= belfry.X && body.X < belfry.Right + 1
            && body.Y >= belfry.Y && body.Y < belfry.Top + 1;

        public bool IsInDoorway(Body body) => Holds(body) && (body.X < LeftWall || body.X >= RightWall)
            && body.Y >= Floor && body.Y < Floor + DoorHeight;

        /// <summary>The frame, the ground and the two platforms belong to the place: nobody digs them, with any pick.</summary>
        public bool IsProtected(Spot spot) => belfry.Contains(spot)
            && BelfryDrawing.At(spot.X - belfry.X, spot.Y - belfry.Y) is ('=' or '-');
    }
}
