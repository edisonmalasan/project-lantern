using System;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class IceTests
    {
        private const float Run = 9, Up = 90, Down = 110;

        // Ground of ice, its top at row 10, with something else in some columns.
        private static World Lake(BlockKind other = BlockKind.Ice, params int[] columns)
        {
            var world = new World(60, 20);
            for (int x = 0; x < 60; x++)
                for (int y = 0; y < 10; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Ice);
            foreach (int x in columns)
                world[new Spot(x, 9)] = new Block(other);
            return world;
        }

        private static Body Standing(float x, float feet = 10, float width = 0.8f) => new Body(x, feet + 0.8f, width, 1.6f);

        private static float After(float speed, float wish, float seconds)
        {
            const float Step = 0.02f;
            for (float time = 0; time < seconds - Step / 2; time += Step)
                speed = Ice.SpeedAfter(speed, wish, Up, Down, Step);
            return speed;
        }

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/world.md");
            StringAssert.Contains(FormattableString.Invariant($"**{Ice.SpeedingUp * 100:0} %** of the usual speeding up and **{Ice.Slowing * 100:0} %** of the usual slowing down"), sheet);
            StringAssert.Contains(FormattableString.Invariant($"slides on for **{Ice.MobSlides:0}** Block"), sheet);
            StringAssert.Contains(FormattableString.Invariant($"goes **{Ice.RushGoes:0.0}** times as far"), sheet);
        }

        // ---- What is under the feet

        [Test]
        public void OnlyIceIsSlippery()
        {
            foreach (BlockKind kind in Enum.GetValues(typeof(BlockKind)))
                Assert.AreEqual(kind == BlockKind.Ice || kind == BlockKind.ClearIce, Ice.IsUnder(Lake(kind, 19, 20, 21), Standing(20.5f)), kind.ToString());
        }

        [Test]
        public void WithOneFootOnGrassOneHasAHold()
        {
            World world = Lake(BlockKind.MeadowSoil, 21);
            Assert.IsTrue(Ice.IsUnder(world, Standing(20.5f)), "beside it");
            Assert.IsTrue(Ice.IsUnder(world, Standing(20.6f)), "up to its edge");
            Assert.IsFalse(Ice.IsUnder(world, Standing(20.7f)));
            Assert.IsFalse(Ice.IsUnder(world, Standing(22.3f)));
            Assert.IsTrue(Ice.IsUnder(world, Standing(22.5f)));
        }

        [Test]
        public void AHoleBesideTheIceGivesNoHold()
        {
            World world = Lake(BlockKind.None, 21);
            world[new Spot(21, 8)] = default;
            Assert.IsTrue(Ice.IsUnder(world, Standing(20.9f)));
            Assert.IsFalse(Ice.IsUnder(world, Standing(21.5f)), "over the hole");
            Assert.IsFalse(Ice.IsUnder(world, Standing(20.5f, 10.5f)), "in the air");
        }

        [Test]
        public void ASlopeOfIceIsSlipperyToo()
        {
            World world = Lake();
            world[new Spot(20, 10)] = new Block(BlockKind.Ice, BlockShape.RisesRight);
            Assert.IsTrue(Ice.IsUnder(world, Standing(20.5f, 10.5f, 0.2f)));
            world[new Spot(20, 10)] = new Block(BlockKind.Snow, BlockShape.RisesRight);
            Assert.IsFalse(Ice.IsUnder(world, Standing(20.5f, 10.5f, 0.2f)));
        }

        // ---- A player

        [Test]
        public void WhoLetsGoSlidesOnForMoreThanASecond()
        {
            Assert.AreEqual(Run - Down * 0.06f, After(Run, 0, 1), 0.01f);
            Assert.AreEqual(-Run + Down * 0.06f, After(-Run, 0, 1), 0.01f);
            Assert.AreEqual(0, After(Run, 0, 1.4f));
        }

        [Test]
        public void OneComesToARunSlowly()
        {
            Assert.AreEqual(4.5f, After(0, Run, 0.2f), 0.01f);
            Assert.AreEqual(Run, After(0, Run, 0.42f));
            Assert.AreEqual(-Run, After(0, -Run, 0.42f));
        }

        [Test]
        public void OneTurnsAsSlowly()
        {
            Assert.AreEqual(0, After(Run, -Run, 0.4f), 0.01f);
            Assert.AreEqual(-Run, After(Run, -Run, 0.82f));
        }

        [TestCase(25f, 9f)]
        [TestCase(-25f, -9f)]
        [TestCase(9f, 4f)]
        [TestCase(9f, 9f)]
        public void WhoPushesOnLosesNothing(float speed, float wish) => Assert.AreEqual(speed, After(speed, wish, 3));

        [Test]
        public void FasterThanARunOneStopsAsSlowlyAsEver()
        {
            Assert.AreEqual(25 - Down * 0.06f, After(25, 0, 1), 0.01f);
            Assert.AreEqual(25 - Up * 0.25f, After(25, -Run, 1), 0.01f);
        }

        // ---- A Mob

        [Test]
        public void AMobSlidesOnForOne()
        {
            Assert.AreEqual(21.5f, Ice.MobStopsAt(Lake(), Standing(20.5f), right: true), 0.001f);
            Assert.AreEqual(19.5f, Ice.MobStopsAt(Lake(), Standing(20.5f), right: false), 0.001f);
            Assert.AreEqual(20.5f, Ice.MobStopsAt(Lake(BlockKind.Snow, 20), Standing(20.5f), right: true));
        }

        [Test]
        public void AMobSlidesIntoNoWallAndOverNoEdge()
        {
            World world = Lake();
            world[new Spot(21, 10)] = new Block(BlockKind.Stone);
            Assert.AreEqual(20.6f, Ice.MobStopsAt(world, Standing(20.5f), right: true), 0.001f);
            world = Lake();
            for (int y = 0; y < 10; y++)
                world[new Spot(21, y)] = default;
            Assert.AreEqual(21 - Stride.BeforeAnEdge - 0.4f, Ice.MobStopsAt(world, Standing(20.5f), right: true), 0.001f);
        }

        // ---- A rush

        private static (float X, RushEnd End) Rushed(World world, float from, bool right = true, double each = 0.02)
        {
            var shape = (RushShape)Mob.Of(MobKind.Trundler).Attack;
            var rush = new Rush(shape, new Body(from, 10.5f, 1, 1), right);
            for (int i = 0; i < 2000 && !rush.IsOver; i++)
                rush.Passes(world, each);
            return (rush.Body.X, rush.End);
        }

        private static float Far => ((RushShape)Mob.Of(MobKind.Trundler).Attack).Far;

        [TestCase(0.02)]
        [TestCase(0.5)]
        [TestCase(30.0)]
        public void ARushGoesHalfAsFarAgain(double each)
        {
            (float x, RushEnd end) = Rushed(Lake(), 10.5f, each: each);
            Assert.AreEqual(RushEnd.Far, end);
            Assert.AreEqual(10.5f + Far * 1.5f, x, 0.01f);
            Assert.AreEqual(50.5f - Far * 1.5f, Rushed(Lake(), 50.5f, right: false, each).X, 0.01f);
        }

        [Test]
        public void OnlyTheIceMakesItGoFurther()
        {
            // Four columns of ice under a body of 1: it is on nothing else for 3 Blocks, and those take 2 from what it has.
            var snow = new System.Collections.Generic.List<int>();
            for (int x = 0; x < 60; x++)
                if (x < 13 || x > 16)
                    snow.Add(x);
            Assert.AreEqual(10.5f + Far + 1, Rushed(Lake(BlockKind.Snow, snow.ToArray()), 10.5f).X, 0.02f);
        }
    }
}
