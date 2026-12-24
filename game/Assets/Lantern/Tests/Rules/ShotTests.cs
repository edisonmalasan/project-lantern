using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Shots in the air: docs/sandbox/first-weapons.md, sections 2 and 4.</summary>
    public sealed class ShotTests
    {
        private const double Step = 0.02, Fired = 100;

        private static Blow Arrow(float x, float y, float dirX, float dirY, int strength = 3, int use = 1, int player = 1,
            double time = Fired) => new Blow(player, use, ItemKind.Springbow, ItemKind.Springbow, x, y, dirX, dirY, time, strength);

        private static void Fly(Shot shot, World world)
        {
            for (int step = 1; step <= 100; step++)
                shot.FlyTo(world, step * Step);
        }

        private static void Put(World world, int x, int y, BlockShape shape = BlockShape.Full) =>
            world[new Spot(x, y)] = new Block(BlockKind.Stone, shape);

        // A room of 19 by 19 in walls one Block thick.
        private static World Room()
        {
            var world = new World(41, 41);
            for (int i = 10; i <= 30; i++)
            {
                Put(world, i, 10);
                Put(world, i, 30);
                Put(world, 10, i);
                Put(world, 30, i);
            }
            return world;
        }

        [Test]
        public void NoShotGoesThroughAWallOneBlockThickAt45ASecondFrom100Angles([Values] bool allAtOnce)
        {
            World world = Room();
            for (int i = 0; i < 100; i++)
            {
                double angle = i * Math.PI / 50;
                var shot = new Shot(Arrow(20.5f, 20.5f, (float)Math.Cos(angle), (float)Math.Sin(angle)),
                    new Power(1, 1f, 45f, 1f, 6f));

                if (allAtOnce)
                    shot.FlyTo(world, 1);
                else
                    Fly(shot, world);

                Assert.IsTrue(shot.Stuck.HasValue, $"Angle {i}: not stopped, at ({shot.X}, {shot.Y}).");
                Assert.That(shot.X, Is.InRange(11f, 30f), $"Angle {i}");
                Assert.That(shot.Y, Is.InRange(11f, 30f), $"Angle {i}");
            }
        }

        [Test]
        public void TheSheetsShotIsInTheSamePlaceOnBothSidesAt03()
        {
            var world = new World(60, 60);
            var own = new Shot(Arrow(5, 30, 3, 1));
            var friends = new Shot(Arrow(5, 30, 3, 1));

            for (int step = 1; step <= 15; step++)
                own.FlyTo(world, step * Step);
            friends.FlyTo(world, 0.3);

            Assert.AreEqual(own.X, friends.X, 0.001f);
            Assert.AreEqual(own.Y, friends.Y, 0.001f);
            Assert.AreEqual(own.Path.At(0.3).X, own.X, 0.001f);
            Assert.AreEqual(28f, own.Power.Speed);
        }

        // Up and to the right from (5, 20.5): 2.5 high at x = 10, and level again at x = 15.
        [TestCase(20, false)]
        [TestCase(23, true)]
        public void AShotFollowsItsCurveHoweverSeldomItIsAsked(int height, bool stops)
        {
            var world = new World(40, 40);
            Put(world, 10, height);
            var shot = new Shot(Arrow(5, 20.5f, 1, 1), new Power(1, 1f, 10f, 2f, 10f));

            shot.FlyTo(world, 1.4);

            Assert.AreEqual(stops, shot.Stuck.HasValue);
        }

        [Test]
        public void ASpentShotIsGoneAtTheEndOfItsLife()
        {
            var shot = new Shot(Arrow(5, 30, 1, 0, strength: 1));
            var world = new World(60, 60);

            shot.FlyTo(world, 0.69);
            Assert.IsFalse(shot.Gone);
            shot.FlyTo(world, 5);

            Assert.IsTrue(shot.Gone);
            Assert.IsFalse(shot.Stuck.HasValue);
            Assert.AreEqual(5 + 14 * 0.7f, shot.X, 0.001f);
            float x = shot.X;
            shot.FlyTo(world, 0.1);
            Assert.AreEqual(x, shot.X, "A shot never flies back.");
        }

        [TestCase(BlockShape.Full, 20.5f, true)]
        [TestCase(BlockShape.Platform, 20.5f, false)]
        [TestCase(BlockShape.Platform, 20.95f, false)]
        [TestCase(BlockShape.Half, 20.3f, true)]
        [TestCase(BlockShape.Half, 20.7f, false)]
        [TestCase(BlockShape.RisesRight, 20.2f, true)]
        public void ItStopsAtABlockAsItIsShapedAndFliesThroughAPlatform(BlockShape shape, float height, bool stops)
        {
            var world = new World(40, 40);
            Put(world, 12, 20, shape);
            // Level, without falling.
            var shot = new Shot(Arrow(8, height, 1, 0), new Power(1, 1f, 20f, 0.5f));

            Fly(shot, world);

            Assert.AreEqual(stops, shot.Stuck.HasValue);
            if (stops)
                Assert.AreEqual(new Spot(12, 20), shot.Stuck.Value.Spot);
        }

        [Test]
        public void OnlyWhatShootsMakesAShot()
        {
            Assert.Throws<ArgumentException>(() => new Shot(new Blow(1, 1, ItemKind.StrayHand, ItemKind.StrayHand, 0, 0, 1, 0, 0)));
            Assert.AreEqual(11f, new Shot(new Blow(1, 1, ItemKind.PocketCandle, ItemKind.PocketCandle, 0, 0, 1, 0, 0)).Power.Speed);
        }

        [Test]
        public void TheNinthShotOfAPlayerPutsAwayTheOldest()
        {
            var air = new ShotsInTheAir();
            air.Add(new Shot(Arrow(5, 5, 1, 0, use: 1, player: 2)));
            for (int use = 1; use <= 9; use++)
                air.Add(new Shot(Arrow(5, 5, 1, 0, use: use)));

            CollectionAssert.AreEqual(Enumerable.Range(2, 8), air.Flying.Where(one => one.Blow.Player == 1).Select(one => one.Blow.Use));
            Assert.AreEqual(1, air.Flying.Count(one => one.Blow.Player == 2));
        }

        [Test]
        public void AStuckShotIsNoLongerInTheAir()
        {
            var world = new World(60, 60);
            Put(world, 8, 5);
            var air = new ShotsInTheAir();
            air.Add(new Shot(Arrow(5, 5.5f, 1, 0, use: 1)));

            Shot ended = air.Advance(world, Fired + 0.2).Single();

            Assert.AreEqual(new Spot(8, 5), ended.Stuck.Value.Spot);
            CollectionAssert.IsEmpty(air.Flying);
            for (int use = 2; use <= 9; use++)
                air.Add(new Shot(Arrow(5, 20, 1, 0, use: use)));
            Assert.AreEqual(8, air.Flying.Count);
        }

        [Test]
        public void EveryShotFliesFromItsOwnTimeAndThoseThatEndAreTold()
        {
            var world = new World(60, 60);
            var air = new ShotsInTheAir();
            air.Add(new Shot(Arrow(5, 30, 1, 0, strength: 1, use: 1)));
            air.Add(new Shot(Arrow(5, 30, 1, 0, strength: 1, use: 2, time: Fired + 0.5)));

            CollectionAssert.IsEmpty(air.Advance(world, Fired + 0.6));
            Assert.AreEqual(new[] { 0.6, 0.1 }.Select(age => Math.Round(age, 3)), air.Flying.Select(one => Math.Round(one.Age, 3)));
            Assert.AreEqual(1, air.Advance(world, Fired + 0.8).Single().Blow.Use);
            Assert.AreEqual(2, air.Flying.Single().Blow.Use);
        }

        // The fewest bytes left behind by a hundred calls, of a few goes: the runtime leaves some of its own now and then.
        internal static long GarbageOf(Action call)
        {
            long least = long.MaxValue;
            for (int round = 0; round < 5; round++)
            {
                call();
                long before = GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < 100; i++)
                    call();
                least = Math.Min(least, GC.GetAllocatedBytesForCurrentThread() - before);
            }
            return least;
        }

        [Test]
        public void StepsInWhichNoShotEndsLeaveNoRubbish()
        {
            var world = new World(60, 60);
            var air = new ShotsInTheAir();
            air.Add(new Shot(Arrow(5, 30, 1, 0)));
            double now = Fired;

            Assert.AreEqual(0, GarbageOf(() => air.Advance(world, now += 0.001)));
            Assert.AreEqual(1, air.Flying.Count);
        }

        [Test]
        public void AShotThatHitItsTargetIsTakenAway()
        {
            var air = new ShotsInTheAir();
            air.Add(new Shot(Arrow(5, 5, 1, 0)));

            Assert.IsFalse(air.Remove(1, 2));
            Assert.IsFalse(air.Remove(2, 1));
            Assert.IsTrue(air.Remove(1, 1));
            CollectionAssert.IsEmpty(air.Flying);
        }
    }
}
