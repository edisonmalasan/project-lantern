using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // What everybody wears, for everybody to see (#76). Their whole bag is told to nobody else.
    public sealed partial class WorldHost
    {
        private void Wear(Asked asked, int place, Thing seen, WearPlace where)
        {
            bool may = asked.Bag.MayWear(place, seen, where);
            Finish(asked, asked.Bag.Wear(place, seen, where) ? Refusal.None : may ? Refusal.NoRoom : Refusal.Changed);
        }

        private void TakeOff(Asked asked, WearPlace where, Thing seen)
        {
            bool isThere = asked.Bag.Worn(where) == seen;
            Finish(asked, asked.Bag.TakeOff(where, seen) ? Refusal.None : isThere ? Refusal.NoRoom : Refusal.Changed);
        }

        /// <summary>For whoever comes in: what the others wear, as everybody was told last.</summary>
        private void TellWornTo(Guest guest)
        {
            foreach (KeyValuePair<int, Guest> one in guests.Where(one => one.Value != guest).ToList())
                foreach (KeyValuePair<WearPlace, Thing> piece in one.Value.WornTold.ToList())
                {
                    if (!IsHere(guest))
                        return;
                    if (!IsHere(one.Value))
                        break;
                    guest.Send(AboutWorn(one.Key, piece.Key, piece.Value));
                }
        }

        // Whoever is lost while something is sent is forgotten by everybody at once: nothing more may be told of them.
        private bool IsHere(Guest guest) => guests.ContainsValue(guest);

        // Of whom anything has changed.
        private void TellWorn()
        {
            foreach (KeyValuePair<int, Guest> one in guests.ToList())
            {
                Guest guest = one.Value;
                if (guest.Life == null || guest.WornVersion == guest.Who.Bag.Version)
                    continue;
                Bag bag = guest.Who.Bag;
                guest.WornVersion = bag.Version;
                foreach (WearPlace where in guest.WornTold.Keys.Union(bag.Gear.Select(piece => piece.Key)).ToList())
                {
                    Thing now = bag.Worn(where);
                    if (guest.WornTold.TryGetValue(where, out Thing told) && told == now)
                        continue;
                    if (now == null)
                        guest.WornTold.Remove(where);
                    else
                        guest.WornTold[where] = now;
                    byte[] message = AboutWorn(one.Key, where, now);
                    foreach (Guest friend in Everybody())
                        if (IsHere(guest))
                            friend.Send(message);
                }
            }
        }

        // null: nothing is worn there any more.
        private static byte[] AboutWorn(int player, WearPlace where, Thing thing) => Messages.Write(MessageKind.Worn, writer =>
        {
            writer.Write(player);
            Messages.Write(writer, where);
            Messages.WriteSeen(writer, thing);
        });
    }
}
