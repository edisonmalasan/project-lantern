using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>docs/sandbox/ticket-brewing-shelf.md (3I.1), proof 3: what a batch is paid with, and all of it or nothing.</summary>
    public sealed class ShelfHostTests
    {
        private const int Floor = 1;
        private const ItemKind Glass = ItemKind.Glass, Lampcap = ItemKind.Lampcap, Glowbud = ItemKind.Glowbud;
        private static readonly Spot ShelfAt = new Spot(31, Floor), Other = new Spot(28, Floor);
        // The middle of the chest there is exactly 16 Blocks from this player's.
        private static readonly Body Player = new Body(32.5f, Floor + 0.5f, 0.8f, 0.8f);
        private const int At16 = 48;

        private static readonly int Rest = Recipe.All.Single(recipe => recipe.Makes.Any(made => made.Kind == ItemKind.RestPotion)).Number;

        private World world;
        private WorldObjects objects;
        private ShelfHost host;
        private Bag bag;

        [SetUp]
        public void Start()
        {
            world = new World(2 * Chunk.Size, 6);
            for (int x = 0; x < world.Width; x++)
                world[new Spot(x, Floor - 1)] = new Block(BlockKind.Stone);
            objects = new WorldObjects(world);
            objects.Put(new WorldObject(ItemKind.BrewingShelf, ShelfAt));
            objects.Put(new WorldObject(ItemKind.BrewingShelf, Other));
            host = new ShelfHost(objects);
            bag = new Bag();
        }

        private Shelf ShelfOf(Spot spot) => objects[spot].Shelf;

        private Chest ChestAt(int x, bool isFound = false, params (int Place, Thing Thing, int Count)[] things)
        {
            var it = isFound ? new WorldObject(ObjectKind.Chest, new Spot(x, Floor)) : new WorldObject(ItemKind.Chest, new Spot(x, Floor));
            foreach ((int place, Thing thing, int count) in things)
                it.Chest.Put(place, new Stack(thing, count));
            objects.Put(it);
            return it.Chest;
        }

        private static Bag BagWith(params (ItemKind Kind, int Count)[] things)
        {
            var bag = new Bag();
            for (int i = 0; i < things.Length; i++)
                bag.Put(10 + i, new Stack(things[i].Kind, things[i].Count));
            return bag;
        }

        private static Bag FullBag()
        {
            var bag = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, new Stack(ItemKind.Brick, 1));
            return bag;
        }

        private static readonly (int, Thing, int)[] AllOfIt = { (0, Glass, 2), (1, Lampcap, 2), (2, Glowbud, 1) };

        private static string Said(IEnumerable<Stack> stacks) => string.Join(", ", stacks.Select(stack => $"{stack.Count} x {stack.Kind}"));

        private static Stack[] In(Chest chest) => Enumerable.Range(0, Chest.Places).Select(place => chest[place]).Where(stack => !stack.IsNothing).ToArray();

        // Everything there is, in the given bags, the chests and on the Shelves.
        private Dictionary<Thing, int> Everything(params Bag[] bags) => bags.SelectMany(bag => Enumerable.Range(1, Bag.Places - 1).Select(place => bag[place]))
            .Concat(objects.All.Where(it => it.Chest != null).SelectMany(it => In(it.Chest)))
            .Concat(objects.All.Where(it => it.Shelf != null).SelectMany(it => it.Shelf.Paid))
            .Where(stack => !stack.IsNothing).GroupBy(stack => stack.Thing).ToDictionary(same => same.Key, same => same.Sum(stack => stack.Count));

        private void AssertRefusedAndNothingChanged(Body player = default)
        {
            byte[] mine = bag.Pack();
            Chest[] chests = objects.All.Where(it => it.Chest != null).Select(it => it.Chest).ToArray();
            byte[][] before = chests.Select(chest => chest.Pack()).ToArray();
            int[] versions = chests.Select(chest => chest.Version).Append(bag.Version).ToArray();

            Assert.AreEqual(Refusal.Changed, host.Start(ShelfAt, Rest, player.Width > 0 ? player : Player, bag));

            Assert.IsTrue(ShelfOf(ShelfAt).IsEmpty);
            CollectionAssert.AreEqual(mine, bag.Pack());
            for (int i = 0; i < chests.Length; i++)
                CollectionAssert.AreEqual(before[i], chests[i].Pack(), $"chest {i}");
            CollectionAssert.AreEqual(versions, chests.Select(chest => chest.Version).Append(bag.Version));
        }

        [Test]
        public void OnlyAShelfHasAPlaceForABatchAndItStartsEmpty()
        {
            Assert.IsTrue(ShelfOf(ShelfAt).IsEmpty);
            Assert.IsNull(ShelfOf(ShelfAt).Brews);
            Assert.IsEmpty(ShelfOf(ShelfAt).Paid);
            Assert.AreEqual(0, ShelfOf(ShelfAt).Left);
            Assert.IsNull(new WorldObject(ItemKind.Workbench, new Spot(1, 1)).Shelf);
        }

        [Test]
        public void ItTakesAllFiveTogetherAndBrewsForAMinute([Values(0, 1)] int half)
        {
            bag = BagWith((Glass, 3), (Lampcap, 3), (Glowbud, 2));
            int version = objects.VersionOf(Chunk.Of(ShelfAt));

            Assert.AreEqual(Refusal.None, host.Start(new Spot(ShelfAt.X + half, Floor), Rest, Player, bag));

            Shelf shelf = ShelfOf(ShelfAt);
            Assert.AreEqual((false, Rest, 60.0), (shelf.IsEmpty, shelf.Brews.Number, shelf.Left));
            Assert.AreEqual("2 x Glass, 2 x Lampcap, 1 x Glowbud", Said(shelf.Paid));
            Assert.AreEqual((1, 1, 1, 0), (bag.CountOf(Glass), bag.CountOf(Lampcap), bag.CountOf(Glowbud), bag.CountOf(ItemKind.RestPotion)));
            Assert.AreNotEqual(version, objects.VersionOf(Chunk.Of(ShelfAt)), "its picture changes");
            Assert.IsTrue(ShelfOf(Other).IsEmpty);
        }

        [TestCase(Glass)]
        [TestCase(Lampcap)]
        [TestCase(Glowbud)]
        public void OneThingShortLeavesEverythingUntouched(ItemKind lacks)
        {
            int Of(ItemKind kind, int count) => kind == lacks ? count - 1 : count;
            bag.Put(10, new Stack(Glass, 1));
            bag.Put(11, new Stack(Lampcap, 1));
            var things = new List<(int, Thing, int)>();
            if (Of(Glass, 1) > 0)
                things.Add((0, Glass, 1));
            if (Of(Lampcap, 1) > 0)
                things.Add((1, Lampcap, 1));
            if (Of(Glowbud, 1) > 0)
                things.Add((2, Glowbud, 1));
            ChestAt(36, false, things.ToArray());
            AssertRefusedAndNothingChanged();
        }

        [Test]
        public void AFavouriteIsLeftAloneAndTheRestComesOutOfTwoChests()
        {
            bag.Put(40, new Stack(Lampcap, 2), favourite: true);
            bag.Put(12, new Stack(Lampcap, 1));
            Chest near = ChestAt(36, false, (0, Glass, 1), (1, Lampcap, 5)), far = ChestAt(40, false, (0, Glass, 4), (1, Glowbud, 1), (2, Lampcap, 3));
            Dictionary<Thing, int> before = Everything(bag);

            Assert.AreEqual(Refusal.None, host.Start(ShelfAt, Rest, Player, bag));

            Assert.AreEqual((2, true), (bag[40].Count, bag.IsFavourite(40)));
            Assert.IsTrue(bag[12].IsNothing);
            Assert.AreEqual("4 x Lampcap", Said(In(near)));
            Assert.AreEqual("3 x Glass, 3 x Lampcap", Said(In(far)));
            Assert.AreEqual("2 x Glass, 2 x Lampcap, 1 x Glowbud", Said(ShelfOf(ShelfAt).Paid));
            CollectionAssert.AreEquivalent(before, Everything(bag));
        }

        [Test]
        public void OnlyTheFavouritesAreNotEnough()
        {
            bag.Put(40, new Stack(Lampcap, 2), favourite: true);
            ChestAt(36, false, (0, Glass, 2), (1, Lampcap, 1), (2, Glowbud, 1));
            AssertRefusedAndNothingChanged();
        }

        // Its bottles or what a broken Shelf gives back must be just what was put in: so the very things, in the order in
        // which crafting uses things up.
        [Test]
        public void TheShelfKeepsTheVeryThingsFromTheLastPlaceBackwardsAndTheNearestChestFirst()
        {
            Thing Coloured(byte colour) => new Thing(Glass, colour: colour);
            bag = BagWith((Lampcap, 2), (Glowbud, 1));
            ChestAt(40, false, (39, Coloured(1), 5));
            Chest near = ChestAt(36, false, (3, Coloured(2), 5), (7, Coloured(3), 1));

            Assert.AreEqual(Refusal.None, host.Start(ShelfAt, Rest, Player, bag));

            CollectionAssert.AreEqual(new[] { new Stack(Coloured(3), 1), new Stack(Coloured(2), 1), new Stack(Lampcap, 2), new Stack(Glowbud, 1) },
                ShelfOf(ShelfAt).Paid);
            CollectionAssert.AreEqual(new[] { new Stack(Coloured(2), 4) }, In(near));

            bag = BagWith((Lampcap, 2), (Glowbud, 1));
            bag.Put(3, new Stack(Coloured(4), 1));
            bag.Put(30, new Stack(Coloured(5), 1));
            bag.Put(31, new Stack(Coloured(6), 1), favourite: true);
            Assert.AreEqual(Refusal.None, host.Start(Other, Rest, Player, bag));
            CollectionAssert.AreEqual(new[] { new Stack(Coloured(5), 1), new Stack(Coloured(4), 1) }, ShelfOf(Other).Paid.Take(2), "the bag before any chest");
        }

        [Test]
        public void AFullBagCanStartABatchFromAChest16BlocksAway()
        {
            bag = FullBag();
            byte[] before = bag.Pack();
            Chest chest = ChestAt(At16, false, AllOfIt);

            Assert.AreEqual(Refusal.None, host.Start(ShelfAt, Rest, Player, bag));

            Assert.IsTrue(chest.IsEmpty);
            Assert.IsFalse(ShelfOf(ShelfAt).IsEmpty);
            CollectionAssert.AreEqual(before, bag.Pack());
        }

        [Test]
        public void AChestALittleFartherThan16BlocksPaysNothing()
        {
            bag = FullBag();
            ChestAt(At16, false, AllOfIt);
            AssertRefusedAndNothingChanged(new Body(Player.X - 0.01f, Player.Y, Player.Width, Player.Height));
        }

        [Test]
        public void AFoundChestNeverPaysAndNeitherDoesOneNotForCrafting([Values] bool isFound)
        {
            Chest chest = ChestAt(36, isFound, AllOfIt);
            if (!isFound)
                chest.SetNotForCrafting(true);
            AssertRefusedAndNothingChanged();
        }

        // ---- One after the other: only one of two succeeds

        [Test]
        public void OfTwoStartsOnOneShelfTheSecondPaysNothing()
        {
            Bag first = BagWith((Glass, 2), (Lampcap, 2), (Glowbud, 1)), second = BagWith((Glass, 2), (Lampcap, 2), (Glowbud, 1));
            byte[] before = second.Pack();
            Assert.AreEqual((Refusal.None, Refusal.Changed), (host.Start(ShelfAt, Rest, Player, first), host.Start(ShelfAt, Rest, Player, second)));
            CollectionAssert.AreEqual(before, second.Pack());
            Assert.AreEqual("2 x Glass, 2 x Lampcap, 1 x Glowbud", Said(ShelfOf(ShelfAt).Paid));
        }

        [Test]
        public void TwoShelvesWithOneSupplyBrewOneBatch()
        {
            Chest chest = ChestAt(36, false, (0, Glass, 3), (1, Lampcap, 3), (2, Glowbud, 1));
            Bag mine = new Bag(), friends = new Bag();
            Dictionary<Thing, int> before = Everything(mine, friends);

            Assert.AreEqual((Refusal.None, Refusal.Changed), (host.Start(Other, Rest, Player, friends), host.Start(ShelfAt, Rest, Player, mine)));

            Assert.IsTrue(ShelfOf(ShelfAt).IsEmpty);
            Assert.AreEqual("1 x Glass, 1 x Lampcap", Said(In(chest)));
            CollectionAssert.AreEquivalent(before, Everything(mine, friends));
        }

        [Test]
        public void AStartAndAFriendWhoTakesTheGlowbudOutOfTheOpenChest([Values] bool friendIsFirst)
        {
            Chest chest = ChestAt(36, false, AllOfIt);
            var friends = new Bag();
            Dictionary<Thing, int> before = Everything(bag, friends);
            bool Withdraws() => chest.Send(friends, Place.InChest(2), Glowbud);

            if (friendIsFirst)
            {
                Assert.IsTrue(Withdraws());
                AssertRefusedAndNothingChanged();
            }
            else
            {
                Assert.AreEqual(Refusal.None, host.Start(ShelfAt, Rest, Player, bag));
                Assert.IsFalse(Withdraws());
            }
            CollectionAssert.AreEquivalent(before, Everything(bag, friends));
        }

        // ---- What is no Start

        [Test]
        public void OnlyABatchBrewsAndOnlyOnAShelf()
        {
            bag = BagWith((Glass, 20), (Lampcap, 20), (Glowbud, 20), (ItemKind.LeadPipe, 20), (ItemKind.BrassBar, 20), (ItemKind.Timber, 20));
            byte[] before = bag.Pack();
            objects.Put(new WorldObject(ItemKind.Workbench, new Spot(34, Floor)));

            for (int recipe = -1; recipe <= Recipe.All.Count; recipe++)
                if (recipe != Rest)
                    Assert.AreEqual(Refusal.Changed, host.Start(ShelfAt, recipe, Player, bag), $"recipe {recipe}");
            Assert.AreEqual(Refusal.NothingThere, host.Start(new Spot(34, Floor), Rest, Player, bag), "a Workbench");
            Assert.AreEqual(Refusal.NothingThere, host.Start(new Spot(37, Floor), Rest, Player, bag), "nothing");
            CollectionAssert.AreEqual(before, bag.Pack());
            Assert.IsTrue(ShelfOf(ShelfAt).IsEmpty);
        }
    }
}
