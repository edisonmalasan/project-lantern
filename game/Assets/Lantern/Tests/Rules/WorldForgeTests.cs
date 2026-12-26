using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // docs/sandbox/step-3.md, 3F.1: a Forge 2 that stands grows into a Forge 3, and cold iron is smelted at it.
    public sealed partial class WorldMessagesTests
    {
        private static readonly Spot ForgeAt = new Spot(162, Ground);

        private static int RecipeFor(ItemKind made) => Recipe.All.Single(recipe => recipe.Makes.Any(one => one.Kind == made)).Number;

        private static SavedCharacter WithForgePrice(int bronze = 10, int bars = 10) =>
            With(new Stack(ItemKind.BellBronze, bronze), new Stack(ItemKind.BrassBar, bars));

        private void PutForge2(Spot spot) => objects.Put(new WorldObject(ItemKind.Forge2, spot));

        private void AssertAForge(ObjectKind kind, Spot spot)
        {
            WorldObject forge = objects[spot];
            Assert.IsNotNull(forge, "something stands there");
            Assert.AreEqual((kind, spot), (forge.Kind, forge.Spot));
            Assert.AreEqual(4, forge.Spots.Count(one => objects[one] == forge), "it keeps its place, two by two");
        }

        [Test]
        public void TenBellBronzeAndTenBrassBarsGrowTheStandingForgeIntoAForge3()
        {
            PutForge2(ForgeAt);
            Pc reed = Joined(1, character: WithForgePrice(11, 11)), wick = Joined(2, 163.5f);

            Assert.AreEqual(Refusal.None, reed.Guest.Make(RecipeFor(ItemKind.Forge3), reed.Body));
            Play(1);

            AssertAForge(ObjectKind.Forge3, ForgeAt);
            Assert.AreEqual(1, objects.All.Count(), "no second station, and no loose one");
            Assert.AreEqual((1, 1, 0), (HostsBag(reed).CountOf(ItemKind.BellBronze), HostsBag(reed).CountOf(ItemKind.BrassBar),
                HostsBag(reed).CountOf(ItemKind.Forge3)), "exactly ten of each, and nothing into the bag");
            Assert.IsEmpty(loose.Ids);
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        private static CraftAnswer Asked(ItemKind made, params ItemKind[] stations) =>
            Crafting.Check(RecipeFor(made), new Bag(), new Chest[0], stations);

        [Test]
        public void AForge3DoesAllThatAForge2DoesAndNoOtherStationsWork()
        {
            Recipe[] ofTheForge = Recipe.All.Where(recipe => recipe.Station == ItemKind.Forge2 && !recipe.GrowsItsStation).ToArray();
            Assert.Greater(ofTheForge.Length, 8);
            foreach (Recipe recipe in ofTheForge)
                Assert.AreEqual(ItemKind.None, Crafting.Check(recipe.Number, new Bag(), new Chest[0], new[] { ItemKind.Forge3 }).Station,
                    recipe.Needs[0].ToString());

            Assert.AreEqual(ItemKind.Workbench, Asked(ItemKind.Chest, ItemKind.Forge3).Station, "it never replaces another station");
            Assert.AreEqual(ItemKind.Forge2, Asked(ItemKind.BrassBar, ItemKind.Workbench).Station);
        }

        [Test]
        public void TheForgeIsFoundRightJustBeforeAndJustAfterItGrows()
        {
            PutForge2(ForgeAt);
            Pc reed = Joined(1, character: With(new Stack(ItemKind.BellBronze, 10), new Stack(ItemKind.BrassBar, 10),
                new Stack(ItemKind.BrassOre, 4)));
            int bar = RecipeFor(ItemKind.BrassBar);
            CollectionAssert.AreEqual(new[] { ItemKind.Forge2 }, reed.Guest.Objects.StationsNear(reed.Body));

            Assert.AreEqual(Refusal.None, reed.Guest.Make(bar, reed.Body));
            Assert.AreEqual(Refusal.None, reed.Guest.Make(RecipeFor(ItemKind.Forge3), reed.Body));
            Assert.AreEqual(Refusal.None, reed.Guest.Make(bar, reed.Body));
            Play(1);

            CollectionAssert.AreEqual(new[] { ItemKind.Forge3 }, reed.Guest.Objects.StationsNear(reed.Body));
            // Two bars made, one before and one after, and ten spent.
            Assert.AreEqual(2, HostsBag(reed).CountOf(ItemKind.BrassBar));
            Assert.AreEqual(0, HostsBag(reed).CountOf(ItemKind.BrassOre));
            AssertTheSame(reed);
        }
    }
}
