using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // The counter of the Night's stall (#98, slice 2R-5). No page is open here: each request is looked at by itself.
    public sealed partial class WorldHost
    {
        /// <summary>What the stall sells. Tests can put something else there.</summary>
        public IReadOnlyList<StallGood> StallStock { get; set; } = Stall.Stock;

        private void BuyStall(Asked asked, ItemKind wanted) =>
            Finish(asked, asked.IsTooFast ? Refusal.TooFast : SellAtTheStall(asked, wanted));

        // The tickets, the thing and its count of bad luck change in one step, or nothing does.
        private Refusal SellAtTheStall(Asked asked, ItemKind wanted)
        {
            if (night.Phase != NightPhase.Open || !(stallPlot is Area plot))
                return Refusal.ShopShut;
            if (asked.IsFarFromThere || !Stall.IsNear(plot, asked.There))
                return Refusal.TooFar;
            if (asked.Guest.Life.HealsAt.HasValue)
                return Refusal.NotYet;
            StallGood good = StallStock.FirstOrDefault(one => one.IsOnSale && one.Kind == wanted);
            if (!good.IsOnSale)
                return Refusal.NotForSale;
            SavedCharacter who = asked.Guest.Who;
            if (who.Bag.CountOf(ItemKind.ClaimTicket) < good.Tickets)
                return Refusal.TooFewTickets;

            // With a copy first: the tickets that are paid may make the room. What is bought is never owed.
            var bought = new Stack(good.Kind, 1);
            Bag after = who.Bag.Copy();
            after.Pay(ItemKind.ClaimTicket, good.Tickets);
            if (!after.Add(bought).IsNothing)
                return Refusal.NoRoom;
            who.Bag.Pay(ItemKind.ClaimTicket, good.Tickets);
            who.Bag.Add(bought);
            who.Finds.BadLuck.Forget(Counter.Mob(good.Kind));
            Paid(asked.Guest);
            return Refusal.None;
        }
    }
}
