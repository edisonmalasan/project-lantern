using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // What the Button Mice bite off, fetch and bring (2P). What one carries stays in LooseItems all the while.
    public sealed partial class WorldHost
    {
        // Their PC pointed at a friend where it saw them, a moment ago.
        private const float SendSlack = 2;

        private sealed class Load
        {
            public int Id;
            // The friend it is on its way to; null on the way to its player.
            public int? To;
        }

        private readonly MouseBites mouseBites = new MouseBites();
        private readonly Dictionary<Helper, Load> loads = new Dictionary<Helper, Load>();
        // The thing that each mouse with nothing in its mouth runs to.
        private readonly Dictionary<Helper, int> fetches = new Dictionary<Helper, int>();
        // What the mice of a player leave alone, and until when.
        private readonly Dictionary<(int Owner, int Id), double> notFetched = new Dictionary<(int, int), double>();

        // Before the Helpers step. A player has fallen, or their mice are gone: what those carried lies where they were, for
        // that player alone.
        private void TendLoads()
        {
            foreach (KeyValuePair<Helper, Load> one in loads.ToArray())
            {
                bool isOut = Weapons.Helpers.All.Contains(one.Key);
                if (isOut && guests.TryGetValue(one.Key.Owner, out Guest owner) && owner.Stands && !loose[one.Value.Id].IsNothing)
                    continue;
                LayDown(one.Key, SpotOf(one.Key), one.Key.Owner);
            }
            foreach (Helper mouse in fetches.Keys.Where(mouse => !Weapons.Helpers.All.Contains(mouse)).ToArray())
                fetches.Remove(mouse);
            foreach ((int, int) one in notFetched.Where(one => clock >= one.Value).Select(one => one.Key).ToArray())
                notFetched.Remove(one);
        }

        private void LayDown(Helper mouse, Spot spot, int? player)
        {
            bool wasBun = Item.IsBun(mouse.Carries);
            loose.PutDown(loads[mouse].Id, spot, player);
            if (wasBun && player.HasValue)
                SetBunCarrier(null);
            loads.Remove(mouse);
            mouse.Carries = ItemKind.None;
        }

        // Somebody has left. Nobody else would ever see what is there for them alone.
        private void ForgetLoads(int player)
        {
            foreach (Helper mouse in loads.Keys.Where(mouse => mouse.Owner == player).ToArray())
            {
                // A mouse carries the bun for its player. It leaves with them.
                int id = loads[mouse].Id;
                LayDown(mouse, SpotOf(mouse), null);
                if (Item.IsBun(loose[id].Kind))
                    loose.UseUpOne(id);
            }
            foreach (Helper mouse in fetches.Keys.Where(mouse => mouse.Owner == player).ToArray())
                fetches.Remove(mouse);
            foreach ((int, int) one in notFetched.Keys.Where(one => one.Owner == player).ToArray())
                notFetched.Remove(one);
            loose.Forget(player);
        }

        private Spot SpotOf(Helper helper) => InTheWorld(helper.X, helper.Y);

        // Where it is to go now, besides its fights; null if nowhere.
        private HelperErrand? ErrandOf(Helper mouse, Guest owner, Body seen)
        {
            if (!mouse.Kind.Fetches && mouse.Nose == null || !mouse.IsOut || !owner.Stands || mouse.Mood == HelperMood.Hides)
                return null;
            if (loads.TryGetValue(mouse, out Load load))
            {
                if (load.To is int to)
                {
                    if (guests.TryGetValue(to, out Guest friend) && friend.Stands && friend.Seen is Body there
                        && Mice.IsNear(seen, there, Mice.LostFar))
                        return new HelperErrand(there, true, new HelperOwner(there, friend.FacesLeft));
                    load.To = null;
                }
                return new HelperErrand(seen, true);
            }
            if (mouse.Target != null || mouse.SentTo != null || !(ThingFor(mouse, owner, seen) is int id))
            {
                fetches.Remove(mouse);
                return null;
            }
            fetches[mouse] = id;
            Spot spot = loose.At(id);
            return new HelperErrand(Middle(ShaftFor(mouse, seen, spot) ?? spot), false);
        }

        private static Body Middle(Spot spot) => new Body(spot.X + 0.5f, spot.Y + 0.5f, 0, 0);

        // The one it runs to already, if that is still there for it; else the nearest to it that no other mouse of this
        // player runs to.
        private int? ThingFor(Helper mouse, Guest owner, Body seen)
        {
            bool Near(Spot spot) => mouse.Nose == null ? Mice.IsNear(seen, Middle(spot), Mice.FetchFar)
                : Mice.IsNear(seen, Middle(spot), mouse.Kind.Sight) || ShaftFor(mouse, seen, spot) != null;

            bool May(int id) => Near(loose.At(id)) && loose.MayPickUp(id, mouse.Owner, clock)
                && !loose.IsThrownBy(id, mouse.Owner) && !notFetched.ContainsKey((mouse.Owner, id)) && owner.Who.Bag.HasRoomFor(loose[id]);

            if (fetches.TryGetValue(mouse, out int already) && !loose[already].IsNothing && May(already))
                return already;
            return loose.Ids.Where(id => May(id) && !fetches.Any(one => one.Key != mouse && one.Key.Owner == mouse.Owner && one.Value == id))
                .OrderBy(id => Away(mouse, Middle(loose.At(id)))).Select(id => (int?)id).FirstOrDefault();
        }

        private static float Away(Helper mouse, Body to) => (mouse.X - to.X) * (mouse.X - to.X) + (mouse.Y - to.Y) * (mouse.Y - to.Y);

        // What came of its errand in this step.
        private void Follows(Helper mouse, Guest owner, HelperStep step)
        {
            if (loads.TryGetValue(mouse, out Load load))
            {
                if (step.Arrived)
                    Brings(mouse, owner, load);
                if (loads.ContainsKey(mouse))
                    loose.MoveTo(load.Id, SpotOf(mouse));
            }
            else if (fetches.TryGetValue(mouse, out int id) && (step.Arrived || step.StuckOnErrand))
            {
                if (step.Arrived && owner.Seen is Body seen && ShaftFor(mouse, seen, loose.At(id)) is Spot mouth)
                {
                    mouse.Nose.Mouth = mouth;
                    mouse.Nose.Bottom = loose.At(id);
                    mouse.Nose.Since = clock;
                    return;
                }
                fetches.Remove(mouse);
                if (step.Arrived)
                    Takes(mouse, id, null);
                else
                    notFetched[(mouse.Owner, id)] = clock + Mice.LeftAlone;
            }
        }

        private void Takes(Helper mouse, int id, int? to)
        {
            loose.Carry(id);
            loose.MoveTo(id, SpotOf(mouse));
            loads.Add(mouse, new Load { Id = id, To = to });
            mouse.Carries = loose[id].Kind;
            fetches.Remove(mouse);
            if (Item.IsBun(mouse.Carries))
                SetBunCarrier(mouse.Owner);
        }

        private void Brings(Helper mouse, Guest owner, Load load)
        {
            ItemKind kind = loose[load.Id].Kind;
            bool wasBun = Item.IsBun(kind);
            Guest whom = load.To is int to ? guests[to] : owner;
            if (loose.Bring(load.Id, whom.Who.Bag) > 0 && kind == ItemKind.PaintPot && GivePaintTools(whom.Who))
                TellCharacter(whom);
            if (loose[load.Id].IsNothing)
            {
                loads.Remove(mouse);
                mouse.Carries = ItemKind.None;
                if (wasBun)
                    SetBunCarrier(load.To ?? mouse.Owner);
            }
            // A friend's bag is full: back with it. Their own is full too: it lies at their feet.
            else if (load.To != null)
                load.To = null;
            else
                LayDown(mouse, FeetOf(owner), mouse.Owner);
        }

        // The mouse that could bring something to this friend now, the nearest to its player; null if there is none.
        private Helper MouseTo(Asked asked, int friend)
        {
            if (friend == asked.Player || !asked.Guest.Stands || !guests.TryGetValue(friend, out Guest whom) || !whom.Stands
                || !(whom.Seen is Body there) || !Mice.IsNear(asked.There, there, Mice.SendFar + SendSlack))
                return null;
            return Weapons.Helpers.AllOf(asked.Player).Where(mouse => mouse.Kind.Fetches && mouse.IsOut && !loads.ContainsKey(mouse))
                .OrderBy(mouse => Away(mouse, asked.There)).FirstOrDefault();
        }

        // Called before the bite is counted as a hit, for that may be the end of the Mob.
        private Stack UnscrewedBy(Guest owner, int mob)
        {
            MobState it = MobsThere[mob];
            ItemKind material = Mob.Of(it.Kind).Material;
            return mouseBites.Bite(mob, owner.Who.Id) && material != ItemKind.None && !LeavesCoinsOnly(it, byHelper: true)
                ? new Stack(material, 1)
                : default;
        }
    }
}
