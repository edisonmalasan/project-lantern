using System;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class CellCastTests
    {
        private static readonly Spot Middle = new Spot(5, 5);

        // A World of 10 by 10, empty but for one Block in its middle.
        private static World With(BlockShape shape)
        {
            var world = new World(10, 10);
            world[Middle] = new Block(BlockKind.Stone, shape);
            return world;
        }

        private static CellHit? Cast(World world, float fromX, float fromY, float toX, float toY, float radius = 0,
            bool platformsStop = false) => CellCast.First(world, fromX, fromY, toX, toY, radius, platformsStop);

        // It meets this cell, on this side, with its middle there.
        private static void Meets(CellHit? hit, Spot spot, CellSide side, float x, float y)
        {
            Assert.IsNotNull(hit, "Nothing was met.");
            Assert.AreEqual(spot, hit.Value.Spot);
            Assert.AreEqual(side, hit.Value.Side);
            Assert.AreEqual(x, hit.Value.X, 0.002f);
            Assert.AreEqual(y, hit.Value.Y, 0.002f);
        }

        [Test]
        public void TheNumbersOfTheSidesNeverChange()
        {
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4 },
                new[] { (int)CellSide.Left, (int)CellSide.Right, (int)CellSide.Bottom, (int)CellSide.Top, (int)CellSide.Slope });
        }

        [Test]
        public void ThroughAirTheWayIsFree()
        {
            var world = new World(10, 10);

            Assert.IsNull(Cast(world, 1, 1, 8, 8));
            Assert.IsNull(Cast(world, 1, 1, 8, 3, radius: 0.5f));
            Assert.IsNull(Cast(world, 4, 4, 4, 4));
        }

        [TestCase(2f, 5.5f, 8f, 5.5f, CellSide.Left, 5f, 5.5f)]
        [TestCase(8f, 5.5f, 2f, 5.5f, CellSide.Right, 6f, 5.5f)]
        [TestCase(5.5f, 2f, 5.5f, 8f, CellSide.Bottom, 5.5f, 5f)]
        [TestCase(5.5f, 8f, 5.5f, 2f, CellSide.Top, 5.5f, 6f)]
        public void ABlockIsMetOnTheSideItIsComingAt(float fromX, float fromY, float toX, float toY, CellSide side,
            float x, float y)
        {
            Meets(Cast(With(BlockShape.Full), fromX, fromY, toX, toY), Middle, side, x, y);
        }

        [Test]
        public void HowFarAlongTheWayIsCounted()
        {
            Assert.AreEqual(0.5f, Cast(With(BlockShape.Full), 2, 5.5f, 8, 5.5f).Value.Along, 0.001f);
            Assert.AreEqual(0.75f, Cast(With(BlockShape.Full), 2, 5.5f, 6, 5.5f).Value.Along, 0.001f);
        }

        [Test]
        public void ACircleMeetsWithItsEdge()
        {
            World world = With(BlockShape.Full);

            Meets(Cast(world, 2, 5.5f, 8, 5.5f, radius: 0.1f), Middle, CellSide.Left, 4.9f, 5.5f);
            // Past the top of the Block, 0.2 above it.
            Assert.IsNull(Cast(world, 2, 6.2f, 8, 6.2f, radius: 0.1f));
            Assert.IsNotNull(Cast(world, 2, 6.2f, 8, 6.2f, radius: 0.3f));
            // Already near enough before it moves, though it moves away.
            Assert.AreEqual(0, Cast(world, 4.9f, 5.5f, 2, 5.5f, radius: 0.3f).Value.Along);
            // Just below the lower left corner, or just left of it: the side named is the one that faces the way.
            Meets(Cast(world, 3, 4.8f, 8, 4.8f, radius: 0.3f), Middle, CellSide.Left, 4.776f, 4.8f);
            Meets(Cast(world, 4.8f, 3, 4.8f, 8, radius: 0.3f), Middle, CellSide.Bottom, 4.8f, 4.776f);
            // Past a corner, 0.28 from it: near enough with 0.5, not with 0.1.
            Assert.IsNotNull(Cast(world, 4.6f, 6, 5.2f, 6.6f, radius: 0.5f));
            Assert.IsNull(Cast(world, 4.6f, 6, 5.2f, 6.6f, radius: 0.1f));
        }

        // Solid below or above the slanted line: coming down or up a quarter of the way across, it is met there.
        [TestCase(BlockShape.RisesRight, 9f, 5.25f)]
        [TestCase(BlockShape.RisesLeft, 9f, 5.75f)]
        [TestCase(BlockShape.CeilingRisesRight, 2f, 5.25f)]
        [TestCase(BlockShape.CeilingRisesLeft, 2f, 5.75f)]
        public void ASlopeIsMetAtItsSlantedFace(BlockShape shape, float fromY, float y)
        {
            Meets(Cast(With(shape), 5.25f, fromY, 5.25f, 10 - fromY), Middle, CellSide.Slope, 5.25f, y);
        }

        // Into the empty half of its Spot, and no further.
        [TestCase(BlockShape.RisesRight, 2f, 5.75f, 5.5f)]
        [TestCase(BlockShape.RisesLeft, 8f, 5.75f, 5.5f)]
        [TestCase(BlockShape.CeilingRisesRight, 8f, 5.25f, 5.5f)]
        [TestCase(BlockShape.CeilingRisesLeft, 2f, 5.25f, 5.5f)]
        [TestCase(BlockShape.Half, 2f, 5.75f, 8f)]
        public void TheEmptyPartOfAShapeLetsThrough(BlockShape shape, float fromX, float y, float toX)
        {
            Assert.IsNull(Cast(With(shape), fromX, y, toX, y));
        }

        [Test]
        public void TheSidesOfTheShapesAreWhereTheirSolidPartIs()
        {
            Meets(Cast(With(BlockShape.RisesRight), 8, 5.5f, 2, 5.5f), Middle, CellSide.Right, 6, 5.5f);
            Meets(Cast(With(BlockShape.RisesLeft), 2, 5.5f, 8, 5.5f), Middle, CellSide.Left, 5, 5.5f);
            Meets(Cast(With(BlockShape.CeilingRisesRight), 2, 5.5f, 8, 5.5f), Middle, CellSide.Left, 5, 5.5f);
            Meets(Cast(With(BlockShape.CeilingRisesLeft), 8, 5.5f, 2, 5.5f), Middle, CellSide.Right, 6, 5.5f);
            Meets(Cast(With(BlockShape.RisesRight), 5.5f, 2, 5.5f, 8), Middle, CellSide.Bottom, 5.5f, 5);
            Meets(Cast(With(BlockShape.CeilingRisesLeft), 5.5f, 8, 5.5f, 2), Middle, CellSide.Top, 5.5f, 6);
            Meets(Cast(With(BlockShape.Half), 2, 5.25f, 8, 5.25f), Middle, CellSide.Left, 5, 5.25f);
            Meets(Cast(With(BlockShape.Half), 5.5f, 8, 5.5f, 2), Middle, CellSide.Top, 5.5f, 5.5f);
        }

        // A Platform is a thin board at the top of its Spot.
        [Test]
        public void APlatformStopsOnlyWhereItIsAskedTo()
        {
            World world = With(BlockShape.Platform);

            Assert.IsNull(Cast(world, 5.5f, 2, 5.5f, 8));
            Assert.IsNull(Cast(world, 5.5f, 8, 5.5f, 2));
            Meets(Cast(world, 5.5f, 2, 5.5f, 8, platformsStop: true), Middle, CellSide.Bottom, 5.5f, 6);
            Meets(Cast(world, 5.5f, 8, 5.5f, 2, platformsStop: true), Middle, CellSide.Top, 5.5f, 6);
            // Under the board, across its Spot.
            Assert.IsNull(Cast(world, 2, 5.5f, 8, 5.5f, platformsStop: true));
        }

        [Test]
        public void ABlockSwitchedOffLetsThrough()
        {
            World world = With(BlockShape.Full);
            world[Middle] = world[Middle].Switched(true);

            Assert.IsNull(Cast(world, 2, 5.5f, 8, 5.5f));
        }

        [Test]
        public void OutsideTheWorldIsSolid()
        {
            var world = new World(10, 10);

            Meets(Cast(world, 5, 5.5f, 20, 5.5f), new Spot(10, 5), CellSide.Left, 10, 5.5f);
            Meets(Cast(world, 5, 5.5f, -20, 5.5f), new Spot(-1, 5), CellSide.Right, 0, 5.5f);
            Meets(Cast(world, 5.5f, 5, 5.5f, 20), new Spot(5, 10), CellSide.Bottom, 5.5f, 10);
            Meets(Cast(world, 5.5f, 5, 5.5f, -20), new Spot(5, -1), CellSide.Top, 5.5f, 0);
            // Who starts out there is in it already.
            Assert.AreEqual(0, Cast(world, -2, 5, 5, 5).Value.Along);
            Assert.AreEqual(0, Cast(world, 5, 20, 5, 5).Value.Along);
        }

        [Test]
        public void WhatIsNoNumberNeverMakesAFreeWay()
        {
            var world = new World(10, 10);

            Assert.AreEqual(0, Cast(world, float.NaN, 5, 5, 5).Value.Along);
            Assert.AreEqual(0, Cast(world, 5, 5, float.NaN, 5).Value.Along);
            Assert.AreEqual(0, Cast(world, 5, 5, 5, float.PositiveInfinity).Value.Along);
        }

        [Test]
        public void WhoStartsInABlockMeetsItAtOnce()
        {
            CellHit hit = Cast(With(BlockShape.Full), 5.5f, 5.5f, 8, 5.5f).Value;

            Assert.AreEqual(Middle, hit.Spot);
            Assert.AreEqual(0, hit.Along);
            Assert.AreEqual((5.5f, 5.5f), (hit.X, hit.Y));
        }

        [Test]
        public void TheNearerOfTwoIsMet()
        {
            World world = With(BlockShape.Full);
            world[new Spot(7, 5)] = new Block(BlockKind.Stone);

            Assert.AreEqual(Middle, Cast(world, 1, 5.5f, 9, 5.5f).Value.Spot);
            Assert.AreEqual(new Spot(7, 5), Cast(world, 9, 5.5f, 1, 5.5f).Value.Spot);
        }

        [Test]
        public void ALongWayJumpsOverNothing()
        {
            var world = new World(2000, 10);
            world[new Spot(1500, 5)] = new Block(BlockKind.Stone);

            Assert.AreEqual(new Spot(1500, 5), Cast(world, 1, 5.5f, 1999, 5.5f).Value.Spot);
            Assert.AreEqual(new Spot(1500, 5), Cast(world, 1999, 5.5f, 1, 5.5f).Value.Spot);
            Assert.AreEqual(new Spot(1500, 5), Cast(world, 1, 1, 1999, 7).Value.Spot);
        }

        // Along the line where two Blocks touch, and through the corner where two touch.
        [Test]
        public void NothingSlipsBetweenTwoBlocksThatTouch()
        {
            var side = new World(10, 10);
            side[new Spot(4, 5)] = new Block(BlockKind.Stone);
            side[new Spot(5, 5)] = new Block(BlockKind.Stone);
            var corner = new World(10, 10);
            corner[new Spot(4, 5)] = new Block(BlockKind.Stone);
            corner[new Spot(5, 4)] = new Block(BlockKind.Stone);

            Assert.IsNotNull(Cast(side, 5, 2, 5, 8));
            Assert.IsNotNull(Cast(corner, 4, 4, 6, 6));
            Assert.IsNotNull(Cast(corner, 6, 6, 4, 4));
            // Through the same corner at slants that no number says exactly.
            Assert.IsNotNull(Cast(corner, 4.3f, 3.9f, 5.7f, 6.1f));
            Assert.IsNotNull(Cast(corner, 4.9f, 4.7f, 5.1f, 5.3f));
            Assert.IsNotNull(Cast(corner, 6.3f, 5.9f, 3.7f, 4.1f));
        }

        // The circle only just touches the Block at (5, 5): from the left or right, from below or above, either way.
        [TestCase(4.5f, 2, 4.5f, 8)]
        [TestCase(6.5f, 2, 6.5f, 8)]
        [TestCase(6.5f, 8, 6.5f, 2)]
        [TestCase(2, 4.5f, 8, 4.5f)]
        [TestCase(2, 6.5f, 8, 6.5f)]
        [TestCase(8, 6.5f, 2, 6.5f)]
        // And a way that ends as it touches.
        [TestCase(2, 5.5f, 4.5f, 5.5f)]
        [TestCase(8, 5.5f, 6.5f, 5.5f)]
        [TestCase(5.5f, 2, 5.5f, 4.5f)]
        [TestCase(5.5f, 8, 5.5f, 6.5f)]
        public void AGrazeCountsOnEverySide(float fromX, float fromY, float toX, float toY)
        {
            Assert.IsNotNull(Cast(With(BlockShape.Full), fromX, fromY, toX, toY, radius: 0.5f));
            Assert.IsNull(Cast(With(BlockShape.Full), fromX, fromY, toX, toY, radius: 0.49f));
        }

        [TestCase(-1)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void ACircleHasARealRadius(float radius)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Cast(With(BlockShape.Full), 1, 1, 2, 2, radius: radius));
        }

        // Against a slow count: the circle is set down every few thousandths of a Block along its way.
        [Test]
        public void ItMeetsWhatASlowCountMeets()
        {
            const float Step = 0.004f;
            var random = new Random(40);
            float[] radii = { 0, 0.1f, 0.45f };
            int met = 0, free = 0;
            for (int round = 0; round < 400; round++)
            {
                World world = Rough(random);
                float fromX = Place(random), fromY = Place(random), toX = Place(random), toY = Place(random);
                float radius = radii[random.Next(radii.Length)];
                bool platforms = random.Next(2) == 0;
                double length = Math.Sqrt((toX - fromX) * (double)(toX - fromX) + (toY - fromY) * (double)(toY - fromY));
                int steps = Math.Max(1, (int)Math.Ceiling(length / Step));
                double within = Math.Max(radius, 0.001);
                string what = $"round {round}: from {fromX}, {fromY} to {toX}, {toY}, radius {radius}, platforms {platforms}";

                double? slow = null;
                for (int i = 0; i <= steps && slow == null; i++)
                {
                    double x = fromX + (toX - fromX) * (double)i / steps, y = fromY + (toY - fromY) * (double)i / steps;
                    for (int cx = (int)Math.Floor(x) - 1; cx <= (int)Math.Floor(x) + 1; cx++)
                        for (int cy = (int)Math.Floor(y) - 2; cy <= (int)Math.Floor(y) + 1; cy++)
                            if (Distance(world, cx, cy, x, y, platforms) <= within)
                                slow = (double)i / steps;
                }

                CellHit? hit = CellCast.First(world, fromX, fromY, toX, toY, radius, platforms);

                if (slow is double first)
                {
                    Assert.IsNotNull(hit, $"{what}: the slow count meets something at {first}");
                    Assert.LessOrEqual(hit.Value.Along, first + 1e-5, what);
                }
                if (hit is CellHit found)
                {
                    met++;
                    // Where it says it was, it really is at that cell.
                    Assert.LessOrEqual(Distance(world, found.Spot.X, found.Spot.Y, found.X, found.Y, platforms), within + 1e-4, what);
                    Assert.AreEqual(fromX + (toX - fromX) * found.Along, found.X, 1e-4, what);
                    Assert.AreEqual(fromY + (toY - fromY) * found.Along, found.Y, 1e-4, what);
                }
                else
                    free++;
            }
            Assert.Greater(met, 100);
            Assert.Greater(free, 40);
        }

        private static float Place(Random random) => 0.5f + (float)random.NextDouble() * 11;

        private static World Rough(Random random)
        {
            var world = new World(12, 12);
            for (int x = 0; x < 12; x++)
                for (int y = 0; y < 12; y++)
                    if (random.Next(100) < 12)
                        world[new Spot(x, y)] = new Block(BlockKind.Stone, (BlockShape)random.Next(7));
            return world;
        }

        // How far a point is from what is solid in one Spot, said over again for each shape.
        private static double Distance(World world, int cx, int cy, double x, double y, bool platforms)
        {
            Block block = world[new Spot(cx, cy)];
            if (block.Kind == BlockKind.None || block.IsOff)
                return double.MaxValue;
            double u = x - cx, v = y - cy;
            switch (block.Shape)
            {
                case BlockShape.Full:
                    return Box(u, v, 1);
                case BlockShape.Half:
                    return Box(u, v, 0.5);
                case BlockShape.Platform:
                    return platforms ? Line(u, v, 0, 1, 1, 1) : double.MaxValue;
                case BlockShape.RisesRight:
                    return Triangle(u, v, v <= u, 0, 0, 1, 0, 1, 1);
                case BlockShape.RisesLeft:
                    return Triangle(u, v, v <= 1 - u, 0, 0, 1, 0, 0, 1);
                case BlockShape.CeilingRisesRight:
                    return Triangle(u, v, v >= u, 0, 0, 1, 1, 0, 1);
                default:
                    return Triangle(u, v, v >= 1 - u, 0, 1, 1, 0, 1, 1);
            }
        }

        private static double Box(double u, double v, double high)
        {
            double x = u - Math.Max(0, Math.Min(1, u)), y = v - Math.Max(0, Math.Min(high, v));
            return Math.Sqrt(x * x + y * y);
        }

        private static double Triangle(double u, double v, bool onItsSide, double ax, double ay, double bx, double by,
            double cx, double cy) =>
            onItsSide && u >= 0 && u <= 1 && v >= 0 && v <= 1
                ? 0
                : Math.Min(Line(u, v, ax, ay, bx, by), Math.Min(Line(u, v, bx, by, cx, cy), Line(u, v, cx, cy, ax, ay)));

        private static double Line(double u, double v, double ax, double ay, double bx, double by)
        {
            double ex = bx - ax, ey = by - ay;
            double s = Math.Max(0, Math.Min(1, ((u - ax) * ex + (v - ay) * ey) / (ex * ex + ey * ey)));
            double x = u - ax - s * ex, y = v - ay - s * ey;
            return Math.Sqrt(x * x + y * y);
        }
    }
}
