using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Mobs' numbers, read from the very tables of the sheets, so that neither can change alone.</summary>
    public sealed class MobTests
    {
        private static readonly MobKind[] Kinds = { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe };

        [Test]
        public void ThereAreTheThreeMobsOfThisStepAndTheirNumbersNeverChange()
        {
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, Kinds.Select(kind => (int)kind));
            CollectionAssert.AreEquivalent(Kinds, Enum.GetValues(typeof(MobKind)).Cast<MobKind>().Where(kind => kind != MobKind.None));
            foreach (MobKind kind in Kinds)
                Assert.AreEqual(kind, Mob.Of(kind).Kind);
            Assert.Throws<ArgumentOutOfRangeException>(() => Mob.Of(MobKind.None));
            Assert.Throws<ArgumentOutOfRangeException>(() => Mob.Of((MobKind)4));
        }

        // "### ★ 1. Trundler · stage 1 · 30 (3 hits) · 20": the number there is the number here.
        [Test]
        public void ItsNameStageHealthHitAndWarningAreThoseOfItsEntry([ValueSource(nameof(Kinds))] MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            string[] entry = Entry((int)kind);
            Match head = Regex.Match(entry[0], @"\d+\. (.+?) · stage (\d+) · (\d+) \((\d+)(?: hits)?\) · (\d+)$");
            Assert.IsTrue(head.Success, entry[0]);

            Assert.AreEqual(head.Groups[1].Value, mob.Name);
            Assert.AreEqual(Number(head.Groups[2].Value), mob.Stage);
            Assert.AreEqual(Number(head.Groups[3].Value), mob.Health);
            Assert.AreEqual(Number(head.Groups[4].Value), mob.Hits);
            Assert.AreEqual(Number(head.Groups[5].Value), mob.Hit);
            string moves = entry.Single(line => line.StartsWith("- **Moves and attacks:**"));
            Assert.AreEqual(Number(Found(moves, @"\((\d+\.\d+) s\)")), mob.Warning);
        }

        [Test]
        public void HealthAndHitAreThoseOfItsStage([ValueSource(nameof(Kinds))] MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            string[] row = Row("sandbox/weapons-and-rarity.md", "## 5. ", $@"^\| {mob.Stage} [A-Z]");

            Assert.AreEqual(Number(row[4]), mob.Hit);
            Assert.AreEqual($"{mob.Health} ({mob.Hits})", row[8]);
        }

        [Test]
        public void HowItMovesAttacksRestsAndSeesIsAsInTheTable([ValueSource(nameof(Kinds))] MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            string[] row = Row("sandbox/mob-numbers.md", "## 2. ", $@"^\| {(int)kind} \|");

            Assert.AreEqual(mob.Name, row[1]);
            Assert.AreEqual(Number(Found(row[2], @"^([\d.]+)")), mob.Speed);
            if (row[3].StartsWith("Water ball"))
            {
                Match ball = Regex.Match(row[3], @"^Water ball at (\d+), (\d+) far, (\d+) wide$");
                Assert.IsTrue(ball.Success, row[3]);
                Assert.AreEqual(Number(ball.Groups[1].Value), mob.AttackSpeed);
                Assert.AreEqual(Number(ball.Groups[2].Value), mob.AttackFar);
                Assert.AreEqual(Number(ball.Groups[3].Value), mob.ShotWidth);
            }
            else
            {
                Match attack = Regex.Match(row[3], @"^\w+ (\d+) at (\d+)$");
                Assert.IsTrue(attack.Success, row[3]);
                Assert.AreEqual(Number(attack.Groups[1].Value), mob.AttackFar);
                Assert.AreEqual(Number(attack.Groups[2].Value), mob.AttackSpeed);
                Assert.AreEqual(0f, mob.ShotWidth);
            }
            Assert.AreEqual(Number(Found(row[4], @"^([\d.]+)")), mob.Rest);
            Match wall = Regex.Match(row[4], @"after a wall ([\d.]+)");
            Assert.AreEqual(wall.Success ? Number(wall.Groups[1].Value) : mob.Rest, mob.RestAfterWall);
            Assert.AreEqual(Number(Found(row[5], @"^([\d.]+)")), mob.Sight);
            Match thread = Regex.Match(row[5], @"a taut thread (\d+)");
            Assert.AreEqual(thread.Success ? Number(thread.Groups[1].Value) : 0f, mob.ThreadSight);
        }

        [Test]
        public void InTheDarkItSeesHalfAsFarAgain()
        {
            StringAssert.Contains("In the dark it sees your Light from half as far again", Text("sandbox/mob-numbers.md"));
            Assert.AreEqual(1.5f, Mob.DarkSight);
        }

        [Test]
        public void WhatItDropsIsAsInTheTable([ValueSource(nameof(Kinds))] MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            string[] row = Row("sandbox/mobs.md", "## 5. ", $@"^\| {(int)kind} \|");

            Assert.AreEqual(mob.Name, row[1].Replace(" ★", ""));
            Assert.AreEqual(row[2].Split(':')[0], Item.Of(mob.Material).Name);
            // Until there is water, the Downpipe's Water shot is a second lead pipe.
            string second = row[3].StartsWith("Water shot:") ? Found(row[3], "Until then a second (.+)$") : row[3].Split(':')[0];
            Assert.AreEqual(second.ToLowerInvariant(), Item.Of(mob.Second).Name.ToLowerInvariant());
            string[] special = row[4].Split(new[] { ", " }, StringSplitOptions.None);
            Assert.AreEqual(special[0], mob.Special);
            string[] odds = Row("sandbox/weapons-and-rarity.md", "## 6. ", $@"^\| {special[1]} \|");
            Assert.AreEqual(Number(Found(odds[1], @"^1 in (\d+)$")), mob.SpecialOneIn);
        }

        [Test]
        public void OneToThreeOfTheMaterialAndTheSecondThingOneInThree()
        {
            StringAssert.Contains("Always: coins and 1 to 3 of the material. Often: 1 in 3 of the second thing.", Text("sandbox/mobs.md"));
            Assert.AreEqual(1, Mob.LeastMaterial);
            Assert.AreEqual(3, Mob.MostMaterial);
            Assert.AreEqual(3, Mob.SecondOneIn);
        }

        [Test]
        public void ItDropsAsManyCoinsAsAMobOfItsStage([ValueSource(nameof(Kinds))] MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            string[] row = Row("sandbox/crafting-and-home.md", "## 4. Coins", $@"^\| {mob.Stage} \|");

            Assert.AreEqual(Number(row[1]), mob.Coins);
        }

        [Test]
        public void TheTrundlerIsAsBigAsItWasDesigned()
        {
            string[] row = Row("first-area-rules.md", "## The Trundler", @"^\| Size, hits to beat \|");
            Match size = Regex.Match(row[1], @"^([\d.]+) wide, ([\d.]+) high");
            Assert.IsTrue(size.Success, row[1]);

            Assert.AreEqual(Number(size.Groups[1].Value), Mob.Of(MobKind.Trundler).Width);
            Assert.AreEqual(Number(size.Groups[2].Value), Mob.Of(MobKind.Trundler).Height);
        }

        // No sheet has these two yet: asked on #48. These are the proposals there.
        [TestCase(MobKind.WickSnipper, 1f, 1.6f)]
        [TestCase(MobKind.Downpipe, 1f, 1f)]
        public void TheOtherTwoHaveTheProposedSizes(MobKind kind, float width, float height)
        {
            Assert.AreEqual(width, Mob.Of(kind).Width);
            Assert.AreEqual(height, Mob.Of(kind).Height);
        }

        private static float Number(string text) => float.Parse(text.Replace(",", ""), CultureInfo.InvariantCulture);

        private static string Found(string text, string pattern)
        {
            Match match = Regex.Match(text, pattern);
            Assert.IsTrue(match.Success, $"No {pattern} in: {text}");
            return match.Groups[1].Value;
        }

        // The lines of "### ★ 2. Wick Snipper ..." up to the next entry.
        private static string[] Entry(int number)
        {
            string[] lines = Lines("sandbox/mobs.md");
            int first = Array.FindIndex(lines, line => Regex.IsMatch(line, $@"^### (★ )?{number}\. "));
            Assert.GreaterOrEqual(first, 0, $"No entry {number}.");
            return lines.Skip(first).TakeWhile((line, at) => at == 0 || !line.StartsWith("##")).ToArray();
        }

        // The cells of the one row that matches, in the part of the sheet under this heading.
        private static string[] Row(string sheet, string heading, string pattern)
        {
            string[] lines = Lines(sheet);
            int first = Array.FindIndex(lines, line => line.StartsWith(heading));
            Assert.GreaterOrEqual(first, 0, $"No {heading} in {sheet}.");
            List<string> rows = lines.Skip(first + 1).TakeWhile(line => !line.StartsWith("## "))
                .Where(line => Regex.IsMatch(line, pattern)).ToList();
            Assert.AreEqual(1, rows.Count, $"Rows like {pattern} under {heading} in {sheet}.");
            string[] cells = rows[0].Split('|');
            return cells.Skip(1).Take(cells.Length - 2).Select(cell => cell.Trim()).ToArray();
        }

        private static string Text(string sheet) => string.Join("\n", Lines(sheet));

        /// <summary>
        /// A sheet under docs, found upwards from this very file, as RecipeTests finds its file. Where the tests run
        /// without the sources, these tests are skipped.
        /// </summary>
        private static string[] Lines(string sheet, [CallerFilePath] string here = "")
        {
            for (var folder = new FileInfo(Path.GetFullPath(here)).Directory; folder != null; folder = folder.Parent)
            {
                string file = Path.Combine(folder.FullName, "docs", sheet);
                if (File.Exists(file))
                    return File.ReadAllLines(file);
                if (Directory.Exists(Path.Combine(folder.FullName, "game", "Assets")))
                    Assert.Fail($"{file} is missing.");
            }
            Assert.Ignore("The sources are not here, so there is no sheet to compare with.");
            return null;
        }
    }
}
