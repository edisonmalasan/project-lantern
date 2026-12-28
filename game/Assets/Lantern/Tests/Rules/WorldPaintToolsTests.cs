using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // #95 slice 4 (the three painter's tools, free with a pot) and #99 slice 6 (15 pots in Peg's shop).
    public sealed partial class WorldMessagesTests
    {
        private static readonly byte[] ShopPaintColours = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 25, 26, 27 };
        private static readonly ItemKind[] PaintTools = { ItemKind.Brush, ItemKind.PaintRoller, ItemKind.Scraper };

        private static void AssertToolCounts(Bag bag, int brush, int roller, int scraper)
        {
            Assert.AreEqual(brush, bag.CountOf(ItemKind.Brush), "Brush count");
            Assert.AreEqual(roller, bag.CountOf(ItemKind.PaintRoller), "PaintRoller count");
            Assert.AreEqual(scraper, bag.CountOf(ItemKind.Scraper), "Scraper count");
        }

        [Test]
        public void PegShopSellsAllFifteenColoursAtTwelveCoinsAndGivesToolsWithTheFirst([Values] bool isTheHosts)
        {
            TwoCounters();
            Pc pc = isTheHosts ? JoinedHere(2, 210.5f, Customer(200)) : AtPeg(Customer(200));
            var refusals = new List<Refusal>();
            pc.Guest.HostRefused += refusals.Add;
            if (isTheHosts)
                Assert.AreEqual(Refusal.None, pc.Guest.OpenShop(Carpenter, pc.Body));

            // First pot bought gives all three tools once, behind the quick bar; buying more colours gives no duplicates.
            foreach (byte colour in ShopPaintColours)
            {
                var pot = new Thing(ItemKind.PaintPot, colour: colour);
                if (isTheHosts)
                    Assert.AreEqual(Refusal.None, pc.Guest.Buy(pot, pc.Body));
                else
                    Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.Buy(pot, pc.Body)));
                AssertToolCounts(pc.Character.Bag, 1, 1, 1);
            }
            Assert.IsEmpty(refusals);
            Assert.AreEqual(200 - 15 * 12, Coins(pc));
            Assert.AreEqual(15, HostsBag(pc).CountOf(ItemKind.PaintPot));
            foreach (ItemKind tool in PaintTools)
                Assert.IsFalse(Enumerable.Range(1, Bag.QuickPlaces - 1).Any(i => pc.Character.Bag[i].Kind == tool),
                    $"{tool} sits behind the quick bar");
            if (!isTheHosts)
                AssertAsTold(pc);

            // Colours outside 1..12 and 25..27 are refused with nothing spent or given.
            foreach (byte bad in new byte[] { 0, 13, 24, 28 })
            {
                var pot = new Thing(ItemKind.PaintPot, colour: bad);
                if (isTheHosts)
                {
                    int before = refusals.Count;
                    Assert.AreEqual(Refusal.None, pc.Guest.Buy(pot, pc.Body));
                    Assert.AreEqual(before + 1, refusals.Count);
                    Assert.AreEqual(Refusal.NotForSale, refusals.Last());
                }
                else
                    Assert.AreEqual(Refusal.NotForSale, Asked(pc, pc.Guest.Buy(pot, pc.Body)));
            }
            AssertToolCounts(HostsBag(pc), 1, 1, 1);
            Assert.AreEqual(200 - 15 * 12, Coins(pc));
        }

        [Test]
        public void BoughtPotCanPaintRightAwayAndCrumbRefusesEveryToolWhilePayingThreeForAPot()
        {
            TwoCounters();
            Pc pc = AtPeg(Customer(24));
            Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.Buy(new Thing(ItemKind.PaintPot, colour: 4), pc.Body)));
            Assert.AreEqual(12, Coins(pc));
            AssertToolCounts(pc.Character.Bag, 1, 1, 1);

            // Paint two Spots using the free roller and the bought pot, then scrape one without restoring paint.
            Spot spotA = new Spot(208, Ground - 1), spotB = new Spot(209, Ground - 1);
            Assert.AreEqual(Refusal.None, pc.Guest.Paint(new[] { spotA, spotB }, PaintSide.Block, 4, pc.Body));
            Play(0.4);
            Assert.AreEqual((4, 4, 28), (truth[spotA].Paint, truth[spotB].Paint, (int)pc.Character.PaintPots[4]));
            Assert.AreEqual(Refusal.None, pc.Guest.Paint(new[] { spotA }, PaintSide.Block, 0, pc.Body));
            Play(0.4);
            Assert.AreEqual((0, 28), (truth[spotA].Paint, (int)pc.Character.PaintPots[4]));

            // Crumb refuses every tool (NotForSale), pays 3 for a whole pot; buying another pot keeps 1 of each tool.
            Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.OpenShop(BakerKind, pc.Body)));
            foreach (ItemKind tool in PaintTools)
                Assert.AreEqual(Refusal.NotForSale, Sells(pc, FindPlace(pc, tool), 1));
            AssertToolCounts(HostsBag(pc), 1, 1, 1);

            Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.OpenShop(Carpenter, pc.Body)));
            Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.Buy(new Thing(ItemKind.PaintPot, colour: 25), pc.Body)));
            Assert.AreEqual(0, Coins(pc));
            AssertToolCounts(HostsBag(pc), 1, 1, 1);

            Assert.AreEqual(Refusal.None, Asked(pc, pc.Guest.OpenShop(BakerKind, pc.Body)));
            int potSlot = FindPlace(pc, ItemKind.PaintPot);
            Assert.AreEqual(Refusal.None, Sells(pc, potSlot, 1));
            Assert.AreEqual(3, Coins(pc));
            AssertAsTold(pc);
        }

        [Test]
        public void FullBagAtShopRefusesPotWithoutToolsWhileFullAfterPotOwesToolsAndDeduplicates()
        {
            TwoCounters();

            // Completely full bag: pot itself cannot fit -> NoRoom, no coins spent, no tools in bag or Owed.
            Pc noRoom = AtPeg(FullBag(12));
            Assert.AreEqual(Refusal.NoRoom, Asked(noRoom, noRoom.Guest.Buy(new Thing(ItemKind.PaintPot, colour: 1), noRoom.Body)));
            Assert.AreEqual(12, Coins(noRoom));
            AssertToolCounts(HostsBag(noRoom), 0, 0, 0);
            Assert.IsTrue(noRoom.Character.Owed.IsNothing);

            // Only 1 free slot: pot fills the last slot, all 3 tools go into Owed, and arrive once slots open.
            SavedCharacter oneSlot = FullBag(24);
            oneSlot.Bag.Put(12, default);
            Pc tight = AtPeg(oneSlot, 3);
            Assert.AreEqual(Refusal.None, Asked(tight, tight.Guest.Buy(new Thing(ItemKind.PaintPot, colour: 1), tight.Body)));
            Assert.AreEqual((12, 1), (Coins(tight), HostsBag(tight).CountOf(ItemKind.PaintPot)));
            AssertToolCounts(HostsBag(tight), 0, 0, 0);
            CollectionAssert.AreEquivalent(PaintTools, tight.Character.Owed.Things.Select(s => s.Kind));
            AssertAsTold(tight);

            // Buying a second pot of the same colour while tools are still in Owed does not duplicate them in Owed.
            Assert.AreEqual(Refusal.None, Asked(tight, tight.Guest.Buy(new Thing(ItemKind.PaintPot, colour: 1), tight.Body)));
            Assert.AreEqual(2, HostsBag(tight).CountOf(ItemKind.PaintPot));
            CollectionAssert.AreEquivalent(PaintTools, tight.Character.Owed.Things.Select(s => s.Kind));
            Assert.IsTrue(tight.Character.Owed.Things.All(s => s.Count == 1));

            // Free 3 slots -> the 3 owed tools arrive in the bag cleanly.
            foreach (int slot in new[] { 10, 11, 13 })
                Assert.AreEqual(Refusal.None, Asked(tight, tight.Guest.Throw(slot, 1, tight.Body.X, tight.Body.Y, tight.Body)));
            Play(0.4);
            Assert.IsTrue(tight.Character.Owed.IsNothing);
            AssertToolCounts(tight.Character.Bag, 1, 1, 1);
            AssertAsTold(tight);
        }

        [Test]
        public void PickingUpAPotGivesMissingToolsAndOwesThemWhenFull([Values] bool isTheHosts)
        {
            // 1. First pickup gives all 3 tools; full-bag pickup gives none.
            int fullId = loose.Add(new Stack(new Thing(ItemKind.PaintPot, colour: 2), 1), OnGround(160));
            int freeId = loose.Add(new Stack(new Thing(ItemKind.PaintPot, colour: 3), 1), OnGround(160));
            Pc full = isTheHosts ? JoinedHere(1, 160.5f, FullBag(0)) : Joined(1, 160.5f, FullBag(0));
            PlayATick();
            full.Guest.PickUp(fullId, full.Body);
            Play(0.4);
            Assert.AreEqual(0, HostsBag(full).CountOf(ItemKind.PaintPot));
            AssertToolCounts(HostsBag(full), 0, 0, 0);
            Assert.IsTrue(host.WhoIs(full.Player).Owed.IsNothing);

            Pc finder = isTheHosts ? JoinedHere(2, 160.5f, Customer(0)) : Joined(2, 160.5f, Customer(0));
            PlayATick();
            Assert.AreEqual(Refusal.None, finder.Guest.PickUp(freeId, finder.Body));
            Play(0.4);
            Assert.AreEqual(1, finder.Character.Bag.CountOf(ItemKind.PaintPot));
            AssertToolCounts(finder.Character.Bag, 1, 1, 1);
            Assert.AreEqual(1, HostsBag(finder).CountOf(ItemKind.Brush));

            // 2. Throw away only the brush -> picking up another pot replaces only the brush.
            int brushSlot = FindPlace(finder, ItemKind.Brush);
            Assert.AreEqual(Refusal.None, finder.Guest.Throw(brushSlot, 1, finder.Body.X, finder.Body.Y, finder.Body));
            Play(0.4);
            AssertToolCounts(finder.Character.Bag, 0, 1, 1);
            int anotherId = loose.Add(new Stack(new Thing(ItemKind.PaintPot, colour: 5), 1), OnGround(160));
            Play(0.3);
            Assert.AreEqual(Refusal.None, finder.Guest.PickUp(anotherId, finder.Body));
            Play(0.4);
            AssertToolCounts(finder.Character.Bag, 1, 1, 1);
            if (!isTheHosts)
                AssertAsTold(finder);

            // 3. Pickup that takes the last free slot owes the tools and syncs Owed to remote PC right away.
            SavedCharacter almostFull = FullBag(0);
            almostFull.Bag.Put(12, default);
            Pc tight = isTheHosts ? JoinedHere(3, 160.5f, almostFull) : Joined(3, 160.5f, almostFull);
            int lastId = loose.Add(new Stack(new Thing(ItemKind.PaintPot, colour: 6), 1), OnGround(160));
            Play(0.3);
            Assert.AreEqual(Refusal.None, tight.Guest.PickUp(lastId, tight.Body));
            Play(0.4);
            Assert.AreEqual(1, tight.Character.Bag.CountOf(ItemKind.PaintPot));
            AssertToolCounts(tight.Character.Bag, 0, 0, 0);
            CollectionAssert.AreEquivalent(PaintTools, tight.Character.Owed.Things.Select(s => s.Kind));
            if (!isTheHosts)
                AssertAsTold(tight);

            // 4. Full bag stacking onto an existing pot of the same colour also owes tools and syncs.
            Pc stacked = isTheHosts
                ? JoinedHere(4, 160.5f, FullBag(0, new Stack(new Thing(ItemKind.PaintPot, colour: 6), 1)))
                : Joined(4, 160.5f, FullBag(0, new Stack(new Thing(ItemKind.PaintPot, colour: 6), 1)));
            int stackId = loose.Add(new Stack(new Thing(ItemKind.PaintPot, colour: 6), 1), OnGround(160));
            Play(0.3);
            Assert.AreEqual(Refusal.None, stacked.Guest.PickUp(stackId, stacked.Body));
            Play(0.4);
            Assert.AreEqual(2, HostsBag(stacked).CountOf(ItemKind.PaintPot));
            CollectionAssert.AreEquivalent(PaintTools, stacked.Character.Owed.Things.Select(s => s.Kind));
            if (!isTheHosts)
                AssertAsTold(stacked);
        }

        [Test]
        public void DoorRewardWithThreeFreeSlotsOwesTheToolsAndReplacedLostBrushOnNextPot()
        {
            // Player with only 3 free slots -> 3 pots fit in bag, 3 tools go to Owed, QuestReward.Owed is true.
            MoveResidentsIntoTwoRooms();
            Spot mark = OnGround(190);
            SavedCharacter threeSlots = FullBag(0);
            threeSlots.Bag.Put(12, default);
            threeSlots.Bag.Put(13, default);
            threeSlots.Bag.Put(14, default);
            Pc pc = Joined(1, 188.5f, threeSlots);
            Pc helper = Joined(2, 189.5f, Customer(0, new Stack(ItemKind.Door, 1)));
            // Pre-equip preBuyer with all 3 tools so we also check no duplicates after DoorReward.
            Pc preBuyer = Joined(3, Peg.Feet.X + 0.5f, Customer(12));
            Assert.AreEqual(Refusal.None, Asked(preBuyer, preBuyer.Guest.OpenShop(Carpenter, preBuyer.Body)));
            Assert.AreEqual(Refusal.None, Asked(preBuyer, preBuyer.Guest.Buy(new Thing(ItemKind.PaintPot, colour: 1), preBuyer.Body)));
            AssertToolCounts(preBuyer.Character.Bag, 1, 1, 1);

            var rewards = new Dictionary<int, QuestReward>();
            foreach (Pc p in new[] { pc, helper, preBuyer })
                p.Guest.QuestDone += r => rewards[p.Player] = r;

            Assert.AreEqual(Refusal.None, Asked(helper, helper.Guest.TakeObject(mark, helper.Body)));
            Assert.AreEqual(Refusal.None, Asked(helper, helper.Guest.PutObject(FindPlace(helper, ItemKind.Door), mark, helper.Body, Nobody)));
            Play(0.6);

            Assert.IsTrue(rewards[1].Owed);
            Assert.AreEqual(3, pc.Character.Bag.CountOf(ItemKind.PaintPot));
            AssertToolCounts(pc.Character.Bag, 0, 0, 0);
            CollectionAssert.AreEquivalent(PaintTools, pc.Character.Owed.Things.Select(s => s.Kind));

            Assert.IsFalse(rewards[3].Owed);
            Assert.AreEqual(4, preBuyer.Character.Bag.CountOf(ItemKind.PaintPot));
            AssertToolCounts(preBuyer.Character.Bag, 1, 1, 1);

            // Throw helper's brush away, then buy a pot -> only the brush comes back.
            Assert.AreEqual(Refusal.None, Asked(helper, helper.Guest.Throw(FindPlace(helper, ItemKind.Brush), 1, helper.Body.X, helper.Body.Y, helper.Body)));
            AssertToolCounts(helper.Character.Bag, 0, 1, 1);
            PutPlayerAt(helper, Peg.Feet.X + 0.5f);
            Assert.AreEqual(Refusal.None, Asked(helper, helper.Guest.OpenShop(Carpenter, helper.Body)));
            Assert.AreEqual(Refusal.None, Asked(helper, helper.Guest.Buy(new Thing(ItemKind.PaintPot, colour: 27), helper.Body)));
            AssertToolCounts(helper.Character.Bag, 1, 1, 1);
        }

        [Test]
        public void AButtonMouseBringingAPotGivesMissingTools([Values] bool isTheHosts)
        {
            Pc pc = MouseKeeper(isTheHosts);
            CallMice(pc);
            int id = loose.Add(new Stack(new Thing(ItemKind.PaintPot, colour: 7), 1), OnGround(165));
            for (double end = now + 5; !loose[id].IsNothing && now < end;)
                PlayATick();
            Play(0.5);
            Assert.AreEqual(1, HostsBag(pc).CountOf(ItemKind.PaintPot));
            AssertToolCounts(HostsBag(pc), 1, 1, 1);
            if (!isTheHosts)
                AssertAsTold(pc);
        }

        [Test]
        public void AButtonMouseBringingAPotIntoABagWithOneFreeSlotOwesToolsAndTellsTheRemotePc()
        {
            SavedCharacter almostFull = FullBag(0, new Stack(ItemKind.ButtonMice, 1));
            almostFull.Bag.Put(12, default);
            Pc pc = Joined(1, 160.5f, almostFull);
            CallMice(pc);
            int id = loose.Add(new Stack(new Thing(ItemKind.PaintPot, colour: 8), 1), OnGround(165));
            for (double end = now + 5; !loose[id].IsNothing && now < end;)
                PlayATick();
            Play(0.5);
            Assert.AreEqual(1, HostsBag(pc).CountOf(ItemKind.PaintPot));
            AssertToolCounts(HostsBag(pc), 0, 0, 0);
            CollectionAssert.AreEquivalent(PaintTools, pc.Character.Owed.Things.Select(s => s.Kind));
            AssertAsTold(pc);
        }
    }
}
