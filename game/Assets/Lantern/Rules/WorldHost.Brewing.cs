using System;
using System.IO;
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
                if (brewedUntil == null)
                    shelves.Resume(clock);
                shelves.Passes(clock - (brewedUntil ?? clock));
                brewedUntil = clock;
            }
        }

        /// <summary>This player starts a batch on the Shelf that has this Spot: ShelfHost.Start.</summary>
        public Refusal StartsBatch(int player, Spot spot, int recipe) =>
            AtShelf(player, spot, guest =>
            {
                Body latest = guest.Seen.Value;
                var before = objects.ChestsForBrewing(latest).ToDictionary(chest => chest, chest => chest.Version);
                Refusal result = shelves.Start(spot, recipe, latest, guest.Who.Bag);
                if (result == Refusal.None)
                {
                    var changed = before.Where(one => one.Key.Version != one.Value).Select(one => one.Key).ToHashSet();
                    Chunk shelf = Chunk.Of(objects[spot].Spot);
                    if (changed.Count != 0)
                        foreach (Chunk chunk in objects.All.Where(it => changed.Contains(it.Chest)).Select(it => Chunk.Of(it.Spot)).Distinct().ToList())
                            if (chunk != shelf)
                                TellObjects(chunk);
                }
                return result;
            });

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

        private Action<Asked> ReadShelf(BinaryReader reader)
        {
            Spot spot = Messages.ReadSpot(reader);
            int number = Messages.ReadShelfNumber(reader);
            var action = (ShelfAction)reader.ReadByte();
            if (action < ShelfAction.Start || action > ShelfAction.Take)
                throw new InvalidDataException("Unknown Shelf action.");
            int recipe = action == ShelfAction.Start ? reader.ReadInt32() : 0;
            return asked => UseShelf(asked, spot, number, action, recipe);
        }

        // A tool may name either half. Other requests always name the foot.
        private void UseShelf(Asked asked, Spot spot, int number, ShelfAction? action, int recipe = 0)
        {
            WorldObject it = objects[spot];
            if (it == null)
                Finish(asked, Refusal.NothingThere);
            else if (it.Shelf?.Number != number || action != null && it.Spot != spot)
                Finish(asked, Refusal.Changed);
            else if (asked.IsFarFromThere || !objects.Reaches(asked.There, it, Body.Reach)
                || asked.Guest.Seen is not Body latest || !objects.Reaches(latest, it, Body.Reach))
                Finish(asked, Refusal.TooFar);
            else if (action == null)
                UseObject(asked, ObjectRequest.Take(asked.Number, spot, asked.There.X, asked.There.Y, it.Kind));
            else
            {
                Refusal result = action switch
                {
                    ShelfAction.Start => StartsBatch(asked.Player, spot, recipe),
                    ShelfAction.Finish => FinishesBatch(asked.Player, spot),
                    _ => TakesBottles(asked.Player, spot)
                };
                TellDone(asked.Guest, asked.Number, result);
            }
        }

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
            {
                TellObjects(Chunk.Of(it.Spot));
                TellBag(guest);
            }
            return refusal;
        }
    }
}
