using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Whether something can be made now, and if not, why not. After Make and Upgrade: whether it was made.</summary>
    public readonly struct CraftAnswer
    {
        private static readonly ItemCount[] nothing = new ItemCount[0];
        private readonly IReadOnlyList<ItemCount> missing;

        /// <summary>It can be made; after Make and Upgrade, it was.</summary>
        public readonly bool Yes;

        /// <summary>The station that is needed and not near, or None.</summary>
        public readonly ItemKind Station;

        /// <summary>What there is not enough of, and how many more are needed.</summary>
        public IReadOnlyList<ItemCount> Missing => missing ?? nothing;

        /// <summary>Everything is there, but the result would not fit in the bag.</summary>
        public readonly bool NoRoom;

        /// <summary>There is no such recipe, or this one does not do that to what is in that place.</summary>
        public readonly bool WrongThing;

        /// <summary>Only from Check, for an upgrade: no weapon in the bag can take it.</summary>
        public readonly bool NoWeapon;

        /// <summary>
        /// How often the things at hand are enough, whether or not the results would fit. For an upgrade, which is one
        /// press on one weapon, simply 1 if the answer is yes and 0 if not.
        /// </summary>
        public readonly int Times;

        internal CraftAnswer(ItemKind station, IReadOnlyList<ItemCount> missing, int times, bool noRoom = false,
            bool noWeapon = false)
        {
            Station = station;
            this.missing = missing;
            Times = times;
            NoRoom = noRoom;
            NoWeapon = noWeapon;
            WrongThing = false;
            Yes = station == ItemKind.None && missing.Count == 0 && !noRoom && !noWeapon;
        }

        private CraftAnswer(bool wrongThing)
        {
            Station = ItemKind.None;
            missing = null;
            Times = 0;
            NoRoom = false;
            NoWeapon = false;
            WrongThing = wrongThing;
            Yes = false;
        }

        internal static CraftAnswer Wrong => new CraftAnswer(true);
    }

    /// <summary>
    /// Making things, from the bag first and then from the chests near by. A recipe is asked for by its number. Which
    /// chests and stations are near is said by the Host, from where it sees the player, never by a request. Chests
    /// come in the order in which they are used. Favourites, chests marked "not for crafting" and chests that are gone
    /// are left alone. All or nothing: if the answer is not yes, nothing has changed anywhere. For a recipe that grows
    /// its station (Recipe.GrowsItsStation) only the price is taken here: the Host grows the station in the same step.
    /// </summary>
    public static class Crafting
    {
        /// <summary>
        /// Whether Make would work. For an upgrade: whether Upgrade would work for some weapon in the bag, and if not,
        /// why not: no weapon can take it, or what CheckUpgrade says about the first that could.
        /// </summary>
        public static CraftAnswer Check(int recipe, Bag bag, IEnumerable<Chest> chests, IEnumerable<ItemKind> stations)
        {
            CraftAnswer answer = Try(recipe, null, bag, chests, stations, false);
            if (answer.WrongThing || Recipe.All[recipe].UpgradesTo == 0)
                return answer;

            CraftAnswer? refusal = null;
            for (int place = 1; place < Bag.Places; place++)
            {
                CraftAnswer one = CheckUpgrade(recipe, place, bag[place].Thing, bag, chests, stations);
                if (one.Yes)
                    return one;
                if (!one.WrongThing)
                    refusal ??= one;
            }
            return refusal ?? new CraftAnswer(answer.Station, answer.Missing, 0, noWeapon: true);
        }

        public static CraftAnswer Make(int recipe, Bag bag, IEnumerable<Chest> chests, IEnumerable<ItemKind> stations) =>
            Try(recipe, null, bag, chests, stations, true);

        /// <summary>
        /// What Upgrade would answer for this place of the bag, and nothing changes: for greying out a weapon before it
        /// is pressed.
        /// </summary>
        public static CraftAnswer CheckUpgrade(int recipe, int place, Thing seen, Bag bag, IEnumerable<Chest> chests,
            IEnumerable<ItemKind> stations) =>
            Try(recipe, (place, seen), bag, chests, stations, false);

        /// <summary>Makes the weapon stronger that the player saw in this place of the bag. One of them, if it is a stack.</summary>
        public static CraftAnswer Upgrade(int recipe, int place, Thing seen, Bag bag, IEnumerable<Chest> chests,
            IEnumerable<ItemKind> stations) =>
            Try(recipe, (place, seen), bag, chests, stations, true);

        /// <summary>
        /// For ShelfHost: takes what a batch costs, as Make does, and gives nothing for it. So a full bag is no hindrance.
        /// If the answer is yes, the very things that were taken are in paid.
        /// </summary>
        internal static CraftAnswer PayForBatch(int recipe, Bag bag, IEnumerable<Chest> chests, IEnumerable<ItemKind> stations,
            List<Stack> paid) =>
            Try(recipe, null, bag, chests, stations, true, paid);

        // paid is only there for a batch.
        private static CraftAnswer Try(int number, (int Place, Thing Seen)? weapon, Bag bag, IEnumerable<Chest> chests,
            IEnumerable<ItemKind> stations, bool forGood, List<Stack> paid = null)
        {
            if (bag == null)
                throw new ArgumentNullException(nameof(bag));
            if (chests == null)
                throw new ArgumentNullException(nameof(chests));
            if (stations == null)
                throw new ArgumentNullException(nameof(stations));
            // A batch is started on its Shelf, and never made here: or its bottles would be there at once.
            if (number < 0 || number >= Recipe.All.Count || Recipe.All[number].IsBatch != (paid != null))
                return CraftAnswer.Wrong;

            Recipe recipe = Recipe.All[number];
            bool upgrades = recipe.UpgradesTo > 0;
            // Make does not upgrade. Upgrade does not make: such a recipe upgrades to stage 0, which nothing is below.
            if (forGood && upgrades && !weapon.HasValue
                || weapon is { } named && !CanUpgrade(recipe, bag, named.Place, named.Seen))
                return CraftAnswer.Wrong;

            Chest[] near = Usable(chests);
            // Only the station itself grows: a later one does its work, but is it no longer.
            bool grows = recipe.GrowsItsStation;
            ItemKind station = recipe.Station == ItemKind.None
                || (grows ? stations.Contains(recipe.Station) : stations.Any(near => ObjectType.DoesTheWorkOf(near, recipe.Station)))
                    ? ItemKind.None : recipe.Station;
            var missing = new List<ItemCount>();
            int times = int.MaxValue;
            foreach (ItemCount need in recipe.Needs)
            {
                (int inBag, int inChests) = Have(bag, near, need.Kind);
                int have = inBag + inChests;
                times = Math.Min(times, have / need.Count);
                if (have < need.Count)
                    missing.Add(new ItemCount(need.Kind, need.Count - have));
            }
            // One press on one weapon or station, however much there is.
            int Often(bool yes) => upgrades || grows ? (yes ? 1 : 0) : times;
            var answer = new CraftAnswer(station, missing, Often(station == ItemKind.None && missing.Count == 0));
            if (!answer.Yes)
                return answer;

            // Everything happens to a copy of the bag first. What leaves it may make room for what comes.
            Bag after = bag.Copy();
            var fromChests = new List<ItemCount>();
            foreach (ItemCount need in recipe.Needs)
                fromChests.Add(new ItemCount(need.Kind, need.Count - UseFromBag(after, need.Kind, need.Count, paid)));
            // Check asks about an upgrade without a weapon first: then nothing is added, and it fits.
            bool fits = weapon is { } chosen ? Strengthen(after, chosen.Place, recipe.UpgradesTo)
                : grows || paid != null || AddResults(after, recipe);
            if (!fits)
                return new CraftAnswer(station, missing, Often(false), noRoom: true);
            if (!forGood)
                return answer;

            foreach (ItemCount rest in fromChests)
            {
                int left = rest.Count;
                foreach (Chest chest in near)
                {
                    int used = Math.Min(left, chest.CountOf(rest.Kind));
                    chest.Use(rest.Kind, used, paid);
                    left -= used;
                }
            }
            for (int place = 1; place < Bag.Places; place++)
                if (after[place] != bag[place])
                    bag.Put(place, after[place], after.IsFavourite(place));
            // What was made may have been put on.
            foreach (Tool tool in new[] { Tool.Pick, Tool.Axe, Tool.Hammer })
                if (after.Worn(tool) != bag.Worn(tool))
                    bag.PutOn(after.Worn(tool));
            return answer;
        }

        private static bool CanUpgrade(Recipe recipe, Bag bag, int place, Thing seen) =>
            Bag.CanHold(place) && !bag[place].IsNothing && bag[place].Thing == seen
            && Item.Of(seen.Kind).Group == ItemGroup.Weapon && seen.Stage < recipe.UpgradesTo;

        private static bool AddResults(Bag bag, Recipe recipe) =>
            recipe.Makes.All(made => bag.Add(new Stack(made.Kind, made.Count)).IsNothing);

        /// <summary>
        /// One of the weapons in this place gets the stage. It stays there if it was alone, and keeps its favourite mark.
        /// </summary>
        private static bool Strengthen(Bag bag, int place, int stage)
        {
            Stack stack = bag[place];
            Thing weapon = stack.Thing;
            var stronger = new Thing(weapon.Kind, stage, weapon.Tuning, weapon.Colour, weapon.Parts.ToArray());
            bool favourite = bag.IsFavourite(place);
            if (stack.Count == 1)
            {
                bag.Put(place, new Stack(stronger, 1), favourite);
                return true;
            }
            bag.Put(place, stack.With(stack.Count - 1), favourite);

            // To others that are the same, or to the first free place.
            int largest = Item.Of(weapon.Kind).Largest;
            for (int free = 0; free <= 1; free++)
                for (int to = 1; to < Bag.Places; to++)
                    if (free == 0 ? bag[to].Thing == stronger && bag[to].Count < largest : bag[to].IsNothing)
                    {
                        bag.Put(to, new Stack(stronger, bag[to].Count + 1), favourite || bag.IsFavourite(to));
                        return true;
                    }
            return false;
        }

        private static int InBag(Bag bag, ItemKind kind) =>
            Enumerable.Range(0, Bag.Places).Where(place => bag[place].Kind == kind && !bag.IsFavourite(place))
                .Sum(place => bag[place].Count);

        // The chests from which things are taken. One that is named twice counts once, or its things would be counted twice.
        internal static Chest[] Usable(IEnumerable<Chest> chests) =>
            chests.Where(chest => chest != null && !chest.IsGone && !chest.NotForCrafting).Distinct().ToArray();

        // What crafting may use of a kind, in the bag and in those chests.
        internal static (int InBag, int InChests) Have(Bag bag, Chest[] near, ItemKind kind) =>
            (InBag(bag, kind), near.Sum(chest => chest.CountOf(kind)));

        /// <summary>
        /// Uses up as many as are there, at most so many, from the last place backwards: the rows before the quick
        /// bar. Gives how many. The very things go into spent, if there is one.
        /// </summary>
        private static int UseFromBag(Bag bag, ItemKind kind, int count, List<Stack> spent)
        {
            int left = count;
            for (int place = Bag.Places - 1; place > Bag.ToolPlace && left > 0; place--)
            {
                if (bag[place].Kind != kind || bag.IsFavourite(place))
                    continue;
                int used = Math.Min(left, bag[place].Count);
                Note(spent, bag[place].With(used));
                bag.Put(place, bag[place].With(bag[place].Count - used));
                left -= used;
            }
            return count - left;
        }

        /// <summary>Things that are the same in every way are one stack.</summary>
        internal static void Note(List<Stack> spent, Stack used)
        {
            int same = spent?.FindIndex(one => one.Thing == used.Thing) ?? -1;
            if (same >= 0)
                spent[same] = used.With(spent[same].Count + used.Count);
            else
                spent?.Add(used);
        }
    }
}
