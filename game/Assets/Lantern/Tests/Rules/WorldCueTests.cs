using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // S5 (#41). The same one-off events reach the local Host and a Guest on a slow, lossy line.
    public sealed partial class WorldMessagesTests
    {
        private static List<(string Kind, Spot At, int Player)> CuesOn(Pc pc)
        {
            var heard = new List<(string, Spot, int)>();
            pc.Guest.LampTouched += (player, at) => heard.Add(("touch", at, player));
            pc.Guest.LooseTrickle += at => heard.Add(("dust", at, -1));
            pc.Guest.LooseLands += at => heard.Add(("land", at, -1));
            return heard;
        }

        [Test]
        public void WorldCueNamesWhoChangedLampOnceEvenWhenTheLineStalls()
        {
            Spot first = LampAt(165).Spot, second = LampAt(170).Spot;
            Pc reed = Joined(7), wick = JoinedHere(0, 162.5f, With()), far = Joined(3, 187.5f);
            var here = CuesOn(wick);
            var there = CuesOn(reed);
            reed.ToGuest.StandStillUntil(now + 2);
            WalkTo(reed, 165.5f);
            WalkTo(reed, 160.5f);
            WalkTo(reed, 165.5f);
            WalkTo(reed, 170.5f);
            WalkTo(reed, 165.5f);
            WalkTo(wick, 170.5f);
            var expected = new[] { ("touch", first, 7), ("touch", second, 7), ("touch", first, 7), ("touch", second, 0) };
            CollectionAssert.AreEqual(expected, here);
            Assert.IsEmpty(there);
            Play(3);
            CollectionAssert.AreEqual(expected, there);
            CollectionAssert.AreEqual(expected, here);
            Assert.IsFalse(far.ToGuest.Sent.Any(bytes => bytes[0] == 150));
        }

        [Test]
        public void WorldCueDoesNotCallABedALamp()
        {
            objects.Put(new WorldObject(ObjectKind.Bed, new Spot(165, Ground)));
            Pc reed = Joined(1);
            var heard = CuesOn(reed);
            WalkTo(reed, 165.5f);
            Play(1);
            Assert.AreEqual(new Spot(165, Ground), harbour.Lamps.Of(reed.Character.Id).First());
            Assert.IsEmpty(heard);
        }

        [Test]
        public void WorldCueDustAndLandingNameTheFootOfTheWholePiece([Values] bool save)
        {
            Pile(162, Ground + 5, 3);
            truth[new Spot(162, Ground + 4)] = new Block(BlockKind.Stone);
            Pc reed = Joined(1), wick = JoinedHere(2, 164.5f, With()), far = Joined(3, 146.5f);
            var here = CuesOn(wick);
            var there = CuesOn(reed);
            reed.ToGuest.StandStillUntil(now + 2);
            Undercut(162, Ground + 4);
            host.Changed(new Spot(162, Ground + 4));
            Play(0.3);
            var dust = ("dust", new Spot(162, Ground + 5), -1);
            var land = ("land", new Spot(162, Ground), -1);
            CollectionAssert.AreEqual(new[] { dust }, here);
            if (save)
            {
                host.LooseGroundLandsNow();
                host.LooseGroundLandsNow();
            }
            else
            {
                Play(0.3);
                CollectionAssert.AreEqual(new[] { dust }, here, "in the air");
                Play(0.8);
            }
            CollectionAssert.AreEqual(new[] { dust, land }, here);
            Assert.IsEmpty(there);
            Play(3);
            CollectionAssert.AreEqual(new[] { dust, land }, there);
            CollectionAssert.AreEqual(new[] { dust, land }, here);
            Assert.IsFalse(far.ToGuest.Sent.Any(bytes => bytes[0] == 150), "exactly at silence");
        }

        [Test]
        public void WorldCueWarningCanBeCancelledAndAPlacementIsNotALanding()
        {
            Pile(161, Ground + 2, 1);
            Pc wick = JoinedHere(2, 160.5f, With());
            var heard = CuesOn(wick);
            var under = new Spot(161, Ground + 1);
            host.Changed(under);
            truth[under] = new Block(BlockKind.Stone);
            host.Changed(under);
            Play(2);
            CollectionAssert.AreEqual(new[] { ("dust", new Spot(161, Ground + 2), -1) }, heard);
        }

        [Test]
        public void WorldCueASecondFallAtTheSameSpotIsNewAndCanLandElsewhere()
        {
            Pc wick = JoinedHere(0, 160.5f, With());
            var heard = CuesOn(wick);
            var from = new Spot(163, Ground + 7);
            var shelf = new Spot(163, Ground + 2);
            for (int n = 0; n < 2; n++)
            {
                Pile(from.X, from.Y, 1);
                host.Changed(from);
                Play(0.6);
                if (n == 0)
                {
                    // The resting place cannot be predicted when the dust begins.
                    truth[shelf] = new Block(BlockKind.Stone);
                    host.Changed(shelf);
                }
                Play(2);
                if (n == 0)
                {
                    Undercut(shelf.X, shelf.Y + 1);
                    Undercut(shelf.X, shelf.Y);
                }
            }
            var dust = ("dust", from, -1);
            CollectionAssert.AreEqual(new[] { dust, ("land", new Spot(163, Ground + 3), -1),
                dust, ("land", new Spot(163, Ground), -1) }, heard);
        }

        [Test]
        public void WorldCueLatePlayersHearOnlyWhatHappensAfterJoining()
        {
            LampAt(165);
            Pile(161, Ground + 7, 2);
            Pc wick = JoinedHere(0, 160.5f, With());
            WalkTo(wick, 165.5f);
            host.Changed(new Spot(161, Ground + 6));
            Play(0.6);
            Pc late = Connect(1);
            var heard = CuesOn(late);
            late.Guest.Join();
            Play(3);
            CollectionAssert.AreEqual(new[] { ("land", new Spot(161, Ground), -1) }, heard);
            Pc last = Connect(2);
            var later = CuesOn(last);
            last.Guest.Join();
            Play(3);
            Assert.IsTrue(last.Guest.IsIn);
            Assert.IsEmpty(later);
        }

        [TestCase(15.9f, 8.9f, true)]
        [TestCase(-15.9f, -8.9f, true)]
        [TestCase(0f, 9f, false)]
        [TestCase(0f, -9f, false)]
        [TestCase(-16f, 0f, false)]
        public void WorldCueUsesTheSameFadeAsTheFirstEvening(float dx, float dy, bool hears)
        {
            Pc reed = Joined(1);
            var heard = CuesOn(reed);
            var spot = new Spot(160, Ground + 10);
            host.See(1, new Body(spot.X + 0.5f + dx, spot.Y + 0.5f + dy, 0.8f, 0.8f));
            Pile(spot.X, spot.Y, 1);
            host.Changed(spot);
            Play(0.3);
            Assert.AreEqual(hears ? 1 : 0, heard.Count);
            Assert.AreEqual(heard.Count, reed.ToGuest.Sent.Count(bytes => bytes[0] == 150));
        }

        [Test]
        public void WorldCueRejectsDamagedMessagesBeforeCallingAnyListener()
        {
            Pc reed = Joined(1);
            var heard = CuesOn(reed);
            byte[] Touch(int player) => new byte[] { 150, 1, 162, 0, Ground, 0 }.Concat(BitConverter.GetBytes(player)).ToArray();
            byte[] good = Touch(1);
            foreach (int stranger in new[] { -1, 77 })
                reed.Guest.Hear(Touch(stranger));
            foreach (byte kind in new byte[] { 0, 4, 255 })
                reed.Guest.Hear(new byte[] { 150, kind, 162, 0, Ground, 0 });
            reed.Guest.Hear(new byte[] { 150, 2, 64, 1, Ground, 0 });
            reed.Guest.Hear(new byte[] { 150, 3, 162, 0, 64, 1 });
            reed.Guest.Hear(good.Take(good.Length - 1).ToArray());
            reed.Guest.Hear(good.Append((byte)0).ToArray());
            reed.Guest.Hear(new byte[] { 150, 2, 162, 0, Ground, 0, 0 });
            Assert.IsEmpty(heard);
            reed.Guest.Hear(good);
            CollectionAssert.AreEqual(new[] { ("touch", new Spot(162, Ground), 1) }, heard);
            host.Hurt(1, 100, HurtFrom.Boss);
            Play(0.3);
            Assert.AreNotEqual(LifeState.Stands, reed.Guest.Lives[1].State);
            reed.Guest.Hear(good);
            Assert.AreEqual(1, heard.Count, "somebody who fell cannot touch a lamp");
        }
    }
}
