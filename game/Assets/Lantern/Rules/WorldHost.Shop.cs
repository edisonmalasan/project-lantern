using System;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // Crumb's shop (#94): the Host decides everything, for its own player too.
    public sealed partial class WorldHost
    {
        // From the middle of the player to the middle of the Resident.
        private const float CounterReach = 3;

        private readonly WorldShop shop;

        /// <summary>
        /// The middle of this Resident, while they stand somewhere and are awake; else null. Without it nobody keeps a
        /// shop.
        /// </summary>
        public Func<ResidentKind, Body?> Counters { get; set; } = kind => null;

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
                // Taking back comes in slice 4. Its message is already whole.
                case ShopWish.TakeBack:
                {
                    r.ReadInt32();
                    r.ReadUInt16();
                    does = NotYetBuilt;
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
            Refusal refusal = asked.IsTooFast ? Refusal.TooFast : does(asked);
            TellCounter(asked.Guest);
            Finish(asked, refusal);
        }

        private Refusal OpenShop(Asked asked, ResidentKind with)
        {
            if (!(Counters(with) is Body there) || asked.IsFarFromThere || !asked.There.IsWithin(CounterReach, there.X, there.Y))
                return Refusal.TooFar;
            if (asked.Guest.Life.HealsAt.HasValue)
                return Refusal.NotYet;
            asked.Guest.ShopIsOpen = true;
            asked.Guest.ShopWith = with;
            asked.Guest.ShopWhy = ShopClosed.None;
            return Refusal.None;
        }

        private Refusal CloseShop(Asked asked)
        {
            if (asked.Guest.ShopIsOpen)
            {
                asked.Guest.ShopIsOpen = false;
                asked.Guest.ShopWhy = ShopClosed.Chose;
            }
            return Refusal.None;
        }

        private Refusal NotYetBuilt(Asked asked) => asked.Guest.ShopIsOpen ? Refusal.NotForSale : Refusal.ShopShut;

        private Refusal CanTrade(Guest guest)
        {
            if (!guest.ShopIsOpen)
                return Refusal.ShopShut;
            return Counters(guest.ShopWith).HasValue ? Refusal.None : Refusal.TooFar;
        }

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
            if (!asked.Bag.Holds(place, seen))
                return Refusal.Changed;
            return asked.Guest.ShopWith == ResidentKind.Crumb ? Refusal.None : Refusal.NotForSale;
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
            asked.Bag.Take(place, seen, count);
            // Whoever has nearly the most there can be gets what still fits.
            asked.Guest.Who.Coins = Owed.Sum(asked.Guest.Who.Coins, paid.Coins * count);
            Paid(asked.Guest);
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
            var now = new ShopNow(guest.ShopIsOpen, guest.ShopWith, guest.ShopWhy,
                shop.Bought(guest.Who.Id, ItemKind.RestPotion, rooms.Day), Array.Empty<SoldRow>(), 0);
            guest.Send(Messages.Write(MessageKind.Counter, now.Write));
        }

        // A new day brings new potions to whoever is looking at them.
        private void TendCounter(Guest guest)
        {
            if (guest.ShopIsOpen && guest.CounterDay != rooms.Day)
                TellCounter(guest);
        }
    }
}
