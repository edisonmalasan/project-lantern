using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>docs/sandbox/ticket-brewing-shelf.md (3I.1), proof 7 on the Shelf alone: what lies there when it is gone.</summary>
    public sealed class ShelfRemovalTests
    {
        private const int Floor = 1;
        // The right half stands in the next Chunk.
        private static readonly Spot Left = new Spot(Chunk.Size - 1, Floor), Right = new Spot(Chunk.Size, Floor);
        private static readonly Body Player = new Body(Chunk.Size + 0.5f, Floor + 0.4f, 0.8f, 0.8f);
        private static readonly Body[] Nobody = new Body[0];
        private static readonly Thing Clear = ItemKind.Glass, Blue = new Thing(ItemKind.Glass, colour: 7);
        private static readonly int Rest = Recipe.All.Single(recipe => recipe.IsBatch).Number;

        public enum Way { TakenAtTheLeft, TakenAtTheRight, DugUnderTheLeft, DugUnderTheRight }

        private World world;
        private WorldObjects objects;
        private LooseItems loose;
        private ObjectHost host;
        private BlockHost blocks;
        private ShelfHost shelves;
        private int number;

        [SetUp]
        public void Start()
        {
            world = new World(2 * Chunk.Size, 6);
            for (int x = 0; x < world.Width; x++)
                world[new Spot(x, Floor - 1)] = new Block(BlockKind.Stone);
            objects = new WorldObjects(world);
            loose = new LooseItems();
            host = new ObjectHost(objects, loose);
            blocks = new BlockHost(world, objects, loose);
            shelves = new ShelfHost(objects);
            objects.Put(new WorldObject(ItemKind.BrewingShelf, Left));
            number = 0;
        }

        // The glass of this batch is of two kinds, so it is two stacks.
        private void Brews()
        {
            var bag = new Bag();
            bag.Put(10, new Stack(Clear, 1));
            bag.Put(11, new Stack(Blue, 1));
            bag.Put(12, new Stack(ItemKind.Lampcap, 2));
            bag.Put(13, new Stack(ItemKind.Glowbud, 1));
            Assert.AreEqual(Refusal.None, shelves.Start(Left, Rest, Player, bag));
        }

        private ObjectAnswer TakeBack(Spot spot) =>
            host.Decide(1, ObjectRequest.Take(++number, spot, Player.X, Player.Y, ObjectKind.BrewingShelf), Player, Nobody, new Bag(), Guid.NewGuid());

        private void Goes(Way way)
        {
            if (way == Way.TakenAtTheLeft || way == Way.TakenAtTheRight)
            {
                Assert.AreEqual(Refusal.None, TakeBack(way == Way.TakenAtTheLeft ? Left : Right).Refusal);
                return;
            }
            var under = new Spot(way == Way.DugUnderTheLeft ? Left.X : Right.X, Floor - 1);
            BlockAnswer answer = blocks.Decide(1, BlockRequest.Dig(++number, under, Player.X, Player.Y, 9, world[under]), Player, Nobody);
            Assert.AreEqual(Refusal.None, answer.Refusal);
            CollectionAssert.AreEquivalent(loose.Ids, answer.Drops.Select(drop => drop.Id), "the Host hears of each");
            Assert.IsTrue(answer.Drops.All(drop => drop.Spot == loose.At(drop.Id)));
        }

        // All that lies there but the ground that was dug, and at the foot of the Shelf.
        private List<Stack> AtItsFoot() =>
            loose.Ids.Where(id => loose.At(id) == Left).Select(id => loose[id]).ToList();

        private static readonly Stack Itself = new Stack(ItemKind.BrewingShelf, 1);
        private static readonly Stack[] WentIn =
        {
            Itself, new Stack(Clear, 1), new Stack(Blue, 1), new Stack(ItemKind.Lampcap, 2), new Stack(ItemKind.Glowbud, 1)
        };

        [Test]
        public void ABatchThatBrewsComesOutAsWhatWentIn([Values] Way way)
        {
            Brews();
            shelves.Passes(59.99);
            Goes(way);
            CollectionAssert.AreEquivalent(WentIn, AtItsFoot());
            AssertGoneForGood();
        }

        [Test]
        public void ADoneBatchComesOutAsTheBottlesThatAreLeft([Values] Way way, [Values(0, 1, 2)] int taken)
        {
            Brews();
            shelves.Passes(60);
            for (int i = 0; i < taken; i++)
                Assert.AreEqual(Refusal.None, shelves.Take(Left, RoomForOne()));
            Goes(way);
            CollectionAssert.AreEquivalent(taken == 2 ? new[] { Itself } : new[] { Itself, new Stack(ItemKind.RestPotion, 2 - taken) }, AtItsFoot());
            AssertGoneForGood();
        }

        private static Bag RoomForOne()
        {
            var bag = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, new Stack(ItemKind.Brick, 1));
            bag.Put(20, new Stack(ItemKind.RestPotion, 98));
            return bag;
        }

        // No time that passes, no late request and no other Shelf in its place brings anything more.
        private void AssertGoneForGood()
        {
            Assert.IsNull(objects[Left]);
            Assert.IsNull(objects[Right]);
            int[] lay = loose.Ids.ToArray();
            var bag = new Bag();
            Assert.AreEqual((Refusal.NothingThere, Refusal.NothingThere, Refusal.NothingThere),
                (shelves.Take(Left, bag), shelves.Finish(Left, 3), TakeBack(Left).Refusal));
            shelves.Passes(1000);
            Assert.AreEqual((0, 0), (bag.CountOf(ItemKind.RestPotion), bag.CountOf(ItemKind.Glass)));
            for (int x = Left.X; x <= Right.X; x++)
                world[new Spot(x, Floor - 1)] = new Block(BlockKind.Stone);
            objects.Put(new WorldObject(ItemKind.BrewingShelf, Left));
            shelves.Passes(1000);
            Assert.IsTrue(objects[Left].Shelf.IsEmpty);
            CollectionAssert.AreEqual(lay, loose.Ids);
        }

        [Test]
        public void ARemovedShelfIsNoLongerOnTheClock()
        {
            Brews();
            Shelf old = objects[Left].Shelf;
            Chunk chunk = Chunk.Of(Left);
            objects.Unpack(chunk, new WorldObjects(world).Pack(chunk));
            int version = objects.VersionOf(chunk);
            shelves.Passes(60);
            Assert.AreEqual(60, old.Left);
            Assert.AreEqual(version, objects.VersionOf(chunk));
            Assert.IsEmpty(loose.Ids, "Replacing a Chunk is not a fall.");
        }

        [Test]
        public void AKindAndASpotAloneCannotKeepABatchDuringAFight()
        {
            Brews();
            var ground = new BossGround(world, objects, loose);
            Assert.IsEmpty(ground.Swallows(new Area(Right.X, Floor, 1, 1), new[] { ItemKind.BrewingShelf }));
            Assert.AreEqual(4, objects[Left].Shelf.Paid.Count);
            Assert.IsEmpty(loose.Ids);
        }

        // ---- When as much lies in the World as may

        private void Lie(int many, ItemKind kind)
        {
            for (int i = 0; i < many; i++)
                loose.Add(new Stack(kind, 1), new Spot(3, Floor));
        }

        [Test]
        public void NoGlassOfASpillGoesForTheNextOfItsStacks()
        {
            Lie(LooseItems.Most, ItemKind.StrayHand);
            Brews();
            Thing oldest = objects[Left].Shelf.Paid.First(stack => stack.Kind == ItemKind.Glass).Thing;
            Goes(Way.TakenAtTheLeft);
            CollectionAssert.AreEquivalent(WentIn, AtItsFoot());
            Assert.AreEqual(LooseItems.Most + WentIn.Length, loose.Ids.Count());

            // From now on they are as any other Blocks: the oldest goes first.
            Lie(1, ItemKind.StrayHand);
            CollectionAssert.AreEquivalent(WentIn.Where(stack => stack.Thing != oldest), AtItsFoot());
            Lie(1, ItemKind.StrayHand);
            CollectionAssert.AreEquivalent(WentIn.Where(stack => stack.Kind != ItemKind.Glass), AtItsFoot());
        }

        [Test]
        public void ASpillStillPushesOutTheOldestBlocksFromBeforeIt()
        {
            Lie(4, ItemKind.Stone);
            Lie(LooseItems.Most - 4, ItemKind.StrayHand);
            int last = loose.Ids.Skip(3).First();
            Brews();
            Goes(Way.TakenAtTheRight);
            CollectionAssert.AreEquivalent(WentIn, AtItsFoot());
            Assert.IsTrue(loose[last].IsNothing, "all four went, each for one more");
            Assert.AreEqual(LooseItems.Most + 1, loose.Ids.Count());
        }
    }
}
