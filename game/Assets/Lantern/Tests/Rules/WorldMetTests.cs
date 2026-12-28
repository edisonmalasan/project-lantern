using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Slice 2 of docs/sandbox/ticket-ask-crumb.md (#100): Host and Guests recording whom each player has met.
    public sealed partial class WorldMessagesTests
    {
        private const byte TellsCharacter = 74;

        [Test]
        public void OnlyThoseWhoTookPartMeetAMobAndNotWhoStoodNearOrJoinedLate([Values] bool hostPlays)
        {
            Pc a = hostPlays ? JoinedHere(1, 160.5f, With()) : Joined(1, 160.5f);
            Pc b = Joined(2, 162.5f);
            Pc bystander = Joined(3, 164.5f);
            int mob = Trundler(166);
            Play(0.3);

            host.MobBeaten(mob, new[] { 1, 2 }, Even(), player => 0);
            Play(1);
            Pc late = Joined(4, 165.5f);

            Assert.IsTrue(a.Character.Met.Has(MobKind.Trundler));
            Assert.IsTrue(b.Character.Met.Has(MobKind.Trundler));
            Assert.IsFalse(bystander.Character.Met.Has(MobKind.Trundler));
            Assert.IsFalse(late.Character.Met.Has(MobKind.Trundler));
            CollectionAssert.AreEqual(host.WhoIs(1).Met.Pack(), a.Character.Met.Pack());
            CollectionAssert.AreEqual(host.WhoIs(2).Met.Pack(), b.Character.Met.Pack());
        }

        [Test]
        public void WhenAFourthLeavesBeforeTheBlowTheOtherThreeStillMeetTheMob()
        {
            Pc a = JoinedHere(1, 160.5f, With()), b = Joined(2, 162.5f), c = Joined(3, 164.5f), d = Joined(4, 166.5f);
            int mob = Trundler(168);
            Play(0.3);
            Leave(d);

            host.MobBeaten(mob, new[] { 1, 2, 3, 4 }, Even(), player => 0);
            Play(1);

            foreach (Pc pc in new[] { a, b, c })
                Assert.IsTrue(pc.Character.Met.Has(MobKind.Trundler), $"player {pc.Player}");
            Assert.IsFalse(d.Character.Met.Has(MobKind.Trundler));
        }

        [Test]
        public void AGhostWhoTookPartStillMeetsTheMob()
        {
            Pc fallen = Joined(1, 160.5f), standing = JoinedHere(2, 163.5f, With());
            int mob = Trundler(166);
            Play(0.3);
            host.Hurt(1, 100, HurtFrom.Mob);
            Play(0.5);
            Assert.AreEqual(LifeState.Ghost, host.LifeOf(1).Value.State);

            host.MobBeaten(mob, new[] { 1, 2 }, Even(), player => 0);
            Play(1);

            Assert.IsTrue(fallen.Character.Met.Has(MobKind.Trundler));
            Assert.IsTrue(standing.Character.Met.Has(MobKind.Trundler));
        }

        [Test]
        public void GuestKnowsItFromTheSameCharacterMessageThatBringsTheCoins()
        {
            Pc guest = Joined(1, 160.5f);
            int mob = Trundler(165);
            Play(0.3);
            int charactersBefore = guest.ToGuest.Sent.Count(bytes => bytes[0] == TellsCharacter);
            int coinsBefore = guest.Character.Coins;

            host.MobBeaten(mob, new[] { 1 }, Even(), player => 0);
            Play(1);

            Assert.AreEqual(charactersBefore + 1, guest.ToGuest.Sent.Count(bytes => bytes[0] == TellsCharacter),
                "No extra Character message for Met.");
            Assert.Greater(guest.Character.Coins, coinsBefore);
            Assert.IsTrue(guest.Character.Met.Has(MobKind.Trundler));
        }

        [Test]
        public void ALooseEndIsMetOnlyWhenItsWoundPotBreaksNotWhenItWindsUp()
        {
            Pc reed = Joined(1, 160.5f);
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(165, Ground)));
            int mob = Mobs.Add(New(MobKind.LooseEnd, 164.5f, Ground + 0.95f, true));
            Play(0.3);

            host.MobBeaten(mob, new[] { 1 }, Even(), player => 0);
            Play(0.5);
            Assert.AreEqual(MobAct.WoundPot, Mobs[mob].Act, "It wound itself up.");
            Assert.IsFalse(reed.Character.Met.Has(MobKind.LooseEnd), "Not beaten yet.");

            host.MobBeaten(mob, new[] { 1 }, Even(), player => 0);
            Play(0.5);
            Assert.IsFalse(Mobs.Has(mob));
            Assert.IsTrue(reed.Character.Met.Has(MobKind.LooseEnd));
        }

        [Test]
        public void CoinsOnlyFromAHelperStillCountsAsMeetingTheMob()
        {
            Pc reed = Joined(1, 160.5f);
            StandForTwoMinutes(reed, isStill: true);
            int mob = Trundler(163);
            int bagBefore = reed.Character.Bag.CountOf(ItemKind.Scrap);
            int coinsBefore = reed.Character.Coins;

            host.MobBeaten(mob, new[] { 1 }, Even(), player => 0, byHelper: true);
            Play(1);

            Assert.AreEqual(bagBefore, reed.Character.Bag.CountOf(ItemKind.Scrap), "coins only");
            Assert.AreEqual(coinsBefore + Mob.Of(MobKind.Trundler).Coins, reed.Character.Coins);
            Assert.IsTrue(reed.Character.Met.Has(MobKind.Trundler));
        }

        [Test]
        public void OpeningASummerBeetlesCaseCountsAsMeetingItForWhoGotAGem()
        {
            Pc near = Joined(1, 160.5f), far = Joined(2, 180.5f), hostNear = JoinedHere(3, 162.5f, With());
            int beetle = Mobs.Add(New(MobKind.SummerBeetle, 164.5f, Ground + 0.4f, true));
            Play(0.3);

            host.CaseOpens(beetle);
            Play(1);

            Assert.IsTrue(near.Character.Met.Has(MobKind.SummerBeetle));
            Assert.IsTrue(hostNear.Character.Met.Has(MobKind.SummerBeetle));
            Assert.IsFalse(far.Character.Met.Has(MobKind.SummerBeetle));
        }

        [Test]
        public void SplitPantomimeCamelCountsOnceWhenTheLastHalfFalls()
        {
            Pc reed = Joined(1, 159, Armed()), wick = Joined(2), gold = Joined(3);
            var (front, back) = SplitAtForty(reed);
            var lucky = new Rolls(n => 0);

            host.MobBeaten(front, new[] { 2 }, lucky, player => 0);
            Play(0.4);
            Assert.IsFalse(reed.Character.Met.Has(MobKind.PantomimeCamel));
            Assert.IsFalse(wick.Character.Met.Has(MobKind.PantomimeCamel));

            host.MobBeaten(back, new[] { 3 }, lucky, player => 0);
            Play(0.5);
            foreach (Pc pc in new[] { reed, wick, gold })
                CollectionAssert.AreEqual(new[] { MobKind.PantomimeCamel }, pc.Character.Met.Mobs, $"player {pc.Player}");
        }

        [Test]
        public void GivePrizeRecordsTheBossBeforeChoosingACardForHostAndGuest([Values] bool ghost)
        {
            Pc a = JoinedHere(1, 160.5f, With()), b = Joined(2, 163.5f), absent = Joined(3, 166.5f);
            if (ghost)
            {
                host.Hurt(2, 100, HurtFrom.Boss);
                Play(0.5);
                Assert.AreEqual(LifeState.Ghost, host.LifeOf(2).Value.State);
            }

            host.GivePrize(Hush.Prize, new[] { 1, 2 }, Even());
            Play(1);

            Assert.AreEqual(2, a.Character.Gifts.Cards.Count, "Cards still open.");
            Assert.AreEqual(2, b.Character.Gifts.Cards.Count, "Cards still open.");
            Assert.IsTrue(a.Character.Met.HasBoss(Hush.Number));
            Assert.IsTrue(b.Character.Met.HasBoss(Hush.Number));
            Assert.IsFalse(absent.Character.Met.HasBoss(Hush.Number));
        }

        [Test]
        public void ReceivingABossWeaponFromAFriendDoesNotCountAsMeetingTheBoss()
        {
            SavedCharacter giver = With();
            giver.Bag.Put(10, new Stack(ItemKind.Doorknocker, 1));
            Pc a = Joined(1, 160.5f, giver), b = Joined(2, 161.5f);

            a.Guest.Throw(10, 1, 161.5f, Ground + 0.5f, a.Body);
            Play(1);
            int id = loose.Ids.Single();
            b.Guest.PickUp(id, b.Body);
            Play(1);

            Assert.AreEqual(1, b.Character.Bag.CountOf(ItemKind.Doorknocker));
            Assert.IsFalse(b.Character.Met.HasBoss(Hush.Number));
        }
    }
}
