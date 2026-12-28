namespace Lantern.Rules
{
    /// <summary>The hiding wait belongs to one Helper. The owner's starting point stays fixed through small steps.</summary>
    internal sealed class ColdNose
    {
        public Spot? Mouth;
        public Spot Bottom;
        public int Mob;
        public bool Holding;
        public double Since;

        private const double Wait = 2;
        private const float Still = 0.5f;
        private Body? start;
        private double since;
        public double? HiddenSince { get; private set; }

        public void Observe(Body owner, double now, bool jumped = false)
        {
            if (!jumped && start is Body at && owner.IsWithin(Still, at.X, at.Y))
                return;
            start = owner;
            since = now;
            HiddenSince = null;
        }

        public void Reset()
        {
            HiddenSince = null;
            start = null;
        }

        public void Hide(double now)
        {
            if (now >= since + Wait)
                HiddenSince ??= now;
        }
    }
}
