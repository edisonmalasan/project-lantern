using System;
using System.Linq;

namespace Lantern.Rules
{
    // The Brewing Shelves (docs/sandbox/ticket-brewing-shelf.md): their clock, and what each player may do there.
    public sealed partial class WorldHost
    {
        private readonly ShelfHost shelves;

        // Until when the batches have brewed. Null while nobody plays here: that time counts for nothing, nor does what the
        // clock shows when the World is opened.
        private double? brewedUntil;

        private void Brew()
        {
            if (Players().Count == 0)
                brewedUntil = null;
            else
            {
                shelves.Passes(clock - (brewedUntil ?? clock));
                brewedUntil = clock;
            }
        }

        /// <summary>This player starts a batch on the Shelf that has this Spot: ShelfHost.Start.</summary>
        public Refusal StartsBatch(int player, Spot spot, int recipe) =>
            AtShelf(player, spot, guest => shelves.Start(spot, recipe, guest.Seen.Value, guest.Who.Bag));

        /// <summary>This player gives one Light, and the batch is done. Whoever does it, the bottles wait on the Shelf.</summary>
        public Refusal FinishesBatch(int player, Spot spot) => AtShelf(player, spot, guest =>
        {
            Refusal refusal = shelves.Finish(spot, guest.Life.Light);
            // Last: whoever hears of it may ask for something in the same moment.
            if (refusal == Refusal.None)
                GiveLight(player, -Brewing.LightToFinish);
            return refusal;
        });

        /// <summary>This player takes as many of the bottles that wait there as their bag has room for.</summary>
        public Refusal TakesBottles(int player, Spot spot) =>
            AtShelf(player, spot, guest => shelves.Take(spot, guest.Who.Bag));

        // Only for whoever stands, and near enough to use it now.
        private Refusal AtShelf(int player, Spot spot, Func<Guest, Refusal> does)
        {
            if (!guests.TryGetValue(player, out Guest guest) || guest.Who == null || !guest.Stands || !(guest.Seen is Body seen))
                return Refusal.TooFast;
            if (!(objects[spot] is WorldObject it) || it.Shelf == null)
                return Refusal.NothingThere;
            if (!objects.Reaches(seen, it, Body.Reach))
                return Refusal.TooFar;
            Refusal refusal = does(guest);
            if (refusal == Refusal.None)
                TellBag(guest);
            return refusal;
        }
    }
}
