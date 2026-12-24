using System;
using System.Collections.Generic;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class LightTests
    {
        private static readonly Spot Middle = new Spot(40, 30);

        // docs/sandbox/crafting-and-home.md: "Light for 12 Blocks round it".
        [TestCase(1, 0)]
        [TestCase(-1, 0)]
        [TestCase(0, 1)]
        [TestCase(0, -1)]
        public void ALampLightsTwelveBlocksOfOpenAirAndNotThirteen(int acrossBy, int upBy)
        {
            Light light = Worked(new World(80, 60), LightSource.Lamp(Middle));

            Assert.AreEqual(Light.Full, light[Middle]);
            Assert.Greater(light[new Spot(40 + 12 * acrossBy, 30 + 12 * upBy)], 0);
            Assert.AreEqual(0, light[new Spot(40 + 13 * acrossBy, 30 + 13 * upBy)]);
        }

        // 12 Blocks on a slant is 8.5 across and 8.5 up.
        [TestCase(1, 1)]
        [TestCase(-1, 1)]
        [TestCase(1, -1)]
        [TestCase(-1, -1)]
        public void ItsCircleIsAboutAsWideOnASlant(int acrossBy, int upBy)
        {
            Light light = Worked(new World(80, 60), LightSource.Lamp(Middle));

            Assert.Greater(light[new Spot(40 + 8 * acrossBy, 30 + 8 * upBy)], 0);
            Assert.AreEqual(0, light[new Spot(40 + 10 * acrossBy, 30 + 10 * upBy)]);
        }

        // Full is six Blocks' worth, so the outer six Blocks of a lamp fade.
        [Test]
        public void TheOuterSixBlocksOfALampFade()
        {
            Light light = Worked(new World(80, 60), LightSource.Lamp(Middle));

            var along = new List<int>();
            for (int away = 6; away <= 13; away++)
                along.Add(light[new Spot(40 + away, 30)]);
            Assert.AreEqual(new[] { 60, 60, 50, 40, 30, 20, 10, 0 }, along);
        }

        private static Light Worked(World world, params LightSource[] sources) => Worked(world, 0, sources);

        /// <summary>The whole World worked out.</summary>
        private static Light Worked(World world, int daylight, params LightSource[] sources)
        {
            var light = new Light(world);
            light.Update(new Spot(0, 0), world.Width, world.Height, sources, daylight);
            return light;
        }
    }
}
