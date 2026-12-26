using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum PinPhase : byte
    {
        Idle,
        Warning,
        Firing,
        Resetting
    }

    public enum PinNews : byte
    {
        Warns,
        Fires,
        Hits,
        Stops
    }

    /// <summary>Something that a Pin organ did in a step.</summary>
    public readonly struct PinEvent
    {
        public readonly PinNews News;
        /// <summary>Which of its pins, from 0. Not for Warns.</summary>
        public readonly int Pin;
        /// <summary>For Fires and Stops: where the pin's tip is then, across the World.</summary>
        public readonly float X;
        /// <summary>For Hits: whom, and what it takes, after Armour.</summary>
        public readonly Guid Who;
        public readonly int Damage;

        public PinEvent(PinNews news, int pin = 0, float x = 0, Guid who = default, int damage = 0)
        {
            News = news;
            Pin = pin;
            X = x;
            Who = who;
            Damage = damage;
        }
    }

    /// <summary>
    /// The Pin organ (docs/sandbox/step-3-numbers.md, 3C), only on the Host. Whoever enters the two cells ahead of it turns
    /// its red key. It changes nothing in the World and takes no health itself: it says what happened.
    /// </summary>
    public sealed class PinOrgan
    {
        /// <summary>How far ahead of the muzzle it notices, in Blocks.</summary>
        public const float Senses = 2;

        // So much over the edge of a cell or a body is not in it, as for a shot.
        private const double Hair = CellCast.Hair;

        public readonly Spot At;
        public readonly bool FacesRight;
        private PinPhase phase;

        public PinOrgan(Spot at, bool facesRight)
        {
            At = at;
            FacesRight = facesRight;
        }

        public PinPhase Phase => phase;

        /// <summary>Where the tip of this pin is across the World while it is in the air, else null.</summary>
        public float? PinAt(int pin) => null;

        /// <summary>
        /// Call it in every step with all that is near, with where each was at the step before. Somebody who has just
        /// appeared or was put somewhere was there all along: give the same place twice.
        /// </summary>
        public IReadOnlyList<PinEvent> Passes(World world, double seconds, IReadOnlyList<TrapBody> bodies)
        {
            var news = new List<PinEvent>();
            if (phase == PinPhase.Idle && SetsOff(bodies))
            {
                phase = PinPhase.Warning;
                news.Add(new PinEvent(PinNews.Warns));
            }
            return news;
        }

        // Coming in counts, being there does not.
        private bool SetsOff(IReadOnlyList<TrapBody> bodies)
        {
            foreach (TrapBody body in bodies)
            {
                if (body.Kind == TrapBodyKind.Ghost || body.Kind == TrapBodyKind.SmallAnimal)
                    continue;
                InLane from = Lane(body.From), to = Lane(body.To);
                if (!Meets(from, from, 0, 0, Senses, Senses, -Hair, out _)
                    && Meets(from, to, 0, 0, Senses, Senses, -Hair, out _))
                    return true;
            }
            return false;
        }

        // A body as the pins see it: how far from the muzzle its near and far side are, and how high it is.
        private readonly struct InLane
        {
            public readonly double Near, Far, Bottom, Top;

            public InLane(double near, double far, double bottom, double top)
            {
                Near = near;
                Far = far;
                Bottom = bottom;
                Top = top;
            }

            public static InLane Between(InLane a, InLane b, double part) => new InLane(a.Near + (b.Near - a.Near) * part,
                a.Far + (b.Far - a.Far) * part, a.Bottom + (b.Bottom - a.Bottom) * part, a.Top + (b.Top - a.Top) * part);
        }

        private InLane Lane(Body body)
        {
            double left = body.X - body.Width / 2.0, right = body.X + body.Width / 2.0;
            double muzzle = At.X + (FacesRight ? 1 : 0);
            return new InLane(FacesRight ? left - muzzle : muzzle - right, FacesRight ? right - muzzle : muzzle - left,
                body.Y - body.Height / 2.0, body.Y + body.Height / 2.0);
        }

        // Whether a body that goes straight from the one place to the other comes into the row of the pins, between two
        // distances from the muzzle, which may move too. part says how far along its way that first was, from 0 to 1.
        // nearest: how far past the higher distance its near side may still be.
        private bool Meets(InLane from, InLane to, double startLow, double endLow, double startHigh, double endHigh,
            double nearest, out double part)
        {
            double first = 0, last = 1;
            Narrow(from.Near - startHigh - nearest, to.Near - endHigh - nearest, ref first, ref last);
            Narrow(startLow - from.Far + Hair, endLow - to.Far + Hair, ref first, ref last);
            Narrow(from.Bottom - (At.Y + 1) + Hair, to.Bottom - (At.Y + 1) + Hair, ref first, ref last);
            Narrow(At.Y - from.Top + Hair, At.Y - to.Top + Hair, ref first, ref last);
            part = first;
            return first <= last;
        }

        // Keeps of the way the part where a number that changes evenly, from the one to the other, is 0 or less.
        private static void Narrow(double start, double end, ref double first, ref double last)
        {
            if (start > 0 && end > 0)
                last = -1;
            else if (start > 0)
                first = Math.Max(first, start / (start - end));
            else if (end > 0)
                last = Math.Min(last, start / (start - end));
        }
    }
}
