using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class CraftingTests
    {
        private const ItemKind Timber = ItemKind.Timber, Scrap = ItemKind.Scrap, Oil = ItemKind.LampOil, Stone = ItemKind.Stone,
            Spring = ItemKind.BedSpring, Bar = ItemKind.BrassBar, Lamp = ItemKind.Lamp, Workbench = ItemKind.Workbench,
            Hand = ItemKind.StrayHand, Bow = ItemKind.Springbow;

        private static readonly ItemKind[] Nothing = new ItemKind[0], Bench = { ItemKind.Workbench }, Forge = { ItemKind.Forge2 };
        private static readonly Chest[] NoChests = new Chest[0];

        private static int Number(ItemKind made) =>
            Recipe.All.Single(recipe => recipe.Makes.Any(one => one.Kind == made)).Number;

        private static int Upgrading => Recipe.All.Single(recipe => recipe.UpgradesTo == 2).Number;

        private static Stack Of(ItemKind kind, int count) => new Stack(kind, count);

        private static Bag BagWith(params (int Place, ItemKind Kind, int Count)[] stacks)
        {
            var bag = new Bag();
            foreach ((int place, ItemKind kind, int count) in stacks)
                bag.Put(place, Of(kind, count));
            return bag;
        }

        private static Chest ChestWith(params (int Place, ItemKind Kind, int Count)[] stacks)
        {
            var chest = new Chest();
            foreach ((int place, ItemKind kind, int count) in stacks)
                chest.Put(place, Of(kind, count));
            return chest;
        }

        /// <summary>Every place of a bag as "9=2 Timber", favourites with a star.</summary>
        private static string Holds(Bag bag) => string.Join("; ", Enumerable.Range(0, Bag.Places).Where(i => !bag[i].IsNothing)
            .Select(i => $"{i}={bag[i].Count} {bag[i].Kind}{(bag.IsFavourite(i) ? "*" : "")}"));

        private static string Holds(Chest chest) => string.Join("; ", Enumerable.Range(0, Chest.Places)
            .Where(i => !chest[i].IsNothing).Select(i => $"{i}={chest[i].Count} {chest[i].Kind}"));

        private static string Names(IEnumerable<ItemCount> counts) =>
            string.Join(", ", counts.Select(one => $"{one.Count} {Item.Of(one.Kind).Name}"));

        /// <summary>A bag with every place taken by stones, but for those named.</summary>
        private static Bag FullBagWith(params (int Place, ItemKind Kind, int Count)[] stacks)
        {
            var bag = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                bag.Put(place, Of(Stone, 999));
            foreach ((int place, ItemKind kind, int count) in stacks)
                bag.Put(place, Of(kind, count));
            return bag;
        }

        [Test]
        public void MakingCostsExactlyTheRecipeAndPutsTheThingIntoTheBag()
        {
            Bag bag = BagWith((9, Timber, 12));
            int version = bag.Version;

            CraftAnswer answer = Crafting.Make(Number(Workbench), bag, NoChests, Nothing);

            Assert.IsTrue(answer.Yes);
            Assert.AreEqual("1=1 Workbench; 9=2 Timber", Holds(bag));
            Assert.AreNotEqual(version, bag.Version);
        }

        [Test]
        public void AskingWhetherItCanBeMadeChangesNothing()
        {
            Bag bag = BagWith((9, Timber, 12));
            Chest chest = ChestWith((0, Timber, 30));
            var before = (Holds(bag), Holds(chest), bag.Version, chest.Version);

            CraftAnswer answer = Crafting.Check(Number(Workbench), bag, new[] { chest }, Nothing);

            Assert.IsTrue(answer.Yes);
            Assert.AreEqual(4, answer.Times, "42 timber are enough four times.");
            Assert.AreEqual(before, (Holds(bag), Holds(chest), bag.Version, chest.Version));
        }

        [Test]
        public void WhatIsMissingIsToldByNameAndNumber()
        {
            Bag bag = BagWith((9, Scrap, 7));
            Chest chest = ChestWith((0, Spring, 2), (1, Scrap, 1));

            CraftAnswer answer = Crafting.Make(Number(Bow), bag, new[] { chest }, Bench);

            Assert.IsFalse(answer.Yes);
            Assert.AreEqual("2 Scrap, 4 Timber", Names(answer.Missing));
            Assert.AreEqual(ItemKind.None, answer.Station);
            Assert.AreEqual(0, answer.Times);
            Assert.AreEqual(("9=7 Scrap", "0=2 BedSpring; 1=1 Scrap"), (Holds(bag), Holds(chest)));
        }

        [Test]
        public void TheStationMustStandNearAndAForgeIsNoWorkbench()
        {
            Bag bag = BagWith((9, Scrap, 8));

            foreach (ItemKind[] near in new[] { Nothing, Forge })
            {
                CraftAnswer answer = Crafting.Make(Number(Hand), bag, NoChests, near);
                Assert.IsFalse(answer.Yes);
                Assert.AreEqual(Workbench, answer.Station);
                Assert.IsEmpty(answer.Missing);
                Assert.AreEqual(1, answer.Times);
            }
            Assert.AreEqual("9=8 Scrap", Holds(bag));
            Assert.IsTrue(Crafting.Make(Number(Hand), bag, NoChests, new[] { ItemKind.Forge2, Workbench }).Yes);
        }

        [Test]
        public void TheBagIsUsedBeforeTheChestsAndTheChestsInTheOrderGiven()
        {
            Bag bag = BagWith((9, Scrap, 1), (10, Oil, 1));
            Chest near = ChestWith((0, Scrap, 1), (1, Oil, 5)), far = ChestWith((0, Scrap, 5));

            Assert.IsTrue(Crafting.Make(Number(Lamp), bag, new[] { near, far }, Nothing).Yes);

            Assert.AreEqual(("1=2 Lamp", "1=5 LampOil", "0=5 Scrap"), (Holds(bag), Holds(near), Holds(far)));
        }

        [Test]
        public void WhatOneChestLacksTheNextOneGivesAndEveryNeedCounts()
        {
            Chest near = ChestWith((0, Scrap, 1), (1, Oil, 6)), far = ChestWith((0, Scrap, 9));

            Assert.AreEqual(5, Crafting.Check(Number(Lamp), new Bag(), new[] { near, far }, Nothing).Times, "The scrap is enough five times, the oil six.");
            Assert.IsTrue(Crafting.Make(Number(Lamp), new Bag(), new[] { near, far }, Nothing).Yes);

            Assert.AreEqual(("1=5 LampOil", "0=8 Scrap"), (Holds(near), Holds(far)));
        }

        [Test]
        public void TheRowsAreEmptiedBeforeTheQuickBarAndAChestFromItsEnd()
        {
            Bag bag = BagWith((2, Timber, 4), (9, Timber, 4), (30, Timber, 4));

            Assert.IsTrue(Crafting.Make(Number(Workbench), bag, NoChests, Nothing).Yes);
            Assert.AreEqual("1=1 Workbench; 2=2 Timber", Holds(bag));

            Chest chest = ChestWith((3, Timber, 8), (20, Timber, 8));
            Assert.IsTrue(Crafting.Make(Number(Workbench), new Bag(), new[] { chest }, Nothing).Yes);
            Assert.AreEqual("3=6 Timber", Holds(chest));
        }

        [Test]
        public void AFavouriteIsNeverUsedUp()
        {
            Bag bag = BagWith((9, Timber, 8), (10, Timber, 5));
            bag.Mark(9, Timber, true);

            CraftAnswer answer = Crafting.Make(Number(Workbench), bag, NoChests, Nothing);
            Assert.AreEqual("5 Timber", Names(answer.Missing));

            Chest chest = ChestWith((0, Timber, 6));
            Assert.IsTrue(Crafting.Make(Number(Workbench), bag, new[] { chest }, Nothing).Yes);
            Assert.AreEqual(("1=1 Workbench; 9=8 Timber*", "0=1 Timber"), (Holds(bag), Holds(chest)));
        }

        [Test]
        public void AChestMarkedNotForCraftingOrTakenAwayIsLeftAlone()
        {
            Chest marked = ChestWith((0, Timber, 20)), gone = new Chest();
            marked.SetNotForCrafting(true);
            gone.TakeAway();
            gone.Put(0, Of(Timber, 20));

            CraftAnswer answer = Crafting.Make(Number(Workbench), new Bag(), new[] { marked, gone, null }, Nothing);

            Assert.AreEqual("10 Timber", Names(answer.Missing));
            Assert.AreEqual(("0=20 Timber", "0=20 Timber"), (Holds(marked), Holds(gone)));
        }

        [Test]
        public void AChestNamedTwiceCountsOnce()
        {
            Chest chest = ChestWith((0, Timber, 6));

            CraftAnswer answer = Crafting.Make(Number(Workbench), new Bag(), new[] { chest, chest }, Nothing);

            Assert.AreEqual("4 Timber", Names(answer.Missing));
            Assert.AreEqual("0=6 Timber", Holds(chest));
        }

        [Test]
        public void IfTheResultDoesNotFitNothingIsTaken()
        {
            // One of the two lamps would still fit on the 998.
            Bag bag = FullBagWith((1, Lamp, 998), (9, Scrap, 5));
            Chest chest = ChestWith((0, Oil, 5));
            var before = (Holds(bag), Holds(chest), bag.Version, chest.Version);

            foreach (CraftAnswer answer in new[]
                { Crafting.Check(Number(Lamp), bag, new[] { chest }, Nothing), Crafting.Make(Number(Lamp), bag, new[] { chest }, Nothing) })
            {
                Assert.IsFalse(answer.Yes);
                Assert.IsTrue(answer.NoRoom);
                Assert.IsEmpty(answer.Missing);
            }
            Assert.AreEqual(before, (Holds(bag), Holds(chest), bag.Version, chest.Version));
        }

        [Test]
        public void TheSnipperRecipeGivesTheAxeAndTheHammerAndTheOldOnesGoIntoTheBag()
        {
            // What is spent leaves two free places, one for each old tool.
            Bag bag = FullBagWith((9, ItemKind.SnipperIron, 6), (10, Bar, 4));
            bag.Add(Of(ItemKind.Axe, 1));
            bag.Add(Of(ItemKind.Hammer, 1));

            Assert.IsTrue(Crafting.Make(Number(ItemKind.SnipperAxe), bag, NoChests, Forge).Yes);

            Assert.AreEqual((ItemKind.SnipperAxe, ItemKind.SnipperHammer), (bag.Worn(Tool.Axe).Kind, bag.Worn(Tool.Hammer).Kind));
            Assert.AreEqual((1, 1, 0, 0), (bag.CountOf(ItemKind.Axe), bag.CountOf(ItemKind.Hammer), bag.CountOf(Bar), bag.CountOf(ItemKind.SnipperIron)));
            Assert.AreEqual((0, 0), (bag.CountOf(ItemKind.SnipperAxe), bag.CountOf(ItemKind.SnipperHammer)));
        }

        [TestCase(7, 4)]
        [TestCase(6, 5)]
        [TestCase(7, 5)]
        public void WithRoomForOnlyOneOfTheOldToolsNothingIsMadeAndNothingChanges(int iron, int bars)
        {
            Bag bag = FullBagWith((9, ItemKind.SnipperIron, iron), (10, Bar, bars));
            bag.Add(Of(ItemKind.Axe, 1));
            bag.Add(Of(ItemKind.Hammer, 1));
            var before = (Holds(bag), bag.Version, bag.Worn(Tool.Axe), bag.Worn(Tool.Hammer));

            CraftAnswer answer = Crafting.Make(Number(ItemKind.SnipperAxe), bag, NoChests, Forge);

            Assert.IsFalse(answer.Yes);
            Assert.IsTrue(answer.NoRoom);
            Assert.AreEqual(before, (Holds(bag), bag.Version, bag.Worn(Tool.Axe), bag.Worn(Tool.Hammer)));
        }

        [TestCase(ItemKind.Stone, ItemKind.StoneWall)]
        [TestCase(ItemKind.Timber, ItemKind.TimberWall)]
        [TestCase(ItemKind.Brick, ItemKind.BrickWall)]
        [TestCase(ItemKind.Glass, ItemKind.GlassWall)]
        public void OneBlockMakesFourBackWallsByHand(ItemKind block, ItemKind wall)
        {
            var bag = new Bag();
            bag.Put(3, Of(block, 2));

            Assert.IsTrue(Crafting.Make(Number(wall), bag, NoChests, Nothing).Yes);

            Assert.AreEqual((1, 4), (bag.CountOf(block), bag.CountOf(wall)));
        }

        [Test]
        public void ABetterToolIsPutOnAsItIsMade()
        {
            Bag bag = Bag.ToStartWith();
            bag.Put(9, Of(ItemKind.BellBronze, 24));
            bag.Put(10, Of(Bar, 8));

            Assert.IsTrue(Crafting.Check(Number(ItemKind.BellPick), bag, NoChests, Forge).Yes);
            Assert.AreEqual(ItemKind.ScrapPick, bag.Worn(Tool.Pick).Kind, "Only asked.");
            Assert.IsTrue(Crafting.Make(Number(ItemKind.BellPick), bag, NoChests, Forge).Yes);
            Assert.AreEqual((ItemKind.BellPick, 1, 0), (bag.Worn(Tool.Pick).Kind, bag.CountOf(ItemKind.ScrapPick), bag.CountOf(ItemKind.BellPick)));
            Assert.IsTrue(Crafting.Make(Number(ItemKind.BellPick), bag, NoChests, Forge).Yes);
            Assert.AreEqual((ItemKind.BellPick, 1, 1), (bag.Worn(Tool.Pick).Kind, bag.CountOf(ItemKind.ScrapPick), bag.CountOf(ItemKind.BellPick)));
        }

        [Test]
        public void ThePlaceThatTheThingsLeaveMayTakeTheResult()
        {
            Bag bag = FullBagWith((30, Timber, 10));

            Assert.IsTrue(Crafting.Make(Number(Workbench), bag, NoChests, Nothing).Yes);

            Assert.AreEqual(Of(Workbench, 1), bag[30]);
        }

        private static int[] MissingRecipes => new[] { int.MinValue, -1, Recipe.All.Count, int.MaxValue };

        [Test]
        public void ARecipeThatDoesNotExistIsRefused([ValueSource(nameof(MissingRecipes))] int recipe)
        {
            Bag bag = BagWith((9, Timber, 50));
            bag.Put(1, Of(Hand, 1));

            foreach (CraftAnswer answer in new[]
            {
                Crafting.Check(recipe, bag, NoChests, Bench), Crafting.Make(recipe, bag, NoChests, Bench),
                Crafting.Upgrade(recipe, 1, Hand, bag, NoChests, Forge)
            })
            {
                Assert.IsFalse(answer.Yes);
                Assert.IsTrue(answer.WrongThing);
                Assert.IsEmpty(answer.Missing);
            }
            Assert.AreEqual("1=1 StrayHand; 9=50 Timber", Holds(bag));
        }

        [Test]
        public void TheHostMustSayWhatStandsNear()
        {
            Assert.Throws<ArgumentNullException>(() => Crafting.Check(0, null, NoChests, Nothing));
            Assert.Throws<ArgumentNullException>(() => Crafting.Check(0, new Bag(), null, Nothing));
            Assert.Throws<ArgumentNullException>(() => Crafting.Check(0, new Bag(), NoChests, null));
        }

        [Test]
        public void UpgradeInOreIsOnePriceUntilTheLastWeaponIsBetter()
        {
            Bag bag = BagWith((1, Lamp, 1));
            Assert.IsNull(Crafting.UpgradeInOre(bag));
            bag.Put(2, Of(Hand, 1));
            Assert.AreEqual((8, 16), Crafting.UpgradeInOre(bag));
            bag.Put(3, Of(ItemKind.BrassOre, 1));
            Assert.AreEqual((8, 16), Crafting.UpgradeInOre(bag));
            bag.Put(3, Of(ItemKind.BrassOre, 40));
            bag.Put(4, Of(Bar, 8));
            bag.Put(Bag.Places - 1, Of(Bow, 1), true);
            Assert.AreEqual((8, 16), Crafting.UpgradeInOre(bag));
            Assert.IsTrue(Crafting.Upgrade(Upgrading, 2, Hand, bag, NoChests, Forge).Yes);
            Assert.AreEqual((8, 16), Crafting.UpgradeInOre(bag));
            bag.Put(4, Of(Bar, 8));
            Assert.IsTrue(Crafting.Upgrade(Upgrading, Bag.Places - 1, Bow, bag, NoChests, Forge).Yes);
            Assert.IsNull(Crafting.UpgradeInOre(bag));
        }

        [Test]
        public void UpgradeInOreBuysWholeBatchesEvenWithDifferentPrices()
        {
            // Keep the game's numbered table untouched.
            Recipe TestRecipe(int stage, ItemCount[] makes, params ItemCount[] needs) =>
                (Recipe)Activator.CreateInstance(typeof(Recipe), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
                    null, new object[] { ItemKind.Forge2, 2, stage, makes, needs }, null);
            Recipe upgrade = TestRecipe(2, Array.Empty<ItemCount>(), new ItemCount(Bar, 7));
            Recipe smelt = TestRecipe(0, new[] { new ItemCount(Bar, 2) }, new ItemCount(ItemKind.BrassOre, 3));
            Assert.AreEqual((7, 12), Crafting.UpgradeInOre(upgrade, smelt));
        }

        [Test]
        public void AWeaponMadeStrongerKeepsAllElseAboutIt()
        {
            var weapon = new Thing(Hand, tuning: Tuning.Airy, colour: 7, parts: new Thing[] { Hand });
            var bag = BagWith((9, Bar, 3));
            bag.Put(4, new Stack(weapon, 1), true);
            Chest chest = ChestWith((0, Bar, 6));

            CraftAnswer answer = Crafting.Upgrade(Upgrading, 4, weapon, bag, new[] { chest }, Forge);

            Assert.IsTrue(answer.Yes);
            Assert.AreEqual(new Thing(Hand, 2, Tuning.Airy, 7, Hand), bag[4].Thing);
            Assert.IsTrue(bag.IsFavourite(4), "A favourite is made stronger, not used up.");
            Assert.AreEqual(("4=1 StrayHand*", "0=1 BrassBar"), (Holds(bag), Holds(chest)));
        }

        [Test]
        public void OutOfAStackOneIsMadeStronger()
        {
            var bag = BagWith((4, Hand, 3), (9, Bar, 24));
            bag.Mark(4, Hand, true);

            Assert.IsTrue(Crafting.Upgrade(Upgrading, 4, Hand, bag, NoChests, Forge).Yes);
            Assert.AreEqual(new Thing(Hand, 2), bag[1].Thing);
            Assert.AreEqual("1=1 StrayHand*; 4=2 StrayHand*; 9=16 BrassBar", Holds(bag));

            // The next one joins it.
            Assert.IsTrue(Crafting.Upgrade(Upgrading, 4, Hand, bag, NoChests, Forge).Yes);
            Assert.AreEqual("1=2 StrayHand*; 4=1 StrayHand*; 9=8 BrassBar", Holds(bag));
        }

        [Test]
        public void TheStrongerOneJoinsAFavouriteWhichStaysOneButNeverAFullStack()
        {
            var bag = BagWith((4, Hand, 3), (9, Bar, 16));
            bag.Put(20, new Stack(new Thing(Hand, 2), 98), true);

            Assert.IsTrue(Crafting.Upgrade(Upgrading, 4, Hand, bag, NoChests, Forge).Yes);
            Assert.AreEqual("4=2 StrayHand; 9=8 BrassBar; 20=99 StrayHand*", Holds(bag));

            Assert.IsTrue(Crafting.Upgrade(Upgrading, 4, Hand, bag, NoChests, Forge).Yes);
            Assert.AreEqual("1=1 StrayHand; 4=1 StrayHand; 20=99 StrayHand*", Holds(bag));
        }

        [Test]
        public void WithNoPlaceForTheStrongerOneNothingIsTaken()
        {
            Bag bag = FullBagWith((4, Hand, 2), (9, Bar, 9));
            var before = (Holds(bag), bag.Version);

            Assert.IsTrue(Crafting.Upgrade(Upgrading, 4, Hand, bag, NoChests, Forge).NoRoom);
            Assert.AreEqual(before, (Holds(bag), bag.Version));

            bag.Put(9, Of(Bar, 8));
            Assert.IsTrue(Crafting.Upgrade(Upgrading, 4, Hand, bag, NoChests, Forge).Yes, "The bars leave their place.");
            Assert.AreEqual(new Thing(Hand, 2), bag[9].Thing);
        }

        [Test]
        public void UpgradingTellsWhatIsMissingAndWhereItIsDone()
        {
            var bag = BagWith((4, Hand, 1), (9, Bar, 5));

            CraftAnswer answer = Crafting.Upgrade(Upgrading, 4, Hand, bag, NoChests, Bench);

            Assert.IsFalse(answer.Yes);
            Assert.AreEqual(ItemKind.Forge2, answer.Station);
            Assert.AreEqual("3 Brass bar", Names(answer.Missing));
            Assert.AreEqual("3 Brass bar", Names(Crafting.Check(Upgrading, bag, NoChests, Forge).Missing));
            Assert.AreEqual("4=1 StrayHand; 9=5 BrassBar", Holds(bag));
        }

        [Test]
        public void OnlyTheWeaponSeenAndNotYetThatStrongIsUpgraded()
        {
            var bag = BagWith((9, Bar, 50), (10, Timber, 1));
            bag.Put(4, Of(Hand, 1));
            bag.Put(5, new Stack(new Thing(Hand, 2), 1));
            bag.Put(6, new Stack(new Thing(Hand, 8), 1));
            var before = (Holds(bag), bag.Version);

            (int Recipe, int Place, Thing Seen, string Why)[] requests =
            {
                (Upgrading, 4, Bow, "another Thing is there now"),
                (Upgrading, 4, new Thing(Hand, tuning: Tuning.Long), "it is not quite the one seen"),
                (Upgrading, 3, Hand, "the place is empty"),
                (Upgrading, 3, null, "nothing"),
                (Upgrading, 0, Hand, "the tools' place"),
                (Upgrading, 48, Hand, "no such place"),
                (Upgrading, -1, Hand, "no such place"),
                (Upgrading, 5, new Thing(Hand, 2), "it is that strong already"),
                (Upgrading, 6, new Thing(Hand, 8), "it is stronger"),
                (Upgrading, 10, Timber, "no weapon"),
                (Number(Lamp), 4, Hand, "not a recipe that makes anything stronger"),
            };
            foreach ((int recipe, int place, Thing seen, string why) in requests)
            {
                CraftAnswer answer = Crafting.Upgrade(recipe, place, seen, bag, NoChests, Forge);
                Assert.IsFalse(answer.Yes, why);
                Assert.IsTrue(answer.WrongThing, why);
            }
            Assert.IsTrue(Crafting.Make(Upgrading, bag, NoChests, Forge).WrongThing, "Upgrading names the weapon.");
            Assert.AreEqual(before, (Holds(bag), bag.Version));
        }

        [Test]
        public void CanUpgradeSaysNoWithoutAWeaponThatCanBe()
        {
            var stronger = BagWith((9, Bar, 8));
            stronger.Put(4, new Stack(new Thing(Hand, 2), 1));
            foreach (Bag bag in new[] { BagWith((9, Bar, 8)), BagWith((9, Bar, 8), (10, Timber, 1)), stronger })
            {
                CraftAnswer answer = Crafting.Check(Upgrading, bag, NoChests, Forge);

                Assert.IsFalse(answer.Yes);
                Assert.IsTrue(answer.NoWeapon);
                Assert.IsFalse(answer.NoRoom || answer.WrongThing);
                Assert.AreEqual(0, answer.Times);
            }
        }

        [Test]
        public void WithoutAWeaponCanUpgradeStillSaysWhatElseIsMissing()
        {
            CraftAnswer answer = Crafting.Check(Upgrading, BagWith((9, Bar, 5)), NoChests, Bench);

            Assert.IsTrue(answer.NoWeapon);
            Assert.AreEqual(ItemKind.Forge2, answer.Station);
            Assert.AreEqual("3 Brass bar", Names(answer.Missing));
        }

        [Test]
        public void CanUpgradeSaysNoWhenTheStrongerOneWouldNotFit()
        {
            Bag bag = FullBagWith((4, Hand, 2), (9, Bar, 9));

            CraftAnswer answer = Crafting.Check(Upgrading, bag, NoChests, Forge);

            Assert.IsFalse(answer.Yes);
            Assert.IsTrue(answer.NoRoom);
            Assert.IsFalse(answer.NoWeapon);
            Assert.AreEqual(0, answer.Times);
        }

        [Test]
        public void OneWeaponThatCanBeUpgradedIsEnoughAndItIsDoneOnceAPress()
        {
            // The stack in place 4 has no room for its stronger one. The single one stays where it is.
            Bag bag = FullBagWith((4, Hand, 2), (5, Hand, 1), (9, Bar, 9));
            Chest chest = ChestWith((0, Bar, 30));
            var before = (Holds(bag), Holds(chest), bag.Version, chest.Version);

            CraftAnswer answer = Crafting.Check(Upgrading, bag, new[] { chest }, Forge);

            Assert.IsTrue(answer.Yes);
            Assert.IsFalse(answer.NoWeapon || answer.NoRoom);
            // Three weapons and bars for four: still 1.
            Assert.AreEqual(1, answer.Times);
            Assert.AreEqual(before, (Holds(bag), Holds(chest), bag.Version, chest.Version));
        }

        [Test]
        public void OneChosenPlaceCanBeAskedAboutBeforeItIsPressed()
        {
            Bag bag = FullBagWith((4, Hand, 2), (5, Hand, 1), (9, Bar, 9));
            var before = (Holds(bag), bag.Version);

            CraftAnswer fits = Crafting.CheckUpgrade(Upgrading, 5, Hand, bag, NoChests, Forge);

            Assert.IsTrue(fits.Yes);
            Assert.AreEqual(1, fits.Times);
            Assert.IsTrue(Crafting.CheckUpgrade(Upgrading, 4, Hand, bag, NoChests, Forge).NoRoom);
            Assert.IsTrue(Crafting.CheckUpgrade(Upgrading, 5, Bow, bag, NoChests, Forge).WrongThing);
            Assert.IsTrue(Crafting.CheckUpgrade(Number(Lamp), 5, Hand, bag, NoChests, Forge).WrongThing);
            Assert.AreEqual(ItemKind.Forge2, Crafting.CheckUpgrade(Upgrading, 5, Hand, bag, NoChests, Bench).Station);
            Assert.AreEqual(before, (Holds(bag), bag.Version));
        }

        [Test]
        public void NothingIsAskedWithoutABagChestsAndStations()
        {
            var requests = new (Bag Bag, Chest[] Chests, ItemKind[] Stations, string Missing)[]
            {
                (null, NoChests, Nothing, "bag"),
                (new Bag(), null, Nothing, "chests"),
                (new Bag(), NoChests, null, "stations"),
            };
            foreach (int recipe in new[] { -1, Number(Lamp), Upgrading })
                foreach ((Bag bag, Chest[] chests, ItemKind[] stations, string missing) in requests)
                    foreach (TestDelegate request in new TestDelegate[]
                    {
                        () => Crafting.Check(recipe, bag, chests, stations),
                        () => Crafting.Make(recipe, bag, chests, stations),
                        () => Crafting.Upgrade(recipe, 1, Hand, bag, chests, stations),
                        () => Crafting.CheckUpgrade(recipe, 1, Hand, bag, chests, stations),
                    })
                        Assert.AreEqual(missing, Assert.Throws<ArgumentNullException>(request).ParamName, $"recipe {recipe}");
        }
    }
}
