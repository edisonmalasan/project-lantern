using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // docs/sandbox/weapons-by-step.md, "Sleepy Bells, exactly", without messages.
    public class SleepyBellsTests
    {
        private const int Anna = 1, Mob = 7, Other = 8;
        private const double Tick = 1.0 / 60;

        private World world;
        private SleepyBells bells;
        private Body anna;
        private double now;
        private readonly List<(int Enemy, Body Body)> enemies = new List<(int, Body)>();
        // Of each hit: from which column the bell fell, and in which it hit.
        private readonly List<(float From, float At)> columns = new List<(float, float)>();
        private readonly List<(int Enemy, int Damage, double At)> hits = new List<(int, int, double)>();

        // The feet of everybody are on row 1. A ceiling over all of it, so many Blocks above Anna's head, if any.
        private void Hall(float? ceiling = 5)
        {
            world = Drawing.Hall(80, 30);
            anna = new Body(30.5f, 1.4f, 0.8f, 0.8f);
            if (ceiling is float up)
                for (int x = 0; x < 80; x++)
                    world[new Spot(x, 1 + (int)up)] = new Block(BlockKind.Stone);
            bells = new WeaponHost().Bells.Call(Anna);
            enemies.Clear();
            hits.Clear();
            columns.Clear();
            now = 100;
        }

        [SetUp]
        public void UnderACeiling() => Hall();

        private static Body Small(float x, float y = 1.4f) => new Body(x, y, 0.8f, 0.8f);

        private void Play(double seconds, Action everyTick = null, bool stands = true, double step = Tick)
        {
            for (double end = now + seconds; now < end - 1e-6;)
            {
                double dt = Math.Min(step, end - now);
                now += dt;
                foreach (BellHit hit in bells.Step(world, anna, stands, enemies.ToArray(), now, dt))
                {
                    hits.Add((hit.Enemy, hit.Damage, now));
                    columns.Add((hit.FromX, hit.X));
                    Assert.IsTrue(bells.Bells.Any(bell => bell.Mood == BellMood.Returns && (bell.X, bell.Y).Equals((hit.X, hit.Y))), "it says where the bell was");
                }
                everyTick?.Invoke();
            }
        }

        private BellMood[] Moods => bells.Bells.Select(bell => bell.Mood).ToArray();

        // ---- The sheet

        private static string Row(string starts) => Sheets.Read("docs/sandbox/weapons-by-step.md").Split('\n').Single(line => line.StartsWith(starts));

        private static float[] Says(string pattern)
        {
            string sheet = Sheets.Read("docs/sandbox/weapons-by-step.md");
            string own = sheet.Substring(sheet.IndexOf("#### Sleepy Bells, exactly", StringComparison.Ordinal));
            own = own.Substring(0, own.IndexOf("**Tests:**", StringComparison.Ordinal)).Replace("*", "");
            Match match = Regex.Match(own, pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return match.Groups.Cast<Group>().Skip(1)
                .Select(group => float.Parse(group.Value, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        }

        [Test]
        public void TheirNumbersAreTheSheets()
        {
            string[] row = Row("| 43 | **Sleepy Bells** | Flock 2").Split('|').Select(cell => cell.Trim()).ToArray();
            Assert.AreEqual("8", row[8]);
            Assert.AreEqual(8, SleepyBells.Damage);
            CollectionAssert.AreEqual(Says("one ([0-9]+) to each side"), new[] { SleepyBells.Apart });
            CollectionAssert.AreEqual(Says("up to ([0-9]+) Blocks up for the first underside"), new[] { SleepyBells.Ceiling });
            CollectionAssert.AreEqual(Says("floats ([0-9]+) above your head.* for ([0-9]+) damage instead of ([0-9]+)"),
                new[] { SleepyBells.FloatsAbove, SleepyBells.FloatingDamage, SleepyBells.Damage });
            CollectionAssert.AreEqual(Says("hangs more than ([0-9.]+) from where it should.* ([0-9]+) a second"),
                new[] { SleepyBells.Follows, SleepyBells.GlideSpeed });
            CollectionAssert.AreEqual(Says("first Block and ([0-9]+) at most, and no more than ([0-9.]+) to the side"),
                new[] { SleepyBells.Sees, SleepyBells.Bends });
            CollectionAssert.AreEqual(Says("wakes for ([0-9.]+) s, then falls ([0-9]+) a second and bends towards its target by up to ([0-9.]+)\\."),
                new[] { (float)SleepyBells.Wakes, SleepyBells.FallSpeed, SleepyBells.Bends });
            CollectionAssert.AreEqual(Says("([0-9.]+) s later it hangs again\\. From one waking to the next at least ([0-9]+) s"),
                new[] { (float)SleepyBells.HangsAgain, (float)SleepyBells.WakesEvery });
            CollectionAssert.AreEqual(Says("comes within ([0-9.]+) of a hanging bell"), new[] { SleepyBells.RingNear });
            CollectionAssert.AreEqual(Says("bend up to ([0-9]+) to the side"), new[] { SleepyBells.BendsRung });
            CollectionAssert.AreEqual(Says("Once in ([0-9]+) s for each three"), new[] { (float)SleepyBells.RingsEvery });
        }

        // ---- Where they hang

        [Test]
        public void OneHangsOverYouAndOneTwoToEachSide()
        {
            Play(Tick);
            CollectionAssert.AreEqual(new[] { 30.5f, 28.5f, 32.5f }, bells.Bells.Select(bell => bell.X));
            foreach (SleepyBell bell in bells.Bells)
            {
                Assert.AreEqual(6 - SleepyBells.Radius, bell.Y, 0.01f, "right under row 6");
                Assert.AreEqual((BellMood.Hangs, false), (bell.Mood, bell.Floats));
            }
        }

        [TestCase(12, false)]
        [TestCase(13, true)]
        public void ACeilingTwelveUpWillDoAndThirteenWillNot(int up, bool floats)
        {
            Hall(null);
            // The head is at 2 exactly.
            anna = Small(30.5f, 1.6f);
            for (int x = 0; x < 80; x++)
                world[new Spot(x, 2 + up)] = new Block(BlockKind.Stone);
            Play(Tick);
            Assert.AreEqual(floats, bells.Bells[0].Floats);
            Assert.AreEqual(floats ? 2 + SleepyBells.FloatsAbove : 14 - SleepyBells.Radius, bells.Bells[0].Y, 0.01f);
        }

        [Test]
        public void ACeilingThatYourHeadTouchesIsOneToo()
        {
            anna = Small(30.5f, 5.6f);
            Play(Tick);
            Assert.IsTrue(bells.Bells.All(bell => !bell.Floats && Math.Abs(bell.Y - (6 - SleepyBells.Radius)) < 0.01f));
        }

        [Test]
        public void ATunnelWithAHoleInItsRoofHasOneThatFloatsAndTwoThatHang()
        {
            world[new Spot(30, 6)] = default;
            Play(Tick);
            CollectionAssert.AreEqual(new[] { true, false, false }, bells.Bells.Select(bell => bell.Floats));
        }

        [Test]
        public void PlatformsAreNoCeiling()
        {
            for (int x = 0; x < 80; x++)
                world[new Spot(x, 3)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Play(Tick);
            Assert.AreEqual(6 - SleepyBells.Radius, bells.Bells[0].Y, 0.01f);
        }

        [Test]
        public void TheTopOfTheWorldIsNoCeiling()
        {
            Hall(null);
            anna = Small(30.5f, 25);
            Play(Tick);
            Assert.IsTrue(bells.Bells.All(bell => bell.Floats));
        }

        [Test]
        public void ABellBesideYouInTheRockHasNoCeilingAndSeesNobody()
        {
            for (int y = 1; y < 6; y++)
                world[new Spot(32, y)] = new Block(BlockKind.Stone);
            enemies.Add((Mob, Small(33.5f)));
            Play(3);
            Assert.IsTrue(bells.Bells[2].Floats);
            Assert.AreEqual(BellMood.Hangs, bells.Bells[2].Mood);
            CollectionAssert.IsEmpty(hits);
        }

        // ---- Coming along

        [Test]
        public void TheyStayWhereTheyAreForASmallStepAndGlideAfterALargerOne()
        {
            Play(Tick);
            anna = Small(31.9f);
            Play(1);
            Assert.AreEqual(30.5f, bells.Bells[0].X);
            anna = Small(33.5f);
            Play(0.1);
            Assert.AreEqual((BellMood.Glides, 31.7f), (bells.Bells[0].Mood, (float)Math.Round(bells.Bells[0].X, 3)), "12 a second");
            Play(0.2);
            Assert.AreEqual((BellMood.Hangs, 33.5f), (bells.Bells[0].Mood, bells.Bells[0].X));
        }

        [Test]
        public void TheyGlideStraightThroughBlocks()
        {
            Play(Tick);
            for (int y = 1; y < 6; y++)
                world[new Spot(34, y)] = new Block(BlockKind.Stone);
            anna = Small(38.5f);
            Play(1);
            Assert.AreEqual((BellMood.Hangs, 38.5f), (bells.Bells[0].Mood, bells.Bells[0].X));
        }

        [Test]
        public void WhereTheCeilingIsDugAwayTheyLookForAnother()
        {
            Play(Tick);
            for (int x = 0; x < 80; x++)
                world[new Spot(x, 6)] = default;
            for (int x = 0; x < 80; x++)
                world[new Spot(x, 10)] = new Block(BlockKind.Stone);
            Play(1);
            Assert.IsTrue(bells.Bells.All(bell => Math.Abs(bell.Y - (10 - SleepyBells.Radius)) < 0.01f && !bell.Floats));
        }

        [Test]
        public void ABlockPutWhereItHangsSendsItOff()
        {
            Play(Tick);
            world[new Spot(30, 5)] = new Block(BlockKind.Stone);
            Play(0.5);
            Assert.AreEqual(5 - SleepyBells.Radius, bells.Bells[0].Y, 0.01f);
        }

        [Test]
        public void WhereAGlideEndsItSaysAtOnceWhetherItHasACeiling([Values] bool toACeiling)
        {
            Hall(null);
            for (int x = 0; x < 80; x++)
                if (x < 40 != toACeiling)
                    world[new Spot(x, 6)] = new Block(BlockKind.Stone);
            Play(Tick);
            Assert.IsTrue(bells.Bells.All(bell => bell.Floats == toACeiling));
            anna = Small(50.5f);
            int there = 0;
            Play(3, () =>
            {
                foreach (SleepyBell bell in bells.Bells.Where(bell => bell.Mood == BellMood.Hangs && bell.X > 45))
                {
                    there++;
                    Assert.AreEqual(!toACeiling, bell.Floats, $"at {bell.X}");
                }
            });
            Assert.Greater(there, 0);
        }

        // A ceiling over the columns before this one, and none from there on.
        private void Roof(int until)
        {
            Hall(null);
            for (int x = 0; x < until; x++)
                world[new Spot(x, 6)] = new Block(BlockKind.Stone);
        }

        [Test]
        public void ItIsAsHappyAsWhereItHangsAndNotAsWhereItsPlayerStands([Values] bool floats)
        {
            Roof(31);
            anna = Small(floats ? 31.5f : 30.5f);
            Play(Tick);
            Assert.AreEqual(floats, bells.Bells[0].Floats);
            float was = bells.Bells[0].X;
            // One step to the other side of the edge: it stays.
            anna = Small(floats ? 30.5f : 31.5f);
            Play(1);
            Assert.AreEqual((BellMood.Hangs, was, floats), (Moods[0], bells.Bells[0].X, bells.Bells[0].Floats));
            OneBelow(was);
            Play(0.3, () => Assert.AreEqual(floats, bells.Bells[0].Floats));
            Assert.AreEqual(BellMood.Wakes, Moods[0]);
            Play(0.7);
            Assert.AreEqual((Mob, floats ? SleepyBells.FloatingDamage : SleepyBells.Damage), (hits[0].Enemy, hits[0].Damage));
        }

        [Test]
        public void OneThatHasWokenFallsAsHappyAsItHung([Values] bool floats)
        {
            Roof(35);
            anna = Small(floats ? 45.5f : 25.5f);
            Play(Tick);
            OneBelow(anna.X);
            Play(0.1);
            Assert.AreEqual(BellMood.Wakes, Moods[0]);
            anna = Small(floats ? 25.5f : 45.5f);
            Play(0.6);
            Assert.AreEqual(floats ? SleepyBells.FloatingDamage : SleepyBells.Damage, hits[0].Damage);
        }

        [Test]
        public void WhereItsOwnCeilingIsDugAwayItLooksForAnotherHoweverNear([Values] bool another)
        {
            Play(Tick);
            world[new Spot(30, 6)] = default;
            if (another)
                world[new Spot(30, 7)] = new Block(BlockKind.Stone);
            Play(0.5);
            Assert.AreEqual((BellMood.Hangs, !another), (Moods[0], bells.Bells[0].Floats));
            Assert.AreEqual(another ? 7 - SleepyBells.Radius : 1.8f + SleepyBells.FloatsAbove, bells.Bells[0].Y, 0.01f);
        }

        [Test]
        public void OneThatFloatsHangsUnderTheBlockThatIsPutOverIt()
        {
            Hall(null);
            Play(Tick);
            world[new Spot(30, 6)] = new Block(BlockKind.Stone);
            Play(0.5);
            Assert.AreEqual((BellMood.Hangs, false), (Moods[0], bells.Bells[0].Floats));
            Assert.AreEqual(6 - SleepyBells.Radius, bells.Bells[0].Y, 0.01f);
            Assert.IsTrue(bells.Bells[1].Floats);
        }

        [Test]
        public void OneThatIsLeftFarBehindHangsAtItsPlaceAtOnce([Values] bool far)
        {
            Play(Tick);
            anna = Small(far ? 61.5f : 60f);
            var seen = new HashSet<BellMood>();
            Play(Tick, () => seen.UnionWith(Moods));
            Assert.AreEqual(far ? BellMood.Hangs : BellMood.Glides, seen.Single());
            Assert.AreEqual(far, bells.Bells[0].X == 61.5f);
            Play(4);
            Assert.AreEqual((BellMood.Hangs, anna.X), (bells.Bells[0].Mood, bells.Bells[0].X));
        }

        [Test]
        public void NoneDropsWhileItGlides()
        {
            enemies.Add((Mob, Small(30.5f)));
            var before = new Dictionary<int, BellMood>();
            Play(10, () =>
            {
                anna = Small(12 + (float)(now * 10 % 56));
                enemies[0] = (Mob, anna);
                for (int i = 0; i < bells.Bells.Count; i++)
                {
                    if (before.TryGetValue(i, out BellMood was) && was == BellMood.Glides)
                        Assert.That(bells.Bells[i].Mood, Is.EqualTo(BellMood.Glides).Or.EqualTo(BellMood.Hangs));
                    before[i] = bells.Bells[i].Mood;
                }
            });
            Assert.AreEqual(3, before.Count);
        }

        // ---- The drop

        // Only the middle one can see it.
        private void OneBelow(float x = 30.5f) => enemies.Add((Mob, Small(x)));

        [Test]
        public void ItWakesFallsHitsAndHangsAgain()
        {
            OneBelow();
            Play(0.3);
            Assert.AreEqual(BellMood.Wakes, Moods[0]);
            Assert.AreEqual(6 - SleepyBells.Radius, bells.Bells[0].Y, 0.01f, "still up there");
            Play(0.15);
            Assert.AreEqual(BellMood.Falls, Moods[0]);
            Play(0.3);
            Assert.AreEqual((Mob, SleepyBells.Damage), (hits.Single().Enemy, hits.Single().Damage));
            // 3.6 Blocks at 20 a second after 0.4 s.
            Assert.AreEqual(100.58, hits[0].At, 0.04);
            Assert.AreEqual(BellMood.Returns, Moods[0]);
            enemies.Clear();
            Play(1.1);
            Assert.AreEqual(BellMood.Returns, Moods[0]);
            Play(0.3);
            Assert.AreEqual((BellMood.Hangs, 30.5f), (Moods[0], bells.Bells[0].X));
            Assert.AreEqual(6 - SleepyBells.Radius, bells.Bells[0].Y, 0.01f);
        }

        [Test]
        public void FromOneWakingToTheNextItTakesTwoSeconds()
        {
            OneBelow();
            Play(10.2);
            Assert.AreEqual(5, hits.Count);
            for (int i = 1; i < hits.Count; i++)
                Assert.AreEqual(2, hits[i].At - hits[i - 1].At, 0.05);
        }

        [Test]
        public void HoweverLongAStepIsItDoesTheSame([Values(0.01, 0.05, 0.25)] double step)
        {
            OneBelow();
            Play(20.2, step: step);
            Assert.AreEqual(10, hits.Count);
        }

        [Test]
        public void AFloatingOneDoesFive()
        {
            Hall(null);
            OneBelow();
            Play(1);
            Assert.AreEqual((Mob, SleepyBells.FloatingDamage), (hits.Single().Enemy, hits.Single().Damage));
        }

        // A bell in rock from the floor up sees nobody.
        private void Rock(params int[] columns)
        {
            foreach (int x in columns)
                for (int y = 1; y < 7; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
        }

        // The middle one alone counts.
        private void OnlyTheMiddleOne() => Rock(28, 32);

        // It hangs at 30.5 as before, and its player stands so far to the side that a Block under it is not over their head.
        private void OnlyTheMiddleOneAndItsPlayerAside()
        {
            Play(Tick);
            anna = Small(31.9f);
            Rock(28, 29, 32, 33);
        }

        [TestCase(1.4f, true)]
        [TestCase(1.6f, false)]
        [TestCase(-1.4f, true)]
        [TestCase(-1.6f, false)]
        public void ItSeesOneAndAHalfToTheSide(float aside, bool sees)
        {
            Hall(null);
            OnlyTheMiddleOne();
            OneBelow(30.5f + aside);
            Play(1.5);
            Assert.AreEqual(sees ? 1 : 0, hits.Count);
        }

        [Test]
        public void ItSeesTwelveDownAndNoFurther([Values] bool far)
        {
            Hall(null);
            anna = Small(30.5f, 14.6f);
            // The bells float at 18.
            enemies.Add((Mob, Small(30.5f, far ? 5.9f : 6.1f)));
            Play(1.2);
            Assert.AreEqual(far ? 0 : 1, hits.Count);
        }

        [Test]
        public void ItBendsAfterOneThatWalks()
        {
            OneBelow(29.5f);
            // From its waking on a Block and a half further, and never out of its reach.
            Play(1, () => enemies[0] = (Mob, Small(29.5f + (float)Math.Min(1.5, (now - 100) * 3))));
            Assert.IsTrue(hits.Any(hit => hit.Enemy == Mob));
        }

        [Test]
        public void ItDoesNotFollowFurtherThanItBends()
        {
            Hall(null);
            anna = Small(30.5f, 14.6f);
            enemies.Add((Mob, Small(30.5f, 8)));
            Play(1.2, () =>
            {
                if (now > 100.41)
                    enemies[0] = (Mob, Small(33.5f, 8));
            });
            CollectionAssert.IsEmpty(hits);
        }

        [Test]
        public void ABlockUnderItHidesEverybodyAndAnotherStopsTheFall()
        {
            OnlyTheMiddleOneAndItsPlayerAside();
            world[new Spot(30, 4)] = new Block(BlockKind.Stone);
            enemies.Add((Mob, Small(30.5f)));
            enemies.Add((Other, Small(31.7f)));
            Play(3);
            CollectionAssert.IsEmpty(hits);
            Assert.AreEqual(BellMood.Hangs, Moods[0]);

            world[new Spot(30, 4)] = default;
            Play(0.42);
            Assert.AreEqual(BellMood.Falls, Moods[0]);
            world[new Spot(30, 3)] = new Block(BlockKind.Stone);
            Play(0.3);
            Assert.AreEqual(BellMood.Returns, Moods[0]);
            Assert.GreaterOrEqual(bells.Bells[0].Y, 4f);
            CollectionAssert.IsEmpty(hits);
        }

        [Test]
        public void ABlockOverYourHeadIsTheirNewCeiling()
        {
            Play(Tick);
            world[new Spot(30, 4)] = new Block(BlockKind.Stone);
            Play(1);
            Assert.AreEqual((BellMood.Hangs, false), (Moods[0], bells.Bells[0].Floats));
            Assert.AreEqual(4 - SleepyBells.Radius, bells.Bells[0].Y, 0.01f);
        }

        [Test]
        public void NobodyBelowTheFirstBlockUnderItIsSeenThoughItCouldSeePast()
        {
            OnlyTheMiddleOneAndItsPlayerAside();
            world[new Spot(30, 2)] = new Block(BlockKind.Stone);
            enemies.Add((Mob, Small(31.9f)));
            Play(1);
            Assert.AreEqual(BellMood.Hangs, Moods[0]);
            world[new Spot(30, 2)] = default;
            Play(1);
            Assert.AreEqual(1, hits.Count);
        }

        [Test]
        public void ABlockToTheSideHidesWhoeverStandsBehindIt()
        {
            OnlyTheMiddleOne();
            // Nothing is under the bell. The straight line to the Mob goes through this Block.
            world[new Spot(31, 3)] = new Block(BlockKind.Stone);
            enemies.Add((Mob, Small(31.5f)));
            Play(3, () => Assert.AreEqual(BellMood.Hangs, Moods[0]));
            world[new Spot(31, 3)] = default;
            Play(1);
            Assert.AreEqual(1, hits.Count);
            // It bent towards it on the way, and says where it came from.
            Assert.AreEqual(30.5f, columns[0].From);
            Assert.Greater(columns[0].At, 30.8f);
        }

        [Test]
        public void WhatIsAboveItIsLeftAlone()
        {
            Hall(null);
            enemies.Add((Mob, Small(30.5f, 8)));
            Play(1);
            Assert.AreEqual(BellMood.Hangs, Moods[0]);
        }

        [Test]
        public void ItFallsThroughPlatforms()
        {
            for (int x = 0; x < 80; x++)
                world[new Spot(x, 3)] = new Block(BlockKind.Timber, BlockShape.Platform);
            OneBelow();
            Play(1);
            Assert.AreEqual(1, hits.Count);
        }

        [Test]
        public void ItHitsTheFirstItMeetsAndOnlyThat()
        {
            OneBelow();
            enemies.Add((Other, Small(30.5f, 3.4f)));
            bells.Mark(Mob);
            Play(1);
            Assert.AreEqual((Other, 1), (hits[0].Enemy, hits.Count), "it was meant for the one below");
        }

        [Test]
        public void OfTwoItTouchesInOneStepItHitsTheUpperOne([Values(0.01, 0.0125, 0.015, 0.02)] double step, [Values] bool first)
        {
            enemies.Add((first ? Other : Mob, Small(30.5f, first ? 1.42f : 1.4f)));
            enemies.Add((first ? Mob : Other, Small(30.5f, first ? 1.4f : 1.42f)));
            Play(1, step: step);
            Assert.AreEqual(Other, hits.Single().Enemy);
        }

        [Test]
        public void TheNearestIsTakenButFirstTheOneItsPlayerHit([Values] bool marked)
        {
            Hall(null);
            OnlyTheMiddleOne();
            // Not one above the other: it falls beside the one it does not want.
            enemies.Add((Mob, Small(29.3f, 1.4f)));
            enemies.Add((Other, Small(31.6f, 2f)));
            if (marked)
                bells.Mark(Mob);
            Play(1);
            Assert.AreEqual(marked ? Mob : Other, hits.Single().Enemy);
        }

        [Test]
        public void ItDropsAlsoIfItsTargetIsGoneAndHitsNobody()
        {
            OneBelow();
            Play(0.42);
            enemies.Clear();
            Play(0.4);
            Assert.AreEqual(BellMood.Returns, Moods[0]);
            Assert.AreEqual(1 + 0.1f, bells.Bells[0].Y, 0.15f, "down to the floor");
            CollectionAssert.IsEmpty(hits);
        }

        // ---- While their player is a Ghost

        [Test]
        public void TheyWaitForAGhostWhereTheyAre()
        {
            Play(Tick);
            OneBelow();
            anna = Small(50.5f);
            Play(3, stands: false);
            CollectionAssert.IsEmpty(hits);
            Assert.IsTrue(bells.Bells.All(bell => bell.Mood == BellMood.Hangs));
            Assert.AreEqual(30.5f, bells.Bells[0].X);
            Play(3);
            Assert.AreEqual(50.5f, bells.Bells[0].X);
        }

        [Test]
        public void OneThatHasWokenDoesNotLetGoOnceTheyHaveFallen()
        {
            OneBelow();
            Play(0.2);
            Assert.AreEqual(BellMood.Wakes, Moods[0]);
            Play(1, stands: false);
            Assert.AreEqual(BellMood.Hangs, Moods[0]);
            CollectionAssert.IsEmpty(hits);
        }

        [Test]
        public void OneThatFallsWhenTheyFallComesDownAllTheSame()
        {
            OneBelow();
            Play(0.42);
            Play(3, stands: false);
            Assert.AreEqual(1, hits.Count);
            Assert.AreEqual(BellMood.Hangs, Moods[0]);
        }

        // ---- Ringing

        // Beside the middle bell, so that its body is so far from it, and further from the left one.
        private static Body Swinger(float gap) => new Body(30.5f - gap - 0.1f, 6 - SleepyBells.Radius, 0.2f, 0.8f);

        [Test]
        public void WhoeverSwingsByRingsAllThreeAndTheyDropAtOnce()
        {
            Play(Tick);
            for (int i = 0; i < 3; i++)
                enemies.Add((Mob + i, Small(28.5f + 2 * i)));
            Assert.IsFalse(bells.Ring(Swinger(0.7f), now));
            Assert.IsTrue(bells.Ring(Swinger(0.5f), now));
            CollectionAssert.AreEqual(Enumerable.Repeat(BellMood.Falls, 3), Moods);
            Play(0.3);
            CollectionAssert.AreEquivalent(new[] { Mob, Mob + 1, Mob + 2 }, hits.Select(hit => hit.Enemy));
        }

        [TestCase(3.9f, true)]
        [TestCase(4.6f, false)]
        public void RungItBendsFourToTheSide(float aside, bool reaches)
        {
            // Beyond the right bell, so that only that one can get there.
            Play(Tick);
            enemies.Add((Mob, Small(32.5f + aside)));
            bells.Ring(Swinger(0.1f), now);
            Play(0.5);
            Assert.AreEqual(reaches ? 1 : 0, hits.Count);
        }

        [Test]
        public void OnceInThreeSecondsAndWithNobodyThereTheyComeBack()
        {
            Play(Tick);
            Assert.IsTrue(bells.Ring(Swinger(0.1f), now));
            Assert.IsFalse(bells.Ring(Swinger(0.1f), now));
            Play(2);
            Assert.IsTrue(bells.Bells.All(bell => bell.Mood == BellMood.Hangs));
            Assert.IsFalse(bells.Ring(Swinger(0.1f), now), "2 s after");
            Play(1.1);
            Assert.IsTrue(bells.Ring(Swinger(0.1f), now));
        }

        [Test]
        public void ARungOneWakesAgainTwoSecondsLaterAtTheEarliest()
        {
            OneBelow();
            Play(0.1);
            bells.Ring(Swinger(0.1f), now);
            double rung = now;
            Play(3);
            Assert.AreEqual(4, hits.Count, "all three when they were rung, and the middle one again");
            // Waking 0.4 s and falling 0.18 s after those 2.
            Assert.AreEqual(rung + 2.58, hits[3].At, 0.06);
        }

        [Test]
        public void OneThatFallsAlreadyFallsOnWhenTheOthersAreRung()
        {
            OneBelow();
            Play(0.5);
            double since = bells.Bells[0].Since;
            Assert.AreEqual(BellMood.Falls, Moods[0]);
            Assert.IsTrue(bells.Ring(new Body(28.5f, 5.7f, 0.2f, 0.8f), now));
            Assert.AreEqual((BellMood.Falls, since), (Moods[0], bells.Bells[0].Since));
            CollectionAssert.AreEqual(new[] { BellMood.Falls, BellMood.Falls }, Moods.Skip(1));
        }

        [Test]
        public void ARungOneTakesWhoeverIsThereNow()
        {
            OnlyTheMiddleOne();
            OneBelow();
            Play(0.1);
            Assert.AreEqual(BellMood.Wakes, Moods[0]);
            enemies[0] = (Other, Small(31.9f));
            bells.Ring(Swinger(0.1f), now);
            Play(0.4);
            Assert.AreEqual(Other, hits.Single().Enemy);
        }

        [Test]
        public void NoneThatFallsOrGlidesCanBeRung()
        {
            Play(Tick);
            anna = Small(40.5f);
            Play(0.1);
            SleepyBell bell = bells.Bells[0];
            Assert.AreEqual(BellMood.Glides, bell.Mood);
            Assert.IsFalse(bells.Ring(new Body(bell.X, bell.Y, 0.8f, 0.8f), now));
        }
    }
}
