using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// A piece of danger with upright sides, and a bottom and a top that may slant as the ground does. It is drawn and it
    /// hurts as it is, inside the ground too.
    /// </summary>
    public readonly struct DangerStrip
    {
        public readonly float Left, Right, BottomLeft, BottomRight, TopLeft, TopRight;

        internal DangerStrip(float left, float right, float bottomLeft, float bottomRight, float topLeft, float topRight)
        {
            Left = left;
            Right = right;
            BottomLeft = bottomLeft;
            BottomRight = bottomRight;
            TopLeft = topLeft;
            TopRight = topRight;
        }

        public float BottomAt(float x) => At(x, BottomLeft, BottomRight);
        public float TopAt(float x) => At(x, TopLeft, TopRight);

        public bool Meets(Body body)
        {
            float from = Math.Max(Left, body.X - body.Width / 2f), to = Math.Min(Right, body.X + body.Width / 2f);
            return from < to
                && Math.Max(TopAt(from), TopAt(to)) > body.Y - body.Height / 2f
                && Math.Min(BottomAt(from), BottomAt(to)) < body.Y + body.Height / 2f;
        }

        /// <summary>By more than a hair.</summary>
        internal bool Meets(Spot spot) => Meets(new Body(spot.X + 0.5f, spot.Y + 0.5f, 1 - 2 * Body.Touch, 1 - 2 * Body.Touch));

        /// <summary>To the nearest upright line of it; on a slant that is a little more than the shortest way.</summary>
        internal float DistanceTo(float x, float y)
        {
            float near = Math.Max(Left, Math.Min(Right, x));
            float across = x - near, up = y - Math.Max(BottomAt(near), Math.Min(TopAt(near), y));
            return (float)Math.Sqrt(across * across + up * up);
        }

        /// <summary>What of these lies between two upright lines.</summary>
        internal static IEnumerable<DangerStrip> Cut(IEnumerable<DangerStrip> strips, float from, float to)
        {
            foreach (DangerStrip strip in strips)
            {
                float left = Math.Max(strip.Left, from), right = Math.Min(strip.Right, to);
                if (left < right)
                    yield return new DangerStrip(left, right, strip.BottomAt(left), strip.BottomAt(right), strip.TopAt(left), strip.TopAt(right));
            }
        }

        /// <summary>What of these lies between two heights.</summary>
        internal static IEnumerable<DangerStrip> Between(IEnumerable<DangerStrip> strips, float bottom, float top)
        {
            foreach (DangerStrip strip in strips)
                if (Math.Max(strip.TopLeft, strip.TopRight) > bottom && Math.Min(strip.BottomLeft, strip.BottomRight) < top)
                    yield return new DangerStrip(strip.Left, strip.Right,
                        Math.Min(top, Math.Max(bottom, strip.BottomLeft)), Math.Min(top, Math.Max(bottom, strip.BottomRight)),
                        Math.Max(bottom, Math.Min(top, strip.TopLeft)), Math.Max(bottom, Math.Min(top, strip.TopRight)));
        }

        private float At(float x, float left, float right) =>
            left == right ? left : left + (right - left) * (x - Left) / (Right - Left);
    }
}
