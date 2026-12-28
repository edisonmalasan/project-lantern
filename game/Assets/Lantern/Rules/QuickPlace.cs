namespace Lantern.Rules
{
    /// <summary>One place of the quick bar, as the screen draws it.</summary>
    public readonly struct QuickPlace
    {
        /// <summary>None: the place is empty. In the first place it is the tool that comes out for what is aimed at.</summary>
        public readonly ItemKind Kind;
        public readonly int Count;
        /// <summary>It is the one in the hand.</summary>
        public readonly bool IsChosen;
        public readonly bool IsFavourite;
        /// <summary>The Host was asked for something that may change it, and has not answered yet.</summary>
        public readonly bool IsMoving;

        internal QuickPlace(ItemKind kind, int count, bool isChosen, bool isFavourite, bool isMoving)
        {
            Kind = kind;
            Count = count;
            IsChosen = isChosen;
            IsFavourite = isFavourite;
            IsMoving = isMoving;
        }
    }
}
