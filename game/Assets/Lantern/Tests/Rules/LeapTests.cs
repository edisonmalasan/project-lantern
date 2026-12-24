using System;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>The Gulp's leap: docs/sandbox/meadow-mobs.md, "When it leaps" and "The leap".</summary>
    public sealed class LeapTests
    {
        private static readonly LeapShape Shape = (LeapShape)Mob.Of(MobKind.Gulp).Attack;
        private const float Wide = 1.2f, High = 1;

        private World world;

        [SetUp]
        public void AFloor() => world = Hall(40, 24);

        private static Body GulpAt(float x, float feet = 1) => new Body(x, feet + High / 2, Wide, High);

        private static Body Player(float x, float feet = 1) => new Body(x, feet + 1, 1, 2);

        private void Stone(int x, int y) => world[new Spot(x, y)] = new Block(BlockKind.Stone);

        private void Hole(int left, int right)
        {
            for (int x = left; x <= right; x++)
                world[new Spot(x, 0)] = default;
        }

        private static float Feet(Leap leap) => leap.Body.Y - High / 2;

        private bool MayBegin(Body gulp, Body player) => Leap.MayBegin(world, Shape, gulp, player);

        // ---- When

        [Test]
        public void ItBeginsWithinItsReachAndNotFurther()
        {
            Assert.AreEqual((5f, 3f, 0.7f), (Shape.Far, Shape.High, Shape.Takes));
            foreach (int side in new[] { 1, -1 })
            {
                Assert.IsTrue(MayBegin(GulpAt(20), Player(20 + side * 4.9f)));
                Assert.IsFalse(MayBegin(GulpAt(20), Player(20 + side * 5.1f)));
            }
            Assert.IsTrue(MayBegin(GulpAt(20), Player(20)));
        }

        [Test]
        public void AtNobodyMoreThanTwoAboveIt()
        {
            for (int x = 22; x <= 24; x++)
            {
                Stone(x, 1);
                Stone(x, 2);
            }
            Assert.IsTrue(MayBegin(GulpAt(20), Player(23, 3)));
            for (int x = 22; x <= 24; x++)
                Stone(x, 3);
            Assert.IsFalse(MayBegin(GulpAt(20), Player(23, 4)));
            Assert.IsFalse(MayBegin(GulpAt(20), Player(17, 3.1f)), "In the air counts too.");
        }

        [Test]
        public void NotWithoutGroundDownToFourBelowIt()
        {
            world = Hall(40, 24);
            for (int x = 0; x <= 20; x++)
                for (int y = 1; y <= 6; y++)
                    Stone(x, y);
            for (int x = 21; x <= 39; x++)
                Stone(x, 1);
            Assert.IsFalse(MayBegin(GulpAt(19, 7), Player(23, 6)), "The ground is 5 below it.");
            for (int x = 21; x <= 39; x++)
                Stone(x, 2);
            Assert.IsTrue(MayBegin(GulpAt(19, 7), Player(23, 6)), "4 below.");
            Assert.AreEqual((23f, 3f), Leap.Target(world, Shape, GulpAt(19, 7), Player(23, 6)));
        }

        [Test]
        public void ItComesDownWhereTheirFeetAreOrOnTheGroundUnderThem()
        {
            Assert.AreEqual((23.5f, 1f), Leap.Target(world, Shape, GulpAt(20), Player(23.5f)));
            Assert.AreEqual((17f, 1f), Leap.Target(world, Shape, GulpAt(20), Player(17, 2.7f)));
            world[new Spot(23, 1)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.AreEqual((23.5f, 2f), Leap.Target(world, Shape, GulpAt(20), Player(23.5f, 2)), "A Platform is ground.");

            Assert.AreEqual((25f, 1f), Leap.Target(world, Shape, GulpAt(20), Player(28)), "They ran: as far as it can.");
            Assert.AreEqual((15f, 1f), Leap.Target(world, Shape, GulpAt(20), Player(3)));
        }

        [Test]
        public void OverADeepHoleItDoesNotLeap()
        {
            for (int x = 0; x < 40; x++)
                for (int y = 1; y <= 6 && (x < 24 || x > 26); y++)
                    Stone(x, y);
            Assert.AreEqual((23f, 7f), Leap.Target(world, Shape, GulpAt(20, 7), Player(23, 7)));
            Assert.IsNull(Leap.Target(world, Shape, GulpAt(20, 7), Player(25, 7)));
            Assert.IsFalse(MayBegin(GulpAt(20, 7), Player(25, 7)));
        }

        [Test]
        public void NotThroughAWallNorWhenTheyHaveClimbedMeanwhile()
        {
            for (int y = 1; y <= 5; y++)
                Stone(22, y);
            Assert.IsFalse(MayBegin(GulpAt(20), Player(24)));
            Assert.IsTrue(MayBegin(GulpAt(20), Player(17)));
            for (int y = 1; y <= 3; y++)
                Stone(17, y);
            Assert.IsNull(Leap.Target(world, Shape, GulpAt(20), Player(17.5f, 4)), "They stand 3 above it now.");
        }

        // ---- The way

        [Test]
        public void UpOverAndDownInItsTime()
        {
            var leap = new Leap(Shape, GulpAt(20), 25, 1);
            Assert.AreEqual(20, leap.Body.X);
            leap.Passes(world, 0.35);
            Assert.AreEqual(22.5f, leap.Body.X, 0.05);
            Assert.AreEqual(4, Feet(leap), 0.02, "3 above its start.");
            leap.Passes(world, 0.33);
            Assert.IsFalse(leap.IsOver);
            leap.Passes(world, 0.04);
            Assert.IsTrue(leap.IsOver);
            Assert.AreEqual(25, leap.Body.X, 0.05);
            Assert.AreEqual(1, Feet(leap), 0.001);
            leap.Passes(world, 1);
            Assert.AreEqual(25, leap.Body.X, 0.05);
        }

        [Test]
        public void HowTheTimeIsCutChangesNothing()
        {
            Stone(22, 3);
            var one = new Leap(Shape, GulpAt(20), 16, 1);
            var many = new Leap(Shape, GulpAt(20), 16, 1);
            one.Passes(world, 0.5);
            for (int i = 0; i < 71; i++)
                many.Passes(world, 0.5 / 71);
            Assert.AreEqual(one.Body.X, many.Body.X, 0.12f);
            Assert.AreEqual(one.Body.Y, many.Body.Y, 0.2f);
        }

        [Test]
        public void OnToAStepAndDownFromOne()
        {
            for (int x = 23; x <= 26; x++)
            {
                Stone(x, 1);
                Stone(x, 2);
            }
            var leap = new Leap(Shape, GulpAt(20), 24.5f, 3);
            leap.Passes(world, 2);
            Assert.IsTrue(leap.IsOver);
            Assert.AreEqual((24.5f, 3f), ((float)Math.Round(leap.Body.X, 1), (float)Math.Round(Feet(leap), 2)));

            leap = new Leap(Shape, GulpAt(24.5f, 3), 20, 1);
            leap.Passes(world, 2);
            Assert.AreEqual((20f, 1f), ((float)Math.Round(leap.Body.X, 1), (float)Math.Round(Feet(leap), 2)));
        }

        [Test]
        public void AWallInTheWayStopsItAndItFallsThere()
        {
            for (int y = 1; y <= 10; y++)
            {
                Stone(23, y);
                Stone(16, y);
            }
            foreach ((float to, float rests) in new[] { (25f, 22.4f), (15f, 17.6f) })
            {
                var leap = new Leap(Shape, GulpAt(20), to, 1);
                leap.Passes(world, 2);
                Assert.IsTrue(leap.IsOver);
                Assert.AreEqual(rests, leap.Body.X, 0.1);
                Assert.AreEqual(1, Feet(leap), 0.001);
            }
        }

        [Test]
        public void WhatHangsInTheWayStopsItAndItDoesNotGoOnUnderIt()
        {
            for (int y = 3; y <= 10; y++)
                Stone(22, y);
            var leap = new Leap(Shape, GulpAt(20), 25, 1);
            leap.Passes(world, 2);
            Assert.AreEqual(21.4f, leap.Body.X, 0.1);
            Assert.AreEqual(1, Feet(leap), 0.001);
        }

        [Test]
        public void ARoofStopsItsRise()
        {
            for (int x = 0; x < 40; x++)
                Stone(x, 4);
            var leap = new Leap(Shape, GulpAt(20), 25, 1);
            float highest = 0;
            for (int i = 0; i < 500 && !leap.IsOver; i++)
            {
                leap.Passes(world, 0.01);
                highest = Math.Max(highest, Feet(leap));
            }
            Assert.AreEqual(3, highest, 0.1, "Its head at 4.");
            Assert.Less(leap.Body.X, 25);
        }

        [Test]
        public void ItLandsOnAPlatformAndPassesOneFromBelow()
        {
            for (int x = 18; x <= 27; x++)
                world[new Spot(x, 2)] = new Block(BlockKind.Timber, BlockShape.Platform);
            var leap = new Leap(Shape, GulpAt(20), 24, 1);
            leap.Passes(world, 2);
            Assert.AreEqual(3, Feet(leap), 0.001);
        }

        [Test]
        public void WhereThereIsNoGroundItStillEnds()
        {
            Hole(0, 39);
            var leap = new Leap(Shape, GulpAt(20), 24, 1);
            leap.Passes(world, 10);
            Assert.IsTrue(leap.IsOver);
        }

        // ---- Whom it hurts

        [Test]
        public void OnTheWayUpYouMayWalkUnderIt()
        {
            var leap = new Leap(Shape, GulpAt(20), 24, 1);
            Assert.IsFalse(leap.TryHit(1, Player(20)), "Touching does not hurt.");
            for (int i = 0; i < 34; i++)
            {
                leap.Passes(world, 0.01);
                Assert.IsFalse(leap.IsFalling);
                Assert.IsFalse(leap.TryHit(1, leap.Body), $"{i}");
            }
            leap.Passes(world, 0.03);
            Assert.IsTrue(leap.IsFalling);
            Assert.IsTrue(leap.TryHit(1, leap.Body));
        }

        [Test]
        public void WhoStandsWhereItComesDownIsHurtOnceAndEveryOneOfThem()
        {
            var leap = new Leap(Shape, GulpAt(20), 24, 1);
            int hurt = 0;
            for (int i = 0; i < 500 && !leap.IsOver; i++)
            {
                leap.Passes(world, 0.02);
                if (leap.TryHit(1, Player(24)))
                    hurt++;
            }
            Assert.AreEqual(1, hurt);
            Assert.IsTrue(leap.TryHit(2, Player(24)), "In the moment of landing.");
            Assert.IsFalse(leap.TryHit(3, Player(25.2f)), "As wide as its body: 23.4 to 24.6, and they from 24.7.");
            leap.Passes(world, 0.02);
            Assert.IsFalse(leap.TryHit(4, Player(24)), "Afterwards it hurts nobody.");
            Assert.IsFalse(leap.IsFalling);
        }

        [Test]
        public void OneLongStepHurtsWhoeverWasUnderItsWayDownAndNobodyElse()
        {
            var leap = new Leap(Shape, GulpAt(20), 25, 1);
            leap.Passes(world, 3);
            Assert.IsTrue(leap.TryHit(1, Player(25)));
            Assert.IsFalse(leap.TryHit(2, Player(20)), "Where it left the ground.");
            Assert.IsFalse(leap.TryHit(3, Player(21.2f, 2)), "On its way up.");
        }

        [Test]
        public void AfterARoofItComesDownAndHurtsEarlier()
        {
            for (int x = 0; x < 40; x++)
                Stone(x, 3);
            var leap = new Leap(Shape, GulpAt(20), 25, 1);
            leap.Passes(world, 0.2);
            Assert.IsTrue(leap.IsFalling);
        }
    }
}
