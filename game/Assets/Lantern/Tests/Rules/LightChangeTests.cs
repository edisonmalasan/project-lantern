using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What Light does when something changes after it has been worked out once.</summary>
    public sealed class LightChangeTests
    {
        private static readonly Spot Middle = new Spot(40, 30);
        private static readonly LightSource[] Nothing = new LightSource[0];

        [Test]
        public void TheFirstUpdateWorksOutTheWholeRectangle()
        {
            var light = new Light(new World(80, 60));

            var worked = light.Update(new Spot(3, 4), 57, 46, Nothing, 0);

            Assert.AreEqual((new Spot(3, 4), 57, 46), worked);
        }

        [Test]
        public void WhenNothingChangedNothingIsWorkedOut()
        {
            World world = Stones(20);
            var light = new Light(world);
            var sources = new[] { LightSource.Lamp(Middle), LightSource.Spirit(new Spot(20, 30), 3, 9) };
            light.Update(new Spot(0, 0), 80, 60, sources, Light.DaylightInTheBright);

            // Not the same list, and in another order. A Block of another kind takes as much light as the one before.
            world[new Spot(40, 5)] = new Block(BlockKind.Timber);
            var worked = light.Update(new Spot(0, 0), 80, 60, sources.Reverse().ToList(), Light.DaylightInTheBright);

            Assert.AreEqual((0, 0), (worked.Width, worked.Height));
        }

        [Test]
        public void ADugBlockLetsLightInAtOnceAndOnlyTheSpotsRoundItAreWorkedOut()
        {
            World world = Stones(29);
            var light = new Light(world);
            var lamp = new[] { LightSource.Lamp(Middle) };
            light.Update(new Spot(0, 0), 80, 60, lamp, 0);
            Assert.AreEqual(20, light[new Spot(40, 27)]);
            Assert.AreEqual(0, light[new Spot(40, 26)]);

            world[new Spot(40, 29)] = default;
            var worked = light.Update(new Spot(0, 0), 80, 60, lamp, 0);

            Assert.AreEqual(60, light[new Spot(40, 27)]);
            Assert.AreEqual(10, light[new Spot(40, 26)]);
            AssertHolds(worked, new Spot(40, 26));
            Assert.LessOrEqual(worked.Width, 29);
            Assert.LessOrEqual(worked.Height, 29);
        }

        // A lampcap, a Block beside it, and a way up that starts only at a corner of the two. With the Block gone the
        // light squeezes past there, and goes further from the dug Spot than the light at that Spot itself could.
        [Test]
        public void LightThatNewlyGetsPastACornerIsWorkedOutToItsEnd()
        {
            World world = Stones(59);
            foreach (Spot air in new[] { new Spot(40, 30), new Spot(41, 31), new Spot(41, 32), new Spot(41, 33) })
                world[air] = default;
            var light = new Light(world);
            var lampcap = new[] { LightSource.Lampcap(Middle) };
            light.Update(new Spot(0, 0), 80, 60, lampcap, 0);
            Assert.AreEqual(0, light[new Spot(41, 33)]);

            world[new Spot(41, 30)] = default;
            light.Update(new Spot(0, 0), 80, 60, lampcap, 0);

            Assert.AreEqual(6, light[new Spot(41, 33)]);
        }

        [Test]
        public void ABackWallTakenAwayInTheDarkLetsTheSkyInAtOnce()
        {
            World world = Stones(59);
            world[Middle] = default(Block).Walled(WallKind.Stone);
            var light = new Light(world);
            light.Update(new Spot(0, 0), 80, 60, Nothing, Light.DaylightInTheBright);
            Assert.AreEqual(0, light[Middle]);

            world[Middle] = default;
            light.Update(new Spot(0, 0), 80, 60, Nothing, Light.DaylightInTheBright);

            Assert.AreEqual(60, light[Middle]);
        }

        // A change that lights or darkens only what is round the named rectangle is nothing to draw anew.
        [Test]
        public void AChangeThatStaysOutsideTheNamedRectangleGivesAnEmptyOne()
        {
            var light = new Light(new World(80, 60));
            light.Update(Middle, 1, 1, new[] { LightSource.Lampcap(new Spot(29, 30)) }, 0);

            var worked = light.Update(Middle, 1, 1, Nothing, 0);

            Assert.AreEqual((0, 0), (worked.Width, worked.Height));
        }

        [TestCase(1, 0, 40, 30)]
        [TestCase(0, 1, 40, 30)]
        [TestCase(0, 0, 41, 30)]
        [TestCase(0, 0, 40, 31)]
        public void ARectangleThatMovedOrGrewInOneWayIsWorkedOutAnew(int x, int y, int width, int height)
        {
            var light = new Light(new World(80, 60));
            var lamp = new[] { LightSource.Lamp(Middle) };
            light.Update(new Spot(0, 0), 40, 30, lamp, 0);

            var worked = light.Update(new Spot(x, y), width, height, lamp, 0);

            Assert.AreEqual((new Spot(x, y), width, height), worked);
        }

        [Test]
        public void APlacedBlockTakesItsShadowWithIt()
        {
            var world = new World(80, 60);
            var light = new Light(world);
            var lamp = new[] { LightSource.Lamp(new Spot(30, 30)) };
            light.Update(new Spot(0, 0), 80, 60, lamp, 0);
            Assert.AreEqual(30, light[new Spot(40, 30)]);

            for (int y = 0; y < 60; y++)
                world[new Spot(35, y)] = new Block(BlockKind.Stone);
            light.Update(new Spot(0, 0), 80, 60, lamp, 0);

            Assert.AreEqual(0, light[new Spot(40, 30)]);
        }

        [Test]
        public void WhereItIsDimOnlyALittleRoundAChangeIsWorkedOut()
        {
            var world = new World(80, 60);
            var light = new Light(world);
            var lampcap = new[] { LightSource.Lampcap(Middle) };
            light.Update(new Spot(0, 0), 80, 60, lampcap, 0);

            world[new Spot(42, 30)] = new Block(BlockKind.Stone);
            var worked = light.Update(new Spot(0, 0), 80, 60, lampcap, 0);

            Assert.LessOrEqual(worked.Width, 9);
            Assert.LessOrEqual(worked.Height, 9);
        }

        [Test]
        public void DiggingInTheDarkWorksOutNothing()
        {
            World world = Stones(59);
            var light = new Light(world);
            light.Update(new Spot(0, 0), 80, 60, Nothing, 0);

            world[Middle] = default;
            var worked = light.Update(new Spot(0, 0), 80, 60, Nothing, 0);

            Assert.AreEqual((0, 0), (worked.Width, worked.Height));
        }

        [Test]
        public void APlacedLampAndATakenOneWorkOutNoMoreThanTheyReach()
        {
            var light = new Light(new World(200, 100));
            var one = new[] { LightSource.Lamp(new Spot(20, 50)) };
            var two = new[] { one[0], LightSource.Lamp(new Spot(150, 50)) };
            light.Update(new Spot(0, 0), 200, 100, one, 0);

            var placed = light.Update(new Spot(0, 0), 200, 100, two, 0);
            Assert.AreEqual(60, light[new Spot(150, 50)]);
            var taken = light.Update(new Spot(0, 0), 200, 100, one, 0);
            Assert.AreEqual(0, light[new Spot(150, 50)]);

            foreach (var worked in new[] { placed, taken })
            {
                AssertHolds(worked, new Spot(138, 50));
                AssertHolds(worked, new Spot(162, 50));
                Assert.LessOrEqual(worked.Width, 27);
                Assert.LessOrEqual(worked.Height, 27);
            }
        }

        // Until then there was only your own small circle, which needs a smaller look round the screen than a lamp.
        [Test]
        public void TheFirstLampPlacedWorksOutNoMoreThanItReachesEither()
        {
            var light = new Light(new World(200, 100));
            var you = LightSource.Spirit(new Spot(20, 50), 0, 9);
            light.Update(new Spot(0, 0), 200, 100, new[] { you }, 0);

            var placed = light.Update(new Spot(0, 0), 200, 100, new[] { you, LightSource.Lamp(new Spot(150, 50)) }, 0);

            Assert.AreEqual(60, light[new Spot(150, 50)]);
            Assert.LessOrEqual(placed.Width, 27);
            Assert.LessOrEqual(placed.Height, 27);
        }

        [Test]
        public void ARectangleWhollyOutsideTheWorldIsDarkAndStaysSo()
        {
            var world = new World(80, 60);
            var light = new Light(world);
            var lamp = new[] { LightSource.Lamp(Middle) };

            foreach (Spot corner in new[] { new Spot(200, 10), new Spot(10, 200) })
            {
                light.Update(corner, 10, 10, lamp, Light.DaylightInTheBright);
                world[Middle] = new Block(BlockKind.Stone);
                var worked = light.Update(corner, 10, 10, lamp, Light.DaylightInTheBright);

                Assert.AreEqual(0, light[corner]);
                Assert.AreEqual((0, 0), (worked.Width, worked.Height));
            }
        }

        [Test]
        public void ALampCanGrowStrongerWhereItStands()
        {
            var light = new Light(new World(80, 60));
            light.Update(new Spot(0, 0), 80, 60, new[] { LightSource.Lampcap(Middle) }, 0);

            light.Update(new Spot(0, 0), 80, 60, new[] { LightSource.Round(Middle, 30) }, 0);

            Assert.AreEqual(10, light[new Spot(70, 30)]);
        }

        // A stronger light than before reaches in from further away than was looked at until now.
        [Test]
        public void AStrongerLightFromFarOutsideTheRectangleIsSeen()
        {
            var light = new Light(new World(80, 60));
            light.Update(new Spot(0, 30), 1, 1, new[] { LightSource.Lampcap(new Spot(30, 30)) }, 0);

            light.Update(new Spot(0, 30), 1, 1, new[] { LightSource.Round(new Spot(30, 30), 32) }, 0);

            Assert.AreEqual(30, light[new Spot(0, 30)]);
        }

        [Test]
        public void AnotherDaylightOrAnotherRectangleIsWorkedOutAnew()
        {
            World world = Stones(29);
            var light = new Light(world);
            light.Update(new Spot(0, 0), 80, 60, Nothing, Light.DaylightInTheBright);

            var dimmer = light.Update(new Spot(0, 0), 80, 60, Nothing, Light.DaylightInTheDim);
            Assert.AreEqual(40, light[new Spot(40, 45)]);
            Assert.AreEqual((new Spot(0, 0), 80, 60), dimmer);

            var moved = light.Update(new Spot(1, 0), 79, 60, Nothing, Light.DaylightInTheDim);
            Assert.AreEqual((new Spot(1, 0), 79, 60), moved);
            Assert.AreEqual((new Spot(1, 0), 79, 59), light.Update(new Spot(1, 0), 79, 59, Nothing, Light.DaylightInTheDim));
        }

        // A Guest gets a whole Chunk at a time, and the Host's changes come the same way after loading.
        [Test]
        public void AChunkThatArrivesIsNoticed()
        {
            // A wall too high to shine over.
            var there = new World(80, 60);
            for (int y = 0; y < 32; y++)
                there[new Spot(42, y)] = new Block(BlockKind.Stone);
            var here = new World(80, 60);
            var light = new Light(here);
            var lamp = new[] { LightSource.Lamp(new Spot(40, 20)) };
            light.Update(new Spot(0, 0), 80, 60, lamp, 0);
            Assert.AreEqual(60, light[new Spot(46, 20)]);

            here.Unpack(there.Pack(Chunk.Of(new Spot(42, 20))));
            light.Update(new Spot(0, 0), 80, 60, lamp, 0);

            Assert.AreEqual(30, light[new Spot(46, 20)]);
        }

        // Everything that can happen, over and over, against the slow and obvious way over the whole World.
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void WorkingOutOnlyWhatCanChangeGivesExactlyTheSameAsWorkingOutEverything(int seed)
        {
            var random = new Random(seed);
            var world = new World(72, 48);
            Func<BlockKind, int> glow = kind => kind == BlockKind.Timber ? 3 : 0;
            const int SkyFrom = 20;
            var light = new Light(world, SkyFrom, glow);
            var sources = new List<(LightSource Source, int Strength)>();
            Spot corner = new Spot(10, 8);
            int width = 40, height = 28, daylight = Light.DaylightInTheBright;
            for (int i = 0; i < 1200; i++)
                Change(world, random, new Spot(random.Next(72), random.Next(48)));

            int[,] before = null;
            int partly = 0;
            for (int step = 0; step < 250; step++)
            {
                bool anew = step == 0;
                for (int change = random.Next(1, 4); change > 0; change--)
                {
                    // Mostly near a light, where a change shows.
                    Spot near = sources.Count > 0 && random.Next(4) > 0
                        ? Beside(sources[random.Next(sources.Count)].Source.At, random, 6)
                        : new Spot(random.Next(72), random.Next(48));
                    int what = random.Next(20);
                    if (what < 10 && world.Contains(near))
                        Change(world, random, near);
                    else if (what < 13 && sources.Count < 6)
                        sources.Add(Some(random, new Spot(random.Next(-2, 74), random.Next(-2, 50))));
                    else if (what < 15 && sources.Count > 0)
                        sources.RemoveAt(random.Next(sources.Count));
                    else if (what < 18 && sources.Count > 0)
                    {
                        // A player walks one Spot.
                        int moved = random.Next(sources.Count);
                        sources[moved] = Some(random, Beside(sources[moved].Source.At, random, 1), kind: 3);
                    }
                    else if (what == 18 && random.Next(3) == 0)
                    {
                        daylight = new[] { 0, Light.DaylightInTheDim, Light.DaylightInTheBright }[random.Next(3)];
                        anew = true;
                    }
                    else if (what == 19 && random.Next(3) == 0)
                    {
                        corner = new Spot(random.Next(-6, 50), random.Next(-6, 30));
                        width = random.Next(1, 40);
                        height = random.Next(1, 30);
                        anew = true;
                    }
                }

                var worked = light.Update(corner, width, height, sources.Select(s => s.Source), daylight);

                if (worked.Width != 0 || worked.Height != 0)
                {
                    Assert.IsTrue(worked.Width > 0 && worked.Height > 0 && worked.Corner.X >= corner.X && worked.Corner.Y >= corner.Y
                        && worked.Corner.X + worked.Width <= corner.X + width && worked.Corner.Y + worked.Height <= corner.Y + height,
                        $"seed {seed}, step {step}: {worked} is not inside the named rectangle");
                }
                int[,] slow = Slowly(world, sources, daylight, SkyFrom, glow);
                var now = new int[width, height];
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        var spot = new Spot(corner.X + x, corner.Y + y);
                        now[x, y] = light[spot];
                        int expected = world.Contains(spot) ? Math.Min(slow[spot.X, spot.Y], Light.Full) : 0;
                        Assert.AreEqual(expected, now[x, y], $"seed {seed}, step {step}, at {spot}");
                        bool inWorked = spot.X >= worked.Corner.X && spot.X < worked.Corner.X + worked.Width
                            && spot.Y >= worked.Corner.Y && spot.Y < worked.Corner.Y + worked.Height;
                        // What is not named as worked out has not changed, so a picture need not be made again there.
                        if (!inWorked && before != null && !anew)
                            Assert.AreEqual(before[x, y], now[x, y], $"seed {seed}, step {step}, unnamed change at {spot}");
                    }
                before = now;
                if (worked.Width * worked.Height < width * height)
                    partly++;
            }
            // Or the test would compare the whole with the whole.
            Assert.Greater(partly, 100);
        }

        private static void Change(World world, Random random, Spot spot)
        {
            Block block = world[spot];
            switch (random.Next(6))
            {
                case 0:
                    world[spot] = block.Dug();
                    break;
                case 1:
                case 2:
                    var kinds = new[] { BlockKind.Stone, BlockKind.Stone, BlockKind.Silt, BlockKind.Timber };
                    world[spot] = block.Placed(kinds[random.Next(random.Next(8) == 0 ? 4 : 3)]);
                    break;
                case 3:
                    world[spot] = block.Walled(WallKind.None);
                    break;
                case 4:
                    world[spot] = block.Walled(WallKind.Stone);
                    break;
                default:
                    world[spot] = block.Switched(!block.IsOff);
                    break;
            }
        }

        private static (LightSource, int) Some(Random random, Spot at, int? kind = null)
        {
            int number = random.Next(10);
            switch (kind ?? random.Next(4))
            {
                case 0: return (LightSource.Lamp(at), 130);
                case 1: return (LightSource.Lampcap(at), 40);
                case 2: return (LightSource.Round(at, number), 10 * number + 10);
                default: return (LightSource.Spirit(at, number, 9), 50 + 40 * number / 9);
            }
        }

        private static Spot Beside(Spot spot, Random random, int far) =>
            new Spot(spot.X + random.Next(-far, far + 1), spot.Y + random.Next(-far, far + 1));

        /// <summary>
        /// The slow and obvious way, over the whole World: put in each Spot what shines there, then let every Spot
        /// take from each of its neighbours until nothing changes any more.
        /// </summary>
        private static int[,] Slowly(World world, List<(LightSource Source, int Strength)> sources, int daylight, int skyFrom,
            Func<BlockKind, int> glow)
        {
            int wide = world.Width, high = world.Height;
            var level = new int[wide, high];
            var take = new int[wide, high];
            for (int y = 0; y < high; y++)
                for (int x = 0; x < wide; x++)
                {
                    Block block = world[new Spot(x, y)];
                    bool open = block.Kind == BlockKind.None || block.IsOff;
                    int glows = glow(block.Kind);
                    take[x, y] = open || glows > 0 ? 10 : 50;
                    if (glows > 0)
                        level[x, y] = 10 * glows + 10;
                    if (open && block.Wall == WallKind.None && y >= skyFrom && daylight > 0)
                        level[x, y] = Math.Max(level[x, y], 10 * daylight + 10);
                }
            foreach (var (source, strength) in sources)
                if (world.Contains(source.At))
                    level[source.At.X, source.At.Y] = Math.Max(level[source.At.X, source.At.Y], strength);

            for (bool changed = true; changed;)
            {
                changed = false;
                for (int y = 0; y < high; y++)
                    for (int x = 0; x < wide; x++)
                        for (int fromY = Math.Max(y - 1, 0); fromY <= Math.Min(y + 1, high - 1); fromY++)
                            for (int fromX = Math.Max(x - 1, 0); fromX <= Math.Min(x + 1, wide - 1); fromX++)
                            {
                                int lost = take[fromX, fromY];
                                if (fromX != x && fromY != y)
                                    lost = Math.Max(lost, Math.Min(take[x, fromY], take[fromX, y])) * 14 / 10;
                                if (level[fromX, fromY] - lost > level[x, y])
                                {
                                    level[x, y] = level[fromX, fromY] - lost;
                                    changed = true;
                                }
                            }
            }
            return level;
        }

        private static void AssertHolds((Spot Corner, int Width, int Height) worked, Spot spot) =>
            Assert.IsTrue(spot.X >= worked.Corner.X && spot.X < worked.Corner.X + worked.Width
                && spot.Y >= worked.Corner.Y && spot.Y < worked.Corner.Y + worked.Height, $"{spot} is not in {worked}");

        /// <summary>Stone from the bottom up to this row.</summary>
        private static World Stones(int top)
        {
            var world = new World(80, 60);
            for (int y = 0; y <= top; y++)
                for (int x = 0; x < 80; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            return world;
        }
    }
}
