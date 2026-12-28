using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private static readonly ItemKind Nail = (ItemKind)154, KeyOfHome = (ItemKind)155;

        [TestCase(true)]
        [TestCase(false)]
        public void NobodyPrizeOnlyThePlayerWithANewDebtGetsOneNotice(bool localFull)
        {
            OpenTheCrookedHouse(false);
            Pc reed = Comes(1, 10, localFull ? With() : FullBag(0));
            Pc wick = JoinedHere(2, house.Whole.X + 10, localFull ? FullBag(0) : With());
            Stand(wick, 10);
            Pc full = localFull ? wick : reed, free = localFull ? reed : wick;
            int notices = 0, wrong = 0;
            full.Guest.HomePrizeOwed += () => notices++;
            free.Guest.HomePrizeOwed += () => wrong++;
            WinByFurnishing();
            Assert.AreEqual((1, 0), (notices, wrong));
            CollectionAssert.AreEqual(new[] { new Stack(KeyOfHome, 1), new Stack(Nail, 12) }, full.Character.Owed.Things);
            Assert.AreEqual(12, free.Character.Bag.CountOf(Nail));
            Assert.AreEqual(1, free.Character.Bag.CountOf(KeyOfHome));
            Assert.IsTrue(free.Character.Owed.IsNothing);
            Assert.IsTrue(full.Character.Met.HasBoss(NobodyHome.Number));
            HostsBag(full).Put(10, default);
            HostsBag(full).Put(11, default);
            host.CharacterChanged(full.Player);
            Fight(1);
            Assert.IsTrue(full.Character.Owed.IsNothing);
            Assert.AreEqual((1, 0), (notices, wrong));
        }

        [Test]
        public void NobodyPrizeJustTheExcessNailsAreOwedAndAnOldDebtIsSilent()
        {
            OpenTheCrookedHouse(false);
            Pc reed = Comes(1, 10, FullBag(0, new Stack(Nail, 995), default(Stack)));
            Pc wick = Comes(2, 10, FullBag(0, new Stack(Nail, 1), new Stack(KeyOfHome, 1)));
            host.WhoIs(2).Owed.Add(new Stack(ItemKind.Felt, 1));
            int notices = 0, wrong = 0;
            reed.Guest.HomePrizeOwed += () => notices++;
            wick.Guest.HomePrizeOwed += () => wrong++;
            WinByFurnishing();
            Assert.AreEqual((1, 0), (notices, wrong));
            Assert.AreEqual(1, reed.Character.Bag.CountOf(KeyOfHome));
            Assert.AreEqual(999, reed.Character.Bag.CountOf(Nail));
            CollectionAssert.AreEqual(new[] { new Stack(Nail, 8) }, reed.Character.Owed.Things);
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Felt, 1) }, wick.Character.Owed.Things);
        }

        [Test]
        public void NobodyPrizeOnlyTheKeyIsOwedAndJoiningThePendingWinIsSilent()
        {
            OpenTheCrookedHouse(false);
            Pc reed = Comes(1, 10, FullBag(0, new Stack(Nail, 1)));
            int notices = 0;
            reed.Guest.HomePrizeOwed += () => notices++;
            SavedWorld pending = null;
            host.HouseChanged += () =>
            {
                if (Home.PartHealth != 1)
                    return;
                Assert.AreEqual(13, HostsBag(reed).CountOf(Nail));
                CollectionAssert.AreEqual(new[] { new Stack(KeyOfHome, 1) }, host.WhoIs(1).Owed.Things);
                pending = Reopened(harbour);
            };
            WinByFurnishing();
            Assert.AreEqual(1, notices);
            Use(pending);
            WorldGuest own = host.JoinHere(2, With(), InHouse(1.5f));
            Assert.AreEqual(1, own.Bosses[NobodyHome.Number].PartHealth);
            Pc late = Connect(3, house.Whole.X + 10, FullBag(0));
            Stand(late, 10);
            late.Guest.HomePrizeOwed += () => notices++;
            late.Guest.Join();
            Fight(1);
            Assert.AreEqual(1, late.Guest.Bosses[NobodyHome.Number].PartHealth);
            byte[] snapshot = late.ToGuest.Sent.First(bytes => bytes[0] == 82 && BitConverter.ToUInt16(bytes, 1) == NobodyHome.Number);
            Assert.AreEqual(30, snapshot.Length);
            Assert.AreEqual(0, snapshot.Last(), "No new debt on a snapshot");
            host.See(2, InHouse(5));
            Fight(1);
            Assert.AreEqual(0, Home.PartHealth);
            Assert.IsFalse(host.WhoIs(2).Has(Nail));
            Assert.IsFalse(host.WhoIs(3).Has(KeyOfHome));
            Assert.IsTrue(late.Character.Owed.IsNothing);
            Assert.AreEqual(1, notices);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void NobodyPrizeOnePaymentWhenTheLastBlowAndFurnitureAreDueTogether(bool blowFirst)
        {
            OpenTheCrookedHouse(false);
            host.Rolls = new Rolls(n => 0);
            Pc reed = JoinedHere(1, house.Whole.X + 9, Armed());
            Stand(reed, 9);
            TheDimBegins();
            PlayATick();
            Furniture(ItemKind.Lamp, 8);
            double began = now;
            Stand(reed, ByTheStove);
            // One long step ends the first Slam just before the lamp earns its share.
            Fight(1.6);
            now = began + 9.99;
            host.Tick(now);
            HitTarget door = Stove;
            host.SetBoss(Home.With(1, 0));
            int wins = 0;
            host.HouseChanged += () => { if (Home.PartHealth == 1) wins++; };
            now = began + 10.01;
            if (!blowFirst)
                host.Tick(now);
            Hit(reed, Swing(reed), door);
            if (blowFirst)
                host.Tick(now);
            Assert.AreEqual(BossPhase.Beaten, Home.Phase);
            Assert.AreEqual(1, wins);
            Assert.AreEqual(12, reed.Character.Bag.CountOf(Nail));
            Assert.AreEqual(1, reed.Character.Bag.CountOf(KeyOfHome));
        }

        private void WinByFurnishing()
        {
            Furniture(ItemKind.Lamp, 8);
            Furniture(ItemKind.Table, 9);
            Furniture(ItemKind.Chair, 11);
            TheDimBegins();
            Fight(32);
            Assert.AreEqual(BossPhase.Beaten, Home.Phase);
        }

        [Test]
        public void NobodyPrizeAWinLeavesBothCardsInOrderAndPaysEachParticipant()
        {
            OpenTheCrookedHouse(false);
            host.Rolls = new Rolls(n => 0);
            Pc reed = Comes(1, 10, Armed()), wick = Comes(2, 12);
            Pc outside = Comes(3, -5);
            host.GivePrize(Hush.Prize, new[] { 1 }, Any);
            Play(0.4);
            ItemKind[] before = reed.Character.Gifts.Cards.ToArray();
            Assert.AreEqual(2, before.Length);
            TheDimBegins();
            Play(0.4);
            host.Hurt(2, 500, HurtFrom.NoArmourHelps);
            Assert.AreEqual(LifeState.Ghost, Life(2).State);
            Stand(reed, ByTheStove);
            WaitForTheOpenStoveAfterASlam(reed);
            host.SetBoss(Home.With(1, 0));
            Hit(reed, Swing(reed), Stove);
            Fight(1);
            foreach (Pc pc in new[] { reed, wick })
            {
                Assert.AreEqual(12, pc.Character.Bag.CountOf(Nail));
                Assert.AreEqual(1, pc.Character.Bag.CountOf(KeyOfHome));
                AssertTheSameCharacter(pc);
            }
            CollectionAssert.AreEqual(before, reed.Character.Gifts.Cards);
            Assert.IsEmpty(wick.Character.Gifts.Cards);
            Assert.AreEqual(0, outside.Character.Bag.CountOf(Nail));
            Assert.AreEqual(0, outside.Character.Bag.CountOf(KeyOfHome));
            Pc late = Comes(4, 7);
            Assert.AreEqual(0, late.Character.Bag.CountOf(Nail));
            Assert.AreEqual(0, late.Character.Bag.CountOf(KeyOfHome));
        }

        [Test]
        public void NobodyPrizeOneKeyInTwoWorldsAndNailsInEach()
        {
            SavedCharacter character = With();
            for (int n = 1; n <= 2; n++)
            {
                OpenTheCrookedHouse(false);
                Pc reed = JoinedHere(1, house.Whole.X + 10, character);
                Stand(reed, 10);
                WinByFurnishing();
                Assert.AreEqual(n * 12, character.Bag.CountOf(Nail));
                Assert.AreEqual(1, character.Bag.CountOf(KeyOfHome));
                CollectionAssert.Contains(character.Gifts.Given, KeyOfHome);
                var disk = new PretendDisk();
                new Saves(disk).Save(character, harbour, ThatEvening);
                character = new Saves(new PretendDisk(disk.Files)).OpenCharacter(character.Id).It;
            }
        }
    }
}
