using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What is used up out of the bag, and the Rest potion (#77): docs/sandbox/crafting-and-home.md, "Rest potion".
    public sealed class UsedUpTests
    {
        private static Vitals Hurt(int damage, int most = 100)
        {
            var one = new Vitals(most);
            Assert.IsTrue(one.Hurt(damage, 0));
            return one;
        }

        [Test]
        public void OnlyTheRestPotionAndTheMapLetterAreUsedUpSoFar()
        {
            ItemKind[] used = Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Where(UsedUp.Is).ToArray();
            CollectionAssert.AreEqual(new[] { ItemKind.RestPotion, ItemKind.MapLetter }, used);
            Assert.AreEqual(0, UsedUp.HealsPercent(ItemKind.MapLetter));
            Assert.AreEqual(30, UsedUp.HealsPercent(ItemKind.RestPotion));
            Item item = Item.Of(ItemKind.RestPotion);
            Assert.AreEqual((ItemGroup.Potion, 1, 99), (item.Group, item.Stage, item.Largest));
        }

        [TestCase(100, ExpectedResult = 30)]
        [TestCase(105, ExpectedResult = 32, Description = "31.5")]
        [TestCase(120, ExpectedResult = 36)]
        [TestCase(104, ExpectedResult = 31, Description = "31.2")]
        public int ItGivesAPartOfFullHealth(int most) => Hurt(most - 1, most).Drink(30, 5);

        [Test]
        public void ItNeverGivesMoreThanIsMissing()
        {
            Vitals one = Hurt(10);
            Assert.AreEqual(10, one.Drink(30, 5));
            Assert.AreEqual(100, one.Health);
        }

        [Test]
        public void NoneWorksForAMinuteAfterOne()
        {
            Vitals one = Hurt(90);
            Assert.IsNull(one.DrinksAgainAt);
            Assert.AreEqual(30, one.Drink(30, 5));
            Assert.AreEqual(65, one.DrinksAgainAt);
            Assert.IsTrue(one.MustWait(64.9));
            Assert.AreEqual(0, one.Drink(30, 64.9));
            Assert.AreEqual((40, 65d), (one.Health, one.DrinksAgainAt.Value));
            Assert.IsFalse(one.MustWait(65));
            Assert.AreEqual(30, one.Drink(30, 65));
        }

        [Test]
        public void AtFullHealthOrFallenItDoesNothingAndNobodyWaits()
        {
            var one = new Vitals(100);
            Assert.AreEqual(0, one.Drink(30, 5));
            one.Hurt(100, 6);
            one.Falls(true, 6);
            Assert.AreEqual(0, one.Drink(30, 7));
            Assert.AreEqual(0, one.Health);
            Assert.IsNull(one.DrinksAgainAt);
        }

        [Test]
        public void TheWaitGoesOnAfterFallingAndWaking()
        {
            Vitals one = Hurt(50);
            one.Drink(30, 5);
            one.Hurt(100, 10);
            one.Falls(false, 10);
            one.Wakes(13);
            one.Hurt(50, 20);
            Assert.AreEqual(0, one.Drink(30, 30));
            one.WaitsNoMore();
            Assert.AreEqual(30, one.Drink(30, 30));
        }

        [Test]
        public void AHealWithLightGoesOnAndBothCount()
        {
            Vitals one = Hurt(90);
            Assert.IsTrue(one.StartHeal(5));
            one.Drink(30, 5.4);
            Assert.IsTrue(one.IsHealing);
            Assert.IsTrue(one.Tend(5.8));
            Assert.AreEqual((60, 0), (one.Health, one.Light));
        }

        [Test]
        public void AHealThatIsNotNeededAnyMoreEndsAndCostsNothing()
        {
            Vitals one = Hurt(30);
            one.StartHeal(5);
            one.Drink(30, 5.4);
            Assert.IsFalse(one.IsHealing);
            one.Tend(6);
            Assert.AreEqual((100, 3), (one.Health, one.Light));
        }

        [Test]
        public void AHealThatIsDoneAtTheSameMomentCountsFirst()
        {
            Vitals one = Hurt(20);
            one.StartHeal(5);
            Assert.AreEqual(0, one.Drink(30, 6), "the heal has filled it");
            Assert.AreEqual((100, 0), (one.Health, one.Light));
            Assert.IsNull(one.DrinksAgainAt);
        }

        [Test]
        public void TheBestHealingOneIsFoundWhereverItLies()
        {
            var bag = new Bag();
            bag.Put(3, new Stack(ItemKind.Brick, 5));
            bag.Put(4, new Stack(ItemKind.MapLetter, 2));
            Assert.IsNull(UsedUp.BestHealing(bag));
            bag.Put(40, new Stack(ItemKind.RestPotion, 2));
            bag.Put(44, new Stack(ItemKind.RestPotion, 1));
            Assert.AreEqual(40, UsedUp.BestHealing(bag));
        }
    }
}
