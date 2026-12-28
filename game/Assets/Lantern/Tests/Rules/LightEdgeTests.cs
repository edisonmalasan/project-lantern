using System;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Light at the ends of what can be asked: huge rectangles, the edges of the World, lights far off.</summary>
    public sealed class LightEdgeTests
    {
        private static readonly LightSource[] Nothing = new LightSource[0];

        // From a corner above 0 the far end is more than an int holds.
        [TestCase(0, int.MaxValue)]
        [TestCase(-3, int.MaxValue)]
        [TestCase(5, int.MaxValue)]
        public void ARectangleFarLargerThanTheWorldShowsTheWorld(int from, int size)
        {
            var lamp = new[] { LightSource.Lamp(new Spot(10, 10)) };
            var rectangles = new[]
            {
                (Corner: new Spot(from, 0), Width: size, Height: 60),
                (Corner: new Spot(0, from), Width: 80, Height: size),
                (Corner: new Spot(from, from), Width: size, Height: size)
            };
            foreach (var named in rectangles)
            {
                var light = new Light(new World(80, 60));

                var worked = light.Update(named.Corner, named.Width, named.Height, lamp, 0);

                Assert.AreEqual(60, light[new Spot(10, 10)], named.ToString());
                // Nine Blocks from the lamp: 40.
                Assert.AreEqual(40, light[new Spot(19, 10)], named.ToString());
                Assert.AreEqual(named, worked);
            }
        }

        [Test]
        public void ARectangleThatEndsBeyondTheLastNumberCanBeAskedAllOver([Values] bool upwards)
        {
            var light = new Light(new World(80, 60));
            Spot At(int along) => upwards ? new Spot(0, along) : new Spot(along, 0);

            light.Update(At(int.MaxValue - 5), upwards ? 1 : 10, upwards ? 10 : 1, Nothing, Light.DaylightInTheBright);

            Assert.AreEqual(0, light[At(int.MaxValue - 5)]);
            Assert.AreEqual(0, light[At(int.MaxValue)]);
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = light[At(int.MaxValue - 6)]);
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = light[At(int.MinValue)]);
        }

        // int.MinValue + 5 + int.MaxValue is 4: the first Spot that is no longer in it.
        [Test]
        public void ARectangleFromNearTheLowestNumberEndsWhereItSays([Values] bool upwards)
        {
            var light = new Light(new World(80, 60));
            Spot At(int along) => upwards ? new Spot(0, along) : new Spot(along, 0);

            light.Update(At(int.MinValue + 5), upwards ? 1 : int.MaxValue, upwards ? int.MaxValue : 1,
                new[] { LightSource.Lamp(new Spot(0, 0)) }, 0);

            Assert.AreEqual(60, light[At(3)]);
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = light[At(4)]);
        }

        [Test]
        public void AfterAChangeAHugeRectangleGetsBackOnlyWhatIsInTheWorld()
        {
            var world = new World(80, 60);
            var light = new Light(world);
            var lamp = new[] { LightSource.Lamp(new Spot(40, 30)) };
            var corner = new Spot(-7, -7);
            light.Update(corner, int.MaxValue, int.MaxValue, lamp, 0);

            world[new Spot(41, 30)] = new Block(BlockKind.Stone);
            var worked = light.Update(corner, int.MaxValue, int.MaxValue, lamp, 0);

            Assert.IsTrue(worked.Corner.X >= 0 && worked.Corner.Y >= 0 && worked.Corner.X <= 41 && worked.Corner.Y <= 30, worked.ToString());
            Assert.IsTrue(worked.Corner.X + worked.Width > 41 && worked.Corner.X + worked.Width <= 80, worked.ToString());
            Assert.IsTrue(worked.Corner.Y + worked.Height > 30 && worked.Corner.Y + worked.Height <= 60, worked.ToString());
        }

        // 4800 Spots with five numbers each are under 100,000 bytes.
        [Test]
        public void AHugeRectangleTakesNoMoreMemoryThanTheWorldNeeds()
        {
            var light = new Light(new World(80, 60));

            long before = GC.GetAllocatedBytesForCurrentThread();
            light.Update(new Spot(-100, -100), int.MaxValue, int.MaxValue, Nothing, Light.DaylightInTheBright);

            Assert.Less(GC.GetAllocatedBytesForCurrentThread() - before, 190_000);
        }

        // At the edge less is worked on, and it differs from step to step. No step may throw the grid away for that.
        [Test]
        public void WalkingAlongTheEdgesOfTheWorldMakesNoGarbage()
        {
            var light = new Light(new World(200, 120));
            var lamp = new[] { LightSource.Lamp(new Spot(20, 20)), LightSource.Lamp(new Spot(180, 100)) };
            void Walk()
            {
                for (int step = -20; step <= 20; step++)
                {
                    light.Update(new Spot(step, 30), 57, 46, lamp, Light.DaylightInTheBright);
                    light.Update(new Spot(150 + step, 90), 57, 46, lamp, Light.DaylightInTheBright);
                }
            }
            light.Update(new Spot(70, 40), 57, 46, lamp, Light.DaylightInTheBright);
            Walk();

            // .NET itself allocates a little now and then. A grid thrown away shows in every walk.
            long least = long.MaxValue;
            for (int attempt = 0; attempt < 5; attempt++)
            {
                long before = GC.GetAllocatedBytesForCurrentThread();
                Walk();
                least = Math.Min(least, GC.GetAllocatedBytesForCurrentThread() - before);
            }
            Assert.Less(least, 2_000);
        }

        // One Light is used for rectangles of many sizes, big ones first, against a fresh one each time.
        [Test]
        public void ASmallerRectangleShowsNothingOfTheBiggerOneBefore()
        {
            var random = new Random(5);
            var world = new World(120, 80);
            for (int i = 0; i < 2500; i++)
                world[new Spot(random.Next(120), random.Next(80))] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            var sources = new[]
            {
                LightSource.Lamp(new Spot(10, 10)), LightSource.Lamp(new Spot(60, 40)), LightSource.Lamp(new Spot(115, 75)),
                LightSource.Lamp(new Spot(3, 70)), LightSource.Lampcap(new Spot(100, 5))
            };
            var light = new Light(world, skyFrom: 50);
            var rectangles = new (int X, int Y, int Width, int Height)[]
            {
                (0, 0, 120, 80), (-5, -5, 20, 20), (500, 0, 10, 10), (0, 0, 120, 80), (110, 70, 30, 30), (0, 500, 10, 10),
                (40, 20, 57, 46), (-30, 60, 40, 40), (60, 40, 1, 1), (-10, -10, 5, 5), (59, 39, 3, 3), (100, -4, 30, 12)
            };

            foreach (var named in rectangles)
            {
                var corner = new Spot(named.X, named.Y);
                for (int change = 0; change < 3; change++)
                {
                    light.Update(corner, named.Width, named.Height, sources, Light.DaylightInTheBright);
                    var fresh = new Light(world, skyFrom: 50);
                    fresh.Update(corner, named.Width, named.Height, sources, Light.DaylightInTheBright);

                    for (int y = named.Y; y < named.Y + named.Height; y++)
                        for (int x = named.X; x < named.X + named.Width; x++)
                            Assert.AreEqual(fresh[new Spot(x, y)], light[new Spot(x, y)], $"{named}, change {change}, at ({x}, {y})");

                    var near = new Spot(Math.Max(0, Math.Min(119, named.X + random.Next(named.Width))),
                        Math.Max(0, Math.Min(79, named.Y + random.Next(named.Height))));
                    world[near] = world[near].Kind == BlockKind.None ? world[near].Placed(BlockKind.Stone) : world[near].Dug();
                }
            }
        }

        // The named rectangle is wide, so that "worked out everything" and "worked out a part" can be told apart.
        private static (Spot, int, int) Wide(Light light, int fromX, params LightSource[] sources) =>
            light.Update(new Spot(fromX, 0), 200, 20, sources, 0);

        [Test]
        public void AStrongLightThatCannotReachIsNotLookedFurtherRoundFor()
        {
            var light = new Light(new World(400, 100));
            Wide(light, 0);

            // Too far to the right, and outside the World on the left.
            var far = new[] { LightSource.Round(new Spot(250, 10), 32), LightSource.Round(new Spot(-5, 10), 32) };
            var worked = Wide(light, 0, far);
            Assert.AreEqual((default(Spot), 0, 0), worked);

            // Nor after a step of the screen: a strong light that does reach still has everything worked out again.
            Wide(light, 1, far);
            var near = Wide(light, 1, far[0], far[1], LightSource.Round(new Spot(100, 10), 32));
            Assert.AreEqual((new Spot(1, 0), 200, 20), near);
        }

        // From each side of a rectangle of one Spot.
        [TestCase(-1, 0)]
        [TestCase(1, 0)]
        [TestCase(0, -1)]
        [TestCase(0, 1)]
        public void AStrongLightCountsFromJustWithinItsReachAndNoFurther(int across, int up)
        {
            var light = new Light(new World(400, 120));
            var named = new Spot(200, 50);
            LightSource[] Off(int away) => new[] { LightSource.Round(new Spot(200 + across * away, 50 + up * away), 32) };
            light.Update(named, 1, 1, Nothing, 0);

            // One Spot too far: it is not looked further round for, so nothing is worked out.
            Assert.AreEqual((default(Spot), 0, 0), light.Update(named, 1, 1, Off(33), 0));

            light.Update(named, 1, 1, Off(32), 0);
            Assert.AreEqual(10, light[named]);
        }

        [Test]
        public void OnceAStrongLightIsGoneTheNextFullWorkOutLooksOnlyAsFarAsNeeded()
        {
            var light = new Light(new World(400, 100));
            var strong = LightSource.Round(new Spot(100, 10), 32);
            Wide(light, 0, strong);
            Wide(light, 0);

            Wide(light, 1);
            var again = Wide(light, 1, strong);

            // Everything again, because by then it looked no further round than a lamp needs.
            Assert.AreEqual((new Spot(1, 0), 200, 20), again);
        }

        // A light that flickers must not have everything worked out again in every picture.
        [Test]
        public void BetweenFullWorkOutsItKeepsLookingAsFarAsItDid()
        {
            var light = new Light(new World(400, 100));
            var strong = LightSource.Round(new Spot(30, 10), 32);
            Wide(light, 0, strong);

            for (int flicker = 0; flicker < 3; flicker++)
            {
                var (_, without, _) = Wide(light, 0);
                var (_, with, _) = Wide(light, 0, strong);

                Assert.Less(without, 100);
                Assert.Less(with, 100);
            }
        }
    }
}
