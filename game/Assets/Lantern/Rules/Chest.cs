using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>One end of a move between a bag and a chest: which of the two, and which place there.</summary>
    public readonly struct Place : IEquatable<Place>
    {
        private enum In : byte { Nowhere, Bag, Chest }

        private readonly In where;
        public readonly int Number;

        private Place(In where, int number)
        {
            this.where = where;
            Number = number;
        }

        public static Place InBag(int number) => new Place(In.Bag, number);
        public static Place InChest(int number) => new Place(In.Chest, number);

        public bool IsInChest => where == In.Chest;

        /// <summary>Whether there is such a place. Not the tools' place, and never for a Place nobody filled in.</summary>
        internal bool CanHold => where == In.Bag && Bag.CanHold(Number) || where == In.Chest && Number >= 0 && Number < Chest.Places;

        public bool Equals(Place other) => where == other.where && Number == other.Number;
        public override bool Equals(object other) => other is Place place && Equals(place);
        public override int GetHashCode() => HashCode.Combine(where, Number);
        public override string ToString() => $"{where} {Number}";
    }

    /// <summary>
    /// A chest of the World: 40 places that everybody shares. Where it stands is for whoever keeps it to know.
    /// The Host's chest is the true one. A request names, as for a Bag, what the player saw in every place it touches:
    /// if something else is there by now, nothing changes and the answer is false. So two friends can have it open at
    /// once. A chest never holds a favourite.
    /// </summary>
    public sealed class Chest
    {
        public const int Places = 40;

        private Stack[] stacks = new Stack[Places];

        /// <summary>Another number after every change. Whoever draws or sends the chest remembers the last one.</summary>
        public int Version { get; private set; } = 1;

        public Stack this[int place] => stacks[place];

        public bool IsEmpty => stacks.All(stack => stack.IsNothing);

        /// <summary>It was taken away. Nothing more happens to it, so a late request loses nothing.</summary>
        public bool IsGone { get; private set; }

        /// <summary>Crafting leaves it alone.</summary>
        public bool NotForCrafting { get; private set; }

        /// <summary>Says what is in a place, whatever was there: for loading and filling. Never for moving.</summary>
        public void Put(int place, Stack stack)
        {
            if (Item.IsBun(stack.Kind))
                throw new ArgumentException("A chest cannot hold Peg's bun.", nameof(stack));
            stacks[place >= 0 && place < Places
                ? place
                : throw new ArgumentOutOfRangeException(nameof(place), place, $"Things are in places 0 to {Places - 1}.")] = stack;
            Version++;
        }

        /// <summary>
        /// Between the bag and the chest, or within the chest: to a free place, onto the same Thing as far as it fits,
        /// or in exchange for another Thing. seenThere is null if the target looked empty.
        /// </summary>
        public bool Move(Bag bag, Place from, Thing seen, Place to, Thing seenThere) => Move(bag, from, seen, to, seenThere, false);

        /// <summary>Half, rounded up, to a free place or onto the same Thing as far as it fits.</summary>
        public bool MoveHalf(Bag bag, Place from, Thing seen, Place to, Thing seenThere) => Move(bag, from, seen, to, seenThere, true);

        /// <summary>
        /// To the other side, wherever there is room: from the bag into the chest, or from the chest into the bag.
        /// What does not fit stays.
        /// </summary>
        public bool Send(Bag bag, Place from, Thing seen)
        {
            Need(bag);
            if (IsGone || !from.CanHold || At(bag, from).Thing != seen)
                return false;
            return (from.IsInChest ? Take(bag, from.Number) : Give(bag, from.Number)) > 0;
        }

        /// <summary>
        /// Moves into the chest what lies in the bag's rows of the kinds that are in it already. Gives how many things.
        /// </summary>
        public int AddToWhatIsHere(Bag bag)
        {
            ItemKind[] here = stacks.Select(stack => stack.Kind).ToArray();
            return GiveRows(bag, here.Contains);
        }

        /// <summary>Moves into the chest all that lies in the bag's rows, as far as it fits. Gives how many things.</summary>
        public int PutAllIn(Bag bag) => GiveRows(bag, kind => true);

        /// <summary>Moves everything into the bag, as far as it fits. Gives how many things.</summary>
        public int TakeAll(Bag bag)
        {
            Need(bag);
            return IsGone ? 0 : Enumerable.Range(0, Places).Sum(place => Take(bag, place));
        }

        /// <summary>Joins and orders everything, as a Bag does.</summary>
        public void Sort()
        {
            if (IsGone)
                return;
            // The rows of a bag are as many as a chest has places.
            var rows = new Bag();
            for (int place = 0; place < Places; place++)
                rows.Put(Bag.QuickPlaces + place, stacks[place]);
            rows.Sort();
            Stack[] sorted = Enumerable.Range(Bag.QuickPlaces, Places).Select(place => rows[place]).ToArray();
            if (sorted.SequenceEqual(stacks))
                return;
            stacks = sorted;
            Version++;
        }

        /// <summary>Marks it "not for crafting", or no longer.</summary>
        public bool SetNotForCrafting(bool mark)
        {
            if (IsGone || NotForCrafting == mark)
                return false;
            NotForCrafting = mark;
            Version++;
            return true;
        }

        /// <summary>Only an empty chest can be taken away, and only once.</summary>
        public bool TakeAway()
        {
            if (IsGone || !IsEmpty)
                return false;
            IsGone = true;
            Version++;
            return true;
        }

        /// <summary>The chest as bytes, for the Guests and for the World's file. Not where it stands.</summary>
        public byte[] Pack() => PackedChest.Write(this);

        /// <summary>
        /// Makes this chest what the bytes say. Throws InvalidDataException, and changes nothing, if they are damaged,
        /// no chest, or made by a newer game.
        /// </summary>
        public void Unpack(byte[] packed) => Become(PackedChest.Read(packed));

        /// <summary>The other one is not used any more.</summary>
        internal void Become(Chest read)
        {
            stacks = read.stacks;
            NotForCrafting = read.NotForCrafting;
            Version++;
        }

        internal int CountOf(ItemKind kind) => stacks.Where(stack => stack.Kind == kind).Sum(stack => stack.Count);

        /// <summary>
        /// For Crafting: uses up so many of a kind, from the last place backwards. They are there. The very things go into
        /// spent, if there is one.
        /// </summary>
        internal void Use(ItemKind kind, int count, List<Stack> spent = null)
        {
            for (int place = Places - 1; place >= 0 && count > 0; place--)
            {
                if (stacks[place].Kind != kind)
                    continue;
                int used = Math.Min(count, stacks[place].Count);
                Crafting.Note(spent, stacks[place].With(used));
                Put(place, stacks[place].With(stacks[place].Count - used));
                count -= used;
            }
        }

        private static void Need(Bag bag)
        {
            if (bag == null)
                throw new ArgumentNullException(nameof(bag));
        }

        private bool Move(Bag bag, Place from, Thing seen, Place to, Thing seenThere, bool half)
        {
            Need(bag);
            // From the bag to the bag is the bag's own rule.
            if (IsGone || !from.CanHold || !to.CanHold || from.Equals(to) || !from.IsInChest && !to.IsInChest)
                return false;
            Stack source = At(bag, from), target = At(bag, to);
            if (source.IsNothing || source.Thing != seen || target.Thing != seenThere)
                return false;
            // A swap can put either end in the chest.
            if (to.IsInChest && Item.IsBun(source.Kind) || from.IsInChest && Item.IsBun(target.Kind))
                return false;
            if (to.IsInChest && !from.IsInChest && bag.IsFavourite(from.Number))
                return false;

            if (target.IsNothing || target.Thing == source.Thing)
            {
                int room = Item.Of(source.Kind).Largest - target.Count;
                int moved = Math.Min(half ? (source.Count + 1) / 2 : source.Count, room);
                if (moved == 0)
                    return false;
                Set(bag, to, source.With(target.Count + moved));
                Set(bag, from, source.With(source.Count - moved));
                return true;
            }
            // A swap puts the target where the source was, which may be in the chest.
            if (half || from.IsInChest && !to.IsInChest && bag.IsFavourite(to.Number))
                return false;
            Set(bag, to, source);
            Set(bag, from, target);
            return true;
        }

        private Stack At(Bag bag, Place place) => place.IsInChest ? stacks[place.Number] : bag[place.Number];

        // A bag's place that keeps something keeps its mark. Put clears it on an empty one.
        private void Set(Bag bag, Place place, Stack stack)
        {
            if (place.IsInChest)
                Put(place.Number, stack);
            else
                bag.Put(place.Number, stack, bag.IsFavourite(place.Number));
        }

        /// <summary>From one place of the bag into the chest, as far as it fits. Not a favourite. Gives how many.</summary>
        private int Give(Bag bag, int place)
        {
            Stack stack = bag[place];
            if (Item.IsBun(stack.Kind))
                return 0;
            if (bag.IsFavourite(place))
                return 0;
            Stack rest = Add(stack);
            if (rest.Count != stack.Count)
                bag.Put(place, rest);
            return stack.Count - rest.Count;
        }

        /// <summary>From one place of the chest into the bag, as far as it fits. Gives how many.</summary>
        private int Take(Bag bag, int place)
        {
            Stack stack = stacks[place];
            Stack rest = bag.Add(stack);
            if (rest.Count != stack.Count)
                Put(place, rest);
            return stack.Count - rest.Count;
        }

        // The quick bar is what the player has at hand: it stays.
        private int GiveRows(Bag bag, Func<ItemKind, bool> wanted)
        {
            Need(bag);
            return IsGone
                ? 0
                : Enumerable.Range(Bag.QuickPlaces, Bag.Places - Bag.QuickPlaces)
                    .Where(place => wanted(bag[place].Kind)).Sum(place => Give(bag, place));
        }

        /// <summary>Fills started stacks first, then free places. Gives back what did not fit.</summary>
        private Stack Add(Stack stack)
        {
            int before = stack.Count;
            for (int place = 0; place < Places; place++)
                Stack.Pour(ref stack, ref stacks[place]);
            int free = Array.FindIndex(stacks, one => one.IsNothing);
            if (free >= 0)
            {
                stacks[free] = stack;
                stack = default;
            }
            if (stack.Count != before)
                Version++;
            return stack;
        }
    }
}
