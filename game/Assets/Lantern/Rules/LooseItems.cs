using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What lies in the World for anybody to pick up. Only the Host has this list. It knows what lies there, not where:
    /// the game moves the things and asks for those that are close enough.
    /// A thing goes from a bag to here, or from here to a bag, in one step. So it is never in both and never in neither.
    /// Times are the Host's clock in seconds; a player is any number that tells them apart.
    /// </summary>
    public sealed class LooseItems
    {
        /// <summary>Past this many, the oldest Blocks go. Everything else stays for good.</summary>
        public const int Most = 400;

        /// <summary>So long you cannot pick up what you threw yourself. A friend can at once.</summary>
        public const double ThrowerWaits = 1;

        private sealed class Loose
        {
            public Stack Stack;
            public int? Thrower;
            public double ThrowerMayAt;
        }

        private readonly SortedDictionary<int, Loose> all = new SortedDictionary<int, Loose>();
        private int lastId;

        /// <summary>Oldest first. An id is never used again.</summary>
        public IEnumerable<int> Ids => all.Keys;

        /// <summary>Nothing if it is gone.</summary>
        public Stack this[int id] => all.TryGetValue(id, out Loose loose) ? loose.Stack : default;

        /// <summary>Something new in the World: a dug Block, or what a Mob had. Gives its id.</summary>
        public int Add(Stack stack) => Add(new Loose { Stack = stack });

        /// <summary>Out of a bag into the World, all there are at most. Gives the id, or 0 if nothing was thrown.</summary>
        public int Throw(Bag bag, int place, Thing seen, int count, int player, double now)
        {
            Stack taken = bag.Take(place, seen, count);
            return taken.IsNothing ? 0 : Add(new Loose { Stack = taken, Thrower = player, ThrowerMayAt = now + ThrowerWaits });
        }

        public bool MayPickUp(int id, int player, double now) =>
            all.TryGetValue(id, out Loose loose) && (loose.Thrower != player || now >= loose.ThrowerMayAt);

        /// <summary>
        /// Into a bag, as many as fit; the rest stays. Gives how many. Who asks first gets it.
        /// </summary>
        public int PickUp(int id, Bag bag, int player, double now)
        {
            if (!MayPickUp(id, player, now))
                return 0;
            Stack before = all[id].Stack;
            Stack rest = bag.Add(before);
            Leave(id, rest);
            return before.Count - rest.Count;
        }

        /// <summary>
        /// Two stacks of the same Thing that lie close together become one, as far as one place would hold them.
        /// Not while the thrower of either still has to wait.
        /// </summary>
        public bool Join(int id, int into, double now)
        {
            if (id == into || !all.TryGetValue(id, out Loose from) || !all.TryGetValue(into, out Loose onto)
                || now < from.ThrowerMayAt || now < onto.ThrowerMayAt)
                return false;
            bool joined = Stack.Pour(ref from.Stack, ref onto.Stack);
            Leave(id, from.Stack);
            return joined;
        }

        private int Add(Loose loose)
        {
            if (loose.Stack.IsNothing)
                throw new ArgumentException("Nothing cannot lie in the World.");
            all.Add(++lastId, loose);
            if (all.Count > Most)
            {
                int oldest = all.Where(one => one.Key != lastId && IsBlock(one.Value.Stack.Kind)).Select(one => one.Key).FirstOrDefault();
                all.Remove(oldest);
            }
            return lastId;
        }

        /// <summary>What can be dug again anywhere. Not a lamp, and not ore.</summary>
        private static bool IsBlock(ItemKind kind) => Item.Of(kind).Group == ItemGroup.Block && Item.Of(kind).Block != BlockKind.None;

        private void Leave(int id, Stack rest)
        {
            if (rest.IsNothing)
                all.Remove(id);
            else
                all[id].Stack = rest;
        }
    }
}
