using System;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // Crumb and Peg (#94, #99). The Host decides everything, for its own player too.
    public sealed partial class WorldHost
    {
        // From the middle of the player to the middle of the Resident.
        private const float CounterReach = 3;
        private const float LeaveCounter = 5;

        private readonly WorldShop shop;

        /// <summary>
        /// Where a Resident can trade now. Tests can stand a shopkeeper at a chosen place.
        /// </summary>
        public Func<ResidentKind, Body?> Counters { get; set; }

        private Body? ResidentCounter(ResidentKind with)
        {
            // The last completed step is where a walk interrupted by a customer stops.
            if (!residents.All.TryGetValue(with, out ResidentState it) || !IsAwake(it)
                || walks.TryGetValue(with, out Walk walk) && walk.HeldBy.HasValue
                || !ResidentWays.Stands(world, it.Feet))
                return null;
            return new Body(it.Feet.X + 0.5f, it.Feet.Y + 1, 1, 2);
        }

        // Open shops belong to the current connections. Disconnecting removes the customer too.
        private bool IsBusy(ResidentKind with) =>
            guests.Values.Any(guest => guest.ShopIsOpen && guest.ShopWith == with);

        // What the rest of a Shop request asks for, and whether it is to close, which anybody may at any time.
        private (Action<Asked>, bool Closes) ReadShop(BinaryReader r)
        {
            var wish = (ShopWish)r.ReadByte();
            Func<Asked, Refusal> does;
            switch (wish)
            {
                case ShopWish.Open:
                {
                    var with = (ResidentKind)Messages.ReadUpTo(r, (int)ResidentKind.Peg);
                    if (with == ResidentKind.None)
                        throw new InvalidDataException("Nobody has no shop.");
                    does = asked => OpenShop(asked, with);
                    break;
                }
                case ShopWish.Buy:
                {
                    Thing thing = Messages.ReadThing(r);
                    does = asked => Buy(asked, thing);
                    break;
                }
                case ShopWish.Sell:
                {
                    int place = r.ReadByte();
                    Thing saw = Messages.ReadThing(r);
                    int count = r.ReadUInt16();
                    does = asked => Sell(asked, place, saw, count);
                    break;
                }
                case ShopWish.Swap:
                {
                    int place = r.ReadByte();
                    Thing saw = Messages.ReadThing(r);
                    ItemKind wanted = Item.Of((ItemKind)r.ReadUInt16()).Kind;
                    does = asked => Swap(asked, place, saw, wanted);
                    break;
                }
                case ShopWish.TakeBack:
                {
                    int number = r.ReadInt32();
                    int count = r.ReadUInt16();
                    does = asked => TakeBack(asked.Guest, number, count);
                    break;
                }
                case ShopWish.Close:
                    does = CloseShop;
                    break;
                default:
                    throw new InvalidDataException("A shop cannot be asked that.");
            }
            return (asked => AtTheCounter(asked, does), wish == ShopWish.Close);
        }

        // Whatever comes of it, they hear how their shop is now, before the answer.
        private void AtTheCounter(Asked asked, Func<Asked, Refusal> does)
        {
            // A push or pull can arrive between the last Tick and this request.
            CheckCounter(asked.Guest);
            Refusal refusal = asked.IsTooFast ? Refusal.TooFast : does(asked);
            TellCounter(asked.Guest);
            Finish(asked, refusal);
        }

        private Refusal OpenShop(Asked asked, ResidentKind with)
        {
            // The request may have been in reach, but a pull since then can already have shut the shop.
            if (!(Counters(with) is Body there) || asked.IsFarFromThere || !asked.There.IsWithin(CounterReach, there.X, there.Y)
                || HasLeftCounter(asked.Guest, there))
                return Refusal.TooFar;
            if (asked.Guest.Life.HealsAt.HasValue)
                return Refusal.NotYet;
            // Only a successful switch closes the old shop and starts its return time.
            if (asked.Guest.ShopWith != with)
                CloseShop(asked);
            asked.Guest.ShopIsOpen = true;
            asked.Guest.ShopWith = with;
            if (walks.TryGetValue(with, out Walk walk))
                walk.ReadingSince = null;
            asked.Guest.ShopWhy = ShopClosed.None;
            if (with == ResidentKind.Crumb)
            {
                asked.Guest.KeepSalesUntil = null;
            }
            return Refusal.None;
        }

        private Refusal CloseShop(Asked asked)
        {
            Shut(asked.Guest, ShopClosed.Chose);
            return Refusal.None;
        }

        // Only closing Crumb's shop starts the minute. Visits to Peg leave it running.
        private bool Shut(Guest guest, ShopClosed why)
        {
            if (!guest.ShopIsOpen)
                return false;
            guest.ShopIsOpen = false;
            guest.ShopWhy = why;
            if (guest.ShopWith == ResidentKind.Crumb)
                guest.KeepSalesUntil = clock + ShopNow.KeptSeconds;
            return true;
        }

        /// <summary>A Resident was hurt, fell or was sent home. Each customer keeps their own sales.</summary>
        public void CloseShops(ResidentKind with, ShopClosed why)
        {
            if (why != ShopClosed.ResidentHit && why != ShopClosed.SentHome)
                throw new ArgumentOutOfRangeException(nameof(why));
            CloseShops(with, why, null);
        }

        // When a check finds the counter empty, its caller already owes one customer a Counter.
        private void CloseShops(ResidentKind with, ShopClosed why, Guest answering)
        {
            foreach (Guest guest in Everybody())
                if (guest.ShopWith == with && Shut(guest, why) && guest != answering)
                    TellCounter(guest);
        }

        private static bool HasLeftCounter(Guest guest, Body there) =>
            guest.Seen is Body here && !here.IsWithin(LeaveCounter, there.X, there.Y);

        private bool CheckCounter(Guest guest)
        {
            if (guest.KeepSalesUntil is double until && clock > until)
            {
                guest.Sold.Rows.Clear();
                guest.KeepSalesUntil = null;
            }
            if (guest.ShopIsOpen)
            {
                if (Counters(guest.ShopWith) is Body there)
                    return HasLeftCounter(guest, there) && Shut(guest, ShopClosed.Away);
                CloseShops(guest.ShopWith, ShopClosed.Away, guest);
                return true;
            }
            return false;
        }

        // AtTheCounter has just checked the live Resident, also between ticks.
        private static Refusal CanTrade(Guest guest) => guest.ShopIsOpen ? Refusal.None : Refusal.ShopShut;

        // Coins, the thing and the count of the day change in one step.
        private Refusal Buy(Asked asked, Thing thing)
        {
            Guest guest = asked.Guest;
            Refusal why = CanTrade(guest);
            if (why != Refusal.None)
                return why;
            Offer offer = Prices.Asks(guest.ShopWith, thing);
            if (offer == null)
                return Refusal.NotForSale;
            SavedCharacter who = guest.Who;
            if (offer.PerDay > 0 && shop.Bought(who.Id, thing.Kind, rooms.Day) >= offer.PerDay)
                return Refusal.SoldOut;
            if (who.Coins < offer.Coins)
                return Refusal.TooFewCoins;
            // One fits or it does not, and then nothing has changed. What is bought is never owed.
            if (!who.Bag.Add(new Stack(offer.Thing, 1)).IsNothing)
                return Refusal.NoRoom;
            who.Coins -= offer.Coins;
            if (offer.Thing.Kind == ItemKind.PaintPot)
                GivePaintTools(who);
            if (offer.PerDay > 0)
                shop.Buys(who.Id, thing.Kind, rooms.Day);
            Paid(guest);
            return Refusal.None;
        }

        // Only Crumb takes things. A sale and a swap both name the exact pile the player saw.
        private Refusal OfferToCrumb(Asked asked, int place, Thing seen)
        {
            Refusal why = CanTrade(asked.Guest);
            if (why != Refusal.None)
                return why;
            if (asked.Guest.ShopWith != ResidentKind.Crumb)
                return Refusal.NotForSale;
            if (!asked.Bag.Holds(place, seen))
                return Refusal.Changed;
            return Refusal.None;
        }

        private Refusal Swap(Asked asked, int place, Thing seen, ItemKind wanted)
        {
            Refusal why = OfferToCrumb(asked, place, seen);
            if (why != Refusal.None)
                return why;

            const int cost = 3;
            Bag bag = asked.Bag;
            var one = new Stack(wanted, 1);
            if (!Prices.MaySwap(seen, one.Thing, bag.IsFavourite(place)) ||
                !asked.Guest.Who.Known.Contains(wanted) || bag[place].Count < cost)
                return Refusal.NotForSale;

            // Taking exactly the pile frees a place. Otherwise the new thing must already fit.
            if (bag[place].Count > cost && !bag.HasRoomFor(one))
                return Refusal.NoRoom;
            bag.Take(place, seen, cost);
            bag.Add(one);
            return Refusal.None;
        }

        private Refusal Sell(Asked asked, int place, Thing seen, int count)
        {
            Refusal why = OfferToCrumb(asked, place, seen);
            if (why != Refusal.None)
                return why;
            // One or the whole pile.
            if (count != 1 && count != asked.Bag[place].Count)
                return Refusal.NotForSale;
            Paid paid = Prices.Pays(seen, asked.Bag.IsFavourite(place));
            if (paid.Why != NoSale.None)
                return Refusal.NotForSale;
            Stack sold = asked.Bag.Take(place, seen, count);
            int before = asked.Guest.Who.Coins;
            asked.Guest.Who.Coins = Owed.Sum(before, paid.Coins * count);
            asked.Guest.Sold.Add(sold, paid.Coins, asked.Guest.Who.Coins - before);
            Paid(asked.Guest);
            return Refusal.None;
        }

        private Refusal TakeBack(Guest guest, int number, int count)
        {
            Refusal why = CanTrade(guest);
            if (why != Refusal.None)
                return why;
            var rows = guest.Sold.Rows;
            if (guest.ShopWith != ResidentKind.Crumb)
                return Refusal.NotForSale;
            int index = rows.FindIndex(row => row.Number == number);
            if (index < 0 || rows[index].Things.Count != count)
                return Refusal.Changed;
            SoldRow row = rows[index];
            SavedCharacter who = guest.Who;
            if (who.Coins < row.Coins)
                return Refusal.TooFewCoins;
            // Try the whole row, including any change of worn tool, before committing either side.
            if (!who.Bag.Copy().Add(row.Things).IsNothing)
                return Refusal.NoRoom;
            who.Bag.Add(row.Things);
            who.Coins -= row.Coins;
            rows.RemoveAt(index);
            Paid(guest);
            return Refusal.None;
        }

        // First what is owed takes the room that there is, then all goes to them once.
        private static void Paid(Guest guest)
        {
            guest.Who.TakeOwed();
            TellCharacter(guest);
        }

        private void TellCounter(Guest guest)
        {
            guest.CounterDay = rooms.Day;
            float left = guest.KeepSalesUntil is double until ? Math.Max(0, (float)(until - clock)) : 0;
            var now = new ShopNow(guest.ShopIsOpen, guest.ShopWith, guest.ShopWhy,
                shop.Bought(guest.Who.Id, ItemKind.RestPotion, rooms.Day),
                guest.ShopWith == ResidentKind.Peg ? Array.Empty<SoldRow>() : guest.Sold.Rows, left);
            guest.Send(Messages.Write(MessageKind.Counter, now.Write));
        }

        // A new day brings new potions to whoever is looking at them.
        private void TendCounter(Guest guest)
        {
            if (CheckCounter(guest) || guest.ShopIsOpen && guest.CounterDay != rooms.Day)
                TellCounter(guest);
        }
    }
}
