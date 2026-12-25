using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Icicle, held to docs/sandbox/weapons-by-step.md, and what it counts. The World's part is WorldMessagesTests'.</summary>
    public sealed class IcicleTests
    {
        // Everybody swings from here.
        private const float X = 30.5f, Y = 30.4f;
        private static readonly HitTarget Mob = HitTarget.Mob(1), Other = HitTarget.Mob(2);

        private World world;

        [SetUp]
        public void OpenAir() => world = new World(60, 60);

        private static Blow Blow(float dirX = 1, float dirY = 0, int strength = 1, bool onThread = false) =>
            new Blow(1, 1, ItemKind.Icicle, ItemKind.Icicle, X, Y, dirX, dirY, 0, strength, thread: onThread ? ThreadEnd.OnMob(9) : default);

        // A box whose middle is so far from the player's.
        private static Body At(float x, float y, float width = 0.8f, float height = 0.8f) => new Body(X + x, Y + y, width, height);

        private static string[] Row() => Sheets.Read("docs/sandbox/weapons-by-step.md").Split('\n').Single(line => line.Contains("| **Icicle** |"))
            .Trim().Trim('|').Split('|').Select(cell => cell.Trim()).ToArray();

        [Test]
        public void ItsNumbersAreTheSheets()
        {
            string[] row = Row();
            float Says(string pattern)
            {
                Match said = Regex.Match(row.Last(), pattern);
                Assert.IsTrue(said.Success, pattern);
                return float.Parse(said.Groups[1].Value, CultureInfo.InvariantCulture);
            }
            float Cell(int at) => float.Parse(row[at], CultureInfo.InvariantCulture);
            Weapon weapon = Weapon.Icicle;

            Assert.AreEqual((ItemKind.Icicle, WeaponClass.Steel, 2, 1), (weapon.Kind, weapon.Class, weapon.Strengths, weapon.Pieces));
            Assert.AreEqual((Cell(3), Cell(4), Cell(5)), ((float)weapon.Start, (float)weapon.Hit, (float)weapon.Rest));
            Assert.AreEqual((Cell(7), Cell(9)), ((float)weapon.Of(1).Damage, weapon.Of(1).Reach));
            Assert.AreEqual((Cell(7), Says("stump reaches ([0-9.]+)")), ((float)weapon.Of(2).Damage, weapon.Of(2).Reach));
            Assert.AreEqual((Says("sticks there ([0-9]+) s"), Says("drives it in:\\*\\* ([0-9]+)"), Says("by a friend ([0-9]+)")),
                ((float)Icicle.Sticks, (float)Icicle.DrivenIn, (float)Icicle.DrivenInByAFriend));
            Assert.AreEqual((Says("grown back: ([0-9]+) s"), Says("ice and snow ([0-9]+) s")), ((float)Icicle.Regrows, (float)Icicle.RegrowsInTheCold));
            StringAssert.Contains("Every fourth hit", row.Last());
            StringAssert.Contains("three in one Mob at most", row.Last());
            Assert.AreEqual((4, 3), (Icicle.BreaksAt, Icicle.MostInOne));
        }

        // ---- What a swing touches

        [TestCase(1, 1.99f, true)]
        [TestCase(1, 2.02f, false)]
        [TestCase(2, 1.29f, true)]
        [TestCase(2, 1.32f, false)]
        public void ItReachesToTheNearestSideOfABodyAndTheStumpLessFar(int strength, float x, bool touches) =>
            Assert.AreEqual(touches, Icicle.Touches(world, Blow(strength: strength), At(x, 0)));

        // The aim, and where the body is.
        [TestCase(1, 0, 0, 1.2f, true, TestName = "straight above")]
        [TestCase(1, 0, 0, -1.2f, true, TestName = "straight below")]
        [TestCase(1, 0, -0.45f, 1.2f, false, TestName = "above and just behind")]
        [TestCase(1, 0, -0.35f, 1.2f, true, TestName = "above and partly behind")]
        [TestCase(1, 0, -1.2f, 0, false, TestName = "behind")]
        [TestCase(-1, 0, -1.2f, 0, true, TestName = "the other way")]
        [TestCase(0, 1, 0, 1.2f, true, TestName = "upwards")]
        [TestCase(0, 1, 0, -1.2f, false, TestName = "upwards, and it is below")]
        [TestCase(5, 5, 1, 1, true, TestName = "aslant, of any length")]
        [TestCase(5, 5, -0.8f, -0.8f, false, TestName = "aslant and behind")]
        public void ItTouchesWhatIsBeforeThemAndOnAThreadAllRound(float dirX, float dirY, float x, float y, bool isBefore)
        {
            Assert.AreEqual(isBefore, Icicle.Touches(world, Blow(dirX, dirY), At(x, y)));
            Assert.IsTrue(Icicle.Touches(world, Blow(dirX, dirY, onThread: true), At(x, y)));
        }

        // Only the line between before and behind meets this narrow one, and only just.
        [Test]
        public void ACornerIsEnough()
        {
            Assert.IsTrue(Icicle.Touches(world, Blow(1, 1), At(-1.3f, 1.1f, 0.4f, 0.8f)));
            Assert.IsFalse(Icicle.Touches(world, Blow(1, 1), At(-1.35f, 1.15f, 0.4f, 0.8f)), "1.63 away");
        }

        [Test]
        public void WhereAWallIsBetweenItTouchesNothing([Values] bool onThread)
        {
            Assert.IsTrue(Icicle.Touches(world, Blow(onThread: onThread), At(1.95f, 0)));
            for (int y = 26; y < 36; y++)
                world[new Spot(31, y)] = new Block(BlockKind.Stone);
            Assert.IsFalse(Icicle.Touches(world, Blow(onThread: onThread), At(1.95f, 0)));
        }

        [Test]
        public void APlatformHidesNothing()
        {
            world[new Spot(30, 30)] = new Block(BlockKind.Timber, BlockShape.Platform);
            Assert.IsTrue(Icicle.Touches(world, Blow(), At(0, 1.5f)));
        }

        // The half Block hides what is nearest, up to 0.1 over the player's middle.
        [TestCase(31.2f, true)]
        [TestCase(30.6f, false)]
        public void WhatLooksOverTheEdgeOfAWallIsTouched(float top, bool touches)
        {
            world[new Spot(31, 30)] = new Block(BlockKind.Stone, BlockShape.Half);
            Assert.AreEqual(touches, Icicle.Touches(world, Blow(), new Body(32.4f, (30 + top) / 2, 0.8f, top - 30)));
        }

        // ---- What is counted and left

        [Test]
        public void EachPlayerWeaponAndBodyIsCountedAlone()
        {
            var marks = new HitMarks();
            marks.Count(Mob, 1, ItemKind.Icicle, 3);
            marks.Count(Mob, 2, ItemKind.Icicle, 2);
            marks.Count(Mob, 1, ItemKind.Doorknocker, 1);
            marks.Count(Other, 1, ItemKind.Icicle, 1);
            int[] All() => new[]
            {
                marks.CountOf(Mob, 1, ItemKind.Icicle), marks.CountOf(Mob, 2, ItemKind.Icicle),
                marks.CountOf(Mob, 1, ItemKind.Doorknocker), marks.CountOf(Other, 1, ItemKind.Icicle)
            };
            CollectionAssert.AreEqual(new[] { 3, 2, 1, 1 }, All());
            marks.Count(Mob, 1, ItemKind.Icicle, 0);
            CollectionAssert.AreEqual(new[] { 0, 2, 1, 1 }, All());
            marks.Falls(1);
            CollectionAssert.AreEqual(new[] { 0, 2, 0, 0 }, All());
            marks.Gone(Mob);
            CollectionAssert.AreEqual(new[] { 0, 0, 0, 0 }, All());
        }

        private static Splinter Left(int maker, double from) => new Splinter(maker, ItemKind.Icicle, from, from + Icicle.Sticks);

        [Test]
        public void AFourthSplinterPushesOutTheOldestWhoeversItIs()
        {
            var marks = new HitMarks();
            for (int i = 1; i <= 4; i++)
                marks.Plant(Mob, Left(i, i), Icicle.MostInOne);
            CollectionAssert.AreEqual(new[] { 2, 3, 4 }, marks.SplintersIn(Mob).Select(one => one.Maker));
            Assert.IsEmpty(marks.SplintersIn(Other));
        }

        [Test]
        public void TheOldestThatStillSticksIsDrivenInAndAtItsLastMomentItIsGone()
        {
            var marks = new HitMarks();
            marks.Plant(Mob, Left(1, 10), Icicle.MostInOne);
            marks.Plant(Mob, Left(2, 11), Icicle.MostInOne);
            Assert.AreEqual(1, marks.Oldest(Mob, 13.99).Value.Maker);
            Assert.AreEqual(2, marks.Oldest(Mob, 14).Value.Maker);
            Assert.IsNull(marks.Oldest(Mob, 15));
            Assert.IsNull(marks.Oldest(Other, 11));
            marks.Spend(Mob, marks.Oldest(Mob, 12).Value);
            Assert.AreEqual(2, marks.Oldest(Mob, 12).Value.Maker);
            marks.Passes(14.99);
            Assert.AreEqual(1, marks.SplintersIn(Mob).Count);
            marks.Passes(15);
            Assert.IsEmpty(marks.SplintersIn(Mob));
        }

        [Test]
        public void ItIsAStumpFromTheBreakUntilItHasGrownBackAndASecondBreakBeginsAnew()
        {
            var marks = new HitMarks();
            string Strengths(params double[] at) => string.Concat(at.Select(time => Icicle.StrengthAt(marks, 1, time)));
            marks.Breaks(1, ItemKind.Icicle, 10, 2);
            Assert.AreEqual("1221", Strengths(9.99, 10, 11.99, 12));
            Assert.AreEqual((1, false), (Icicle.StrengthAt(marks, 2, 11), marks.IsGrowing(1, ItemKind.Doorknocker, 11)));
            marks.Breaks(1, ItemKind.Icicle, 10.5, 1);
            Assert.AreEqual("1221", Strengths(9.99, 10.2, 11.49, 11.5), "on snow, the second is over before the first would be");
            marks.Breaks(1, ItemKind.Icicle, 11, 2);
            Assert.AreEqual("1221", Strengths(9.99, 10.5, 12.99, 13), "on stone");
            marks.Breaks(1, ItemKind.Icicle, 14, 2);
            Assert.AreEqual("1221", Strengths(13.99, 14, 15.99, 16), "it was whole in between");
            marks.Passes(16);
            Assert.AreEqual("11", Strengths(14, 15.99));
        }

        [Test]
        public void WhatOneWhoLeavesHasLeftGoesAndAFallTakesOnlyTheCounts([Values] bool leaves)
        {
            var marks = new HitMarks();
            foreach (int player in new[] { 1, 2 })
            {
                marks.Count(Mob, player, ItemKind.Icicle, 2);
                marks.Plant(Mob, Left(player, 10), Icicle.MostInOne);
                marks.Breaks(player, ItemKind.Icicle, 10, 2);
            }
            if (leaves)
                marks.Forget(1);
            else
                marks.Falls(1);
            Assert.AreEqual((0, leaves ? 1 : 2), (marks.CountOf(Mob, 1, ItemKind.Icicle), Icicle.StrengthAt(marks, 1, 11)));
            CollectionAssert.AreEqual(leaves ? new[] { 2 } : new[] { 1, 2 }, marks.SplintersIn(Mob).Select(one => one.Maker));
            Assert.AreEqual((2, 2), (marks.CountOf(Mob, 2, ItemKind.Icicle), Icicle.StrengthAt(marks, 2, 11)));
        }

        // ---- Where it grows back sooner

        private bool IsCold(float x, float feet = 10, params IceStrip[] strips) =>
            Slippery.IsInTheCold(world, strips, new Body(x, feet + 0.4f, 0.8f, 0.8f));

        [Test]
        public void IceClearIceAndSnowAreColdAndNothingElse()
        {
            CollectionAssert.AreEquivalent(new[] { BlockKind.Ice, BlockKind.ClearIce, BlockKind.Snow },
                Enum.GetValues(typeof(BlockKind)).Cast<BlockKind>().Where(kind =>
                {
                    world[new Spot(20, 9)] = kind == BlockKind.None ? default : new Block(kind);
                    return IsCold(20.5f);
                }));
        }

        [Test]
        public void TheGroundNearestToTheirMiddleCountsAndOfTwoTheLeft()
        {
            world[new Spot(20, 9)] = new Block(BlockKind.Snow);
            world[new Spot(21, 9)] = new Block(BlockKind.Stone);
            Assert.AreEqual((true, false), (IsCold(20.9f), IsCold(21.1f)));
            Assert.IsTrue(IsCold(20.5f));
            Assert.IsFalse(IsCold(20.5f, 10.5f), "in the air");
            Assert.IsFalse(IsCold(25), "over nothing");
            world[new Spot(21, 9)] = default;
            world[new Spot(22, 9)] = new Block(BlockKind.Stone);
            Assert.IsTrue(Slippery.IsInTheCold(world, new IceStrip[0], new Body(21.5f, 10.4f, 1.6f, 0.8f)), "both are half a Block away");
        }
    }
}
