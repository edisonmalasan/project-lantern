using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Rarity: docs/sandbox/weapons-and-rarity.md, sections 2 and 3.</summary>
    public sealed class RarityTests
    {
        private static string Weapons => Sheets.Read("docs/sandbox/weapons-and-rarity.md");

        private static Rarity Named(string name) => (Rarity)Enum.Parse(typeof(Rarity), name.Replace(" ", ""), true);

        [Test]
        public void TheSixRaritiesAreTheSheets()
        {
            // How the sheet names each frame.
            var frames = new Dictionary<string, RarityFrame>
            {
                { "Plain round rim", RarityFrame.PlainRound }, { "2 notches", RarityFrame.TwoNotches },
                { "3 notches", RarityFrame.ThreeNotches }, { "Toothed gear", RarityFrame.ToothedGear },
                { "Twelve points", RarityFrame.TwelvePoints }, { "black disc", RarityFrame.BlackDisc },
            };
            List<string[]> rows = Sheets.Table(Weapons, "## 3. Rarity");

            Assert.AreEqual(rows.Count, Enum.GetValues(typeof(Rarity)).Length);
            foreach (string[] row in rows)
            {
                Rarity rarity = Named(row[1]);
                RarityMark mark = RarityMark.Of(rarity);
                Assert.AreEqual((int.Parse(row[0]), row[1], rarity), (mark.Number, mark.Name, mark.Rarity));
                Assert.AreEqual(frames.Single(frame => row[3].Contains(frame.Key)).Value, mark.Frame, row[1]);
            }
        }

        [Test]
        public void NoTwoRaritiesLookAlikeWithoutColour()
        {
            RarityMark[] marks = Enum.GetValues(typeof(Rarity)).Cast<Rarity>().Select(RarityMark.Of).ToArray();

            CollectionAssert.AllItemsAreUnique(marks.Select(mark => mark.Frame));
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, marks.Select(mark => mark.Number));
            Assert.Throws<ArgumentOutOfRangeException>(() => RarityMark.Of(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => RarityMark.Of((Rarity)7));
        }

        [Test]
        public void AWeaponOrAMobsSpecialThingHasTheRarityOfItsSheetAndEverythingElseIsQuiet()
        {
            var weapons = Regex.Matches(Weapons, @"^\*\*\d+\. (.+?)\*\* · (.+?) · stage", RegexOptions.Multiline)
                .Cast<Match>().ToDictionary(match => match.Groups[1].Value, match => Named(match.Groups[2].Value));
            // And the last column of the Mobs' drops: "Felt Soles, Ticking".
            foreach (string[] row in Sheets.Table(Sheets.Read("docs/sandbox/mobs.md"), "## 5. Drops"))
            {
                Match special = Regex.Match(row[4], @"^([^,(]+), (Ticking|Chiming|Striking|Midnight)");
                if (special.Success && !weapons.ContainsKey(special.Groups[1].Value))
                    weapons.Add(special.Groups[1].Value, Named(special.Groups[2].Value));
            }
            // And the table of all weapons: "| 2 | 43 | Sleepy Bells | Flock | Ticking | 2 |".
            foreach (Match row in Regex.Matches(Sheets.Read("docs/sandbox/weapons-by-step.md"),
                @"^\| \d+ \| \d+ \| ([^|*]+?)(?: \*\*new\*\*)? \| \w+ \| (Ticking|Chiming|Striking|Midnight) \| \d+ \|", RegexOptions.Multiline))
                if (!weapons.ContainsKey(row.Groups[1].Value))
                    weapons.Add(row.Groups[1].Value, Named(row.Groups[2].Value));
            // The Meadow's sheet says it in a sentence.
            Match boots = Regex.Match(Sheets.Read("docs/sandbox/meadow-mobs.md"), @"(Bouncing Boots) are (\w+), stage 1");
            weapons.Add(boots.Groups[1].Value, Named(boots.Groups[2].Value));
            // Its other special things say how rare they are, and the odds are the Rarity's.
            foreach (Match special in Regex.Matches(Sheets.Read("docs/sandbox/meadow-mobs.md"), @"Special: \*([^*]+)\*[^|:]*?, 1 in (\d+)"))
                if (!weapons.ContainsKey(special.Groups[1].Value))
                    weapons.Add(special.Groups[1].Value, Enum.GetValues(typeof(Rarity)).Cast<Rarity>()
                        .First(rarity => rarity > Rarity.Quiet && Odds.OfSpecial(rarity).B == int.Parse(special.Groups[2].Value)));
            // So do those of the lands: "Special: *One More Coat* (to wear: ...), 1 in 25".
            foreach (Match special in Regex.Matches(Sheets.Read("docs/sandbox/first-lands-mobs.md"), @"(?:Special: |; )\*([^*]+)\*[^|*]*?,? 1 in (\d+)"))
                if (!weapons.ContainsKey(special.Groups[1].Value.TrimEnd(',')))
                    weapons.Add(special.Groups[1].Value.TrimEnd(','), Enum.GetValues(typeof(Rarity)).Cast<Rarity>()
                        .First(rarity => rarity > Rarity.Quiet && Odds.OfSpecial(rarity).B == int.Parse(special.Groups[2].Value)));
            // What Great-Uncle Gulp gives, in one sentence and in the table of his weapons.
            string gulp = Sheets.Read("docs/sandbox/boss-fights.md");
            Match gifts = Regex.Match(gulp, @"\*(Soft Landing)\* and his four weapons are (\w+), stage 2");
            Assert.IsTrue(gifts.Success, "The sheet does not say how rare Great-Uncle Gulp's gifts are.");
            weapons.Add(gifts.Groups[1].Value, Named(gifts.Groups[2].Value));
            foreach (ItemKind kind in Uncle.Prize.Weapons)
            {
                StringAssert.Contains($"| **{Item.Of(kind).Name}** (was ", gulp);
                weapons.Add(Item.Of(kind).Name, Named(gifts.Groups[2].Value));
            }
            Item[] items = Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1).Select(Item.Of).ToArray();

            foreach (Item item in items)
                Assert.AreEqual(weapons.TryGetValue(item.Name, out Rarity rarity) ? rarity : Rarity.Quiet, item.Rarity, item.Name);
            Assert.GreaterOrEqual(items.Count(item => weapons.ContainsKey(item.Name)), 5, "The sheet was not read.");
            Assert.AreEqual(Rarity.Ticking, Item.Of(ItemKind.NineSkips).Rarity);
        }
    }
}
