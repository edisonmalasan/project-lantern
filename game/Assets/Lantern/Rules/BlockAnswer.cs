using System;
using System.Collections.Generic;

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
        /// <summary>The Block that was dug out, for its sound and dust. None after a no or a placing.</summary>
        public readonly BlockKind CameOut;
        /// <summary>Its shape, for a platform is another Item and sounds and falls apart in another way. Full if none.</summary>
        public readonly BlockShape CameOutShape;

        private readonly IReadOnlyList<Drop> drops;

        /// <summary>
        /// Only on the Host, and only if it was given the loose Items: what lies there now. The Block first, unless it gives
        /// nothing, then the objects that lost their hold by it.
        /// </summary>
        public IReadOnlyList<Drop> Drops => drops ?? Array.Empty<Drop>();

        public BlockAnswer(int number, Spot spot, Refusal refusal, Block truth, BlockKind cameOut = BlockKind.None,
            IReadOnlyList<Drop> drops = null, BlockShape cameOutShape = BlockShape.Full)
        {
            Number = number;
            Spot = spot;
            Refusal = refusal;
            Truth = truth;
            CameOut = cameOut;
            CameOutShape = cameOutShape;
            this.drops = drops;
        }
    }
}
