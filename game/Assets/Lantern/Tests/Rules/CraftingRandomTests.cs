using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class CraftingRandomTests
    {
        private const int Players = 4, ChestsInWorld = 3, Steps = 4000;

        /// <summary>One place of a bag or a chest, or one thing on the ground, as it was.</summary>
        private readonly struct Kept : IEquatable<Kept>
        {
            public readonly object Where;
            public readonly Stack Stack;
            public readonly bool Favourite;

            public Kept(object where, Stack stack, bool favourite = false)
            {
                Where = where;
                Stack = stack;
                Favourite = favourite;
            }

            public bool Equals(Kept other) => Equals(Where, other.Where) && Stack == other.Stack && Favourite == other.Favourite;
            public override bool Equals(object other) => other is Kept kept && Equals(kept);
            public override int GetHashCode() => HashCode.Combine(Where, Stack, Favourite);
            public override string ToString() => $"{Stack}{(Favourite ? ", favourite" : "")}";
        }

        private static IEnumerable<Kept> Of(Bag bag) =>
            Enumerable.Range(0, Bag.Places).Select(place => new Kept(bag, bag[place], bag.IsFavourite(place)))
                .Concat(bag.Gear.Select(worn => new Kept(bag, new Stack(worn.Value, 1))));

        private static IEnumerable<Kept> Of(Chest chest) => Enumerable.Range(0, Chest.Places).Select(place => new Kept(chest, chest[place]));

        private static Dictionary<Thing, long> Counted(IEnumerable<Kept> kept)
        {
            var counted = new Dictionary<Thing, long>();
            foreach (Kept one in kept)
                if (!one.Stack.IsNothing)
                    Add(counted, one.Stack.Thing, one.Stack.Count);
            return counted;
        }

        private static void Add(Dictionary<Thing, long> counts, Thing thing, long count) => counts[thing] = Get(counts, thing) + count;

        private static long Get(Dictionary<Thing, long> counts, Thing thing) => counts.TryGetValue(thing, out long had) ? had : 0;

        private static Bag Copy(Bag bag)
        {
            var copy = new Bag();
            copy.Unpack(bag.Pack());
            return copy;
        }

        private static Chest Copy(Chest chest)
        {
            var copy = new Chest();
            copy.Unpack(chest.Pack());
            return copy;
        }

        /// <summary>All that an answer says, for comparing two.</summary>
        private static string Said(CraftAnswer answer) =>
            $"yes {answer.Yes}, station {answer.Station}, missing {string.Join(" ", answer.Missing)}, no room {answer.NoRoom}, "
            + $"no weapon {answer.NoWeapon}, wrong {answer.WrongThing}, times {answer.Times}";

        /// <summary>
        /// For random bags and chests and every recipe: the check says yes exactly when the button works, and the same
        /// about why not.
        /// </summary>
        [Test]
        public void WhatTheCheckSaysIsWhatTheButtonDoes([Range(1, 3)] int seed)
        {
            var random = new Random(seed);
            T AnyOf<T>(IReadOnlyList<T> list) => list[random.Next(list.Count)];

            ItemKind[] needed = Recipe.All.SelectMany(recipe => recipe.Needs).Select(need => need.Kind).Distinct().ToArray();
            ItemKind[] made = Recipe.All.SelectMany(recipe => recipe.Makes).Select(one => one.Kind).Distinct()
                .Where(kind => Item.Of(kind).Group != ItemGroup.Weapon).ToArray();
            ItemKind[] weapons = { ItemKind.StrayHand, ItemKind.Springbow, ItemKind.NineSkips };
            var seen = new Dictionary<string, int>
            {
                { "made", 0 }, { "no room to make", 0 }, { "upgraded", 0 }, { "no weapon", 0 }, { "no room to upgrade", 0 }
            };

            for (int round = 0; round < 200; round++)
            {
                // A tight bag has no free place, and nothing in it that gets used up: that is where "no room" lives.
                bool tight = round % 5 == 0, unarmed = round % 5 == 1;
                var bag = new Bag();
                int filled = tight || random.Next(3) == 0 ? 100 : random.Next(101);
                for (int place = 1; place < Bag.Places; place++)
                {
                    if (random.Next(100) >= filled)
                        continue;
                    int what = random.Next(20);
                    ItemKind kind = what < 12 ? AnyOf(needed) : AnyOf(made);
                    int largest = Item.Of(kind).Largest;
                    Stack stack;
                    if (what >= 15 && !unarmed)
                    {
                        var weapon = new Thing(AnyOf(weapons), !tight && random.Next(4) == 0 ? 2 : 0);
                        stack = new Stack(weapon, tight ? random.Next(2, 4) : random.Next(3) == 0 ? random.Next(2, 4) : 1);
                    }
                    else
                    {
                        int size = tight ? 2 : random.Next(3);
                        stack = new Stack(kind, size == 0 ? random.Next(1, 9) : size == 1 ? random.Next(9, 41) : largest);
                    }
                    bag.Put(place, stack, random.Next(10) == 0);
                }
                if (tight)
                {
                    bag.Put(random.Next(1, 24), new Stack(AnyOf(weapons), 2));
                    bag.Put(random.Next(24, Bag.Places), new Stack(ItemKind.BrassBar, 999));
                }

                var chest = new Chest();
                for (int place = 0; place < Chest.Places; place++)
                    if (random.Next(4) == 0)
                    {
                        ItemKind kind = AnyOf(needed);
                        chest.Put(place, new Stack(kind, random.Next(1, Math.Min(40, Item.Of(kind).Largest) + 1)));
                    }
                if (random.Next(8) == 0)
                    chest.SetNotForCrafting(true);
                ItemKind[] near = new[] { ItemKind.Workbench, ItemKind.Forge2 }.Where(_ => random.Next(4) > 0).ToArray();

                foreach (Recipe recipe in Recipe.All)
                {
                    string where = $"round {round}, recipe {recipe.Number}";
                    CraftAnswer check = Crafting.Check(recipe.Number, bag, new[] { chest }, near);
                    if (recipe.UpgradesTo == 0)
                    {
                        CraftAnswer done = Crafting.Make(recipe.Number, Copy(bag), new[] { Copy(chest) }, near);
                        Assert.AreEqual(Said(done), Said(check), where);
                        seen["made"] += done.Yes ? 1 : 0;
                        seen["no room to make"] += done.NoRoom ? 1 : 0;
                        continue;
                    }

                    bool any = false, noRoom = false, allWrong = true;
                    for (int place = 1; place < Bag.Places; place++)
                    {
                        Thing thing = bag[place].Thing;
                        CraftAnswer one = Crafting.CheckUpgrade(recipe.Number, place, thing, bag, new[] { chest }, near);
                        CraftAnswer done = Crafting.Upgrade(recipe.Number, place, thing, Copy(bag), new[] { Copy(chest) }, near);
                        Assert.AreEqual(Said(done), Said(one), $"{where}, place {place}");
                        any |= done.Yes;
                        noRoom |= done.NoRoom;
                        allWrong &= done.WrongThing;
                    }
                    Assert.AreEqual((any, !any && noRoom, allWrong), (check.Yes, check.NoRoom, check.NoWeapon), where);
                    Assert.AreEqual(any ? 1 : 0, check.Times, where);
                    seen["upgraded"] += check.Yes ? 1 : 0;
                    seen["no weapon"] += check.NoWeapon ? 1 : 0;
                    seen["no room to upgrade"] += check.NoRoom ? 1 : 0;
                }
            }

            foreach (KeyValuePair<string, int> one in seen)
                Assert.GreaterOrEqual(one.Value, 5, one.Key);
        }

        /// <summary>
        /// Four players do anything at all over their bags, three chests, crafting and the ground, with wrong numbers
        /// and old views too. The books are kept here: after every step each thing is counted, and whatever was made
        /// cost exactly its recipe, out of the maker's own bag first and the chests near them after.
        /// </summary>
        [Test]
        public void WhateverFourPlayersDoNothingIsCopiedOrLostAndEveryMakingCostsItsRecipe([Range(1, 5)] int seed)
        {
            var random = new Random(seed);
            T AnyOf<T>(IReadOnlyList<T> list) => list[random.Next(list.Count)];

            // What recipes ask for comes often, so that things really get made.
            ItemKind[] needed = Recipe.All.SelectMany(recipe => recipe.Needs).Select(need => need.Kind).ToArray();
            Thing[] weapons = { ItemKind.StrayHand, ItemKind.Springbow, new Thing(ItemKind.StrayHand, tuning: Tuning.Airy) };
            Thing[] tools = { ItemKind.ScrapPick, ItemKind.Axe, ItemKind.SnipperHammer, new Thing(ItemKind.BellPick, colour: 3) };
            Thing[] spawned = needed.Distinct().Select(kind => (Thing)kind).Concat(weapons).Concat(tools).ToArray();
            // All that can ever exist here.
            Thing[] plain = spawned.Concat(Recipe.All.SelectMany(recipe => recipe.Makes).Select(made => (Thing)made.Kind))
                .Distinct().ToArray();
            Thing[] things = plain.Concat(plain.Where(thing => Item.Of(thing.Kind).Group == ItemGroup.Weapon && thing.Stage < 2)
                .Select(weapon => new Thing(weapon.Kind, 2, weapon.Tuning))).ToArray();
            Dictionary<Thing, long> there = things.ToDictionary(thing => thing, thing => 0L);

            Bag[] bags = Enumerable.Range(0, Players).Select(_ => new Bag()).ToArray();
            Chest[] chests = Enumerable.Range(0, ChestsInWorld).Select(_ => new Chest()).ToArray();
            var gone = new List<Chest>();
            var loose = new LooseItems();
            var done = new SortedDictionary<string, int>();
            double now = 0;

            IEnumerable<Kept> Everything() => bags.SelectMany(Of).Concat(chests.SelectMany(Of)).Concat(gone.SelectMany(Of))
                .Concat(loose.Ids.Select(id => new Kept(id, loose[id])));

            void Did(string what, bool worked)
            {
                if (worked)
                    done[what] = done.TryGetValue(what, out int times) ? times + 1 : 1;
            }

            for (int step = 0; step < Steps; step++)
            {
                now += random.NextDouble() * 0.3;
                int player = random.Next(Players);
                Bag bag = bags[player];
                // Now and then a request comes late, for a chest that was taken away meanwhile.
                Chest chest = gone.Count > 0 && random.Next(20) == 0 ? AnyOf(gone) : AnyOf(chests);

                // Mostly a place with something in it and what is really there; sometimes what a slow PC believes.
                int BagPlace()
                {
                    int[] used = Enumerable.Range(0, Bag.Places).Where(place => !bag[place].IsNothing).ToArray();
                    return used.Length == 0 || random.Next(4) == 0 ? random.Next(-1, Bag.Places + 1) : AnyOf(used);
                }
                Place AnyPlace()
                {
                    if (random.Next(2) == 0)
                        return Place.InBag(BagPlace());
                    int[] used = Enumerable.Range(0, Chest.Places).Where(place => !chest[place].IsNothing).ToArray();
                    return Place.InChest(used.Length == 0 || random.Next(3) == 0 ? random.Next(-1, Chest.Places + 1) : AnyOf(used));
                }
                Thing Seen(Place place)
                {
                    bool exists = place.Number >= 0 && place.Number < (place.IsInChest ? Chest.Places : Bag.Places);
                    if (!exists || random.Next(12) == 0)
                        return random.Next(3) == 0 ? null : AnyOf(things);
                    return place.IsInChest ? chest[place.Number].Thing : bag[place.Number].Thing;
                }

                int what = random.Next(12);
                switch (what)
                {
                    case 0:
                    case 1:
                        if (loose.Ids.Count() >= 100)
                            break;
                        Thing thing = random.Next(5) == 0 ? AnyOf(random.Next(3) == 0 ? tools : weapons) : (Thing)AnyOf(needed);
                        var found = new Stack(thing, random.Next(1, Math.Min(40, Item.Of(thing.Kind).Largest) + 1));
                        loose.Add(found, default);
                        there[thing] += found.Count;
                        break;
                    case 2:
                        int[] ids = loose.Ids.ToArray();
                        if (ids.Length > 0)
                            Did("picked up", loose.PickUp(AnyOf(ids), bag, player, now) > 0);
                        break;
                    case 3:
                        int from = BagPlace();
                        if (random.Next(4) == 0 && loose.Ids.Count() < LooseItems.Most)
                            Did("thrown", loose.Throw(bag, from, Seen(Place.InBag(from)), random.Next(-1, 100), player, now, default) != 0);
                        break;
                    case 4:
                        int to = random.Next(-1, Bag.Places + 1);
                        Thing seen = Seen(Place.InBag(from = BagPlace()));
                        if (random.Next(4) == 0)
                            Did("marked", bag.Mark(from, seen, random.Next(3) == 0));
                        else if (random.Next(8) == 0)
                            bag.Sort();
                        else if (random.Next(3) == 0)
                        {
                            int[] inBag = Enumerable.Range(1, Bag.Places - 1).Where(place => !bag[place].IsNothing && Item.Of(bag[place].Kind).Worn != WearKind.None).ToArray();
                            from = inBag.Length == 0 ? from : AnyOf(inBag);
                            Did("put on", bag.Wear(from, Seen(Place.InBag(from))));
                        }
                        else
                            Did("moved in the bag", random.Next(2) == 0 ? bag.Move(from, to, seen) : bag.MoveHalf(from, to, seen));
                        break;
                    case 5:
                    {
                        Place source = AnyPlace(), target = AnyPlace();
                        bool half = random.Next(2) == 0;
                        bool worked = half
                            ? chest.MoveHalf(bag, source, Seen(source), target, Seen(target))
                            : chest.Move(bag, source, Seen(source), target, Seen(target));
                        Did(half ? "half moved with a chest" : "moved with a chest", worked);
                        break;
                    }
                    case 6:
                    {
                        Place source = AnyPlace();
                        Did(source.IsInChest ? "sent to the bag" : "sent to the chest", chest.Send(bag, source, Seen(source)));
                        break;
                    }
                    case 7:
                        switch (random.Next(10))
                        {
                            case 0:
                            case 8:
                            case 9:
                                Did("added to what is there", chest.AddToWhatIsHere(bag) > 0);
                                break;
                            case 1: Did("put all in", chest.PutAllIn(bag) > 0); break;
                            case 2: Did("took all", chest.TakeAll(bag) > 0); break;
                            case 3: chest.Sort(); break;
                            case 4: Did("marked a chest", chest.SetNotForCrafting(random.Next(3) == 0)); break;
                            case 5:
                                // Somebody empties it first, or it would hardly ever be empty.
                                if (random.Next(2) == 0)
                                    chest.TakeAll(bag);
                                int at = Array.IndexOf(chests, chest);
                                if (at >= 0 && chest.TakeAway())
                                {
                                    gone.Add(chest);
                                    if (gone.Count > 3)
                                        gone.RemoveAt(0);
                                    chests[at] = new Chest();
                                    Did("took a chest away", true);
                                }
                                break;
                            case 6:
                                if (bag.Use(from = BagPlace(), seen = Seen(Place.InBag(from))))
                                {
                                    there[seen]--;
                                    Did("used up", true);
                                }
                                break;
                            case 7:
                                var opened = new Chest();
                                opened.Unpack(chest.Pack());
                                CollectionAssert.AreEqual(Of(chest).Select(one => one.Stack), Of(opened).Select(one => one.Stack));
                                break;
                        }
                        break;
                    default:
                    {
                        // The Host says what is near: some chests, now and then one twice or one that is gone.
                        List<Chest> near = chests.Where(_ => random.Next(3) > 0).OrderBy(_ => random.Next()).ToList();
                        if (near.Count > 0 && random.Next(5) == 0)
                            near.Add(near[0]);
                        if (gone.Count > 0 && random.Next(5) == 0)
                            near.Add(AnyOf(gone));
                        ItemKind[] stations = new[] { ItemKind.Workbench, ItemKind.Forge2 }.Where(_ => random.Next(4) > 0).ToArray();
                        Cost(random, bags, player, near, stations, chests, gone, there, Did);
                        break;
                    }
                }

                Kept[] kept = Everything().ToArray();
                Assert.IsFalse(kept.Any(one => one.Stack.IsNothing && one.Favourite), $"An empty favourite after step {step}.");
                Dictionary<Thing, long> counted = Counted(kept);
                Assert.IsTrue(counted.Keys.All(there.ContainsKey), $"Something from nowhere in step {step}.");
                foreach (Thing each in things)
                    if (there[each] != Get(counted, each))
                        Assert.Fail($"{each}: {there[each]} in the books, {Get(counted, each)} there, after step {step}, which was {what}.");
                Assert.IsTrue(gone.All(taken => taken.IsEmpty), $"Something went into a chest that is gone, step {step}.");
            }

            string[] all = { "added to what is there", "half moved with a chest", "made", "marked", "marked a chest", "moved in the bag",
                "moved with a chest", "out of a chest", "picked up", "put all in", "put on", "refused", "sent to the bag", "sent to the chest",
                "took a chest away", "took all", "thrown", "upgraded", "used up" };
            string[] rare = all.Where(one => !done.TryGetValue(one, out int times) || times < 5).ToArray();
            Assert.IsEmpty(rare, "Each thing really happened. " + string.Join(", ", done.Select(one => $"{one.Key} {one.Value}")));
        }

        /// <summary>One making or upgrading, and what it may and may not have changed.</summary>
        private static void Cost(Random random, Bag[] bags, int player, List<Chest> near, ItemKind[] stations, Chest[] chests,
            List<Chest> gone, Dictionary<Thing, long> there, Action<string, bool> did)
        {
            Bag bag = bags[player];
            // Mostly one that the Check says yes to, or hardly anything would be made.
            int number = random.Next(-1, Recipe.All.Count + 1);
            if (random.Next(4) > 0)
                for (int tried = 0; tried < Recipe.All.Count && !Crafting.Check(number, bag, near, stations).Yes; tried++)
                    number = (number + 1) % Recipe.All.Count;
            Recipe recipe = number >= 0 && number < Recipe.All.Count ? Recipe.All[number] : null;

            Chest[] usable = near.Where(chest => !chest.IsGone && !chest.NotForCrafting).Distinct().ToArray();
            object[] mayChange = usable.Cast<object>().Append(bag).ToArray();
            Kept[] Snapshot() => bags.SelectMany(Of).Concat(chests.SelectMany(Of)).Concat(gone.SelectMany(Of)).ToArray();
            Kept[] before = Snapshot();
            int[] versions = bags.Select(one => one.Version).Concat(chests.Select(one => one.Version)).ToArray();

            bool upgrade = recipe != null && recipe.UpgradesTo > 0;
            Thing weapon = null;
            CraftAnswer answer;
            if (upgrade)
            {
                int[] weaponsAt = Enumerable.Range(0, Bag.Places)
                    .Where(place => !bag[place].IsNothing && Item.Of(bag[place].Kind).Group == ItemGroup.Weapon).ToArray();
                int place = weaponsAt.Length == 0 || random.Next(6) == 0 ? random.Next(-1, Bag.Places + 1) : weaponsAt[random.Next(weaponsAt.Length)];
                weapon = place >= 0 && place < Bag.Places ? bag[place].Thing : null;
                answer = Crafting.Upgrade(number, place, weapon, bag, near, stations);
            }
            else
                answer = Crafting.Make(number, bag, near, stations);
            Kept[] after = Snapshot();

            if (!answer.Yes)
            {
                Assert.IsTrue(before.SequenceEqual(after), "Nothing changes after a no.");
                CollectionAssert.AreEqual(versions, bags.Select(one => one.Version).Concat(chests.Select(one => one.Version)));
                did("refused", true);
                return;
            }
            did(upgrade ? "upgraded" : "made", true);
            Assert.IsTrue(recipe.Station == ItemKind.None || stations.Contains(recipe.Station), "The station was near.");

            // What should have changed, over the maker's bag and the chests they may use.
            var change = new Dictionary<Thing, long>();
            foreach (ItemCount need in recipe.Needs)
                Add(change, need.Kind, -need.Count);
            // A station that grows stands in the World: nothing of it comes into a bag.
            if (!recipe.GrowsItsStation)
                foreach (ItemCount made in recipe.Makes)
                    Add(change, made.Kind, made.Count);
            if (upgrade)
            {
                Add(change, weapon, -1);
                Add(change, new Thing(weapon.Kind, recipe.UpgradesTo, weapon.Tuning, weapon.Colour), 1);
            }
            Dictionary<Thing, long> had = Counted(before.Where(kept => mayChange.Contains(kept.Where)));
            Dictionary<Thing, long> has = Counted(after.Where(kept => mayChange.Contains(kept.Where)));
            foreach (Thing thing in had.Keys.Union(has.Keys).Union(change.Keys))
                if (Get(had, thing) + Get(change, thing) != Get(has, thing))
                    Assert.Fail($"{thing}, recipe {number}: {Get(had, thing)}, then {Get(has, thing)}.");
            foreach (KeyValuePair<Thing, long> one in change)
                there[one.Key] += one.Value;

            // Every other bag and chest is as it was.
            Assert.IsTrue(before.Where(kept => !mayChange.Contains(kept.Where))
                .SequenceEqual(after.Where(kept => !mayChange.Contains(kept.Where))), "Somebody else's things moved.");
            foreach (ItemCount need in recipe.Needs)
            {
                Kept[] Mine(Kept[] all) => all.Where(kept => kept.Where == bag && kept.Stack.Kind == need.Kind).ToArray();
                Assert.AreEqual(Mine(before).Where(kept => kept.Favourite).Sum(kept => kept.Stack.Count),
                    Mine(after).Where(kept => kept.Favourite).Sum(kept => kept.Stack.Count), "Favourites are never used up.");
                long InChests(Kept[] all) =>
                    Get(Counted(all.Where(kept => kept.Where != bag && mayChange.Contains(kept.Where))), need.Kind);
                long fromChests = InChests(before) - InChests(after);
                if (fromChests > 0)
                {
                    Assert.IsEmpty(Mine(after).Where(kept => !kept.Favourite), "The bag is used up first.");
                    did("out of a chest", true);
                }
            }
        }
    }
}
