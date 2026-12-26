using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;
using Deed = Lantern.Rules.WorldHand.Deed;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private const byte SwingRequest = 201, HandNews = 149;

        private HandPicture WatchHand(Pc watcher, int player = 1)
        {
            watcher.Guest.StepHands(now);
            return watcher.Guest.HandOf(player);
        }

        [Test]
        public void FriendHandShowsTheSlowColumnAlreadyUnderWayAndOnlyNearBy()
        {
            Set(162, 150, BlockKind.Silt);
            Set(162, 151, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();
            Pc wick = Joined(2, 158.5f), far = Joined(3, 60);
            wick.ToGuest.StandStillUntil(now + 0.35);
            Use(hand, reed, Point(162.5f, 150.5f, true), 0.4);

            HandPicture picture = WatchHand(wick);
            Assert.AreEqual(Deed.Dig, picture.Action);
            Assert.AreEqual(new Spot(162, 150), picture.Target);
            Assert.AreEqual(new Spot(162, 151), picture.Second);
            Assert.AreEqual(2.0 / 3, picture.Duration, 0.0001);
            Assert.AreEqual(0.6, picture.Progress, 0.001, "not from zero on arrival");
            Assert.AreEqual(hand.Progress, picture.Progress, 0.001);
            Assert.IsNull(picture.Push);
            Assert.AreEqual(1, reed.ToHost.Sent.Count(m => m[0] == SwingRequest));
            Assert.AreEqual(1, wick.ToGuest.Sent.Count(m => m[0] == HandNews));
            Assert.IsFalse(far.ToGuest.Sent.Concat(reed.ToGuest.Sent).Any(m => m[0] == HandNews));
            Assert.AreEqual(BlockKind.Silt, KindAt(162, 150), "a picture changes nothing");
            Use(hand, reed, new HandInput(), 0.24);
            Assert.AreEqual(Deed.None, WatchHand(wick).Action);
            Assert.AreEqual(2, reed.ToHost.Sent.Count(m => m[0] == SwingRequest));
            Assert.AreEqual(2, wick.ToGuest.Sent.Count(m => m[0] == HandNews));
        }

        [Test]
        public void FriendHandShowsEachAcceptedPushOnceEvenWhenTwoArriveTogether()
        {
            (Pc reed, WorldHand hand) = Handed((1, new Stack(ItemKind.Stone, 3)));
            Pc wick = Joined(2, 158.5f);
            wick.ToGuest.StandStillUntil(now + 0.5);
            var use = Point(162.5f, 150.5f, true);
            use.Choose = 1;
            Use(hand, reed, use, Tick);
            Use(hand, reed, Point(163.5f, 150.5f, true), 0.16);
            Play(0.6);
            Assert.AreEqual(new Spot(162, 150), WatchHand(wick).Push);
            Assert.AreEqual(Deed.Place, wick.Guest.HandOf(1).Action);
            Assert.AreEqual(new Spot(162, 150), wick.Guest.HandOf(1).Push, "reading twice in the same step");
            PlayATick();
            Assert.AreEqual(new Spot(163, 150), WatchHand(wick).Push);
            PlayATick();
            Assert.IsNull(WatchHand(wick).Push);
            Assert.AreEqual(2, wick.ToGuest.Sent.Count(m => m[0] == HandNews));
            Assert.IsFalse(reed.ToGuest.Sent.Any(m => m[0] == HandNews));
        }

        [Test]
        public void FriendHandChangesToTheAxeAndRestartsOnTheSameTree()
        {
            Set(162, 150, BlockKind.Stone);
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(158, 150), 5));
            (Pc reed, WorldHand hand) = Handed();
            Pc wick = Joined(2, 156.5f);
            Use(hand, reed, Point(162.5f, 150.5f, true), 0.3);
            Assert.AreEqual(Deed.Dig, WatchHand(wick).Action);
            var tree = Point(158.5f, 150.5f, true);
            Use(hand, reed, tree, 0.5);
            HandPicture cut = WatchHand(wick);
            Assert.AreEqual(Deed.Cut, cut.Action);
            Assert.AreEqual(1.5, cut.Duration);
            Assert.AreEqual(new Spot(158, 150), cut.Target);
            Assert.IsNull(cut.Second);
            Assert.AreEqual(1.0 / 3, cut.Progress, 0.001);
            Use(hand, reed, new HandInput(), Tick);
            Use(hand, reed, tree, 0.3);
            Assert.AreEqual(0.2, WatchHand(wick).Progress, 0.001);
            Assert.AreEqual(4, reed.ToHost.Sent.Count(m => m[0] == SwingRequest));
            Play(1.5);
            Assert.AreEqual(Deed.None, WatchHand(wick).Action, "even if no stop came");
        }

        [Test]
        public void FriendHandIsSeenBySomeoneJoiningDuringACutAndEndsOutOfSight()
        {
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(162, 150), 5));
            (Pc reed, WorldHand hand) = Handed();
            double began = now;
            Use(hand, reed, Point(162.5f, 150.5f, true), 0.3);
            Pc wick = Connect(2, 158.5f);
            wick.Guest.Join();
            Play(0.5);
            HandPicture cut = WatchHand(wick);
            Assert.AreEqual(Deed.Cut, cut.Action);
            Assert.AreEqual((now - began) / 1.5, cut.Progress, 0.001);
            host.See(2, new Body(80, 150.4f, 0.8f, 0.8f));
            Play(0.2);
            Assert.AreEqual(Deed.None, WatchHand(wick).Action);
            host.See(2, wick.Body);
            Play(0.2);
            Assert.AreEqual(Deed.Cut, WatchHand(wick).Action);
            Assert.AreEqual((now - began) / 1.5, wick.Guest.HandOf(1).Progress, 0.001);
        }

        [TestCase("gone")]
        [TestCase("fell")]
        [TestCase("left")]
        public void FriendHandStopsBeforeTheBlow(string reason)
        {
            Set(162, 150, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();
            Pc wick = Joined(2, 158.5f);
            Use(hand, reed, Point(162.5f, 150.5f, true), 0.3);
            Assert.AreEqual(Deed.Dig, WatchHand(wick).Action);
            if (reason == "gone")
            {
                Set(162, 150, BlockKind.None);
                host.Changed(new Spot(162, 150));
            }
            else if (reason == "fell")
                Assert.IsTrue(host.Hurt(1, 10000, HurtFrom.NoArmourHelps));
            else
                Leave(reed);
            Play(0.2);
            Assert.AreEqual(Deed.None, WatchHand(wick).Action);
            Assert.AreEqual(0, wick.Guest.HandOf(1).Progress);
        }

        [Test]
        public void FriendHandIsQuietForARejectedPlacement()
        {
            (Pc reed, WorldHand hand) = Handed((1, new Stack(ItemKind.Stone, 2)));
            Pc wick = Joined(2, 158.5f);
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(162, 150)));
            var use = Point(162.5f, 150.5f, true);
            use.Choose = 1;
            Use(hand, reed, use, Tick);
            Assert.IsNotNull(hand.Push, "the Guest sees room");
            Play(0.3);
            Assert.IsNull(WatchHand(wick).Push);
            Assert.IsFalse(wick.ToGuest.Sent.Any(m => m[0] == HandNews));
        }

        [TestCase(ItemKind.StoneWall)]
        [TestCase(ItemKind.Lamp)]
        public void FriendHandShowsWallsAndObjectsToTheHostsOwnPlayer(ItemKind kind)
        {
            (Pc reed, WorldHand hand) = Handed((1, new Stack(kind, 2)));
            WorldGuest own = host.JoinHere(2, NewCharacter("Wick"), new Body(158.5f, 150.4f, 0.8f, 0.8f));
            var at = Point(162.5f, 150.5f);
            at.Choose = 1;
            Press(hand, reed, at);
            own.StepHands(now);
            Assert.AreEqual(Deed.Place, own.HandOf(1).Action);
            Assert.AreEqual(new Spot(162, 150), own.HandOf(1).Push);
            own.StepHands(now + Tick);
            Assert.IsNull(own.HandOf(1).Push);
        }

        [Test]
        public void FriendHandShowsPickingAndTakingBackButNotAnotherSwingAfterACut()
        {
            objects.Put(new WorldObject(ObjectKind.Glowbud, new Spot(162, 150)));
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(163, 150)));
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(158, 150), 5));
            (Pc reed, WorldHand hand) = Handed();
            Pc wick = Joined(2, 156.5f);
            Press(hand, reed, Point(162.5f, 150.5f));
            Assert.AreEqual(Deed.Pick, WatchHand(wick).Action);
            Assert.AreEqual(new Spot(162, 150), wick.Guest.HandOf(1).Push);
            Press(hand, reed, Point(163.5f, 150.5f));
            Assert.AreEqual(Deed.TakeBack, WatchHand(wick).Action);
            Use(hand, reed, Point(158.5f, 150.5f, true), 1.52);
            Play(0.3);
            Assert.IsNull(objects[new Spot(158, 150)]);
            Assert.AreEqual(Deed.None, WatchHand(wick).Action);
        }

        [Test]
        public void FriendHandDoesNotStartForEmptyGroundOrOutOfReachOrTheWrongTime()
        {
            Set(162, 150, BlockKind.Stone);
            Set(175, 150, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();
            Pc wick = Joined(2, 158.5f);
            Use(hand, reed, Point(162.5f, 150.5f, true), Tick);
            byte[] swing = reed.ToHost.Sent.Single(m => m[0] == SwingRequest);
            reed.ToHost.Cut();
            // The request header ends after the two body coordinates, then the deed and the Spot.
            byte[] changed = (byte[])swing.Clone();
            changed[16] = 163;
            host.Hear(1, changed);
            PlayATick();
            changed[16] = 175;
            BitConverter.GetBytes(2).CopyTo(changed, 3);
            host.Hear(1, changed);
            PlayATick();
            BitConverter.GetBytes(3).CopyTo(swing, 3);
            BitConverter.GetBytes(99.0).CopyTo(swing, swing.Length - 8);
            host.Hear(1, swing);
            Play(0.3);
            Assert.IsFalse(wick.ToGuest.Sent.Any(m => m[0] == HandNews));
            Assert.AreEqual(BlockKind.Stone, KindAt(162, 150));
        }

        [Test]
        public void FriendHandLimitsChangesWithoutSpendingOtherPresses()
        {
            Set(162, 150, BlockKind.Stone);
            Set(163, 150, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();
            Pc wick = Joined(2, 158.5f);
            var heard = new System.Collections.Generic.List<Refusal>();
            reed.Guest.HostRefused += heard.Add;
            for (int i = 0; i < 60; i++)
                Use(hand, reed, Point(162.5f + i % 2, 150.5f, true), Tick);
            Assert.AreEqual(60, reed.ToHost.Sent.Count(m => m[0] == SwingRequest));
            Assert.AreEqual(Refusal.None, reed.Guest.Mark(2, true, reed.Body));
            Play(0.4);
            int news = wick.ToGuest.Sent.Count(m => m[0] == HandNews);
            Assert.Greater(news, 1);
            Assert.Less(news, 45, "15 changes a second and at most 1.5 seconds saved");
            Assert.IsTrue(reed.Character.Bag.IsFavourite(2));
            CollectionAssert.IsEmpty(heard);
            Assert.AreEqual(BlockKind.Stone, KindAt(162, 150));
            Assert.AreEqual(BlockKind.Stone, KindAt(163, 150));
        }

        [Test]
        public void FriendHandEndsWhenTheSecondBlockGoesAndShowsTheNewColumn()
        {
            Set(162, 150, BlockKind.Stone);
            Set(162, 151, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();
            Pc wick = Joined(2, 158.5f);
            var digging = Point(162.5f, 150.5f, true);
            Use(hand, reed, digging, 0.24);
            Assert.AreEqual(new Spot(162, 151), WatchHand(wick).Second);
            Set(162, 151, BlockKind.None);
            host.Changed(new Spot(162, 151));
            Play(0.16);
            Assert.AreEqual(Deed.None, WatchHand(wick).Action);
            Use(hand, reed, digging, 0.24);
            HandPicture again = WatchHand(wick);
            Assert.AreEqual(Deed.Dig, again.Action);
            Assert.IsNull(again.Second);
            Assert.AreEqual(hand.Progress, again.Progress, 0.001);
        }

        [Test]
        public void FriendHandNeverStartsFromAFallenPlayer()
        {
            Set(162, 150, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();
            Pc wick = Joined(2, 158.5f);
            Assert.IsTrue(host.Hurt(1, 10000, HurtFrom.NoArmourHelps));
            Use(hand, reed, Point(162.5f, 150.5f, true), 0.3);
            Assert.IsFalse(wick.ToGuest.Sent.Any(m => m[0] == HandNews));
        }
    }
}
