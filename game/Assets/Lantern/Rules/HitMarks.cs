using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>So many hits of this player with this weapon count already.</summary>
    public readonly struct HitCount
    {
        public readonly int Player, Count;
        public readonly ItemKind Weapon;

        public HitCount(int player, ItemKind weapon, int count)
        {
            Player = player;
            Weapon = weapon;
            Count = count;
        }
    }

    /// <summary>What a weapon left in a body, by the Host's clock. At Until it is gone.</summary>
    public readonly struct Splinter
    {
        public readonly int Maker;
        public readonly ItemKind Weapon;
        public readonly double From, Until;

        public Splinter(int maker, ItemKind weapon, double from, double until)
        {
            Maker = maker;
            Weapon = weapon;
            From = from;
            Until = until;
        }
    }

    /// <summary>This player's weapon grows back, by the Host's clock. At Until it is whole.</summary>
    public readonly struct GrowingBack
    {
        public readonly int Player;
        public readonly ItemKind Weapon;
        public readonly double From, Until;

        public GrowingBack(int player, ItemKind weapon, double from, double until)
        {
            Player = player;
            Weapon = weapon;
            From = from;
            Until = until;
        }
    }

    /// <summary>A Returned Post of this player has written its address there, by the Host's clock. At Until it is gone.</summary>
    public readonly struct Address
    {
        /// <summary>So long it stays after a hit, in seconds.</summary>
        public const double Stays = 5;

        public readonly int Player;
        public readonly double Until;

        public Address(int player, double until)
        {
            Player = player;
            Until = until;
        }
    }

    /// <summary>All that is marked on one body, or on none. One message says it.</summary>
    internal sealed class MarksOn
    {
        internal readonly List<HitCount> Counts = new List<HitCount>();
        internal readonly List<Splinter> Splinters = new List<Splinter>();
        internal readonly List<GrowingBack> Growing = new List<GrowingBack>();

        internal readonly List<Address> Addresses = new List<Address>();

        internal bool IsEmpty => Counts.Count + Splinters.Count + Growing.Count + Addresses.Count == 0;
    }

    /// <summary>
    /// What the hits of weapons that count them have left: the counts, the splinters in bodies, and what grows back. The
    /// Host has the true one and changes it (WeaponHost.Marks); every PC has WorldGuest.Marks. A body is a Mob, a boss with
    /// the part that belongs to him, or one of several parts. The target that is nobody holds what is on no body.
    /// </summary>
    public sealed class HitMarks
    {
        private readonly Dictionary<HitTarget, MarksOn> on = new Dictionary<HitTarget, MarksOn>();
        // What everybody still has to hear of.
        private readonly HashSet<HitTarget> changed = new HashSet<HitTarget>();

        public int CountOf(HitTarget body, int player, ItemKind weapon) =>
            on.TryGetValue(body, out MarksOn marks) ? marks.Counts.Find(one => one.Player == player && one.Weapon == weapon).Count : 0;

        /// <summary>The oldest first. On a PC some may be over that it has not heard of yet: look at Until.</summary>
        public IReadOnlyList<Splinter> SplintersIn(HitTarget body) =>
            on.TryGetValue(body, out MarksOn marks) ? marks.Splinters : (IReadOnlyList<Splinter>)Array.Empty<Splinter>();

        /// <summary>Whose address stands on this body. Some may be over: look at Until. A Mob is asked for whole, without a part.</summary>
        public IReadOnlyList<Address> AddressesOn(HitTarget body) =>
            on.TryGetValue(body, out MarksOn marks) ? marks.Addresses : (IReadOnlyList<Address>)Array.Empty<Address>();

        /// <summary>Whether a shot thrown at that time turns to it, for whoever's address.</summary>
        public bool IsAddressed(HitTarget body, double at) => AddressesOn(body).Any(one => at < one.Until);

        public bool IsAddressedBy(HitTarget body, int player, double at) => AddressesOn(body).Any(one => one.Player == player && at < one.Until);

        /// <summary>Whether this weapon of theirs is still short for a use at that time.</summary>
        public bool IsGrowing(int player, ItemKind weapon, double at) => on.TryGetValue(default, out MarksOn marks)
            && marks.Growing.Exists(one => one.Player == player && one.Weapon == weapon && at >= one.From && at < one.Until);

        // ---- The Host's

        /// <summary>From 0 on. 0 forgets it.</summary>
        public void Count(HitTarget body, int player, ItemKind weapon, int count)
        {
            if (count == CountOf(body, player, weapon))
                return;
            MarksOn marks = Change(body);
            marks.Counts.RemoveAll(one => one.Player == player && one.Weapon == weapon);
            if (count > 0)
                marks.Counts.Add(new HitCount(player, weapon, count));
            Tidy(body);
        }

        /// <summary>The oldest goes if there would be more than most.</summary>
        public void Plant(HitTarget body, Splinter splinter, int most)
        {
            List<Splinter> there = Change(body).Splinters;
            there.Add(splinter);
            if (there.Count > most)
                there.RemoveAt(0);
        }

        /// <summary>What the next blow drives in: the oldest that still sticks then.</summary>
        public Splinter? Oldest(HitTarget body, double now)
        {
            foreach (Splinter one in SplintersIn(body))
                if (now < one.Until)
                    return one;
            return null;
        }

        /// <summary>That one was driven in. Nothing if its body is gone.</summary>
        public void Spend(HitTarget body, Splinter splinter)
        {
            if (!on.TryGetValue(body, out MarksOn marks) || !marks.Splinters.Remove(splinter))
                return;
            changed.Add(body);
            Tidy(body);
        }

        /// <summary>This player's address stands there, and nowhere else any more.</summary>
        public void Write(HitTarget body, int player, double until)
        {
            Remove(marks => marks.Addresses.RemoveAll(one => one.Player == player));
            Change(body).Addresses.Add(new Address(player, until));
        }

        /// <summary>It broke off now. If it was short already, it was short all the time.</summary>
        public void Breaks(int player, ItemKind weapon, double now, double lasts)
        {
            List<GrowingBack> growing = Change(default).Growing;
            int before = growing.FindIndex(one => one.Player == player && one.Weapon == weapon);
            double from = before >= 0 && now < growing[before].Until ? growing[before].From : now;
            if (before >= 0)
                growing.RemoveAt(before);
            growing.Add(new GrowingBack(player, weapon, from, now + lasts));
        }

        /// <summary>This body is gone, or its fight is over. Another one with its number has nothing of it.</summary>
        public void Gone(HitTarget body)
        {
            if (on.Remove(body))
                changed.Add(body);
        }

        /// <summary>They fell: their hits count from the start again. What lasts for a time goes on.</summary>
        public void Falls(int player) => Remove(marks => marks.Counts.RemoveAll(one => one.Player == player));

        /// <summary>They left, or start again.</summary>
        public void Forget(int player) => Remove(marks => marks.Counts.RemoveAll(one => one.Player == player)
            + marks.Splinters.RemoveAll(one => one.Maker == player) + marks.Growing.RemoveAll(one => one.Player == player)
            + marks.Addresses.RemoveAll(one => one.Player == player));

        /// <summary>What is over by now goes; an address when no use can come any more that was made in its time.</summary>
        public void Passes(double now) => Remove(marks => marks.Splinters.RemoveAll(one => now >= one.Until)
            + marks.Growing.RemoveAll(one => now >= one.Until) + marks.Addresses.RemoveAll(one => now >= one.Until + WeaponHost.Late));

        private void Remove(Func<MarksOn, int> from)
        {
            foreach (HitTarget body in on.Keys.ToList())
                if (from(on[body]) > 0)
                {
                    changed.Add(body);
                    Tidy(body);
                }
        }

        private MarksOn Change(HitTarget body)
        {
            changed.Add(body);
            if (!on.TryGetValue(body, out MarksOn marks))
                on.Add(body, marks = new MarksOn());
            return marks;
        }

        private void Tidy(HitTarget body)
        {
            if (on[body].IsEmpty)
                on.Remove(body);
        }

        // ---- Telling

        internal IEnumerable<HitTarget> Bodies => on.Keys;

        internal MarksOn Of(HitTarget body) => on.TryGetValue(body, out MarksOn marks) ? marks : new MarksOn();

        /// <summary>What changed since this was asked last.</summary>
        internal HitTarget[] TakeChanged()
        {
            HitTarget[] all = changed.ToArray();
            changed.Clear();
            return all;
        }

        /// <summary>What the Host says of this body.</summary>
        internal void Follow(HitTarget body, MarksOn marks)
        {
            on[body] = marks;
            Tidy(body);
        }
    }
}
