namespace Lantern.Rules
{
    /// <summary>From how many to how many, both included.</summary>
    public readonly struct Amount
    {
        public readonly int Least, Most;

        public Amount(int least, int most)
        {
            Least = least;
            Most = most;
        }

        public bool Contains(int value) => value >= Least && value <= Most;
        public override string ToString() => Least == Most ? $"{Least}" : $"{Least} to {Most}";
    }
}
