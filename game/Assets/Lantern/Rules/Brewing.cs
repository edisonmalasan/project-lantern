using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>What a batch on a Brewing Shelf takes: docs/sandbox/ticket-brewing-shelf.md.</summary>
    public static class Brewing
    {
        /// <summary>So long a batch brews, in seconds of play.</summary>
        public const double Seconds = 60;

        /// <summary>For so much Light it is done at once.</summary>
        public const int LightToFinish = 1;

        /// <summary>
        /// All that anybody sells, for one of each. What costs Claim tickets counts as no coins, for they are not bought.
        /// </summary>
        public static IEnumerable<(ResidentKind Seller, ItemKind Kind, int Coins)> OnSale =>
            Prices.Sold.Select(offer => (offer.Seller, offer.Thing.Kind, offer.Coins))
                .Concat(Stall.Stock.Where(good => good.IsOnSale).Select(good => (ResidentKind.None, good.Kind, 0)));

        /// <summary>
        /// The fewest coins for which all of these can be bought, each from whoever asks least. Null if something is
        /// not sold. Two bottles bring more than what goes into them, so a test holds this against what they bring.
        /// </summary>
        public static int? CheapestToBuy(IEnumerable<ItemCount> things, IEnumerable<(ResidentKind Seller, ItemKind Kind, int Coins)> offers)
        {
            if (things == null)
                throw new ArgumentNullException(nameof(things));
            ILookup<ItemKind, int> asked = (offers ?? throw new ArgumentNullException(nameof(offers))).ToLookup(offer => offer.Kind, offer => offer.Coins);
            int all = 0;
            foreach (ItemCount thing in things)
            {
                if (!asked.Contains(thing.Kind))
                    return null;
                all += thing.Count * asked[thing.Kind].Min();
            }
            return all;
        }
    }
}
