using System;
using System.Collections.Generic;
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

        [Test]
        public void OnlyAStandingForge2GrowsIntoAForge3AndOnlyOnce()
        {
            objects.Put(new WorldObject(ItemKind.Forge3, ForgeAt));
            Pc reed = Joined(1, character: With(new Stack(ItemKind.BellBronze, 20), new Stack(ItemKind.BrassBar, 20),
                new Stack(ItemKind.Forge2, 1)));
            int grows = RecipeFor(ItemKind.Forge3);
            Assert.AreEqual(ItemKind.Forge2, Asked(ItemKind.Forge3, ItemKind.Forge3).Station, "a Forge 3 does not grow again");

            // Neither does the loose Forge 2 in the bag.
            Assert.AreEqual(Refusal.None, reed.Guest.Make(grows, reed.Body));
            Play(1);

            Assert.AreEqual((20, 20, 1), (HostsBag(reed).CountOf(ItemKind.BellBronze), HostsBag(reed).CountOf(ItemKind.BrassBar),
                HostsBag(reed).CountOf(ItemKind.Forge2)));
            AssertAForge(ObjectKind.Forge3, ForgeAt);
            AssertTheSame(reed);
        }

        [Test]
        public void OnePressGrowsOneForgeHoweverMuchThereIs()
        {
            var bag = With(new Stack(ItemKind.BellBronze, 40), new Stack(ItemKind.BrassBar, 40)).Bag;
            CraftAnswer answer = Crafting.Check(RecipeFor(ItemKind.Forge3), bag, new Chest[0], new[] { ItemKind.Forge2 });
            Assert.AreEqual((true, 1), (answer.Yes, answer.Times));
        }

        [TestCase(9, 10)]
        [TestCase(10, 9)]
        public void NineOfEitherIsRefusedAndTheForgeTakesNothing(int bronze, int bars)
        {
            PutForge2(ForgeAt);
            Pc reed = Joined(1, character: WithForgePrice(bronze, bars)), wick = Joined(2, 163.5f);

            Assert.AreEqual(Refusal.None, reed.Guest.Make(RecipeFor(ItemKind.Forge3), reed.Body));
            Play(1);

            Assert.AreEqual(Refusal.Changed, AnswerTo(reed));
            AssertAForge(ObjectKind.Forge2, ForgeAt);
            Assert.AreEqual((bronze, bars), (HostsBag(reed).CountOf(ItemKind.BellBronze), HostsBag(reed).CountOf(ItemKind.BrassBar)));
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void TheForgeTakesNoOtherThingForBellBronze()
        {
            int grows = RecipeFor(ItemKind.Forge3);
            foreach (ItemKind other in Enum.GetValues(typeof(ItemKind)).Cast<ItemKind>().Skip(1))
            {
                if (other == ItemKind.BellBronze || other == ItemKind.BrassBar)
                    continue;
                // Nine of the right one and ten of another: not mixed either.
                var bag = With(new Stack(ItemKind.BellBronze, 9), new Stack(other, Math.Min(10, Item.Of(other).Largest)),
                    new Stack(ItemKind.BrassBar, 10)).Bag;
                Assert.IsFalse(Crafting.Check(grows, bag, new Chest[0], new[] { ItemKind.Forge2 }).Yes, other.ToString());
            }
        }

        [TestCase(4, false)]
        [TestCase(5, true)]
        public void TheForgesPriceComesFromTheBagAndThenTheChestNearBy(int inChest, bool grows)
        {
            // The chest stands where the other tests have their forge.
            var forge = new Spot(164, Ground);
            PutForge2(forge);
            Chest chest = ChestWith(new Stack(ItemKind.BellBronze, inChest));
            Pc reed = Joined(1, character: WithForgePrice(5, 10)), wick = Joined(2, 163.5f);

            reed.Guest.Make(RecipeFor(ItemKind.Forge3), reed.Body);
            Play(1);

            AssertAForge(grows ? ObjectKind.Forge3 : ObjectKind.Forge2, forge);
            Assert.AreEqual(grows ? (0, 0, 0) : (5, inChest, 10), (HostsBag(reed).CountOf(ItemKind.BellBronze),
                chest[0].Count, HostsBag(reed).CountOf(ItemKind.BrassBar)));
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void TwoWhoAskAtTheSameMomentGrowTheForgeOnceAndOnePays()
        {
            PutForge2(ForgeAt);
            Pc reed = Joined(1, character: WithForgePrice()), wick = Joined(2, 163.5f, WithForgePrice());
            int grows = RecipeFor(ItemKind.Forge3);

            Assert.AreEqual(Refusal.None, reed.Guest.Make(grows, reed.Body));
            Assert.AreEqual(Refusal.None, wick.Guest.Make(grows, wick.Body));
            Play(1);

            AssertAForge(ObjectKind.Forge3, ForgeAt);
            Assert.AreEqual(1, objects.All.Count());
            int[] bronze = { HostsBag(reed).CountOf(ItemKind.BellBronze), HostsBag(wick).CountOf(ItemKind.BellBronze) };
            int[] bars = { HostsBag(reed).CountOf(ItemKind.BrassBar), HostsBag(wick).CountOf(ItemKind.BrassBar) };
            CollectionAssert.AreEquivalent(new[] { 0, 10 }, bronze, "one payment");
            CollectionAssert.AreEqual(bronze, bars, "and the one who kept the bronze kept the bars");
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void TheNearestForge2IsTheOneThatGrows()
        {
            var farther = new Spot(150, Ground);
            PutForge2(ForgeAt);
            PutForge2(farther);
            Pc reed = Joined(1, character: With(new Stack(ItemKind.BellBronze, 20), new Stack(ItemKind.BrassBar, 20)));
            int grows = RecipeFor(ItemKind.Forge3);

            reed.Guest.Make(grows, reed.Body);
            Play(1);
            AssertAForge(ObjectKind.Forge3, ForgeAt);
            AssertAForge(ObjectKind.Forge2, farther);

            // The nearer one is grown: now it is the other's turn.
            reed.Guest.Make(grows, reed.Body);
            Play(1);
            AssertAForge(ObjectKind.Forge3, farther);
            Assert.AreEqual(0, HostsBag(reed).CountOf(ItemKind.BellBronze));
            AssertTheSame(reed);
        }

        // By their lower left Spots the right one would be nearer.
        [Test]
        public void HowFarAForgeIsCountsFromItsMiddle()
        {
            Spot left = new Spot(157, Ground), right = new Spot(162, Ground);
            PutForge2(left);
            PutForge2(right);
            Pc reed = Joined(1, 160.25f, WithForgePrice());

            reed.Guest.Make(RecipeFor(ItemKind.Forge3), reed.Body);
            Play(1);

            AssertAForge(ObjectKind.Forge3, left);
            AssertAForge(ObjectKind.Forge2, right);
        }

        // ---- Among the traps. A trap stands on Blocks and knows no object, so a Forge neither holds one up nor is in its way.

        [Test]
        public void AForgeThatGrowsAmongTheTrapsChangesNothingOfThem()
        {
            (int thread, int organ) = TrapCellar();
            // Around the thread's lower end, and on the way of the pins.
            var forge = new Spot(157, Ground);
            PutForge2(forge);
            Pc reed = Joined(1, character: WithForgePrice());
            TrapSeen threadSeen = reed.Guest.Traps[thread], organSeen = reed.Guest.Traps[organ];

            reed.Guest.Make(RecipeFor(ItemKind.Forge3), reed.Body);
            Play(1);

            AssertAForge(ObjectKind.Forge3, forge);
            CollectionAssert.AreEquivalent(new[] { thread, organ }, harbour.Traps.All.Select(one => one.Number));
            Assert.AreEqual((thread, PinPhase.Idle), (harbour.Traps.Find(organ).TiedTo, TrapPhase(organ)));
            Assert.AreSame(threadSeen, reed.Guest.Traps[thread], "nothing new was told of the thread");
            Assert.AreSame(organSeen, reed.Guest.Traps[organ], "nor of the organ");
        }

        [Test]
        public void AThreadThatIsCrossedAsAForgeGrowsStillFires([Values] bool isCrossedFirst)
        {
            (_, int organ) = TrapCellar();
            PutForge2(ForgeAt);
            Pc reed = Joined(1, character: WithForgePrice()), wick = Joined(2, 170.5f);
            int grows = RecipeFor(ItemKind.Forge3);

            // Both are said before the Host has heard either.
            if (isCrossedFirst)
                TrapWalk(reed, 156.5f);
            reed.Guest.Make(grows, reed.Body);
            if (!isCrossedFirst)
                TrapWalk(reed, 156.5f);
            Play(0.3);

            AssertAForge(ObjectKind.Forge3, ForgeAt);
            Assert.AreEqual(PinPhase.Warning, TrapPhase(organ));
            Assert.AreEqual(PinPhase.Warning, wick.Guest.Traps[organ].Phase);
            Assert.AreEqual(0, HostsBag(reed).CountOf(ItemKind.BellBronze));
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void AForgeThatIsTooFarDoesNotGrow()
        {
            var far = new Spot(178, Ground);
            PutForge2(far);
            Pc reed = Joined(1, character: WithForgePrice());

            reed.Guest.Make(RecipeFor(ItemKind.Forge3), reed.Body);
            Play(1);

            AssertAForge(ObjectKind.Forge2, far);
            Assert.AreEqual(10, HostsBag(reed).CountOf(ItemKind.BellBronze));
        }

        [Test]
        public void AnUpgradeThatNamesTheForgesRecipeChangesNothing()
        {
            PutForge2(ForgeAt);
            Pc reed = Joined(1, character: WithForgePrice());

            Assert.AreEqual(Refusal.None, reed.Guest.Upgrade(RecipeFor(ItemKind.Forge3), 10, reed.Body));
            Play(1);

            AssertAForge(ObjectKind.Forge2, ForgeAt);
            Assert.AreEqual(10, HostsBag(reed).CountOf(ItemKind.BellBronze));
            AssertTheSame(reed);
        }

        [Test]
        public void ALateJoinerFindsTheForge3AndTheSavedWorldKeepsIt()
        {
            PutForge2(ForgeAt);
            Pc reed = Joined(1, character: WithForgePrice());
            reed.Guest.Make(RecipeFor(ItemKind.Forge3), reed.Body);
            Play(1);

            Pc wick = Joined(2, 163.5f);
            Assert.AreEqual(ObjectKind.Forge3, wick.Guest.Objects[ForgeAt].Kind);
            AssertTheSame(wick);

            SavedWorld again = SavedAndOpened();
            Assert.AreEqual(ObjectKind.Forge3, again.Objects[ForgeAt].Kind);
            Assert.AreEqual(ItemKind.Forge3, again.Objects[ForgeAt].Thing.Kind);
        }

        // A World that the game before the Forge 3 wrote, with a Forge 2 at (6, 4) on four rows of stone.
        private const string OldForgeWorld = "TE5UTgEOBQBSCx58VT9DT5wuWi0aDzsXAQAAAAAAAAAAIHnER2PfCAlPbGQgRm9yZ2UAAAAAAAAAACAAEABoAAAAAiAAEAAAAAAAYhpgwDAKBjQEGEfBiA6BAU18o5aPhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCABG1RAAAAfTheoAAAAAAQAAAAAAAAATAAAATwEBABAGBAIBJAABAAAAuqMlKAAOAAAARgEAAAAAAAAAACjEA0wKAAAATAEAAAAAfiGqFAoAAABXAQAAAADFaP6AAAAAAAAAAAAAAAAIAAAAVgEAAHjwCmQAAAAABwAAAFIBANRFOtcBAAAAAAAAAAAKAAAASAEAAAAAYgECBl+mC5k=";

        [Test]
        public void TheForge2OfAnOldSaveGrowsToo()
        {
            var disk = new PretendDisk(new Dictionary<string, byte[]> { ["7c1e0b523f554f439c2e5a2d1a0f3b17.world"] = Convert.FromBase64String(OldForgeWorld) });
            SavedWorld old = new Saves(disk).OpenWorld(new Guid("7c1e0b52-3f55-4f43-9c2e-5a2d1a0f3b17")).It;
            var spot = new Spot(6, 4);
            Assert.AreEqual(ObjectKind.Forge2, old.Objects[spot].Kind);
            var body = new Body(5.5f, 4.4f, 0.8f, 0.8f);
            var older = new WorldHost(old);
            SavedCharacter wren = WithForgePrice();
            WorldGuest mine = older.JoinHere(1, wren, body);

            Assert.AreEqual(Refusal.None, mine.Make(RecipeFor(ItemKind.Forge3), body));
            older.Tick(1);

            Assert.AreEqual(ObjectKind.Forge3, old.Objects[spot].Kind);
            Assert.AreEqual(0, wren.Bag.CountOf(ItemKind.BellBronze));
        }

        [Test]
        public void AForge3ThatIsTakenDownComesBackAsAForge3()
        {
            objects.Put(new WorldObject(ItemKind.Forge3, ForgeAt));
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Forge3, 1)));

            Assert.AreEqual(Refusal.None, reed.Guest.TakeObject(ForgeAt, reed.Body));
            Play(1);
            Assert.IsNull(objects[ForgeAt]);
            Assert.AreEqual(new Stack(ItemKind.Forge3, 1), loose[loose.Ids.Single()]);

            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(10, ForgeAt, reed.Body, Nobody));
            Play(1);
            AssertAForge(ObjectKind.Forge3, ForgeAt);
            AssertTheSame(reed);
        }

        // ---- Cold iron

        [Test]
        public void TwoColdIronOreMakeOneColdIronAtAForge3Only()
        {
            PutForge2(ForgeAt);
            Pc reed = Joined(1, character: With(new Stack(ItemKind.ColdIronOre, 5), new Stack(ItemKind.BellBronze, 10),
                new Stack(ItemKind.BrassBar, 10)));
            int bar = RecipeFor(ItemKind.ColdIronBar);
            Assert.AreEqual(ItemKind.Forge3, Asked(ItemKind.ColdIronBar, ItemKind.Forge2, ItemKind.Workbench).Station);

            reed.Guest.Make(bar, reed.Body);
            Play(1);
            Assert.AreEqual(Refusal.Changed, AnswerTo(reed));
            reed.Guest.Make(RecipeFor(ItemKind.Forge3), reed.Body);
            Play(1);
            foreach (int left in new[] { 3, 1, 1 })
            {
                reed.Guest.Make(bar, reed.Body);
                Play(1);
                Assert.AreEqual(left, HostsBag(reed).CountOf(ItemKind.ColdIronOre));
            }

            Assert.AreEqual(2, HostsBag(reed).CountOf(ItemKind.ColdIronBar));
            Assert.AreEqual(Refusal.Changed, AnswerTo(reed), "one ore is not enough");
            AssertTheSame(reed);
        }

        [Test]
        public void OnlyTheBellPickDigsColdIronOre()
        {
            var spot = new Spot(161, Ground - 1);
            truth[spot] = new Block(BlockKind.ColdIronOre);
            Pc reed = Joined(1, character: With(new Stack(ItemKind.BellPick, 1)));

            Assert.AreEqual(Refusal.PickTooWeak, reed.Guest.Dig(spot, reed.Body), "with the pick they started with");
            Play(1);
            Assert.AreEqual(BlockKind.ColdIronOre, truth[spot].Kind);

            reed.Guest.Wear(10, reed.Body);
            Play(1);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(spot, reed.Body));
            Play(2);

            Assert.AreEqual(BlockKind.None, truth[spot].Kind);
            Assert.AreEqual(new Stack(ItemKind.ColdIronOre, 1), loose[loose.Ids.Single()]);
            AssertTheSame(reed);
        }
    }
}
