using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>Three soot balls out of the stove.</summary>
    public sealed class NobodyCough : BossStrike
    {
        public NobodyCough(NobodyHouse house) => Warned = Nothing;

        public override IReadOnlyList<DangerStrip> Warned { get; }

        public override IEnumerable<DangerStrip> Hurting(float time) => Nothing;

        protected override IEnumerable<DangerStrip> Breaking(float time) => Nothing;

        public MothFan Fan() => new MothFan(0, 0, 1, 0);
    }

    /// <summary>One Cough for one PC's own player.</summary>
    public sealed class CoughFlight
    {
        public CoughFlight(NobodyCough cough, World world) => Balls = cough.Fan();

        public MothFan Balls { get; }

        public bool Step(Body own, float since, float time, bool stands) => false;
    }
}
