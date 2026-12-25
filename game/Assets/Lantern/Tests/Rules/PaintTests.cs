using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class PaintTests
    {
        [Test]
        public void EachSurfaceSaysWhetherItTakesPaint()
        {
            foreach (BlockKind kind in Enum.GetValues(typeof(BlockKind)))
            foreach (BlockShape shape in Enum.GetValues(typeof(BlockShape)))
            foreach (WallKind wall in Enum.GetValues(typeof(WallKind)))
            {
                var block = new Block(kind, shape, wall);
                bool front = kind != BlockKind.None && kind != BlockKind.Frame && kind != BlockKind.ClearIce;
                bool through = kind == BlockKind.None || kind == BlockKind.Glass || kind == BlockKind.ClearIce || shape != BlockShape.Full;
                Assert.AreEqual(front, Painting.Takes(block, PaintSide.Block), block.ToString());
                Assert.AreEqual(wall != WallKind.None && through, Painting.Takes(block, PaintSide.Wall), block.ToString());
                Assert.AreEqual(wall != WallKind.None, Painting.Takes(block.Switched(true), PaintSide.Wall), block.ToString());
            }
            var glass = new Block(BlockKind.Glass, wall: WallKind.BuiltBrick);
            foreach (Sickness sickness in new[] { Sickness.Hush, Sickness.Crumble, Sickness.Hurry })
            {
                Assert.IsFalse(Painting.Takes(glass.Turned(sickness), PaintSide.Block));
                Assert.IsTrue(Painting.Takes(glass.Turned(sickness), PaintSide.Wall));
            }
        }

        [Test]
        public void TheFirstSpotChoosesOneSideForTheStroke()
        {
            Assert.AreEqual(PaintSide.Wall, Painting.SideAt(default(Block).Walled(WallKind.Stone)));
            Assert.AreEqual(PaintSide.Block, Painting.SideAt(new Block(BlockKind.Glass, wall: WallKind.Stone)));
            var centre = new Spot(10, 10);
            CollectionAssert.AreEqual(new[] { centre }, Painting.At(ItemKind.Brush, centre));
            CollectionAssert.AreEqual(new[] { centre }, Painting.At(ItemKind.Scraper, centre));
            CollectionAssert.AreEqual(from y in Enumerable.Range(9, 3) from x in Enumerable.Range(9, 3) select new Spot(x, y),
                Painting.At(ItemKind.PaintRoller, centre));
            Assert.Throws<ArgumentOutOfRangeException>(() => Painting.At(ItemKind.SnowRoller, centre).ToArray());
        }

        private World world;
        private WorldObjects objects;
        private Painting painting;
        private SavedCharacter who;
        private Bag bag;
        private static readonly Body Here = new Body(10.5f, 10.5f, 1, 2);
        private static readonly Spot Centre = new Spot(10, 10);
        private static readonly Block Stone = new Block(BlockKind.Stone, wall: WallKind.Stone);
        private static Stack Pots(byte colour, int count = 1) => new Stack(new Thing(ItemKind.PaintPot, colour: colour), count);

        [SetUp]
        public void Ready()
        {
            world = new World(25, 25);
            objects = new WorldObjects(world);
            painting = new Painting(world, objects);
            bag = new Bag();
            who = new SavedCharacter(Guid.NewGuid(), "Reed", bag);
            world[Centre] = Stone;
        }

        [Test]
        public void AStrokeNeedsTheRightToolEvenWithAnOpenPot()
        {
            who.PaintPots[1] = 4;
            var one = new[] { Centre };
            var before = world[Centre] = Stone.Painted(2);
            Refusal Try(byte colour) => painting.Apply(who, Here, one, PaintSide.Block, colour).Refusal;
            Assert.AreEqual(Refusal.NotInTheBag, Try(1));
            Assert.AreEqual(Refusal.NotInTheBag, Try(0));
            bag.Put(1, new Stack(ItemKind.Scraper, 1));
            Assert.AreEqual(Refusal.NotInTheBag, Try(1));
            bag.Put(1, new Stack(ItemKind.Brush, 1));
            Assert.AreEqual(Refusal.NotInTheBag, Try(0));
            Assert.AreEqual(before, world[Centre]);
            Assert.AreEqual(4, who.PaintPots[1]);
            Assert.AreEqual(Refusal.None, Try(1));
            Assert.AreEqual(Stone.Painted(1), world[Centre]);
            Assert.AreEqual(3, who.PaintPots[1]);
        }

        [Test]
        public void ABrushReachesFiveButNotFiveAndAHundredth()
        {
            bag.Put(1, Pots(27));
            bag.Put(2, new Stack(ItemKind.Brush, 1));
            var far = new Spot(15, 10);
            world[far] = Stone;
            var one = new[] { far };
            Assert.IsEmpty(painting.Apply(who, new Body(10.49f, 10.5f, 1, 2), one, PaintSide.Block, 27).Changed);
            Assert.AreEqual(Stone, world[far]);
            Assert.AreEqual(Pots(27), bag[1]);
            CollectionAssert.AreEqual(one, painting.Apply(who, Here, one, PaintSide.Block, 27).Changed);
            Assert.AreEqual(Stone.Painted(27), world[far]);
            Assert.IsTrue(bag[1].IsNothing);
            Assert.AreEqual(29, who.PaintPots[27]);
        }

        [Test]
        public void TheRollerAtTheFloorPaysForSixWallsAndNoFloor()
        {
            bag.Put(1, new Stack(ItemKind.PaintRoller, 1));
            bag.Put(2, Pots(25));
            var nine = Painting.At(ItemKind.PaintRoller, Centre).ToArray();
            foreach (Spot spot in nine)
                world[spot] = spot.Y == 9 ? Stone : Stone.Dug();
            var stroke = painting.Apply(who, Here, nine, Painting.SideAt(world[Centre]), 25);
            Assert.AreEqual(Refusal.None, stroke.Refusal);
            CollectionAssert.AreEqual(nine.Skip(3), stroke.Changed);
            foreach (Spot spot in nine)
                Assert.AreEqual(spot.Y == 9 ? Stone : Stone.Dug().WallPainted(25), world[spot]);
            Assert.AreEqual(24, who.PaintPots[25]);
        }

        [Test]
        public void EachSpotOfTheRollerHasToBeInReach()
        {
            bag.Put(1, new Stack(ItemKind.PaintRoller, 1));
            who.PaintPots[2] = 9;
            var nine = Painting.At(ItemKind.PaintRoller, new Spot(15, 10)).ToArray();
            foreach (Spot spot in nine)
                world[spot] = Stone;
            var stroke = painting.Apply(who, Here, nine, PaintSide.Block, 2);
            CollectionAssert.AreEqual(new[] { new Spot(14, 9), new Spot(14, 10), new Spot(15, 10), new Spot(14, 11) }, stroke.Changed);
            Assert.AreEqual(5, who.PaintPots[2]);
        }

        [Test]
        public void OnePotCoversThirtyOnceFromTheBottomLeft()
        {
            bag.Put(1, new Stack(ItemKind.Brush, 1));
            bag.Put(2, Pots(3));
            var asked = (from y in Enumerable.Range(8, 5)
                         from x in Enumerable.Range(7, 7)
                         select new Spot(x, y)).Take(31).ToArray();
            foreach (Spot spot in asked)
                world[spot] = Stone;
            var stroke = painting.Apply(who, Here, asked.Reverse().Concat(asked), PaintSide.Block, 3);
            Assert.AreEqual(Refusal.None, stroke.Refusal);
            CollectionAssert.AreEqual(asked.Take(30), stroke.Changed);
            foreach (Spot spot in asked.Take(30))
                Assert.AreEqual(Stone.Painted(3), world[spot]);
            Assert.AreEqual(Stone, world[asked.Last()]);
            Assert.AreEqual(0, who.PaintPots[3]);
            Assert.IsTrue(bag[2].IsNothing);
            Assert.AreEqual(Refusal.NotInTheBag, painting.Apply(who, Here, asked, PaintSide.Block, 3).Refusal);
            var same = asked.Take(30);
            Assert.AreEqual(Refusal.None, painting.Apply(who, Here, same, PaintSide.Block, 3).Refusal);
            bag.Put(2, Pots(3));
            int before = bag.Version;
            Assert.IsEmpty(painting.Apply(who, Here, same, PaintSide.Block, 3).Changed);
            Assert.AreEqual(before, bag.Version);
            Assert.AreEqual(0, who.PaintPots[3]);
        }

        [Test]
        public void TheLastDropComesBeforeAnotherPotAndFavouritesStayShut()
        {
            bag.Put(1, new Stack(ItemKind.Brush, 1));
            bag.Put(2, Pots(4, 3), favourite: true);
            bag.Put(3, Pots(5));
            bag.Put(4, Pots(4));
            who.PaintPots[4] = 1;
            who.PaintPots[5] = 15;
            var other = new Spot(11, 10);
            world[other] = Stone;
            var one = new[] { Centre };
            int before = bag.Version;
            Assert.AreEqual(Refusal.None, painting.Apply(who, Here, one, PaintSide.Block, 4).Refusal);
            Assert.AreEqual(0, who.PaintPots[4]);
            Assert.AreEqual(before, bag.Version);
            var stroke = painting.Apply(who, Here, new[] { Centre, other }, PaintSide.Block, 4);
            CollectionAssert.AreEqual(new[] { other }, stroke.Changed);
            Assert.AreEqual(29, who.PaintPots[4]);
            Assert.IsTrue(bag[4].IsNothing);

            who.PaintPots[4] = 4;
            var nine = Painting.At(ItemKind.PaintRoller, Centre).ToArray();
            foreach (Spot spot in nine)
                world[spot] = Stone;
            before = bag.Version;
            CollectionAssert.AreEqual(nine.Take(4), painting.Apply(who, Here, nine, PaintSide.Block, 4).Changed);
            Assert.AreEqual(0, who.PaintPots[4]);
            Assert.AreEqual(Refusal.NotInTheBag, painting.Apply(who, Here, nine, PaintSide.Block, 4).Refusal);
            Assert.AreEqual(15, who.PaintPots[5]);
            Assert.AreEqual(Pots(5), bag[3]);
            Assert.AreEqual(Pots(4, 3), bag[2]);
            Assert.IsTrue(bag.IsFavourite(2));
            Assert.AreEqual(before, bag.Version);
        }

        [Test]
        public void AStrokeCanOpenAnotherPotHalfwayThrough()
        {
            bag.Put(1, new Stack(ItemKind.PaintRoller, 1));
            bag.Put(2, Pots(12, 2));
            who.PaintPots[12] = 1;
            var nine = Painting.At(ItemKind.PaintRoller, Centre).ToArray();
            foreach (Spot spot in nine)
                world[spot] = Stone.Painted(2);
            CollectionAssert.AreEqual(nine, painting.Apply(who, Here, nine, PaintSide.Block, 12).Changed);
            Assert.AreEqual(Pots(12), bag[2]);
            Assert.AreEqual(22, who.PaintPots[12]);
            Assert.AreEqual(0, who.PaintPots[2]);
        }

        [Test]
        public void ScrapingNeedsNoPotAndGivesNothingBack()
        {
            bag.Put(1, new Stack(ItemKind.Scraper, 1));
            int before = bag.Version;
            world[Centre] = Stone.Shaped(BlockShape.Half).Painted(1).WallPainted(27);
            var one = Painting.At(ItemKind.Scraper, Centre);
            Assert.AreEqual(Refusal.None, painting.Apply(who, Here, one, PaintSide.Wall, 0).Refusal);
            Assert.AreEqual(Stone.Shaped(BlockShape.Half).Painted(1), world[Centre]);
            Assert.IsEmpty(painting.Apply(who, Here, one, PaintSide.Wall, 0).Changed);
            CollectionAssert.AreEqual(one, painting.Apply(who, Here, one, PaintSide.Block, 0).Changed);
            Assert.AreEqual(Stone.Shaped(BlockShape.Half), world[Centre]);
            Assert.AreEqual(before, bag.Version);
            for (int colour = 1; colour <= 27; colour++)
                Assert.AreEqual(0, who.PaintPots[colour]);
        }

        [Test]
        public void KeepTheEdgeThePlotAndBossGroundButPaintUnderAChestAndBehindADoor()
        {
            bag.Put(1, new Stack(ItemKind.Brush, 1));
            bag.Put(2, Pots(1));
            var kept = new Spot(8, 10);
            var lent = new Spot(9, 10);
            var plot = new Spot(11, 10);
            var door = new Spot(8, 8);
            objects.Put(new WorldObject(ObjectKind.EmptyPlot, plot));
            objects.Put(new WorldObject(ItemKind.Chest, new Spot(10, 11)));
            objects.Put(new WorldObject(ItemKind.Door, door));
            painting = new Painting(world, objects, at => at == kept, at => at == lent);
            var never = new[] { kept, lent, plot, new Spot(0, 10), new Spot(24, 10), new Spot(10, 0), new Spot(10, 24) };
            foreach (Spot spot in never)
            {
                world[spot] = Stone.Shaped(BlockShape.Half);
                var there = new Body(spot.X + 0.5f, spot.Y + 0.5f, 1, 2);
                foreach (PaintSide side in new[] { PaintSide.Block, PaintSide.Wall })
                    Assert.AreEqual(Refusal.Protected, painting.Apply(who, there, new[] { spot }, side, 1).Refusal, spot.ToString());
                Assert.AreEqual(Stone.Shaped(BlockShape.Half), world[spot]);
            }
            Assert.AreEqual(Pots(1), bag[2]);
            Assert.IsTrue(objects.IsProtected(Centre));
            var few = new[] { kept, lent, Centre, plot };
            CollectionAssert.AreEqual(new[] { Centre }, painting.Apply(who, Here, few, PaintSide.Block, 1).Changed);
            world[door] = Stone.Dug();
            CollectionAssert.AreEqual(new[] { door }, painting.Apply(who, Here, new[] { door }, PaintSide.Wall, 1).Changed);
            Assert.AreEqual(28, who.PaintPots[1]);
        }

        [Test]
        public void OnlySpotsInReachSayWhetherAStrokeIsProtected()
        {
            bag.Put(1, new Stack(ItemKind.PaintRoller, 1));
            who.PaintPots[1] = 9;
            var near = new[] { new Spot(14, 9), new Spot(14, 10), new Spot(15, 10), new Spot(14, 11) };
            var far = new Spot(20, 10);
            painting = new Painting(world, objects, at => near.Contains(at) || at == far);
            var nine = Painting.At(ItemKind.PaintRoller, new Spot(15, 10)).ToArray();
            foreach (Spot spot in nine.Append(far))
                world[spot] = Stone;

            Refusal Try(params Spot[] spots)
            {
                var stroke = painting.Apply(who, Here, spots, PaintSide.Block, 1);
                Assert.IsEmpty(stroke.Changed);
                return stroke.Refusal;
            }
            Assert.AreEqual(Refusal.Protected, Try(nine));
            Assert.AreEqual(Refusal.None, Try(far));
            Assert.AreEqual(Refusal.None, Try(new Spot(-1, 10)));
            Assert.AreEqual(Refusal.None, Try());
            world[Centre] = Stone.Painted(1);
            Assert.AreEqual(Refusal.None, Try(near[0], Centre));
            Assert.AreEqual(9, who.PaintPots[1]);
        }

        [Test]
        public void AThingOfTheRightColourIsNotAPot()
        {
            bag.Put(1, new Stack(ItemKind.Brush, 1));
            bag.Put(2, new Stack(new Thing(ItemKind.Timber, colour: 7), 1));
            bag.Put(3, Pots(8));
            var one = new[] { Centre };
            int before = bag.Version;
            Assert.AreEqual(Refusal.NotInTheBag, painting.Apply(who, Here, one, PaintSide.Block, 7).Refusal);
            Assert.AreEqual(Refusal.NotInTheBag, painting.Apply(who, Here, one, PaintSide.Block, 13).Refusal);
            Assert.AreEqual(Stone, world[Centre]);
            Assert.AreEqual(before, bag.Version);
            bag.Put(Bag.Places - 1, Pots(7));
            Assert.AreEqual(Refusal.None, painting.Apply(who, Here, one, PaintSide.Block, 7).Refusal);
            Assert.IsTrue(bag[Bag.Places - 1].IsNothing);
            Assert.AreEqual(29, who.PaintPots[7]);
        }

        [Test]
        public void NeitherBadNumbersNorMissingSurfacesUsePaint()
        {
            bag.Put(1, new Stack(ItemKind.Brush, 1));
            bag.Put(2, Pots(1));
            var one = new[] { Centre };
            int before = bag.Version;
            var unknown = (PaintSide)2;
            Assert.Throws<ArgumentOutOfRangeException>(() => Painting.Takes(Stone, unknown));
            Assert.Throws<ArgumentOutOfRangeException>(() => painting.Apply(who, Here, one, unknown, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => painting.Apply(who, Here, Array.Empty<Spot>(), unknown, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => painting.Apply(who, Here, one, PaintSide.Block, 28));
            foreach (Block block in new[] { default(Block), Stone.Turned(Sickness.Hush), new Block(BlockKind.Frame) })
            {
                world[Centre] = block;
                Assert.IsEmpty(painting.Apply(who, Here, one, PaintSide.Block, 1).Changed);
                Assert.IsEmpty(painting.Apply(who, Here, one, PaintSide.Wall, 1).Changed);
                Assert.AreEqual(block, world[Centre]);
            }
            Assert.AreEqual(before, bag.Version);
        }
    }
}
