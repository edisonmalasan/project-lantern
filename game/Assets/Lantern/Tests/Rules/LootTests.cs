using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Drops: docs/sandbox/weapons-and-rarity.md, section 6.</summary>
    public sealed class LootTests
    {
        private const ItemKind Scrap = ItemKind.Scrap, Felt = ItemKind.Felt, Special = ItemKind.NineSkips;

        private static Rolls Fair(int start) => new Rolls(new Random(start).Next);

        // Every draw is the lowest: every chance comes true, and there is the least of everything.
        private static Rolls Lucky => new Rolls(below => 0);

        // Every draw is the highest: only what is sure comes, and there is the most of it.
        private static Rolls Unlucky => new Rolls(below => below - 1);

        private static readonly Counter Mob = Counter.Mob(Special), Look = Counter.Look(1), Chest = Counter.ChestSpecial,
            Farthing = Counter.BentFarthing;

        private static List<string[]> Odds6() => Sheets.Table(Sheets.Read("docs/sandbox/weapons-and-rarity.md"),
            "| Rarity of the special thing");

        private static Rarity Named(string name) => (Rarity)Enum.Parse(typeof(Rarity), name.Replace(" ", ""), true);

        private static int Digits(string text) => int.Parse(new string(text.Where(char.IsDigit).ToArray()));

        [Test]
        public void TheOddsOfASpecialThingAreTheSheets()
        {
            List<string[]> rows = Odds6();

            Assert.AreEqual(5, rows.Count, "All but Quiet.");
            foreach (string[] row in rows)
            {
                Odds odds = Odds.OfSpecial(Named(row[0]));
                Assert.AreEqual((1, Digits(row[1].Replace("1 in ", "")), Digits(row[2])), (odds.A, odds.B, odds.SureAt), row[0]);
            }
            Assert.Throws<ArgumentOutOfRangeException>(() => Odds.OfSpecial(Rarity.Quiet));
            Assert.AreEqual((1, 1), (Odds.Always.A, Odds.Always.B));
            Assert.AreEqual((1, 3, 0), (Odds.SecondThing.A, Odds.SecondThing.B, Odds.SecondThing.SureAt));
        }

        [Test]
        public void AHundredThousandKillsBringASpecialThingAsOftenAsTheSheetSays()
        {
            foreach (string[] row in Odds6())
            {
                Odds odds = Odds.OfSpecial(Named(row[0]));
                var badLuck = new BadLuck();
                Rolls rolls = Fair(7);
                int found = 0, without = 0, longest = 0;
                for (int kill = 0; kill < 100_000; kill++)
                {
                    without++;
                    if (!badLuck.Happens(odds, Mob, rolls, 0))
                        continue;
                    found++;
                    longest = Math.Max(longest, without);
                    without = 0;
                }

                Assert.AreEqual(Digits(row[3]), 100_000.0 / found, 0.08 * Digits(row[3]), row[0]);
                Assert.AreEqual(Digits(row[2]), longest, $"{row[0]}: certain at, and never later.");
            }
        }

        [Test]
        public void AtTheSureTryItComesAndTheCountStartsAgain()
        {
            var badLuck = new BadLuck();
            var odds = new Odds(1, 10, 20);
            for (int round = 0; round < 2; round++)
            {
                for (int miss = 1; miss < 20; miss++)
                {
                    Assert.IsFalse(badLuck.Happens(odds, Mob, Unlucky, 0));
                    Assert.AreEqual(miss, badLuck.Misses(Mob));
                }
                Assert.IsTrue(badLuck.Happens(odds, Mob, Unlucky, 0));
                Assert.AreEqual(0, badLuck.Misses(Mob));
            }
            Assert.IsFalse(badLuck.Happens(odds, Mob, Unlucky, 0));
            Assert.IsTrue(badLuck.Happens(odds, Mob, Lucky, 0));
            Assert.AreEqual(0, badLuck.Misses(Mob), "Luck ends a row of misses too.");
        }

        [Test]
        public void WithoutASureTryNothingBecomesCertain()
        {
            var badLuck = new BadLuck();
            for (int attempt = 0; attempt < 500; attempt++)
                Assert.IsFalse(badLuck.Happens(Odds.SecondThing, Mob, Unlucky, 50));
        }

        [Test]
        public void EachThingHasACountOfItsOwn()
        {
            var badLuck = new BadLuck();
            Counter[] counters = { Mob, Counter.Mob(Felt), Look, Counter.Look(2), Chest, Farthing };
            var odds = new Odds(1, 10, 20);
            for (int i = 0; i < counters.Length; i++)
                for (int miss = 0; miss <= i; miss++)
                    badLuck.Happens(odds, counters[i], Unlucky, 0);

            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, counters.Select(badLuck.Misses));

            // The thing came from somewhere else: its count ends.
            badLuck.Forget(Chest);
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 0, 6 }, counters.Select(badLuck.Misses));
        }

        [Test]
        public void EveryLineIsRolledByItself()
        {
            LootLine[] lines =
            {
                new LootLine(Scrap, 1, 3, Odds.Always), new LootLine(Felt, 1, 1, Odds.SecondThing),
                new LootLine(Special, 1, 1, new Odds(1, 10, 20), Mob), LootLine.Coins(4, 6),
            };
            var badLuck = new BadLuck();
            Rolls rolls = Fair(11);
            var scrap = new int[4];
            int felt = 0, special = 0;
            long coins = 0;
            for (int kill = 0; kill < 100_000; kill++)
            {
                Loot loot = Loot.Roll(lines, badLuck, rolls, 0);
                scrap[loot.Things.Single(stack => stack.Kind == Scrap).Count]++;
                felt += loot.Things.Count(stack => stack.Kind == Felt);
                special += loot.Things.Count(stack => stack.Kind == Special);
                Assert.That(loot.Coins, Is.InRange(4, 6));
                coins += loot.Coins;
            }

            Assert.AreEqual(0, scrap[0]);
            for (int count = 1; count <= 3; count++)
                Assert.AreEqual(1 / 3.0, scrap[count] / 100_000.0, 0.01, $"{count} scrap");
            Assert.AreEqual(1 / 3.0, felt / 100_000.0, 0.01);
            Assert.AreEqual(1 / 8.78, special / 100_000.0, 0.005);
            Assert.AreEqual(5, coins / 100_000.0, 0.02);
        }

        [Test]
        public void TheLeastAndTheMostAreTheLines()
        {
            LootLine[] lines = { new LootLine(Scrap, 2, 5, Odds.Always), new LootLine(Felt, 1, 4, Odds.SecondThing), LootLine.Coins(3, 9) };

            Loot most = Loot.Roll(lines, new BadLuck(), Unlucky, 0);
            Loot least = Loot.Roll(lines, new BadLuck(), Lucky, 0);

            Assert.AreEqual(("5 Scrap", 9), (Said(most), most.Coins));
            Assert.AreEqual(("2 Scrap, 1 Felt", 3), (Said(least), least.Coins));
        }

        private static string Said(Loot loot) => string.Join(", ", loot.Things.Select(stack => $"{stack.Count} {stack.Kind}"));

        [Test]
        public void LuckHelpsTheChanceAndTheAmount()
        {
            Rolls rolls = Fair(3);
            var badLuck = new BadLuck();
            int found = 0, lines = 0;
            long many = 0;
            for (int i = 0; i < 100_000; i++)
            {
                found += badLuck.Happens(new Odds(1, 10), null, rolls, 50) ? 1 : 0;
                many += Loot.Roll(new[] { new LootLine(Scrap, 1, 3, Odds.Always) }, badLuck, rolls, 50).Things[0].Count;
                lines += Loot.Roll(new[] { new LootLine(Felt, 1, 1, Odds.SecondThing) }, badLuck, rolls, 50).Things.Count;
            }

            Assert.AreEqual(0.15, found / 100_000.0, 0.005);
            Assert.AreEqual(0.5, lines / 100_000.0, 0.007, "A line of 1 in 3, and half as much again.");
            // Half of the time a second draw, and the higher is kept: 2 + half of 4/9.
            Assert.AreEqual(2 + 2 / 9.0, many / 100_000.0, 0.01);
        }

        [Test]
        public void BadLuckMakesTheChanceAndTheAmountSmaller()
        {
            Rolls rolls = Fair(5);
            var badLuck = new BadLuck();
            int lines = 0;
            long many = 0;
            for (int i = 0; i < 100_000; i++)
            {
                many += Loot.Roll(new[] { new LootLine(Scrap, 1, 3, Odds.Always) }, badLuck, rolls, -20).Things[0].Count;
                lines += Loot.Roll(new[] { new LootLine(Felt, 1, 1, Odds.SecondThing) }, badLuck, rolls, -20).Things.Count;
            }

            // 1 in 3, less a fifth.
            Assert.AreEqual(4.0 / 15, lines / 100_000.0, 0.007);
            // A fifth of the time a second draw, and the lower is kept: 2 less a fifth of 4/9.
            Assert.AreEqual(2 - 0.2 * 4 / 9, many / 100_000.0, 0.01);
        }

        [Test]
        public void AChanceThatLuckLiftsAbove1IsSure()
        {
            var badLuck = new BadLuck();

            // 9 in 10 and half as much again, with the worst draw there is.
            Assert.IsTrue(badLuck.Happens(new Odds(9, 10, 18), Mob, Unlucky, 50));
            Assert.IsFalse(badLuck.Happens(new Odds(9, 10, 18), Mob, Unlucky, 0));
            Assert.AreEqual(1, badLuck.Misses(Mob));
        }

        [Test]
        public void ACountOfOnlyOneKindNamesNothing()
        {
            foreach (Counter only in new[] { Chest, Farthing })
            {
                var badLuck = new BadLuck();
                badLuck.Happens(new Odds(1, 10), only, Unlucky, 0);
                byte[] body = badLuck.Pack();
                // After the letter, the version and how many: what it counts, and which.
                body[5] = 1;
                uint number = 2166136261;
                for (int i = 0; i < body.Length - 4; i++)
                    number = unchecked((number ^ body[i]) * 16777619);
                BitConverter.GetBytes(number).CopyTo(body, body.Length - 4);

                Assert.Throws<InvalidDataException>(() => new BadLuck().Unpack(body), only.ToString());
            }
        }

        [Test]
        public void TheCountsAreKeptAsBytesForTheCharactersFile()
        {
            var badLuck = new BadLuck();
            for (int miss = 0; miss < 3; miss++)
                badLuck.Happens(new Odds(1, 10, 20), Mob, Unlucky, 0);
            badLuck.Happens(new Odds(1, 4, 4), Look, Unlucky, 0);

            var read = new BadLuck();
            read.Unpack(badLuck.Pack());

            Assert.AreEqual((3, 1, 0), (read.Misses(Mob), read.Misses(Look), read.Misses(Chest)));
        }

        // Written today, and kept for ever: a later game must still read it. 3 misses at Nine Skips' Mob, 1 for a look.
        private const string Kept = "TQECAAEdAAMAAwEAAQCXfPFh";

        [Test]
        public void TheCountsOfTodayCanStillBeRead()
        {
            var badLuck = new BadLuck();

            badLuck.Unpack(Convert.FromBase64String(Kept));

            Assert.AreEqual((3, 1), (badLuck.Misses(Mob), badLuck.Misses(Look)));
        }

        [Test]
        public void DamagedCountsAreRefusedAndChangeNothing()
        {
            var badLuck = new BadLuck();
            badLuck.Happens(new Odds(1, 10, 20), Chest, Unlucky, 0);
            byte[] good = Convert.FromBase64String(Kept);
            var bad = new List<byte[]> { new byte[0], new byte[3], good.Take(good.Length - 1).ToArray() };
            for (int place = 0; place < good.Length; place++)
            {
                byte[] changed = good.ToArray();
                changed[place] ^= 0x40;
                bad.Add(changed);
            }
            // With a right check number, but what cannot be.
            byte[] Closed(params byte[] bytes)
            {
                uint number = 2166136261;
                foreach (byte one in bytes)
                    number = unchecked((number ^ one) * 16777619);
                return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
            }
            bad.Add(Closed((byte)'X', 1, 0, 0));
            bad.Add(Closed((byte)'M', 2, 0, 0));
            bad.Add(Closed((byte)'M', 1, 1, 0));
            bad.Add(Closed((byte)'M', 1, 0, 0, 9));
            bad.Add(Closed((byte)'M', 1, 1, 0, 9, 0, 0, 1, 0));
            bad.Add(Closed((byte)'M', 1, 1, 0, 0, 0, 0, 1, 0));
            bad.Add(Closed((byte)'M', 1, 1, 0, 1, 30, 0, 0, 0));
            bad.Add(Closed((byte)'M', 1, 2, 0, 3, 1, 0, 1, 0, 3, 1, 0, 2, 0));

            foreach (byte[] bytes in bad)
            {
                Assert.Throws<InvalidDataException>(() => badLuck.Unpack(bytes), Convert.ToBase64String(bytes));
                Assert.AreEqual((1, 0), (badLuck.Misses(Chest), badLuck.Misses(Mob)));
            }
            Assert.Throws<ArgumentNullException>(() => badLuck.Unpack(null));
        }

        [Test]
        public void WhatCannotBeAChanceOrALineIsRefused()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Odds(-1, 3));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Odds(1, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Odds(1, 3, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new LootLine(Scrap, 0, 3, Odds.Always));
            Assert.Throws<ArgumentOutOfRangeException>(() => new LootLine(Scrap, 3, 2, Odds.Always));
            Assert.Throws<ArgumentNullException>(() => Loot.Roll(null, new BadLuck(), Lucky, 0));
            Assert.Throws<ArgumentNullException>(() => Loot.Roll(new LootLine[0], null, Lucky, 0));
            Assert.Throws<ArgumentNullException>(() => Loot.Roll(new LootLine[0], new BadLuck(), null, 0));
        }
    }
}
