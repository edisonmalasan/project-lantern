using System;

namespace Lantern.Rules
{
    /// <summary>
    /// One big boot of The Other Boot: the shadow that waits, or the boot on its way down. Where it is the sole hits, and the
    /// shadow shows no more and no less.
    /// </summary>
    public readonly struct BootShadow : IEquatable<BootShadow>
    {
        /// <summary>The last kick that counted for it, and how many did: 1 to OtherBoot.Most.</summary>
        public readonly int Use, Count;
        /// <summary>The sides of the sole, where it starts from and where it lands.</summary>
        public readonly float Left, Right, Top, Landing;
        /// <summary>When it leaves the ceiling, by the Host's clock.</summary>
        public readonly double Leaves;

        internal BootShadow(int use, int count, float left, float right, float top, float landing, double leaves)
        {
            Use = use;
            Count = count;
            Left = left;
            Right = right;
            Top = top;
            Landing = landing;
            Leaves = leaves;
        }

        /// <summary>How high the sole is then.</summary>
        public float HeightAt(double now) =>
            Top - (Top - Landing) * (float)Math.Max(0, Math.Min(1, (now - Leaves) / OtherBoot.Falls));

        public bool Equals(BootShadow other) => (Use, Count, Left, Right, Top, Landing, Leaves)
            == (other.Use, other.Count, other.Left, other.Right, other.Top, other.Landing, other.Leaves);

        public override bool Equals(object other) => other is BootShadow shadow && Equals(shadow);
        public override int GetHashCode() => (Use, Count, Left, Right, Top, Landing, Leaves).GetHashCode();
        public override string ToString() => $"{Use}: {Count} from {Left} to {Right}, {Top} down to {Landing} at {Leaves}";
    }

    /// <summary>The big boots of one player: at most one waits and one falls. The Host and the guess of its player's PC follow the same rules.</summary>
    public readonly struct Boots : IEquatable<Boots>
    {
        // Times are sums of broken numbers: this near is the same moment.
        private const double Same = 1e-6;

        /// <summary>The last kick that this knows of, also if nothing came of it.</summary>
        public readonly int LastUse;
        public readonly BootShadow? Waiting, Falling;

        internal Boots(int lastUse, BootShadow? waiting, BootShadow? falling)
        {
            LastUse = lastUse;
            Waiting = waiting;
            Falling = falling;
        }

        public bool AreNone => Waiting == null && Falling == null;

        /// <summary>The same, and what is due has left the ceiling: at its own time, however late that is seen.</summary>
        internal Boots Released(double now)
        {
            BootShadow? waiting = Waiting, falling = Falling;
            // The one before is always down by then: a fall is shorter than the wait.
            if (waiting is BootShadow leaves && now >= leaves.Leaves - Same)
            {
                falling = waiting;
                waiting = null;
            }
            return new Boots(LastUse, waiting, falling);
        }

        /// <summary>What has become of them by then. Each falls from its own time on, however late somebody looks.</summary>
        internal Boots At(double now)
        {
            Boots released = Released(now);
            BootShadow? falling = released.Falling;
            if (falling is BootShadow falls && now >= falls.Leaves + OtherBoot.Falls - Same)
                falling = null;
            return new Boots(LastUse, released.Waiting, falling);
        }

        /// <summary>One more kick at that time. shadow: what so many kicks throw there, or null if there is no room for any.</summary>
        internal Boots Kicked(int use, double now, Func<int, BootShadow?> shadow)
        {
            Boots before = At(now);
            int count = before.Waiting is BootShadow waits ? Math.Min(OtherBoot.Most, waits.Count + 1) : 1;
            return new Boots(use, shadow(count), before.Falling);
        }

        public bool Equals(Boots other) => LastUse == other.LastUse && Nullable.Equals(Waiting, other.Waiting) && Nullable.Equals(Falling, other.Falling);
        public override bool Equals(object other) => other is Boots boots && Equals(boots);
        public override int GetHashCode() => (LastUse, Waiting, Falling).GetHashCode();
        public override string ToString() => $"after {LastUse}: waits {Waiting}, falls {Falling}";
    }
}
