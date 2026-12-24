namespace Lantern.Rules
{
    /// <summary>Something that has just become a loose Item: its id in LooseItems, and the Spot it falls from.</summary>
    public readonly struct Drop
    {
        public readonly int Id;
        public readonly Spot Spot;

        internal Drop(int id, Spot spot)
        {
            Id = id;
            Spot = spot;
        }
    }
}
