using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum WorldHint { None, Dig, Place, QuickBar }

    /// <summary>One per local player from entering the World until leaving it. No hint state is saved.</summary>
    public sealed class FirstEvening
    {
        // GameSession trims a direct address before joining. Never infer the role from an old address.
        public static string Folder(bool host, string address) =>
            !host && (address == "127.0.0.1" || address == "::1" ||
                string.Equals(address, "localhost", StringComparison.OrdinalIgnoreCase))
                ? "FirstEvening-second" : "FirstEvening";

        private const double Seconds = 4;
        private readonly Bag bag;
        private Dictionary<ItemKind, int> before;
        private int version, held;
        private bool gained, chose, dug, placed;
        private WorldHint current;
        private double left;

        public FirstEvening(Bag bag)
        {
            this.bag = bag;
            before = Contents();
        }

        // Moving a stack does not count. Adding to an old stack does, even if another was spent.
        private Dictionary<ItemKind, int> Contents()
        {
            version = bag.Version;
            var counts = new Dictionary<ItemKind, int>();
            for (int i = 1; i < Bag.Places; i++)
            {
                Stack stack = bag[i];
                if (stack.IsNothing)
                    continue;
                counts.TryGetValue(stack.Kind, out int count);
                counts[stack.Kind] = count + stack.Count;
            }
            return counts;
        }

        private void WatchBag()
        {
            if (gained || version == bag.Version)
                return;
            var now = Contents();
            foreach (var pair in now)
                if (!before.TryGetValue(pair.Key, out int count) || pair.Value > count)
                {
                    gained = true;
                    break;
                }
            before = now;
        }

        /// <summary>Read after the hand steps. A refusal or a covered screen takes no reading time.</summary>
        public WorldHint Show(WorldHand hand, double seconds, bool covered)
        {
            WatchBag();
            if (hand.Held != held)
            {
                held = hand.Held;
                if (current == WorldHint.Dig)
                    Finish(WorldHint.Dig);
                if (gained)
                    Finish(WorldHint.QuickBar);
            }
            if (hand.Action == WorldHand.Deed.Dig && hand.Progress >= 1)
                Finish(WorldHint.Dig);
            if (hand.HoldsBlock && hand.Action == WorldHand.Deed.Place)
                Finish(WorldHint.Place);

            if (current == WorldHint.Place && !hand.HoldsBlock)
                Finish(current);
            if (covered)
                return WorldHint.None;
            if (current != WorldHint.None && (left -= seconds) <= 0)
                Finish(current);
            if (current == WorldHint.None)
            {
                current = gained && !chose ? WorldHint.QuickBar
                    : hand.HoldsBlock && !placed ? WorldHint.Place
                    : hand.CanDig && !dug ? WorldHint.Dig : WorldHint.None;
                left = Seconds;
            }
            return current;
        }

        private void Finish(WorldHint hint)
        {
            switch (hint)
            {
                case WorldHint.Dig: dug = true; break;
                case WorldHint.Place: placed = true; break;
                case WorldHint.QuickBar: chose = true; break;
            }
            if (current == hint)
                current = WorldHint.None;
        }
    }
}
