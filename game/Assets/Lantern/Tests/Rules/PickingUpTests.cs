using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Things that lie loose fly to whoever stands near: what this PC asks the Host for, and what its player hears.
    // The player stands at 160.5 with their feet in row 150.
    public sealed partial class WorldMessagesTests
    {
        private const byte PickUpRequest = 18;

        private static int PickUpsAsked(Pc pc) => pc.ToHost.Sent.Count(message => message[0] == PickUpRequest);

        private int Lie(int x, int y, ItemKind kind, int count) => loose.Add(new Stack(kind, count), new Spot(x, y));

        private Pc Carrying(Action<Bag> packs)
        {
            var bag = Bag.ToStartWith();
            packs(bag);
            return Joined(1, character: new SavedCharacter(Guid.NewGuid(), "Reed", bag));
        }

        // No place is left empty, but for these.
        private static void Fill(Bag bag, params int[] but)
        {
            for (int place = 3; place < Bag.Places; place++)
                if (!but.Contains(place))
                    bag.Put(place, new Stack(ItemKind.Timber, Item.Of(ItemKind.Timber).Largest));
        }

        // It gives what this PC said on the way.
        private List<Refusal> Stand(PickingUp picking, Pc pc, double seconds)
        {
            var said = new List<Refusal>();
            for (double end = now + seconds; now < end - Tick / 2;)
            {
                Refusal refusal = picking.Step(Tick, pc.Body);
                if (refusal != Refusal.None)
                    said.Add(refusal);
                PlayATick();
            }
            return said;
        }

        [Test]
        public void WhatLiesWithinReachFliesIntoTheBag()
        {
            int near = Lie(162, 150, ItemKind.Stone, 3), far = Lie(170, 150, ItemKind.Stone, 4);
            Pc reed = Carrying(bag => { });
            var picking = new PickingUp(reed.Guest, reed.Character);

            CollectionAssert.IsEmpty(Stand(picking, reed, 2));

            Assert.AreEqual(3, reed.Character.Bag.CountOf(ItemKind.Stone));
            Assert.IsTrue(loose[near].IsNothing);
            Assert.AreEqual(4, loose[far].Count);
            Assert.AreEqual(1, PickUpsAsked(reed), "nothing is asked for what is out of reach");
        }

        [Test]
        public void TheHostsOwnPlayerIsAnsweredAtOnceAndPicksUpToo()
        {
            Lie(162, 150, ItemKind.Stone, 3);
            Lie(158, 150, ItemKind.Silt, 1);
            SavedCharacter wick = NewCharacter("Wick");
            var body = new Body(160.5f, Ground + 0.4f, 0.8f, 0.8f);
            WorldGuest own = host.JoinHere(3, wick, body);
            Play(1);

            Assert.AreEqual(Refusal.None, new PickingUp(own, wick).Step(Tick, body));

            Assert.AreEqual(3, wick.Bag.CountOf(ItemKind.Stone));
            Assert.AreEqual(1, wick.Bag.CountOf(ItemKind.Silt));
            Assert.AreEqual(0, own.Loose.Count);
        }

        [Test]
        public void ItReachesAsFarAsTheHostSays()
        {
            // 4.5 and just over 5 from the middle of the player.
            int within = Lie(164, 152, ItemKind.Stone, 1), beyond = Lie(165, 150, ItemKind.Silt, 1);
            Pc reed = Carrying(bag => { });

            Stand(new PickingUp(reed.Guest, reed.Character), reed, 2);

            Assert.IsTrue(loose[within].IsNothing);
            Assert.IsFalse(loose[beyond].IsNothing);
            Assert.AreEqual(1, PickUpsAsked(reed));
        }

        [Test]
        public void NothingIsAskedTwiceWhileTheAnswerIsOnItsWay()
        {
            Lie(162, 150, ItemKind.Stone, 3);
            Pc reed = Carrying(bag => { });
            var picking = new PickingUp(reed.Guest, reed.Character);

            // Much time goes by and no answer comes.
            for (int i = 0; i < 20; i++)
                picking.Step(2, reed.Body);

            Assert.AreEqual(1, PickUpsAsked(reed));
        }

        [Test]
        public void WhatIsOnItsWayIsNotCalledTooMuch()
        {
            int largest = Item.Of(ItemKind.Stone).Largest;
            Pc reed = Carrying(bag =>
            {
                Fill(bag, 10);
                bag.Put(10, new Stack(ItemKind.Stone, largest - 5));
            });
            Lie(162, 150, ItemKind.Stone, 5);

            // It takes the last room, and that is no full bag while it flies.
            Play(1);
            var picking = new PickingUp(reed.Guest, reed.Character);
            Assert.AreEqual(Refusal.None, picking.Step(Tick, reed.Body));
            Assert.AreEqual(Refusal.None, picking.Step(2, reed.Body), "the answer is still on the way");
            CollectionAssert.IsEmpty(Stand(picking, reed, 2));

            Assert.AreEqual(largest, reed.Character.Bag.CountOf(ItemKind.Stone));
        }

        [Test]
        public void WhatDoesNotFitIsNotAskedAndTheFullBagIsSaidOnce()
        {
            Pc reed = Carrying(bag =>
            {
                Fill(bag, 10);
                bag.Put(10, new Stack(ItemKind.Silt, 1));
            });
            var picking = new PickingUp(reed.Guest, reed.Character);
            int stone = Lie(162, 150, ItemKind.Stone, 3);

            CollectionAssert.AreEqual(new[] { Refusal.NoRoom }, Stand(picking, reed, 3));
            Assert.AreEqual(0, PickUpsAsked(reed));
            Assert.AreEqual(3, loose[stone].Count);

            // A place is free as soon as the last Silt is put down.
            Assert.AreEqual(Refusal.None, reed.Guest.Place(10, new Spot(158, 150), BlockShape.Full, reed.Body, Nobody));
            Play(1);
            CollectionAssert.IsEmpty(Stand(picking, reed, 1));
            Assert.IsTrue(loose[stone].IsNothing);
            Assert.AreEqual(3, reed.Character.Bag.CountOf(ItemKind.Stone));

            // Full again, and that is news again.
            Lie(162, 150, ItemKind.Silt, 1);
            CollectionAssert.AreEqual(new[] { Refusal.NoRoom }, Stand(picking, reed, 3));
        }

        [Test]
        public void AsMuchAsFitsIsTakenAndTheRestStays()
        {
            int largest = Item.Of(ItemKind.Stone).Largest;
            Pc reed = Carrying(bag =>
            {
                Fill(bag, 10);
                bag.Put(10, new Stack(ItemKind.Stone, largest - 2));
            });
            int stone = Lie(162, 150, ItemKind.Stone, 5);

            CollectionAssert.AreEqual(new[] { Refusal.NoRoom }, Stand(new PickingUp(reed.Guest, reed.Character), reed, 3));

            Assert.AreEqual(largest, reed.Character.Bag.CountOf(ItemKind.Stone));
            Assert.AreEqual(3, loose[stone].Count);
            Assert.AreEqual(1, PickUpsAsked(reed));
        }

        [Test]
        public void TheRestOfAStackIsAskedForAsSoonAsAPlaceIsFree()
        {
            int largest = Item.Of(ItemKind.Stone).Largest;
            Pc reed = Carrying(bag =>
            {
                Fill(bag, 10, 11);
                bag.Put(10, new Stack(ItemKind.Stone, largest - 2));
                bag.Put(11, new Stack(ItemKind.Silt, 1));
            });
            var picking = new PickingUp(reed.Guest, reed.Character);
            int stone = Lie(162, 150, ItemKind.Stone, 5);
            Play(1);
            Stand(picking, reed, 0.3);
            Assert.AreEqual(3, loose[stone].Count);
            Assert.AreEqual(1, PickUpsAsked(reed));

            Assert.AreEqual(Refusal.None, reed.Guest.Place(11, new Spot(158, 150), BlockShape.Full, reed.Body, Nobody));
            Play(0.3);
            Assert.IsTrue(reed.Character.Bag[11].IsNothing);
            Assert.AreEqual(Refusal.None, picking.Step(Tick, reed.Body));
            Assert.AreEqual(2, PickUpsAsked(reed), "no wait for a stack that was not thrown");
            Play(1);
            Assert.IsTrue(loose[stone].IsNothing);
            Assert.AreEqual(largest + 3, reed.Character.Bag.CountOf(ItemKind.Stone));
        }

        [Test]
        public void TwoThingsForOnePlaceAreNotBothAsked()
        {
            Pc reed = Carrying(bag => Fill(bag, 10));
            var picking = new PickingUp(reed.Guest, reed.Character);
            Lie(162, 150, ItemKind.Stone, 1);
            Lie(158, 150, ItemKind.Silt, 1);
            Play(1);

            CollectionAssert.AreEqual(new[] { Refusal.NoRoom }, Stand(picking, reed, 3));

            Assert.AreEqual(1, PickUpsAsked(reed));
            Assert.AreEqual(1, loose.Ids.Count());
        }

        [Test]
        public void AFallenPlayerPicksUpNothing()
        {
            Pc reed = Carrying(bag => { });
            Joined(2, 150.5f);
            Assert.IsTrue(host.Hurt(1, 10000, HurtFrom.NoArmourHelps));
            Play(1);
            Assert.AreNotEqual(LifeState.Stands, reed.Guest.Lives[1].State);
            int stone = Lie(162, 150, ItemKind.Stone, 3);
            Play(1);

            CollectionAssert.IsEmpty(Stand(new PickingUp(reed.Guest, reed.Character), reed, 2));

            Assert.AreEqual(0, PickUpsAsked(reed));
            Assert.AreEqual(3, loose[stone].Count);
        }

        [Test]
        public void OfTwoAtOneThingTheOneWhoGetsNothingHearsNothing()
        {
            Lie(161, 150, ItemKind.Stone, 1);
            Pc reed = Carrying(bag => { }), wren = Joined(2, 161.5f);
            var heard = new List<Refusal>();
            reed.Guest.HostRefused += heard.Add;
            wren.Guest.HostRefused += heard.Add;
            PickingUp first = new PickingUp(reed.Guest, reed.Character), second = new PickingUp(wren.Guest, wren.Character);

            for (int i = 0; i < 100; i++)
            {
                Assert.AreEqual(Refusal.None, first.Step(Tick, reed.Body));
                Assert.AreEqual(Refusal.None, second.Step(Tick, wren.Body));
                PlayATick();
            }

            Assert.AreEqual(1, reed.Character.Bag.CountOf(ItemKind.Stone) + wren.Character.Bag.CountOf(ItemKind.Stone));
            Assert.AreEqual((1, 1), (PickUpsAsked(reed), PickUpsAsked(wren)), "both asked");
            CollectionAssert.IsEmpty(heard);
        }

        [Test]
        public void WhatTheHostRefusesIsAskedAgainOnlyAfterAWhileAndNobodyHearsIt()
        {
            Pc reed = Carrying(bag => bag.Put(10, new Stack(ItemKind.Stone, 2)));
            var picking = new PickingUp(reed.Guest, reed.Character);
            var heard = new List<Refusal>();
            reed.Guest.HostRefused += heard.Add;
            // What somebody threw, they cannot pick up for a second.
            Assert.AreEqual(Refusal.None, reed.Guest.Throw(10, 2, 162.5f, 150.5f, reed.Body));
            Play(0.2);

            CollectionAssert.IsEmpty(Stand(picking, reed, 0.7));
            Assert.AreEqual(1, PickUpsAsked(reed), "not at every step");
            Assert.AreEqual(0, reed.Character.Bag.CountOf(ItemKind.Stone));

            CollectionAssert.IsEmpty(Stand(picking, reed, 1));
            Assert.AreEqual(2, reed.Character.Bag.CountOf(ItemKind.Stone));
            Assert.AreEqual(2, PickUpsAsked(reed));
            CollectionAssert.IsEmpty(heard);
        }
    }
}
