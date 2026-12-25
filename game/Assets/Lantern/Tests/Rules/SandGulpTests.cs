using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Sand Gulp, held to docs/sandbox/first-lands-mobs.md (#87).</summary>
    public sealed class SandGulpTests
    {
        private static Mob Gulp => Mob.Of(MobKind.SandGulp);
        private static string Sheet => Sheets.Read("docs/sandbox/first-lands-mobs.md");

        private static string Said(string question) =>
            Sheets.Table(Sheet, "### Sand Gulp").Single(line => line[0] == question)[1];

        private static string Text(FormattableString text) => FormattableString.Invariant(text);

        [Test]
        public void ItsLineInTheTable()
        {
            string[] row = Sheets.Table(Sheet, "## The numbers").Single(line => line[1] == "Sand Gulp");
            var leap = (LeapShape)Gulp.Attack;

            Assert.AreEqual(row[0], $"{(int)MobKind.SandGulp}");
            Assert.AreEqual(("Sand Gulp", 2, MobMoves.Hops), (Gulp.Name, Gulp.Stage, Gulp.Moves));
            Assert.AreEqual(row[4], $"{Gulp.Health} ({Gulp.Hits})");
            Assert.AreEqual(row[5], $"{Gulp.Hit}");
            Assert.AreEqual(row[6], Text($"{Gulp.Width} × {Gulp.Height}"));
            Assert.AreEqual(row[7], Text($"{Gulp.Speed}, in hops"));
            Assert.AreEqual(row[8], Text($"{Gulp.Warning}"));
            Assert.AreEqual(row[9], Text($"{Gulp.Rest}"));
            Assert.AreEqual(row[10], Text($"{Gulp.Sight}"));
            Assert.AreEqual(row[11], Text($"Leaps {leap.Far} far, {leap.High} high, in {leap.Takes} s"));
            Assert.IsFalse(Gulp.IsOfTheDark, "By day too.");
            Assert.IsTrue(Gulp.HoldsThread);
        }

        [Test]
        public void ItHopsAndRestsAsTheGulp()
        {
            Mob common = Mob.Of(MobKind.Gulp);
            StringAssert.StartsWith("As the Gulp", Regex.Replace(Said("Calm, hops, leaps"), @"\[([^\]]*)\]\([^)]*\)", "$1"));
            Assert.AreEqual((common.Hop.Far, common.Hop.High, common.Hop.Air, common.Hop.Ground),
                (Gulp.Hop.Far, Gulp.Hop.High, Gulp.Hop.Air, Gulp.Hop.Ground));
            Assert.AreEqual(common.RestAfterWall, Gulp.RestAfterWall);
        }

        [Test]
        public void ItHasAlwaysEatenASandcastle()
        {
            StringAssert.Contains($"always {Gulp.Health} health", Said("What it ate"));
            Assert.AreEqual((40, Swallowed.Nothing), (new MobState(MobKind.SandGulp, 1, 1, true).Health, new MobState(MobKind.SandGulp, 1, 1, true).Inside));
        }

        [Test]
        public void ItsOwnTable()
        {
            StringAssert.Contains($"Once in {SandGulp.Again} s, counted from the moment it runs apart", Said("Hit, it runs apart"));
            StringAssert.Contains(Text($"at {SandGulp.FlagSpeed} for up to {SandGulp.FlagFar / SandGulp.FlagSpeed} s, so at most {SandGulp.FlagFar} Blocks"), Said("The flag"));
            StringAssert.Contains($"Over steps of {SandGulp.StepsUp} up and {SandGulp.StepsDown} down", Said("The flag"));
            StringAssert.StartsWith(Text($"{SandGulp.Builds} s, tower by tower"), Said("It builds itself up"));
            StringAssert.Contains("All damage counts double", Said("It builds itself up"));
            Assert.AreEqual(2, SandGulp.Doubled);
        }

        [Test]
        public void WhatItDrops()
        {
            IReadOnlyList<LootLine> lines = MobDrops.LinesOf(MobKind.SandGulp);
            StringAssert.StartsWith("1 to 3 jelly. 1 in 3: 3 sand. Special: Bucket and Spade, 1 in 10, Ticking", Said("Drops"));
            CollectionAssert.AreEqual(new[]
            {
                (ItemKind.None, 6, 6, Odds.Always), (ItemKind.Jelly, 1, 3, Odds.Always), (ItemKind.Sand, 3, 3, Odds.SecondThing),
                (ItemKind.BucketAndSpade, 1, 1, Odds.OfSpecial(Rarity.Ticking))
            }, lines.Select(line => (line.Item, line.Least, line.Most, line.Odds)));
        }

        [Test]
        public void OnlySandGulpFrostGulpAndCamelGiveSeveralOfTheSecondThing()
        {
            foreach (MobKind kind in Enum.GetValues(typeof(MobKind)).Cast<MobKind>().Where(kind => kind != MobKind.None && kind != MobKind.SandGulp
                && kind != MobKind.FrostGulp && kind != MobKind.PantomimeCamel))
                Assert.AreEqual(1, Mob.Of(kind).SecondCount, $"{kind}");
        }
    }
}
