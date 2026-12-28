using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>What a batch on a Brewing Shelf takes: docs/sandbox/ticket-brewing-shelf.md.</summary>
    public static class Brewing
    {
        /// <summary>So long a batch brews, in seconds of play.</summary>
        public const double Seconds = 0;

        /// <summary>For so much Light it is done at once.</summary>
        public const int LightToFinish = 0;

        public static IEnumerable<(ResidentKind Seller, ItemKind Kind, int Coins)> OnSale => throw new NotImplementedException();

        public static int? CheapestToBuy(IEnumerable<ItemCount> things, IEnumerable<(ResidentKind Seller, ItemKind Kind, int Coins)> offers) =>
            throw new NotImplementedException();
    }
}
