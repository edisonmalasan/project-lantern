using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The Latchkey: whoever wears it goes home to the bed that they rested in last (#101, slice 8).
    public sealed partial class WorldMessagesTests
    {
        private static WearPlace Ring(int number) => new WearPlace(WearKind.Accessory, number);

        private static SavedCharacter WithKey()
        {
            SavedCharacter who = With(new Stack(ItemKind.Latchkey, 1));
            Assert.IsTrue(who.Bag.Wear(10, ItemKind.Latchkey));
            return who;
        }

        private Spot HouseBedAt(int x)
        {
            var spot = new Spot(x, Ground);
            objects.Put(new WorldObject(new Thing(ItemKind.HouseBed), spot));
            return spot;
        }

        // It falls when its ground goes. Then the ground is back.
        private void BedGoes(Spot bed)
        {
            foreach (int x in new[] { bed.X, bed.X + 1 })
            {
                var below = new Spot(x, Ground - 1);
                Block was = truth[below];
                truth[below] = default;
                objects.LetGo(below, loose);
                truth[below] = was;
            }
            Assert.IsNull(objects[bed]);
        }

        private void Wall(int x, bool stands) => truth[new Spot(x, Ground)] = stands ? new Block(BlockKind.Stone) : default;

        // They rest there, touch the lamp at 175 afterwards and come back.
        private void SleepsIn(Pc pc, Spot bed)
        {
            WalkTo(pc, bed.X + 1);
            Assert.IsTrue(pc.Guest.Rest(pc.Body));
            Play(0.5);
            Assert.AreEqual(bed, BedOf(pc));
            WalkTo(pc, 175.5f);
            WalkTo(pc, 160.5f);
        }

        // What a fresh press shows, and then they let go.
        private HomeResult Preview(Pc pc)
        {
            Assert.AreEqual(HealUse.Begin, HomeKey(pc));
            Play(0.5);
            HomeResult shown = pc.Guest.HomeAnswer;
            HomeKey(pc, false);
            Play(0.5);
            return shown;
        }

        private float ComesHomeTo(Pc pc)
        {
            HomeKey(pc);
            SendHeld(pc);
            Play(3.5);
            Assert.AreEqual(HomeResult.Arrived, pc.Guest.HomeAnswer);
            float x = pc.Body.X;
            WalkTo(pc, 160.5f);
            return x;
        }

        [Test]
        public void LatchkeyLeadsToTheBedTheyRestedInAndNotToTheNewerLamp([Values] bool local)
        {
            Spot bed = HouseBedAt(165), lamp = LampAt(175).Spot;
            Pc a = local ? JoinedHere(1, 160.5f, WithKey()) : Joined(1, character: WithKey()), b = Joined(2);
            SleepsIn(a, bed);
            Spot[] touched = harbour.Lamps.Of(a.Character.Id).ToArray();
            Assert.AreEqual(lamp, touched[0]);
            var own = MovesOn(a);
            var friend = MovesOn(b);
            Assert.AreEqual((true, false), (a.Guest.HomeKey, b.Guest.HomeKey));

            HomeKey(a);
            Assert.AreEqual(local ? HomeResult.Bed : HomeResult.None, a.Guest.HomeAnswer);
            Play(0.5);
            Assert.AreEqual((HomeResult.Bed, true), (a.Guest.HomeAnswer, a.Guest.HomeRing));
            Assert.AreEqual(HomeSign.Bed, b.Guest.HomeSigns[1]);
            Assert.IsEmpty(a.Guest.HomeSigns);
            SendHeld(a);
            Play(3.5);
            Assert.AreEqual((HomeResult.Arrived, false), (a.Guest.HomeAnswer, a.Guest.HomeRing));
            AssertAt(167.5f, a.Body);
            CollectionAssert.AreEqual(new[] { (1, MovedWhy.Home) }, own);
            CollectionAssert.AreEqual(own, friend);
            Assert.IsEmpty(b.Guest.HomeSigns);
            AssertStands(1, 100, 3);
            CollectionAssert.AreEqual(touched, harbour.Lamps.Of(a.Character.Id), "going there touches nothing");
            Assert.AreEqual(bed, BedOf(a));
        }

        [Test]
        public void LatchkeyWorksOnlyWhileItIsWornHiddenToo()
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc a = JoinedHere(1, 160.5f, With(new Stack(ItemKind.Latchkey, 2)));
            SleepsIn(a, bed);
            Assert.IsFalse(a.Guest.HomeKey);
            Assert.AreEqual(HomeResult.Lamp, Preview(a), "in the bag it does nothing");
            Assert.AreEqual(176.5f, ComesHomeTo(a));

            Assert.AreEqual(Refusal.None, a.Guest.Wear(10, a.Body));
            Assert.AreEqual(HomeResult.Bed, Preview(a));
            Assert.AreEqual(Refusal.None, a.Guest.HideWear(Ring(0), true, a.Body));
            Assert.IsTrue(a.Character.Bag.IsHidden(Ring(0)));
            Assert.AreEqual(HomeResult.Bed, Preview(a));
            Assert.AreEqual(Refusal.None, a.Guest.Wear(10, a.Body, Ring(1)));
            Assert.AreEqual(HomeResult.Bed, Preview(a));
            Assert.AreEqual(167.5f, ComesHomeTo(a), "two are as good as one");
            a.Guest.TakeOff(Ring(0), a.Body);
            Assert.AreEqual(HomeResult.Bed, Preview(a));
            a.Guest.TakeOff(Ring(1), a.Body);
            Assert.AreEqual((2, false), (a.Character.Bag.CountOf(ItemKind.Latchkey), a.Guest.HomeKey));
            Assert.AreEqual(HomeResult.Lamp, Preview(a));
        }

        [Test]
        public void LatchkeyNeedsThatBedAndRoomAtOneOfItsEnds()
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc a = JoinedHere(1, 160.5f, WithKey());
            SleepsIn(a, bed);
            Assert.AreEqual(167.5f, ComesHomeTo(a), "a bed in no room at all");
            Wall(167, true);
            Assert.AreEqual(164.5f, ComesHomeTo(a));
            Wall(164, true);
            Assert.AreEqual(HomeResult.MissedBed, Preview(a));
            Assert.AreEqual(176.5f, ComesHomeTo(a));
            Wall(167, false);
            Wall(164, false);
            Assert.AreEqual(HomeResult.Bed, Preview(a));

            BedGoes(bed);
            Assert.AreEqual(HomeResult.MissedBed, Preview(a));
            Assert.AreEqual(176.5f, ComesHomeTo(a));
            Spot other = HouseBedAt(164);
            Assert.AreEqual(HomeResult.MissedBed, Preview(a), "the right half of another bed");
            BedGoes(other);
            objects.Put(new WorldObject((Thing)ItemKind.Lamp, bed));
            Assert.AreEqual(HomeResult.MissedBed, Preview(a), "a lamp where it stood");
            Assert.AreEqual(bed, BedOf(a));
        }

        [Test]
        public void LatchkeyCountsAgainWhenTheBedIsPutBack()
        {
            Spot older = HouseBedAt(155), bed = HouseBedAt(165);
            LampAt(175);
            Pc a = JoinedHere(1, 160.5f, WithKey());
            SleepsIn(a, older);
            SleepsIn(a, bed);
            BedGoes(bed);
            Assert.AreEqual(HomeResult.MissedBed, Preview(a), "never the bed before");
            Assert.AreEqual(176.5f, ComesHomeTo(a));
            HouseBedAt(165);
            Assert.AreEqual(HomeResult.Bed, Preview(a));
            Assert.AreEqual(167.5f, ComesHomeTo(a));
        }

        [Test]
        public void LatchkeyWithoutABedHereLeadsToTheLampAndNeverToAFriendsBed()
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc a = Joined(1, character: WithKey()), b = Joined(2, character: WithKey());
            SleepsIn(a, bed);
            HomeKey(b);
            Play(0.5);
            Assert.AreEqual(HomeResult.MissedBed, b.Guest.HomeAnswer);
            Assert.AreEqual(HomeSign.Lamp, a.Guest.HomeSigns[2]);
            SendHeld(b);
            Play(3.5);
            AssertAt(176.5f, b.Body);
        }

        [Test]
        public void LatchkeyFindsNoRoomWhereFriendsStand()
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc a = JoinedHere(1, 160.5f, WithKey());
            Joined(2, 167.5f);
            Pc c = Joined(3, 164.5f);
            SleepsIn(a, bed);
            Assert.AreEqual(HomeResult.MissedBed, Preview(a));
            WalkTo(c, 150.5f);
            Assert.AreEqual(HomeResult.Bed, Preview(a));
            Assert.AreEqual(164.5f, ComesHomeTo(a));
        }

        [Test]
        public void LatchkeyRefusesWithNeitherBedNorLamp()
        {
            Pc a = JoinedHere(1, 160.5f, WithKey());
            Assert.AreEqual(HomeResult.Blocked, Preview(a));
        }

        [Test]
        public void LatchkeyStopsWhenAFriendTakesTheBedAtTheLastMoment()
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc a = Joined(1, character: WithKey()), b = Joined(2, 162.5f);
            SleepsIn(a, bed);
            var moves = MovesOn(a);
            HomeKey(a);
            Play(0.5);
            Assert.AreEqual((HomeResult.Bed, HomeSign.Bed), (a.Guest.HomeAnswer, b.Guest.HomeSigns[1]));
            SendHeld(a);
            Play(2.2);
            Assert.AreEqual(Refusal.None, b.Guest.TakeObject(bed, b.Body));
            Play(3);
            Assert.IsNull(objects[bed]);
            Assert.AreEqual((HomeResult.Changed, false), (a.Guest.HomeAnswer, a.Guest.HomeRing));
            Assert.IsEmpty(b.Guest.HomeSigns);
            Assert.IsEmpty(moves);
            AssertAt(160.5f, a.Body);

            HomeKey(a);
            Play(0.5);
            Assert.AreEqual((HomeResult.MissedBed, HomeSign.Lamp), (a.Guest.HomeAnswer, b.Guest.HomeSigns[1]));
            SendHeld(a);
            Play(3.5);
            AssertAt(176.5f, a.Body);
        }

        [Test]
        public void LatchkeyStopsWhenTheBedComesBackMeanwhile()
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc a = JoinedHere(1, 160.5f, WithKey());
            SleepsIn(a, bed);
            BedGoes(bed);
            HomeKey(a);
            SendHeld(a);
            Play(2.9);
            Assert.AreEqual(HomeResult.MissedBed, a.Guest.HomeAnswer);
            HouseBedAt(165);
            Play(1);
            Assert.AreEqual(HomeResult.Changed, a.Guest.HomeAnswer);
            AssertAt(160.5f, a.Body);
        }

        [Test]
        public void LatchkeyTakenOffOrPutOnMeanwhileIsAnotherWayHome([Values] bool local, [Values] bool worn)
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            SavedCharacter who = With(new Stack(ItemKind.Latchkey, 1), new Stack(ItemKind.FeltSoles, 1));
            if (worn)
                Assert.IsTrue(who.Bag.Wear(10, ItemKind.Latchkey, Ring(2)));
            Pc a = local ? JoinedHere(1, 160.5f, who) : Joined(1, character: who);
            SleepsIn(a, bed);
            var moves = MovesOn(a);
            HomeResult before = worn ? HomeResult.Bed : HomeResult.Lamp, after = worn ? HomeResult.Lamp : HomeResult.Bed;

            // Something else ends the hold as whatever they do does. The way home is the same.
            HomeKey(a);
            Play(0.5);
            Assert.AreEqual(before, a.Guest.HomeAnswer);
            Assert.AreEqual(Refusal.None, a.Guest.Wear(11, a.Body));
            Play(0.5);
            Assert.AreEqual((HomeResult.Cancelled, false), (a.Guest.HomeAnswer, a.Guest.HomeRing));
            HomeKey(a, false);

            HomeKey(a);
            Play(0.5);
            Assert.AreEqual(before, a.Guest.HomeAnswer);
            Assert.AreEqual(Refusal.None, worn ? a.Guest.TakeOff(Ring(2), a.Body) : a.Guest.Wear(10, a.Body));
            Play(0.5);
            Assert.AreEqual((HomeResult.Changed, false), (a.Guest.HomeAnswer, a.Guest.HomeRing));
            HomeKey(a, false);
            Play(3.5);
            Assert.IsEmpty(moves);
            Assert.AreEqual(after, Preview(a));
        }

        [Test]
        public void LatchkeyGoneInAnotherWayStopsThemThoughTheBedIsTheirLastLampToo()
        {
            HouseBedAt(165);
            Pc a = JoinedHere(1, 166, WithKey());
            Assert.IsTrue(a.Guest.Rest(a.Body));
            Play(0.2);
            Assert.AreEqual(BedOf(a), harbour.Lamps.Of(a.Character.Id)[0]);
            WalkTo(a, 160.5f);
            HomeKey(a);
            SendHeld(a);
            Play(1);
            Assert.AreEqual(HomeResult.Bed, a.Guest.HomeAnswer);
            Assert.IsTrue(a.Character.Bag.TakeOff(Ring(0), ItemKind.Latchkey));
            Play(0.2);
            Assert.AreEqual(HomeResult.Changed, a.Guest.HomeAnswer);
            Assert.AreEqual(HomeResult.Lamp, Preview(a));
            Assert.AreEqual(167.5f, ComesHomeTo(a));
        }

        [Test]
        public void LatchkeySignChangesWithAFreshPressInTheSameMoment()
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc a = JoinedHere(1, 160.5f, WithKey()), b = Joined(2);
            SleepsIn(a, bed);
            HomeKey(a);
            Play(0.5);
            Assert.AreEqual(HomeSign.Bed, b.Guest.HomeSigns[1]);
            int told = Told(b, 155);
            Play(0.5);
            Assert.AreEqual(told, Told(b, 155), "said once");
            HomeKey(a, false);
            BedGoes(bed);
            HomeKey(a);
            Play(0.5);
            Assert.AreEqual(HomeSign.Lamp, b.Guest.HomeSigns[1]);
            byte[] sign = b.ToGuest.Sent.Last(message => message[0] == 155 && message[1] == 2);
            Assert.AreEqual((7, 1), (sign.Length, (int)sign[6]));
            sign[6] = 3;
            b.Guest.Hear(sign);
            Assert.AreEqual(HomeSign.Lamp, b.Guest.HomeSigns[1], "there is no such sign");
        }

        [Test]
        public void LatchkeyChangesNothingForWhoeverFalls([Values] bool ghost)
        {
            Spot bed = HouseBedAt(165);
            LampAt(175);
            Pc a = JoinedHere(1, 160.5f, WithKey());
            if (ghost)
                Joined(2, 190.5f);
            SleepsIn(a, bed);
            var moves = MovesOn(a);
            HomeKey(a);
            SendHeld(a);
            Play(1);
            Assert.AreEqual(HomeResult.Bed, a.Guest.HomeAnswer);
            host.Hurt(1, 100, HurtFrom.Boss);
            Assert.AreEqual(ghost ? LifeState.Ghost : LifeState.Waits, Life(1).State);
            for (int i = 0; i < 4; i++)
            {
                Play(1.2);
                a.Guest.ToLamp(a.Body);
            }
            Assert.IsFalse(a.Guest.HomeRing);
            CollectionAssert.AreEqual(new[] { (1, MovedWhy.Woke) }, moves);
            AssertAt(176.5f, a.Body);
        }
    }
}
