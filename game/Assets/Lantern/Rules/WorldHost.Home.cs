using System;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        // Whatever a player does ends their hold, so a request that is added later does too. Not here: what a PC says by
        // itself, such as what a shot from before still hits. A hit, a thread and what is left there name their own reason.
        private static bool InterruptsHome(MessageKind kind) => !(kind is MessageKind.Home or MessageKind.Here
            or MessageKind.PickUp or MessageKind.BeHit or MessageKind.Hits or MessageKind.HitFlame or MessageKind.Leave
            or MessageKind.StopShot or MessageKind.CrossLine or MessageKind.Cushion or MessageKind.StartTune
            or MessageKind.Ring or MessageKind.StopWatching or MessageKind.Hold or MessageKind.Pull);

        private readonly OwnBeds beds = new OwnBeds();

        /// <summary>Somebody has another bed of their own now: SavedWorld.Beds. Save soon.</summary>
        public event Action BedChanged;

        // The second field means free of the press rate limit, as for closing a shop.
        private (Action<Asked>, bool) ReadHome(BinaryReader reader)
        {
            var action = (HomeAction)reader.ReadByte();
            if (action == HomeAction.Begin)
                return (BeginHome, false);
            if (action == HomeAction.Rest)
            {
                Spot bed = Messages.ReadSpot(reader);
                return (asked => Rest(asked, bed), false);
            }
            int number = reader.ReadInt32();
            if (number <= 0 || action != HomeAction.Cancel && action != HomeAction.Held)
                throw new InvalidDataException("Unknown home request.");
            return (asked =>
            {
                Guest guest = asked.Guest;
                if (action == HomeAction.Held)
                    guest.Trip?.Held(number);
                else if (guest.Trip?.Number == number)
                    StopHome(guest, HomeResult.Cancelled);
            }, true);
        }

        // This is the sleep that counts, by day too. Where they are now, not where they were a moment ago.
        private void Rest(Asked asked, Spot spot)
        {
            Guest guest = asked.Guest;
            StopHome(guest, HomeResult.Cancelled);
            HomeResult answer = asked.IsTooFast ? HomeResult.Retry : HomeResult.NoBed;
            if (!asked.IsTooFast && guest.Seen is Body here && OwnBeds.IsIn(objects[spot], here))
            {
                answer = HomeResult.Rested;
                if (beds.Rest(guest.Who.Id, objects[spot]))
                    BedChanged?.Invoke();
            }
            AnswerHome(guest, asked.Number, answer);
        }

        private void BeginHome(Asked asked)
        {
            Guest guest = asked.Guest;
            HomeResult answer = HomeResult.Retry;
            if (!asked.IsTooFast && guest.Trip == null && guest.Seen is Body start)
            {
                answer = CheckHome(asked.Player, guest, start, out var landing);
                if (answer == HomeResult.None)
                {
                    guest.Trip = new HomeHold(asked.Number, clock, start, landing.Route, landing.Lamp);
                    answer = landing.Route;
                }
            }
            AnswerHome(guest, asked.Number, answer);
        }

        private void AnswerHome(Guest guest, int number, HomeResult result) =>
            guest.Send(HomeMessage.Answer(guest.Stay, number, result, HomeHold.HitWait(guest.Life.HurtAt, clock)));

        private void StopHome(Guest guest, HomeResult result)
        {
            if (guest.Trip == null)
                return;
            int number = guest.Trip.Number;
            guest.Trip = null;
            AnswerHome(guest, number, result);
        }

        private HomeResult CheckHome(int player, Guest guest, Body here, out (HomeResult Route, WorldObject Lamp, Body Body) landing)
        {
            landing = default;
            HomeHold trip = guest.Trip;
            if (trip != null && trip.Expired(clock))
                return HomeResult.Retry;
            // The load is named before anything else that keeps them here.
            if (CarriesWarmBun(player))
                return HomeResult.Bun;
            if (CarriesLetter(player))
                return HomeResult.Letter;
            bool tied = !ThreadOf(player).IsNothing || HoldersOf(ThreadEnd.OnPlayer(player)).Count != 0;
            bool busy = guest.SentTo != 0 || guest.PassesAt != null || clock < guest.PulledUntil || IsSnared(player);
            HomeResult reason = HomeHold.CanBegin(guest.Life, Armour.HealCosts(guest.Who.Bag, objects, here), tied, busy);
            if (reason != HomeResult.None)
                return reason;
            if (IsAnyFight)
                return HomeResult.Boss;
            if (IsNightRunning)
                return HomeResult.Night;
            if (HomeHold.HitWait(guest.Life.HurtAt, clock) > 0)
                return HomeResult.Hit;
            if (MobsThere.Ids.Any(id => HomeHold.Threatens(world, MobsThere[id], here)))
                return HomeResult.Fight;

            // Only the bed that they rested in last, never the one before. Without it the lamps count as for everybody.
            Body start = trip?.Start ?? here;
            bool key = WearsHomeKey(guest);
            var found = key && beds.Of(guest.Who.Id) is Spot bed
                ? Waking.OwnBed(world, objects, bed, start, body => OccupiedAtHome(guest, body))
                : null;
            HomeResult route = !key ? HomeResult.Lamp : found.HasValue ? HomeResult.Bed : HomeResult.MissedBed;
            found ??= Waking.Home(world, objects, lamps.Of(guest.Who.Id), start, body => OccupiedAtHome(guest, body));
            if (!found.HasValue)
                return trip == null ? HomeResult.Blocked : HomeResult.Changed;
            landing = (route, found.Value.Item1, found.Value.Item2);
            if (trip != null && !trip.SameWay(route, landing.Lamp))
                return HomeResult.Changed;
            foreach (Guest other in guests.Values)
                if (other.Life?.State == LifeState.Ghost && other.Seen is Body ghost &&
                    HomeHold.Strands(ghost, here, landing.Body, guests.Values
                        .Where(g => g != guest && g.Stands && g.Seen.HasValue).Select(g => g.Seen.Value)))
                    return HomeResult.Ghost;
            return HomeResult.None;
        }

        // The Latchkey counts while it is worn, hidden too. It changes nothing for whoever falls or comes in.
        private static bool WearsHomeKey(Guest guest) => guest.Who.Bag.IsWearing(ItemKind.Latchkey);

        // They changed what they wear, which ends the hold. If that was the key, their way home is another one.
        private void StopHomeAfterWearing(Guest guest) =>
            StopHome(guest, guest.Trip?.WithKey == WearsHomeKey(guest) ? HomeResult.Cancelled : HomeResult.Changed);

        private bool OccupiedAtHome(Guest guest, Body body)
        {
            bool Overlaps(Body other) => other.Overlaps(body.X - body.Width / 2, body.Y - body.Height / 2,
                body.X + body.Width / 2, body.Y + body.Height / 2);
            foreach (Guest other in guests.Values)
                if (other != guest && other.Stands && other.Seen is Body friend && Overlaps(friend))
                    return true;
            foreach (int id in MobsThere.Ids)
                if (MobsThere[id].Health > 0 && Overlaps(MobsThere[id].Room))
                    return true;
            return Mobs.Any(Overlaps);
        }

        // Run after the sources of interruptions. Each Put changes the next check, including support for Ghosts.
        private void StepGoingHome()
        {
            if (!guests.Values.Any(g => g.Trip != null || g.HomeWatchers.Count != 0))
                return;
            foreach (var pair in guests.OrderBy(one => one.Key).ToArray())
            {
                Guest guest = pair.Value;
                if (guest.Trip != null && guest.Seen is Body here)
                {
                    HomeResult reason = CheckHome(pair.Key, guest, here, out var landing);
                    if (reason != HomeResult.None)
                        StopHome(guest, reason);
                    else if (guest.Trip.Ready(clock))
                    {
                        StopHome(guest, HomeResult.Arrived);
                        Put(pair.Key, guest, landing.Body, MovedWhy.Home);
                    }
                }
                TellHomeSigns(pair.Key, guest);
            }
        }

        private void TellHomeSigns(int player, Guest owner)
        {
            foreach (Guest watcher in Everybody())
            {
                HomeSign sign = owner.Trip != null && SeesHand(watcher, owner) ? owner.Trip.Sign : HomeSign.Clear;
                owner.HomeWatchers.TryGetValue(watcher, out HomeSign shown);
                if (sign == shown)
                    continue;
                if (sign == HomeSign.Clear)
                    owner.HomeWatchers.Remove(watcher);
                else
                    owner.HomeWatchers[watcher] = sign;
                watcher.Send(HomeMessage.Picture(player, sign));
            }
        }
    }
}
