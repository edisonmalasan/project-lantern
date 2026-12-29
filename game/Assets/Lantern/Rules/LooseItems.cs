using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What lies in the World for anybody to pick up. Only the Host has this list: SavedWorld.Loose, saved with
    /// the World. The game moves the things and says where each comes to rest; while it flies, its last Spot counts.
    /// A thing goes from a bag to here, or from here to a bag, in one step. So it is never in both and never in neither.
    /// Times are the Host's clock in seconds; a player is any number that tells them apart.
    /// </summary>
    public sealed class LooseItems
    {
        /// <summary>Past this many, the oldest Blocks go. Everything else stays for good.</summary>
        public const int Most = 400;

        /// <summary>So long you cannot pick up what you threw yourself. A friend can at once.</summary>
        public const double ThrowerWaits = 1;

        private const char Mark = 'L';

        private sealed class Loose
        {
            public Stack Stack;
            public Spot Spot;
            public int? Thrower;
            public double ThrowerMayAt;
            // For this player alone; null for everybody.
            public int? For;
            // A Helper has it in its mouth. It stays in this list, so that whatever happens to the Helper loses nothing.
            public bool IsCarried;
        }

        private readonly SortedDictionary<int, Loose> all = new SortedDictionary<int, Loose>();
        private int lastId;
        // What TakeChanged gives next, in order, and the same to look things up in. Null until it was asked once.
        private List<int> changed;
        private HashSet<int> isChanged;

        /// <summary>Oldest first. An id is never used again while the World is open.</summary>
        public IEnumerable<int> Ids => all.Keys;

        /// <summary>Nothing if it is gone.</summary>
        public Stack this[int id] => all.TryGetValue(id, out Loose loose) ? loose.Stack : default;

        /// <summary>Where it lies. Throws if it is gone.</summary>
        public Spot At(int id) => all.TryGetValue(id, out Loose loose)
            ? loose.Spot
            : throw new ArgumentException($"{id} does not lie in the World.", nameof(id));

        /// <summary>What lies in this Chunk, oldest first.</summary>
        public IEnumerable<int> IdsIn(Chunk chunk) => all.Where(one => Chunk.Of(one.Value.Spot) == chunk).Select(one => one.Key);

        /// <summary>It has come to rest somewhere else. News of something that is gone comes late and does nothing.</summary>
        public void MoveTo(int id, Spot spot)
        {
            if (!all.TryGetValue(id, out Loose loose) || loose.Spot == spot)
                return;
            loose.Spot = spot;
            Remember(id);
        }

        /// <summary>
        /// The ids that appeared, moved to another Spot, changed their count or went since the last call, each once, in
        /// the order of its first change. What is gone reads as nothing. The first call gives all that lies there; only
        /// from then on is anything remembered. For one caller, who tells the Guests.
        /// </summary>
        public IReadOnlyList<int> TakeChanged()
        {
            List<int> taken = changed ?? all.Keys.ToList();
            changed = new List<int>();
            isChanged = new HashSet<int>();
            return taken;
        }

        private void Remember(int id)
        {
            if (changed != null && isChanged.Add(id))
                changed.Add(id);
        }

        /// <summary>Something new in the World: a dug Block, or what a Mob had. Gives its id.</summary>
        public int Add(Stack stack, Spot spot) => Add(new Loose { Stack = stack, Spot = spot });

        /// <summary>Out of a bag into the World, all there are at most. Gives the id, or 0 if nothing was thrown.</summary>
        public int Throw(Bag bag, int place, Thing seen, int count, int player, double now, Spot from)
        {
            Stack taken = bag.Take(place, seen, count);
            return taken.IsNothing ? 0 : Add(new Loose { Stack = taken, Spot = from, Thrower = player, ThrowerMayAt = now + ThrowerWaits });
        }

        public bool MayPickUp(int id, int player, double now) =>
            all.TryGetValue(id, out Loose loose) && IsThereFor(loose, player) && (loose.Thrower != player || now >= loose.ThrowerMayAt);

        /// <summary>
        /// Into a bag, as many as fit; the rest stays. Gives how many. Who asks first gets it.
        /// </summary>
        public int PickUp(int id, Bag bag, int player, double now)
        {
            return MayPickUp(id, player, now) ? Pour(id, bag) : 0;
        }

        private int Pour(int id, Bag bag)
        {
            Stack before = all[id].Stack;
            Stack rest = bag.Add(before);
            if (rest == before)
                return 0;
            Leave(id, rest);
            return before.Count - rest.Count;
        }

        /// <summary>
        /// Whether a player threw it and it lies there. What was dug or dropped, and what lay here when the World was
        /// opened, was not.
        /// </summary>
        public bool IsThrown(int id) => all.TryGetValue(id, out Loose loose) && loose.Thrower != null && !loose.IsCarried;

        /// <summary>Whether this player threw it.</summary>
        public bool IsThrownBy(int id, int player) => all.TryGetValue(id, out Loose loose) && loose.Thrower == player;

        // ---- For one player alone, and in the mouth of a Helper

        /// <summary>Something new that only this player sees and can pick up, until they leave or the World is closed.</summary>
        public int AddFor(int player, Stack stack, Spot spot) => Add(new Loose { Stack = stack, Spot = spot, For = player });

        /// <summary>Whether it lies there for this player: nobody carries it, and it is not for somebody else.</summary>
        public bool IsThereFor(int id, int player) => all.TryGetValue(id, out Loose loose) && IsThereFor(loose, player);

        private static bool IsThereFor(Loose loose, int player) => !loose.IsCarried && (loose.For ?? player) == player;

        /// <summary>Whether a Helper has it. It is saved with the World like all else, at the Spot where that Helper was.</summary>
        public bool IsCarried(int id) => all.TryGetValue(id, out Loose loose) && loose.IsCarried;

        /// <summary>A Helper takes it into its mouth: it lies there for nobody.</summary>
        public void Carry(int id)
        {
            if (!all.TryGetValue(id, out Loose loose))
                return;
            loose.IsCarried = true;
            Remember(id);
        }

        /// <summary>What a Helper brings goes into this bag, as many as fit. It has the rest still. Gives how many.</summary>
        public int Bring(int id, Bag bag) => IsCarried(id) ? Pour(id, bag) : 0;

        /// <summary>What a Helper has lies here now, for this player alone, or for everybody.</summary>
        public void PutDown(int id, Spot spot, int? player)
        {
            if (!IsCarried(id))
                return;
            Loose loose = all[id];
            loose.IsCarried = false;
            loose.Spot = spot;
            loose.For = player;
            loose.Thrower = null;
            Remember(id);
        }

        /// <summary>This player has left: what lay there for them alone is for everybody.</summary>
        public void Forget(int player)
        {
            foreach (KeyValuePair<int, Loose> one in all.Where(one => one.Value.For == player))
            {
                one.Value.For = null;
                Remember(one.Key);
            }
        }

        /// <summary>One of them is gone for good, as when a boss eats it.</summary>
        public void UseUpOne(int id)
        {
            if (all.TryGetValue(id, out Loose loose))
                Leave(id, loose.Stack.With(loose.Stack.Count - 1));
        }

        internal void ReplaceKind(int id, ItemKind kind)
        {
            if (!all.TryGetValue(id, out Loose loose) || loose.Stack.Kind == kind)
                return;
            loose.Stack = new Stack(kind, loose.Stack.Count);
            Remember(id);
        }

        /// <summary>
        /// Two stacks of the same Thing that lie close together become one, as far as one place would hold them. It lies
        /// where the second lay.
        /// Not while the thrower of either still has to wait.
        /// </summary>
        public bool Join(int id, int into, double now)
        {
            if (id == into || !all.TryGetValue(id, out Loose from) || !all.TryGetValue(into, out Loose onto)
                || now < from.ThrowerMayAt || now < onto.ThrowerMayAt
                || from.IsCarried || onto.IsCarried || from.For != onto.For)
                return false;
            if (!Stack.Pour(ref from.Stack, ref onto.Stack))
                return false;
            Leave(id, from.Stack);
            Remember(into);
            return true;
        }

        // A Shelf and everything on it land together. Only older Blocks can make way for them.
        internal void Spill(IReadOnlyList<Stack> contents, Spot spot, List<Drop> drops)
        {
            int first = drops[0].Id;
            foreach (Stack part in contents)
            {
                int id = Add(new Loose { Stack = part, Spot = spot }, first);
                drops.Add(new Drop(id, spot));
            }
        }

        private int Add(Loose loose, int? firstOfSpill = null)
        {
            if (loose.Stack.IsNothing)
                throw new ArgumentException("Nothing cannot lie in the World.");
            all.Add(++lastId, loose);
            Remember(lastId);
            if (all.Count > Most)
            {
                int oldest = all.Where(one => one.Key < (firstOfSpill ?? lastId) && !one.Value.IsCarried && IsBlock(one.Value.Stack.Kind)).Select(one => one.Key).FirstOrDefault();
                if (all.Remove(oldest))
                    Remember(oldest);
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
            Remember(id);
        }

        /// <summary>
        /// A PackedRecord with the letter L: how many lie there, and each, oldest first: its number, the thing as in a bag,
        /// and its Spot. Neither ids, nor who threw it, nor for whom it is or who carries it: that ends with the evening.
        /// </summary>
        public byte[] Pack() => PackedRecord.Write(Mark, writer =>
        {
            // A mouse's load is here too. Saving must leave it in the mouse's mouth.
            var saved = all.Values.Where(loose => !Item.IsBun(loose.Stack.Kind));
            writer.Write(saved.Count());
            foreach (Loose loose in saved)
            {
                writer.Write((ushort)loose.Stack.Count);
                PackedBag.Write(writer, loose.Stack.Thing);
                writer.Write(loose.Spot.X);
                writer.Write(loose.Spot.Y);
            }
        });

        /// <summary>
        /// For a World that is being opened. Throws InvalidDataException if the bytes are not what Pack writes. A thing
        /// outside the World or in a Block gets the nearest free Spot; none is ever left out.
        /// </summary>
        internal void Unpack(byte[] packed, World world)
        {
            List<Loose> read = PackedRecord.Read(packed, Mark, reader =>
            {
                var things = new List<Loose>();
                for (int left = PackedRecord.ReadCount(reader); left > 0; left--)
                {
                    int count = reader.ReadUInt16(), partsLeft = Thing.MostPartsInAll;
                    // Stack refuses what no place could hold.
                    var stack = new Stack(PackedBag.ReadThing(reader, ref partsLeft), count);
                    things.Add(new Loose { Stack = stack, Spot = new Spot(reader.ReadInt32(), reader.ReadInt32()) });
                }
                return things;
            });
            // Looked for once for all of them, and only if one needs it: a file may hold many things and a World many Blocks.
            FreeSpots free = null;
            foreach (Loose loose in read)
            {
                if (!world.Contains(loose.Spot) || world[loose.Spot].IsSolid)
                    loose.Spot = (free ??= new FreeSpots(world)).NearestTo(loose.Spot);
                all.Add(++lastId, loose);
            }
        }
    }
}
