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
            Use(hand, reed, Point(162.5f, 150.5f, true), 0.3);
            Pc wick = Connect(2, 158.5f);
            wick.Guest.Join();
            Play(0.5);
            HandPicture cut = WatchHand(wick);
            Assert.AreEqual(Deed.Cut, cut.Action);
            Assert.AreEqual(0.8 / 1.5, cut.Progress, 0.001);
            host.See(2, new Body(80, 150.4f, 0.8f, 0.8f));
            Play(0.2);
            Assert.AreEqual(Deed.None, WatchHand(wick).Action);
            host.See(2, wick.Body);
            Play(0.2);
            Assert.AreEqual(Deed.Cut, WatchHand(wick).Action);
            Assert.AreEqual(0.8, wick.Guest.HandOf(1).Progress, 0.001);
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
    }
}
