using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The numbers here are those of docs/sandbox/first-world-maker.md, written down again, not read from the recipe.</summary>
    public sealed partial class WorldMakerTests
    {
        private const int Width = 400, Height = 120, Start = 200;
        private static readonly int[] Columns = Enumerable.Range(0, Width).ToArray();

        // A few Worlds are made once and looked at by every test.
        private static readonly Dictionary<int, MadeWorld> Made = new Dictionary<int, MadeWorld>();

        private World world;
        private WorldPlan plan;

        private void Look(int seed)
        {
            if (!Made.TryGetValue(seed, out MadeWorld made))
                Made[seed] = made = WorldMaker.Make((ulong)seed, WorldRecipe.First);
            Assert.IsNotNull(made.World, string.Join(", ", made.Failures));
            world = made.World;
            plan = made.Plan;
        }

        private BlockKind At(int x, int y) => world[new Spot(x, y)].Kind;

        private static IEnumerable<Spot> SpotsOf(Area area) =>
            from x in Enumerable.Range(area.X, area.Width) from y in Enumerable.Range(area.Y, area.Height) select new Spot(x, y);

        private IEnumerable<Spot> SpotsWith(params BlockKind[] kinds) =>
            SpotsOf(new Area(0, 0, Width, Height)).Where(spot => kinds.Contains(world[spot].Kind));

        private void AssertFlat(int from, int to, int row) =>
            Assert.IsTrue(Enumerable.Range(from, to - from + 1).All(x => plan.Surface[x] == row), $"{from} to {to} is not flat at {row}");

        [Test]
        public void TheGroundIsHillyButNeverSteep([Range(1, 8)] int seed)
        {
            Look(seed);

            Assert.AreEqual((Width, Height), (world.Width, world.Height));
            Assert.That(plan.Surface.Min(), Is.GreaterThanOrEqualTo(76));
            Assert.That(plan.Surface.Max(), Is.LessThanOrEqualTo(86));
            Assert.That(Columns.Skip(1).Max(x => Math.Abs(plan.Surface[x] - plan.Surface[x - 1])), Is.LessThanOrEqualTo(2));
            Assert.Greater(plan.Surface.Distinct().Count(), 4, "different heights");
        }

        [Test]
        public void TheStartIsFlatAndTheLampStandsAwayFromTheBelfry([Range(1, 8)] int seed)
        {
            Look(seed);

            AssertFlat(180, 219, 80);
            Assert.AreEqual(new Spot(200, 81), plan.Start);
            Assert.That(new[] { Start - plan.Belfry.Right, plan.Belfry.X - Start }.Max(), Is.InRange(60, 110), "the nearer wall");
            Assert.AreEqual((79, 32, 17), (plan.Belfry.Y, plan.Belfry.Width, plan.Belfry.Height));
            AssertFlat(plan.Belfry.X - 4, plan.Belfry.Right + 4, 80);
        }

        [Test]
        public void TheBelfryIsSometimesLeftAndSometimesRight()
        {
            int left = 0;
            for (int seed = 1; seed <= 8; seed++)
            {
                Look(seed);
                left += plan.Belfry.X < Start ? 1 : 0;
            }
            Assert.That(left, Is.InRange(1, 7));
        }

        [Test]
        public void HousesStandApartOnFlatGround([Range(1, 8)] int seed)
        {
            Look(seed);

            Assert.That(plan.Houses.Count, Is.InRange(5, 7));
            foreach (Area house in plan.Houses)
            {
                Assert.That(house.Width, Is.InRange(8, 12));
                Assert.AreEqual((80, 6), (house.Y, house.Height));
                AssertFlat(house.X - 2, house.Right + 2, 80);
                Assert.That(house.X, Is.GreaterThanOrEqualTo(6));
                Assert.That(house.Right, Is.LessThanOrEqualTo(393));
                Assert.IsFalse(Enumerable.Range(180, 40).Any(house.HasColumn), "over the start");
                foreach (Area other in plan.Houses.Where(other => other.X > house.X).Append(plan.Belfry))
                    Assert.That(other.X > house.X ? other.X - house.Right : house.X - other.Right, Is.GreaterThan(4));
            }
        }

        [Test]
        public void ThreeEntrancesLieWhereTheSheetPutsThem([Range(1, 8)] int seed)
        {
            Look(seed);

            Assert.AreEqual(3, plan.Entrances.Count);
            Assert.IsTrue(plan.Entrances.All(entrance => entrance.Width == 4));
            foreach (Area entrance in plan.Entrances)
            {
                AssertFlat(entrance.X, entrance.Right, 80);
                foreach (Area place in plan.Houses.Append(plan.Belfry))
                    Assert.That(place.X > entrance.X ? place.X - entrance.Right : entrance.X - place.Right, Is.GreaterThan(4));
            }
            bool belfryIsLeft = plan.Belfry.X < Start;
            Area near = plan.Entrances[0];
            Assert.That(belfryIsLeft ? near.X - Start : Start - near.Right, Is.GreaterThanOrEqualTo(15));
            Assert.That(belfryIsLeft ? near.Right - Start : Start - near.X, Is.LessThanOrEqualTo(40));
            Assert.That(plan.Entrances[1].X, Is.InRange(56, 100));
            Assert.That(plan.Entrances[2].X, Is.InRange(296, 340));
        }

        [Test]
        public void MobsHaveFourFlatStretches([Range(1, 8)] int seed)
        {
            Look(seed);

            Assert.AreEqual(4, plan.MobStretches.Count);
            foreach (Area stretch in plan.MobStretches)
            {
                Assert.That(stretch.Width, Is.InRange(12, 20));
                AssertFlat(stretch.X, stretch.Right, stretch.Y);
                Assert.IsTrue(stretch.Right < 160 || stretch.X > 240);
                Assert.IsFalse(plan.Houses.Append(plan.Belfry).Any(place => place.ColumnsFrom(stretch) < 0));
            }
        }

        [Test]
        public void TheEdgeAndTheLayersAreWhereTheyBelong([Range(1, 8)] int seed)
        {
            Look(seed);

            foreach (Spot spot in SpotsOf(new Area(0, 0, Width, Height)))
                if (spot.X < 2 || spot.X > 397 || spot.Y < 2)
                    Assert.AreEqual(BlockKind.Frame, world[spot].Kind);
                else if (spot.Y < 10)
                    Assert.That(world[spot].Kind, Is.EqualTo(BlockKind.HardStone).Or.EqualTo(BlockKind.ColdIronOre));
                else if (spot.Y > 14)
                    Assert.That(world[spot].Kind, Is.Not.EqualTo(BlockKind.HardStone).And.Not.EqualTo(BlockKind.ColdIronOre));

            int[] band = Columns.Skip(2).Take(396)
                .Select(x => Enumerable.Range(2, 20).TakeWhile(y => At(x, y) == BlockKind.HardStone || At(x, y) == BlockKind.ColdIronOre).Last()).ToArray();
            Assert.That(band.Zip(band.Skip(1), (a, b) => Math.Abs(a - b)).Max(), Is.LessThanOrEqualTo(1), "steps of the hard band");
            Assert.Greater(band.Distinct().Count(), 2);

            Assert.That(plan.LayerBorder.Min(), Is.GreaterThanOrEqualTo(67));
            Assert.That(plan.LayerBorder.Max(), Is.LessThanOrEqualTo(73));
            Assert.That(Columns.Skip(1).Max(x => Math.Abs(plan.LayerBorder[x] - plan.LayerBorder[x - 1])), Is.EqualTo(1));
        }

        [Test]
        public void BehindTheGroundIsAWallAndBehindTheSkyIsNone([Range(1, 8)] int seed)
        {
            Look(seed);

            foreach (Spot spot in SpotsOf(new Area(0, 0, Width, Height)))
                if (!plan.Reserved.Any(place => place.Contains(spot)))
                    Assert.AreEqual(spot.Y <= plan.Surface[spot.X] ? WallKind.Stone : WallKind.None, world[spot].Wall, $"at {spot}");
        }
    }
}
