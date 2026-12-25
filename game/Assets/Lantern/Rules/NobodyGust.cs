using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed class NobodyGust : BossStrike
    {
        public override IReadOnlyList<DangerStrip> Warned => Nothing;

        public float LeftAt(float time) => 0;

        public override IEnumerable<DangerStrip> Hurting(float time) => Nothing;

        protected override IEnumerable<DangerStrip> Breaking(float time) => Nothing;
    }

    public sealed class GustRide
    {
        public GustRide(NobodyGust gust)
        {
        }

        public (Body At, bool IsHit) Step(Body own, float since, float time, bool jumps, bool stands) => (own, false);
    }
}
