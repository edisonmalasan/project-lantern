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
            FinishWear(asked, where, asked.Bag.Wear(place, seen, where) ? Refusal.None : may ? Refusal.NoRoom : Refusal.Changed);
        }

        private void TakeOff(Asked asked, WearPlace where, Thing seen)
        {
            bool isThere = asked.Bag.IsOpen(where) && asked.Bag.Worn(where) == seen;
            FinishWear(asked, where, asked.Bag.TakeOff(where, seen) ? Refusal.None : isThere ? Refusal.NoRoom : Refusal.Changed);
        }

        private static void HideWear(Asked asked, WearPlace where, bool hidden) =>
            FinishWear(asked, where, asked.Bag.SetHidden(where, hidden) ? Refusal.None : Refusal.Changed);

        // The owner gets the entire character, including hidden gear. Others get only visible changes.
        private static void FinishWear(Asked asked, WearPlace where, Refusal refusal)
        {
            if (where.Kind != WearKind.Accessory || refusal != Refusal.None)
            {
                Finish(asked, refusal);
                return;
            }
            asked.Guest.Who.TakeOwed();
            TellCharacter(asked.Guest);
            TellDone(asked.Guest, asked.Number, refusal);
        }

        private static Thing Visible(Bag bag, WearPlace where) => bag.IsHidden(where) ? null : bag.Worn(where);

        /// <summary>For whoever comes in: what the others wear, as everybody was told last.</summary>
        private void TellWornTo(Guest guest)
        {
            foreach (KeyValuePair<int, Guest> one in guests.Where(one => one.Value != guest).ToList())
                foreach (KeyValuePair<WearPlace, Thing> piece in one.Value.WornTold.ToList())
                    guest.Send(AboutWorn(one.Key, piece.Key, piece.Value));
        }

        // Called after each request as well as on entry and each tick. Taking off the last Coat
        // and wearing it again between ticks must count as two separate exchanges.
        private void TellWorn()
        {
            foreach (KeyValuePair<int, Guest> one in guests.ToList())
            {
                Guest guest = one.Value;
                if (guest.Life == null || guest.WornVersion == guest.Who.Bag.Version
                    && !(guest.FuseUntil > 0 && clock >= guest.FuseUntil))
                    continue;
                Bag bag = guest.Who.Bag;
                guest.WornVersion = bag.Version;
                KeepCoat(guest);
                ObserveBreath(one.Key, guest);
                TellFeet(one.Key, guest);
                foreach (WearPlace where in guest.WornTold.Keys.Union(bag.Gear.Select(piece => piece.Key)).ToList())
                {
                    Thing now = Visible(bag, where);
                    if ((guest.WornTold.TryGetValue(where, out Thing told) ? told : null) == now)
                        continue;
                    if (now == null)
                        guest.WornTold.Remove(where);
                    else
                        guest.WornTold[where] = now;
                    TellEverybody(AboutWorn(one.Key, where, now));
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
