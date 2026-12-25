using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>Loose ground in its turns on the Host (ticket-lands-maker.md, ticket 2d, slice 2).</summary>
    public sealed class LooseFallsTests
    {
        private const double Tick = 0.02;

        private World world;
        private WorldObjects objects;
        private LooseItems loose;
        private LooseFalls falls;
        private double now;
        private Predicate<Spot> isKept, isLent;

        private static Spot At(int x, int y) => new Spot(x, y);

        private void In(World drawn)
        {
            world = drawn;
            objects = new WorldObjects(world);
            loose = new LooseItems();
            isKept = isLent = spot => false;
            falls = new LooseFalls(world, objects, loose, spot => isKept(spot), spot => isLent(spot));
            now = 0;
        }

        private void Dig(int x, int y)
        {
            world[At(x, y)] = world[At(x, y)].Dug();
            falls.Emptied(At(x, y), now);
        }

        // On to this moment.
        private void Until(double moment)
        {
            while (now + Tick / 2 < moment)
            {
                now += Tick;
                falls.Step(now);
            }
        }

        // The rows of a column with rubble in the World.
        private string Rubble(int x = 0) =>
            string.Join(" ", Enumerable.Range(0, world.Height).Where(y => world[At(x, y)].Kind == BlockKind.Rubble));

        // ---- Warning and fall

        [Test]
        public void ItWaitsForHalfASecondLeavesTheWorldFallsAndIsBackInIt()
        {
            In(Draw("r", "r", "#", ".", ".", "#"));
            Dig(0, 3);
            Until(0.46);
            Assert.AreEqual(("4 5", 0), (Rubble(), falls.InAir));
            Until(0.54);
            Assert.AreEqual(("", 1), (Rubble(), falls.InAir));
            // Three rows take 0.43 s, for it is still gathering speed.
            Until(0.9);
            Assert.AreEqual(("", 1), (Rubble(), falls.InAir));
            Until(1);
            Assert.AreEqual(("1 2", 0), (Rubble(), falls.InAir));
            Assert.IsTrue(falls.IsStill);
        }

        [Test]
        public void TheFirstRowTakesAQuarterOfASecond()
        {
            In(Draw("r", "#", "#"));
            Dig(0, 1);
            Until(0.74);
            Assert.AreEqual("", Rubble());
            Until(0.8);
            Assert.AreEqual("1", Rubble());
        }

        [Test]
        public void ItGathersToSixteenBlocksASecond()
        {
            In(Hall(3, 24));
            world[At(1, 21)] = new Block(BlockKind.Rubble);
            world[At(1, 20)] = new Block(BlockKind.Stone);
            Dig(1, 20);
            // Four rows in the first half second, and sixteen in the next whole one.
            Until(1.94);
            Assert.AreEqual("", Rubble(1));
            Until(2.06);
            Assert.AreEqual("1", Rubble(1));
        }

        [Test]
        public void ItSaysWhichSpotsChangedAndNothingWhileItOnlyFalls()
        {
            In(Draw("r", "r", "#", ".", ".", "#"));
            Dig(0, 3);
            Until(0.46);
            IReadOnlyList<Spot> Changed(double moment)
            {
                var all = new List<Spot>();
                while (now + Tick / 2 < moment)
                    all.AddRange(falls.Step(now += Tick).Blocks);
                return all;
            }
            CollectionAssert.AreEquivalent(new[] { At(0, 4), At(0, 5) }, Changed(0.54));
            CollectionAssert.IsEmpty(Changed(0.9));
            CollectionAssert.AreEquivalent(new[] { At(0, 1), At(0, 2) }, Changed(1));
            CollectionAssert.IsEmpty(Changed(3));
        }

        [Test]
        public void ASpotThatIsFilledAgainInTimeHoldsIt()
        {
            In(Draw("r", "#", ".", "#"));
            Dig(0, 2);
            Until(0.3);
            world[At(0, 2)] = default(Block).Placed(BlockKind.Timber);
            Until(3);
            Assert.AreEqual("3", Rubble());
            Assert.IsTrue(falls.IsStill);
        }

        [Test]
        public void NothingWaitsWhereNothingFalls()
        {
            In(Draw("s", "#", "#"));
            Dig(0, 1);
            Assert.IsTrue(falls.IsStill);
        }

        [Test]
        public void ASpotSaidTwiceIsOneFall()
        {
            In(Draw("r", "#", ".", "#"));
            Dig(0, 2);
            Until(0.46);
            falls.Emptied(At(0, 2), now);
            // By the first time it was said, and the second leaves nothing behind.
            Until(0.92);
            Assert.AreEqual(("1", true), (Rubble(), falls.IsStill));
        }

        [Test]
        public void WhatIsPutOverAHoleFalls()
        {
            In(Draw(".", ".", ".", "#"));
            world[At(0, 3)] = default(Block).Placed(BlockKind.Rubble);
            falls.Changed(At(0, 3), now);
            Until(3);
            Assert.AreEqual("1", Rubble());
        }

        // ---- Long columns, and many

        [Test]
        public void SixteenComeDownFirstAndTheRestHalfASecondLater()
        {
            In(Hall(3, 30));
            for (int y = 3; y < 23; y++)
                world[At(1, y)] = new Block(BlockKind.Rubble);
            world[At(1, 2)] = new Block(BlockKind.Stone);
            Dig(1, 2);
            Until(0.7);
            Assert.AreEqual(("19 20 21 22", 1), (Rubble(1), falls.InAir));
            Until(0.96);
            Assert.AreEqual(string.Join(" ", Enumerable.Range(1, 16)) + " 19 20 21 22", Rubble(1));
            Until(1.1);
            Assert.AreEqual((string.Join(" ", Enumerable.Range(1, 16)), 1), (Rubble(1), falls.InAir));
            Until(3);
            Assert.AreEqual(string.Join(" ", Enumerable.Range(1, 20)), Rubble(1));
        }

        [Test]
        public void TheRestStaysIfSomebodyPutsABlockUnderItInTime()
        {
            In(Hall(3, 30));
            for (int y = 3; y < 23; y++)
                world[At(1, y)] = new Block(BlockKind.Rubble);
            world[At(1, 2)] = new Block(BlockKind.Stone);
            Dig(1, 2);
            Until(0.7);
            world[At(1, 18)] = default(Block).Placed(BlockKind.Timber);
            Until(4);
            Assert.AreEqual(string.Join(" ", Enumerable.Range(1, 16)) + " 19 20 21 22", Rubble(1));
        }

        [Test]
        public void ThirtyTwoAreInTheAirAtMostAndTheOthersWaitTheirTurn()
        {
            In(new World(40, 24));
            for (int x = 0; x < 40; x++)
            {
                world[At(x, 20)] = new Block(BlockKind.Stone);
                world[At(x, 21)] = new Block(BlockKind.Rubble);
                Dig(x, 20);
            }
            int inWorld() => Enumerable.Range(0, 40).Count(x => Rubble(x) != "");
            Until(1);
            Assert.AreEqual((32, 8), (falls.InAir, inWorld()));
            CollectionAssert.AreEqual(Enumerable.Range(32, 8), Enumerable.Range(0, 40).Where(x => Rubble(x) == "21"), "whoever waited longest goes first");
            Until(5);
            Assert.IsTrue(Enumerable.Range(0, 40).All(x => Rubble(x) == "0"));
        }

        [Test]
        public void OneThatFallsOnAnotherComesToLieOnIt()
        {
            In(Hall(3, 24));
            world[At(1, 20)] = default(Block).Placed(BlockKind.Rubble);
            world[At(1, 10)] = new Block(BlockKind.Rubble);
            world[At(1, 19)] = world[At(1, 9)] = new Block(BlockKind.Stone);
            Dig(1, 19);
            // The upper one catches up with it while both fall.
            Until(0.62);
            Dig(1, 9);
            Until(1.4);
            Assert.AreEqual(("", 2), (Rubble(1), falls.InAir));
            Until(4);
            Assert.AreEqual("1 2", Rubble(1));
            Assert.AreEqual((false, true), (world[At(1, 1)].IsPlaced, world[At(1, 2)].IsPlaced), "never through it");
        }

        [Test]
        public void WhatFallsBesideItIsNotInItsWay()
        {
            In(Hall(3, 24));
            world[At(0, 5)] = world[At(1, 10)] = new Block(BlockKind.Rubble);
            world[At(0, 4)] = world[At(1, 9)] = new Block(BlockKind.Stone);
            Dig(1, 9);
            Until(0.4);
            Dig(0, 4);
            // The one from above overtakes the other, which has only begun.
            Until(1.38);
            Assert.AreEqual(("", "1"), (Rubble(0), Rubble(1)));
            Until(2);
            Assert.AreEqual("1", Rubble(0));
        }

        // ---- The World changes under it

        [TestCase(5, 0, "6")]
        [TestCase(0, 1, "0")]
        public void ItLandsWhereItComesToAndNotWhereItOnceWouldHave(int placedAt, int isDug, string lands)
        {
            In(Hall(3, 24));
            world[At(1, 21)] = new Block(BlockKind.Rubble);
            world[At(1, 20)] = new Block(BlockKind.Stone);
            Dig(1, 20);
            Until(1.2);
            world[At(1, placedAt)] = isDug == 1 ? default : default(Block).Placed(BlockKind.Timber);
            Until(4);
            Assert.AreEqual(lands, Rubble(1));
        }

        [Test]
        public void WhatIsPutIntoItsRoomStaysAndTheRestLiesOnTopAsThings()
        {
            In(Hall(3, 24));
            for (int y = 11; y < 14; y++)
                world[At(1, y)] = new Block(BlockKind.Rubble);
            world[At(1, 10)] = new Block(BlockKind.Stone);
            Dig(1, 10);
            while (!falls.IsInTheWay(At(1, 1)) && now < 5)
                falls.Step(now += Tick);
            Assert.AreEqual((false, true, true, false),
                (falls.IsInTheWay(At(1, 0)), falls.IsInTheWay(At(1, 4)), falls.IsInTheWay(At(1, 2)), falls.IsInTheWay(At(1, 5))));
            Assert.IsFalse(falls.IsInTheWay(At(2, 2)), "only its own column");
            world[At(1, 3)] = default(Block).Placed(BlockKind.Timber);
            Until(4);
            Assert.AreEqual(("1 2", BlockKind.Timber), (Rubble(1), world[At(1, 3)].Kind));
            int left = loose.Ids.Single();
            Assert.AreEqual((ItemKind.Rubble, 1, At(1, 4)), (loose[left].Kind, loose[left].Count, loose.At(left)));
            Assert.IsFalse(falls.IsInTheWay(At(1, 2)), "it is down");
        }

        [Test]
        public void NothingLeavesTheWorldWhereAllAboveItIsFull()
        {
            In(Hall(3, 12));
            world[At(1, 10)] = new Block(BlockKind.Stone);
            world[At(1, 11)] = new Block(BlockKind.Rubble);
            int thing = loose.Add(new Stack(ItemKind.Lamp, 1), At(1, 1));
            Dig(1, 10);
            while (!falls.IsInTheWay(At(1, 1)) && now < 5)
                falls.Step(now += Tick);
            for (int y = 2; y < 12; y++)
                world[At(1, y)] = new Block(BlockKind.Stone);
            Until(4);
            Assert.AreEqual(("1", At(1, 11)), (Rubble(1), loose.At(thing)));
        }

        [Test]
        public void AThingThatLiesWhereItLandsComesUpOnTop()
        {
            In(Draw(".", "r", "r", "#", ".", "#"));
            int thing = loose.Add(new Stack(ItemKind.Lamp, 1), At(0, 1)), beside = loose.Add(new Stack(ItemKind.Lamp, 1), At(0, 4));
            Dig(0, 2);
            Until(3);
            Assert.AreEqual(("1 2", At(0, 3), At(0, 4)), (Rubble(), loose.At(thing), loose.At(beside)));
        }

        [Test]
        public void FallingSandTakesItsPaintButEachWallKeepsItsOwn([Values] bool lent)
        {
            In(Draw("r", "#", ".", "#"));
            isLent = spot => lent && spot == At(0, 1);
            world[At(0, 3)] = new Block(BlockKind.Sand, wall: WallKind.Stone).Painted(27).WallPainted(5);
            world[At(0, 1)] = default(Block).Walled(WallKind.BuiltBrick).WallPainted(12);
            Dig(0, 2);
            Until(3);
            Assert.AreEqual(default(Block).Walled(WallKind.Stone).WallPainted(5), world[At(0, 3)]);
            Assert.AreEqual(BlockKind.Sand, world[At(0, 1)].Kind);
            Assert.AreEqual(27, world[At(0, 1)].Paint);
            Assert.AreEqual(WallKind.BuiltBrick, world[At(0, 1)].Wall);
            Assert.AreEqual(12, world[At(0, 1)].WallPaint);
            Assert.AreEqual(lent, world[At(0, 1)].IsPlaced);
        }

        [Test]
        public void EachWallStaysWhereItIsAndWhoPutTheBlockThereStaysKnown()
        {
            In(Draw("r", "#", ".", "#"));
            world[At(0, 3)] = default(Block).Placed(BlockKind.Rubble).Walled(WallKind.Stone);
            world[At(0, 1)] = world[At(0, 1)].Walled(WallKind.Stone);

            Dig(0, 2);
            Until(3);
            Assert.AreEqual(new Block(BlockKind.None, wall: WallKind.Stone), world[At(0, 3)]);
            Assert.AreEqual(default(Block).Placed(BlockKind.Rubble).Walled(WallKind.Stone), world[At(0, 1)]);
        }

        // ---- Objects

        [Test]
        public void AHookOnItsSideFallsWithItAsAThing()
        {
            // Away from the edges, for those would hold the hook.
            In(Draw("....", "..r.", "..#.", "....", "####"));
            objects.Put(new WorldObject(ItemKind.Hook, At(1, 3)));
            Dig(2, 2);
            var told = new HashSet<Chunk>();
            while (now < 3)
                told.UnionWith(falls.Step(now += Tick).Objects);
            Assert.AreEqual("1", Rubble(2));
            Assert.IsEmpty(objects.All);
            Assert.AreEqual(ItemKind.Hook, loose[loose.Ids.Single()].Kind);
            CollectionAssert.AreEqual(new[] { Chunk.Of(At(1, 3)) }, told);
        }

        [Test]
        public void ABlockThatCarriesWhatTheWorldMakerSetStays()
        {
            In(Draw(".r.", ".#.", "...", "###"));
            objects.Put(new WorldObject(ObjectKind.PipeMouth, At(0, 3)));
            Dig(1, 2);
            Until(3);
            Assert.AreEqual("3", Rubble(1));
        }

        [TestCase(ObjectKind.Pot, 2, 1)]
        [TestCase(ObjectKind.Tree, 1, 2)]
        public void WhatIsTakenAwayFromUnderItLetsItFall(ObjectKind kind, int foot, int height)
        {
            In(Draw("r", ".", ".", "#"));
            objects.Put(new WorldObject(kind, At(0, foot), height));
            Until(1);
            Assert.AreEqual("3", Rubble());
            Assert.IsTrue(objects.UseUp(At(0, foot), kind));
            falls.Step(now);
            Until(3);
            Assert.AreEqual("1", Rubble());
        }

        // Rubble in row 3 that was undercut and stayed, for something held it there.
        private void Undercut(params WorldObject[] by)
        {
            In(Draw("...", "...", ".r.", ".#.", "...", "###"));
            foreach (WorldObject it in by)
                objects.Put(it);
            Dig(1, 2);
            Until(1);
            Assert.AreEqual("3", Rubble(1));
        }

        private void TakeAllObjects()
        {
            Chunk chunk = Chunk.Of(At(0, 0));
            objects.Unpack(chunk, new WorldObjects(world).Pack(chunk));
            Assert.IsEmpty(objects.All);
        }

        [TestCase(ObjectKind.Cactus, 2)]
        [TestCase(ObjectKind.Palm, 2)]
        [TestCase(ObjectKind.Saltwort, 1)]
        [TestCase(ObjectKind.Pot, 1)]
        public void UndercutGroundFallsWhenWhatStoodOnItIsTaken(ObjectKind kind, int height)
        {
            Undercut(new WorldObject(kind, At(1, 4), height));
            Assert.IsTrue(objects.UseUp(At(1, 4), kind));
            Until(3);
            Assert.AreEqual("1", Rubble(1));
        }

        [TestCase(ObjectKind.Cactus)]
        [TestCase(ObjectKind.Palm)]
        public void CutAboveItsFootItKeepsItsGround(ObjectKind kind)
        {
            Undercut(new WorldObject(kind, At(1, 4), 2));
            Assert.IsTrue(objects.UseUp(At(1, 5), kind));
            Until(3);
            Assert.AreEqual("3", Rubble(1));
            Assert.IsTrue(objects.UseUp(At(1, 4), kind));
            Until(5);
            Assert.AreEqual("1", Rubble(1));
        }

        [Test]
        public void UndercutGroundFallsWhenAPlayersHookOnItIsTaken()
        {
            Undercut(new WorldObject(ItemKind.Hook, At(1, 4)));
            TakeAllObjects();
            Until(3);
            Assert.AreEqual("1", Rubble(1));
        }

        [Test]
        public void UndercutGroundFallsWhenTheHookOnItGetsABackWall([Values] bool hasWall)
        {
            Undercut(new WorldObject(ItemKind.Hook, At(1, 4)));
            if (hasWall)
                world[At(1, 4)] = world[At(1, 4)].Walled(WallKind.BuiltStone);
            falls.Changed(At(1, 4), now);
            Until(3);
            Assert.AreEqual(hasWall ? "1" : "3", Rubble(1));
            Assert.IsNotNull(objects[At(1, 4)], "It hangs on the wall.");
        }

        [TestCase(ObjectKind.PipeMouth, 0)]
        [TestCase(ObjectKind.PipeMouth, 2)]
        [TestCase(ObjectKind.Hook, 0)]
        public void UndercutGroundFallsWhenWhatItCarriedOnItsSideIsGone(ObjectKind kind, int x)
        {
            Undercut(new WorldObject(kind, At(x, 3)));
            TakeAllObjects();
            Until(3);
            Assert.AreEqual("1", Rubble(1));
        }

        [Test]
        public void UndercutGroundFallsWhenWhatLayInItIsTaken()
        {
            Undercut(new WorldObject(ObjectKind.Pot, At(1, 3)));
            Assert.IsTrue(objects.UseUp(At(1, 3), ObjectKind.Pot));
            Until(3);
            Assert.AreEqual("1", Rubble(1));
        }

        [Test]
        public void ItStaysAsLongAsSomethingElseHoldsIt()
        {
            Undercut(new WorldObject(ObjectKind.Pot, At(1, 4)), new WorldObject(ObjectKind.PipeMouth, At(0, 3)));
            Assert.IsTrue(objects.UseUp(At(1, 4), ObjectKind.Pot));
            Until(3);
            Assert.AreEqual("3", Rubble(1));
        }

        [Test]
        public void UnderAWideOneEachColumnFalls()
        {
            In(Draw("..", "rr", "##", "..", "##"));
            objects.Put(new WorldObject(ItemKind.Table, At(0, 4)));
            Dig(0, 2);
            Dig(1, 2);
            Until(1);
            Assert.AreEqual(("3", "3"), (Rubble(0), Rubble(1)));
            TakeAllObjects();
            Until(3);
            Assert.AreEqual(("1", "1"), (Rubble(0), Rubble(1)));
        }

        [Test]
        public void WhatHungBesideItWithoutItsHelpGoesOnHanging()
        {
            In(Draw(".r", "#.", "..", "##"));
            objects.Put(new WorldObject(ObjectKind.Pot, At(0, 3)));
            Assert.IsTrue(objects.UseUp(At(0, 3), ObjectKind.Pot));
            Until(3);
            Assert.AreEqual("3", Rubble(1));
        }

        // ---- A pipe mouth

        [Test]
        public void RubbleDugOutOfAPipeMouthLetsTheNextOneInAndThatShutsIt()
        {
            In(Draw("#r.", "#r.", "###"));
            objects.Put(new WorldObject(ObjectKind.PipeMouth, At(1, 1)));
            Dig(1, 1);
            Until(3);
            Assert.AreEqual("1", Rubble(1));
            Assert.IsTrue(PipeMouths.IsShut(world, new PipeMouth(At(1, 1), looksRight: true)));
        }

        [Test]
        public void RubbleFromAboveFallsThroughAPipeMouthToTheGround()
        {
            In(Draw("#r.", "##.", "#..", "#..", "###"));
            objects.Put(new WorldObject(ObjectKind.PipeMouth, At(1, 2)));
            Dig(1, 3);
            Until(3);
            Assert.AreEqual("1", Rubble(1));
        }

        // ---- Ground that is kept or lent

        [Test]
        public void KeptAndLentGroundStays([Values] bool lent)
        {
            In(Draw("r", "r", "#", ".", "#"));
            Predicate<Spot> top = spot => spot.Y == 4;
            isKept = lent ? isKept : top;
            isLent = lent ? top : isLent;
            Dig(0, 2);
            Until(3);
            Assert.AreEqual("1 4", Rubble());
        }

        [Test]
        public void WhatLandsOnLentGroundCountsAsPlacedSoThatItIsNotLostWithIt()
        {
            In(Draw("r", "#", ".", "#"));
            isLent = spot => spot.Y < 2;
            Dig(0, 2);
            Until(3);
            Assert.AreEqual(default(Block).Placed(BlockKind.Rubble), world[At(0, 1)]);
        }

        // ---- Before a save

        [Test]
        public void BeforeASaveAllOfItLandsAtOnceAlsoWhatStillWaits()
        {
            In(Hall(5, 60));
            for (int y = 3; y < 43; y++)
                world[At(1, y)] = new Block(BlockKind.Rubble);
            world[At(1, 2)] = world[At(3, 9)] = new Block(BlockKind.Stone);
            world[At(3, 10)] = new Block(BlockKind.Rubble);
            Dig(1, 2);
            Until(0.6);
            Dig(3, 9);
            IReadOnlyList<Spot> changed = falls.LandNow(now).Blocks;
            Assert.AreEqual((string.Join(" ", Enumerable.Range(1, 40)), "1"), (Rubble(1), Rubble(3)));
            Assert.IsTrue(falls.IsStill);
            CollectionAssert.AllItemsAreUnique(changed);
            CollectionAssert.IsSupersetOf(changed, new[] { At(1, 1), At(1, 42), At(3, 1), At(3, 10) });
            CollectionAssert.IsEmpty(falls.LandNow(now).Blocks);
        }

        [Test]
        public void TenThousandRandomDigsMakeAndLoseNothingAndLeaveNothingHanging([Range(1, 5)] int seed)
        {
            var random = new Random(seed);
            In(new World(24, 40));
            for (int x = 0; x < world.Width; x++)
                for (int y = 0; y < world.Height; y++)
                    if (random.Next(10) is int dice && dice > 2)
                        world[At(x, y)] = new Block(dice < 8 ? BlockKind.Rubble : BlockKind.Stone);
            for (int x = 0; x < world.Width; x++)
                for (int y = 0; y < world.Height; y++)
                    if (world[At(x, y)].Kind == BlockKind.None)
                        falls.Emptied(At(x, y), now);
            int Standing() => Enumerable.Range(0, world.Width).Sum(x => Enumerable.Range(0, world.Height).Count(y => world[At(x, y)].Kind == BlockKind.Rubble));
            int all = Standing(), things = 0;
            falls.LandNow(now);
            for (int i = 1; i <= 10_000; i++)
            {
                Spot spot = At(random.Next(world.Width), random.Next(world.Height));
                if (world[spot].Kind != BlockKind.None)
                {
                    if (world[spot].Kind == BlockKind.Rubble)
                        things++;
                    Dig(spot.X, spot.Y);
                }
                // Also into the room of what falls: the Host refuses that, but nothing may be lost by it.
                else if (random.Next(3) > 0)
                {
                    bool isRubble = random.Next(2) == 0;
                    world[spot] = default(Block).Placed(isRubble ? BlockKind.Rubble : BlockKind.Stone);
                    if (isRubble)
                        all++;
                    falls.Changed(spot, now);
                }
                falls.Step(now += Tick);
                foreach (int id in loose.Ids.ToList())
                {
                    things += loose[id].Count;
                    loose.UseUpOne(id);
                }
                if (i % 500 != 0)
                    continue;
                falls.LandNow(now);
                foreach (int id in loose.Ids.ToList())
                {
                    things += loose[id].Count;
                    loose.UseUpOne(id);
                }
                Assert.AreEqual(all, Standing() + things, $"after {i}");
                for (int x = 0; x < world.Width; x++)
                    for (int y = 1; y < world.Height; y++)
                        Assert.IsFalse(world[At(x, y)].Kind == BlockKind.Rubble && world[At(x, y - 1)].Kind == BlockKind.None, $"({x}, {y}) hangs after {i}");
            }
        }
    }
}
