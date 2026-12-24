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
        [TestCase(1ul, 5140053267557704817ul)]
        [TestCase(2ul, 17717676048627821736ul)]
        [TestCase(18446744073709551615ul, 10141101080266737929ul)]
        public void TheSameSeedGivesTheSameWorldForEver(ulong seed, ulong expected)
        {
            Assert.AreEqual(expected, WorldMaker.Make(seed, WorldRecipe.First).CheckNumber());
        }

        [Test]
        public void TheCheckNumberSeesOneBlockAndOneFind()
        {
            MadeWorld one = WorldMaker.Make(7, WorldRecipe.First), other = WorldMaker.Make(7, WorldRecipe.First);
            Assert.AreEqual(one.CheckNumber(), other.CheckNumber());

            other.World[new Spot(50, 50)] = other.World[new Spot(50, 50)].Switched(true).Placed(BlockKind.Timber);
            ulong changed = other.CheckNumber();
            Assert.AreNotEqual(one.CheckNumber(), changed);

            other.Plan.Finds.RemoveAt(3);
            Assert.AreNotEqual(changed, other.CheckNumber());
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
        public void HandmadePlacesKeepTheirCornersEvenWhereFloorsAreCut()
        {
            WorldRecipe cut = WorldRecipe.First;
            cut.FloorSlopes = true;

            foreach (int seed in Enumerable.Range(1, 10))
            {
                MadeWorld made = WorldMaker.Make((ulong)seed, cut);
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

        [Test]
        public void ADoorOfTheBelfryThatIsShutFailsC04AndC12()
        {
            for (int y = 81; y <= 83; y++)
                Put(plan.Belfry.X, y, BlockKind.Frame);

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
