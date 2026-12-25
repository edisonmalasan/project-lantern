using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// That a larger World is asked everything before a player gets it, and that a fault in one place is seen: slice 2b-2e of
    /// docs/sandbox/ticket-lands-maker.md, checks C01 to C25 and C62 to C66.
    /// </summary>
    public sealed class CityChecksTests
    {
        private World world;
        private WorldPlan plan;

        [SetUp]
        public void MakeOne()
        {
            // Never one that another test looks at: these are broken.
            MadeWorld made = WorldMaker.Make(1, WorldRecipe.Larger);
            world = made.World;
            plan = made.Plan;
        }

        private void AssertFails(string number, string words = "")
        {
            IReadOnlyList<string> failures = WorldCheck.Failures(world, plan, WorldRecipe.Larger);
            Assert.IsTrue(failures.Any(line => line.StartsWith(number + ":", StringComparison.Ordinal) && line.Contains(words)),
                $"{number} is not in: {string.Join("; ", failures)}");
        }

        private void Put(Spot spot, BlockKind kind) => world[spot] = new Block(kind, wall: world[spot].Wall);
        private void Remove(FindKind kind) => plan.Finds.RemoveAll(find => find.Kind == kind);
        private Spot Only(FindKind kind) => plan.Finds.Single(find => find.Kind == kind).Spot;

        private Spot At(MeadowKind kind, int i, int row)
        {
            MeadowPart part = MeadowGroundTests.LayoutOf(plan).Parts.Single(one => one.Kind == kind);
            return new Spot(MeadowGroundTests.ColumnOf(part, i), row);
        }

        [Test]
        public void EveryMadeWorldPassesWhicheverSideItsBelfryIsOn()
        {
            var sides = new HashSet<bool>();
            for (int seed = 1; seed <= 10; seed++)
            {
                MadeWorld made = MeadowGroundTests.Make(seed);
                CollectionAssert.IsEmpty(WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Larger), $"seed {seed}");
                sides.Add(made.Plan.Belfry.X < 400);
            }
            Assert.AreEqual(2, sides.Count);
        }

        [Test]
        public void TheMakerThrowsAWorldAwayThatFailsACheck()
        {
            WorldRecipe hard = WorldRecipe.Larger;
            hard.BrassNear = 10_000;
            hard.Attempts = 2;

            MadeWorld made = WorldMaker.Make(1, hard);

            Assert.IsNull(made.World);
            Assert.AreEqual(2, made.Failures.Count(line => line.Contains("C07")), string.Join("; ", made.Failures));
        }

        [Test]
        public void SomethingOnTheStallsPlotFailsC25()
        {
            Spot above = At(MeadowKind.StallPlot, 2, 204), ground = At(MeadowKind.StallPlot, 31, 190);
            Put(above, BlockKind.Stone);
            AssertFails("C25");
            Put(above, BlockKind.None);
            Put(ground, BlockKind.None);
            AssertFails("C25");
            Put(ground, BlockKind.MeadowSoil);
            plan.Finds.Add(new Find(FindKind.Pot, new Spot(ground.X, 191)));
            AssertFails("C25");
        }

        [TestCase(0, 189, BlockKind.None)]
        [TestCase(10, 195, BlockKind.Frame)]
        [TestCase(0, 191, BlockKind.Frame)]
        public void AWrongBlockInTheCrookedHouseFailsC62(int i, int row, BlockKind kind)
        {
            Put(At(MeadowKind.CrookedHouse, 4 + i, row), kind);
            AssertFails("C62", "as drawn");
        }

        [Test]
        public void AWallBeforeTheCrookedHouseFailsC62()
        {
            for (int row = 191; row < 239; row++)
                foreach (int i in new[] { 3, 24 })
                    Put(At(MeadowKind.CrookedHouse, i, row), BlockKind.Stone);
            AssertFails("C62", "door");
        }

        [Test]
        public void AFrameAnywhereElseStillFailsC01()
        {
            Put(new Spot(300, 100), BlockKind.Frame);
            AssertFails("C01");
        }

        // Only what is drawn as frame may be one there, as under Neverback's run.
        [Test]
        public void AFrameUnderAPieceOfTheSideLandsFailsC01()
        {
            SidePart ribs = SideLayout.Draw(plan.Seed, plan.Attempt).SelectMany(side => side.Parts).Single(part => part.Kind == SideKind.Ribs);
            Put(new Spot(ribs.X + 10, 190 - 3), BlockKind.Frame);
            AssertFails("C01");
        }

        [Test]
        public void NoCrumbOrTwoOrOneInTheOpenFailsC63()
        {
            Spot crumb = Only(FindKind.Crumb);
            // Open from above: whoever falls in is with Crumb without digging.
            Put(new Spot(crumb.X, crumb.Y + 2), BlockKind.None);
            AssertFails("C63", "pocket");
            Put(new Spot(crumb.X, crumb.Y + 2), BlockKind.MeadowSoil);
            Put(new Spot(crumb.X + 1, crumb.Y), BlockKind.None);
            AssertFails("C63", "pocket");
            Put(new Spot(crumb.X + 1, crumb.Y), BlockKind.MeadowSoil);
            for (int x = 397; x <= 403; x++)
                Put(new Spot(x, 187), BlockKind.Frame);
            foreach (int x in new[] { 397, 403 })
                for (int y = 179; y <= 187; y++)
                    Put(new Spot(x, y), BlockKind.Frame);
            for (int x = 397; x <= 403; x++)
                Put(new Spot(x, 179), BlockKind.Frame);
            AssertFails("C63", "dig to");
            plan.Finds.Add(new Find(FindKind.Crumb, new Spot(crumb.X, crumb.Y + 1)));
            AssertFails("C63", "2");
            Remove(FindKind.Crumb);
            AssertFails("C63", "0");
        }

        [Test]
        public void SevenStretchesForMobsFailC20()
        {
            plan.MobStretches.RemoveRange(7, plan.MobStretches.Count - 7);
            AssertFails("C20", "7 stretches");
        }

        [Test]
        public void NoPegOrOneBehindAnOpenDoorOrOutOfReachFailsC64()
        {
            Spot peg = Only(FindKind.Peg);
            Area cellar = plan.Reserved.Single(area => area.Width == 12 && area.Height == 8 && area.Contains(peg));
            bool isRight = world[new Spot(cellar.X, peg.Y)].Kind == BlockKind.Timber;
            int door = isRight ? cellar.X : cellar.Right, outside = isRight ? door - 1 : door + 1;
            for (int up = 0; up <= 1; up++)
                Put(new Spot(door, peg.Y + up), BlockKind.None);
            AssertFails("C64", "as drawn");
            for (int up = 0; up <= 1; up++)
                Put(new Spot(door, peg.Y + up), BlockKind.Timber);
            world[new Spot(door, peg.Y + 1)] = new Block(BlockKind.Timber, BlockShape.Platform);
            AssertFails("C64", "as drawn");
            Put(new Spot(door, peg.Y + 1), BlockKind.Timber);
            Put(new Spot(cellar.X + 5, cellar.Top), BlockKind.None);
            AssertFails("C64", "as drawn");
            Put(new Spot(cellar.X + 5, cellar.Top), BlockKind.Stone);
            Put(new Spot(outside, peg.Y), BlockKind.Stone);
            AssertFails("C64", "door");
            Remove(FindKind.Peg);
            AssertFails("C64", "0");
        }

        [TestCase(FindKind.Tree, "timber")]
        [TestCase(FindKind.Lampcap, "lampcaps")]
        [TestCase(FindKind.Bed, "beds")]
        [TestCase(FindKind.FlatStone, "flat stones")]
        public void TooLittleForFourFailsC65(FindKind kind, string word)
        {
            Remove(kind);
            AssertFails("C65", "0 " + word);
        }

        // Everything of these columns and rows that counts for a land becomes stone.
        private void TurnToStone(int from, int to, int lowest, int highest)
        {
            for (int x = from; x <= to; x++)
                for (int y = lowest; y <= highest; y++)
                    if (LandTable.Real.CountsForALand(world[new Spot(x, y)].Kind))
                        Put(new Spot(x, y), BlockKind.Stone);
        }

        // At both ends of the World and by the road. The World is asked from its lowest row up, so the
        // first Spot it names is at the lowest place of the stretch.
        [TestCase(2, 20, 150, 239, 191)]
        [TestCase(779, 797, 150, 239, 191)]
        [TestCase(100, 160, 108, 150, 120)]
        public void AStretchThatIsNotItsLandFailsC66(int from, int to, int lowest, int highest, int row)
        {
            TurnToStone(from, to, lowest, highest);
            AssertFails("C66", $", {row}) ");
        }

        [Test]
        public void ABurrowThatIsNotTheMeadowFailsC66()
        {
            // The dens are in the lowest row of the burrows. Asked is from 32 columns inside the Meadow, and 24 to each side count.
            Spot first = Enumerable.Range(240, 320).Select(x => new Spot(x, 178)).First(spot => Walker.IsStanding(world, spot));
            TurnToStone(first.X - 24, first.X + 24, 140, 215);
            AssertFails("C66", $"{first} should be LongMeadow, but is Caverns");
        }

        [Test]
        public void CloseToTheNextLandNothingIsAsked()
        {
            // Whoever stands 32 columns inside sees 24 to each side.
            TurnToStone(200, 207, 108, 239);
            Assert.IsFalse(WorldCheck.Failures(world, plan, WorldRecipe.Larger).Any(line => line.StartsWith("C66", StringComparison.Ordinal)));
        }

        [Test]
        public void ALandThatALittleDiggingWouldEndFailsC66()
        {
            var objects = WorldObjects.Of(world, plan);
            var spot = new Spot(2, plan.Surface[2] + 1);
            LandKind land = LandTable.Real.At(world, objects, spot).Land;
            // One Block after the other from below, until it has what it needs and no more, which at the World's end will do.
            LandTable.Real.Holds(world, objects, spot, land, out int count);
            foreach (Spot one in Enumerable.Range(0, 60 * 26).Select(i => new Spot(2 + i % 26, 165 + i / 26)))
                if (count > 300 && LandTable.Real.CountsForALand(world[one].Kind))
                {
                    TurnToStone(one.X, one.X, one.Y, one.Y);
                    LandTable.Real.Holds(world, objects, spot, land, out count);
                }
            Assert.AreEqual(300, count);
            Assert.IsTrue(LandTable.Real.Holds(world, objects, spot, land, out _));
            Spot last = Enumerable.Range(0, 60 * 26).Select(i => new Spot(2 + i % 26, 165 + i / 26)).First(one => LandTable.Real.CountsForALand(world[one].Kind));
            TurnToStone(last.X, last.X, last.Y, last.Y);
            AssertFails("C66", $"{spot} should be {land}, but is {LandTable.Real.At(world, objects, spot).Land} with 299");
        }

        [Test]
        public void TooLittleBrassForFourFailsC65()
        {
            for (int x = 0; x < 800; x++)
                for (int y = 0; y < 240; y++)
                    if (world[new Spot(x, y)].Kind == BlockKind.BrassOre)
                        Put(new Spot(x, y), BlockKind.Stone);
            AssertFails("C65", "0 brass");
        }

        // The checks of the first World, with this one's numbers.
        [Test]
        public void AFaultThatTheFirstWorldKnowsIsSeenHereToo()
        {
            for (int i = 0; i < 20; i++)
                plan.Finds.Remove(plan.Finds.First(find => find.Kind == FindKind.Lampcap));
            AssertFails("C03", "Lampcap");
            plan.Surface[100] += 4;
            AssertFails("C10");
            plan.Surface[100] -= 4;
            plan.Belfry = new Area(plan.Belfry.X + 1, plan.Belfry.Y, plan.Belfry.Width, plan.Belfry.Height);
            AssertFails("C12");
            plan.Belfry = new Area(plan.Belfry.X - 1, plan.Belfry.Y, plan.Belfry.Width, plan.Belfry.Height);
            Remove(FindKind.PipeMouth);
            AssertFails("C20");
        }

        // As in the first World: no stairs under a ceiling, and nothing handmade is cut.
        [Test]
        public void TheCornersOfTheCeilingsAreCut()
        {
            int cut = 0;
            var corner = new Spot(0, 0);
            for (int x = 2; x < 798; x++)
                for (int y = 2; y < 200; y++)
                {
                    BlockShape shape = world[new Spot(x, y)].Shape;
                    if (shape != BlockShape.CeilingRisesLeft && shape != BlockShape.CeilingRisesRight)
                        continue;
                    corner = new Spot(x, y);
                    cut++;
                    Assert.IsTrue(Slopes.IsNatural(world[corner].Kind), $"{corner}");
                    Assert.IsFalse(plan.Reserved.Any(place => place.Contains(corner)), $"{corner}");
                }
            Assert.Greater(cut, 20);
            world[corner] = world[corner].Shaped(BlockShape.Full);
            AssertFails("C21");
        }
    }
}
