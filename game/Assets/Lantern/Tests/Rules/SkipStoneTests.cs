using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The flight of a Nine Skips stone: docs/sandbox/first-weapons.md, section 7.</summary>
    public sealed class SkipStoneTests
    {
        private const double Thrown = 100;
        private const int Anna = 1, Ben = 2;

        private World world;

        // Flat ground: its top is at height 1.
        [SetUp]
        public void FlatGround()
        {
            world = new World(60, 20);
            for (int x = 0; x < 60; x++)
                Put(x, 0);
        }

        private void Put(int x, int y, BlockShape shape = BlockShape.Full) => world[new Spot(x, y)] = new Block(BlockKind.Stone, shape);

        private static SkipStone Throw(float x = 2f, float y = 2f, float dirX = 1f, float dirY = 0f, bool facesLeft = false) =>
            new SkipStone(new Blow(Anna, 1, ItemKind.NineSkips, ItemKind.NineSkips, x, y, dirX, dirY, Thrown, facesLeft: facesLeft));

        private StoneState At(SkipStone stone, double after) => stone.At(world, Thrown + after);

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string sheet = Sheets.Read("docs/sandbox/first-weapons.md");
            string own = sheet.Substring(sheet.IndexOf("## 7. Nine Skips", StringComparison.Ordinal));
            own = own.Substring(0, own.IndexOf("## 8.", StringComparison.Ordinal));
            double[] Says(string pattern) => Regex.Match(own, pattern).Groups.Cast<Group>().Skip(1)
                .Select(group => double.Parse(group.Value, CultureInfo.InvariantCulture)).ToArray();
            Weapon weapon = Weapon.NineSkips;
            Power power = weapon.Of(1);

            Assert.AreSame(weapon, Weapon.Find(ItemKind.NineSkips));
            Assert.AreEqual((HandStyle.Throw, 1), (weapon.Style, weapon.Strengths));
            CollectionAssert.AreEqual(Says("Start ([0-9.]+), then the stone leaves at ([0-9]+) a second"),
                new[] { weapon.Start, power.Speed });
            CollectionAssert.AreEqual(Says("falls by ([0-9]+) a second each second. Rest ([0-9.]+)"), new[] { power.Falls, weapon.Rest });
            CollectionAssert.AreEqual(Says("([0-9]+), and ([0-9]+) more for each skip: ([0-9]+) at the most"),
                new double[] { power.Damage, SkipStone.Damage(1) - SkipStone.Damage(0), SkipStone.Damage(50) });
            CollectionAssert.AreEqual(Says("Nine skips are ([0-9]+) Blocks, one screen"), new double[] { power.Reach });
            StringAssert.Contains("At the ninth it breaks", own);
            CollectionAssert.AreEqual(Says("held for ([0-9.]+) s, then flies where the batter aims, a quarter faster \\(([0-9]+) at most"),
                new[] { SkipStone.Held, SkipStone.Fastest });
            Assert.AreEqual(1.25f, SkipStone.Faster);
            CollectionAssert.AreEqual(Says("lives until ([0-9.]+) s after the last bat"), new[] { SkipStone.LastsAfterBat });
            CollectionAssert.AreEqual(Says("with its whole speed and ([0-9]+) up"), new double[] { SkipStone.Up });
            CollectionAssert.AreEqual(Says("also gone\\*\\* ([0-9]+) s after its last touch"), new[] { SkipStone.Idle });
        }

        [Test]
        public void HoldingTheButtonThrowsAgainAndAgain()
        {
            var hand = new Hand(Weapon.NineSkips);
            var heard = hand.Press(Thrown).Concat(hand.Advance(Thrown + 2.2)).ToArray();

            Assert.AreEqual(4, heard.Count(one => one.Kind == HandEventKind.Blow));
            Assert.AreEqual(Thrown + 0.08, heard.First(one => one.Kind == HandEventKind.Blow).At, 1e-9);
        }

        [Test]
        public void OnLevelGroundItHops28BlocksIn02SecondsAndBreaksAtTheNinth()
        {
            SkipStone stone = Throw();
            // From 1 above the ground it comes down after 0.212 s, near x = 5.
            const double First = 0.212;

            Assert.AreEqual(0, At(stone, First - 0.02).Skips);
            for (int skip = 1; skip <= 8; skip++)
            {
                StoneState state = At(stone, First + (skip - 1) * 0.2 + 0.1);
                Assert.AreEqual(skip, state.Skips);
                Assert.AreEqual(2 + 14 * (First + (skip - 1) * 0.2 + 0.1), state.X, 0.1f);
                // A hand's width high.
                Assert.AreEqual(1.3f, state.Y, 0.02f);
            }
            stone.FlyTo(world, Thrown + 5);

            Assert.AreEqual(Thrown + First + 8 * 0.2, stone.EndsAt, 0.01);
            Assert.AreEqual(9, At(stone, 5).Skips);
            Assert.AreEqual(2 + 25.4f, At(stone, 5).X, 0.2f);
        }

        // Stairs up and down, and a pit, ahead of a stone on flat ground.
        private void Rough(string ground)
        {
            if (ground == "steps")
                for (int x = 9; x < 14; x++)
                    Put(x, 1);
            if (ground == "a pit")
                for (int x = 8; x < 12; x++)
                    world[new Spot(x, 0)] = default;
        }

        [TestCase("level")]
        [TestCase("steps")]
        [TestCase("a pit")]
        public void EveryPcGetsTheSameHoweverOftenItAsks(string ground)
        {
            Rough(ground);
            SkipStone often = Throw(), seldom = Throw();

            foreach (double at in new[] { 0.3, 0.71, 1.2, 1.9, 3.5 })
            {
                for (double step = 0; step < at; step += 0.0167)
                    often.FlyTo(world, Thrown + step);
                StoneState mine = At(often, at), theirs = At(seldom, at);
                Assert.AreEqual((mine.X, mine.Y, mine.Skips), (theirs.X, theirs.Y, theirs.Skips), $"after {at}");
            }
        }

        [Test]
        public void WhatItWasAtAPastTimeStaysTheSame()
        {
            SkipStone stone = Throw();
            StoneState then = At(stone, 0.5);

            stone.FlyTo(world, Thrown + 1.5);

            Assert.AreEqual((then.X, then.Y, then.Skips), (At(stone, 0.5).X, At(stone, 0.5).Y, At(stone, 0.5).Skips));
        }

        [TestCase(BlockShape.Full)]
        [TestCase(BlockShape.Half)]
        public void AWallTurnsItRoundAndCounts(BlockShape step)
        {
            Put(9, 1, step);
            SkipStone stone = Throw();

            // It skips at x = 5 and 7.8, and meets the side at 9 before it comes down again.
            StoneState before = At(stone, 0.45), after = At(stone, 0.65);

            Assert.IsFalse(before.Turned);
            Assert.IsTrue(after.Turned);
            Assert.Less(after.X, before.X + 1);
            Assert.Less(At(stone, 0.8).X, after.X);
            Assert.GreaterOrEqual(after.Skips, 3);
        }

        [Test]
        public void ACeilingTurnsItDownAndCounts()
        {
            SkipStone stone = Throw(2f, 3f, 1f, 1f);
            for (int x = 0; x < 60; x++)
                Put(x, 4);

            // Up at 9.9 a second it meets the ceiling after about 0.1 s.
            StoneState state = At(stone, 0.16);

            Assert.AreEqual((1, true), (state.Skips, state.Turned));
            Assert.Less(state.Y, 3.9f);
            Assert.Less(At(stone, 0.2).Y, state.Y);
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void OnASlopeItHopsAlongTheSlope(int way)
        {
            // Up to the right, or the same to the left.
            for (int i = 0; i < 8; i++)
            {
                int column = way > 0 ? 8 + i : 51 - i;
                Put(column, 1 + i, way > 0 ? BlockShape.RisesRight : BlockShape.RisesLeft);
                for (int y = 1; y < 1 + i; y++)
                    Put(column, y);
            }
            SkipStone stone = Throw(way > 0 ? 2f : 58f, 2f, way);

            StoneState early = At(stone, 0.75), late = At(stone, 0.95);

            Assert.IsFalse(late.Turned);
            Assert.AreEqual(2.8f * way, late.X - early.X, 0.2f);
            Assert.AreEqual(2.8f, late.Y - early.Y, 0.3f);
        }

        [Test]
        public void ItHopsOnAPlatformFromAboveAndFliesUpThroughIt()
        {
            for (int x = 0; x < 60; x++)
                Put(x, 2, BlockShape.Platform);

            // Upwards from below the board, at height 3: through it, and then down on to it.
            SkipStone stone = Throw(2f, 2f, 1f, 1.2f);
            Assert.AreEqual((0, true), (At(stone, 0.27).Skips, At(stone, 0.27).Y > 3.3f));
            StoneState down = At(stone, 1.0);

            Assert.GreaterOrEqual(down.Skips, 1);
            Assert.Greater(down.Y, 3f, "It hops on the board.");
        }

        [Test]
        public void ABoardItDoesNotGetAboveNeverStopsIt()
        {
            for (int x = 0; x < 60; x++)
                Put(x, 2, BlockShape.Platform);
            // It rises to 2.97, within its own size of the board at 3, and falls again.
            SkipStone stone = Throw(2f, 2.32f, 1f, 0.6f);

            Assert.AreEqual(0, At(stone, 0.3).Skips);
        }

        [Test]
        public void OnHalfBlocksItHopsHalfABlockUp()
        {
            for (int x = 0; x < 60; x++)
                Put(x, 1, BlockShape.Half);

            StoneState state = At(Throw(2f, 2.5f), 0.31);

            Assert.AreEqual((1, false), (state.Skips, state.Turned));
            Assert.AreEqual(1.8f, state.Y, 0.02f);
        }

        [Test]
        public void ASlopingCeilingTurnsItDownToo()
        {
            for (int x = 0; x < 60; x++)
                Put(x, 4, BlockShape.CeilingRisesRight);
            SkipStone stone = Throw(2f, 3f, 1f, 1f);

            StoneState state = At(stone, 0.2);

            Assert.IsTrue(state.Turned);
            Assert.Less(At(stone, 0.3).Y, state.Y);
        }

        [Test]
        public void ABatThatWasInTimeBringsItBackOnAPcWhereItHadBroken()
        {
            SkipStone stone = Throw();
            stone.FlyTo(world, Thrown + 2.5);
            Assert.Less(stone.EndsAt, Thrown + 2);

            stone.Bat(world, Ben, 20f, 1.3f, 1f, 0f, false, Thrown + 1.8, 7);

            Assert.AreEqual(double.PositiveInfinity, stone.EndsAt);
        }

        [Test]
        public void ItIsGone3SecondsAfterItsLastBatToo()
        {
            world = new World(60, 400);
            SkipStone stone = Throw(2f, 390f);
            stone.Bat(world, Ben, 4f, 380f, 1f, 0f, false, Thrown + 2, 0);

            stone.FlyTo(world, Thrown + 10);

            Assert.AreEqual(Thrown + 5, stone.EndsAt, 1e-9);
        }

        [TestCase(1f, false)]
        [TestCase(1f, true)]
        [TestCase(-1f, false)]
        [TestCase(-1f, true)]
        public void ThrownStraightUpOrDownItGoesTheWayYouFaced(float dirY, bool facesLeft)
        {
            SkipStone stone = Throw(30f, 2f, 0f, dirY, facesLeft);

            float x = At(stone, 1.2).X;

            Assert.AreEqual(facesLeft, x < 30f);
            Assert.AreNotEqual(30f, x);
        }

        [Test]
        public void InADeepHoleItIsGone3SecondsAfterItsLastTouch()
        {
            world = new World(60, 400);
            SkipStone stone = Throw(2f, 390f);

            stone.FlyTo(world, Thrown + 2.9);
            Assert.AreEqual(double.PositiveInfinity, stone.EndsAt);
            stone.FlyTo(world, Thrown + 10);

            Assert.AreEqual(Thrown + 3, stone.EndsAt, 1e-9);
            Assert.AreEqual(At(stone, 3).Y, At(stone, 9).Y);
        }

        [Test]
        public void ThrownInsideABlockItEndsAtOnce()
        {
            Put(2, 2);
            SkipStone stone = Throw(2.5f, 2.5f);

            stone.FlyTo(world, Thrown + 1);

            Assert.AreEqual(Thrown, stone.EndsAt, 0.01);
        }

        [Test]
        public void BattedIntoABlockItWedgesAndEnds()
        {
            SkipStone stone = Throw();

            stone.Bat(world, Ben, 10.5f, 0.5f, 1f, 0f, false, Thrown + 0.5, 0);
            stone.FlyTo(world, Thrown + 1);

            Assert.AreEqual(Thrown + 0.5, stone.EndsAt, 1e-6);
        }

        [Test]
        public void TheFirstCorrectionAfterTheStoneIsGoneLeavesItWhereItEnded([Values] bool wedged)
        {
            SkipStone stone = Throw();
            double leaves = Thrown + 0.5;
            int skips = wedged ? 0 : SkipStone.MostSkips;
            stone.Bat(world, Ben, 10.5f, wedged ? 0.5f : 2f, 1, 0, false, leaves, skips);
            double later = leaves + SkipStone.Idle + 1;
            StoneState last = stone.At(world, later);
            double ended = stone.EndsAt;
            Assert.Less(ended, later);

            var correction = new StoneBat(Ben, 10.5f, 1.5f, 1, 0, false, leaves, skips);
            Assert.IsFalse(stone.CorrectBat(1, correction));
            Assert.AreEqual(ended, stone.EndsAt);
            Assert.AreEqual(last, stone.At(world, later));
        }

        [Test]
        public void AnOldAnswerCannotSpendTheNextFlightsCorrection()
        {
            SkipStone stone = Throw();
            double first = Thrown + 0.5, second = first + 0.2;
            stone.Bat(world, Ben, 10, 2, 1, 0, false, first, 0);
            stone.Bat(world, Ben, 14, 2, -1, 0, true, second, 0);
            StoneState before = stone.At(world, second + 0.05);
            Assert.IsFalse(stone.CorrectBat(1, new StoneBat(Ben, 9, 2, 1, 0, false, first, 0)));
            Assert.AreEqual(before, stone.At(world, second + 0.05));

            var right = new StoneBat(Ben, 13, 2, -1, 0, true, second, 0);
            Assert.IsTrue(stone.CorrectBat(2, right));
            Assert.AreEqual(13f, stone.At(world, second).X);
            Assert.IsFalse(stone.CorrectBat(2, right));
            Assert.AreEqual(2, stone.Flight);
        }

        [Test]
        public void EachBatIsAQuarterFasterTo28AndTheCountGoesOn()
        {
            SkipStone stone = Throw();
            var speeds = new float[6];

            for (int bat = 0; bat < 6; bat++)
            {
                speeds[bat] = stone.Speed;
                stone.Bat(world, Ben, 5f, 2f, 1f, 0f, false, Thrown + 0.3 * (bat + 1), 4);
            }

            CollectionAssert.AreEqual(new[] { 14f, 17.5f, 21.875f, 27.34375f, 28f, 28f }, speeds);
            Assert.AreEqual((6, Ben, Anna), (stone.Flight, stone.Owner, stone.OwnerOf(0)));
            Assert.AreEqual(4, At(stone, 1.85).Skips);
        }

        [Test]
        public void ABatHoldsItAndThenItFliesWhereTheBatterAims()
        {
            SkipStone stone = Throw();
            StoneState touched = At(stone, 0.4);

            stone.Bat(world, Ben, touched.X, touched.Y, -1f, 1f, false, Thrown + 0.5, touched.Skips);

            Assert.AreEqual((Thrown + 0.5, Thrown + 0.4), (stone.LeftAt(1), stone.TouchedAt(1)));
            Assert.AreEqual((touched.X, touched.Y), (At(stone, 0.45).X, At(stone, 0.45).Y));
            Assert.AreEqual(touched.X - 17.5f * 0.7071f * 0.1f, At(stone, 0.6).X, 0.05f);
            Assert.Greater(At(stone, 0.6).Y, touched.Y);
            Assert.IsFalse(At(stone, 0.6).Turned);
        }

        [Test]
        public void ABattedStoneDoesNotBreakAtTheNinthButLasts18SecondsAfterTheBat()
        {
            SkipStone stone = Throw();
            stone.Bat(world, Ben, 4f, 2f, 1f, 0f, false, Thrown + 0.2, 8);

            stone.FlyTo(world, Thrown + 1);
            Assert.AreEqual(double.PositiveInfinity, stone.EndsAt);
            Assert.Greater(At(stone, 1).Skips, 9);
            Assert.AreEqual(22, SkipStone.Damage(At(stone, 1).Skips));
            stone.FlyTo(world, Thrown + 5);

            Assert.AreEqual(Thrown + 2, stone.EndsAt, 1e-9);
        }

        [Test]
        public void ANinthSkipLaterThanThatEndsItThen()
        {
            world = new World(60, 400);
            for (int x = 0; x < 60; x++)
                Put(x, 0);
            SkipStone stone = Throw();
            // Batted high up, with eight skips: it comes down 2.4 s later.
            stone.Bat(world, Ben, 4f, 116f, 1f, 0f, false, Thrown + 0.2, 8);

            stone.FlyTo(world, Thrown + 5);

            Assert.AreEqual(Thrown + 0.2 + 2.396, stone.EndsAt, 0.02);
        }

        [Test]
        public void OnlyTheNineSkipsThrowsAStoneAndItIsNoShot()
        {
            Assert.Throws<ArgumentException>(() =>
                new SkipStone(new Blow(Anna, 1, ItemKind.Springbow, ItemKind.Springbow, 0, 0, 1, 0, 0)));
            Assert.Throws<ArgumentException>(() =>
                new Shot(new Blow(Anna, 1, ItemKind.NineSkips, ItemKind.NineSkips, 0, 0, 1, 0, 0)));
        }
    }
}
