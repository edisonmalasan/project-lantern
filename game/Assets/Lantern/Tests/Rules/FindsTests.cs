using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What pots, chests and other finds give: docs/sandbox/finds.md.</summary>
    public sealed class FindsTests
    {
        private const int Rounds = 100_000;

        private static Rolls Fair(int start) => new Rolls(new Random(start).Next);

        // Every draw is the lowest: every chance comes true, the first row, the least of everything.
        private static Rolls Lucky => new Rolls(below => 0);

        private static readonly Func<ItemKind, bool> OwnsNothing = kind => false;

        private static string Sheet() => Sheets.Read("docs/sandbox/finds.md");

        // What a sentence of the sheet says, where the pattern has its brackets.
        private static string[] Says(string pattern)
        {
            Match match = Regex.Match(Sheet(), pattern);
            Assert.IsTrue(match.Success, $"The sheet no longer says: {pattern}");
            return match.Groups.Cast<Group>().Skip(1).Select(group => group.Value).ToArray();
        }

        private static List<string[]> Table(string from) => Sheets.Table(Sheet(), from);

        private static int Digits(string text) => int.Parse(new string(text.Where(char.IsDigit).ToArray()));

        private static int[] Numbers(string text) => Regex.Matches(text, "[0-9]+").Cast<Match>().Select(match => int.Parse(match.Value)).ToArray();

        private static ItemKind Named(string name) => Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1)
            .Single(kind => string.Equals(Item.Of(kind).Name, name, StringComparison.OrdinalIgnoreCase));

        private static (FindThing, ItemKind) Thing(string name)
        {
            var words = new Dictionary<string, FindThing>
            {
                ["Light"] = FindThing.Light, ["Special shots"] = FindThing.SpecialShots, ["Coins"] = FindThing.Coins,
                ["Metal"] = FindThing.Metal, ["Metal in the first World"] = FindThing.FirstWorldMetal, ["Material"] = FindThing.Material,
                ["Rest potion"] = FindThing.RestPotion, ["Another potion"] = FindThing.OtherPotion,
                ["Something special"] = FindThing.SomethingSpecial, ["The look of this place"] = FindThing.Look,
                ["Bent Farthing"] = FindThing.BentFarthing
            };
            return words.TryGetValue(name, out FindThing what) ? (what, ItemKind.None) : (FindThing.Item, Named(name));
        }

        // Within what chance allows: four times the usual spread.
        private static void Near(int count, int of, double chance, string what) =>
            Assert.AreEqual(of * chance, count, 4 * Math.Sqrt(of * chance * (1 - chance)) + 1, what);

        // The middle of "least to most", likewise.
        private static void Average(IReadOnlyCollection<int> amounts, int least, int most, string what)
        {
            Assert.AreEqual((least, most), (amounts.Min(), amounts.Max()), what);
            int wide = most - least + 1;
            Assert.AreEqual((least + most) / 2.0, amounts.Average(), 4 * Math.Sqrt((wide * wide - 1) / 12.0 / amounts.Count) + 0.001, what);
        }

        [Test]
        public void ThePlacesAreTheSheets()
        {
            var columns = new[] { "Roofline", "Under-streets", "Deep", "High and low" };
            CollectionAssert.AreEqual(Table("<!-- places -->").Select(row => (row[0], Digits(row[1]), row[2])),
                Finds.Places.Select(place => (place.Name, place.Stage, columns[(int)place.Column])));
            Assert.AreEqual((PotColumn.Roofline, PotColumn.UnderStreets), (Finds.Roofline.Column, Finds.UnderStreets.Column));
        }

        // What stands in the sheet and comes from a Mob that is in the game.
        private static ItemKind[] FromMobs(string cells, params Func<Mob, ItemKind>[] gives)
        {
            ItemKind[] there = Enum.GetValues(typeof(MobKind)).Cast<MobKind>().Where(kind => kind != MobKind.None)
                .SelectMany(kind => gives.Select(get => get(Mob.Of(kind)))).Where(kind => kind != ItemKind.None).Distinct().ToArray();
            return cells.Split('·').Select(cell => cell.Trim(' ', '*')).SelectMany(name =>
                there.Where(kind => string.Equals(Item.Of(kind).Name, name, StringComparison.OrdinalIgnoreCase))).ToArray();
        }

        [Test]
        public void ThePlacesOfTheLandsAreTheSheets()
        {
            var columns = new[] { "Roofline", "Under-streets", "Deep", "High and low" };
            int rows = 0;
            foreach (string[] row in Table("<!-- land places -->"))
            {
                // Those lands that the game has.
                if (!Enum.TryParse(row[0].Split(',')[0].Replace(" ", ""), out LandKind land))
                    continue;
                rows++;
                FindPlace place = Finds.Lands.Single(one => one.Land == land).Place;
                Assert.AreEqual((row[0], Digits(row[1]), row[2]), (place.Name, place.Stage, columns[(int)place.Column]));
                CollectionAssert.AreEqual(FromMobs(row[3], mob => mob.Material), place.Materials, row[0]);
                CollectionAssert.AreEqual(FromMobs(row[4] + "·" + row[5], mob => mob.Special, mob => mob.OtherSpecial), place.Specials, row[0]);
                Assert.IsNotEmpty(place.Materials, "or its chests cannot be opened");
            }
            Assert.AreEqual(Finds.Lands.Count, rows);
            Assert.GreaterOrEqual(rows, 2);
        }

        [Test]
        public void AFindHasThePlaceOfTheLandItStandsIn()
        {
            var world = new World(200, 200) { LowestGround = 100 };
            world.Fix(LandKind.SunkCity, new Area(0, 0, 50, 200));
            world.Fix(LandKind.OpenSky, new Area(60, 0, 10, 200));
            var objects = new WorldObjects(world);
            FindPlace At(int x, int y) => Finds.PlaceAt(world, objects, new Spot(x, y));

            Assert.AreSame(Finds.Roofline, At(10, 100));
            Assert.AreSame(Finds.UnderStreets, At(10, 99));
            Assert.AreEqual("Long Meadow", At(150, 100).Name);
            Assert.AreEqual("Caverns, in the World of step 2", At(150, 99).Name);
            Assert.AreSame(Finds.UnderStreets, At(65, 100), "a land without a row");
        }

        [Test]
        public void TheCoinsAreTheSheets()
        {
            List<string[]> pots = Table("<!-- pot coins -->");

            CollectionAssert.AreEqual(pots[0].Skip(1).Select(Digits), Finds.PotCoinsLeast);
            CollectionAssert.AreEqual(pots[1].Skip(1).Select(Digits), Finds.PotCoinsMost);
            CollectionAssert.AreEqual(Numbers(Regex.Match(Sheet(), "one Mob of a place's stage: ([0-9, ]+) for stages").Groups[1].Value), Finds.M);
        }

        [Test]
        public void EveryRowOfThePotTableIsTheSheets()
        {
            CollectionAssert.AreEqual(
                Table("<!-- pots -->").Select(row =>
                    $"{Thing(row[0])} {row[1]}-{row[2]} from {row[3]}: {string.Join(" ", row.Skip(4))}"),
                Finds.PotRows.Select(row =>
                    $"{(row.What, row.Item)} {row.Least}-{row.Most} from {row.Step}: {string.Join(" ", row.Weights)}"));
        }

        [Test]
        public void EveryRowOfTheChestTableIsTheSheets()
        {
            string Chance(string cell)
            {
                int[] numbers = Numbers(cell);
                return cell == "always" ? "0 1:1:0"
                    : cell.StartsWith("weight") ? $"{numbers[0]} 0:0:0"
                    : $"0 {numbers[0]}:{numbers[1]}:{numbers[2]}";
            }

            CollectionAssert.AreEqual(
                Table("<!-- chests -->").Select(row =>
                    $"{row[0]} {Thing(row[1])} {Digits(row[2])}-{Digits(row[3])} {Chance(row[4])} from {row[5]}"),
                Finds.ChestRows.Select(row =>
                    $"{row.Slot} {(row.What, row.Item)} {row.Least}-{row.Most} {row.Weight} {row.Odds.A}:{row.Odds.B}:{row.Odds.SureAt} from {row.Step}"));
        }

        [Test]
        public void TheMaterialsOfStep1AreTheSheets()
        {
            foreach (string[] row in Table("**Material in step 1"))
            {
                FindPlace place = row[0] == "Roofline" ? Finds.Roofline : Finds.UnderStreets;
                CollectionAssert.AreEquivalent(row[1].Split('·').Select(name => Named(name.Trim())), place.Materials, row[0]);
            }
            ItemKind also = Named(Says(@"the Under-streets \*([^*]+)\* counts too")[0]);
            CollectionAssert.AreEqual(new[] { also }, Finds.Roofline.Specials);
            CollectionAssert.AreEqual(new[] { also }, Finds.UnderStreets.Specials);
        }

        [Test]
        public void TheSpecialShotsAndRaritiesAreTheSheets()
        {
            List<string[]> shots = Sheets.Table(Sheets.Read("docs/sandbox/weapons-and-rarity.md"), "| Special shot |");
            CollectionAssert.AreEqual(new[] { ItemKind.RopeShot }, Finds.SpecialShots);
            foreach (ItemKind shot in Finds.SpecialShots)
                Assert.AreEqual(Digits(shots.Single(row => row[0] + " shot" == Item.Of(shot).Name)[3]), Item.Of(shot).Stage);

            Match ratio = Regex.Match(Sheet(), "([0-9]+) in 10 Ticking, ([0-9]+) in 10 Chiming");
            CollectionAssert.AreEqual(new[] { (Rarity.Ticking, Digits(ratio.Groups[1].Value)), (Rarity.Chiming, Digits(ratio.Groups[2].Value)) },
                Finds.SpecialRarities);
        }

        [Test]
        public void TheOtherFindsAndTheFlamesAreTheSheets()
        {
            Dictionary<string, string> finds = Table("## 4. The other finds").ToDictionary(row => row[0], row => row[1]);
            StringAssert.StartsWith("4 Scrap", finds["Scrap heap"]);
            StringAssert.StartsWith("1 bed spring", finds["Old bed"]);
            StringAssert.StartsWith("The weapon", finds["Street Lamp in the stone"]);
            Assert.AreEqual(new Stack(ItemKind.Scrap, 4), Finds.ScrapHeap);
            Assert.AreEqual(new Stack(ItemKind.BedSpring, 1), Finds.OldBed);
            StringAssert.StartsWith("1 flat stone, surely, for each player once", finds["Flat stone"]);
            Assert.AreEqual(new Stack(ItemKind.FlatStone, 1), Finds.FlatStone);
            Assert.AreEqual(new Stack(ItemKind.StreetLamp, 1), Finds.StreetLamp);

            Dictionary<string, string> flame = Table("### The spare flame").ToDictionary(row => row[0], row => row[1]);
            Assert.AreEqual(Numbers(flame["Gives"])[0], Finds.FlameHealth);
            // After the three numbers the cell says which stage that is.
            CollectionAssert.AreEqual(Numbers(flame["How many you can use"]).Take(3),
                new[] { Finds.MostFlames, Finds.StartHealth, Finds.StartHealth + Finds.MostFlames * Finds.FlameHealth });
        }

        [Test]
        public void AHundredThousandPotsGiveWhatTheSheetSays()
        {
            FindPlace[] oneOfEachColumn = Finds.Places.GroupBy(place => place.Column).Select(places => places.First()).ToArray();
            Assert.AreEqual(4, oneOfEachColumn.Length);
            foreach (FindPlace place in oneOfEachColumn)
                foreach (int step in new[] { 1, 2 })
                {
                    Rolls rolls = Fair(11 + step);
                    var amounts = new Dictionary<(FindThing, ItemKind), List<int>>();
                    var coins = new List<int>(Rounds);
                    for (int pot = 0; pot < Rounds; pot++)
                    {
                        Loot loot = Finds.Pot(place, step, false, rolls, 0);
                        coins.Add(loot.Coins);
                        Assert.AreEqual(loot.Light > 0 ? 0 : 1, loot.Things.Count, "One of these, always.");
                        var key = loot.Light > 0 ? (FindThing.Light, ItemKind.None)
                            : Finds.SpecialShots.Contains(loot.Things[0].Thing.Kind) ? (FindThing.SpecialShots, ItemKind.None)
                            : (FindThing.Item, loot.Things[0].Thing.Kind);
                        if (!amounts.TryGetValue(key, out List<int> list))
                            amounts.Add(key, list = new List<int>());
                        list.Add(loot.Light > 0 ? loot.Light : loot.Things[0].Count);
                    }

                    string where = $"{place.Name}, step {step}";
                    PotRow[] rows = Finds.PotRows.Where(row => row.Weights[(int)place.Column] > 0).ToArray();
                    int all = rows.Sum(row => row.Weights[(int)place.Column]);
                    Assert.AreEqual(rows.Length, amounts.Count, where);
                    foreach (PotRow row in rows)
                    {
                        List<int> got = amounts[(row.What, row.Item)];
                        Near(got.Count, Rounds, row.Weights[(int)place.Column] / (double)all, $"{where}: {row.What} {row.Item}");
                        Average(got, row.Least, row.Most, $"{where}: {row.What} {row.Item}");
                    }
                    if (step == 1)
                        Assert.IsTrue(coins.All(one => one == 0), "In step 1 there are no coins.");
                    else
                        Average(coins, Finds.PotCoinsLeast[place.Stage - 1], Finds.PotCoinsMost[place.Stage - 1], where);
                }
        }

        [Test]
        public void WhoseLightIsFullGetsLampOil()
        {
            Rolls rolls = Fair(3);
            int light = Finds.PotRows.TakeWhile(row => row.What != FindThing.Light).Sum(row => row.Weights[0]);
            // The draw that hits the row of Light, then the least.
            var first = true;
            Loot empty = Finds.Pot(Finds.Roofline, 1, false, new Rolls(below => Draw(ref first, light)), 0);
            first = true;
            Loot full = Finds.Pot(Finds.Roofline, 1, true, new Rolls(below => Draw(ref first, light)), 0);

            Assert.AreEqual((2, 0), (empty.Light, empty.Things.Count));
            Assert.AreEqual((0, new Stack(ItemKind.LampOil, 1)), (full.Light, full.Things.Single()));
            var oil = Enumerable.Range(0, 2000).Select(_ => Finds.Pot(Finds.Roofline, 1, true, rolls, 0))
                .Where(loot => loot.Things[0].Thing.Kind == ItemKind.LampOil).Select(loot => loot.Things[0].Count);
            int[] said = Says("you get ([0-9]+) to ([0-9]+) lamp oil instead").Select(int.Parse).ToArray();
            Assert.AreEqual((said[0], said[1]), (oil.Min(), oil.Max()));
        }

        private static int Draw(ref bool first, int at)
        {
            int drawn = first ? at : 0;
            first = false;
            return drawn;
        }

        // What a chest of step 1 or 2 held, by slot.
        private static (int Bars, Stack Material, Stack Fourth, bool Special) Sorted(Loot loot, FindPlace place)
        {
            var things = loot.Things.ToList();
            Stack material = things.Single(stack => place.Materials.Contains(stack.Thing.Kind));
            Stack fourth = things.Single(stack => Finds.ChestRows.Any(row => row.Slot == 4
                && (row.Item == stack.Thing.Kind || row.What == FindThing.SpecialShots && Finds.SpecialShots.Contains(stack.Thing.Kind))));
            return (things.Where(stack => stack.Thing.Kind == ItemKind.BrassBar).Sum(stack => stack.Count), material, fourth,
                things.Any(stack => place.Specials.Contains(stack.Thing.Kind)));
        }

        [Test]
        public void AHundredThousandChestsGiveWhatTheSheetSays()
        {
            foreach ((FindPlace place, int step, bool firstWorld) in new[]
                { (Finds.Roofline, 1, true), (Finds.UnderStreets, 1, true), (Finds.Roofline, 2, false), (Finds.UnderStreets, 2, false) })
            {
                Rolls rolls = Fair(23 + step);
                var chests = new List<(int Bars, Stack Material, Stack Fourth, bool Special)>(Rounds);
                var coins = new List<int>(Rounds);
                for (int chest = 0; chest < Rounds; chest++)
                {
                    // A new character each time, so that no count makes anything sure.
                    Loot loot = Finds.Chest(place, step, firstWorld, OwnsNothing, new BadLuck(), rolls, 0);
                    coins.Add(loot.Coins);
                    Assert.AreEqual(0, loot.Light);
                    chests.Add(Sorted(loot, place));
                    Assert.AreEqual(chests[chest].Special ? 4 : 3, loot.Things.Count);
                }

                string where = $"{place.Name}, step {step}";
                int m = Finds.M[place.Stage - 1];
                if (step == 1)
                    Assert.IsTrue(coins.All(one => one == 0), where);
                else
                    Average(coins, 3 * m, 5 * m, where);
                Average(chests.Select(chest => chest.Bars).ToArray(), firstWorld ? 1 : 2, firstWorld ? 2 : 3, where + ": bars");
                Average(chests.Select(chest => chest.Material.Count).ToArray(), 3, 5, where + ": material");
                foreach (ItemKind material in place.Materials)
                    Near(chests.Count(chest => chest.Material.Thing.Kind == material), Rounds, 1.0 / place.Materials.Count, $"{where}: {material}");
                Near(chests.Count(chest => chest.Special), Rounds, 1.0 / 3, where + ": something special");

                ChestRow[] fourths = Finds.ChestRows.Where(row => row.Slot == 4 && row.Step <= step).ToArray();
                Assert.AreEqual(100, fourths.Sum(row => row.Weight));
                foreach (ChestRow row in fourths)
                {
                    ItemKind kind = row.What == FindThing.SpecialShots ? ItemKind.RopeShot : row.Item;
                    int[] amounts = chests.Where(chest => chest.Fourth.Thing.Kind == kind).Select(chest => chest.Fourth.Count).ToArray();
                    Near(amounts.Length, Rounds, row.Weight / 100.0, $"{where}: {kind}");
                    Average(amounts, row.Least, row.Most, $"{where}: {kind}");
                }
            }
        }

        [Test]
        public void BeforeStep2OnlyTheFirstWorldHasMetalInItsChests()
        {
            Loot loot = Finds.Chest(Finds.Roofline, 1, false, kind => true, new BadLuck(), new Rolls(below => below - 1), 0);

            Assert.IsFalse(loot.Things.Any(stack => stack.Thing.Kind == ItemKind.BrassBar));
        }

        [Test]
        public void SomethingSpecialIsSureAtTheFifthChest()
        {
            var badLuck = new BadLuck();
            Rolls rolls = Fair(5);
            int found = 0, without = 0, longest = 0;
            for (int chest = 0; chest < Rounds; chest++)
            {
                without++;
                if (!Finds.Chest(Finds.Roofline, 1, true, OwnsNothing, badLuck, rolls, 0).Things.Any(stack => stack.Thing.Kind == ItemKind.NineSkips))
                    continue;
                found++;
                longest = Math.Max(longest, without);
                without = 0;
            }

            Assert.AreEqual(5, longest);
            // 1 + 2/3 + 4/9 + 8/27 + 16/81 chests for each, on average.
            Assert.AreEqual(211.0 / 81, Rounds / (double)found, 0.03);
        }

        [Test]
        public void WhoHasNineSkipsGetsBarsInstead()
        {
            int[] instead = Says("before that ([0-9]+) bars, as in slot 2, and in the first World ([0-9]+)").Select(int.Parse).ToArray();
            // With the lowest draws slot 2 gives the fewest: 1 in the first World, 2 elsewhere.
            foreach ((bool firstWorld, int step, int bars) in new[] { (true, 1, 1 + instead[1]), (false, 2, 2 + instead[0]) })
            {
                Loot loot = Finds.Chest(Finds.Roofline, step, firstWorld, kind => kind == ItemKind.NineSkips, new BadLuck(), Lucky, 0);

                Assert.IsFalse(loot.Things.Any(stack => stack.Thing.Kind == ItemKind.NineSkips));
                Assert.AreEqual(bars, loot.Things.Where(stack => stack.Thing.Kind == ItemKind.BrassBar).Sum(stack => stack.Count));
            }
        }

        [Test]
        public void ASpecialThingFromAChestEndsTheCountAtItsMob()
        {
            var badLuck = new BadLuck();
            Counter mob = Counter.Mob(ItemKind.NineSkips);
            badLuck.Happens(Odds.OfSpecial(Rarity.Ticking), mob, new Rolls(below => below - 1), 0);
            Assert.AreEqual(1, badLuck.Misses(mob));

            Finds.Chest(Finds.Roofline, 1, true, OwnsNothing, badLuck, Lucky, 0);

            Assert.AreEqual(0, badLuck.Misses(mob));
        }

        [Test]
        public void SomethingSpecialIsTickingOrChimingAndNeverWhatYouHave()
        {
            var list = new[] { "ticking", "another", "chiming", "striking" };
            Rarity Of(string name) => name == "chiming" ? Rarity.Chiming : name == "striking" ? Rarity.Striking : Rarity.Ticking;
            Rolls rolls = Fair(9);
            Dictionary<string, int> Picked(params string[] owned)
            {
                var picked = new Dictionary<string, int>();
                for (int i = 0; i < Rounds; i++)
                {
                    Assert.IsTrue(Finds.TryPickSpecial(list, Of, name => owned.Contains(name), rolls, out string one));
                    picked[one] = picked.TryGetValue(one, out int often) ? often + 1 : 1;
                }
                return picked;
            }

            Dictionary<string, int> all = Picked();
            Assert.AreEqual(3, all.Count, "Never a Striking thing.");
            Near(all["chiming"], Rounds, 0.3, "3 in 10 Chiming.");
            Near(all["ticking"], Rounds, 0.35, "Each of a Rarity alike.");
            Near(all["another"], Rounds, 0.35, "Each of a Rarity alike.");
            CollectionAssert.AreEquivalent(new[] { "ticking", "another" }, Picked("chiming").Keys, "Then the other Rarity.");
            CollectionAssert.AreEquivalent(new[] { "chiming" }, Picked("ticking", "another").Keys);
            Assert.IsFalse(Finds.TryPickSpecial(list, Of, name => name != "striking", rolls, out string none));
            Assert.IsNull(none);
            Assert.IsFalse(Finds.TryPickSpecial(new string[0], Of, name => false, rolls, out _));
        }

        [Test]
        public void AChestWithAFixedThingHoldsItAndOneMore()
        {
            Rolls rolls = Fair(13);
            for (int i = 0; i < 1000; i++)
            {
                Loot loot = Finds.FixedChest(ItemKind.GrumpyBox, Finds.Roofline, 1, true, OwnsNothing, rolls, 0);
                Assert.AreEqual(2, loot.Things.Count);
                Assert.AreEqual(new Stack(ItemKind.GrumpyBox, 1), loot.Things[0]);
                Assert.IsTrue(Finds.ChestRows.Any(row => row.Slot == 4 && row.Step == 1
                    && (row.Item == loot.Things[1].Thing.Kind || loot.Things[1].Thing.Kind == ItemKind.RopeShot)));
            }
        }

        [Test]
        public void WhoHasTheFixedThingGetsSlots1To4()
        {
            Loot loot = Finds.FixedChest(ItemKind.LowNote, Finds.UnderStreets, 1, true, kind => kind == ItemKind.LowNote, Lucky, 0);

            (int bars, _, _, bool special) = Sorted(loot, Finds.UnderStreets);
            Assert.AreEqual((3, 1, false), (loot.Things.Count, bars, special));
        }

        [Test]
        public void LuckChangesHowManyAndTheChanceButNotWhich()
        {
            Rolls rolls = Fair(17);
            int special = 0, oil = 0, scrapPots = 0, scrap = 0;
            for (int i = 0; i < Rounds; i++)
            {
                special += Sorted(Finds.Chest(Finds.Roofline, 1, true, OwnsNothing, new BadLuck(), rolls, 50), Finds.Roofline).Special ? 1 : 0;
                Loot pot = Finds.Pot(Finds.Roofline, 1, false, rolls, 50);
                if (pot.Light > 0)
                    continue;
                oil += pot.Things[0].Thing.Kind == ItemKind.LampOil ? 1 : 0;
                if (pot.Things[0].Thing.Kind != ItemKind.Scrap)
                    continue;
                scrapPots++;
                scrap += pot.Things[0].Count;
            }

            Near(special, Rounds, 0.5, "1 in 3 and half as much again.");
            Near(oil, Rounds, 0.3, "Which row comes is not Luck.");
            // 2 on average, and with half the draws the higher of two: 2 + 0.5 * (22/9 - 2).
            Assert.AreEqual(2 + 0.5 * 4 / 9, scrap / (double)scrapPots, 0.03);
        }

        [Test]
        public void GoodLuckGivesMoreOfEverythingInAChest()
        {
            Rolls rolls = Fair(19);
            var chests = Enumerable.Range(0, Rounds)
                .Select(_ => Finds.Chest(Finds.Roofline, 2, true, OwnsNothing, new BadLuck(), rolls, 50))
                .Select(loot => (loot.Coins, Sorted: Sorted(loot, Finds.Roofline))).ToArray();
            double Lamps() => chests.Where(chest => chest.Sorted.Fourth.Thing.Kind == ItemKind.Lamp).Average(chest => chest.Sorted.Fourth.Count);

            // Half the draws take the higher of two, so the middle moves up by half of what that gains.
            Assert.AreEqual(16 + 0.5 * (444.0 / 81 - 4), chests.Average(chest => chest.Coins), 0.05, "12 to 20 coins");
            Assert.AreEqual(1.5 + 0.5 * 0.25, chests.Average(chest => chest.Sorted.Bars), 0.01, "1 to 2 bars");
            Assert.AreEqual(4 + 0.5 * 4 / 9, chests.Average(chest => chest.Sorted.Material.Count), 0.02, "3 to 5");
            Assert.AreEqual(4 + 0.5 * 4 / 9, Lamps(), 0.03, "3 to 5 lamps");

            var pots = Enumerable.Range(0, Rounds).Select(_ => Finds.Pot(Finds.Roofline, 2, true, rolls, 50)).ToArray();
            Assert.AreEqual(1.5 + 0.5 * 0.25, pots.Average(pot => pot.Coins), 0.01, "1 to 2 coins");
            Assert.AreEqual(1.5 + 0.5 * 0.25, pots.Where(pot => pot.Things.Count == 1 && pot.Things[0].Thing.Kind == ItemKind.CandleWax)
                .Average(pot => pot.Things[0].Count), 0.02, "1 to 2 candle wax");
        }

        [Test]
        public void ARowIsChosenByItsWeight()
        {
            int[] drawn = new int[3];
            for (int at = 0; at < 6; at++)
                drawn[new Rolls(below => at % below).OneOf(new[] { 2, 0, 4 })]++;

            CollectionAssert.AreEqual(new[] { 2, 0, 4 }, drawn);
            Assert.Throws<ArgumentNullException>(() => Lucky.OneOf(null));
            Assert.Throws<ArgumentOutOfRangeException>(() => Lucky.OneOf(new[] { 3, -1 }));
            Assert.Throws<ArgumentException>(() => Lucky.OneOf(new[] { 0, 0 }));
        }

        [Test]
        public void StepsWithoutTheirItemsAreRefused()
        {
            foreach (int step in new[] { 0, Finds.LastStep + 1 })
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => Finds.Pot(Finds.Roofline, step, false, Lucky, 0));
                Assert.Throws<ArgumentOutOfRangeException>(() => Finds.Chest(Finds.Roofline, step, true, OwnsNothing, new BadLuck(), Lucky, 0));
                Assert.Throws<ArgumentOutOfRangeException>(() => Finds.FixedChest(ItemKind.LowNote, Finds.Roofline, step, true, OwnsNothing, Lucky, 0));
            }
        }

        [Test]
        public void APlaceWhoseMobsAreNotBuiltHasNoChest() =>
            Assert.Throws<ArgumentException>(() => Finds.Chest(Finds.Places[2], 1, true, OwnsNothing, new BadLuck(), Lucky, 0));

        [Test]
        public void FriendsWithin20BlocksShareInAPot()
        {
            var pot = new Spot(10, 10);
            Body At(float x, float y) => new Body(x, y, 0.8f, 1.8f);

            Assert.AreEqual(float.Parse(Says("every friend within ([0-9]+) Blocks")[0]), Finds.PotReach);
            Assert.IsTrue(Finds.SharesAPot(pot, At(30.5f, 10.5f)));
            Assert.IsFalse(Finds.SharesAPot(pot, At(30.6f, 10.5f)));
            Assert.IsTrue(Finds.SharesAPot(pot, At(10.5f, -9.5f)));
            Assert.IsFalse(Finds.SharesAPot(pot, At(25.5f, 25.5f)));
            Assert.IsFalse(Finds.SharesAPot(pot, At(float.NaN, 10f)));
        }
    }
}
