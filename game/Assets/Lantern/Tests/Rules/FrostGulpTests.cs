using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.Drawing;

namespace Lantern.Tests.Rules
{
    /// <summary>The Frost Gulp, held to docs/sandbox/first-lands-mobs.md (#85).</summary>
    public sealed class FrostGulpTests
    {
        private static readonly Mob Its = Mob.Of(MobKind.FrostGulp);
        private static readonly Warm[] NoLamps = Array.Empty<Warm>();
        private static readonly SeenPlayer[] Nobody = Array.Empty<SeenPlayer>();
        // It stands at 20.
        private const float Here = 20;

        private World world;
        private FrostGulp it;

        [SetUp]
        public void AFloor()
        {
            world = Hall(60, 20);
            it = new FrostGulp();
        }

        private static MobState Gulp(bool facesRight = true) => new MobState(MobKind.FrostGulp, Here, 1.5f, facesRight);

        // As large as a player's hit box.
        private static Body Someone(float x, float feet = 1) => new Body(x, feet + 0.4f, 0.8f, 0.8f);

        private static SeenPlayer Seen(float x, float feet = 1, int id = 1, bool fallen = false) =>
            new SeenPlayer(id, Someone(x, feet), 0, 9, false, true, fallen);

        private static Warm[] LampAt(float x) => new[] { Warm.Lamp(x, 1.5f) };

        private void Passes(double seconds, params SeenPlayer[] players)
        {
            for (int i = 0; i < (int)Math.Round(seconds / 0.1); i++)
                it.Passes(0.1, Gulp().Room, players, NoLamps);
        }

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
            string[] row = Sheets.Table(Sheet, "## The numbers").Single(line => line[1] == "Frost Gulp");
            LeapShape leap = FrostGulp.Hard;

            Assert.AreEqual(row[0], $"{(int)MobKind.FrostGulp}");
            Assert.AreEqual(("Frost Gulp", 2, MobMoves.Hops), (Its.Name, Its.Stage, Its.Moves));
            Assert.AreEqual(row[4], $"{Its.Health} ({Its.Hits})");
            Assert.AreEqual(row[5], $"{Its.Hit}");
            Assert.AreEqual(row[6], FormattableString.Invariant($"{Its.Width} × {Its.Height}"));
            Assert.AreEqual(row[7], FormattableString.Invariant($"{Its.Speed}, in hops"));
            Assert.AreEqual(row[8], FormattableString.Invariant($"{Its.Warning}"));
            Assert.AreEqual(row[9], FormattableString.Invariant($"{Its.Rest}"));
            Assert.AreEqual(row[10], FormattableString.Invariant($"{Its.Sight}"));
            Assert.AreEqual(row[11], FormattableString.Invariant($"Leaps {leap.Far} far, {leap.High} high, in {leap.Takes} s, then slides {Slide.Far} on"));
            Assert.IsFalse(Its.IsOfTheDark, "By day too.");
        }

        [Test]
        public void WhatItsEntrySays()
        {
            HopShape hop = Its.Hop, gulps = Mob.Of(MobKind.Gulp).Hop;
            Assert.AreEqual((gulps.Far, gulps.High, gulps.Air, gulps.Ground), (hop.Far, hop.High, hop.Air, hop.Ground), "As the Gulp.");
            CollectionAssert.AreEqual(Said(@"in the direction of the leap, (\d+) further in (\d+) s, slowing evenly from (\d+) a second to zero"),
                new[] { Slide.Far, (float)Slide.Takes, 2 * Slide.Far / (float)Slide.Takes });
            CollectionAssert.AreEqual(Said(@"hurts on the way down and in the first (\d+) of the slide\. Each player at most once for (\d+)"), new[] { Slide.HurtsFor, Its.Hit });
            CollectionAssert.AreEqual(Said(@"up to (\d+) long.*?Lasts (\d+) s even.*?At most (\d+) strips"), new[] { Slide.Far, (float)IceStrip.LiesFor, WorldHost.MostStrips });
            CollectionAssert.AreEqual(Said(@"Within (\d+) of a lit lamp.*?within (\d+) of a standing player who stayed within half a Block for (\d+) s"),
                new[] { FrostGulp.WarmWithin, FrostGulp.WarmWithin, (float)FrostGulp.WarmsAfter });
            Assert.AreEqual(0.5f, FrostGulp.StillWithin);
            CollectionAssert.AreEqual(Said(@"Leaps (\d+) instead of (\d+), same height, time and damage"), new[] { FrostGulp.Soft.Far, FrostGulp.Hard.Far });
            Assert.AreEqual((FrostGulp.Hard.High, FrostGulp.Hard.Takes), (FrostGulp.Soft.High, FrostGulp.Soft.Takes));
        }

        [Test]
        public void WhatItDrops()
        {
            var lines = MobDrops.LinesOf(MobKind.FrostGulp);
            float[] said = Said(@"\| (\d) to (\d) jelly\. 1 in (\d+): (\d+) ice\. Special: \*Thumb Skates\*, 1 in (\d+)");
            CollectionAssert.AreEqual(new[] { ItemKind.None, ItemKind.Jelly, ItemKind.Ice, ItemKind.ThumbSkates }, lines.Select(line => line.Item));
            Assert.AreEqual((said[0], said[1]), ((float)lines[1].Least, (float)lines[1].Most));
            Assert.AreEqual((said[2], said[3], said[3]), ((float)lines[2].Odds.B, (float)lines[2].Least, (float)lines[2].Most));
            Assert.AreEqual(said[4], lines[3].Odds.B);
        }

        // ---- Warm

        [Test]
        public void ALitLampNearItMakesItSoftAtOnceAndOnlyWhileItIsThere()
        {
            Assert.IsFalse(it.IsWarm);
            foreach (int side in new[] { 1, -1 })
            {
                it.Passes(0.02, Gulp().Room, Nobody, LampAt(Here + side * 2.9f));
                Assert.IsTrue(it.IsWarm);
                it.Passes(0.02, Gulp().Room, Nobody, LampAt(Here + side * 3.1f));
                Assert.IsFalse(it.IsWarm);
            }
        }

        [Test]
        public void SoDoesWhoeverHoldsStillForASecond()
        {
            Passes(1, Seen(22.5f));
            Assert.IsFalse(it.IsWarm, "It has seen them for 0.9 s.");
            Passes(0.1, Seen(22.5f));
            Assert.IsTrue(it.IsWarm);
            Passes(0.1, Seen(22.9f));
            Assert.IsTrue(it.IsWarm, "Within half a Block.");
            Passes(0.1, Seen(21.9f));
            Assert.IsFalse(it.IsWarm);
            Passes(1, Seen(21.9f));
            Assert.IsTrue(it.IsWarm, "It begins again from there.");
            Passes(0.1, Seen(21.9f, 1.6f));
            Assert.IsFalse(it.IsWarm, "They jump.");
        }

        [Test]
        public void WhoGoesSlowlyDoesNotHoldStill()
        {
            for (int i = 0; i < 30; i++)
            {
                Passes(0.1, Seen(18 + i * 0.1f));
                Assert.IsFalse(it.IsWarm, $"{i}");
            }
        }

        [Test]
        public void OnlyNearAndStandingAndAlsoWhoStoodThereBeforeItCame()
        {
            Passes(2, Seen(23.2f), Seen(20.5f, id: 2, fallen: true));
            Assert.IsFalse(it.IsWarm);
            it.Passes(0.02, new Body(Here + 0.5f, 1.5f, 1.2f, 1), new[] { Seen(23.2f) }, NoLamps);
            Assert.IsTrue(it.IsWarm);
            // Whoever gets up begins again, also where they stood.
            Passes(1.1, Seen(20.5f));
            Assert.IsTrue(it.IsWarm);
            Passes(0.1, Seen(20.5f, fallen: true));
            Passes(1, Seen(20.5f));
            Assert.IsFalse(it.IsWarm);
            Passes(0.1, Seen(20.5f));
            Assert.IsTrue(it.IsWarm);
        }

        // ---- What it promises

        [Test]
        public void SoftItDoesNotLeapSoFar()
        {
            Assert.IsTrue(it.MayBegin(world, Gulp().Room, Someone(23.9f)));
            Assert.IsFalse(it.MayBegin(world, Gulp().Room, Someone(24.1f)));
            it.Passes(0.02, Gulp().Room, Nobody, LampAt(Here));
            Assert.IsTrue(it.MayBegin(world, Gulp().Room, Someone(22.9f)));
            Assert.IsFalse(it.MayBegin(world, Gulp().Room, Someone(23.1f)));
        }

        // Also a player who runs away from it meanwhile is not followed further than it leaps.
        [TestCase(false, 27f, 24f, 1, MobAct.Slides)]
        [TestCase(true, 27f, 23f, 0, MobAct.Strikes)]
        public void TheSkaterLeansTheWayItWillSlide(bool isWarm, float player, float lands, int leans, MobAct act)
        {
            it.Passes(0.02, Gulp().Room, Nobody, isWarm ? LampAt(Here) : NoLamps);
            MobState warns = it.Warns(Gulp(facesRight: false), Someone(22), 5);
            Assert.AreEqual((MobAct.Warns, 5d, true, leans), (warns.Act, warns.Since, warns.FacesRight, FrostGulp.LeansTo(warns)));
            MobState leaps = it.Leaps(world, warns, Someone(player), 5.6).Value;
            Assert.AreEqual((act, 5.6, true, lands, 1f), (leaps.Act, leaps.Since, leaps.FacesRight, leaps.AimX, leaps.AimY));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void WhatChangesInTheWarningChangesOnlyTheNextAttack(bool isWarm)
        {
            it.Passes(0.02, Gulp().Room, Nobody, isWarm ? LampAt(Here) : NoLamps);
            MobState warns = it.Warns(Gulp(), Someone(18), 5);
            it.Passes(0.02, Gulp().Room, Nobody, isWarm ? NoLamps : LampAt(Here));
            Assert.AreEqual(isWarm ? MobAct.Strikes : MobAct.Slides, it.Leaps(world, warns, Someone(18), 5.6).Value.Act);
            warns = it.Warns(Gulp(), Someone(18), 8);
            Assert.AreEqual(isWarm ? MobAct.Slides : MobAct.Strikes, it.Leaps(world, warns, Someone(18), 8.6).Value.Act);
        }

        [Test]
        public void WhoIsOnItsOtherSideByNowIsNotFollowed([Values(true, false)] bool right)
        {
            int way = right ? 1 : -1;
            MobState warns = it.Warns(Gulp(), Someone(Here + 2 * way), 5);
            Assert.AreEqual(way, FrostGulp.LeansTo(warns));
            MobState leaps = it.Leaps(world, warns, Someone(Here - 2 * way), 5.6).Value;
            Assert.AreEqual((Here, right), (leaps.AimX, leaps.FacesRight), "Straight up, and it slides as it leant.");
        }

        [Test]
        public void StraightUpItSlidesTheWayItFaces([Values(true, false)] bool right)
        {
            MobState warns = it.Warns(Gulp(right), Someone(Here, 3), 5);
            Assert.AreEqual(right ? 1 : -1, FrostGulp.LeansTo(warns));
            Assert.AreEqual(right, it.Leaps(world, warns, Someone(Here, 3), 5.6).Value.FacesRight);
        }

        [Test]
        public void WithNoGroundToComeDownOnItDoesNotLeap()
        {
            for (int x = 0; x < 60; x++)
                for (int y = 1; y < 7; y++)
                    if (x != 22)
                        world[new Spot(x, y)] = new Block(BlockKind.Stone);
            MobState warns = it.Warns(new MobState(MobKind.FrostGulp, Here, 7.5f, true), Someone(21.5f, 7), 5);
            Assert.IsNotNull(it.Leaps(world, warns, Someone(21.5f, 7), 5.6));
            Assert.IsNull(it.Leaps(world, warns, Someone(22.5f, 7), 5.6));
        }

        // ---- Its attack

        private FrostLeap LeapsAt(float player, bool isWarm = false)
        {
            it.Passes(0.02, Gulp().Room, Nobody, isWarm ? LampAt(Here) : NoLamps);
            MobState warns = it.Warns(Gulp(), Someone(player), 5);
            // What the others hear of it is as good.
            return new FrostLeap(it.Leaps(world, warns, Someone(player), 5.6).Value.At(1, 1, player > Here));
        }

        [TestCase(23f, 27f)]
        [TestCase(17f, 13f)]
        public void ItLeapsAndSlidesOn(float player, float ends)
        {
            FrostLeap leap = LeapsAt(player);
            leap.Passes(world, 0.3);
            Assert.AreEqual((Here + player) / 2, leap.Body.X, 0.05f);
            Assert.AreEqual(1.5f + FrostGulp.Hard.High, leap.Body.Y, 0.05f);
            Assert.IsNull(leap.Slide);
            leap.Passes(world, 0.8);
            Assert.AreEqual(player + Math.Sign(player - Here) * 3, leap.Body.X, 0.12f, "3 of the 4 in half a second.");
            Assert.IsFalse(leap.IsOver);
            leap.Passes(world, 0.6);
            Assert.IsTrue(leap.IsOver);
            Assert.AreEqual((ends, 1.5f), (leap.Body.X, leap.Body.Y));
            Assert.AreEqual(4, leap.Slide.Under.Right - leap.Slide.Under.Left, 0.001f);
        }

        [Test]
        public void OnEveryPcTheSameWhateverItsFramesAre()
        {
            FrostLeap one = LeapsAt(23), other = LeapsAt(23);
            for (int i = 1; i <= 90; i++)
            {
                one.Passes(world, 0.02);
                if (i % 15 != 0)
                    continue;
                other.Passes(world, 0.3);
                Assert.AreEqual(one.Body.X, other.Body.X, 0.002f, $"{i}");
                Assert.AreEqual(one.Body.Y, other.Body.Y, 0.002f, $"{i}");
                Assert.AreEqual(one.IsOver, other.IsOver, $"{i}");
            }
        }

        [Test]
        public void SoftItIsOverWhenItIsDown()
        {
            FrostLeap leap = LeapsAt(22, isWarm: true);
            leap.Passes(world, 0.5);
            Assert.IsFalse(leap.IsOver);
            leap.Passes(world, 0.2);
            Assert.IsTrue(leap.IsOver);
            Assert.IsNull(leap.Slide);
            Assert.AreEqual(22, leap.Body.X, 0.01f);
            Assert.IsTrue(leap.TryHit(1, Someone(22)));
            Assert.IsFalse(leap.TryHit(1, Someone(22)), "Once.");
            Assert.IsFalse(leap.TryHit(2, Someone(25)));
        }

        // It comes down on 23, and hurts up to 25.6 then.
        [Test]
        public void ItHurtsEachOnceOverBothParts([Values(0.02, 0.3)] double frame)
        {
            FrostLeap leap = LeapsAt(23);
            var hits = new List<int>();
            void Tries(int player, Body body)
            {
                if (leap.TryHit(player, body))
                    hits.Add(player);
            }
            for (double left = 2; left > 0; left -= frame)
            {
                leap.Passes(world, frame);
                Tries(1, leap.Slide == null ? Someone(23) : Someone(leap.Body.X + 0.5f));
                Tries(2, Someone(25.5f));
                Tries(3, Someone(26.5f));
                Tries(4, Someone(20));
            }
            CollectionAssert.AreEquivalent(new[] { 1, 2 }, hits, "Not whom it leapt up from.");
        }
    }
}
