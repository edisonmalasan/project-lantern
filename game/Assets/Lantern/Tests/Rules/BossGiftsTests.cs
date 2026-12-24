using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The Doorknocker is not a thing yet: the Nine Skips stand for it, the first of the two cards.
    public sealed class BossGiftsTests
    {
        private const ItemKind Knocker = ItemKind.NineSkips, Note = ItemKind.LowNote;
        private static readonly ItemKind[] Two = { Knocker, Note };

        [Test]
        public void EachChoosesOneOfTwoByThemselves()
        {
            BossGifts ann = Offered(), ben = Offered();
            CollectionAssert.AreEqual(Two, ann.Cards);

            Assert.AreEqual(Note, ann.Choose(Note));
            Assert.AreEqual(Knocker, ben.Choose(Knocker));

            CollectionAssert.AreEqual(new[] { Note }, ann.Given);
            CollectionAssert.AreEqual(new[] { Knocker }, ben.Given);
        }

        [Test]
        public void AChoiceThatArrivesTwiceGivesOneWeapon()
        {
            BossGifts gifts = Offered();
            gifts.Choose(Note);

            Assert.AreEqual(ItemKind.None, gifts.Choose(Note));
            Assert.AreEqual(ItemKind.None, gifts.Choose(Knocker));
            Assert.AreEqual(ItemKind.None, gifts.Settle(Nothing));
            Assert.IsEmpty(gifts.Cards);
        }

        [Test]
        public void WhatIsOnNoCardIsNotGivenAndTheCardsStay()
        {
            BossGifts gifts = Offered();

            Assert.AreEqual(ItemKind.None, gifts.Choose(ItemKind.GrumpyBox));
            Assert.AreEqual(ItemKind.None, gifts.Choose(ItemKind.None));

            CollectionAssert.AreEqual(Two, gifts.Cards);
            Assert.IsEmpty(gifts.Given);
        }

        [Test]
        public void WhoGoesWithoutChoosingGetsTheFirstCardOnceAndALateChoiceNothing()
        {
            BossGifts gifts = Offered();

            Assert.AreEqual(Knocker, gifts.Settle(Nothing));

            Assert.AreEqual(ItemKind.None, gifts.Settle(Nothing));
            Assert.AreEqual(ItemKind.None, gifts.Choose(Note));
            CollectionAssert.AreEqual(new[] { Knocker }, gifts.Given);
        }

        // A crash: the character is read from the file as it was last saved, with its cards open.
        [Test]
        public void AfterAGameWithoutAGoodbyeTheOpenCardsGiveOneWeapon()
        {
            BossGifts before = Offered();
            var after = new BossGifts(before.Given, before.Cards);

            Assert.AreEqual(Knocker, after.Settle(Nothing));

            Assert.AreEqual(ItemKind.None, after.Settle(Nothing));
            var saved = new BossGifts(after.Given, after.Cards);
            Assert.AreEqual(ItemKind.None, saved.Settle(Nothing));
            CollectionAssert.AreEqual(new[] { Knocker }, saved.Given);
        }

        [Test]
        public void TheFirstCardIsOneTheyDoNotHave()
        {
            Assert.AreEqual(Note, Offered().Settle(weapon => weapon == Knocker));
            Assert.AreEqual(Knocker, Offered().Settle(_ => true), "a win gives a weapon, whatever they found since");
        }

        [Test]
        public void WhoHasOneSeesTheOtherAlone()
        {
            var gifts = new BossGifts();
            BossGift gift = gifts.Offer(Two, weapon => weapon == Knocker);

            CollectionAssert.AreEqual(new[] { Note }, gifts.Cards);
            Assert.AreEqual((ItemKind.None, 0), (gift.Settled, gift.Material));
        }

        // Theirs may lie in a chest: the character remembers it.
        [Test]
        public void WhatHeGaveBeforeIsNotOfferedAgain()
        {
            BossGifts gifts = Offered();
            gifts.Choose(Knocker);

            gifts.Offer(Two, Nothing);

            CollectionAssert.AreEqual(new[] { Note }, gifts.Cards);
        }

        [Test]
        public void WhoHasBothGetsEightMoreOfHisMaterial()
        {
            BossGifts gifts = Offered();
            gifts.Choose(Knocker);

            BossGift gift = gifts.Offer(Two, weapon => weapon == Note);

            Assert.AreEqual((ItemKind.None, 8), (gift.Settled, gift.Material));
            Assert.IsEmpty(gifts.Cards);
            Assert.AreEqual(ItemKind.None, gifts.Settle(Nothing));
            StringAssert.Contains("whoever owns both gets 8 bell bronze more", Sheets.Read("docs/sandbox/bosses-and-their-weapons.md"));
        }

        [Test]
        public void WhenHeFallsAgainFirstBothWinsGiveOneWeaponEach()
        {
            BossGifts gifts = Offered();

            BossGift second = gifts.Offer(Two, Nothing);

            Assert.AreEqual((Knocker, 0), (second.Settled, second.Material));
            CollectionAssert.AreEqual(new[] { Note }, gifts.Cards);
            Assert.AreEqual(Note, gifts.Choose(Note));
            CollectionAssert.AreEquivalent(Two, gifts.Given);
        }

        private static bool Nothing(ItemKind weapon) => false;

        private static BossGifts Offered()
        {
            var gifts = new BossGifts();
            BossGift gift = gifts.Offer(Two, Nothing);
            Assert.AreEqual((ItemKind.None, 0), (gift.Settled, gift.Material));
            return gifts;
        }
    }
}
