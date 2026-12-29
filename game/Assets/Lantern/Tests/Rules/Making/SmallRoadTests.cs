using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class SmallRoadTests
    {
        private MadeWorld made, turned;
        private SmallPlan east, west;

        [OneTimeSetUp]
        public void BothSides()
        {
            made = SmallMeadowTests.Make(1, false);
            turned = SmallMeadowTests.Make(1, true);
            east = SmallPlan.Draw(1, made.Plan.Attempt, false, out _);
            west = SmallPlan.Draw(1, turned.Plan.Attempt, true, out _);
        }

        [Test]
        public void ARejectedPlanCostsNoWorld()
        {
            Assert.IsNull(SmallPlan.Draw(1, 0, false, out string why));
            Assert.That(made.Failures[0], Does.Contain(why));
            Assert.AreEqual(1, made.Plan.Attempt);
            Assert.AreEqual(1, made.WorldsBuilt);
            Assert.AreEqual(1, turned.WorldsBuilt);
            Assert.NotNull(made.Plan.Small);
            Assert.NotNull(turned.Plan.Small);
            Assert.IsFalse(made.Plan.Small.Mirrored);
            Assert.IsTrue(turned.Plan.Small.Mirrored);
            Assert.AreEqual(east.Start, made.Plan.Start);
            Assert.AreEqual(west.Start, turned.Plan.Start);
            Assert.IsFalse(east.Mirrored);
            Assert.IsTrue(west.Mirrored);
        }

        [TestCase(350, 351, 356, 357)]
        [TestCase(250, 251, 256, 257)]
        [TestCase(140, 141, 146, 147)]
        [TestCase(56, 57, 62, 63)]
        [TestCase(228, 229, 234, 235)]
        public void FeetAreOneAboveTheFloor(int floor, int feet, int last, int ceiling)
        {
            int centre = floor == 228 ? 184 : 452;
            for (int x = centre; x < centre + 3; x++)
            {
                Assert.AreEqual(BlockKind.Stone, made.World[new Spot(x, floor)].Kind);
                for (int y = feet; y <= last; y++)
                    Assert.AreEqual(BlockKind.None, made.World[new Spot(x, y)].Kind);
                Assert.AreEqual(BlockKind.Stone, made.World[new Spot(x, ceiling)].Kind);
            }
        }

        [Test]
        public void FromTheFrameToTheLanding()
        {
            for (int x = 0; x < 2000; x++)
                for (int y = 0; y < 2; y++)
                    Assert.AreEqual(BlockKind.Frame, made.World[new Spot(x, y)].Kind);
            Assert.AreEqual(BlockKind.HardStone, made.World[new Spot(901, 2)].Kind);
            Assert.AreEqual(BlockKind.None, made.World[new Spot(901, 3)].Kind);
            Assert.AreEqual(BlockShape.Platform, made.World[new Spot(901, 5)].Shape);
            Assert.AreEqual(BlockKind.Stone, made.World[new Spot(1610, 399)].Kind);
            Assert.AreEqual(BlockKind.None, made.World[new Spot(1610, 400)].Kind);
            Assert.AreEqual(BlockShape.Platform, made.World[new Spot(1601, 399)].Shape);
            Assert.AreEqual(420, made.World.LowestGround);
            // The lowest dry ground is in the Whitewood's crevasse, in a hollow, in the pond's bed or in a ditch.
            Assert.AreEqual(made.Plan.Surface.Min() + 1, made.World.SkyFrom);
            Assert.That(made.World.SkyFrom, Is.InRange(412, 418));
        }

        [Test]
        public void TheOtherWorldIsTheFirstOneTurned()
        {
            Assert.AreEqual(made.Plan.Attempt, turned.Plan.Attempt);
            CollectionAssert.AreEqual(made.Plan.LayerBorder.Reverse(), turned.Plan.LayerBorder);
            CollectionAssert.AreEqual(made.Plan.Small.Places.Select(place => place.Mirrored().ToString()),
                turned.Plan.Small.Places.Select(place => place.ToString()));
            for (int y = 0; y < 600; y++)
                for (int x = 0; x < 2000; x++)
                {
                    Block block = made.World[new Spot(x, y)];
                    BlockShape shape = block.Shape == BlockShape.CeilingRisesLeft ? BlockShape.CeilingRisesRight
                        : block.Shape == BlockShape.CeilingRisesRight ? BlockShape.CeilingRisesLeft : block.Shape;
                    if (!block.Shaped(shape).Equals(turned.World[new Spot(1999 - x, y)]))
                        Assert.Fail($"The Block at {x}, {y} did not turn.");
                }
        }

        [Test]
        public void EveryWayComesHomeOnBothSides()
        {
            foreach (MadeWorld side in new[] { made, turned })
                Assert.IsEmpty(WorldCheck.Failures(side.World, side.Plan, WorldRecipe.Small));
        }

        [Test]
        public void AnOpenedWorldHasTheGroundOfItsSavedPlan()
        {
            foreach (MadeWorld side in new[] { made, turned })
            {
                var id = new Guid("7b0f4f0e-3c52-4a7e-8f1d-2a6c9d5e1b33");
                var disk = new PretendDisk();
                new Saves(disk).Save(new SavedWorld(id, "Old Harbour", side), new DateTime(2026, 12, 29, 20, 30, 0, DateTimeKind.Utc));
                SavedWorld opened = new Saves(disk).OpenWorld(id).It;

                Assert.AreEqual(side.Plan.Small.Places.Select(place => place.ToString()), opened.Plan.Small.Places.Select(place => place.ToString()));
                for (int y = 0; y < 600; y++)
                    for (int x = 0; x < 2000; x++)
                        if (!side.World[new Spot(x, y)].Equals(opened.World[new Spot(x, y)]))
                            Assert.Fail($"The Block at {x}, {y} is another one.");
                // They read the ways, the reservations and the wavy border from the Plan that was in the file.
                Assert.IsEmpty(WorldCheck.Failures(opened.World, opened.Plan, WorldRecipe.Small));
            }
        }

        [Test]
        public void TheFrameAndTheSurfaceStillHaveTheirUsualChecks()
        {
            var spots = new[] { new Spot(0, 77), new Spot(900, 419), new Spot(900, 426), new Spot(made.Plan.Start.X - 10, 432) };
            var old = spots.Select(spot => made.World[spot]).ToArray();
            try
            {
                made.World[spots[0]] = default;
                made.World[spots[1]] = new Block(BlockKind.HardStone);
                made.World[spots[2]] = new Block(BlockKind.Rubble);
                made.World[spots[3]] = new Block(BlockKind.Stone);
                made.Plan.Surface[35] = 400;
                var errors = WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Small);
                foreach (string check in new[] { "C01", "C08", "C10", "C11", "C13" })
                    Assert.IsTrue(errors.Any(error => error.StartsWith(check)), check + " missing " + string.Join("\n", errors));
            }
            finally
            {
                made.Plan.Surface[35] = 420;
                for (int i = 0; i < spots.Length; i++)
                    made.World[spots[i]] = old[i];
            }
        }

        [Test]
        public void AReservationKeepsItsOriginalStoneAtTheWavyBorder()
        {
            var spot = new Spot(186, 33);
            Block old = made.World[spot];
            try
            {
                var other = old.Kind == BlockKind.Stone ? BlockKind.HardStone : BlockKind.Stone;
                made.World[spot] = new Block(other, wall: WallKind.Stone);
                var errors = WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Small);
                Assert.IsTrue(errors.Any(error => error.StartsWith("S3") && error.Contains("basin_1")));
            }
            finally
            {
                made.World[spot] = old;
            }
        }

        [TestCase(1100, 280, 4, BlockKind.None, "S1", "shaft_1100")]
        [TestCase(1100, 280, 4, BlockKind.None, "S4", "shaft_1100")]
        [TestCase(1602, 424, 1, BlockKind.Silt, "S4", "big_green_rare_2_shaft")]
        [TestCase(1100, 252, 1, BlockKind.Stone, "S1", "road_upper_caverns_east")]
        [TestCase(1863, 351, 1, BlockKind.Stone, "S1", "road_street")]
        [TestCase(1612, 400, 1, BlockKind.Stone, "S1", "big_green_rare_2_landing")]
        [TestCase(942, 302, 1, BlockKind.None, "S3", "stitch_hall")]
        [TestCase(186, 27, 1, BlockKind.None, "S3", "basin_1")]
        [TestCase(1602, 421, 1, BlockKind.Silt, "S4", "big_green_rare_2_shaft")]
        [TestCase(635, 357, 1, BlockKind.Silt, "S4", "road_street")]
        [TestCase(640, 356, 1, BlockKind.Stone, "S4", "road_street")]
        public void TheCheckNamesTheBrokenPlace(int x, int y, int width, BlockKind kind, string check, string name)
        {
            var spots = Enumerable.Range(x, width).Select(i => new Spot(i, y)).ToArray();
            var old = spots.Select(spot => made.World[spot]).ToArray();
            try
            {
                foreach (Spot spot in spots)
                    made.World[spot] = new Block(kind, wall: WallKind.Stone);
                var errors = WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Small);
                Assert.IsTrue(errors.Any(error => error.StartsWith(check) && error.Contains(name)), string.Join("\n", errors));
            }
            finally
            {
                for (int i = 0; i < spots.Length; i++)
                    made.World[spots[i]] = old[i];
            }
        }

        // Silt over the street, with a gap under it and then with a Platform in the gap.
        [TestCase(1, BlockShape.Full)]
        [TestCase(2, BlockShape.Platform)]
        public void LooseGroundHighOverARoadFallsOnItToo(int gap, BlockShape lowest)
        {
            var changes = new List<(Spot, Block)> { (new Spot(635, 357 + gap), new Block(BlockKind.Silt, wall: WallKind.Stone)) };
            for (int up = 0; up < gap; up++)
                changes.Add((new Spot(635, 357 + up), up == 0 && lowest == BlockShape.Platform
                    ? new Block(BlockKind.Timber, lowest, WallKind.Stone) : new Block(BlockKind.None, wall: WallKind.Stone)));
            string[] errors = With(changes);
            Assert.IsTrue(errors.Any(error => error.StartsWith("S4 road_street")), string.Join("\n", errors));
        }

        // From row 410 up to the grass, one column wide.
        private static IEnumerable<(Spot, Block)> Pit(int top) =>
            Enumerable.Range(410, top - 409).Select(y => (new Spot(290, y), new Block(BlockKind.None, wall: WallKind.Stone)));

        [Test]
        public void WhoeverWalksIntoAPitIsCaught()
        {
            string[] errors = With(Pit(420));
            // With a pick one gets out of it.
            Assert.AreEqual(1, errors.Length, string.Join("\n", errors));
            Assert.That(errors[0], Does.StartWith("C09").And.Contain("(290, 410)"));
        }

        [Test]
        public void WhoeverDigsIntoAPitOfHardStoneIsCaught()
        {
            var hard = new Block(BlockKind.HardStone, wall: WallKind.Stone);
            // Nobody who only walks comes into it: its lid is whole.
            var changes = Pit(419).Append((new Spot(290, 409), hard))
                .Concat(Enumerable.Range(409, 12).SelectMany(y => new[] { (new Spot(289, y), hard), (new Spot(291, y), hard) }));
            string[] errors = With(changes);
            Assert.IsTrue(errors.Any(error => error.StartsWith("C09")), string.Join("\n", errors));
        }

        [Test]
        public void AWorldWithoutItsStartIsRefused()
        {
            int at = made.Plan.Finds.FindIndex(find => find.Kind == FindKind.Start);
            Find start = made.Plan.Finds[at];
            made.Plan.Finds.RemoveAt(at);
            try
            {
                string[] errors = With(Array.Empty<(Spot, Block)>());
                Assert.IsTrue(errors.Any(error => error.StartsWith("C02")), string.Join("\n", errors));
            }
            finally
            {
                made.Plan.Finds.Insert(at, start);
            }
        }

        private string[] With(IEnumerable<(Spot Spot, Block Block)> changes)
        {
            var old = new List<(Spot Spot, Block Block)>();
            try
            {
                foreach ((Spot spot, Block block) in changes)
                {
                    old.Add((spot, made.World[spot]));
                    made.World[spot] = block;
                }
                return WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Small).ToArray();
            }
            finally
            {
                foreach ((Spot spot, Block block) in old)
                    made.World[spot] = block;
            }
        }

        [Test]
        public void WalkingNeedsAReturnAndCannotUseADash()
        {
            var world = new World(20, 12);
            var area = new Area(2, 2, 16, 9);
            for (int x = 2; x < 18; x++)
                if (x < 6 || x > 11)
                    world[new Spot(x, 2)] = new Block(BlockKind.Stone);
            var from = new Spot(5, 3);
            var to = new Spot(12, 3);
            Assert.IsTrue(new Walker(world, Array.Empty<Find>()).From(from, false).ReachesAndReturns(to));
            Assert.IsFalse(WorldCheck.OnFoot(world, area, from, to));
            world[new Spot(6, 2)] = new Block(BlockKind.Stone);
            world[new Spot(7, 2)] = new Block(BlockKind.Stone);
            Assert.IsTrue(WorldCheck.OnFoot(world, area, from, to));
            world[new Spot(12, 7)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.IsFalse(WorldCheck.OnFoot(world, area, new Spot(12, 8), to), "A fall of five is one-way.");
        }
    }
}
