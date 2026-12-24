using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Slam and Sweep of Old Hush over steps, slopes, holes and what players built. His floor is at 11.</summary>
    public sealed class HushAttackTests
    {
        private static readonly HushHall Hall = HushPlace.Hall;
        private const float Close = 0.001f;

        // ---- The ground there is

        [Test]
        public void OnFlatGroundASlamIsAsToday()
        {
            HushSlam slam = SlamAt(HushPlace.Built(), 30);

            Assert.AreEqual(11, slam.LandsOn);
            Assert.AreEqual(0.85f, slam.Lands, Close);
            Assert.AreEqual((28.95f, 31.05f), Ends(slam.Column));
            Assert.IsTrue(slam.Column.All(strip => strip.BottomLeft == 11 && strip.BottomRight == 11));
            Assert.AreEqual(20.55f, slam.Column.Max(strip => strip.TopLeft), Close);
            Assert.AreEqual((16f, 29.1f), Ends(slam.WayOf(0)));
            Assert.AreEqual((30.9f, 44f), Ends(slam.WayOf(1)));
            Assert.IsTrue(slam.WayOf(0).Concat(slam.WayOf(1)).All(strip => strip.BottomLeft == 11 && strip.TopRight == 11.5f));
            Assert.AreEqual(0.85f + 1.6f, slam.Length, Close);
            Assert.AreEqual(Hush.SlamWarning, slam.Warning);
        }

        [Test]
        public void ASlamAtTheWallLastsUntilItsFarWaveIsThere()
        {
            HushSlam slam = SlamAt(HushPlace.Built(), 0);

            Assert.AreEqual(17.2f, slam.Rim(slam.Lands).X, Close);
            Assert.AreEqual(0.85f + 26.8f / 11, slam.Length, Close);
            Assert.IsEmpty(slam.WayOf(0));
            Assert.IsEmpty(slam.Wave(0, slam.Lands));
        }

        [Test]
        public void AWaveClimbsAStepAndComesDownAgain()
        {
            HushSlam slam = SlamAt(HushPlace.Built().Natural(35, 11).Natural(36, 11).Natural(36, 12), 30);

            CollectionAssert.AreEqual(new[] { 11f, 12, 13, 11 }, new[] { 34, 35, 36, 37 }.Select(x => GroundAt(slam, 1, x)));
        }

        [Test]
        public void AWaveFollowsASlope()
        {
            World world = HushPlace.Built().Natural(35, 11, BlockShape.RisesRight).Natural(36, 11).Natural(36, 12, BlockShape.RisesRight)
                .Natural(37, 11).Natural(37, 12).Natural(38, 11).Natural(38, 12, BlockShape.RisesLeft).Natural(39, 11, BlockShape.RisesLeft);
            HushSlam slam = SlamAt(world, 30);

            foreach ((float x, float ground) in new[] { (35f, 11f), (35.5f, 11.5f), (36.5f, 12.5f), (37.5f, 13f), (38.5f, 12.5f), (39.5f, 11.5f), (40.5f, 11f) })
            {
                DangerStrip strip = slam.WayOf(1).Last(one => one.Left <= x);
                Assert.AreEqual(ground, strip.BottomAt(x), Close, $"at {x}");
                Assert.AreEqual(ground + 0.5f, strip.TopAt(x), Close, $"at {x}");
            }
        }

        // The same hill for the wave that runs left.
        [Test]
        public void TheLeftWaveFollowsASlopeToo()
        {
            World world = HushPlace.Built().Natural(25, 11, BlockShape.RisesLeft).Natural(24, 11).Natural(23, 11, BlockShape.RisesRight).Natural(20, 11, BlockShape.Half);
            HushSlam slam = SlamAt(world, 30);

            foreach ((float x, float ground) in new[] { (26.5f, 11f), (25.5f, 11.5f), (24.5f, 12f), (23.25f, 11.25f), (21.5f, 11f), (20.5f, 11.5f), (19.5f, 11f) })
                Assert.AreEqual(ground, slam.WayOf(0).Single(one => one.Left < x && one.Right > x).BottomAt(x), Close, $"at {x}");
        }

        // The slope leads up onto the Block that hangs there, not under it.
        [TestCase(0, 25, 24, BlockShape.RisesLeft)]
        [TestCase(1, 34, 35, BlockShape.RisesRight)]
        public void AWaveGoesOnFromTheUpperEndOfASlope(int side, int slope, int next, BlockShape shape)
        {
            HushSlam slam = SlamAt(HushPlace.Built().Natural(slope, 11, shape).Natural(next, 12), 30);

            Assert.AreEqual(13, GroundAt(slam, side, next));
        }

        [Test]
        public void AWaveRunsDownIntoAHoleAndOutAgain()
        {
            HushSlam slam = SlamAt(HushPlace.Built().Hole(35, 3).Hole(36, 1), 30);

            CollectionAssert.AreEqual(new[] { 11f, 8, 10, 11 }, new[] { 34, 35, 36, 37 }.Select(x => GroundAt(slam, 1, x)));
        }

        [Test]
        public void APlatformIsNoGroundForAWave()
        {
            HushSlam slam = SlamAt(HushPlace.Built().Placed(41, 11, BlockShape.Platform), 30);

            Assert.AreEqual((30.9f, 44f), Ends(slam.WayOf(1)));
            Assert.IsTrue(slam.WayOf(1).All(strip => strip.BottomLeft == 11), "the hall's own, and one on the floor");
        }

        [Test]
        public void AWaveClimbsAWallSomebodyBuiltAndBreaksNothing()
        {
            World world = HushPlace.Built();
            for (int y = 11; y < 16; y++)
                world.Placed(35, y);
            HushSlam slam = SlamAt(world, 30);

            Assert.AreEqual(16, GroundAt(slam, 1, 35));
            Assert.AreEqual(11, GroundAt(slam, 1, 36));
            Assert.IsEmpty(slam.Shattered(world, 0, slam.Length));
        }

        [Test]
        public void OnlyAWallUpToTheCeilingEndsAWave()
        {
            World world = HushPlace.Built();
            for (int y = 11; y < 23; y++)
                world.Placed(35, y);
            Assert.AreEqual((30.9f, 44f), Ends(SlamAt(world, 30).WayOf(1)), "one row is open");

            world.Placed(35, 23);

            Assert.AreEqual((30.9f, 35f), Ends(SlamAt(world, 30).WayOf(1)));
        }

        // On his way to the strike he breaks rows 16 to 19 of it, and a wave goes through there.
        [Test]
        public void AWallHeHasFlownThroughDoesNotEndAWave()
        {
            World world = Wall(HushPlace.Built(), 25);

            var slam = new HushSlam(world, Hall, 20, 34);

            Assert.AreEqual(16, GroundAt(slam, 0, 25));
            Assert.AreEqual((16f, 33.1f), Ends(slam.WayOf(0)));
        }

        [Test]
        public void AWaveRunsOnWhatIsLeftWhenHeLands([ValueSource(nameof(Seeds))] int seed)
        {
            var random = new Random(seed);
            World world = Wall(Wall(Wild(random), random.Next(16, 44)), random.Next(16, 44));
            float from = random.Next(18, 42), target = random.Next(18, 42);
            var slam = new HushSlam(world, Hall, from, target);

            foreach (Spot spot in slam.Shattered(world, 0, slam.Lands))
                world[spot] = world[spot].Dug();

            var after = new HushSlam(world, Hall, from, target);
            CollectionAssert.AreEqual(after.WayOf(0), slam.WayOf(0));
            CollectionAssert.AreEqual(after.WayOf(1), slam.WayOf(1));
        }

        // ---- A trench does not save anybody

        [Test]
        public void ASlamCrushesWhoIsInAHoleUnderHim()
        {
            HushSlam slam = SlamAt(HushPlace.Built().Hole(30, 4), 30);

            Assert.AreEqual(11, slam.LandsOn, "he lies on its edges");
            Body below = HushPlace.Standing(30.5f, 7);
            Assert.IsTrue(Meets(slam.Warned, below));
            Assert.IsFalse(Meets(slam.Hurting(slam.Lands - 0.001f), below));
            Assert.IsTrue(Meets(slam.Hurting(slam.Lands), below));
        }

        [Test]
        public void AHoleAsWideAsHeLetsHimFallIntoIt()
        {
            World world = HushPlace.Built();
            for (int x = 28; x < 32; x++)
                world.Hole(x, 2);
            HushSlam slam = SlamAt(world, 30);

            Assert.AreEqual(9, slam.LandsOn);
            Assert.AreEqual(9.4f, slam.Rim(slam.Lands + 0.5f).Y, Close);
            Assert.AreEqual(9, GroundAt(slam, 1, 31));
            Assert.AreEqual(11, GroundAt(slam, 1, 32));
        }

        [Test]
        public void HeLandsOnTheHighestGroundUnderHim()
        {
            HushSlam slam = SlamAt(HushPlace.Built().Natural(29, 11, BlockShape.Half), 30);

            Assert.AreEqual(11.5f, slam.LandsOn);
        }

        [Test]
        public void ASweepHurtsInAHoleToo()
        {
            HushSweep sweep = new HushSweep(HushPlace.Built().Hole(30, 4), Hall, 30, true, false);
            Body below = HushPlace.Standing(30.5f, 7);

            Assert.IsTrue(Meets(sweep.Warned, below));
            Assert.IsTrue(Meets(sweep.Hurting(Hush.SweepWarning + 12.8f / 20), below));
        }

        // ---- What is warned is what hurts

        private static IEnumerable<int> Seeds => Enumerable.Range(1, 40);

        [Test]
        public void WhatHurtsWasWarnedAndWhatIsWarnedHurts([ValueSource(nameof(Seeds))] int seed)
        {
            var random = new Random(seed);
            World world = Wild(random);
            HushAttack attack = seed % 4 == 0
                ? (HushAttack)new HushSweep(world, Hall, 30, seed % 8 == 0, seed % 16 < 8)
                : SlamAt(world, 14 + 32 * (float)random.NextDouble());

            // The middle of every piece, if it is wide enough to have one.
            var toHurt = attack.Warned.Where(strip => strip.Right - strip.Left > 0.1f && Middle(strip).High > 0.05f).ToList();
            Assert.IsNotEmpty(toHurt);
            for (float time = 0; time <= attack.Length; time += 1 / 240f)
            {
                List<DangerStrip> now = attack.Hurting(time).ToList();
                if (time < attack.Warning)
                    Assert.IsEmpty(now, "It hurts before the warning is over.");
                foreach (DangerStrip strip in now)
                    Assert.IsTrue(attack.Warned.Any(warned => Covers(warned, strip)), $"{Text(strip)} at {time} was not warned.");
                toHurt.RemoveAll(strip => Meets(now, Point(strip)));
            }
            Assert.IsEmpty(toHurt.Select(Text), "Warned, and never hurts.");
        }

        // What somebody builds or breaks after the warning began changes nothing of it.
        [Test]
        public void AnAttackDoesNotChangeOnceItIsWarned()
        {
            World world = HushPlace.Built();
            HushSlam slam = SlamAt(world, 30);
            List<DangerStrip> before = slam.Warned.ToList();

            world.Placed(35, 11).Placed(30, 11).Natural(29, 11);

            CollectionAssert.AreEqual(before, slam.Warned);
            CollectionAssert.AreEqual(new[] { new Spot(30, 11) }, slam.Shattered(world, 0, slam.Length));
            Assert.AreEqual(11.4f, slam.Rim(slam.Lands).Y, Close);
        }

        // ---- When he hurts

        [Test]
        public void OnlyTheFallCrushes()
        {
            HushSlam slam = SlamAt(HushPlace.Built(), 30);
            Body under = HushPlace.Standing(30, 11), above = new Body(30, 15, 0.6f, 0.8f);

            Assert.IsFalse(Meets(slam.Hurting(0.699f), above));
            Assert.IsFalse(Meets(slam.Hurting(0.71f), above), "he is still higher");
            Assert.IsFalse(Meets(slam.Hurting(0.71f), under));
            Assert.IsTrue(Meets(slam.Hurting(0.82f), above));
            Assert.IsTrue(Meets(slam.Hurting(0.85f), under));
            Assert.IsTrue(Meets(slam.Hurting(0.89f), under));
            Assert.IsFalse(Meets(slam.Hurting(0.91f), under), "he is stuck");
            Assert.IsFalse(Meets(slam.Hurting(0.86f), new Body(30, 15, 0.6f, 0.8f)), "over him");
        }

        [Test]
        public void TheWavesRunFromHisEdgesToTheWalls()
        {
            HushSlam slam = SlamAt(HushPlace.Built(), 30);

            Assert.IsEmpty(slam.Wave(1, 0.849f));
            Assert.AreEqual((30.9f, 31.5f), Rounded(Ends(slam.Wave(1, slam.Lands))));
            Assert.AreEqual((28.5f, 29.1f), Rounded(Ends(slam.Wave(0, slam.Lands))));
            Assert.AreEqual((36.4f, 37f), Rounded(Ends(slam.Wave(1, slam.Lands + 0.5f))));
            Assert.AreEqual((23f, 23.6f), Rounded(Ends(slam.Wave(0, slam.Lands + 0.5f))));
            Assert.IsEmpty(slam.Wave(1, slam.Lands + 12.81f / 11));
            Assert.IsTrue(Meets(slam.Hurting(slam.Lands + 0.5f), HushPlace.Standing(36.7f, 11)));
            Assert.IsFalse(Meets(slam.Hurting(slam.Lands + 0.5f), HushPlace.Standing(36.7f, 11.55f)), "a small jump");
        }

        [Test]
        public void AGhostsShoveReachesTheWaveThatRanPast()
        {
            HushSlam slam = SlamAt(HushPlace.Built().Hole(37, 4), 30);
            float at = slam.Lands + 6.3f / 11;

            Assert.IsTrue(slam.PassedBy(1, 37.5f, 8, 1, at - 0.05f, at + 0.05f), "down in the hole");
            Assert.IsTrue(slam.PassedBy(1, 37.5f, 8, 1, at - 0.4f, at + 0.4f), "it came and went between two looks");
            Assert.IsFalse(slam.PassedBy(1, 39.5f, 8, 1, at - 0.01f, at + 0.01f), "beside it, too far away");
            Assert.IsFalse(slam.PassedBy(1, 37.5f, 11.2f, 1, at - 0.01f, at + 0.01f), "far over it");
            Assert.IsFalse(slam.PassedBy(0, 37.5f, 8, 1, at - 0.05f, at + 0.05f), "the other one");
            Assert.IsFalse(slam.PassedBy(1, 37.5f, 8, 1, 0, slam.Lands + 0.1f), "not there yet");
            Assert.IsFalse(slam.PassedBy(1, 37.5f, 8, 1, at + 0.5f, at + 0.6f), "gone");
            Assert.IsFalse(slam.PassedBy(1, 31, 11, 1, 0, slam.Lands - 0.01f), "not born");
            Assert.IsTrue(slam.PassedBy(1, 31, 11, 1, 0, slam.Lands));
        }

        [Test]
        public void HeMovesAsToday()
        {
            HushSlam slam = new HushSlam(HushPlace.Built(), Hall, 20, 30);
            var sweep = new HushSweep(HushPlace.Built(), Hall, 20, true, false);

            Assert.AreEqual((20f, 16f), slam.Rim(0));
            Assert.AreEqual((27.84f, 16.75f), Rounded(slam.Rim(0.35f), 2), "faster to the side than up");
            Assert.AreEqual((30f, 17.5f), Rounded(slam.Rim(0.7f)));
            Assert.AreEqual((30f, 15.975f), Rounded(slam.Rim(0.775f), 3));
            Assert.AreEqual((30f, 11.4f), Rounded(slam.Rim(0.85f)));
            Assert.AreEqual((30f, 11.4f), Rounded(slam.Rim(2.05f)));
            Assert.AreEqual((30f, 13.7f), Rounded(slam.Rim(2.25f)));
            Assert.AreEqual((30f, 16f), Rounded(slam.Rim(2.45f)));
            Assert.AreEqual((20f, 16f), sweep.Rim(0));
            Assert.AreEqual((17.64f, 16f), Rounded(sweep.Rim(0.3f), 2));
            Assert.AreEqual((17.2f, 13.55f), Rounded(sweep.Rim(0.45f), 2));
            Assert.AreEqual((17.2f, 11.1f), Rounded(sweep.Rim(0.6f)));
            Assert.AreEqual((30f, 11.1f), Rounded(sweep.Rim(0.6f + 12.8f / 20)));
            Assert.AreEqual((42.8f, 16f), Rounded(sweep.Rim(sweep.Length)));
        }

        [Test]
        public void ASweepCrossesTheHallAndReachesThreeBlocksUp()
        {
            var right = new HushSweep(HushPlace.Built(), Hall, 30, true, false);
            var left = new HushSweep(HushPlace.Built(), Hall, 30, false, false);

            Assert.AreEqual((16.15f, 43.85f), Rounded(Ends(right.Warned), 2));
            Assert.IsTrue(right.Warned.All(strip => strip.BottomLeft == 11 && Math.Abs(strip.TopLeft - 14.15f) < Close));
            Assert.AreEqual((16.15f, 18.25f), Rounded(Ends(right.Hurting(0.6f)), 2));
            Assert.AreEqual((41.75f, 43.85f), Rounded(Ends(left.Hurting(0.6f)), 2));
            Assert.IsEmpty(right.Hurting(0.59f));
            Assert.IsEmpty(right.Hurting(0.6f + 25.61f / 20));
            Assert.AreEqual(0.6f + 25.6f / 20 + 0.4f, right.Length, Close);
        }

        [Test]
        public void WithoutTheClapperASweepIsFaster()
        {
            var sweep = new HushSweep(HushPlace.Built(), Hall, 30, true, true);

            Assert.AreEqual(0.6f + 25.6f / 24 + 0.4f, sweep.Length, Close);
            Assert.AreEqual(30, sweep.Rim(0.6f + 12.8f / 24).X, Close);
        }

        // ---- What breaks

        [Test]
        public void ASweepShattersEveryPlacedBlockItReachesAndLeavesTheRest()
        {
            World world = HushPlace.Built().Natural(26, 11).Placed(33, 11, BlockShape.Half).Placed(34, 12, BlockShape.Platform)
                .Placed(35, 13, BlockShape.RisesLeft);
            for (int y = 11; y < 20; y++)
                world.Placed(30, y);
            var sweep = new HushSweep(world, Hall, 30, true, false);
            // On his way down he passes the higher ones where he hangs; here he comes from the side.
            var fromTheSide = new HushSweep(world, Hall, 17.2f, true, false);

            CollectionAssert.AreEquivalent(new[] { 11, 12, 13, 14 }.Select(y => new Spot(30, y))
                .Concat(new[] { new Spot(33, 11), new Spot(34, 12), new Spot(35, 13) }), fromTheSide.Shattered(world, 0, sweep.Length));
            CollectionAssert.IsSupersetOf(sweep.Shattered(world, 0, sweep.Length), new[] { new Spot(30, 16), new Spot(30, 19) });
        }

        [Test]
        public void AWallBreaksWhenHeIsThereAndNotBefore()
        {
            World world = HushPlace.Built().Placed(30, 11);
            var sweep = new HushSweep(world, Hall, 17.2f, true, false);
            // His edge is at 30 when he has gone 11.75 from 17.2, less the 1.05 he reaches before him.
            float there = Hush.SweepWarning + (30 - 17.2f - 1.05f) / 20;

            Assert.IsEmpty(sweep.Shattered(world, 0, there - 0.005f));
            CollectionAssert.AreEqual(new[] { new Spot(30, 11) }, sweep.Shattered(world, there - 0.005f, there + 0.005f));
            Assert.IsEmpty(sweep.Shattered(world, there + 3.2f / 20, sweep.Length));
            // A look so short that only its last moment finds it.
            CollectionAssert.AreEqual(new[] { new Spot(30, 11) }, sweep.Shattered(world, there - 0.002f, there + 0.003f));
        }

        [Test]
        public void ASlamGoesDownThroughAllThatWasLaidOnHisFloor()
        {
            World world = HushPlace.Built();
            for (int x = 20; x < 40; x++)
                world.Placed(x, 11).Placed(x, 12, BlockShape.Half).Placed(x, 14, BlockShape.Platform);
            HushSlam slam = SlamAt(world, 30);

            Assert.AreEqual(11, slam.LandsOn);
            CollectionAssert.AreEquivalent(from x in new[] { 28, 29, 30, 31 } from y in new[] { 11, 12, 14 } select new Spot(x, y),
                slam.Shattered(world, 0, slam.Length));
            // The wave starts in the hole and climbs out of it.
            Assert.AreEqual(11, GroundAt(slam, 1, 31));
            Assert.AreEqual(12.5f, GroundAt(slam, 1, 32));
            Assert.AreEqual(11, GroundAt(slam, 1, 40));
        }

        // He reaches 0.01 into the one at 27.
        [Test]
        public void ABlockHeOnlyBrushesStays()
        {
            World world = HushPlace.Built().Placed(27, 11).Placed(28, 11);
            HushSlam slam = SlamAt(world, 29.04f);

            CollectionAssert.AreEqual(new[] { new Spot(28, 11) }, slam.Shattered(world, 0, slam.Length));
        }

        // They are none of the players', so they stay.
        [Test]
        public void TheHallsOwnPlatformsStay()
        {
            World world = HushPlace.Built();
            HushSlam slam = SlamAt(world, 22);
            var sweep = new HushSweep(world, Hall, 30, true, false);

            Assert.IsEmpty(slam.Shattered(world, 0, slam.Length));
            Assert.IsEmpty(sweep.Shattered(world, 0, sweep.Length));
        }

        [Test]
        public void OnHisWayToTheStrikeHeBreaksWhatIsInIt()
        {
            World world = HushPlace.Built().Placed(25, 17).Placed(25, 22);
            var slam = new HushSlam(world, Hall, 20, 30);

            CollectionAssert.AreEqual(new[] { new Spot(25, 17) }, slam.Shattered(world, 0, Hush.SlamWarning));
        }

        // The fall is the fastest move: nothing in it may be passed over between two looks of the Host.
        [Test]
        public void NothingUnderHimIsPassedOverHoweverSeldomTheHostLooks([Values(0.004f, 0.02f, 0.1f, 5f)] float every)
        {
            World world = HushPlace.Built().Hole(30, 3).Placed(30, 8);
            for (int y = 11; y < 20; y++)
                world.Placed(30, y);
            HushSlam slam = SlamAt(world, 30);

            var broken = new List<Spot>();
            for (float time = 0; time < slam.Length; time += every)
                foreach (Spot spot in slam.Shattered(world, time, time + every))
                {
                    broken.Add(spot);
                    world[spot] = world[spot].Dug();
                }

            CollectionAssert.AreEquivalent(Enumerable.Range(11, 9).Append(8).Select(y => new Spot(30, y)), broken);
        }

        // ---- Helpers

        private static HushSlam SlamAt(World world, float x) => new HushSlam(world, Hall, x, x);

        /// <summary>Somebody closed the hall here, from its floor to its ceiling.</summary>
        private static World Wall(World world, int x)
        {
            for (int y = 11; y <= 23; y++)
                world.Placed(x, y);
            return world;
        }

        /// <summary>Steps, slopes, holes and buildings all over the hall.</summary>
        private static World Wild(Random random)
        {
            World world = HushPlace.Built();
            for (int x = 16; x < 44; x++)
                switch (random.Next(8))
                {
                    case 0: world.Hole(x, random.Next(1, 5)); break;
                    case 1: world.Natural(x, 11, (BlockShape)random.Next(0, 6)); break;
                    case 2: world.Natural(x, 11).Natural(x, 12, (BlockShape)random.Next(0, 6)); break;
                    case 3: world.Placed(x, 11, (BlockShape)random.Next(0, 7)); break;
                    case 4: world.Placed(x, 11).Placed(x, 12).Placed(x, 13 + random.Next(6)); break;
                }
            return world;
        }

        private static bool Meets(IEnumerable<DangerStrip> strips, Body body) => strips.Any(strip => strip.Meets(body));

        private static (float Left, float Right) Ends(IEnumerable<DangerStrip> strips) =>
            Rounded((strips.Min(strip => strip.Left), strips.Max(strip => strip.Right)), 3);

        private static (float, float) Rounded((float A, float B) pair, int digits = 1) =>
            ((float)Math.Round(pair.A, digits), (float)Math.Round(pair.B, digits));

        /// <summary>Where the wave runs in this column.</summary>
        private static float GroundAt(HushSlam slam, int side, int x) =>
            slam.WayOf(side).Single(strip => strip.Left < x + 0.5f && strip.Right > x + 0.5f).BottomAt(x + 0.5f);

        private static (float X, float Y, float High) Middle(DangerStrip strip)
        {
            float x = (strip.Left + strip.Right) / 2, low = strip.BottomAt(x), high = strip.TopAt(x);
            return (x, (low + high) / 2, high - low);
        }

        private static Body Point(DangerStrip strip) => new Body(Middle(strip).X, Middle(strip).Y, 0.01f, 0.01f);

        private static bool Covers(DangerStrip warned, DangerStrip strip) =>
            strip.Left >= warned.Left - Close && strip.Right <= warned.Right + Close
            && new[] { strip.Left, strip.Right }.All(x => strip.BottomAt(x) >= warned.BottomAt(x) - Close && strip.TopAt(x) <= warned.TopAt(x) + Close);

        private static string Text(DangerStrip strip) =>
            $"{strip.Left} to {strip.Right}, from {strip.BottomLeft}/{strip.BottomRight} up to {strip.TopLeft}/{strip.TopRight}";
    }
}
