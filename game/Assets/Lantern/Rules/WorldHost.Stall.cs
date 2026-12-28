using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // The counter of the Night's stall (#98, slice 2R-5). No page is open here: each request is looked at by itself.
    public sealed partial class WorldHost
    {
        /// <summary>What the stall sells. Tests can put something else there.</summary>
        public IReadOnlyList<StallGood> StallStock { get; set; } = Stall.Stock;

        private void BuyStall(Asked asked, ItemKind wanted) => Finish(asked, Refusal.NothingThere);
    }
}
