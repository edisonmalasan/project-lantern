using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The ground after a fight in open land goes back to how it stood when the boss woke: docs/sandbox/boss-fights.md,
    /// section 1. The place is columns 5 to 14 and rows 5 to 14, and its highest Blocks are in row 9.
    /// </summary>
    public sealed class BossGroundTests
    {
        private const int Grass = 9;
        private static readonly Area Place = new Area(5, 5, 10, 10);
        private static readonly Body[] Nobody = new Body[0];

        private World world;
        private WorldObjects objects;
        private LooseItems loose;
        private BossGround ground;

        [SetUp]
        public void AFlatPlace()
        {
            world = new World(20, 20);
            for (int x = 0; x < 20; x++)
                for (int y = 0; y <= Grass; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Silt, wall: WallKind.Stone);
            objects = new WorldObjects(world);
            loose = new LooseItems();
            ground = new BossGround(world, objects, loose);
        }

        private void Dig(int x, int fromY, int toY)
        {
            for (int y = fromY; y <= toY; y++)
                world[new Spot(x, y)] = world[new Spot(x, y)].Dug();
        }

        private void Put(int x, int y, BlockKind kind = BlockKind.Timber) => world[new Spot(x, y)] = world[new Spot(x, y)].Placed(kind);

        private BlockKind At(int x, int y) => world[new Spot(x, y)].Kind;

        private static Body Standing(int x, int feet) => new Body(x + 0.5f, feet + 0.4f, 0.8f, 0.8f);

        [Test]
        public void WhenTheWorldIsClosedWhatLiesInAHoleComesUp()
        {
            ground.Remember(Place);
            // A tunnel, and a hole that somebody has closed again.
            Dig(8, 7, 7);
            Dig(10, 8, 9);
            Put(10, 9);
            int inTheTunnel = loose.Add(new Stack(ItemKind.Honey, 1), new Spot(8, 7)), beside = loose.Add(new Stack(ItemKind.Jelly, 1), new Spot(12, 10));

            ground.GoesBack(Nobody, isClosing: true);

            Assert.IsTrue(ground.IsWhole);
            Assert.AreEqual((BlockKind.Silt, BlockKind.Silt, BlockKind.Silt), (At(8, 7), At(10, 8), At(10, 9)));
            int timber = loose.Ids.Last();
            Assert.AreEqual((new Spot(8, 10), new Spot(12, 10), new Spot(10, 10)), (loose.At(inTheTunnel), loose.At(beside), loose.At(timber)));
        }

        [Test]
        public void WhenTheWorldIsClosedOnlyWhatStandsInAHoleKeepsItOpen()
        {
            ground.Remember(Place);
            Dig(8, 9, 9);
            Dig(10, 9, 9);
            objects.Put(new WorldObject(ItemKind.Chest, new Spot(8, 9)));
            ground.GoesBack(Nobody, isClosing: true);
            Assert.AreEqual((BlockKind.None, BlockKind.Silt), (At(8, 9), At(10, 9)));
        }

        [Test]
        public void HolesFromTheFightAreFilledAndThoseFromBeforeStay()
        {
            Dig(6, 7, 9);
            Assert.IsTrue(ground.IsWhole);
            ground.Remember(Place);
            Dig(8, 5, 9);
            Dig(6, 5, 6);
            Dig(9, 4, 4);
            Dig(15, 9, 9);

            (var blocks, var letGo) = ground.GoesBack(Nobody);

            Assert.IsTrue(ground.IsWhole);
            CollectionAssert.AreEquivalent(Enumerable.Range(5, 5).Select(y => new Spot(8, y)).Concat(new[] { new Spot(6, 5), new Spot(6, 6) }), blocks);
            Assert.IsEmpty(letGo);
            Assert.AreEqual(new Block(BlockKind.Silt, wall: WallKind.Stone), world[new Spot(8, 9)]);
            Assert.AreEqual((BlockKind.Silt, BlockKind.None, BlockKind.None), (At(6, 6), At(6, 7), At(6, 9)));
            Assert.AreEqual((BlockKind.None, BlockKind.None), (At(9, 4), At(15, 9)), "Outside of his place.");
            Assert.IsEmpty(loose.Ids);
        }

        // His place is 5 to 14 both ways.
        [Test]
        public void ItsLastColumnAndItsTopRowBelongToIt()
        {
            ground.Remember(Place);
            Dig(5, 9, 9);
            Dig(14, 9, 9);
            Put(7, 14);
            Put(8, 15);
            ground.GoesBack(Nobody);
            Assert.AreEqual((BlockKind.Silt, BlockKind.Silt, BlockKind.None, BlockKind.Timber), (At(5, 9), At(14, 9), At(7, 14), At(8, 15)));
        }

        [Test]
        public void WhatWasPlacedInTheFightFallsWhereItWas()
        {
            ground.Remember(Place);
            Put(7, 10);
            // Dug and built up again with something else.
            Dig(9, 9, 9);
            Put(9, 9, BlockKind.Brick);

            (var blocks, _) = ground.GoesBack(Nobody);

            CollectionAssert.AreEquivalent(new[] { new Spot(7, 10), new Spot(9, 9) }, blocks);
            Assert.AreEqual(BlockKind.None, At(7, 10));
            CollectionAssert.AreEquivalent(new[] { (ItemKind.Timber, new Spot(7, 10)), (ItemKind.Brick, new Spot(9, 9)) }, loose.Ids.Select(id => (loose[id].Kind, loose.At(id))));
            Assert.IsFalse(ground.IsWhole, "The brick lies in the hole.");
            Assert.IsEmpty(ground.GoesBack(Nobody).Blocks);

            loose.MoveTo(loose.Ids.Last(), new Spot(1, 10));
            loose.MoveTo(loose.Ids.First(), new Spot(1, 10));
            CollectionAssert.AreEqual(new[] { new Spot(9, 9) }, ground.GoesBack(Nobody).Blocks);
            Assert.AreEqual((BlockKind.Silt, true), (At(9, 9), ground.IsWhole));
        }

        [Test]
        public void WhatWasPlacedBeforeStaysAndDoesNotComeBackOnceItIsGone()
        {
            Put(7, 10);
            Put(8, 10);
            Put(9, 10);
            ground.Remember(Place);
            Dig(8, 10, 10);
            Dig(9, 10, 10);
            Put(9, 10, BlockKind.Brick);

            ground.GoesBack(Nobody);

            Assert.AreEqual((BlockKind.Timber, BlockKind.None, BlockKind.None, true), (At(7, 10), At(8, 10), At(9, 10), ground.IsWhole));
            Assert.AreEqual(ItemKind.Brick, loose[loose.Ids.Single()].Kind);
        }

        [Test]
        public void AHoleWaitsUntilNobodyIsInItAndTheOthersDoNot()
        {
            ground.Remember(Place);
            Dig(6, 6, 9);
            Dig(7, 6, 6);
            Dig(10, 6, 9);

            CollectionAssert.AreEquivalent(new[] { 6, 7, 8, 9 }.Select(y => new Spot(10, y)), ground.GoesBack(new[] { Standing(7, 6) }).Blocks);
            Assert.AreEqual((BlockKind.None, BlockKind.None, false), (At(6, 9), At(7, 6), ground.IsWhole));
            Assert.IsEmpty(ground.GoesBack(new[] { Standing(6, 9) }).Blocks);

            // On the grass, right beside the hole and over it.
            Assert.AreEqual(5, ground.GoesBack(new[] { Standing(5, 10), Standing(6, 10) }).Blocks.Count);
            Assert.IsTrue(ground.IsWhole);
        }

        [Test]
        public void AThingThatLiesInAHoleIsNotBuried()
        {
            ground.Remember(Place);
            Dig(6, 5, 9);
            Dig(7, 5, 9);
            int thing = loose.Add(new Stack(ItemKind.Honey, 1), new Spot(6, 7));

            ground.GoesBack(Nobody);

            Assert.AreEqual((BlockKind.Silt, BlockKind.None, BlockKind.None, BlockKind.Silt), (At(6, 6), At(6, 7), At(6, 9), At(7, 7)), "There is a way out for it.");
            loose.MoveTo(thing, new Spot(6, 10));
            ground.GoesBack(Nobody);
            Assert.IsTrue(ground.IsWhole);
            Assert.AreEqual(BlockKind.Silt, At(6, 7));
        }

        [Test]
        public void AChestThatStandsInAHoleKeepsItsPlace()
        {
            ground.Remember(Place);
            Dig(6, 8, 9);
            objects.Put(new WorldObject(ItemKind.Chest, new Spot(6, 8)));

            ground.GoesBack(Nobody);

            Assert.AreEqual((BlockKind.None, BlockKind.None, false), (At(6, 8), At(6, 9), ground.IsWhole));
            Assert.IsEmpty(loose.Ids);
        }

        [Test]
        public void AnObjectOnABlockThatGoesFallsToo()
        {
            ground.Remember(Place);
            Put(7, 10);
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(7, 11)));

            (_, var letGo) = ground.GoesBack(Nobody);

            CollectionAssert.AreEqual(new[] { Chunk.Of(new Spot(7, 11)) }, letGo);
            Assert.IsNull(objects[new Spot(7, 11)]);
            CollectionAssert.AreEquivalent(new[] { ItemKind.Timber, ItemKind.Lamp }, loose.Ids.Select(id => loose[id].Kind));
        }

        [Test]
        public void GroundIsLentUntilItHasGoneBack()
        {
            Assert.IsFalse(ground.IsLent(new Spot(6, 9)));
            ground.Remember(Place);
            Assert.AreEqual((true, false), (ground.IsLent(new Spot(6, 9)), ground.IsLent(new Spot(4, 9))));
            Dig(6, 9, 9);
            Dig(8, 9, 9);
            ground.GoesBack(new[] { Standing(6, 9) });
            Assert.AreEqual((true, false), (ground.IsLent(new Spot(6, 9)), ground.IsLent(new Spot(8, 9))));
        }

        [Test]
        public void IfItWakesBeforeAllIsWholeTheRestGoesBackAfterTheNextFight()
        {
            ground.Remember(Place);
            Dig(6, 9, 9);
            Dig(8, 9, 9);
            ground.GoesBack(new[] { Standing(6, 9) });
            Dig(10, 9, 9);
            ground.Remember(Place);
            Dig(12, 9, 9);

            ground.GoesBack(Nobody);

            Assert.AreEqual((BlockKind.Silt, BlockKind.None, BlockKind.Silt), (At(6, 9), At(10, 9), At(12, 9)), "The one at 10 was dug in peace.");
        }

        // ---- What it swallows, and what it leaves behind

        private void Stand(ItemKind kind, int x, int y = Grass + 1) => objects.Put(new WorldObject(kind, new Spot(x, y)));

        private Spot[] All(ItemKind kind) => objects.All.Where(it => it.Thing?.Kind == kind).Select(it => it.Spot).OrderBy(spot => spot.X).ToArray();

        [Test]
        public void WhatItSwallowsStandsInItsOldPlaceAfterTheFight()
        {
            Stand(ItemKind.Boat, 6);
            Stand(ItemKind.AppleTree, 12);
            Stand(ItemKind.Table, 13);
            // One over the edge of the place, one on each side of it, and one that the World set.
            Stand(ItemKind.Boat, 1);
            Stand(ItemKind.AppleTree, 0);
            Stand(ItemKind.AppleTree, 15);
            objects.Put(new WorldObject(ObjectKind.AppleTree, new Spot(11, 10)));
            ground.Remember(Place);

            CollectionAssert.AreEqual(new[] { Chunk.Of(new Spot(6, 10)) }, ground.Swallows(Place, Uncle.Swallows));
            Assert.IsEmpty(All(ItemKind.Boat));
            CollectionAssert.AreEqual(new[] { new Spot(0, 10), new Spot(15, 10) }, All(ItemKind.AppleTree));
            Assert.IsNotNull(objects[new Spot(13, 10)], "the table");
            Assert.AreEqual(ObjectKind.AppleTree, objects[new Spot(11, 10)].Kind, "the World's");

            Dig(6, 8, 9);
            Dig(12, 9, 9);
            (_, var changed) = ground.GoesBack(new[] { Standing(12, 9) });
            CollectionAssert.AreEqual(new[] { Chunk.Of(new Spot(6, 10)) }, changed);
            CollectionAssert.AreEqual(new[] { new Spot(1, 10), new Spot(6, 10) }, All(ItemKind.Boat));
            Assert.AreEqual(2, All(ItemKind.AppleTree).Length, "Somebody stands where its ground is to come.");
            Assert.IsFalse(ground.IsWhole);

            ground.GoesBack(Nobody);
            CollectionAssert.AreEqual(new[] { new Spot(0, 10), new Spot(12, 10), new Spot(15, 10) }, All(ItemKind.AppleTree));
            Assert.IsTrue(ground.IsWhole);
            Assert.IsEmpty(loose.Ids);
            ground.GoesBack(Nobody);
            Assert.AreEqual(5, All(ItemKind.Boat).Length + All(ItemKind.AppleTree).Length, "each once");
        }

        [Test]
        public void IfItsPlaceIsTakenItStandsAsNearByAsItCan()
        {
            Put(8, 10);
            Stand(ItemKind.Chest, 9);
            // Lamp and box want firm ground.
            foreach (int x in new[] { 6, 10 })
                world[new Spot(x, Grass)] = new Block(BlockKind.Stone);
            ground.Remember(Place);
            ground.Leaves(ItemKind.AppleTree, new Spot(8, 10));
            ground.Leaves(ItemKind.AppleTree, new Spot(8, 10));
            objects.Lamps.Stand(world, 1, new Spot(10, 10), objects);
            objects.Boxes.Stand(world, 1, new Spot(6, 10), objects, 0);
            Assert.AreEqual((1, 1), (objects.Lamps.All.Count, objects.Boxes.All.Count));

            ground.GoesBack(Nobody);

            CollectionAssert.AreEqual(new[] { new Spot(7, 10), new Spot(11, 10) }, All(ItemKind.AppleTree));
            Assert.IsTrue(ground.IsWhole);
        }

        [Test]
        public void ItDoesNotStandAsideInAHoleThatHasStillToBeFilled()
        {
            Put(8, 10);
            ground.Remember(Place);
            Dig(9, 8, 9);
            ground.Leaves(ItemKind.AppleTree, new Spot(8, 10));

            ground.GoesBack(new[] { Standing(9, 8) });
            Assert.AreEqual((BlockKind.None, BlockKind.None), (At(9, 8), At(9, 9)), "Somebody stands in it.");
            CollectionAssert.AreEqual(new[] { new Spot(7, 10) }, All(ItemKind.AppleTree));

            ground.GoesBack(Nobody);
            Assert.AreEqual((BlockKind.Silt, true), (At(9, 9), ground.IsWhole));
        }

        [Test]
        public void OverAnOldHoleItStandsInIt()
        {
            Dig(8, 7, 9);
            ground.Remember(Place);
            ground.Leaves(ItemKind.AppleTree, new Spot(8, 10));
            ground.GoesBack(Nobody);
            CollectionAssert.AreEqual(new[] { new Spot(8, 7) }, All(ItemKind.AppleTree));
        }

        [Test]
        public void WhereNothingIsFreeItWaitsUntilSomethingIs()
        {
            foreach (int x in new[] { 2, 6, 10, 14, 18 })
                Put(x, 10);
            ground.Remember(Place);
            ground.Leaves(ItemKind.Boat, new Spot(8, 10));
            ground.GoesBack(Nobody);
            Assert.IsEmpty(All(ItemKind.Boat));
            Assert.IsFalse(ground.IsWhole);

            Dig(14, 10, 10);
            ground.GoesBack(Nobody);
            CollectionAssert.AreEqual(new[] { new Spot(11, 10) }, All(ItemKind.Boat));
            Assert.IsTrue(ground.IsWhole);
        }

        // Such a hole may stay open for good.
        [Test]
        public void WhenTheWorldIsClosedItDoesNotWaitForAHoleInWhichSomethingStands()
        {
            ground.Remember(Place);
            foreach (int x in new[] { 8, 9 })
            {
                Dig(x, 9, 9);
                Stand(ItemKind.Lamp, x, 9);
            }
            ground.Leaves(ItemKind.AppleTree, new Spot(8, 10));
            ground.GoesBack(Nobody);
            Assert.IsEmpty(All(ItemKind.AppleTree));

            ground.GoesBack(Nobody, isClosing: true);
            CollectionAssert.AreEqual(new[] { new Spot(7, 10) }, All(ItemKind.AppleTree), "and not over the other hole");
        }

        // ---- Back walls (#89)

        private void Wall(int x, int y, WallKind wall) => world[new Spot(x, y)] = world[new Spot(x, y)].Walled(wall);

        private (ItemKind, Spot)[] Lying() => loose.Ids.Select(id => (loose[id].Kind, loose.At(id))).ToArray();

        [Test]
        public void ANaturalBackWallIsBackAtOnceAlsoInAHoleThatWaits()
        {
            Dig(6, 8, 8);
            ground.Remember(Place);
            Wall(6, 8, WallKind.None);
            Dig(8, 9, 9);
            Wall(8, 9, WallKind.None);

            (var blocks, _) = ground.GoesBack(new[] { Standing(8, 9) });

            CollectionAssert.AreEquivalent(new[] { new Spot(6, 8), new Spot(8, 9) }, blocks);
            Assert.AreEqual((WallKind.Stone, WallKind.Stone, BlockKind.None, false), (world[new Spot(6, 8)].Wall, world[new Spot(8, 9)].Wall, At(8, 9), ground.IsWhole));
            Assert.IsEmpty(Lying());
            ground.GoesBack(Nobody);
            Assert.AreEqual(new Block(BlockKind.Silt, wall: WallKind.Stone), world[new Spot(8, 9)]);
        }

        [Test]
        public void ABackWallFromTheFightFallsAndSoDoesAHookOnIt()
        {
            ground.Remember(Place);
            Wall(7, 12, WallKind.BuiltBrick);
            objects.Put(new WorldObject(ItemKind.Hook, new Spot(7, 12)));

            (var blocks, var letGo) = ground.GoesBack(Nobody);

            CollectionAssert.AreEqual(new[] { new Spot(7, 12) }, blocks);
            CollectionAssert.AreEqual(new[] { Chunk.Of(new Spot(7, 12)) }, letGo);
            CollectionAssert.AreEqual(new[] { (ItemKind.BrickWall, new Spot(7, 12)), (ItemKind.Hook, new Spot(7, 12)) }, Lying());
            Assert.AreEqual((WallKind.None, true), (world[new Spot(7, 12)].Wall, ground.IsWhole));
        }

        [Test]
        public void ABuiltBackWallFromBeforeStaysAndDoesNotComeBackOnceItIsDown()
        {
            Wall(7, 12, WallKind.BuiltBrick);
            Wall(8, 12, WallKind.BuiltBrick);
            Wall(9, 12, WallKind.BuiltBrick);
            // Natural ground before a built one: it comes back, the wall does not.
            Wall(11, 9, WallKind.BuiltGlass);
            ground.Remember(Place);
            // What came of these lies elsewhere by now.
            Wall(8, 12, WallKind.None);
            Wall(9, 12, WallKind.BuiltStone);
            Dig(11, 9, 9);
            Wall(11, 9, WallKind.None);

            ground.GoesBack(Nobody);

            Assert.AreEqual((WallKind.BuiltBrick, WallKind.None, WallKind.None), (world[new Spot(7, 12)].Wall, world[new Spot(8, 12)].Wall, world[new Spot(9, 12)].Wall));
            Assert.AreEqual(new Block(BlockKind.Silt), world[new Spot(11, 9)]);
            CollectionAssert.AreEqual(new[] { (ItemKind.StoneWall, new Spot(9, 12)) }, Lying());
            Assert.IsTrue(ground.IsWhole);
        }

        [Test]
        public void ABackWallThatWasTakenDownBeforeTheFightStaysInItsChest()
        {
            Wall(7, 12, WallKind.BuiltBrick);
            Wall(7, 12, WallKind.None);
            var stands = new Spot(11, Grass + 1);
            objects.Put(new WorldObject(ItemKind.Chest, stands));
            objects[stands].Chest.Put(0, new Stack(ItemKind.BrickWall, 1));
            ground.Remember(Place);
            Wall(7, 12, WallKind.BuiltStone);

            ground.GoesBack(Nobody);

            Assert.AreEqual((WallKind.None, new Stack(ItemKind.BrickWall, 1)), (world[new Spot(7, 12)].Wall, objects[stands].Chest[0]));
            CollectionAssert.AreEqual(new[] { (ItemKind.StoneWall, new Spot(7, 12)) }, Lying(), "Only the one from the fight.");
            Assert.IsTrue(ground.IsWhole);
        }

        // An evil turned it in the fight: that is none of the boss's doing.
        [Test]
        public void WhatIsOnlySickStays()
        {
            ground.Remember(Place);
            world[new Spot(6, 9)] = world[new Spot(6, 9)].Turned(Sickness.Hush);
            Assert.IsEmpty(ground.GoesBack(Nobody).Blocks);
            Assert.AreEqual((Sickness.Hush, true), (world[new Spot(6, 9)].Sickness, ground.IsWhole));
        }
    }
}
