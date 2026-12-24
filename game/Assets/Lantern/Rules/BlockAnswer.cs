namespace Lantern.Rules
{
    /// <summary>What the Host says to a request. Whoever hears it knows what is truly at that Spot, also after a no.</summary>
    public readonly struct BlockAnswer
    {
        /// <summary>The number of the request.</summary>
        public readonly int Number;
        public readonly Spot Spot;
        /// <summary>None means yes: the World has changed, and everybody else must hear of Spot and Truth.</summary>
        public readonly Refusal Refusal;
        /// <summary>What is there now.</summary>
        public readonly Block Truth;
        /// <summary>The Block that was dug out, which becomes the one drop. None after a no or a placing.</summary>
        public readonly BlockKind CameOut;

        public BlockAnswer(int number, Spot spot, Refusal refusal, Block truth, BlockKind cameOut = BlockKind.None)
        {
            Number = number;
            Spot = spot;
            Refusal = refusal;
            Truth = truth;
            CameOut = cameOut;
        }
    }
}
