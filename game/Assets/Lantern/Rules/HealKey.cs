namespace Lantern.Rules
{
    /// <summary>
    /// The Heal button of the player at this PC, for healing and for passing Light to a friend alike. After a Big Spark it
    /// begins neither until it was let go and pressed again: else what is left of the Light would go into one.
    /// </summary>
    public sealed class HealKey
    {
        private bool isSpent;

        public bool IsHeld { get; private set; }

        /// <summary>Whether a heal may begin, or go on.</summary>
        public bool MayHeal => IsHeld && !isSpent;

        /// <summary>Call it in every picture, before anything is asked of the Hand.</summary>
        public void Read(bool isDown)
        {
            IsHeld = isDown;
            isSpent &= isDown;
        }

        /// <summary>The Hand said HandEventKind.EndsHeal.</summary>
        public void Spend() => isSpent = IsHeld;
    }
}
