using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>docs/sandbox/ticket-brewing-shelf.md (3I.1), proofs 1 and 2: the tables, and the empty Shelf that stands.</summary>
    public sealed class BrewingShelfTests
    {
        private const int Floor = 1;
        // The right half stands in the next Chunk.
        private static readonly Spot Left = new Spot(Chunk.Size - 1, Floor), Right = new Spot(Chunk.Size, Floor);
        private static readonly Body Player = new Body(Chunk.Size + 0.5f, Floor + 0.4f, 0.8f, 0.8f);
        private static readonly Body[] Nobody = new Body[0];
        private static readonly ItemKind[] AtTheShelf = { ItemKind.BrewingShelf }, AtTheBench = { ItemKind.Workbench };

        private World world;
        private WorldObjects objects;
        private LooseItems loose;
        private ObjectHost host;
        private Bag bag;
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
            bag = new Bag();
            number = 0;
        }

        private ObjectAnswer Place(Spot spot, Thing thing, params Body[] others) =>
            host.Decide(1, ObjectRequest.Place(++number, spot, Player.X, Player.Y, 1, thing), Player, others, bag, Guid.NewGuid());

        private ObjectAnswer TakeBack(Spot spot) =>
            host.Decide(1, ObjectRequest.Take(++number, spot, Player.X, Player.Y, ObjectKind.BrewingShelf), Player, Nobody, bag, Guid.NewGuid());

        private static Recipe For(ItemKind made) => Recipe.All.Single(recipe => recipe.Makes.Any(one => one.Kind == made));

        private static Bag Holding(params (ItemKind Kind, int Count)[] things)
        {
            var bag = new Bag();
            for (int i = 0; i < things.Length; i++)
                bag.Put(10 + i, new Stack(things[i].Kind, things[i].Count));
            return bag;
        }

        // ---- 1. The tables

        [TestCase(4, true)]
        [TestCase(3, false)]
        public void SixGlassFourPipesAndTwoBarsMakeOneShelfAndOnePipeLessMakesNothing(int pipes, bool made)
        {
            Bag bag = Holding((ItemKind.Glass, 6), (ItemKind.LeadPipe, pipes), (ItemKind.BrassBar, 2));
            byte[] before = bag.Pack();

            CraftAnswer answer = Crafting.Make(For(ItemKind.BrewingShelf).Number, bag, new Chest[0], AtTheBench);

            Assert.AreEqual(made, answer.Yes);
            Assert.AreEqual(made ? 1 : 0, bag.CountOf(ItemKind.BrewingShelf));
            if (made)
                Assert.AreEqual((0, 0, 0), (bag.CountOf(ItemKind.Glass), bag.CountOf(ItemKind.LeadPipe), bag.CountOf(ItemKind.BrassBar)));
            else
                CollectionAssert.AreEqual(before, bag.Pack());
        }

        [Test]
        public void RestIsABatchAndNothingElseIs() =>
            CollectionAssert.AreEqual(new[] { For(ItemKind.RestPotion) }, Recipe.All.Where(recipe => recipe.IsBatch));

        // A forged request must never give bottles at once.
        [Test]
        public void NoOrdinaryCraftingGivesRestEvenBesideAShelf()
        {
            int rest = For(ItemKind.RestPotion).Number;
            Bag bag = Holding((ItemKind.Glass, 9), (ItemKind.Lampcap, 9), (ItemKind.Glowbud, 9), (ItemKind.StrayHand, 1));
            byte[] before = bag.Pack();

            foreach (CraftAnswer answer in new[]
            {
                Crafting.Check(rest, bag, new Chest[0], AtTheShelf),
                Crafting.Make(rest, bag, new Chest[0], AtTheShelf),
                Crafting.CheckUpgrade(rest, 13, ItemKind.StrayHand, bag, new Chest[0], AtTheShelf),
                Crafting.Upgrade(rest, 13, ItemKind.StrayHand, bag, new Chest[0], AtTheShelf)
            })
                Assert.AreEqual((false, true), (answer.Yes, answer.WrongThing));
            CollectionAssert.AreEqual(before, bag.Pack());
        }

        [Test]
        public void TheCraftingPageHasTheShelfAndNotTheBatch()
        {
            var who = new SavedCharacter(Guid.NewGuid(), "Wren", Holding((ItemKind.Glass, 9), (ItemKind.Lampcap, 9), (ItemKind.Glowbud, 9)));

            ItemKind[] rows = CraftPage.Of(who, new Chest[0], AtTheShelf).Rows.SelectMany(row => row.Recipe.Makes).Select(made => made.Kind).ToArray();

            CollectionAssert.Contains(rows, ItemKind.BrewingShelf);
            CollectionAssert.DoesNotContain(rows, ItemKind.RestPotion);
        }

        // ---- The one recipe whose bottles bring more than what they are made of: so nobody may buy it all for less.

        private static int Proceeds => For(ItemKind.RestPotion).Makes.Sum(made => made.Count * Prices.Pays(made.Kind).Coins);

        private static int? Cheapest(params (ResidentKind, ItemKind, int)[] offers) =>
            Brewing.CheapestToBuy(For(ItemKind.RestPotion).Needs, offers);

        [Test]
        public void WhoeverBuysAWholeBatchNeverEarnsByIt()
        {
            int? cost = Brewing.CheapestToBuy(For(ItemKind.RestPotion).Needs, Brewing.OnSale);
            Assert.IsTrue(cost == null || cost >= Proceeds, $"All that goes into two Rest potions is sold for {cost}, and they bring {Proceeds}: ask the Producer.");
        }

        [Test]
        public void TheCheapestBatchIsBoughtFromAllSellersTogether()
        {
            const ResidentKind Crumb = ResidentKind.Crumb, Peg = ResidentKind.Peg;
            Assert.AreEqual(12, Proceeds);
            Assert.AreEqual(12, Cheapest((Crumb, ItemKind.Glass, 2), (Peg, ItemKind.Lampcap, 2), (Crumb, ItemKind.Glowbud, 4)));
            Assert.AreEqual(11, Cheapest((Crumb, ItemKind.Glass, 2), (Peg, ItemKind.Lampcap, 2), (Crumb, ItemKind.Glowbud, 4), (Peg, ItemKind.Glowbud, 3)));
            Assert.IsNull(Cheapest((Crumb, ItemKind.Glass, 2), (Peg, ItemKind.Lampcap, 2)), "nobody has a glowbud");
        }

        [Test]
        public void EverythingOnSaleIsLookedAtAndTicketsCountAsNoCoins()
        {
            (ResidentKind, ItemKind, int)[] all = Brewing.OnSale.ToArray();
            CollectionAssert.IsSubsetOf(new[] { (ResidentKind.Crumb, ItemKind.LampOil, 4), (ResidentKind.Peg, ItemKind.Door, 12), (ResidentKind.None, ItemKind.OtherBoot, 0) }, all);
            Assert.AreEqual(Prices.Sold.Count + Stall.Stock.Count(good => good.IsOnSale), all.Length);
        }

        // ---- 2. It stands

        [Test]
        public void ItIsLikeTheWorkbench()
        {
            ObjectType shelf = ObjectType.Of(ItemKind.BrewingShelf), bench = ObjectType.Of(ItemKind.Workbench);
            Assert.AreEqual((ObjectKind.BrewingShelf, 2, 1, Hold.Ground, true, PondHead.Plank),
                (shelf.Kind, shelf.Width, shelf.Height, shelf.Hold, shelf.IsStation, shelf.Head));
            Assert.AreEqual((bench.Shines, bench.HoldsThread, bench.IsUsedUp, bench.IsForEach, bench.GrownFrom, bench.IsRoomTable),
                (shelf.Shines, shelf.HoldsThread, shelf.IsUsedUp, shelf.IsForEach, shelf.GrownFrom, shelf.IsRoomTable));
            Item item = Item.Of(ItemKind.BrewingShelf);
            Assert.AreEqual((ItemGroup.Block, 2, 99, true), (item.Group, item.Stage, item.Largest, item.PlacesObject));
            CollectionAssert.DoesNotContain(Uncle.Swallows, ItemKind.BrewingShelf, "he would keep only its kind and Spot");
        }

        [Test]
        public void ItNeedsGroundUnderBothHalvesAlsoAcrossAChunksEdge([Values] bool leftIsMissing)
        {
            bag.Put(1, new Stack(ItemKind.BrewingShelf, 1));
            var hole = new Spot(leftIsMissing ? Left.X : Right.X, Floor - 1);
            world[hole] = default;

            Assert.AreEqual(Refusal.NothingToHoldOn, Place(Left, ItemKind.BrewingShelf).Refusal);
            Assert.IsEmpty(objects.All);
            Assert.AreEqual(1, bag[1].Count);

            world[hole] = new Block(BlockKind.Stone, BlockShape.Platform);
            Assert.AreEqual(Refusal.None, Place(Left, ItemKind.BrewingShelf).Refusal, "what carries feet carries it");
            Assert.IsTrue(bag[1].IsNothing);
        }

        [Test]
        public void EitherHalfIsTheSameEmptyShelfAndASecondOverItSpendsNothing()
        {
            var blue = new Thing(ItemKind.BrewingShelf, colour: 7);
            bag.Put(1, new Stack(blue, 3));
            Assert.AreEqual(Refusal.None, Place(Left, blue, Player).Refusal, "one can stand in it");

            WorldObject it = objects[Left];
            Assert.AreSame(it, objects[Right]);
            Assert.AreEqual((ObjectKind.BrewingShelf, Left, blue), (it.Kind, it.Spot, it.Thing));
            Assert.IsNull(it.Chest);
            Assert.AreEqual(Guid.Empty, it.PlacedBy, "it is nobody's");
            CollectionAssert.AreEqual(AtTheShelf, objects.StationsNear(Player));

            foreach (Spot over in new[] { Left, Right, new Spot(Left.X - 1, Floor) })
                Assert.AreEqual(Refusal.Taken, Place(over, blue).Refusal, over.ToString());
            Assert.AreEqual((1, 2), (objects.All.Count(), bag[1].Count));
        }

        [Test]
        public void TakenBackEmptyAtEitherHalfItGivesItselfOnce([Values] bool atTheLeft)
        {
            var blue = new Thing(ItemKind.BrewingShelf, colour: 7);
            objects.Put(new WorldObject(blue, Left));

            ObjectAnswer answer = TakeBack(atTheLeft ? Left : Right);

            Assert.AreEqual(Refusal.None, answer.Refusal);
            Assert.IsEmpty(objects.All);
            Assert.IsNull(objects[Left]);
            Assert.IsNull(objects[Right]);
            CollectionAssert.AreEqual(new[] { new Stack(blue, 1) }, loose.Ids.Select(id => loose[id]));
            Assert.AreEqual(Refusal.NothingThere, TakeBack(Left).Refusal);
        }

        // As in ItemTests: a number between two kinds that no kind has is as unknown as one past the end.
        [Test]
        public void ANumberThatNoObjectHasIsUnknownAlsoBetweenTwoKinds()
        {
            ObjectKind[] kinds = Enum.GetValues(typeof(ObjectKind)).Cast<ObjectKind>().ToArray();
            for (int between = 1; between <= (int)kinds.Max() + 1; between++)
                if (!kinds.Contains((ObjectKind)between))
                {
                    Assert.Throws<ArgumentOutOfRangeException>(() => ObjectType.Of((ObjectKind)between), between.ToString());
                    Assert.AreEqual(Refusal.CannotBePlaced, objects.MayPlace((ObjectKind)between, Left, Player, Nobody), between.ToString());
                }
        }
    }
}
