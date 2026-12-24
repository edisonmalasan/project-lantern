using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The view behind the World: docs/sandbox/look.md, "The view behind".</summary>
    public sealed class ViewBehindTests
    {
        private const double Near = 1e-9;
        private const int Street = 80, SkyFrom = 77;

        private static readonly ViewLayer[] Layers =
        {
            ViewLayer.Wave, ViewLayer.CityFar, ViewLayer.City, ViewLayer.Roofs, ViewLayer.CaveFar, ViewLayer.CaveNear
        };

        // The widest picture anybody gets (decision 66), and a 4 : 3 screen, which sees less to the sides.
        private static readonly double[] ViewWidths = { 25, 14 * 4 / 3.0 };

        private static ViewBehind First() => new ViewBehind(400, Street, SkyFrom);

        // How far it moves

        [TestCase("wave", 0.97)]
        [TestCase("city-far", 0.85)]
        [TestCase("city", 0.7)]
        [TestCase("roofs", 0.45)]
        [TestCase("cave-far", 0.85)]
        [TestCase("cave-near", 0.6)]
        public void ALayerGoesAlongWithTheCameraByItsShare(string name, double follows)
        {
            ViewLayer layer = Layers.Single(one => one.Name == name);

            var before = First().PlaceOf(layer, 200, 85);
            var after = First().PlaceOf(layer, 300, 105);

            Assert.AreEqual(100 * follows, after.X - before.X, Near);
            Assert.AreEqual(20 * follows, after.Y - before.Y, Near);
        }

        // The heights in the sheet are true for a camera 5 above the street, in the middle of the World.
        [Test]
        public void SeenFromTheStreetInTheMiddleTheCityStandsAtItsOwnHeight()
        {
            foreach (ViewLayer layer in new[] { ViewLayer.Wave, ViewLayer.CityFar, ViewLayer.City, ViewLayer.Roofs })
                Assert.AreEqual((200.0, 80.0), First().PlaceOf(layer, 200, 85), layer.Name);
        }

        [Test]
        public void TheCaveStandsAtItsOwnHeightHalfWayUpToTheStreet()
        {
            Assert.AreEqual((200.0, 40.0), First().PlaceOf(ViewLayer.CaveFar, 200, 40));
            Assert.AreEqual((200.0, 40.0), First().PlaceOf(ViewLayer.CaveNear, 200, 40));
        }

        // When it comes again

        [TestCase("wave", 2000)]
        [TestCase("city-far", 40 / 0.15)]
        [TestCase("city", 160)]
        [TestCase("roofs", 64 / 0.55)]
        [TestCase("cave-far", 32 / 0.15)]
        [TestCase("cave-near", 80)]
        public void TheSamePictureComesBackAfterThisWalkAndNotHalfWay(string name, double walk)
        {
            ViewLayer layer = Layers.Single(one => one.Name == name);
            double OnTheScreen(double cameraX) => First().CopiesFor(layer, cameraX, 85, 25, 14).X - cameraX;

            Assert.AreEqual(OnTheScreen(53.3), OnTheScreen(53.3 + walk), 1e-6);
            Assert.Greater(Math.Abs(OnTheScreen(53.3) - OnTheScreen(53.3 + walk / 2)), 1);
        }

        [Test]
        public void TheCopiesFillTheScreenWithoutAGapAndNoneIsTooMany()
        {
            ViewBehind view = First();
            foreach (ViewLayer layer in Layers)
                foreach (double width in ViewWidths)
                    foreach (double y in new[] { 7, 40, 85, 113 })
                        for (double x = 0; x <= 400; x += 0.37)
                        {
                            ViewCopies copies = view.CopiesFor(layer, x, y, width, 14);
                            string where = $"{layer} {width} wide at ({x}, {y}): {copies}";
                            Fills(copies.X, layer.Width, copies.Across, x - width / 2, x + width / 2, where);
                            StandsInStep(view.PlaceOf(layer, x, y).X, copies.X, layer.Width, where);
                            if (layer.Height == 0)
                                continue;
                            Fills(copies.Y, layer.Height, copies.Up, y - 7, y + 7, where);
                            StandsInStep(view.PlaceOf(layer, x, y).Y, copies.Y, layer.Height, where);
                        }
        }

        private static void Fills(double first, int size, int count, double from, double to, string where)
        {
            if (first > from + Near || first + size * count < to - Near)
                Assert.Fail("A gap. " + where);
            if (first + size <= from - Near || first + size * (count - 1) >= to + Near)
                Assert.Fail("One too many. " + where);
        }

        private static void StandsInStep(double place, double first, int size, string where)
        {
            double steps = (first - place) / size;
            if (Math.Abs(steps - Math.Round(steps)) > Near)
                Assert.Fail("Not a whole number of copies away. " + where);
        }

        [Test]
        public void TheCityDoesNotRepeatUpwardsHoweverHighTheCameraIs()
        {
            foreach (ViewLayer layer in new[] { ViewLayer.Wave, ViewLayer.CityFar, ViewLayer.City, ViewLayer.Roofs })
                foreach (double y in new[] { 7, 113 })
                {
                    ViewCopies copies = First().CopiesFor(layer, 200, y, 25, 14);

                    Assert.AreEqual(1, copies.Up, layer.Name);
                    Assert.AreEqual(First().PlaceOf(layer, 200, y).Y, copies.Y, layer.Name);
                }
        }

        // In the middle of the World a copy of the wave begins at 200: at 140 and 260 others begin and end.
        [TestCase(120, 140, 2)]
        [TestCase(120.01, 80, 4)]
        [TestCase(119.99, 140, 2)]
        public void ACopyThatOnlyTouchesTheEdgeOfTheScreenIsNotNeeded(double viewWidth, double first, int count)
        {
            ViewCopies copies = First().CopiesFor(ViewLayer.Wave, 200, 85, viewWidth, 14);

            Assert.AreEqual(first, copies.X, Near);
            Assert.AreEqual(count, copies.Across);
        }

        [TestCase(32, 24, 2)]
        [TestCase(32.01, 8, 4)]
        [TestCase(31.99, 24, 2)]
        public void TheSameHoldsAtTheUpperAndLowerEdge(double viewHeight, double first, int count)
        {
            ViewCopies copies = First().CopiesFor(ViewLayer.CaveFar, 200, 40, 25, viewHeight);

            Assert.AreEqual(first, copies.Y, Near);
            Assert.AreEqual(count, copies.Up);
        }

        [Test]
        public void ACameraThatJumpsGetsTheSameAsOneThatWalked()
        {
            ViewBehind walked = First(), jumped = First();
            foreach (ViewLayer layer in Layers)
            {
                for (double x = 12.5; x < 387; x += 0.5)
                    walked.CopiesFor(layer, x, 85, 25, 14);
                jumped.CopiesFor(layer, 12.5, 7, 25, 14);

                Assert.AreEqual(walked.CopiesFor(layer, 387.5, 85, 25, 14), jumped.CopiesFor(layer, 387.5, 85, 25, 14));
                Assert.Greater(jumped.CopiesFor(layer, 387.5, 85, 25, 14).Across, 0);
            }
        }

        [TestCase(0, 14)]
        [TestCase(25, 0)]
        [TestCase(-25, 14)]
        [TestCase(double.NaN, 14)]
        [TestCase(25, double.PositiveInfinity)]
        public void AScreenWithoutASizeIsAnError(double width, double height)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => First().CopiesFor(ViewLayer.City, 200, 85, width, height));
        }

        [Test]
        public void AWorldWithoutAWidthIsAnError()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ViewBehind(0, Street, SkyFrom));
        }

        // The clock

        [TestCase(400, 0, 6)]
        [TestCase(400, 100, 3)]
        [TestCase(400, 200, 0)]
        [TestCase(400, 300, -3)]
        [TestCase(400, 400, -6)]
        [TestCase(2000, 0, 6)]
        [TestCase(2000, 1000, 0)]
        [TestCase(2000, 1500, -3)]
        [TestCase(401, 0, 6)]
        [TestCase(401, 200.5, 0)]
        [TestCase(401, 401, -6)]
        // Outside the World, for a moment.
        [TestCase(400, -100, 6)]
        [TestCase(400, 500, -6)]
        public void TheClockStandsOnTheSideOfTheMiddleOfTheWorld(int worldWidth, double cameraX, double fromTheMiddleOfTheScreen)
        {
            var view = new ViewBehind(worldWidth, Street, SkyFrom);

            Assert.AreEqual(cameraX + fromTheMiddleOfTheScreen, view.ClockAt(cameraX, 85).X, Near);
        }

        [Test]
        public void SeenFromTheStreetTheClockIsSevenAndAHalfAboveItAndItFollowsUpAndDown()
        {
            Assert.AreEqual(87.5, First().ClockAt(200, 85).Y, Near);
            Assert.AreEqual(87.5 + 19, First().ClockAt(200, 105).Y, Near);
            Assert.AreEqual(57.5, new ViewBehind(400, 50, 47).ClockAt(200, 55).Y, Near);
        }

        // City or cave

        [TestCase(120, 1)]
        [TestCase(78, 1)]
        [TestCase(77, 1)]
        [TestCase(76, 5 / 6.0)]
        [TestCase(74, 0.5)]
        [TestCase(72, 1 / 6.0)]
        [TestCase(71, 0)]
        [TestCase(70, 0)]
        [TestCase(0, 0)]
        public void AHoleShowsTheCityFromTheDaylightRowUpAndTheCaveSixRowsBelowIt(int row, double city)
        {
            Assert.AreEqual(city, First().CityAt(row), Near);
        }

        [Test]
        public void TheFullCityIsSeenJustWhereDaylightComesIn()
        {
            var plan = new WorldPlan { Surface = new[] { 14, 12, 11, 12, 13, 13, 12, 14 } };
            var world = new World(8, 30);
            for (int x = 0; x < 8; x++)
                for (int y = 0; y <= plan.Surface[x]; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            // A shaft without a back wall, down to row 5.
            for (int y = 5; y <= 14; y++)
                world[new Spot(4, y)] = default;
            var light = new Light(world, plan.SkyFrom);
            // Just strong enough to be full where it is born, and less in the next Spot. The Bright's would stay full for five more.
            light.Update(new Spot(0, 0), 8, 30, new LightSource[0], 5);
            var view = new ViewBehind(8, 13, plan.SkyFrom);

            for (int y = 5; y < 30; y++)
                Assert.AreEqual(light[new Spot(4, y)] == Light.Full, view.CityAt(y) == 1, $"row {y}");
            Assert.AreEqual(1, view.CityAt(12));
            Assert.Less(view.CityAt(11), 1);
        }

        [Test]
        public void DaylightBeginsAboveTheLowestGroundOfTheWorld()
        {
            Assert.AreEqual(77, new WorldPlan { Surface = new[] { 80, 76, 86 } }.SkyFrom);
        }

        [Test]
        public void EveryChamberOfAMadeWorldLooksOutOnTheCave()
        {
            for (ulong seed = 1; seed <= 5; seed++)
            {
                WorldPlan plan = WorldMaker.Make(seed, WorldRecipe.First).Plan;
                var view = new ViewBehind(400, Street, plan.SkyFrom);

                Assert.IsNotEmpty(plan.Chambers);
                Assert.AreEqual(1, view.CityAt(plan.SkyFrom));
                Assert.Greater(plan.SkyFrom, WorldRecipe.First.SurfaceRows.Least);
                foreach (Chamber chamber in plan.Chambers)
                    Assert.AreEqual(0, view.CityAt(chamber.Inside.Y + chamber.Inside.Height - 1), $"seed {seed}, {chamber.Inside}");
            }
        }
    }
}
