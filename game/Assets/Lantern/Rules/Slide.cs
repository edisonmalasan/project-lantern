using System;

namespace Lantern.Rules
{
    /// <summary>
    /// A body that slides on along the ground, slower and slower, until it stands: a Frost Gulp after its leap. It never slides
    /// into a Block or over an edge. How far it is depends on the time alone, so that every PC with the same Blocks sees the
    /// same. A Rush that ends on ice goes on with these numbers too.
    /// </summary>
    public sealed class Slide
    {
        /// <summary>In Blocks and in seconds. It begins at 8 Blocks a second.</summary>
        public const float Far = 4;
        public const double Takes = 1;
        /// <summary>It hurts for the first so many Blocks.</summary>
        public const float HurtsFor = 2;

        private readonly float width, height, starts;
        // Right is 1, left -1.
        private readonly int way;
        private double since;
        private float gone;
        // Where the last Passes went while it hurt: its middle, from and to.
        private (float From, float To)? swept;

        /// <summary>The row that its feet are in.</summary>
        public int Row { get; }

        public Body Body => new Body(starts + way * gone, Row + height / 2, width, height);

        public bool IsOver { get; private set; }

        /// <summary>lands is the body where it came down.</summary>
        public Slide(Body lands, bool right)
        {
            width = lands.Width;
            height = lands.Height;
            starts = lands.X;
            way = right ? 1 : -1;
            Row = (int)Math.Ceiling(lands.Y - lands.Height / 2 - Body.Touch);
        }

        /// <summary>How far it is after so many seconds, if nothing stops it.</summary>
        public static float GoneAfter(double seconds)
        {
            double part = Math.Max(0, Math.Min(1, seconds / Takes));
            return (float)(Far * part * (2 - part));
        }

        /// <summary>The ground that its front came over, from left to right. Equal if it did not get away.</summary>
        public (float Left, float Right) Under
        {
            get
            {
                float front = starts + way * width / 2, to = front + way * gone;
                return (Math.Min(front, to), Math.Max(front, to));
            }
        }

        public void Passes(World world, double seconds)
        {
            swept = null;
            if (IsOver)
                return;
            since += seconds;
            float before = gone, to = GoneAfter(since);
            while (gone < to)
            {
                float front = starts + way * (gone + width / 2);
                // The column that its front is in or comes to.
                int ahead = way > 0 ? (int)Math.Floor(front + CellCast.Hair) : (int)Math.Ceiling(front - CellCast.Hair) - 1;
                if (!IsFree(world, ahead) || !world[new Spot(ahead, Row - 1)].CarriesFeet)
                {
                    IsOver = true;
                    break;
                }
                gone = Math.Min(to, gone + (way > 0 ? ahead + 1 - front : front - ahead));
            }
            IsOver |= since >= Takes;
            // Where it could not move at all, only the leap hurts.
            if (before < HurtsFor && gone > before)
                swept = (starts + way * before, starts + way * Math.Min(gone, HurtsFor));
        }

        /// <summary>Whether this body was in its way in the last Passes, while it still hurts.</summary>
        public bool Meets(Body other) => swept is (float from, float to)
            && other.Overlaps(Math.Min(from, to) - width / 2, Row, Math.Max(from, to) + width / 2, Row + height);

        private bool IsFree(World world, int column)
        {
            for (int row = Row; row < Row + height - CellCast.Hair; row++)
                if (world[new Spot(column, row)].IsSolid)
                    return false;
            return true;
        }
    }
}
