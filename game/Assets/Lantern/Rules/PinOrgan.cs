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

    public readonly struct PinEvent
    {
        public readonly PinNews News;
        public readonly int Pin;

        public PinEvent(PinNews news, int pin = 0)
        {
            News = news;
            Pin = pin;
        }
    }

    public sealed class PinOrgan
    {
        public readonly Spot At;
        public readonly bool FacesRight;

        public PinOrgan(Spot at, bool facesRight)
        {
            At = at;
            FacesRight = facesRight;
        }

        public PinPhase Phase => PinPhase.Idle;

        public IReadOnlyList<PinEvent> Passes(World world, double seconds, IReadOnlyList<TrapBody> bodies) =>
            Array.Empty<PinEvent>();
    }
}
