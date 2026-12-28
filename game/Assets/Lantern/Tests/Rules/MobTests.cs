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
        private static readonly MobKind[] First = { MobKind.Trundler, MobKind.WickSnipper, MobKind.Downpipe };
        // The first seven of docs/sandbox/mobs.md. Those of the Meadow have a sheet of their own: GulpTests.
        private static readonly MobKind[] Kinds = First
            .Concat(new[] { MobKind.SiltDiver, MobKind.MothLamp, MobKind.ButtonThief, MobKind.LostPostman }).ToArray();

        [Test]
        public void TheNumbersOfTheMobsNeverChange()
        {
            MobKind[] all = Enum.GetValues(typeof(MobKind)).Cast<MobKind>().Where(kind => kind != MobKind.None).ToArray();
            CollectionAssert.AreEqual(new[]
            {
                "Trundler=1", "WickSnipper=2", "Downpipe=3", "SiltDiver=4", "MothLamp=5", "ButtonThief=6", "LostPostman=7", "Gulp=27", "LuckyGulp=28", "HillRam=29", "Crowcoat=30", "ChimneyMole=31", "DandelionOwlet=32",
                "FrostGulp=33", "SevenCoats=34", "StillComing=35", "NineBreaths=36", "UmbrellaBat=37", "SummerBeetle=38", "SandGulp=39", "KindShade=40", "NobodysTracks=41", "PantomimeCamel=42", "LooseEnd=43", "FourHump=44", "CrossBoot=45", "CrossUmbrella=46"
            }, all.Select(kind => $"{kind}={(int)kind}"));
            foreach (MobKind kind in all)
                Assert.AreEqual(kind, Mob.Of(kind).Kind);
            Assert.Throws<ArgumentOutOfRangeException>(() => Mob.Of(MobKind.None));
            Assert.Throws<ArgumentOutOfRangeException>(() => Mob.Of((MobKind)8));
            Assert.Throws<ArgumentOutOfRangeException>(() => Mob.Of((MobKind)26));
        }

        // "### ★ 1. Trundler · stage 1 · 30 (3 hits) · 20": the number there is the number here.
        [Test]
        public void ItsNameStageHealthHitAndWarningAreThoseOfItsEntry([ValueSource(nameof(Kinds))] MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            string[] entry = Entry((int)kind);
            Match head = Regex.Match(entry[0], @"\d+\. (.+?) · stage (\d+)(?<dark>, dark)? · (\d+) \((\d+)(?: hits)?\) · (\d+)(?:, heavy (\d+))?$");
            Assert.IsTrue(head.Success, entry[0]);

            Assert.AreEqual(head.Groups[1].Value, mob.Name);
            Assert.AreEqual(head.Groups["dark"].Success, mob.IsOfTheDark);
            Assert.AreEqual(Number(head.Groups[2].Value), mob.Stage);
            Assert.AreEqual(Number(head.Groups[3].Value), mob.Health);
            Assert.AreEqual(Number(head.Groups[4].Value), mob.Hits);
            Assert.AreEqual(Number(head.Groups[5].Value), mob.Hit);
            Assert.AreEqual(head.Groups[6].Success ? Number(head.Groups[6].Value) : 0f, mob.HeavyHit);
            string moves = entry.Single(line => line.StartsWith("- **Moves and attacks:**"));
            Assert.AreEqual(Number(Found(moves, @"(?:\(|, )(\d+\.\d+) s\)")), mob.Warning);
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
        public void HowItMovesAttacksRestsAndSeesIsAsInTheTable([ValueSource(nameof(First))] MobKind kind)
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
        public void TheSiltDiversLineOfTheTable()
        {
            Mob mob = Mob.Of(MobKind.SiltDiver);
            string[] row = Line(mob);

            Assert.AreEqual(Number(Found(row[2], @"^([\d.]+), under silt$")), mob.Speed);
            Match burst = Matched(row[3], @"^Bursts up (\d+) high, (\d+) wide$");
            Assert.AreEqual((Number(burst.Groups[1].Value), Number(burst.Groups[2].Value)), (mob.AttackFar, SiltDiver.BurstWide));
            Assert.AreEqual(Number(Found(row[4], @"^([\d.]+), above the silt$")), mob.Rest);
            Match sees = Matched(row[5], @"^(\d+), hears digging (\d+)$");
            Assert.AreEqual((Number(sees.Groups[1].Value), Number(sees.Groups[2].Value)), (mob.Sight, SiltDiver.DiggingHeard));
            Assert.AreEqual((0f, 0f, mob.Rest, 0f), (mob.AttackSpeed, mob.ShotWidth, mob.RestAfterWall, mob.ThreadSight));
        }

        [Test]
        public void TheMothLampsLineOfTheTable()
        {
            Mob mob = Mob.Of(MobKind.MothLamp);
            string[] row = Line(mob);

            Assert.AreEqual(Number(Found(row[2], @"^([\d.]+), floating$")), mob.Speed);
            Match fan = Matched(row[3], @"^(\d+) moths, (\d+) degrees wide, at (\d+), (\d+) far$");
            Assert.AreEqual((Number(fan.Groups[1].Value), Number(fan.Groups[2].Value), Number(fan.Groups[3].Value), Number(fan.Groups[4].Value)),
                ((float)MothLamp.Moths, MothLamp.FanDegrees, mob.AttackSpeed, mob.AttackFar));
            Assert.AreEqual(Number(Found(row[4], @"^([\d.]+)$")), mob.Rest);
            Match sees = Matched(row[5], @"^(\d+), a lamp (\d+)$");
            Assert.AreEqual((Number(sees.Groups[1].Value), Number(sees.Groups[2].Value)), (mob.Sight, MothLamp.LampSight));
            Assert.AreEqual((mob.Rest, 0f), (mob.RestAfterWall, mob.ThreadSight));
        }

        [Test]
        public void TheButtonThiefsLineOfTheTable()
        {
            Mob mob = Mob.Of(MobKind.ButtonThief);
            string[] row = Line(mob);

            Match speed = Matched(row[2], @"^(\d+); runs away at (\d+)$");
            Assert.AreEqual((Number(speed.Groups[1].Value), Number(speed.Groups[2].Value)), (mob.Speed, ButtonThief.FleeSpeed));
            Match grab = Matched(row[3], @"^Grabs within ([\d.]+): (\d+) of one material or (\d+) Mobs' worth of coins, never the last of anything$");
            Assert.AreEqual((Number(grab.Groups[1].Value), Number(grab.Groups[2].Value), Number(grab.Groups[3].Value)),
                (mob.AttackFar, (float)ButtonThief.MaterialTaken, (float)ButtonThief.MobsWorthOfCoins));
            Assert.AreEqual(Number(Found(row[4], @"^gives up after (\d+) s and drops it$")), ButtonThief.GivesUpAfter);
            Assert.AreEqual(Number(Found(row[5], @"^(\d+)$")), mob.Sight);
            Assert.AreEqual((0f, 0f, 0f), (mob.AttackSpeed, mob.ShotWidth, mob.ThreadSight));
        }

        [Test]
        public void TheLostPostmansLineOfTheTable()
        {
            Mob mob = Mob.Of(MobKind.LostPostman);
            string[] row = Line(mob);
            var fan = (FanShape)mob.Attack;
            Assert.AreEqual(Number(row[2]), mob.Speed);
            Assert.AreEqual(row[3], FormattableString.Invariant($"{fan.Shots} letters, {fan.Degrees} degrees wide, at {fan.Speed}, {fan.Far} far"));
            Assert.AreEqual(Number(row[4]), mob.Rest);
            Assert.AreEqual(Number(row[5]), mob.Sight);
            Assert.AreEqual((0.4f, 9f, 11f), (fan.Across, mob.KeepsFrom, mob.KeepsTo));
        }

        [TestCase(MobKind.CrossBoot, "The heel lifts and the lace whips; kicks 2 far and pushes you 4")]
        [TestCase(MobKind.CrossUmbrella, "Shuts with a snap and dives at 12, 9 far")]
        public void TheCrossLostThingsLinesOfTheTable(MobKind kind, string attack)
        {
            Mob mob = Mob.Of(kind);
            string[] row = Row("sandbox/mob-numbers.md", "### Step 2: the Night of Lost Things", $@"^\| \*\*{mob.Name}\*\*");
            Assert.AreEqual((Number(row[2]), "small", Number(row[4]), Number(row[5]), Number(row[6])),
                ((float)mob.Stage, mob.IsSmall ? "small" : "", (float)mob.Health, (float)mob.Hit, mob.Warning));
            Assert.AreEqual((Number(Found(row[7], @"^([\d.]+)")), Number(Found(row[8], @"^([\d.]+)")), attack), (mob.Rest, mob.Speed, row[9]));
            Assert.AreEqual(kind == MobKind.CrossBoot ? (2f, 4f) : (12f, 9f),
                kind == MobKind.CrossBoot ? (mob.AttackFar, CrossBoot.Pushes) : (mob.AttackSpeed, mob.AttackFar));
        }

        private static string[] Line(Mob mob)
        {
            string[] row = Row("sandbox/mob-numbers.md", "## 2. ", $@"^\| {(int)mob.Kind} \|");
            Assert.AreEqual(mob.Name, row[1]);
            return row;
        }

        private static Match Matched(string text, string pattern)
        {
            Match match = Regex.Match(text, pattern);
            Assert.IsTrue(match.Success, $"No {pattern} in: {text}");
            return match;
        }

        [Test]
        public void TheyGetAboutInFourWays()
        {
            CollectionAssert.AreEqual(
                new[] { MobMoves.Walks, MobMoves.Walks, MobMoves.Pipes, MobMoves.Digs, MobMoves.Floats, MobMoves.Walks, MobMoves.Walks },
                Kinds.Select(kind => Mob.Of(kind).Moves));
            Assert.IsTrue(Kinds.All(kind => Mob.Of(kind).Walks == (Mob.Of(kind).Moves == MobMoves.Walks)));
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
            // Until there is water, the Downpipe's and the Silt Diver's second thing is a second of their material. The
            // Button Thief has none of its own: it is what it stole.
            if (kind == MobKind.ButtonThief)
            {
                Assert.AreEqual(("Its stolen coins", ItemKind.None), (row[3], mob.Second));
            }
            else
            {
                string second = row[3].Contains("Until ")
                    ? Found(row[3], "Until (?:then|there is any,) a second (.+)$") : row[3].Split(':')[0];
                Assert.AreEqual(second.ToLowerInvariant(), Item.Of(mob.Second).Name.ToLowerInvariant());
            }
            string[] special = row[4].Split(new[] { ", " }, StringSplitOptions.None);
            Assert.AreEqual(special[0], Item.Of(mob.Special).Name);
            Assert.AreEqual(special[1], Item.Of(mob.Special).Rarity.ToString());
            Assert.AreEqual(mob.Stage, Item.Of(mob.Special).Stage);
            string[] odds = Row("sandbox/weapons-and-rarity.md", "## 6. ", $@"^\| {special[1]} \|");
            Assert.AreEqual(Number(Found(odds[1], @"^1 in (\d+)$")), Odds.OfSpecial(Item.Of(mob.Special).Rarity).B);
        }

        [Test]
        public void OneToThreeOfTheMaterialAndTheSecondThingOneInThree()
        {
            StringAssert.Contains("Always: coins and 1 to 3 of the material. Often: 1 in 3 of the second thing.", Text("sandbox/mobs.md"));
            Assert.AreEqual(1, Mob.LeastMaterial);
            Assert.AreEqual(3, Mob.MostMaterial);
            Assert.AreEqual((1, 3), (Odds.SecondThing.A, Odds.SecondThing.B));
        }

        [Test]
        public void ItDropsAsManyCoinsAsAMobOfItsStage([ValueSource(nameof(Kinds))] MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            string[] row = Row("sandbox/crafting-and-home.md", "### What comes in", $@"^\| {mob.Stage} \|");

            Assert.AreEqual(Number(row[1]), mob.Coins);
        }

        [Test]
        public void ItIsAsLargeAsTheTableSays([ValueSource(nameof(Kinds))] MobKind kind)
        {
            Mob mob = Mob.Of(kind);
            string[] row = Row("sandbox/mob-numbers.md", "### How large each is", $@"^\| {(int)kind} \|");

            Assert.AreEqual(Number(row[2]), mob.Width);
            Assert.AreEqual(Number(row[3]), mob.Height);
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
            List<string> rows = lines.Skip(first + 1).TakeWhile(line => !line.StartsWith("##"))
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
