using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // 3F.3 and docs/sandbox/screens-two.md, Crafting: what a player's crafting page shows, on Host and Guest alike.
    public sealed partial class WorldMessagesTests
    {
        private static ItemKind MadeBy(CraftRow row) => row.Recipe.UpgradesTo > 0 ? ItemKind.None : row.Recipe.Makes[0].Kind;

        private static CraftRow RowFor(CraftPage page, ItemKind made) => page.Rows.Single(row => MadeBy(row) == made);

        private static ItemKind[] MadeOn(CraftPage page) => page.Rows.Select(MadeBy).ToArray();

        private void Stands(ItemKind station, int column) => objects.Put(new WorldObject(station, new Spot(column, Ground)));

        [Test]
        public void UpgradeInOreIsTheSameFarFromTheForgeOnBothPcs()
        {
            Pc wick = JoinedHere(9, 160.5f, With(new Stack(ItemKind.StrayHand, 1)));
            Pc reed = Joined(1, character: With(new Stack(ItemKind.StrayHand, 1)));
            Assert.AreEqual((8, 16), Crafting.UpgradeInOre(wick.Character.Bag));
            Assert.AreEqual((8, 16), Crafting.UpgradeInOre(reed.Character.Bag));
        }

        [Test]
        public void ARecipeShowsOnceAMaterialOfItWasHeld()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f, With(new Stack(ItemKind.Timber, 10)));

            CollectionAssert.IsEmpty(reed.Guest.CraftingPage(reed.Body).Rows, "nothing yet: pick up some things first");
            ItemKind[] shown = MadeOn(wick.Guest.CraftingPage(wick.Body));
            CollectionAssert.IsSubsetOf(new[] { ItemKind.Workbench, ItemKind.Platform, ItemKind.TimberWall, ItemKind.Chest }, shown);
            CollectionAssert.DoesNotContain(shown, ItemKind.BrassBar);
            CollectionAssert.DoesNotContain(shown, ItemKind.Glass);
            foreach (CraftRow row in wick.Guest.CraftingPage(wick.Body).Rows)
                Assert.IsTrue(row.Uses(ItemKind.Timber), MadeBy(row).ToString());
            Assert.IsFalse(RowFor(wick.Guest.CraftingPage(wick.Body), ItemKind.Workbench).Uses(ItemKind.Scrap),
                "what a thing can become is only what takes it");
        }

        [Test]
        public void ARecipeStaysWhenTheMaterialIsGone()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Timber, 10)));
            reed.Guest.Make(RecipeFor(ItemKind.Workbench), reed.Body);
            Play(1);

            CraftRow row = RowFor(reed.Guest.CraftingPage(reed.Body), ItemKind.Workbench);
            Assert.AreEqual(1, row.Have);
            CollectionAssert.AreEqual(new[] { new ItemCount(ItemKind.Timber, 10) }, row.Answer.Missing);
        }

        [Test]
        public void EveryStationsRecipesAreListedAndWhereTheStationIsNamed()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Timber, 10), new Stack(ItemKind.Scrap, 1),
                new Stack(ItemKind.BrassOre, 1), new Stack(ItemKind.BellBronze, 1), new Stack(ItemKind.ColdIronOre, 1)));

            CraftPage page = reed.Guest.CraftingPage(reed.Body);
            CollectionAssert.IsEmpty(page.Stations);
            Assert.AreEqual(ItemKind.None, RowFor(page, ItemKind.Platform).Answer.Station);
            Assert.AreEqual(ItemKind.Workbench, RowFor(page, ItemKind.Chest).Answer.Station);
            Assert.AreEqual(ItemKind.Forge2, RowFor(page, ItemKind.BrassBar).Answer.Station);
            Assert.AreEqual(ItemKind.Forge2, RowFor(page, ItemKind.Forge3).Answer.Station);
            Assert.AreEqual(ItemKind.Forge3, RowFor(page, ItemKind.ColdIronBar).Answer.Station);

            Stands(ItemKind.Forge3, 162);
            // One who comes now has the forge in the ground that is sent to them.
            Pc wick = Joined(2, 163.5f, With(new Stack(ItemKind.Timber, 10), new Stack(ItemKind.BrassOre, 1),
                new Stack(ItemKind.ColdIronOre, 1)));
            page = wick.Guest.CraftingPage(wick.Body);
            CollectionAssert.AreEqual(new[] { ItemKind.Forge3 }, page.Stations);
            Assert.AreEqual(ItemKind.None, RowFor(page, ItemKind.BrassBar).Answer.Station, "it does a Forge 2's work");
            Assert.AreEqual(ItemKind.None, RowFor(page, ItemKind.ColdIronBar).Answer.Station);
            Assert.AreEqual(ItemKind.Workbench, RowFor(page, ItemKind.Chest).Answer.Station);
        }

        [Test]
        public void WhatCanBeMadeNowStandsFirstThenWhatLacksSomethingThenWhatIsElsewhere()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Timber, 3), new Stack(ItemKind.BrassOre, 2)));

            CraftPage page = reed.Guest.CraftingPage(reed.Body);
            int[] ranks = page.Rows.Select(row => row.Answer.Yes ? 0 : row.Answer.Station == ItemKind.None ? 1 : 2).ToArray();
            CollectionAssert.AreEqual(ranks.OrderBy(rank => rank), ranks);
            CollectionAssert.AreEquivalent(new[] { 0, 1, 2 }, ranks.Distinct(), "the bag makes all three happen");
            foreach (IGrouping<int, CraftRow> same in page.Rows.GroupBy(row => ranks[page.Rows.ToList().IndexOf(row)]))
                CollectionAssert.IsOrdered(same.Select(row => row.Recipe.Number), "in the order of the sheet");
        }

        [Test]
        public void ARowSaysWhatItTakesWhereItIsAndHowOften()
        {
            Chest chest = ChestWith(new Stack(ItemKind.LampOil, 4), new Stack(ItemKind.Scrap, 3));
            Stands(ItemKind.Workbench, 157);
            var character = With(new Stack(ItemKind.Scrap, 9), new Stack(ItemKind.Scrap, 7));
            character.Bag.Put(11, new Stack(ItemKind.Scrap, 7), true);
            Pc reed = Joined(1, character: character);

            CraftPage page = reed.Guest.CraftingPage(reed.Body);
            Assert.AreEqual(1, page.Chests);
            CraftRow lamp = RowFor(page, ItemKind.Lamp);
            CollectionAssert.AreEqual(new[] { (ItemKind.Scrap, 2, 9, 3), (ItemKind.LampOil, 1, 0, 4) },
                lamp.Parts.Select(part => (part.Kind, part.Need, part.InBag, part.InChests)), "a favourite is left alone");
            Assert.AreEqual((true, 4, 2), (lamp.Answer.Yes, lamp.Answer.Times, lamp.Have));

            chest.SetNotForCrafting(true);
            Assert.AreEqual(0, CraftPage.Of(reed.Character, new[] { chest }, new ItemKind[0]).Chests);
        }

        [Test]
        public void TwoWhoNeedTheSameOreOfOneChestGetOneBarAndTheOtherIsOneShort()
        {
            Chest chest = ChestWith(new Stack(ItemKind.ColdIronOre, 1));
            Stands(ItemKind.Forge3, 157);
            Pc reed = Joined(1, character: With(new Stack(ItemKind.ColdIronOre, 1))),
                wick = Joined(2, 163.5f, With(new Stack(ItemKind.ColdIronOre, 1)));
            int bar = RecipeFor(ItemKind.ColdIronBar);

            Assert.AreEqual(Refusal.None, reed.Guest.Make(bar, reed.Body));
            Assert.AreEqual(Refusal.None, wick.Guest.Make(bar, wick.Body));
            Play(1);

            Assert.AreEqual(Refusal.Changed, AnswerTo(wick));
            Assert.AreEqual((1, 0, 0, 1, 0), (HostsBag(reed).CountOf(ItemKind.ColdIronBar), HostsBag(reed).CountOf(ItemKind.ColdIronOre),
                HostsBag(wick).CountOf(ItemKind.ColdIronBar), HostsBag(wick).CountOf(ItemKind.ColdIronOre),
                chest[0].Count));
            CraftRow left = RowFor(wick.Guest.CraftingPage(wick.Body), ItemKind.ColdIronBar);
            CollectionAssert.AreEqual(new[] { new ItemCount(ItemKind.ColdIronOre, 1) }, left.Answer.Missing);
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void TheTabsAreThoseOfTheBag()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Timber, 1), new Stack(ItemKind.BrassBar, 1),
                new Stack(ItemKind.BrassOre, 1)));

            CraftPage page = reed.Guest.CraftingPage(reed.Body);
            Assert.AreEqual(ItemGroup.Block, RowFor(page, ItemKind.Workbench).Tab);
            Assert.AreEqual(ItemGroup.Material, RowFor(page, ItemKind.BrassBar).Tab);
            CraftRow upgrade = page.Rows.First(row => row.Recipe.UpgradesTo > 0);
            Assert.AreEqual((ItemGroup.Weapon, 0), (upgrade.Tab, upgrade.Have));
        }
    }
}
