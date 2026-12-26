using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>A trap as this PC knows it.</summary>
    public sealed class TrapSeen
    {
        public int Number => 0;
        public TrapKind Kind => default;
        public Spot At => default;
        public Spot End => default;
        public bool FacesRight => false;
        public PinPhase Phase => default;
        public double Began => 0;
        public int Stopped => 0;
    }

    public sealed partial class WorldGuest
    {
        public IReadOnlyDictionary<int, TrapSeen> Traps { get; } = new Dictionary<int, TrapSeen>();

        public IReadOnlyList<(HurtBy By, double Struck)> SweepTraps(Body was, Body now, double before, double time) =>
            Array.Empty<(HurtBy, double)>();

        public void CrossLine(int thread, Body from, Body to) { }
    }
}
