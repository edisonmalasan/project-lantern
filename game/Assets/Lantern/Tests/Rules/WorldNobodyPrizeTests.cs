using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private static readonly ItemKind Nail = (ItemKind)154, KeyOfHome = (ItemKind)155;

        [Test]
        public void NobodyPrizeAWinLeavesBothCardsInOrderAndPaysEachParticipant()
        {
            OpenTheCrookedHouse(false);
            host.Rolls = new Rolls(n => 0);
            Pc reed = Comes(1, 10, Armed()), wick = Comes(2, 12);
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
            Pc late = Comes(3, 7);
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
                Furniture(ItemKind.Lamp, 8);
                Furniture(ItemKind.Table, 9);
                Furniture(ItemKind.Chair, 11);
                TheDimBegins();
                Fight(32);
                Assert.AreEqual(BossPhase.Beaten, Home.Phase);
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
