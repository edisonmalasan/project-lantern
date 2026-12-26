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
    }
}
