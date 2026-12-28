using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The weapons of the lands meet going home, the painter and loose ground (#91).
    public sealed partial class WorldMessagesTests
    {
        [TestCase(ItemKind.CamelSpit)]
        [TestCase(ItemKind.ColdNose)]
        [TestCase(ItemKind.LongSting)]
        public void WeaponsTogetherUsingTheWeaponEndsTheHoldToGoHome(ItemKind weapon)
        {
            LampAt(170);
            Pc reed = Joined(1, character: Armed(weapon)), wick = Joined(2);
            var moves = MovesOn(reed);
            Blow? seen = null;
            wick.Guest.WeaponUsed += blow => seen = blow;
            Assert.AreEqual(HealUse.Begin, HomeKey(reed));
            Play(0.5);
            Assert.AreEqual(HomeResult.Lamp, reed.Guest.HomeAnswer);
            Assert.AreEqual(HomeSign.Lamp, wick.Guest.HomeSigns[1]);
            // No HomeAction.Cancel from the player. The use itself must end the hold.
            Swing(reed, weapon);
            Fight(0.5);
            Assert.AreEqual(weapon, seen?.Weapon);
            Assert.AreEqual(HomeResult.Cancelled, reed.Guest.HomeAnswer);
            Assert.IsFalse(reed.Guest.HomeRing);
            Assert.IsEmpty(wick.Guest.HomeSigns);
            Fight(3);
            Assert.IsEmpty(moves);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void WeaponsTogetherColdNoseDeliversThePotAndItsTools(bool onePlace)
        {
            SavedCharacter who = onePlace ? FullBag(0, new Stack(ItemKind.ColdNose, 1)) : Armed(ItemKind.ColdNose);
            if (onePlace)
                who.Bag.Put(12, default);
            Pc reed = Joined(1, character: who), wick = Joined(2, 162.5f);
            var pot = new Thing(ItemKind.PaintPot, colour: 7);
            int id = loose.Add(new Stack(pot, 1), OnGround(169));
            Swing(reed, ItemKind.ColdNose);
            PlayUntil(() => loose.IsCarried(id), 2);
            Fight(0.3);
            Assert.AreEqual(ItemKind.PaintPot, wick.Guest.Helpers[1].Carries);
            AssertToolCounts(HostsBag(reed), 0, 0, 0);
            PlayUntil(() => loose[id].IsNothing, 2);
            Fight(0.5);
            Assert.AreEqual(1, HostsBag(reed).CountOf(ItemKind.PaintPot));
            if (onePlace)
            {
                AssertToolCounts(HostsBag(reed), 0, 0, 0);
                CollectionAssert.AreEquivalent(PaintTools, reed.Character.Owed.Things.Select(s => s.Kind));
            }
            else
                AssertToolCounts(HostsBag(reed), 1, 1, 1);
            AssertAsTold(reed);
            AssertToolCounts(HostsBag(wick), 0, 0, 0);
            AssertTheSameThings();
        }

        [Test]
        public void WeaponsTogetherTheMarkStaysOnTheLiftedMobUntilItsOriginalEnd()
        {
            Pc reed = JoinedHere(9, 160.5f, Armed(ItemKind.LongSting)), wick = Joined(2);
            int mob = Dummy(166);
            StingAt(reed, mob);
            LineMark mark = reed.Guest.LineMarks.Single();
            var lifted = Lifted();
            Drops(166, Ground + 4, 2);
            Fight(2);
            CollectionAssert.AreEqual(new[] { mob }, lifted);
            Assert.AreEqual((166f, Ground + 2.6f), WhereIs(Mobs[mob]));
            Assert.AreEqual(59985, Mobs[mob].Health);
            Assert.AreEqual(mark, wick.Guest.LineMarks.Single());
            Assert.AreEqual(23, host.Weapons.HelperHit(9, mob, 20, now).Damage);
            AssertTheSameMobs(wick);
            Fight(mark.Until - now + 0.5);
            Assert.IsEmpty(wick.Guest.LineMarks);
            Assert.AreEqual(20, host.Weapons.HelperHit(9, mob, 20, now).Damage);
        }

        [Test]
        public void WeaponsTogetherRubbleLiftsThePreyOutOfTheMouth()
        {
            KeeperOfNose();
            int mob = SnipperForNose();
            PlayUntil(() => host.TakerOf(mob).HasValue, 2);
            float x = Mobs[mob].X;
            Drops((int)x, Ground + 4, 2);
            host.LooseGroundLandsNow();
            Assert.IsNull(host.TakerOf(mob));
            Assert.AreEqual((x, Ground + 2.8f), WhereIs(Mobs[mob]));
            Assert.AreEqual(9, Mobs[mob].Health);
            Fight(Tick);
            Assert.AreEqual(0, HelperState.Of(Nose).TakenMob);
            Assert.IsFalse(host.MobStops.MayStop(mob, now));
        }

        [Test]
        public void WeaponsTogetherRubbleOnTheCarrierAloneEndsTheCarry([Values] bool holding)
        {
            Pc reed = KeeperOfNose();
            int mob = SnipperForNose();
            PlayUntil(() => host.TakerOf(mob).HasValue, 2);
            if (holding)
            {
                // Stop with the Snipper clear of the column that hits the Nose.
                Move(reed, 160.85f);
                PlayUntil(() => Nose.Mood == HelperMood.Holds, 2);
                Move(reed, 158.5f);
            }
            Assert.AreEqual(holding ? HelperMood.Holds : HelperMood.Hauls, Nose.Mood);
            var was = WhereIs(Mobs[mob]);
            int column = (int)Nose.X;
            Assert.LessOrEqual(column + 1, Mobs[mob].X - Mobs[mob].Room.Width / 2);
            Drops(column, Ground + 4, 2);
            host.LooseGroundLandsNow();
            Assert.IsNull(host.TakerOf(mob));
            Assert.AreEqual(was, WhereIs(Mobs[mob]));
            Assert.AreEqual(0, HelperState.Of(Nose).TakenMob);
            byte before = Nose.Steams;
            Fight(Tick);
            Assert.AreEqual(before + 1, Nose.Steams);
        }

        [Test]
        public void WeaponsTogetherRubbleOnTheWalkHomeLeavesOneStackOnTopEvenIfTheOwnerLeavesAtOnce()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.ColdNose)), wick = Joined(2);
            var bricks = new Stack(ItemKind.Brick, 7);
            int id = loose.Add(bricks, OnGround(171));
            Swing(reed, ItemKind.ColdNose);
            PlayUntil(() => loose.IsCarried(id), 2);
            Assert.AreEqual(HelperMood.Walks, host.Weapons.Helpers.Of(1).Mood);
            int column = loose.At(id).X;
            var above = new Spot(column, Ground + 2);
            Drops(column, Ground + 4, 2);
            host.LooseGroundLandsNow();
            var beforeLeaving = (loose.At(id), loose.IsThereFor(id, 1), loose.IsThereFor(id, 2));
            Leave(reed); // No Tick between settling the ground for a save and disconnecting.
            Assert.AreEqual(id, loose.Ids.Single());
            Assert.AreEqual((above, bricks), (loose.At(id), loose[id]));
            Assert.AreEqual((above, true, false), beforeLeaving);
            Assert.IsTrue(loose.IsThereFor(id, 2));
            LooseItems opened = SavedAndOpened().Loose;
            int saved = opened.Ids.Single();
            Assert.AreEqual((above, bricks), (opened.At(saved), opened[saved]));
            Assert.IsTrue(opened.IsThereFor(saved, 2));
            Fight(0.5);
            Assert.AreEqual(above, wick.Guest.Loose[id].Spot);
            AssertTheSameThings();
        }

        [Test]
        public void WeaponsTogetherRubbleOnTheClimbLeavesTheStackAboveTheNewFloor()
        {
            KeeperOfNose();
            int id = DownTheShaft(10);
            PlayUntil(() => loose.IsCarried(id), 4);
            Drops(166, Ground + 2, 3);
            host.LooseGroundLandsNow();
            var above = new Spot(166, Ground - 7);
            Assert.AreEqual(above, loose.At(id));
            Assert.IsFalse(loose.IsCarried(id), "even before the next step, for a save");
            byte before = Nose.Steams;
            Fight(Tick);
            Assert.AreEqual(before + 1, Nose.Steams);
            Assert.AreEqual(above, loose.At(id), "letting go must not put it back under the rubble");
            Assert.IsFalse(loose.IsCarried(id));
            Assert.IsTrue(loose.IsThereFor(id, 9));
            Assert.IsFalse(loose.IsThereFor(id, 2));
            Assert.AreEqual(ItemKind.None, Nose.Carries);
            LooseItems opened = SavedAndOpened().Loose;
            int saved = opened.Ids.Single();
            Assert.AreEqual((above, new Stack(ItemKind.Brick, 7)), (opened.At(saved), opened[saved]));
        }
    }
}
