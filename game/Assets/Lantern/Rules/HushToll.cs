using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Old Hush's rings. They pass through every Block, so nothing here asks for the World: a ring hurts inside the ground
    /// and in a doorway as in the air. One dashes through it, or stands in its gap.
    /// </summary>
    public sealed class HushToll
    {
        private readonly float[] gaps;

        /// <summary>One ring for each gap. A gap is told by the direction of its middle in degrees: 0 is right, -90 down.</summary>
        public HushToll(HushHall hall, IEnumerable<float> gaps)
        {
            this.gaps = gaps.ToArray();
            X = hall.Middle;
            Y = hall.Floor + Hush.HangHeight + Hush.Height / 2f;
        }

        public int Rings => gaps.Length;

        /// <summary>The middle of every ring.</summary>
        public float X { get; }
        public float Y { get; }

        /// <summary>When the last ring is gone, from the start of the warning.</summary>
        public float Length => Hush.TollWarning + (Rings - 1) * Hush.RingSpacing + Hush.RingReach / Hush.RingSpeed;

        /// <summary>How big a ring is now, or null while it is not out.</summary>
        public float? Radius(int ring, float time)
        {
            float radius = Hush.RingSpeed * (time - Hush.TollWarning - ring * Hush.RingSpacing);
            return radius >= 0 && radius <= Hush.RingReach ? radius : (float?)null;
        }

        public bool IsInGap(int ring, float degrees) =>
            Math.Abs(Math.IEEERemainder(degrees - gaps[ring], 360)) <= Hush.GapDegrees / 2;

        /// <summary>Whether this ring touches this body now. It is in the gap when its middle is.</summary>
        public bool Meets(int ring, float time, Body body)
        {
            if (!(Radius(ring, time) is float radius))
                return false;
            float across = body.X - X, up = body.Y - Y, halfWide = body.Width / 2f, halfHigh = body.Height / 2f;
            double nearest = Far(Math.Max(Math.Abs(across) - halfWide, 0), Math.Max(Math.Abs(up) - halfHigh, 0));
            double furthest = Far(Math.Abs(across) + halfWide, Math.Abs(up) + halfHigh);
            return nearest <= radius + Hush.RingThickness / 2 && furthest >= radius - Hush.RingThickness / 2
                && !IsInGap(ring, (float)(Math.Atan2(up, across) * 180 / Math.PI));
        }

        private static double Far(float across, float up) => Math.Sqrt(across * across + up * up);
    }
}
