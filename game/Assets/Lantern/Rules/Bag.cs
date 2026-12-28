using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// What one player carries: 48 places, the first 8 of them the quick bar. The Host's bag is the true one; the
    /// player's PC shows a copy.
    /// A player's request names the place and the Thing they saw there. If something else is there by now, or the
    /// place does not exist, nothing changes and the answer is false. So a slow connection never moves a wrong thing,
    /// and numbers from another PC need no other check.
    /// </summary>
    public sealed class Bag
    {
        public const int Places = 48, QuickPlaces = 8;

        /// <summary>Pick, axe and hammer are worn. This place shows them and never holds anything.</summary>
        public const int ToolPlace = 0;

        private Stack[] stacks = new Stack[Places];
        private bool[] favourites = new bool[Places];
        // What is worn, tools too. A place with nothing in it is not here.
        private SortedDictionary<WearPlace, Thing> gear = new SortedDictionary<WearPlace, Thing>();

        /// <summary>Another number after every change. Whoever draws or sends the bag remembers the last one.</summary>
        public int Version { get; private set; } = 1;

        public const int DefaultAccessoryPlaces = 3, MostAccessoryPlaces = 7;
        public int AccessoryPlaces { get; private set; } = DefaultAccessoryPlaces;
        private byte hiddenAccessories;
        internal byte HiddenAccessories => hiddenAccessories;

        public bool IsHidden(WearPlace where) => where.Kind == WearKind.Accessory && IsOpen(where)
            && (hiddenAccessories & (1 << where.Number)) != 0;

        public bool SetHidden(WearPlace where, bool hidden)
        {
            if (where.Kind != WearKind.Accessory || !IsOpen(where) || IsHidden(where) == hidden)
                return false;
            hiddenAccessories ^= (byte)(1 << where.Number);
            Version++;
            return true;
        }

        public bool IsOpen(WearPlace where) => where.IsOpen
            && (where.Kind != WearKind.Accessory || where.Number < AccessoryPlaces);

        internal void OpenAccessoryPlaces(int upTo)
        {
            int count = Math.Min(upTo, MostAccessoryPlaces);
            if (count <= AccessoryPlaces)
                return;
            AccessoryPlaces = count;
            Version++;
        }

        public WearPlace? FirstFreeAccessory()
        {
            for (int i = 0; i < AccessoryPlaces; i++)
            {
                var where = new WearPlace(WearKind.Accessory, i);
                if (Worn(where) == null)
                    return where;
            }
            return null;
        }

        internal WearPlace? WhereToWear(Thing thing, WearPlace? wanted)
        {
            WearKind kind = Item.Of(thing.Kind).Worn;
            return wanted ?? (kind == WearKind.Accessory ? FirstFreeAccessory() : new WearPlace(kind));
        }

        public bool IsWearing(ItemKind kind)
        {
            bool Includes(Thing thing) => thing.Kind == kind || thing.Parts.Any(Includes);
            return gear.Values.Any(Includes);
        }

        public Stack this[int place] => stacks[place];

        /// <summary>A favourite is not sorted and not thrown away. It can be moved and used up.</summary>
        public bool IsFavourite(int place) => favourites[place];

        /// <summary>
        /// What a new character has: Stray Hand, two lamps, and the Scrap pick, the axe and the hammer on.
        /// </summary>
        public static Bag ToStartWith()
        {
            var bag = new Bag();
            bag.Put(1, new Stack(ItemKind.StrayHand, 1));
            bag.Put(2, new Stack(ItemKind.Lamp, 2));
            bag.PutOnTheFirstTools();
            return bag;
        }

        /// <summary>The tool that is worn, or null.</summary>
        public Thing Worn(Tool tool) => Worn(WearPlace.Of(tool));

        /// <summary>How good the worn one is. 0 if there is none.</summary>
        public int PowerOf(Tool tool) => Worn(tool) == null ? 0 : Item.Of(Worn(tool).Kind).Power;

        /// <summary>What is worn there, or null.</summary>
        public Thing Worn(WearPlace where) => gear.TryGetValue(where, out Thing thing) ? thing : null;

        /// <summary>Everything that is worn, tools too, in the order of the places.</summary>
        public IReadOnlyCollection<KeyValuePair<WearPlace, Thing>> Gear => gear;

        /// <summary>The Armour of all that is worn.</summary>
        public int ArmourPoints => gear.Values.Sum(Armour.Of);

        /// <summary>The set of which cage, coat and boots are worn, or None.</summary>
        public ArmourSet WornSet
        {
            get
            {
                ArmourSet Of(WearKind kind) => Worn(new WearPlace(kind)) is Thing piece ? Armour.SetOf(piece.Kind) : ArmourSet.None;
                ArmourSet set = Of(WearKind.Cage);
                return set == Of(WearKind.Coat) && set == Of(WearKind.Boots) ? set : ArmourSet.None;
            }
        }

        /// <summary>
        /// Puts on a tool or gear that lies in this place. The one that was worn goes into the bag. wanted: where to
        /// wear it, if not in the first place for its kind.
        /// </summary>
        public bool Wear(int place, Thing seen, WearPlace? wanted = null)
        {
            if (seen == null)
                return false;
            if (WhereToWear(seen, wanted) is not WearPlace where || !MayWear(place, seen, where))
                return false;
            Thing old = Worn(where);
            Stack rest = stacks[place].With(stacks[place].Count - 1);
            if (rest.IsNothing)
                Set(place, old == null ? default : new Stack(old, 1), false);
            else if (old != null && !Lay(new Stack(old, 1)).IsNothing)
                return false;
            else
                stacks[place] = rest;
            gear[where] = seen;
            Version++;
            return true;
        }

        /// <summary>Whether it is there, belongs there and is not worn there yet. Then only a full bag can be in the way.</summary>
        internal bool MayWear(int place, Thing seen, WearPlace where) =>
            Holds(place, seen) && IsOpen(where) && where.Fits(seen) && Worn(where) != seen;

        /// <summary>Takes off what they saw there, into the bag. False if it is another by now, or there is no room.</summary>
        public bool TakeOff(WearPlace where, Thing seen)
        {
            if (!IsOpen(where) || seen == null || Worn(where) != seen || !Lay(new Stack(seen, 1)).IsNothing)
                return false;
            gear.Remove(where);
            Version++;
            return true;
        }

        /// <summary>For a bag that is being opened. Throws if it cannot be worn there.</summary>
        internal void PutOn(WearPlace where, Thing thing)
        {
            if (!IsOpen(where) || !where.Fits(thing))
                throw new ArgumentException($"{thing} is not worn in {where}.", nameof(where));
            gear[where] = thing;
            Version++;
        }

        /// <summary>The same, in the first place for its kind.</summary>
        internal void PutOn(Thing thing)
        {
            PutOn(new WearPlace(Item.Of(thing.Kind).Worn), thing);
        }

        /// <summary>What a new character has, and whoever comes from the time before tools were things.</summary>
        internal void PutOnTheFirstTools()
        {
            PutOn(ItemKind.ScrapPick);
            PutOn(ItemKind.Axe);
            PutOn(ItemKind.Hammer);
        }

        /// <summary>For Crafting, which tries everything with a copy first.</summary>
        internal Bag Copy() => new Bag
        {
            stacks = (Stack[])stacks.Clone(), favourites = (bool[])favourites.Clone(),
            AccessoryPlaces = AccessoryPlaces, hiddenAccessories = hiddenAccessories,
            gear = new SortedDictionary<WearPlace, Thing>(gear)
        };

        /// <summary>How many of a kind lie in it, whatever their stage, Tuning, colour and parts. A worn tool does not.</summary>
        public int CountOf(ItemKind kind) => stacks.Where(stack => stack.Kind == kind).Sum(stack => stack.Count);

        /// <summary>
        /// Says what is in a place, whatever was there: for loading, and to give a new player their first things.
        /// Never for moving, or something is copied or lost.
        /// </summary>
        public void Put(int place, Stack stack, bool favourite = false)
        {
            if (!CanHold(place))
                throw new ArgumentOutOfRangeException(nameof(place), place, $"Things are in places 1 to {Places - 1}.");
            Set(place, stack, favourite);
            Version++;
        }

        /// <summary>
        /// Fills started stacks first, then free places: weapons, Blocks and buns look in the quick bar first, everything
        /// else in the rows. Gives back what did not fit, which must stay where it came from.
        /// A tool that is better than the worn one is put on, if there is room for the old one.
        /// </summary>
        public Stack Add(Stack stack)
        {
            int before = stack.Count;
            WearIfBetter(ref stack);
            stack = Lay(stack);
            if (stack.Count != before)
                Version++;
            return stack;
        }

        /// <summary>Whether at least one of these would fit in.</summary>
        public bool HasRoomFor(Stack stack) => FreePlace(1, Places) >= 0 || Copy().Add(stack) != stack;

        private void WearIfBetter(ref Stack stack)
        {
            Item item = stack.IsNothing ? null : Item.Of(stack.Kind);
            if (item == null || item.Tool == Tool.None || item.Power <= PowerOf(item.Tool))
                return;
            Thing old = Worn(item.Tool);
            if (old != null && !Lay(new Stack(old, 1)).IsNothing)
                return;
            gear[WearPlace.Of(item.Tool)] = stack.Thing;
            stack = stack.With(stack.Count - 1);
        }

        /// <summary>Into the places. Gives back what did not fit.</summary>
        private Stack Lay(Stack stack)
        {
            for (int place = 0; place < Places; place++)
                Stack.Pour(ref stack, ref stacks[place]);

            if (!stack.IsNothing)
            {
                bool forTheHand = Item.Of(stack.Kind).Group is ItemGroup.Weapon or ItemGroup.Block || Item.IsBun(stack.Kind);
                int free = forTheHand ? FreePlace(1, Places) : FreePlace(QuickPlaces, Places);
                if (free < 0)
                    free = FreePlace(1, Places);
                if (free >= 0)
                {
                    stacks[free] = stack;
                    stack = default;
                }
            }
            return stack;
        }

        /// <summary>To a free place, onto the same Thing as far as it fits, or in exchange for another Thing.</summary>
        public bool Move(int from, int to, Thing seen)
        {
            if (!Holds(from, seen) || !CanHold(to) || from == to)
                return false;
            if (stacks[to].Thing == seen)
                return PourPart(from, to, stacks[from].Count);

            Stack other = stacks[to];
            bool otherFavourite = favourites[to];
            Set(to, stacks[from], favourites[from]);
            Set(from, other, otherFavourite);
            Version++;
            return true;
        }

        /// <summary>Half, rounded up, to a free place or onto the same Thing as far as it fits.</summary>
        public bool MoveHalf(int from, int to, Thing seen) =>
            Holds(from, seen) && CanHold(to) && from != to && (stacks[to].IsNothing || stacks[to].Thing == seen)
            && PourPart(from, to, (stacks[from].Count + 1) / 2);

        /// <summary>Makes it a favourite, or no longer.</summary>
        public bool Mark(int place, Thing seen, bool favourite)
        {
            if (!Holds(place, seen) || favourites[place] == favourite)
                return false;
            favourites[place] = favourite;
            Version++;
            return true;
        }

        /// <summary>
        /// Uses up one, as placing a Block does. When it was the last, the next stack of the same Thing moves into its
        /// place, so that building goes on.
        /// </summary>
        public bool Use(int place, Thing seen)
        {
            if (!Holds(place, seen))
                return false;
            Stack rest = stacks[place].With(stacks[place].Count - 1);
            bool favourite = favourites[place];
            stacks[place] = rest;
            int next = rest.IsNothing ? Array.FindIndex(stacks, stack => stack.Thing == seen) : -1;
            if (next >= 0)
            {
                rest = stacks[next];
                favourite |= favourites[next];
                Set(next, default, false);
            }
            Set(place, rest, favourite);
            Version++;
            return true;
        }

        /// <summary>
        /// Joins and orders the rows by group, stage and name. The quick bar and favourites stay as they are.
        /// </summary>
        public void Sort()
        {
            int[] places = Enumerable.Range(QuickPlaces, Places - QuickPlaces).Where(place => !favourites[place]).ToArray();
            Stack[] before = places.Select(place => stacks[place]).ToArray();
            foreach (int place in places)
                stacks[place] = default;

            // The order of two that differ only in what is written last stays as it was.
            Stack[] ordered = before.Where(stack => !stack.IsNothing)
                .OrderBy(stack => Item.Of(stack.Kind).Group).ThenBy(stack => stack.Thing.Stage)
                .ThenBy(stack => Item.Of(stack.Kind).Name, StringComparer.Ordinal)
                .ThenBy(stack => stack.Thing.Tuning).ThenBy(stack => stack.Thing.Colour).ToArray();
            int used = 0;
            foreach (Stack one in ordered)
            {
                Stack stack = one;
                for (int i = 0; i < used; i++)
                    Stack.Pour(ref stack, ref stacks[places[i]]);
                if (!stack.IsNothing)
                    stacks[places[used++]] = stack;
            }
            if (!before.SequenceEqual(places.Select(place => stacks[place])))
                Version++;
        }

        /// <summary>The bag as bytes, for the player's own PC and for the character's file.</summary>
        public byte[] Pack() => PackedBag.Write(this);

        /// <summary>
        /// Makes this bag what the bytes say. Throws InvalidDataException, and changes nothing, if they are damaged,
        /// no bag, or made by a newer game.
        /// </summary>
        public void Unpack(byte[] packed)
        {
            Bag read = PackedBag.Read(packed);
            stacks = read.stacks;
            favourites = read.favourites;
            gear = read.gear;
            AccessoryPlaces = read.AccessoryPlaces;
            hiddenAccessories = read.hiddenAccessories;
            Version++;
        }

        /// <summary>
        /// Takes things out, for LooseItems.Throw, which puts them into the World in the same step. Nothing if it is
        /// a favourite.
        /// </summary>
        internal Stack Take(int place, Thing seen, int count)
        {
            if (count < 1 || !Holds(place, seen) || favourites[place])
                return default;
            Stack taken = stacks[place].With(Math.Min(count, stacks[place].Count));
            stacks[place] = stacks[place].With(stacks[place].Count - taken.Count);
            Version++;
            return taken;
        }

        /// <summary>
        /// Uses up so many of a kind that is money, favourites too, from the smallest piles first, which frees the most
        /// places. The caller has counted them.
        /// </summary>
        internal void Pay(ItemKind kind, int count)
        {
            foreach (int place in Enumerable.Range(0, Places).Where(place => stacks[place].Kind == kind)
                .OrderBy(place => stacks[place].Count).ToArray())
            {
                int paid = Math.Min(stacks[place].Count, count);
                Set(place, stacks[place].With(stacks[place].Count - paid), favourites[place]);
                count -= paid;
            }
            Version++;
        }

        internal static bool CanHold(int place) => place > ToolPlace && place < Places;

        internal bool Holds(int place, Thing seen) => CanHold(place) && !stacks[place].IsNothing && stacks[place].Thing == seen;

        private int FreePlace(int first, int end)
        {
            for (int place = first; place < end; place++)
                if (stacks[place].IsNothing)
                    return place;
            return -1;
        }

        /// <summary>Moves up to so many onto a free place or the same Thing. Both places are known to be right.</summary>
        private bool PourPart(int from, int to, int count)
        {
            int room = Item.Of(stacks[from].Kind).Largest - stacks[to].Count;
            int moved = Math.Min(count, room);
            if (moved == 0)
                return false;
            Stack source = stacks[from];
            bool favourite = favourites[from];
            Set(to, source.With(stacks[to].Count + moved), favourite || favourites[to]);
            Set(from, source.With(source.Count - moved), favourite);
            Version++;
            return true;
        }

        /// <summary>An empty place is never a favourite.</summary>
        private void Set(int place, Stack stack, bool favourite)
        {
            stacks[place] = stack;
            favourites[place] = favourite && !stack.IsNothing;
        }
    }
}
