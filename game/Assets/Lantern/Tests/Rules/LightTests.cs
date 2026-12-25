using System;
using System.Collections.Generic;
using System.Linq;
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

        // A Block takes five times what air takes, when the light leaves it. So the first Block of ground is lit like
        // the air over it, and what is behind sinks into the dark.
        [Test]
        public void RightUnderALampTwoBlocksOfGroundShowAndAGlimpseOfTheThird()
        {
            Light light = Worked(GroundUpTo(29), LightSource.Lamp(Middle));

            Assert.AreEqual(new[] { 60, 60, 60, 20, 0 }, Down(light, 40, from: 30, to: 26));
        }

        [Test]
        public void GroundFurtherFromTheLampShowsOnlyItsFirstBlock()
        {
            Light light = Worked(GroundUpTo(22), LightSource.Lamp(Middle));

            Assert.AreEqual(new[] { 60, 50, 0 }, Down(light, 40, from: 23, to: 21));
        }

        [Test]
        public void BehindAWallOfOneBlockItIsDimmer([Values(BlockShape.Full, BlockShape.RisesRight, BlockShape.RisesLeft,
            BlockShape.CeilingRisesRight, BlockShape.CeilingRisesLeft, BlockShape.Half)] BlockShape shape)
        {
            Light light = Worked(WithWall(43, new Block(BlockKind.Stone, shape)), LightSource.Lamp(Middle));

            Assert.AreEqual(50, light[new Spot(44, 30)]);
            Assert.AreEqual(40, light[new Spot(45, 30)]);
        }

        [Test]
        public void ABlockThatIsSwitchedOffTakesWhatAirTakes()
        {
            Light on = Worked(WithWall(46, new Block(BlockKind.Stone)), LightSource.Lamp(Middle));
            Light off = Worked(WithWall(46, new Block(BlockKind.Stone).Switched(true)), LightSource.Lamp(Middle));

            Assert.AreEqual(20, on[new Spot(47, 30)]);
            Assert.AreEqual(60, off[new Spot(47, 30)]);
        }

        [Test]
        public void APlatformTakesWhatAirTakes()
        {
            Light light = Worked(WithWall(46, new Block(BlockKind.Timber, BlockShape.Platform)), LightSource.Lamp(Middle));

            Assert.AreEqual(60, light[new Spot(47, 30)]);
        }

        [Test]
        public void GlassTakesWhatAirTakesAndBrickWhatStoneTakes()
        {
            Assert.AreEqual(60, Worked(WithWall(46, new Block(BlockKind.Glass)), LightSource.Lamp(Middle))[new Spot(47, 30)]);
            Assert.AreEqual(20, Worked(WithWall(46, new Block(BlockKind.Brick)), LightSource.Lamp(Middle))[new Spot(47, 30)]);
        }

        [Test]
        public void DaylightComesThroughAWindowButIsNotBornInIt()
        {
            // A room on the right of a stone wall, and on the left another room or the open sky.
            Light Seen(Block window, WallKind left)
            {
                World world = WithWall(Middle.X, new Block(BlockKind.Stone));
                for (int x = 0; x < 80; x++)
                    for (int y = 0; y < 60; y++)
                        world[new Spot(x, y)] = world[new Spot(x, y)].Walled(x < Middle.X ? left : WallKind.Stone);
                world[Middle] = window;
                var light = new Light(world);
                light.Update(new Spot(0, 0), 80, 60, new LightSource[0], Light.DaylightInTheBright);
                return light;
            }
            var behind = new Spot(Middle.X + 1, Middle.Y);
            var glass = new Block(BlockKind.Glass);

            Assert.That(Seen(glass, WallKind.None)[behind], Is.GreaterThan(Seen(new Block(BlockKind.Stone), WallKind.None)[behind]));
            Assert.AreEqual(0, Seen(glass, WallKind.Stone)[Middle]);
        }

        [Test]
        public void ABackWallTakesNothingSoALampReachesAsFarInACellar()
        {
            var world = new World(80, 60);
            for (int y = 0; y < 60; y++)
                for (int x = 0; x < 80; x++)
                    world[new Spot(x, y)] = default(Block).Walled(WallKind.Stone);

            Light light = Worked(world, LightSource.Lamp(Middle));

            Assert.AreEqual(10, light[new Spot(52, 30)]);
            Assert.AreEqual(0, light[new Spot(53, 30)]);
        }

        // A corridor in solid stone, and at its end one Spot of air that touches it only at a corner.
        [Test]
        public void LightDoesNotSlipBetweenTwoBlocksThatTouchAtACorner()
        {
            World world = GroundUpTo(59);
            for (int x = 40; x <= 48; x++)
                world[new Spot(x, 30)] = default;
            world[new Spot(49, 31)] = default;

            Assert.AreEqual(0, Worked(world, LightSource.Lamp(Middle))[new Spot(49, 31)]);

            world[new Spot(48, 31)] = default;
            Assert.AreEqual(36, Worked(world, LightSource.Lamp(Middle))[new Spot(49, 31)], "with one corner open");
        }

        [Test]
        public void TwoLampsOnOneSpotOrNearItGiveTheBrighterOfThemNeverTheSumAndInAnyOrder()
        {
            var world = new World(80, 60);
            var near = LightSource.Lamp(new Spot(30, 30));
            var far = LightSource.Lamp(new Spot(48, 30));

            Light one = Worked(world, near, far, far);
            Light other = Worked(world, far, near);

            // 9 from one and 9 from the other: 40 either way, not 80.
            Assert.AreEqual(40, one[new Spot(39, 30)]);
            for (int x = 0; x < 80; x++)
                Assert.AreEqual(one[new Spot(x, 30)], other[new Spot(x, 30)], $"at {x}");
        }

        [Test]
        public void OfTwoLightsOnOneSpotTheStrongerShinesWhicheverComesFirst()
        {
            var lamp = LightSource.Lamp(Middle);
            var lampcap = LightSource.Lampcap(Middle);

            Assert.AreEqual(10, Worked(new World(80, 60), lamp, lampcap)[new Spot(52, 30)]);
            Assert.AreEqual(10, Worked(new World(80, 60), lampcap, lamp)[new Spot(52, 30)]);
        }

        [TestCase(28, 30)]
        [TestCase(52, 30)]
        [TestCase(40, 18)]
        [TestCase(40, 42)]
        public void ALampTwelveBlocksOffOnAnySideReachesIn(int x, int y)
        {
            var light = new Light(new World(80, 60));

            light.Update(Middle, 1, 1, new[] { LightSource.Lamp(new Spot(x, y)) }, 0);

            Assert.AreEqual(10, light[Middle]);
        }

        // Further than a lamp: a long tunnel with one opening to the sky, and glow from a Block far off.
        [Test]
        public void DaylightAndGlowThatReachFurtherThanALampAreSeenFromAsFar()
        {
            World world = GroundUpTo(59);
            for (int x = 10; x <= 35; x++)
                world[new Spot(x, 30)] = new Block(BlockKind.None, wall: x == 10 ? WallKind.None : WallKind.Stone);
            var sky = new Light(world);
            sky.Update(new Spot(35, 30), 1, 1, new LightSource[0], 32);
            Assert.AreEqual(60, sky[new Spot(35, 30)]);

            var far = new World(80, 60);
            far[new Spot(10, 30)] = new Block(BlockKind.Timber);
            var glow = new Light(far, glowOf: kind => kind == BlockKind.Timber ? 20 : 0);
            glow.Update(new Spot(28, 30), 1, 1, new LightSource[0], 0);
            Assert.AreEqual(30, glow[new Spot(28, 30)]);
        }

        [Test]
        public void ALampOutsideTheNamedRectangleStillLightsIt()
        {
            var light = new Light(new World(80, 60));

            light.Update(new Spot(45, 25), 10, 10, new[] { LightSource.Lamp(Middle) }, 0);

            Assert.AreEqual(60, light[new Spot(45, 30)]);
            Assert.AreEqual(10, light[new Spot(52, 30)]);
        }

        [TestCase(44, 30)]
        [TestCase(55, 30)]
        [TestCase(45, 24)]
        [TestCase(45, 35)]
        public void AskingOutsideTheNamedRectangleIsAnErrorNotDarkness(int x, int y)
        {
            var light = new Light(new World(80, 60));
            light.Update(new Spot(45, 25), 10, 10, new LightSource[0], 0);

            Assert.Throws<ArgumentOutOfRangeException>(() => _ = light[new Spot(x, y)]);
            Assert.AreEqual(0, light[new Spot(54, 34)]);
        }

        [Test]
        public void BeforeTheFirstUpdateThereIsNothingToAskFor()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = new Light(new World(80, 60))[new Spot(0, 0)]);
        }

        [Test]
        public void TheRectangleMayReachOverTheEdgeOfTheWorldWhereAllIsDark()
        {
            var light = new Light(new World(80, 60));

            light.Update(new Spot(-16, -16), 57, 46, new[] { LightSource.Lamp(new Spot(0, 0)) }, 0);

            Assert.AreEqual(60, light[new Spot(0, 0)]);
            Assert.AreEqual(0, light[new Spot(-1, 0)]);
            Assert.AreEqual(0, light[new Spot(0, -1)]);
            Assert.AreEqual(0, light[new Spot(-16, -16)]);
        }

        [Test]
        public void ALampOutsideTheWorldShinesNowhere()
        {
            var light = new Light(new World(80, 60));

            var outside = new[] { new Spot(-1, 30), new Spot(80, 30), new Spot(40, -1), new Spot(40, 60) };
            light.Update(new Spot(0, 0), 80, 60, outside.Select(LightSource.Lamp), 0);

            foreach (Spot beside in new[] { new Spot(0, 30), new Spot(79, 30), new Spot(40, 0), new Spot(40, 59) })
                Assert.AreEqual(0, light[beside], beside.ToString());
        }

        [Test]
        public void ARectangleWithoutASizeOrSourcesThatAreNullAreErrors([Values(0, -1)] int wrong)
        {
            var light = new Light(new World(80, 60));

            Assert.Throws<ArgumentOutOfRangeException>(() => light.Update(Middle, wrong, 10, new LightSource[0], 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => light.Update(Middle, 10, wrong, new LightSource[0], 0));
            Assert.Throws<ArgumentNullException>(() => light.Update(Middle, 10, 10, null, 0));
            Assert.Throws<ArgumentNullException>(() => new Light(null));
        }

        // docs/sandbox/first-world-maker.md: there is a back wall at and below the ground line. Daylight is born in air
        // with neither a Block nor a back wall.
        [Test]
        public void InTheBrightTheSurfaceIsLitAndTwoBlocksOfGroundShow()
        {
            Light light = Worked(Surface(), Light.DaylightInTheBright);

            Assert.AreEqual(60, light[new Spot(40, 59)]);
            Assert.AreEqual(new[] { 60, 60, 50, 0 }, Down(light, 40, from: 30, to: 27));
        }

        [Test]
        public void InTheDimTheSurfaceIsDimAndOnlyTheTopBlockShows()
        {
            Light light = Worked(Surface(), Light.DaylightInTheDim);

            Assert.AreEqual(new[] { 40, 30, 0 }, Down(light, 40, from: 30, to: 28));
        }

        [Test]
        public void WithoutDaylightTheSurfaceIsBlack()
        {
            Assert.AreEqual(0, Worked(Surface(), 0)[new Spot(40, 30)]);
        }

        // The ticket: "a dug hole lets light in at once". The back wall stays, so daylight comes from above.
        [Test]
        public void ADugShaftLetsDaylightDownTenBlocks()
        {
            World world = Surface();
            Assert.AreEqual(0, Worked(world, Light.DaylightInTheBright)[new Spot(40, 24)]);

            for (int y = 29; y >= 10; y--)
                world[new Spot(40, y)] = world[new Spot(40, y)].Dug();
            Light light = Worked(world, Light.DaylightInTheBright);

            Assert.AreEqual(50, light[new Spot(40, 24)]);
            Assert.AreEqual(10, light[new Spot(40, 20)]);
            Assert.AreEqual(0, light[new Spot(40, 19)]);
        }

        // Somebody who hammers a back wall away far below must not let the sky in there.
        [Test]
        public void BelowTheRowTheCallerNamesAMissingBackWallLetsNoDaylightIn()
        {
            World world = Surface();
            world[new Spot(40, 10)] = default;
            world[new Spot(20, 25)] = default;

            var light = new Light(world, skyFrom: 25);
            light.Update(new Spot(0, 0), 80, 60, new LightSource[0], Light.DaylightInTheBright);

            Assert.AreEqual(0, light[new Spot(40, 10)]);
            Assert.AreEqual(60, light[new Spot(20, 25)]);
        }

        // A room closed all round, whose back is of one kind: daylight comes in through it or not at all.
        [TestCase(WallKind.None, 60)]
        [TestCase(WallKind.Stone, 0)]
        [TestCase(WallKind.FrozenSoil, 0)]
        [TestCase(WallKind.Sandstone, 0)]
        [TestCase(WallKind.BuiltStone, 0)]
        [TestCase(WallKind.BuiltTimber, 0)]
        [TestCase(WallKind.BuiltBrick, 0)]
        [TestCase(WallKind.BuiltGlass, 60)]
        public void DaylightComesInThroughAGlassBackWallAndThroughNoOther(WallKind wall, int above)
        {
            var world = new World(80, 60);
            for (int y = 0; y < 60; y++)
                for (int x = 0; x < 80; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            // The lowest row of open sky, and far away from it the row below.
            Spot lowest = new Spot(20, 25), below = new Spot(60, 24);
            foreach (Spot spot in new[] { lowest, below })
                world[spot] = default(Block).Walled(wall);

            var light = new Light(world, skyFrom: 25);
            light.Update(new Spot(0, 0), 80, 60, new LightSource[0], Light.DaylightInTheBright);

            Assert.AreEqual((above, 0), (light[lowest], light[below]));
        }

        [Test]
        public void ABlockThatIsSwitchedOffUnderTheOpenSkyHasDaylightInIt()
        {
            var world = new World(80, 60);
            for (int y = 0; y < 60; y++)
                for (int x = 0; x < 80; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            world[new Spot(40, 30)] = new Block(BlockKind.Stone).Switched(true);

            Assert.AreEqual(60, Worked(world, Light.DaylightInTheBright)[new Spot(40, 30)]);
        }

        [Test]
        public void APlatformUnderTheOpenSkyHasDaylightInIt()
        {
            var world = new World(80, 60);
            for (int y = 0; y < 60; y++)
                for (int x = 0; x < 80; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            world[new Spot(40, 30)] = new Block(BlockKind.Timber, BlockShape.Platform);

            Assert.AreEqual(60, Worked(world, Light.DaylightInTheBright)[new Spot(40, 30)]);
        }

        [Test]
        public void DaylightFromOutsideTheNamedRectangleComesIn()
        {
            var light = new Light(Surface());

            light.Update(new Spot(40, 25), 1, 1, new LightSource[0], Light.DaylightInTheBright);

            // Four Blocks below the top of the ground: nothing. But with a shaft there, what the open air gives.
            Assert.AreEqual(0, light[new Spot(40, 25)]);
            World world = Surface();
            for (int y = 29; y >= 25; y--)
                world[new Spot(40, y)] = world[new Spot(40, y)].Dug();
            var shaft = new Light(world);
            shaft.Update(new Spot(40, 25), 1, 1, new LightSource[0], Light.DaylightInTheBright);
            Assert.AreEqual(60, shaft[new Spot(40, 25)]);
        }

        [Test]
        public void DaylightHasALimit([Values(-1, 33)] int wrong)
        {
            var light = new Light(new World(80, 60));

            Assert.Throws<ArgumentOutOfRangeException>(() => light.Update(Middle, 10, 10, new LightSource[0], wrong));
        }

        // The ticket: "your own circle grows with your Light". A Lantern Spirit holds 9 today.
        [Test]
        public void ASpiritsCircleReachesFourBlocksWithoutLightAndEightWithAllOfIt()
        {
            Light none = Worked(new World(80, 60), LightSource.Spirit(Middle, light: 0, mostLight: 9));
            Light full = Worked(new World(80, 60), LightSource.Spirit(Middle, light: 9, mostLight: 9));

            Assert.Greater(none[new Spot(44, 30)], 0);
            Assert.AreEqual(0, none[new Spot(45, 30)]);
            Assert.Greater(full[new Spot(48, 30)], 0);
            Assert.AreEqual(0, full[new Spot(49, 30)]);
        }

        [Test]
        public void EveryBitOfLightMakesTheCircleBrighterAtItsRim()
        {
            var atFour = new List<int>();
            for (int light = 0; light <= 9; light++)
                atFour.Add(Worked(new World(80, 60), LightSource.Spirit(Middle, light, 9))[new Spot(44, 30)]);

            Assert.AreEqual(new[] { 10, 14, 18, 23, 27, 32, 36, 41, 45, 50 }, atFour);
        }

        [TestCase(-5, 9, 10)]
        [TestCase(20, 9, 50)]
        [TestCase(int.MaxValue, int.MaxValue, 50)]
        public void LightBelowNothingOrAboveTheMostCountsAsThese(int light, int most, int expected)
        {
            Assert.AreEqual(expected, Worked(new World(80, 60), LightSource.Spirit(Middle, light, most))[new Spot(44, 30)]);
        }

        [Test]
        public void ASpiritHoldsSomeLightAtMost([Values(0, -1)] int wrong)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => LightSource.Spirit(Middle, 0, wrong));
        }

        [Test]
        public void ALampcapReachesThreeBlocks()
        {
            Light light = Worked(new World(80, 60), LightSource.Lampcap(Middle));

            Assert.AreEqual(10, light[new Spot(43, 30)]);
            Assert.AreEqual(0, light[new Spot(44, 30)]);
        }

        [TestCase(0)]
        [TestCase(8)]
        [TestCase(32)]
        public void AnythingElseReachesAsFarAsItSays(int blocks)
        {
            Light light = Worked(new World(80, 60), LightSource.Round(Middle, blocks));

            Assert.AreEqual(10, light[new Spot(40 + blocks, 30)]);
            Assert.AreEqual(0, light[new Spot(41 + blocks, 30)]);
        }

        [Test]
        public void NothingReachesLessThanNothingOrFurtherThanTheLimit([Values(-1, 33)] int wrong)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => LightSource.Round(Middle, wrong));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Light(new World(80, 60), glowOf: kind => wrong));
        }

        [Test]
        public void NoBlockOfTheGameGlowsYet()
        {
            foreach (BlockKind kind in Enum.GetValues(typeof(BlockKind)))
            {
                var world = new World(80, 60);
                world[Middle] = new Block(kind);

                Light light = Worked(world);

                Assert.AreEqual(0, light[Middle], kind.ToString());
                Assert.AreEqual(0, light[new Spot(41, 30)], kind.ToString());
            }
        }

        // With a table of its own, as the game has no glowing Block yet: here timber glows 3 Blocks far.
        [Test]
        public void AGlowingBlockShinesAsFarAsItsKindSaysAndTakesWhatAirTakes()
        {
            var world = new World(80, 60);
            world[Middle] = new Block(BlockKind.Timber);
            var light = new Light(world, glowOf: kind => kind == BlockKind.Timber ? 3 : 0);

            light.Update(new Spot(43, 30), 3, 1, new LightSource[0], 0);

            Assert.AreEqual(10, light[new Spot(43, 30)]);
            Assert.AreEqual(0, light[new Spot(44, 30)]);

            light.Update(new Spot(40, 30), 8, 1, new[] { LightSource.Lamp(new Spot(34, 30)) }, 0);
            Assert.AreEqual(50, light[new Spot(42, 30)], "the lamp's light goes through it as through air");
        }

        [Test]
        public void AGlowingBlockThatIsSwitchedOffUnderADarkSkyStillGlows()
        {
            var world = new World(80, 60);
            world[Middle] = new Block(BlockKind.Timber).Switched(true);
            var light = new Light(world, glowOf: kind => kind == BlockKind.Timber ? 3 : 0);

            light.Update(new Spot(0, 0), 80, 60, new LightSource[0], 0);

            Assert.AreEqual(10, light[new Spot(43, 30)]);
        }

        /// <summary>Ground up to row 29 with a back wall behind it, and the open sky above.</summary>
        private static World Surface()
        {
            var world = new World(80, 60);
            for (int y = 0; y <= 29; y++)
                for (int x = 0; x < 80; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            return world;
        }

        /// <summary>Stone from the bottom up to this row.</summary>
        private static World GroundUpTo(int top)
        {
            var world = new World(80, 60);
            for (int y = 0; y <= top; y++)
                for (int x = 0; x < 80; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            return world;
        }

        private static World WithWall(int x, Block block)
        {
            var world = new World(80, 60);
            for (int y = 0; y < 60; y++)
                world[new Spot(x, y)] = block;
            return world;
        }

        private static List<int> Down(Light light, int x, int from, int to)
        {
            var values = new List<int>();
            for (int y = from; y >= to; y--)
                values.Add(light[new Spot(x, y)]);
            return values;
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
