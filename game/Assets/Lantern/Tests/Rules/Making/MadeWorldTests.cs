using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What the finished maker promises, and that the checks see a World that is broken in one place.</summary>
    public sealed class MadeWorldTests
    {
        private World world;
        private WorldPlan plan;

        [SetUp]
        public void MakeOne()
        {
            MadeWorld made = WorldMaker.Make(1, WorldRecipe.First);
            world = made.World;
            plan = made.Plan;
        }

        private IReadOnlyList<string> Failures(WorldRecipe recipe = null) => WorldCheck.Failures(world, plan, recipe ?? WorldRecipe.First);

        private void AssertFails(string number, WorldRecipe recipe = null)
        {
            IReadOnlyList<string> failures = Failures(recipe);
            Assert.IsTrue(failures.Any(line => line.StartsWith(number + ":", StringComparison.Ordinal)), $"{number} is not in: {string.Join("; ", failures)}");
        }

        private void Put(int x, int y, BlockKind kind) => world[new Spot(x, y)] = new Block(kind, wall: world[new Spot(x, y)].Wall);
        private Spot First(FindKind kind) => plan.Finds.First(find => find.Kind == kind).Spot;

        private void Remove(FindKind kind, Predicate<Find> which) => plan.Finds.RemoveAll(find => find.Kind == kind && which(find));

        [Test]
        public void AMadeWorldPassesEveryCheck() => Assert.IsEmpty(Failures());

        // These numbers may change only together with the version of the maker. The same seed must give the same World
        // on every PC, in Unity and on GitHub's machines.
        [TestCase(1ul, 1243054331595566905ul)]
        [TestCase(2ul, 38437081340516575ul)]
        [TestCase(18446744073709551615ul, 17558033008173960189ul)]
        public void TheSameSeedGivesTheSameWorldForEver(ulong seed, ulong expected)
        {
            Assert.AreEqual(expected, WorldMaker.Make(seed, WorldRecipe.First).CheckNumber());
        }

        [Test]
        public void TheCheckNumberSeesOneBlockAndOneFind()
        {
            MadeWorld one = WorldMaker.Make(7, WorldRecipe.First), other = WorldMaker.Make(7, WorldRecipe.First);
            Assert.AreEqual(one.CheckNumber(), other.CheckNumber());

            Block before = other.World[new Spot(4, 40)];
            foreach (Block changed in new[]
            {
                new Block(BlockKind.Frame, before.Shape, before.Wall), before.Walled(WallKind.None),
                before.Shaped(BlockShape.Platform), before.Switched(true)
            })
            {
                other.World[new Spot(4, 40)] = changed;
                Assert.AreNotEqual(before, changed);
                Assert.AreNotEqual(one.CheckNumber(), other.CheckNumber(), changed.ToString());
            }

            other.World[new Spot(4, 40)] = before;
            other.Plan.Finds.RemoveAt(3);
            Assert.AreNotEqual(one.CheckNumber(), other.CheckNumber());
        }

        [Test]
        public void TheCheckNumberSeesTheSmallPlan()
        {
            MadeWorld made = WorldMaker.Make(7, WorldRecipe.First);
            var numbers = new List<ulong> { made.CheckNumber() };
            foreach (bool isMirrored in new[] { false, true })
            {
                made.Plan.Small = Enumerable.Range(0, 20).Select(attempt => SmallPlan.Draw(7, attempt, isMirrored, out _)).First(plan => plan != null);
                numbers.Add(made.CheckNumber());
            }
            Assert.AreEqual(3, numbers.Distinct().Count());
        }

        [Test]
        public void DifferentSeedsGiveDifferentWorlds()
        {
            Assert.AreEqual(10, Enumerable.Range(1, 10).Select(seed => WorldMaker.Make((ulong)seed, WorldRecipe.First).CheckNumber()).Distinct().Count());
        }

        [Test]
        public void AFailedAttemptIsThrownAwayAndTheNextOneIsRemembered()
        {
            // More brass near the start than most Worlds have.
            WorldRecipe hard = WorldRecipe.First;
            hard.BrassNear = 50;
            hard.Attempts = 100;

            MadeWorld made = Enumerable.Range(1, 20).Select(seed => WorldMaker.Make((ulong)seed, hard)).First(one => one.World != null && one.Failures.Count > 0);

            Assert.AreEqual(made.Failures.Count, made.Plan.Attempt);
            Assert.IsTrue(made.Failures.All(line => line.Contains("C07")));
            Assert.IsEmpty(WorldCheck.Failures(made.World, made.Plan, hard));
        }

        [Test]
        public void AnotherRecipeCanAskForFlatterHills([Range(1, 5)] int seed)
        {
            WorldRecipe flat = WorldRecipe.First;
            flat.SteepestStep = 1;

            int[] surface = WorldMaker.Make((ulong)seed, flat).Plan.Surface;

            Assert.LessOrEqual(Enumerable.Range(1, surface.Length - 1).Max(x => Math.Abs(surface[x] - surface[x - 1])), 1);
        }

        [Test]
        public void HandmadePlacesKeepTheirCorners()
        {
            // Tunnels this high end one Block under the ceiling of the Lamplighter's Room, where a corner would be cut.
            WorldRecipe high = WorldRecipe.First;
            high.TunnelHeight = 5;

            foreach (int seed in new[] { 2, 3, 4, 6 })
            {
                MadeWorld made = WorldMaker.Make((ulong)seed, high);
                Assert.IsEmpty(made.Failures, $"seed {seed}");
                foreach (Area place in made.Plan.Reserved)
                    for (int x = place.X; x <= place.Right; x++)
                        for (int y = place.Y; y <= place.Top; y++)
                        {
                            BlockShape shape = made.World[new Spot(x, y)].Shape;
                            Assert.IsTrue(shape == BlockShape.Full || shape == BlockShape.Platform, $"seed {seed}, {x}, {y}");
                        }
            }
        }

        [Test]
        public void AVeinThatCannotGrowToItsSizeIsNotMadeSmaller()
        {
            WorldRecipe large = WorldRecipe.First;
            large.BrassVeinSize = new Amount(195, 195);
            large.Attempts = 2;

            IReadOnlyList<string> failures = WorldMaker.Make(1, large).Failures;

            Assert.AreEqual(2, failures.Count);
            Assert.IsTrue(failures.All(line => line.Contains("no room")), string.Join("; ", failures));
            Assert.IsEmpty(WorldMaker.Make(1, large).Faults, "Finding no room is not an error.");
        }

        [Test]
        public void AfterTwentyAttemptsThereIsNoWorld()
        {
            WorldRecipe impossible = WorldRecipe.First;
            impossible.BrassNear = 10000;

            MadeWorld made = WorldMaker.Make(1, impossible);

            Assert.IsNull(made.World);
            Assert.IsNull(made.Plan);
            Assert.AreEqual(20, made.Failures.Count);
        }

        // A step that works badly is hidden by the next attempt, but not if one is needed too often.
        [Test]
        public void HardlyAnySeedNeedsASecondAttempt()
        {
            string[] failures = Enumerable.Range(1, 100).SelectMany(seed => WorldMaker.Make((ulong)seed, WorldRecipe.First).Failures).ToArray();
            Assert.LessOrEqual(failures.Length, 2, string.Join("; ", failures.Take(5)));
        }

        // So much that trees strewn by chance alone would often be too few.
        [Test]
        public void TreesNearTheStartArePlantedFirst([Range(1, 20)] int seed)
        {
            WorldRecipe woody = WorldRecipe.First;
            woody.TreeCellsNear = 60;
            Assert.IsEmpty(WorldMaker.Make((ulong)seed, woody).Failures);
        }

        [Test]
        public void NobodyCanStandInAStoneSoC02Fails()
        {
            Put(plan.Start.X, plan.Start.Y, BlockKind.Stone);
            AssertFails("C02");
        }

        [Test]
        public void APotInAPitFailsC05EvenThoughTheWayDownIsOpen()
        {
            for (int x = 202; x <= 203; x++)
                for (int y = 72; y <= 80; y++)
                    Put(x, y, BlockKind.None);
            Assert.IsFalse(Failures().Any(line => line.StartsWith("C05")), "The pit alone.");

            plan.Finds.Add(new Find(FindKind.Pot, new Spot(202, 72)));
            AssertFails("C05");
        }

        [Test]
        public void TwoThingsInOneSpotFailC05()
        {
            Spot tree = First(FindKind.Tree);
            var secondCell = new Spot(tree.X, tree.Y + 1);
            foreach (Spot spot in new[] { First(FindKind.Glowbud), secondCell })
            {
                plan.Finds.Add(new Find(FindKind.Pot, spot));
                AssertFails("C05");
                plan.Finds.RemoveAt(plan.Finds.Count - 1);
            }
            Assert.IsEmpty(Failures());
        }

        [Test]
        public void AThingInsideABlockFailsC05()
        {
            // In the side wall of a chamber, one up from its floor: somebody who stands beside it would reach it.
            Spot wall = plan.Chambers.Where(one => !one.IsSmallRoom).SelectMany(one => new[] { one.Inside.X - 1, one.Inside.Right + 1 }
                .Select(x => new Spot(x, one.Floor + 1))).First(spot => world[spot].Kind == BlockKind.Stone);
            foreach (FindKind kind in new[] { FindKind.Pot, FindKind.Hook })
            {
                plan.Finds.Add(new Find(kind, wall));
                AssertFails("C05");
                plan.Finds.RemoveAt(plan.Finds.Count - 1);
            }
        }

        [Test]
        public void AGroundThatIsTooHighFailsC10()
        {
            Array.Fill(plan.Surface, 90);
            AssertFails("C10");
        }

        [Test]
        public void AStartThatIsNotFlatFailsC11()
        {
            plan.Surface[190] = 79;
            AssertFails("C11");
        }

        [Test]
        public void ABelfryInTheWrongPlaceFailsC12()
        {
            WorldRecipe farther = WorldRecipe.First, higher = WorldRecipe.First;
            farther.BelfryFromStart = new Amount(150, 160);
            higher.FlatRow = 81;
            AssertFails("C12", farther);
            AssertFails("C12", higher);
        }

        [Test]
        public void AChamberOutOfItsPlaceFailsC15([Values("low", "high", "left", "right", "flat")] string how)
        {
            Chamber chamber = plan.Chambers.First(one => !one.IsSmallRoom && one.IsUpper);
            Area old = chamber.Inside;
            int slot = 8 + 48 * chamber.Slot;
            Area moved = how switch
            {
                "low" => new Area(old.X, 45, old.Width, 8),
                "high" => new Area(old.X, 58, old.Width, 8),
                "left" => new Area(slot + 2, old.Y, 20, old.Height),
                "right" => new Area(slot + 26, old.Y, 20, old.Height),
                _ => new Area(old.X, old.Y, old.Width, 7)
            };
            plan.Chambers[plan.Chambers.IndexOf(chamber)] = new Chamber(moved, chamber.Slot, true, false);
            AssertFails("C15");
        }

        [Test]
        public void AStoneOnTheFloorOfAChamberFailsC16()
        {
            Chamber chamber = plan.Chambers.First(one => !one.IsSmallRoom);
            int x = Enumerable.Range(chamber.Inside.X, chamber.Inside.Width).First(column => !chamber.Ledges.Exists(ledge => ledge.HasColumn(column)));
            Put(x, chamber.Floor, BlockKind.Stone);
            AssertFails("C16");
        }

        [Test]
        public void GlowbudsOutOfReachFailC18()
        {
            for (int i = 0; i < plan.Finds.Count; i++)
                if (plan.Finds[i].Kind == FindKind.Glowbud)
                    plan.Finds[i] = new Find(FindKind.Glowbud, new Spot(plan.Finds[i].Spot.X, 115));
            AssertFails("C18");
        }

        [Test]
        public void RoomForMobsMustBeOfTheRightKindOrC20Fails([Range(0, 4)] int what)
        {
            WorldRecipe asksMore = WorldRecipe.First;
            if (what == 0)
                asksMore.MobStretchFromStart = 190;
            else if (what == 1)
                asksMore.MobStretchWidth = new Amount(100, 100);
            else if (what == 2)
                asksMore.SiltWidth = new Amount(100, 100);
            else if (what == 3)
                asksMore.PipeChambers = new Amount(100, 100);
            else
                foreach (Area bed in plan.SiltBeds)
                    Put(bed.X, bed.Y, BlockKind.Stone);
            AssertFails("C20", asksMore);
        }

        [Test]
        public void ACornerCutInAHandmadePlaceFailsC21()
        {
            Spot corner = (from x in Enumerable.Range(0, 400) from y in Enumerable.Range(0, 100) select new Spot(x, y))
                .First(spot => world[spot].Shape == BlockShape.CeilingRisesLeft);
            plan.Reserved.Add(new Area(corner.X, corner.Y, 1, 1));
            AssertFails("C21");
        }

        [Test]
        public void ADoorOfTheBelfryThatIsShutFailsC04AndC12([Values] bool right)
        {
            for (int y = 81; y <= 83; y++)
                Put(right ? plan.Belfry.Right : plan.Belfry.X, y, BlockKind.Frame);

            AssertFails("C04");
            AssertFails("C12");
        }

        [Test]
        public void ATooSteepHillFailsC10()
        {
            plan.Surface[3] = plan.Surface[2] + 3;
            AssertFails("C10");
        }

        [Test]
        public void SomethingOverTheStartFailsC11()
        {
            Put(190, 95, BlockKind.Timber);
            AssertFails("C11");
        }

        [Test]
        public void AHookOfTheBelfryThatIsMissingFailsC12()
        {
            Remove(FindKind.Hook, find => plan.Belfry.Contains(find.Spot) && find.Spot.Y == 86);
            AssertFails("C12");
        }

        [TestCase(BlockKind.HardStone)]
        [TestCase(BlockKind.ColdIronOre)]
        public void HardGroundHighUpFailsC13(BlockKind kind)
        {
            Put(20, 15, kind);
            AssertFails("C13");
        }

        [Test]
        public void TooLittleOreFailsC14([Values(BlockKind.BrassOre, BlockKind.ColdIronOre)] BlockKind ore)
        {
            for (int x = 0; x < 400; x++)
                for (int y = 0; y < 100; y++)
                    if (world[new Spot(x, y)].Kind == ore)
                        Put(x, y, BlockKind.Stone);
            AssertFails("C14");
        }

        [Test]
        public void AChamberTooFewOrOfAWrongSizeFailsC15()
        {
            Chamber chamber = plan.Chambers.First(one => !one.IsSmallRoom);
            plan.Chambers.Remove(chamber);
            AssertFails("C15");

            plan.Chambers.Add(new Chamber(new Area(chamber.Inside.X, chamber.Inside.Y, 19, chamber.Inside.Height), chamber.Slot, chamber.IsUpper, false));
            AssertFails("C15");
        }

        [Test]
        public void ALedgeUnderStoneFailsC16()
        {
            Area ledge = plan.Chambers.First(one => !one.IsSmallRoom).Ledges[0];
            Put(ledge.X, ledge.Y + 2, BlockKind.Stone);
            AssertFails("C16");
        }

        [Test]
        public void SiltInTheRoofOfAChamberFailsC17()
        {
            Area inside = plan.Chambers.First(one => !one.IsSmallRoom).Inside;
            int x = Enumerable.Range(inside.X, inside.Width).First(column => world[new Spot(column, inside.Top + 2)].Kind == BlockKind.Stone);
            Put(x, inside.Top + 2, BlockKind.Silt);
            AssertFails("C17");
        }

        [Test]
        public void TooFewThingsNearTheStartFailC18([Values(FindKind.Tree, FindKind.ScrapHeap, FindKind.Glowbud)] FindKind kind)
        {
            Remove(kind, find => Math.Abs(find.Spot.X - 200) <= 40);
            AssertFails("C18");
        }

        [Test]
        public void AnEntranceThatIsShutFailsC19()
        {
            Put(plan.Entrances[0].X, 80, BlockKind.Stone);
            AssertFails("C19");
        }

        [Test]
        public void TooLittleRoomForMobsFailsC20([Range(0, 3)] int what)
        {
            if (what == 0)
                plan.MobStretches.RemoveAt(0);
            else if (what == 1)
                plan.SiltBeds.RemoveRange(0, plan.SiltBeds.Count - 3);
            else if (what == 2)
                plan.Surface[plan.MobStretches[0].X + 3]++;
            else
                Remove(FindKind.PipeMouth, find => find.Spot != First(FindKind.PipeMouth));
            AssertFails("C20");
        }

        [Test]
        public void ACornerCutWhereNoneBelongsFailsC21()
        {
            world[new Spot(20, 40)] = new Block(BlockKind.Stone, BlockShape.CeilingRisesLeft, WallKind.Stone);
            AssertFails("C21");
        }

        [Test]
        public void ACornerLeftUncutFailsC21()
        {
            Spot corner = (from x in Enumerable.Range(0, 400) from y in Enumerable.Range(0, 100) select new Spot(x, y))
                .First(spot => world[spot].Shape == BlockShape.CeilingRisesLeft);
            world[corner] = world[corner].Shaped(BlockShape.Full);
            AssertFails("C21");
        }
    }
}
