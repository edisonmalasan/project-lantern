using System;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>Still Coming and its balls, held to docs/sandbox/first-lands-mobs.md (#85).</summary>
    public sealed class StillComingTests
    {
        private const double Start = 100;
        private static readonly BallSize[] Sizes = { BallSize.Small, BallSize.Middle, BallSize.Large };

        private static Mob Its => Mob.Of(MobKind.StillComing);

        // It stands on the floor of a Hall with its middle at 20 and looks to the right, so its front is at 21.
        private static readonly Body There = new Body(20, 1.95f, 2, 1.9f);

        // Somebody as large as a player's hit box, with their feet on the floor or so high over it.
        private static Body Someone(float x, float feet = 0) => new Body(x, 1.4f + feet, 0.8f, 0.8f);

        private static string Sheet => Sheets.Read("docs/sandbox/first-lands-mobs.md");

        private static float[] Said(string pattern)
        {
            Match match = Regex.Match(Sheet, pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return match.Groups.Cast<Group>().Skip(1)
                .Select(group => float.Parse(group.Value, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        }

        // ---- The sheet

        [Test]
        public void ItsLineInTheTable()
        {
            string[] row = Sheets.Table(Sheet, "## The numbers").Single(line => line[1] == "Still Coming");

            Assert.AreEqual(row[0], $"{(int)MobKind.StillComing}");
            Assert.AreEqual(("Still Coming", 2, MobMoves.Walks), (Its.Name, Its.Stage, Its.Moves));
            Assert.AreEqual(row[4], $"{Its.Health} ({Its.Hits})");
            Assert.AreEqual(row[5], string.Format("{0}, {1} or heavy {2}", Sizes.Select(size => (object)SnowBall.DamageOf(size)).ToArray()));
            Assert.AreEqual(row[6], FormattableString.Invariant($"{Its.Width} × {Its.Height}"));
            Assert.AreEqual(row[7], FormattableString.Invariant($"{Its.Speed}"));
            Assert.AreEqual(row[8], FormattableString.Invariant($"{Its.Warning}; heavy {RollingBalls.HeavyWarning:0.0}"));
            Assert.AreEqual(row[9], FormattableString.Invariant($"{Its.Rest:0.0}, empty"));
            Assert.AreEqual(row[10], FormattableString.Invariant($"{Its.Sight}"));
            Assert.AreEqual(row[11], FormattableString.Invariant($"Two balls, {Its.Attack.LastsFor} s apart, {Its.Attack.Far} far at {Its.Attack.Speed}"));
        }

        [Test]
        public void WhatItsEntrySays()
        {
            CollectionAssert.AreEqual(Said(@"\*\*up to (\d+) Blocks\*\* ([\d.]+) wide, (\d+) damage; \*\*up to (\d+)\*\* ([\d.]+) wide, (\d+); \*\*more\*\* ([\d.]+) wide, heavy (\d+)"),
                new[]
                {
                    RollingBalls.SmallTo, SnowBall.WideOf(BallSize.Small), SnowBall.DamageOf(BallSize.Small),
                    RollingBalls.MiddleTo, SnowBall.WideOf(BallSize.Middle), SnowBall.DamageOf(BallSize.Middle),
                    SnowBall.WideOf(BallSize.Large), SnowBall.DamageOf(BallSize.Large)
                });
            CollectionAssert.AreEqual(Said(@"A drop of (\d+) or more breaks the balls"), new[] { RollingBalls.BreaksFrom });
            CollectionAssert.AreEqual(Said(@"You are within (\d+) across, and a ball of that size would reach you: within its (\d+)"), new[] { RollingBalls.Near, Its.Attack.Far });
            CollectionAssert.AreEqual(Said(@"\*\*From then on (\d+) s\.\*\*"), new[] { (float)SnowBall.LiesFor });
            CollectionAssert.AreEqual(Said(@"at once if there is none within (\d+)\. At most (\d+) for each"), new[] { SnowBall.DeepestFall, WorldHost.MostBalls });
        }

        [Test]
        public void WhatItDrops()
        {
            var lines = MobDrops.LinesOf(MobKind.StillComing);
            float[] timber = Said(@"\| (\d) to (\d) timber\..*?Special: \*Snow Roller\*, 1 in (\d+)");
            CollectionAssert.AreEqual(new[] { ItemKind.None, ItemKind.Timber, ItemKind.Door, ItemKind.SnowRoller }, lines.Select(line => line.Item));
            Assert.AreEqual((timber[0], timber[1]), ((float)lines[1].Least, (float)lines[1].Most));
            Assert.AreEqual(timber[2], lines[3].Odds.B);
        }

        // ---- Its way

        // It goes so many Blocks to the right and back again, one in each step.
        private static void Walks(RollingBalls balls, int blocks, bool stands = true, bool slides = false)
        {
            balls.Moves(There, stands, slides);
            for (int i = 1; i <= blocks; i++)
                balls.Moves(new Body(20 + (i % 10 < 5 ? i % 10 : 10 - i % 10), There.Y, 2, 1.9f), stands, slides);
        }

        [TestCase(0, BallSize.Small)]
        [TestCase(4, BallSize.Small)]
        [TestCase(5, BallSize.Small)]
        [TestCase(6, BallSize.Middle)]
        [TestCase(14, BallSize.Middle)]
        [TestCase(15, BallSize.Middle)]
        [TestCase(16, BallSize.Large)]
        public void ItsBallsGrowWithItsWayToAndFroToo(int blocks, BallSize size)
        {
            var balls = new RollingBalls();
            Walks(balls, blocks);
            Assert.AreEqual(size, balls.Size);
        }

        [Test]
        public void InTheAirAndOnIceNothingCounts()
        {
            var balls = new RollingBalls();
            Walks(balls, 20, slides: true);
            Walks(balls, 20, stands: false);
            // Jumps of 3 that come down as high as they began.
            for (int jump = 0; jump < 8; jump++)
            {
                balls.Moves(new Body(20 + 3 * jump, There.Y, 2, 1.9f), stands: true);
                balls.Moves(new Body(21.5f + 3 * jump, There.Y + 2.2f, 2, 1.9f), stands: false);
            }
            Walks(balls, 1);
            Assert.AreEqual(BallSize.Small, balls.Size);
            balls = new RollingBalls();
            Walks(balls, 6, stands: true);
            Assert.AreEqual(BallSize.Middle, balls.Size);
        }

        // It jumps so high and comes down so much deeper than it stood.
        [TestCase(0, 1, BallSize.Large)]
        [TestCase(2.2f, 0, BallSize.Large)]
        [TestCase(1.5f, 1, BallSize.Large)]
        [TestCase(0, 2, BallSize.Small)]
        [TestCase(1, 6, BallSize.Small)]
        public void ADropOfTwoBreaksThem(float jump, float drop, BallSize size)
        {
            var balls = new RollingBalls();
            Walks(balls, 20);
            balls.Moves(new Body(20, There.Y + jump, 2, 1.9f), stands: false);
            Assert.AreEqual(BallSize.Large, balls.Size, "Not before it lands.");
            balls.Moves(new Body(20, There.Y - drop, 2, 1.9f), stands: true);
            Assert.AreEqual(size, balls.Size);
        }

        // ---- When it throws

        private static RollingBalls Rolled(BallSize size)
        {
            var balls = new RollingBalls();
            Walks(balls, size == BallSize.Small ? 4 : size == BallSize.Middle ? 14 : 16);
            Assert.AreEqual(size, balls.Size);
            return balls;
        }

        [Test]
        public void OnFlatGroundEachSizeHitsWhoeverStandsStillNineAway([ValueSource(nameof(Sizes))] BallSize size, [Values] bool right)
        {
            World world = Hall(60);
            Body player = Someone(right ? 29 : 11);
            var balls = Rolled(size);
            Assert.IsTrue(balls.Start(world, There, player));
            (float x, float y) = RollingBalls.Front(There, right);
            Assert.AreEqual((right ? 21f : 19f, There.Y), (x, y));
            (float aimX, float aimY) = balls.Aim(size);
            SnowBall ball = SnowBall.Thrown(world, size, x, y, aimX, aimY, Start);

            Assert.AreEqual(player.X, ball.ToX, 0.01f, "It gets there.");
            Assert.IsTrue(ball.Hurts(player, Start, ball.Falls));
            Assert.AreEqual(1 + SnowBall.WideOf(size) / 2, ball.LiesY, 0.001f);
        }

        [Test]
        public void ItThrowsNoFurther() => Assert.IsFalse(Rolled(BallSize.Small).Start(Hall(60), There, Someone(29.1f)));

        [Test]
        public void ItThrowsNotAtWhoIsTooFarUp()
        {
            Assert.IsTrue(Rolled(BallSize.Small).Start(Hall(60, 40), There, Someone(24, feet: 9)));
            Assert.IsFalse(Rolled(BallSize.Small).Start(Hall(60, 40), There, Someone(24, feet: 11)));
        }

        // A Block that leaves room for the small one under it.
        [TestCase(BallSize.Small, true)]
        [TestCase(BallSize.Middle, false)]
        [TestCase(BallSize.Large, false)]
        public void TheWayMustBeFreeForABallOfThatSize(BallSize size, bool begins)
        {
            World world = Hall(60);
            world[new Spot(25, 2)] = new Block(BlockKind.Stone);
            RollingBalls balls = Rolled(size);
            Assert.AreEqual(begins, balls.Start(world, There, Someone(29)));
            Assert.AreEqual(begins ? AttackPhase.Warning : AttackPhase.Ready, balls.Phase);
        }

        [Test]
        public void WhatIsBehindItIsNotInTheWay([Values] bool right)
        {
            World world = Hall(60);
            for (int y = 1; y < 6; y++)
                world[new Spot(right ? 18 : 21, y)] = new Block(BlockKind.Stone);
            Assert.IsTrue(Rolled(BallSize.Small).Start(world, There, Someone(right ? 25 : 15)));
        }

        [Test]
        public void OneWithoutAFlightIsWhereItLeftTheHand()
        {
            SnowBall ball = SnowBall.Thrown(Hall(60), BallSize.Small, 10, 5, 10, 5, Start);
            Assert.AreEqual(ball.At, ball.Falls);
            foreach (double before in new[] { 0.1, 0 })
                Assert.AreEqual((10f, 5f), ball.MiddleAt(Start - before), "A Guest's clock may be a little behind.");
        }

        [Test]
        public void WhoeverStandsAtAWallIsNoSafer([ValueSource(nameof(Sizes))] BallSize size)
        {
            World world = Hall(60);
            for (int y = 1; y < 6; y++)
                world[new Spot(29, y)] = new Block(BlockKind.Stone);
            Assert.IsTrue(Rolled(size).Start(world, There, Someone(28.6f)));
            Assert.IsFalse(Rolled(size).Start(world, There, Someone(29.0f + 1.4f)), "Behind it.");
        }

        // ---- Two throws

        [TestCase(BallSize.Small, 0.8)]
        [TestCase(BallSize.Middle, 0.8)]
        [TestCase(BallSize.Large, 1.0)]
        public void OneThenTheOtherThenItIsEmpty(BallSize size, double warning)
        {
            RollingBalls balls = Rolled(size);
            Assert.IsTrue(balls.Start(Hall(60), There, Someone(25)));
            Assert.IsFalse(balls.Start(Hall(60), There, Someone(25)), "It does already.");
            Assert.AreEqual((0, size), (balls.Passes(warning - 0.05), balls.Size));
            Assert.AreEqual((1, size, AttackPhase.Danger), (balls.Passes(0.1), balls.Size, balls.Phase));
            Assert.AreEqual(0, balls.Passes(0.3));
            Assert.AreEqual((1, BallSize.None, AttackPhase.Rest), (balls.Passes(0.1), balls.Size, balls.Phase));
            Assert.AreEqual((0, BallSize.None), (balls.Passes(1.9), balls.Size));
            Assert.AreEqual((0, BallSize.Small, AttackPhase.Ready), (balls.Passes(0.1), balls.Size, balls.Phase), "It begins again.");
        }

        [Test]
        public void ALongStepThrowsBoth()
        {
            RollingBalls balls = Rolled(BallSize.Large);
            balls.Start(Hall(60), There, Someone(25));
            Assert.AreEqual(2, balls.Passes(1.5));
            Assert.AreEqual(BallSize.None, balls.Size);
        }

        [Test]
        public void StoppedInTheWarningItKeepsThemAndStoppedAfterTheFirstThrowItBeginsAgain()
        {
            RollingBalls balls = Rolled(BallSize.Large);
            balls.Start(Hall(60), There, Someone(25));
            balls.Passes(0.5);
            balls.Stop();
            Assert.AreEqual((0, BallSize.Large, AttackPhase.Ready), (balls.Passes(3), balls.Size, balls.Phase));

            balls.Start(Hall(60), There, Someone(25));
            Assert.AreEqual(1, balls.Passes(1.1));
            balls.Stop();
            Assert.AreEqual((0, BallSize.Small, AttackPhase.Ready), (balls.Passes(3), balls.Size, balls.Phase));
        }

        [Test]
        public void ItThrowsWhereItLastSawThem()
        {
            World world = Hall(60);
            for (int y = 1; y < 6; y++)
                world[new Spot(26, y)] = new Block(BlockKind.Stone);
            var balls = new RollingBalls();
            Assert.Throws<InvalidOperationException>(() => balls.Aim(BallSize.Small));
            balls.Start(world, There, Someone(24));
            balls.Sees(world, There, Someone(25));
            balls.Sees(world, There, Someone(28));
            Assert.AreEqual(25, balls.Aim(BallSize.Small).X);
            balls.Sees(world, There, Someone(23));
            Assert.AreEqual(23, balls.Aim(BallSize.Small).X);
        }

        [TestCase(BallSize.Small, 1.4f)]
        [TestCase(BallSize.Middle, 1.52f)]
        [TestCase(BallSize.Large, 1.82f)]
        public void ItAimsAtTheirMiddleButNotLowerThanHalfABall(BallSize size, float height) =>
            Assert.AreEqual(height, RollingBalls.Aim(size, Someone(25)).Y, 0.001f);

        // ---- A ball

        // Level, 5 over the floor, from 10 to the right.
        private static SnowBall Level(World world, float far, BallSize size = BallSize.Middle)
        {
            (float x, float y) = SnowBall.Furthest(10, 6, 10 + far, 6);
            return SnowBall.Thrown(world, size, 10, 6, x, y, Start);
        }

        private static void IsAt(float x, float y, SnowBall ball, double after)
        {
            (float nowX, float nowY) = ball.MiddleAt(Start + after);
            Assert.AreEqual(x, nowX, 0.01f);
            Assert.AreEqual(y, nowY, 0.01f);
        }

        [Test]
        public void ItFliesStraightFallsAndLiesForItsTime()
        {
            SnowBall ball = Level(Hall(60), 8);
            IsAt(10, 6, ball, -1);
            IsAt(14, 6, ball, 0.4);
            IsAt(18, 6, ball, 0.8);
            IsAt(18, 4.8f, ball, 0.9);
            // Its middle comes to rest half a Block over the floor.
            Assert.AreEqual(4.5 / SnowBall.FallSpeed, ball.Lies - ball.Falls, 1e-4);
            IsAt(18, 1.5f, ball, 3);
            Assert.AreEqual(10, ball.Until - ball.Lies, 1e-9);
        }

        [Test]
        public void ItFliesNoFurtherThanTen()
        {
            Assert.AreEqual(20, Level(Hall(60), 30).ToX, 0.001f);
            (float x, float y) = SnowBall.Furthest(10, 10, 40, 50);
            Assert.AreEqual((16f, 18f), (x, y));
        }

        [Test]
        public void ItHurtsOnItsWayAndNoLonger()
        {
            SnowBall ball = Level(Hall(60), 8);
            Body near = new Body(14, 6, 0.8f, 0.8f), end = new Body(18, 6, 0.8f, 0.8f), under = new Body(18, 4, 0.8f, 0.8f);
            Assert.IsFalse(ball.Hurts(near, Start - 1, Start + 0.3));
            Assert.IsTrue(ball.Hurts(near, Start + 0.3, Start + 0.4));
            Assert.IsTrue(ball.Hurts(near, Start, Start + 5), "All of its way in one step.");
            Assert.IsFalse(ball.Hurts(near, Start + 0.55, Start + 5));
            Assert.IsTrue(ball.Hurts(end, Start + 0.7, Start + 1), "It flew on through the first.");
            Assert.IsFalse(ball.Hurts(end, Start + 0.81, Start + 1), "Now it falls.");
            Assert.IsFalse(ball.Hurts(under, Start, Start + 9));
            Assert.IsFalse(ball.Hurts(new Body(10, 6, 0.8f, 0.8f), Start - 2, Start - 1), "Not before it is thrown.");
            Assert.IsTrue(ball.Hurts(near, Start + 0.4, Start + 0.4));
        }

        [Test]
        public void TheFirstSolidBlockEndsItsFlightAndAPlatformDoesNot()
        {
            World world = Hall(60);
            world[new Spot(13, 5)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.AreEqual(18, Level(world, 8).ToX);
            world[new Spot(16, 6)] = new Block(BlockKind.Stone);
            Assert.AreEqual(15.5f, Level(world, 8).ToX, 0.01f);
            Assert.AreEqual(15.2f, Level(world, 8, BallSize.Large).ToX, 0.01f);
        }

        [Test]
        public void ItLiesOnTheFirstThingThatCarriesFeet()
        {
            World world = Hall(60);
            world[new Spot(18, 2)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.AreEqual(3.3f, Level(world, 8.4f, BallSize.Small).LiesY, 0.001f);
            Assert.AreEqual(1.3f, Level(world, 7.6f, BallSize.Small).LiesY, 0.001f, "Beside it.");
            Assert.AreEqual(3.8f, Level(world, 7.6f, BallSize.Large).LiesY, 0.001f, "The large one is too wide for that.");
            Assert.AreEqual(3.8f, Level(world, 9.4f, BallSize.Large).LiesY, 0.001f, "On this side too.");
        }

        private static SnowBall? Later(SnowBall ball, World world, double after) => ball.Now(world, 18, 6, Start + after);

        [Test]
        public void WithTheSameBlocksItStaysAsItIs()
        {
            World world = Hall(60);
            SnowBall ball = Level(world, 8);
            foreach (double after in new[] { 0, 0.4, 0.79, 0.85, 1.1, 5, 11 })
                Assert.AreEqual(ball, Later(ball, world, after), $"after {after}");
            Assert.IsNull(Later(ball, world, 11.2), "Its time is over.");
        }

        [Test]
        public void ABlockPutInItsWayStopsItAndOneBehindItDoesNot()
        {
            World world = Hall(60);
            SnowBall ball = Level(world, 8);
            world[new Spot(12, 6)] = new Block(BlockKind.Stone);
            Assert.AreEqual(ball, Later(ball, world, 0.4));
            world[new Spot(12, 6)] = default;
            world[new Spot(16, 6)] = new Block(BlockKind.Stone);
            SnowBall stopped = Later(ball, world, 0.4).Value;
            Assert.AreEqual(15.5f, stopped.ToX, 0.01f);
            world[new Spot(16, 6)] = default;
            Assert.AreEqual(ball, Later(stopped, world, 0.4), "It was dug away in time.");
        }

        [Test]
        public void ItFallsOnWhatIsThereAndGoesWhenThatGoes()
        {
            World world = Hall(60);
            var shelf = new Spot(18, 2);
            SnowBall ball = Level(world, 8);
            world[shelf] = new Block(BlockKind.Stone);
            SnowBall higher = Later(ball, world, 0.85).Value;
            Assert.AreEqual(3.5f, higher.LiesY, 0.001f, "Put under it while it falls.");
            Assert.AreEqual(higher, Later(higher, world, 5));
            world[shelf] = default;
            Assert.AreEqual(1.5f, Later(higher, world, 0.85).Value.LiesY, 0.001f, "Dug away while it falls.");
            Assert.IsNull(Later(higher, world, 5), "Dug away under it.");
        }

        [TestCase(20.8f, true)]
        [TestCase(21.8f, false)]
        public void WithoutGroundWithinTwentyItIsGoneAfterItsFlight(float height, bool lies)
        {
            World world = Hall(60, 40);
            SnowBall ball = SnowBall.Thrown(world, BallSize.Small, 10, height, 18, height, Start);
            Assert.IsNotNull(ball.Now(world, 18, height, Start + 0.5));
            Assert.AreEqual(lies, ball.Now(world, 18, height, Start + 0.9) != null);
        }

        [Test]
        public void OneStandsOnItAsOnAPlatform([ValueSource(nameof(Sizes))] BallSize size)
        {
            SnowBall ball = Level(Hall(60), 8, size);
            float wide = SnowBall.WideOf(size);
            Body On(float across = 0, float up = 0) => new Body(18 + across, 1 + wide + 0.4f + up, 0.8f, 0.8f);
            double lies = ball.Lies + 1;

            Assert.IsTrue(ball.Carries(On(), lies));
            Assert.IsTrue(ball.Carries(On(across: (wide + 0.8f) / 2 - 0.01f), lies), "With one foot.");
            Assert.IsFalse(ball.Carries(On(across: (wide + 0.8f) / 2 + 0.01f), lies));
            Assert.IsFalse(ball.Carries(On(up: 0.1f), lies));
            Assert.IsFalse(ball.Carries(On(up: -0.1f), lies), "One walks through it.");
            Assert.IsFalse(ball.Carries(On(), ball.Lies - 0.01), "Not while it falls.");
            Assert.IsFalse(ball.Carries(On(), ball.Until));
        }

        // ---- Its hollow front

        [TestCase(MobAct.Rests, 21, true, 20)]
        [TestCase(MobAct.Rests, 19, true, 10)]
        [TestCase(MobAct.Rests, 19, false, 20)]
        [TestCase(MobAct.Rests, 21, false, 10)]
        [TestCase(MobAct.Warns, 21, true, 10)]
        public void WhileItIsEmptyItsFrontTakesDouble(MobAct act, float from, bool facesRight, int damage)
        {
            MobState it = new MobState(MobKind.StillComing, 20, 2, facesRight).Doing(act, 5);
            Assert.AreEqual(damage, it.DamageFrom(10, from));
            Assert.AreEqual(10, it.DamageFrom(10, null), "From nowhere.");
        }

        [Test]
        public void AnotherMobThatRestsHasNoHollowFront()
        {
            MobState ram = new MobState(MobKind.HillRam, 20, 2, true).Doing(MobAct.Rests, 5);
            Assert.AreEqual((10, 15), (ram.DamageFrom(10, 21), ram.DamageFrom(10, 19)));
        }
    }
}
