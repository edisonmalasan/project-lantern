using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Rest and remember: whoever rests in a bed goes home to it later (#101, slice 7).
    public sealed partial class WorldMessagesTests
    {
        private Spot BedAt(int x, ObjectKind kind = ObjectKind.Bed)
        {
            var spot = new Spot(x, Ground);
            // A player's own: it falls when its ground goes, as one of the World's does not.
            objects.Put(kind == ObjectKind.Bed ? new WorldObject(new Thing(ItemKind.Bed), spot) : new WorldObject(kind, spot));
            return spot;
        }

        private static List<HomeResult> RestsOf(Pc pc)
        {
            var heard = new List<HomeResult>();
            pc.Guest.RestAnswered += heard.Add;
            return heard;
        }

        private Spot? BedOf(Pc pc) => harbour.Beds.Of(pc.Character.Id);

        // What the Host says to this request, whatever their PC would have asked.
        private HomeResult RestAnswer(Pc pc, byte[] honest, Action<byte[]> change = null)
        {
            Arrives(pc, honest, change);
            return LastHomeAnswer(pc);
        }

        [Test]
        public void OwnBedIsTheOneTheyRestInByEitherHalf([Values] bool local, [Values] bool rightHalf)
        {
            Spot bed = BedAt(165);
            float beside = rightHalf ? 167.5f : 164.5f, reaches = rightHalf ? 167.25f : 164.75f;
            Pc a = local ? JoinedHere(1, beside, With()) : Joined(1, beside);
            var heard = RestsOf(a);
            int changes = 0;
            host.BedChanged += () => changes++;
            Assert.IsNull(a.Guest.BedAt(a.Body));
            Assert.IsFalse(a.Guest.Rest(a.Body));
            WalkTo(a, reaches);
            Assert.IsNull(BedOf(a), "touching it is no rest");

            Assert.AreEqual(bed, a.Guest.BedAt(a.Body));
            for (int i = 0; i < 2; i++)
            {
                Assert.IsTrue(a.Guest.Rest(a.Body));
                Play(0.5);
                Assert.AreEqual((bed, 1), (BedOf(a), changes), "once is enough to save");
            }

            Assert.AreEqual(new[] { HomeResult.Rested, HomeResult.Rested }, heard);
            Assert.AreEqual(reaches, a.Body.X, "straight up again, where they are");
        }

        [Test]
        public void OwnBedIsTheNearerOfTwoSideBySide()
        {
            Spot left = BedAt(165), right = BedAt(167);
            Pc a = JoinedHere(1, 166.9f, With());
            Assert.AreEqual(left, a.Guest.BedAt(a.Body));
            WalkTo(a, 167.1f);
            Assert.AreEqual(right, a.Guest.BedAt(a.Body));
            a.Guest.Rest(a.Body);
            Assert.AreEqual(right, BedOf(a));
        }

        [Test]
        public void OwnBedCannotBeOneFarAwayNorAnythingElse()
        {
            Spot near = BedAt(165), far = BedAt(200), springs = BedAt(168, ObjectKind.OldBed), lamp = LampAt(166 + 3).Spot;
            Pc a = Joined(1, 166);
            a.Guest.Rest(a.Body);
            byte[] honest = a.ToHost.Sent.Last();
            Assert.AreEqual((205, 20, 4), ((int)honest[0], honest.Length, (int)honest[15]));
            a.ToHost.Cut();
            void Names(byte[] message, Spot spot)
            {
                BitConverter.GetBytes((ushort)spot.X).CopyTo(message, 16);
                BitConverter.GetBytes((ushort)spot.Y).CopyTo(message, 18);
            }

            Assert.AreEqual(HomeResult.NoBed, RestAnswer(a, honest, message => Names(message, far)));
            Assert.AreEqual(HomeResult.NoBed, RestAnswer(a, honest, message => Names(message, new Spot(166, Ground + 3))));
            Assert.IsNull(BedOf(a));
            Assert.AreEqual(HomeResult.Rested, RestAnswer(a, honest, message => Names(message, new Spot(166, Ground))), "its other half");
            Assert.AreEqual(near, BedOf(a));

            // The message still says that they stand at the bed, and a moment ago they did.
            WalkTo(a, 200.5f);
            Assert.AreEqual(HomeResult.NoBed, RestAnswer(a, honest));
            Assert.AreEqual(HomeResult.Rested, RestAnswer(a, honest, message => Names(message, far)));
            Assert.AreEqual(far, BedOf(a));

            WalkTo(a, 168.9f);
            Assert.IsNull(a.Guest.BedAt(a.Body), "an old bed for springs");
            Assert.AreEqual(HomeResult.NoBed, RestAnswer(a, honest, message => Names(message, springs)));
            Assert.AreEqual(HomeResult.NoBed, RestAnswer(a, honest, message => Names(message, lamp)));
            Assert.AreEqual(far, BedOf(a));
        }

        [Test]
        public void OwnBedIsForgottenForNoTouchAndStaysWhenItIsGone()
        {
            Spot first = BedAt(155), slept = BedAt(165);
            Pc a = JoinedHere(1, 156, With());
            Play(0.2);
            WalkTo(a, 165.5f);
            Assert.IsTrue(a.Guest.Rest(a.Body));
            WalkTo(a, 156);
            Assert.AreEqual(first, harbour.Lamps.Of(a.Character.Id)[0]);
            Assert.AreEqual(slept, BedOf(a));
            for (int x = 100; x < 116; x++)
                harbour.Lamps.Touch(a.Character.Id, truth, LampAt(x));
            CollectionAssert.DoesNotContain(harbour.Lamps.Of(a.Character.Id), slept);
            Assert.AreEqual(slept, BedOf(a));

            foreach (int x in new[] { slept.X, slept.X + 1 })
            {
                var below = new Spot(x, Ground - 1);
                truth[below] = default;
                objects.LetGo(below, loose);
            }
            Assert.IsNull(objects[slept]);
            Assert.AreEqual(slept, BedOf(a), "one that is put back there counts again");
        }

        [Test]
        public void OwnBedIsOnlyTheSleepersAndOnlyInThisWorld()
        {
            Spot one = BedAt(155), other = BedAt(165);
            Pc a = Joined(1, 156), b = Joined(2, 156);
            Assert.IsTrue(a.Guest.Rest(a.Body));
            Play(0.5);
            Assert.AreEqual((one, (Spot?)null), (BedOf(a), BedOf(b)));
            WalkTo(b, 166);
            Assert.IsTrue(b.Guest.Rest(b.Body));
            Play(0.5);
            Assert.AreEqual((one, other), (BedOf(a), BedOf(b)));
            Leave(a);
            a = Joined(3, 156, AsTheyWere(a));
            Assert.AreEqual(one, BedOf(a), "it goes by the character");

            SavedWorld before = harbour;
            SavedCharacter who = AsTheyWere(a);
            MakeWorld(320);
            Spot elsewhere = BedAt(170);
            Pc there = JoinedHere(1, 171, new SavedCharacter(who.Id, "Wren", Bag.ToStartWith()));
            Assert.IsNull(BedOf(there));
            Assert.IsTrue(there.Guest.Rest(there.Body));
            Assert.AreEqual((elsewhere, one), (BedOf(there), before.Beds.Of(who.Id)));
        }

        [Test]
        public void OwnBedEndsAHoldForGoingHome()
        {
            LampAt(170);
            Spot bed = BedAt(160);
            Pc a = Joined(1);
            var moves = MovesOn(a);
            var heard = RestsOf(a);
            HomeKey(a);
            SendHeld(a);
            Play(1);
            Assert.AreEqual(HomeResult.Lamp, a.Guest.HomeAnswer);
            Assert.IsTrue(a.Guest.Rest(a.Body));
            Play(4);
            Assert.AreEqual((HomeResult.Cancelled, false), (a.Guest.HomeAnswer, a.Guest.HomeRing));
            Assert.AreEqual(new[] { HomeResult.Rested }, heard);
            Assert.AreEqual(bed, BedOf(a));
            Assert.IsEmpty(moves);
        }

        [Test]
        public void OwnBedIsNotGivenToOneWhoAsksTooOftenOrHasFallen()
        {
            BedAt(160);
            Pc a = Joined(1), b = Joined(2);
            a.Guest.Rest(a.Body);
            byte[] honest = a.ToHost.Sent.Last();
            a.ToHost.Cut();
            host.Hurt(1, 100, HurtFrom.Boss);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            Assert.AreEqual(HomeResult.Retry, RestAnswer(a, honest));
            Assert.IsNull(BedOf(a));

            b.Guest.Rest(b.Body);
            honest = b.ToHost.Sent.Last();
            b.ToHost.Cut();
            Assert.AreEqual(HomeResult.Rested, RestAnswer(b, honest));
            for (int i = 0; i < 100; i++)
                Arrives(b, honest);
            Assert.AreEqual(HomeResult.Retry, LastHomeAnswer(b));
            Play(1);
            Assert.AreEqual(HomeResult.Rested, RestAnswer(b, honest));
        }

        [Test]
        public void OwnBedNeedsAWholeMessageAndHearsOneAnswer()
        {
            BedAt(160);
            Pc a = Joined(1);
            var heard = RestsOf(a);
            a.Guest.Rest(a.Body);
            byte[] honest = a.ToHost.Sent.Last();
            a.ToHost.Cut();
            int answers = Told(a, 155);
            foreach (byte[] bad in new[] { honest.Append((byte)0).ToArray(), honest.Take(18).ToArray(), honest.Take(16).ToArray() })
                Arrives(a, bad);
            Assert.AreEqual((answers, (Spot?)null), (Told(a, 155), BedOf(a)));

            byte[] Says(byte result) => new byte[] { 155, 1, honest[1], honest[2] }.Concat(honest.Skip(3).Take(4)).Append(result).ToArray();
            byte[] otherStay = Says(16), otherNumber = Says(16);
            otherStay[2]++;
            otherNumber[4]++;
            a.Guest.Hear(otherStay);
            a.Guest.Hear(otherNumber);
            a.Guest.Hear(Says(20));
            Assert.IsEmpty(heard);
            a.Guest.Hear(Says(16));
            a.Guest.Hear(Says(15));
            Assert.AreEqual(new[] { HomeResult.NoBed }, heard);
            Assert.AreEqual(HomeResult.None, a.Guest.HomeAnswer);
        }
    }
}
