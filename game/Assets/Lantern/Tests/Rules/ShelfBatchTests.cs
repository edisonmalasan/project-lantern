using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>docs/sandbox/ticket-brewing-shelf.md (3I.1), proofs 4 to 6 on the Shelf alone: its time and its two exits.</summary>
    public sealed class ShelfBatchTests
    {
        private static readonly Spot Left = new Spot(4, 1), Right = new Spot(8, 1);
        private static readonly Body Player = new Body(6.5f, 1.5f, 0.8f, 0.8f);
        private static readonly int Rest = Recipe.All.Single(recipe => recipe.IsBatch).Number;

        private WorldObjects objects;
        private ShelfHost host;

        [SetUp]
        public void Start()
        {
            var world = new World(32, 32);
            for (int x = 0; x < world.Width; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
            objects = new WorldObjects(world);
            objects.Put(new WorldObject(ItemKind.BrewingShelf, Left));
            objects.Put(new WorldObject(ItemKind.BrewingShelf, Right));
            host = new ShelfHost(objects);
        }

        private Shelf On(Spot spot) => objects[spot].Shelf;

        private (bool Brews, int Waiting) Now(Spot spot) => (On(spot).Brews != null, On(spot).Waiting.Count);

        private void Starts(Spot spot, Refusal answer = Refusal.None)
        {
            var bag = new Bag();
            bag.Put(10, new Stack(ItemKind.Glass, 2));
            bag.Put(11, new Stack(ItemKind.Lampcap, 2));
            bag.Put(12, new Stack(ItemKind.Glowbud, 1));
            Assert.AreEqual(answer, host.Start(spot, Rest, Player, bag));
        }

        private static Bag FullButFor(int rests)
        {
            var bag = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, new Stack(ItemKind.Brick, 1));
            bag.Put(20, new Stack(ItemKind.RestPotion, rests));
            return bag;
        }

        // ---- Its time

        [Test]
        public void EachShelfHasItsOwnMinute()
        {
            Starts(Left);
            host.Passes(10);
            Starts(Right);
            host.Passes(49.99);
            Assert.AreEqual(((true, 0), (true, 0)), (Now(Left), Now(Right)));
            int version = objects.VersionOf(Chunk.Of(Left));
            host.Passes(0.01);
            Assert.AreEqual(((false, 2), (true, 0)), (Now(Left), Now(Right)));
            Assert.AreEqual(ItemKind.RestPotion, On(Left).Waiting.Kind);
            Assert.AreEqual((0, 0.0), (On(Left).Paid.Count, On(Left).Left), "what went in is gone");
            Assert.AreNotEqual(version, objects.VersionOf(Chunk.Of(Left)));
            host.Passes(1000);
            Assert.AreEqual(((false, 2), (false, 2)), (Now(Left), Now(Right)));
            Starts(Left, Refusal.Changed);
        }

        [Test]
        public void AMinuteOfSmallStepsIsAMinute()
        {
            Starts(Left);
            for (int step = 1; step < 6000; step++)
                host.Passes(0.01);
            Assert.AreEqual((true, 0), Now(Left));
            host.Passes(0.01);
            Assert.AreEqual((false, 2), Now(Left));
        }

        [Test]
        public void NoTimeAndTimeBackwardsChangeNothing()
        {
            Starts(Left);
            host.Passes(20);
            host.Passes(0);
            host.Passes(-15);
            Assert.AreEqual(40, On(Left).Left, 1e-9);
        }

        // As after opening a World: the batch was there before its Host.
        [Test]
        public void ABatchThatWasThereBeforeTheHostBrewsOn()
        {
            Starts(Left);
            host.Passes(20);
            var next = new ShelfHost(objects);
            next.Passes(39.99);
            Assert.AreEqual((true, 0), Now(Left));
            next.Passes(0.01);
            Assert.AreEqual((false, 2), Now(Left));
        }

        [Test]
        public void ASecondBatchHasAWholeMinuteAgain()
        {
            Starts(Left);
            host.Passes(50);
            Assert.AreEqual(Refusal.None, host.Finish(Left, 1));
            Assert.AreEqual(Refusal.None, host.Take(Left, new Bag()));
            Starts(Left);
            host.Passes(59.99);
            Assert.AreEqual((true, 0), Now(Left));
            host.Passes(0.01);
            Assert.AreEqual((false, 2), Now(Left));
        }

        // ---- Finishing it

        [Test]
        public void ItIsFinishedOnceForOneLightAndNeverAfterItsTime()
        {
            Assert.AreEqual((Refusal.Changed, Refusal.NothingThere), (host.Finish(Left, 9), host.Finish(new Spot(12, 1), 9)));
            Starts(Left);
            host.Passes(1);
            int version = objects.VersionOf(Chunk.Of(Left));
            Assert.AreEqual(Refusal.NoLight, host.Finish(Left, 0));
            Assert.AreEqual((true, 0, 59.0, version), (On(Left).Brews != null, On(Left).Waiting.Count, On(Left).Left, objects.VersionOf(Chunk.Of(Left))));
            Assert.AreEqual(Refusal.None, host.Finish(new Spot(Left.X + 1, Left.Y), 1));
            Assert.AreEqual((false, 2), Now(Left));
            Assert.AreEqual(0, On(Left).Paid.Count);
            Assert.AreNotEqual(version, objects.VersionOf(Chunk.Of(Left)));
            Assert.AreEqual(Refusal.Changed, host.Finish(Left, 9));

            Starts(Right);
            host.Passes(60);
            Assert.AreEqual((Refusal.Changed, Refusal.Changed), (host.Finish(Right, 1), host.Finish(Right, 0)), "it was free already");
        }

        // ---- Taking the bottles

        [TestCase(99, 0)]
        [TestCase(98, 1)]
        [TestCase(97, 2)]
        public void AsManyAreTakenAsFitAndTheOthersStay(int has, int takes)
        {
            Starts(Left);
            host.Passes(60);
            Bag bag = FullButFor(has);
            int version = objects.VersionOf(Chunk.Of(Left));

            Assert.AreEqual(takes == 0 ? Refusal.NoRoom : Refusal.None, host.Take(Left, bag));

            Assert.AreEqual((has + takes, 2 - takes), (bag.CountOf(ItemKind.RestPotion), On(Left).Waiting.Count));
            Assert.AreEqual(takes == 2, On(Left).IsEmpty);
            Assert.AreEqual(takes == 0, version == objects.VersionOf(Chunk.Of(Left)));
            if (takes < 2)
            {
                Starts(Left, Refusal.Changed);
                var friend = new Bag();
                Assert.AreEqual(Refusal.None, host.Take(Left, friend));
                Assert.AreEqual(2 - takes, friend.CountOf(ItemKind.RestPotion));
            }
            Assert.AreEqual(Refusal.Changed, host.Take(Left, new Bag()));
            Starts(Left);
        }

        [Test]
        public void OfTwoWithEmptyBagsTheFirstGetsBoth()
        {
            Starts(Left);
            host.Passes(60);
            Bag first = new Bag(), second = new Bag();
            Assert.AreEqual((Refusal.None, Refusal.Changed), (host.Take(new Spot(Left.X + 1, Left.Y), first), host.Take(Left, second)));
            Assert.AreEqual((2, 0), (first.CountOf(ItemKind.RestPotion), second.CountOf(ItemKind.RestPotion)));
        }

        [Test]
        public void NothingIsTakenBeforeItIsDoneNorWhereNoShelfIs()
        {
            var bag = new Bag();
            Assert.AreEqual((Refusal.Changed, Refusal.NothingThere), (host.Take(Left, bag), host.Take(new Spot(12, 1), bag)));
            Starts(Left);
            host.Passes(59.99);
            Assert.AreEqual(Refusal.Changed, host.Take(Left, bag));
            Assert.AreEqual((true, 0, 0), (On(Left).Brews != null, On(Left).Waiting.Count, bag.CountOf(ItemKind.RestPotion)));
        }
    }
}
