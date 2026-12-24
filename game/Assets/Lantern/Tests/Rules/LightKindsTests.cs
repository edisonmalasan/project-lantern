using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Lamps are drawn warm and daylight cool (docs/sandbox/look.md, "How bright a picture is shown"), so a picture asks
    /// for each alone. The rules go on asking for the stronger of both.
    /// </summary>
    public sealed class LightKindsTests
    {
        private static readonly LightSource[] Nothing = new LightSource[0];

        /// <summary>Stone with a back wall up to row 30, and the open sky above it.</summary>
        private static World Ground()
        {
            var world = new World(80, 60);
            for (int y = 0; y <= 30; y++)
                for (int x = 0; x < 80; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            return world;
        }

        private static Light Worked(World world, int daylight, params LightSource[] sources)
        {
            var light = new Light(world);
            light.Update(new Spot(0, 0), world.Width, world.Height, sources, daylight);
            return light;
        }

        private static (int Lamps, int Day, int Both) At(Light light, int x, int y)
        {
            var spot = new Spot(x, y);
            return (light.LampsAt(spot), light.DaylightAt(spot), light[spot]);
        }

        [Test]
        public void ALampUnderTheOpenSkyIsStillToldFromTheDay()
        {
            Light light = Worked(Ground(), Light.DaylightInTheDim, LightSource.Lamp(new Spot(40, 40)));

            Assert.AreEqual((60, 40, 60), At(light, 40, 40));
            // 130 at the lamp, and ten less for each Spot.
            Assert.AreEqual((40, 40, 40), At(light, 49, 40));
            Assert.AreEqual((20, 40, 40), At(light, 51, 40));
            Assert.AreEqual((0, 40, 40), At(light, 53, 40));
        }

        // A tunnel that goes into the ground from the left, where the sky is open, with a lamp deep in it.
        [Test]
        public void AtACaveMouthTheDayFadesInwardsAndTheLampOutwards()
        {
            World world = Ground();
            for (int x = 0; x < 20; x++)
                for (int y = 20; y <= 30; y++)
                    world[new Spot(x, y)] = default;
            for (int x = 20; x < 40; x++)
                world[new Spot(x, 25)] = world[new Spot(x, 25)].Dug();

            Light light = Worked(world, Light.DaylightInTheBright, LightSource.Lamp(new Spot(35, 25)));

            // Daylight is 110 where it is born, at 19; the lamp is 130 at 35.
            Assert.AreEqual((0, 60, 60), At(light, 19, 25));
            Assert.AreEqual((30, 50, 50), At(light, 25, 25));
            Assert.AreEqual((50, 30, 50), At(light, 27, 25));
            Assert.AreEqual((60, 0, 60), At(light, 30, 25));
        }

        [Test]
        public void GlassInATunnelTakesNothingFromTheDayOrFromTheLamp()
        {
            (int, int, int)[] Seen(BlockKind pane)
            {
                World world = Ground();
                for (int x = 0; x < 20; x++)
                    for (int y = 20; y <= 30; y++)
                        world[new Spot(x, y)] = default;
                for (int x = 20; x < 40; x++)
                    world[new Spot(x, 25)] = world[new Spot(x, 25)].Dug();
                world[new Spot(26, 25)] = new Block(pane, wall: WallKind.Stone);
                Light light = Worked(world, Light.DaylightInTheBright, LightSource.Lamp(new Spot(35, 25)));
                return Enumerable.Range(20, 15).Select(x => At(light, x, 25)).ToArray();
            }

            Assert.AreEqual(Seen(BlockKind.None), Seen(BlockKind.Glass));
            Assert.AreNotEqual(Seen(BlockKind.None), Seen(BlockKind.Brick));
        }

        [Test]
        public void WhenTheBrightTurnsToTheDimOnlyTheDaylightChanges()
        {
            World world = Ground();
            var lamp = new[] { LightSource.Lamp(new Spot(40, 33)) };
            var light = new Light(world);
            int[] lamps = null;
            foreach ((int daylight, int outdoors) in new[] { (Light.DaylightInTheBright, 60), (5, 60), (4, 50), (Light.DaylightInTheDim, 40), (0, 0), (Light.DaylightInTheBright, 60) })
            {
                light.Update(new Spot(0, 0), 80, 60, lamp, daylight);

                Assert.AreEqual(outdoors, light.OpenSky);
                Assert.AreEqual(outdoors, light.DaylightAt(new Spot(40, 45)), "Divided by it, the open sky is always 1.");
                int[] now = Enumerable.Range(0, 80 * 60).Select(i => light.LampsAt(new Spot(i % 80, i / 80))).ToArray();
                Assert.AreEqual(lamps ?? now, now);
                lamps = now;
            }
        }

        [Test]
        public void WhatGlowsIsALamp()
        {
            World world = Ground();
            world[new Spot(40, 10)] = new Block(BlockKind.Silt, wall: WallKind.Stone);
            var light = new Light(world, glowOf: kind => kind == BlockKind.Silt ? 4 : 0);

            light.Update(new Spot(0, 0), 80, 60, Nothing, Light.DaylightInTheBright);
            Assert.AreEqual((50, 0, 50), At(light, 40, 10));

            world[new Spot(20, 10)] = new Block(BlockKind.Silt, wall: WallKind.Stone);
            light.Update(new Spot(0, 0), 80, 60, Nothing, Light.DaylightInTheBright);
            Assert.AreEqual((50, 0, 50), At(light, 20, 10));
        }

        [Test]
        public void WhatChangedIsToldForBothKinds()
        {
            World world = Ground();
            var light = new Light(world);
            LightSource far = LightSource.Lampcap(new Spot(10, 5));
            light.Update(new Spot(0, 0), 80, 60, Nothing, Light.DaylightInTheBright);

            // Daylight comes in at the top on the right, and a lampcap grows at the bottom on the left.
            world[new Spot(70, 30)] = world[new Spot(70, 30)].Dug();
            var changed = light.Update(new Spot(0, 0), 80, 60, new[] { far }, Light.DaylightInTheBright);

            foreach (Spot spot in new[] { new Spot(10, 5), new Spot(70, 29) })
                Assert.IsTrue(spot.X >= changed.Corner.X && spot.X < changed.Corner.X + changed.Width
                    && spot.Y >= changed.Corner.Y && spot.Y < changed.Corner.Y + changed.Height, $"{spot} in {changed}");
        }

        [Test]
        public void OutsideTheWorldBothAreBlackAndOutsideTheRectangleAnError()
        {
            var light = new Light(Ground());
            light.Update(new Spot(-5, 0), 40, 60, new[] { LightSource.Lamp(new Spot(0, 40)) }, Light.DaylightInTheBright);

            Assert.AreEqual((0, 0, 0), At(light, -1, 40));
            Assert.Throws<ArgumentOutOfRangeException>(() => light.LampsAt(new Spot(35, 40)));
            Assert.Throws<ArgumentOutOfRangeException>(() => light.DaylightAt(new Spot(35, 40)));
        }

        /// <summary>
        /// One Light that lives through digging, building, moving lamps and changes of the day, beside new ones that know
        /// only lamps or only the day.
        /// </summary>
        [Test]
        public void EachKindIsAsIfTheOtherWereNotThere([Range(1, 12)] int seed)
        {
            var random = new Random(seed);
            World world = Ground();
            Func<BlockKind, int> glow = kind => kind == BlockKind.Silt ? 3 : 0;
            var light = new Light(world, 15, glow);
            var sources = new List<LightSource>();
            int daylight = Light.DaylightInTheBright;
            for (int step = 0; step < 40; step++)
            {
                var spot = new Spot(random.Next(80), random.Next(10, 45));
                switch (random.Next(6))
                {
                    case 0:
                        sources.Add(LightSource.Round(spot, random.Next(0, 13)));
                        break;
                    case 1:
                        if (sources.Count > 0)
                            sources.RemoveAt(random.Next(sources.Count));
                        break;
                    case 2:
                        if (random.Next(3) == 0)
                            daylight = random.Next(0, 11);
                        break;
                    case 3:
                        world[spot] = new Block(random.Next(3) == 0 ? BlockKind.Silt : BlockKind.Stone, wall: world[spot].Wall);
                        break;
                    default:
                        int wide = random.Next(1, 8);
                        for (int x = spot.X; x < Math.Min(spot.X + wide, 80); x++)
                            world[new Spot(x, spot.Y)] = random.Next(4) == 0 ? default : world[new Spot(x, spot.Y)].Dug();
                        break;
                }

                light.Update(new Spot(0, 0), 80, 60, sources, daylight);
                Light lampsOnly = new Light(world, 15, glow), dayOnly = new Light(world, 15, glow);
                lampsOnly.Update(new Spot(0, 0), 80, 60, sources, 0);
                dayOnly.Update(new Spot(0, 0), 80, 60, Nothing, daylight);
                for (int i = 0; i < 80 * 60; i++)
                {
                    var at = new Spot(i % 80, i / 80);
                    int lamps = lampsOnly[at], day = dayOnly.DaylightAt(at);
                    if ((light.LampsAt(at), light.DaylightAt(at), light[at]) != (lamps, day, Math.Max(lamps, day)))
                        Assert.Fail($"step {step}, {at}: {At(light, at.X, at.Y)} and not {lamps} and {day}.");
                }
            }
        }
    }
}
