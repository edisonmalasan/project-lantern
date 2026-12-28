using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Four players dig, build, furnish, take away, craft, carry and put on, all in one small World. The books are kept
    /// here, not asked from the rules: after every step each thing is counted wherever it can be.
    /// </summary>
    public sealed class WorldRandomTests
    {
        private const int Players = 4, Width = 40, Height = 14, Steps = 20_000;
        private static readonly Guid Id = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");

        [Test]
        public void WhateverFourPlayersDoToAWorldEveryThingIsThereExactlyOnce([Range(1, 6)] int seed)
        {
            var random = new Random(seed);
            T AnyOf<T>(IReadOnlyList<T> list) => list[random.Next(list.Count)];

            var saved = new SavedWorld(Id, "Old Harbour", new World(Width, Height));
            World world = saved.World;
            WorldObjects objects = saved.Objects;
            BlockKind[] ground = { BlockKind.Stone, BlockKind.Timber, BlockKind.Rubble, BlockKind.BrassOre, BlockKind.Silt, BlockKind.HouseTimber };
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < 4; y++)
                    world[new Spot(x, y)] = new Block(AnyOf(ground), wall: WallKind.Stone);
                world[new Spot(x, 6)] = x % 8 < 5 ? new Block(BlockKind.Timber, BlockShape.Platform) : new Block(BlockKind.Stone);
                world[new Spot(x, 11)] = new Block(AnyOf(ground));
            }
            var ofTheWorld = new List<WorldObject>
            {
                new WorldObject(ObjectKind.Tree, new Spot(3, 4), 2), new WorldObject(ObjectKind.Lamp, new Spot(9, 4)),
                new WorldObject(ObjectKind.Chest, new Spot(14, 4)), new WorldObject(ObjectKind.Pot, new Spot(20, 4)),
                new WorldObject(ObjectKind.Hook, new Spot(25, 9)), new WorldObject(ObjectKind.StreetLamp, new Spot(30, 1))
            };
            ofTheWorld.ForEach(objects.Put);

            var loose = new LooseItems();
            var blocks = new BlockHost(world, objects, loose);
            var host = new ObjectHost(objects, loose);
            Bag[] bags = Enumerable.Range(0, Players).Select(_ => Bag.ToStartWith()).ToArray();
            Guid[] characters = bags.Select(_ => Guid.NewGuid()).ToArray();
            int number = 0;
            double now = 0;

            // The books: how many of each thing there are, outside of Blocks.
            var there = new Dictionary<Thing, int>();
            void Book(Thing thing, int count) => there[thing] = (there.TryGetValue(thing, out int had) ? had : 0) + count;
            foreach (Thing thing in new Thing[] { ItemKind.StrayHand, ItemKind.ScrapPick, ItemKind.Axe, ItemKind.Hammer })
                Book(thing, Players);
            Book(ItemKind.Lamp, 2 * Players);

            Dictionary<Thing, int> Counted()
            {
                var counted = new Dictionary<Thing, int>();
                void Count(Stack stack)
                {
                    if (!stack.IsNothing)
                        counted[stack.Thing] = (counted.TryGetValue(stack.Thing, out int had) ? had : 0) + stack.Count;
                }
                foreach (Bag bag in bags)
                {
                    for (int place = 0; place < Bag.Places; place++)
                        Count(bag[place]);
                    foreach (Thing worn in bag.Gear.Select(one => one.Value))
                        Count(new Stack(worn, 1));
                }
                foreach (WorldObject it in objects.All)
                {
                    if (!it.IsOfTheWorld)
                        Count(new Stack(it.Thing, 1));
                    for (int place = 0; it.Chest != null && place < Chest.Places; place++)
                        Count(it.Chest[place]);
                }
                foreach (int id in loose.Ids)
                    Count(loose[id]);
                return counted;
            }

            var done = new SortedDictionary<string, int>();
            void Did(string what, bool worked)
            {
                if (worked)
                    done[what] = done.TryGetValue(what, out int times) ? times + 1 : 1;
            }

            // What recipes need, everything that is worn, and everything that stands, some of it in a colour.
            Thing[] found = Recipe.All.SelectMany(recipe => recipe.Needs).Select(need => (Thing)need.Kind)
                .Concat(Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1).Where(kind => Item.Of(kind).PlacesObject || Item.Of(kind).Worn != WearKind.None).Select(kind => new Thing(kind, colour: (byte)random.Next(3))))
                .ToArray();

            Thing[] special = { ItemKind.Door, ItemKind.Door, ItemKind.Door, ItemKind.Chest };

            for (int step = 0; step < Steps; step++)
            {
                now += 0.3;
                int player = random.Next(Players);
                Bag bag = bags[player];
                var at = new Body(random.Next(1, Width - 1) + 0.5f, random.Next(4, Height - 1) + 0.9f, 0.8f, 1.8f);
                Spot Near() => new Spot((int)at.X + random.Next(-5, 6), (int)at.Y + random.Next(-5, 6));
                int PlaceWith(Func<Item, bool> wanted)
                {
                    int[] places = Enumerable.Range(1, Bag.Places - 1).Where(place => !bag[place].IsNothing && wanted(Item.Of(bag[place].Kind))).ToArray();
                    return places.Length == 0 ? random.Next(-1, Bag.Places + 1) : AnyOf(places);
                }
                Thing Seen(int place) => place < 0 || place >= Bag.Places || random.Next(20) == 0 ? AnyOf(found) : bag[place].Thing;
                void UseDoor(WorldObject door) =>
                    Did("used a door", host.Decide(player, ObjectRequest.UseDoor(++number, door.Spot, at.X, at.Y, !door.IsOpen), at, new Body[0], bag, characters[player]).Refusal == Refusal.None);
                bool isCrowded = loose.Ids.Count() > LooseItems.Most - 50;

                int what = random.Next(12);
                switch (what)
                {
                    case 0:
                        if (isCrowded)
                            break;
                        // Doors and chests more often: they do more than stand.
                        Thing lucky = random.Next(3) == 0 ? AnyOf(special) : AnyOf(found);
                        int many = random.Next(1, Item.Of(lucky.Kind).PlacesObject || Item.Of(lucky.Kind).Worn != WearKind.None ? 3 : 30);
                        loose.Add(new Stack(lucky, many), default);
                        Book(lucky, many);
                        break;
                    case 1:
                    case 2:
                        int[] ids = loose.Ids.ToArray();
                        if (ids.Length > 0)
                            Did("picked up", loose.PickUp(AnyOf(ids), bag, player, now) > 0);
                        break;
                    case 3:
                    case 4:
                    {
                        if (isCrowded)
                            break;
                        // Often from under something that a player put down, so that it falls.
                        Spot[] under = objects.All.Where(it => !it.IsOfTheWorld).Select(it => new Spot(it.Spot.X, it.Spot.Y - 1)).Where(at.Reaches).ToArray();
                        Spot spot = under.Length > 0 && random.Next(4) == 0 ? AnyOf(under) : Near();
                        Block before = world[spot];
                        BlockAnswer dug = blocks.Decide(player, BlockRequest.Dig(++number, spot, at.X, at.Y, bag.PowerOf(Tool.Pick), before), at, new Body[0]);
                        if (dug.Refusal != Refusal.None)
                            break;
                        bool isPlatform = before.Shape == BlockShape.Platform;
                        Book(isPlatform ? ItemKind.Platform : before.Kind == BlockKind.HouseTimber ? ItemKind.Timber : (ItemKind)Enum.Parse(typeof(ItemKind), before.Kind.ToString()), 1);
                        Did(isPlatform ? "dug a platform" : "dug", true);
                        Did("something fell", dug.Drops.Count > 1);
                        break;
                    }
                    case 5:
                    {
                        // Taking the Block out of the bag is still the caller's work.
                        int place = PlaceWith(item => item.Block != BlockKind.None);
                        Item item = place < 1 || place >= Bag.Places || bag[place].IsNothing ? null : Item.Of(bag[place].Kind);
                        if (item == null || item.Block == BlockKind.None)
                            break;
                        BlockAnswer placed = blocks.Decide(player, BlockRequest.Place(++number, Near(), at.X, at.Y, item.Block, item.Shape), at, new Body[0]);
                        if (placed.Refusal != Refusal.None)
                            break;
                        Book(bag[place].Thing, -1);
                        Assert.IsTrue(bag.Use(place, bag[place].Thing));
                        Did("built", true);
                        break;
                    }
                    case 6:
                    case 7:
                    {
                        bool isSpecial = random.Next(3) == 0;
                        int place = PlaceWith(item => isSpecial ? item == Item.Of(ItemKind.Door) || item == Item.Of(ItemKind.Chest) : item.PlacesObject);
                        Thing seen = Seen(place);
                        // Only on the ground is it low enough for a door.
                        Spot spot = seen != null && seen.Kind == ItemKind.Door ? new Spot(Near().X, 4) : Near();
                        ObjectAnswer put = host.Decide(player, ObjectRequest.Place(++number, spot, at.X, at.Y, place, seen), at, new Body[0], bag, characters[player]);
                        Did("put down", put.Refusal == Refusal.None);
                        // Try each new door before a later action can take it or dig away its support.
                        if (put.Refusal == Refusal.None && put.Truth.Kind == ObjectKind.Door)
                            UseDoor(put.Truth);
                        if (put.Refusal == Refusal.None && put.Truth.Kind == ObjectKind.Chest)
                            Assert.AreEqual(characters[player], put.Truth.PlacedBy);
                        break;
                    }
                    case 8:
                    {
                        if (isCrowded)
                            break;
                        WorldObject[] near = objects.All.Where(it => it.Spots.Any(at.Reaches)).ToArray();
                        if (near.Length == 0)
                            break;
                        WorldObject door = Array.Find(near, one => one.Kind == ObjectKind.Door);
                        WorldObject full = Array.Find(near, one => one.Chest != null && !one.IsOfTheWorld && !one.Chest.IsEmpty);
                        WorldObject it = full != null && random.Next(2) == 0 ? full : AnyOf(near);
                        if (door != null)
                            UseDoor(door);
                        if (random.Next(5) == 0)
                        {
                            Did("asked another thing to be a door", host.Decide(player, ObjectRequest.UseDoor(++number, it.Spot, at.X, at.Y, random.Next(2) == 0), at, new Body[0], bag, characters[player]).Refusal == Refusal.None);
                            break;
                        }
                        Refusal taken = host.Decide(player, ObjectRequest.Take(++number, it.Spot, at.X, at.Y, it.Kind), at, new Body[0], bag, characters[player]).Refusal;
                        Did("taken away", taken == Refusal.None);
                        Did("a chest was not empty", taken == Refusal.NotEmpty);
                        break;
                    }
                    case 9:
                    {
                        Chest[] near = objects.ChestsNear(at).ToArray();
                        if (near.Length == 0)
                            break;
                        Chest chest = AnyOf(near);
                        Did("into a chest", random.Next(2) == 0 ? chest.PutAllIn(bag) > 0 : chest.AddToWhatIsHere(bag) > 0);
                        if (random.Next(4) == 0)
                            Did("out of a chest", chest.TakeAll(bag) > 0);
                        break;
                    }
                    case 10:
                    {
                        Chest[] near = objects.ChestsNear(at).ToArray();
                        ItemKind[] stations = objects.StationsNear(at).ToArray();
                        Recipe[] can = Recipe.All.Where(recipe => recipe.UpgradesTo == 0 && Crafting.Check(recipe.Number, bag, near, stations).Yes).ToArray();
                        if (can.Length == 0)
                            break;
                        Recipe chosen = AnyOf(can);
                        Assert.IsTrue(Crafting.Make(chosen.Number, bag, near, stations).Yes);
                        foreach (ItemCount need in chosen.Needs)
                            Book(need.Kind, -need.Count);
                        // A grown station is not in the bag: only the Host grows the one that stands.
                        if (!chosen.GrowsItsStation)
                            foreach (ItemCount one in chosen.Makes)
                                Book(one.Kind, one.Count);
                        Did("made", true);
                        break;
                    }
                    default:
                    {
                        int place = PlaceWith(item => item.Worn != WearKind.None);
                        if (random.Next(2) == 0)
                            Did("put on", bag.Wear(place, Seen(place)));
                        else if (!isCrowded)
                            Did("thrown", loose.Throw(bag, place = random.Next(1, Bag.Places), Seen(place), random.Next(1, 50), player, now, default) != 0);
                        break;
                    }
                }

                Dictionary<Thing, int> counted = Counted();
                foreach (Thing thing in there.Keys.Union(counted.Keys))
                {
                    there.TryGetValue(thing, out int books);
                    counted.TryGetValue(thing, out int real);
                    if (books != real)
                        Assert.Fail($"{thing}: {books} in the books, {real} there, after step {step}, which was {what}.");
                }
                foreach (WorldObject it in ofTheWorld)
                    Assert.AreSame(it, objects[it.Spot], $"What the World set stays, step {step}.");
                foreach (WorldObject it in objects.All)
                    Assert.IsTrue(it.Spots.All(spot => objects[spot] == it), $"{it} has all its Spots, step {step}.");
            }

            string[] all = { "a chest was not empty", "built", "dug", "dug a platform", "into a chest", "made", "out of a chest", "picked up",
                "put down", "put on", "something fell", "taken away", "thrown", "used a door" };
            string[] rare = all.Where(one => !done.TryGetValue(one, out int times) || times < 3).ToArray();
            Assert.IsEmpty(rare, "Each thing really happened. " + string.Join(", ", done.Select(one => $"{one.Key} {one.Value}")));

            // And all of it is in the file.
            var disk = new PretendDisk();
            new Saves(disk).Save(saved, new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc));
            SavedWorld opened = new Saves(disk).OpenWorld(Id).It;
            foreach (Chunk chunk in world.Chunks)
            {
                Assert.AreEqual(world.Pack(chunk), opened.World.Pack(chunk));
                Assert.AreEqual(objects.Pack(chunk), opened.Objects.Pack(chunk));
            }
        }
    }
}
