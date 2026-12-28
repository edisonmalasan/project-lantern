using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Putting on and taking off by asking the Host, and what everybody sees of it (#76). What may be worn where is
    // WornGearTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private static readonly WearPlace OnHead = new WearPlace(WearKind.Cage), OnBody = new WearPlace(WearKind.Coat), OnFeet = new WearPlace(WearKind.Boots);
        private static readonly Thing Coat = ItemKind.LamplighterCoat, BlueCoat = new Thing(ItemKind.LamplighterCoat, 3, colour: 2);

        private void AssertTheSameWorn(Pc pc)
        {
            foreach (Pc one in pcs)
            {
                Bag bag = host.IsIn(one.Player) ? HostsBag(one) : new Bag();
                CollectionAssert.AreEquivalent(bag.Gear.Where(piece => !bag.IsHidden(piece.Key)), pc.Guest.WornBy(one.Player),
                    $"player {pc.Player} of player {one.Player}");
            }
        }

        private static SavedCharacter WithCoats() => With(new Stack(Coat, 1), new Stack(BlueCoat, 1), new Stack(ItemKind.LamplighterBoots, 1));

        [Test]
        public void EverybodySeesWhatEverybodyWearsAlsoWhoeverComesInLater([Values] bool isTheHosts)
        {
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, WithCoats()) : Joined(1, character: WithCoats());
            Assert.AreEqual((Thing)ItemKind.ScrapPick, reed.Guest.WornBy(1)[WearPlace.Of(Tool.Pick)], "their own as well");
            Assert.AreEqual(Refusal.None, reed.Guest.Wear(11, reed.Body));
            Play(0.5);
            Pc friend = Joined(2, 163.5f, Dressed());
            Assert.AreEqual(BlueCoat, friend.Guest.WornBy(1)[OnBody], "with its stage and its colour");
            AssertTheSameWorn(friend);
            AssertTheSameWorn(reed);
            Assert.AreEqual(6, reed.Guest.WornBy(2).Count);

            Assert.AreEqual(Refusal.None, reed.Guest.Wear(10, reed.Body, OnBody));
            Play(0.5);
            Assert.AreEqual(Coat, friend.Guest.WornBy(1)[OnBody]);
            Assert.AreEqual(BlueCoat, HostsBag(reed)[10].Thing, "the two changed places");
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(OnBody, reed.Body));
            Play(0.5);
            Assert.IsFalse(friend.Guest.WornBy(1).ContainsKey(OnBody));
            Assert.AreEqual(2, HostsBag(reed).CountOf(ItemKind.LamplighterCoat), "both are in the bag");
            AssertTheSameWorn(friend);
            AssertTheSameWorn(reed);
            if (!isTheHosts)
                AssertTheSame(reed);
        }

        [Test]
        public void FriendsAreToldOnceAndOnlyWhatChanged()
        {
            Pc reed = Joined(1, character: WithCoats()), friend = Joined(2, 163.5f);
            int before = friend.ToGuest.Sent.Count;
            reed.Guest.Wear(10, reed.Body);
            reed.Guest.MoveInBag(11, 30, false, reed.Body);
            Play(1);
            byte[] said = friend.ToGuest.Sent.Skip(before).Single(message => message[0] == 114);
            Assert.AreEqual(1, BitConverter.ToInt32(said, 1));
            Assert.AreEqual((byte)WearKind.Coat, said[5]);
        }

        [Test]
        public void WhatTheHostItselfPutsOnThemIsSeenToo()
        {
            Pc reed = Joined(1), friend = Joined(2, 163.5f);
            HostsBag(reed).Put(20, new Stack(ItemKind.BellPick, 1));
            Assert.IsTrue(HostsBag(reed).Wear(20, ItemKind.BellPick));
            Play(0.5);
            Assert.AreEqual((Thing)ItemKind.BellPick, friend.Guest.WornBy(1)[WearPlace.Of(Tool.Pick)]);
        }

        [Test]
        public void WhoeverLeavesIsForgottenAndSeenAgainWhenTheyComeBack()
        {
            Pc reed = Joined(1, character: Dressed()), friend = Joined(2, 163.5f);
            Leave(reed);
            Play(0.5);
            Assert.IsEmpty(friend.Guest.WornBy(1));
            Joined(1, character: Dressed(3));
            AssertTheSameWorn(friend);
            Assert.AreEqual(3, friend.Guest.WornBy(1)[OnFeet].Stage);
            Assert.IsEmpty(friend.Guest.WornBy(9), "nobody");
        }

        [Test]
        public void WhatCannotBeWornThereIsNotAskedFor()
        {
            Pc reed = Joined(1, character: WithCoats()), stranger = Connect(2);
            HostsBag(reed).Put(20, new Stack(ItemKind.Brick, 1));
            Play(0.5);
            int sent = reed.ToHost.Sent.Count;
            Assert.AreEqual(Refusal.Changed, reed.Guest.Wear(20, reed.Body), "a brick");
            Assert.AreEqual(Refusal.Changed, reed.Guest.Wear(10, reed.Body, OnFeet));
            Assert.AreEqual(Refusal.Changed, reed.Guest.Wear(10, reed.Body, new WearPlace(WearKind.Coat, 1)));
            Assert.AreEqual(Refusal.Changed, reed.Guest.TakeOff(OnBody, reed.Body), "they wear none");
            Assert.AreEqual(Refusal.Changed, stranger.Guest.TakeOff(WearPlace.Of(Tool.Pick), stranger.Body), "not in yet");
            Assert.AreEqual(sent, reed.ToHost.Sent.Count);
            Assert.IsEmpty(stranger.ToHost.Sent);
        }

        [Test]
        public void WithAFullBagNothingIsTakenOffAndTheyHearWhy()
        {
            SavedCharacter who = Dressed();
            for (int place = 1; place < Bag.Places; place++)
                if (who.Bag[place].IsNothing)
                    who.Bag.Put(place, new Stack(ItemKind.Brick, 1));
            Pc reed = Joined(1, character: who);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeOff(OnHead, reed.Body));
            Assert.IsTrue(reed.Guest.IsMoving(OnHead));
            Assert.IsFalse(reed.Guest.IsMoving(OnBody));
            Play(0.5);
            byte[] answer = reed.ToGuest.Sent.Last(message => message[0] == 71);
            Assert.AreEqual((byte)Refusal.NoRoom, answer[5]);
            Assert.IsFalse(reed.Guest.IsMoving(OnHead));
            Assert.IsNotNull(HostsBag(reed).Worn(OnHead));
            AssertTheSame(reed);
            AssertTheSameWorn(reed);
        }

        [Test]
        public void OneOfAStackIsNotPutOnIfThereIsNoRoomForTheOldOneAndTheyHearWhy()
        {
            SavedCharacter who = Dressed(3);
            for (int place = 1; place < Bag.Places; place++)
                if (who.Bag[place].IsNothing)
                    who.Bag.Put(place, new Stack(ItemKind.Brick, 1));
            who.Bag.Put(20, new Stack(ItemKind.LamplighterBoots, 2));
            Pc reed = Joined(1, character: who);
            Assert.AreEqual(Refusal.NoRoom, Answer(() => reed.Guest.Wear(20, reed.Body)));
            Assert.AreEqual(2, HostsBag(reed)[20].Count);
            AssertTheSame(reed);
            AssertTheSameWorn(reed);

            // The full bag is not the reason if it is not there, or worn already.
            reed.Character.Bag.Put(21, new Stack(ItemKind.LamplighterBoots, 2));
            Assert.AreEqual(Refusal.Changed, Answer(() => reed.Guest.Wear(21, reed.Body)));
            HostsBag(reed).Put(20, new Stack(HostsBag(reed).Worn(OnFeet), 2));
            Play(0.5);
            reed.Character.Bag.Put(20, new Stack(HostsBag(reed).Worn(OnFeet), 2));
            Assert.AreEqual(Refusal.Changed, Answer(() => reed.Guest.Wear(20, reed.Body)));

            Refusal Answer(Func<Refusal> asks)
            {
                Assert.AreEqual(Refusal.None, asks());
                Play(0.5);
                return (Refusal)reed.ToGuest.Sent.Last(message => message[0] == 71)[5];
            }
        }

        // ---- Whoever is lost while something is sent

        /// <summary>A Guest without a line: all is there at once, and hears is asked after each message.</summary>
        private WorldGuest AtOnce(int player, Action<byte[]> hears)
        {
            WorldGuest guest = null;
            guest = new WorldGuest(Dressed(), bytes => host.Hear(player, bytes));
            host.Connect(player, bytes =>
            {
                guest.Hear(bytes);
                hears(bytes);
            });
            return guest;
        }

        [Test]
        public void WhoeverIsLostWhileTheirPiecesAreToldIsNotSeenAnyMore([Values] bool isToldFirst, [Values(1, 3)] int piece)
        {
            int told = 0;
            WorldGuest reed = null;
            void Connects() => reed = AtOnce(1, message =>
            {
                if (message[0] == 114 && BitConverter.ToInt32(message, 1) == 1 && ++told == piece)
                    host.Disconnect(1);
            });
            // Whoever connected first is told first.
            if (isToldFirst)
                Connects();
            Pc friend = Joined(2, 163.5f);
            if (!isToldFirst)
                Connects();
            reed.Join();
            Play(0.5);
            Assert.GreaterOrEqual(told, piece, "otherwise they were never lost");
            Assert.IsFalse(host.IsIn(1));
            Assert.IsEmpty(friend.Guest.WornBy(1));
        }

        [Test]
        public void SomebodyMayBeLostWhileANewcomerHearsWhatIsWorn([Values(1, 2)] int lost)
        {
            Pc friend = Joined(2, 163.5f, Dressed());
            Joined(3, 165.5f, Dressed());
            int told = 0;
            WorldGuest reed = AtOnce(1, message =>
            {
                if (message[0] != 114 || BitConverter.ToInt32(message, 1) == 1)
                    return;
                if (++told == 1)
                    host.Disconnect(lost);
            });
            reed.Join();
            Assert.Greater(told, 0, "otherwise nobody was lost");
            Play(0.5);
            Assert.IsFalse(host.IsIn(lost));
            Assert.IsEmpty((lost == 1 ? friend.Guest : reed).WornBy(lost));
            Assert.IsNotEmpty((lost == 1 ? friend.Guest : reed).WornBy(3), "nobody else is forgotten");
        }

        [Test]
        public void APieceOnItsWayShowsInBothPlaces()
        {
            Pc reed = Joined(1, character: WithCoats());
            reed.Guest.Wear(10, reed.Body);
            Assert.IsTrue(reed.Guest.IsMoving(10) && reed.Guest.IsMoving(OnBody));
            Assert.IsFalse(reed.Guest.IsMoving(11) || reed.Guest.IsMoving(OnFeet));
            Play(0.5);
            Assert.IsFalse(reed.Guest.IsMoving(10) || reed.Guest.IsMoving(OnBody));
        }

        [Test]
        public void AGhostMayChangeWhatItWears()
        {
            Pc reed = Joined(1, character: WithCoats()), friend = Joined(2, 163.5f);
            host.Hurt(1, 500, HurtFrom.NoArmourHelps);
            Play(0.5);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            reed.Guest.Wear(10, reed.Body);
            reed.Guest.TakeOff(WearPlace.Of(Tool.Axe), reed.Body);
            Play(0.5);
            Assert.AreEqual(Coat, HostsBag(reed).Worn(OnBody));
            Assert.IsNull(HostsBag(reed).Worn(Tool.Axe));
            AssertTheSameWorn(friend);
        }

        // ---- Whoever cheats

        [Test]
        public void APieceThatOnlyTheirPcBelievesInIsNeitherWornNorTakenOff()
        {
            Pc cheat = Joined(1), friend = Joined(2, 163.5f);
            Bag believed = cheat.Character.Bag;
            believed.Put(20, new Stack(ItemKind.LamplighterCage, 1));
            Assert.AreEqual(Refusal.None, cheat.Guest.Wear(20, cheat.Body));
            Play(0.5);
            AssertTheSame(cheat);
            believed.Put(20, new Stack(ItemKind.LamplighterCage, 1));
            Assert.IsTrue(believed.Wear(20, ItemKind.LamplighterCage));
            Assert.AreEqual(Refusal.None, cheat.Guest.TakeOff(OnHead, cheat.Body));
            Play(0.5);
            Assert.AreEqual(0, HostsBag(cheat).CountOf(ItemKind.LamplighterCage));
            Assert.IsNull(HostsBag(cheat).Worn(OnHead));
            AssertTheSame(cheat);
            AssertTheSameWorn(friend);
        }

        [Test]
        public void AForgedPlaceIsRefusedAndTheSameRequestCountsOnce()
        {
            Pc reed = Joined(1, character: WithCoats()), friend = Joined(2, 163.5f);
            int number = 1000;
            foreach (bool isOff in new[] { false, true })
            {
                Assert.AreEqual(Refusal.None, isOff ? reed.Guest.TakeOff(OnBody, reed.Body) : reed.Guest.Wear(10, reed.Body));
                byte[] honest = reed.ToHost.Sent.Last();
                // Lost on its way: the Host hears only what follows.
                reed.ToHost.Cut();
                byte[] before = HostsBag(reed).Pack();
                // Where the place is named: last of all, or first.
                int at = isOff ? 15 : honest.Length - 2;
                Assert.AreEqual((byte)WearKind.Coat, honest[at]);
                foreach ((byte kind, byte which) in new (byte, byte)[] { (0, 0), (1, 0), (3, 0), (4, 0), (7, 0), (200, 0), (2, 1), (2, 255) })
                {
                    byte[] forged = Numbered(honest);
                    (forged[at], forged[at + 1]) = (kind, which);
                    host.Hear(1, forged);
                    CollectionAssert.AreEqual(before, HostsBag(reed).Pack(), $"{kind} {which}, off {isOff}");
                }
                byte[] again = Numbered(honest);
                host.Hear(1, again);
                Assert.AreEqual(isOff ? null : Coat, HostsBag(reed).Worn(OnBody));
                byte[] after = HostsBag(reed).Pack();
                host.Hear(1, again);
                host.Hear(1, Numbered(honest));
                CollectionAssert.AreEqual(after, HostsBag(reed).Pack(), "it is not there a second time");
                Play(1);
                AssertTheSame(reed);
                AssertTheSameWorn(friend);
            }

            byte[] Numbered(byte[] request)
            {
                var copy = (byte[])request.Clone();
                Array.Copy(BitConverter.GetBytes(++number), 0, copy, 3, 4);
                return copy;
            }
        }

        [Test]
        public void ADamagedMessageAboutWhatIsWornChangesNothing()
        {
            Pc reed = Joined(1, character: WithCoats()), friend = Joined(2, 163.5f);
            reed.Guest.Wear(10, reed.Body);
            Play(0.5);
            byte[] on = friend.ToGuest.Sent.Last(message => message[0] == 114);
            reed.Guest.TakeOff(OnBody, reed.Body);
            Play(0.5);
            byte[] off = friend.ToGuest.Sent.Last(message => message[0] == 114);
            reed.Guest.Wear(12, reed.Body);
            Play(0.5);
            Assert.AreEqual((1, 0), ((int)on[7], (int)off[7]));
            foreach (byte[] message in new[] { on, off })
                for (int length = 1; length <= message.Length + 1; length++)
                    if (length != message.Length)
                        friend.Guest.Hear(message.Concat(new byte[1]).Take(length).ToArray());
            // No place, one that is not there, one for something else, a second one, and no yes or no.
            foreach ((int at, byte wrong) in new (int, byte)[] { (5, 0), (5, 200), (5, (byte)WearKind.Boots), (6, 1), (7, 2) })
            {
                var message = (byte[])on.Clone();
                message[at] = wrong;
                friend.Guest.Hear(message);
            }
            foreach ((int at, byte wrong) in new (int, byte)[] { (5, 0), (5, 200), (6, 1) })
            {
                var message = (byte[])off.Clone();
                message[at] = wrong;
                friend.Guest.Hear(message);
            }
            AssertTheSameWorn(friend);
        }

        // ---- All together

        [Test]
        public void FriendsSeeTheSameAsTheHostWhateverIsPutOnAndTakenOff([Range(1, 4)] int seed)
        {
            var random = new Random(seed);
            SavedCharacter Character() => With(new Stack(Coat, 1), new Stack(BlueCoat, 1), new Stack(ItemKind.LamplighterBoots, 2),
                new Stack(ItemKind.LamplighterCage, 1), new Stack(new Thing(ItemKind.LamplighterCage, 2), 1), new Stack(ItemKind.BellPick, 1), new Stack(ItemKind.Brick, 9));
            var here = new List<Pc>();
            for (int player = 1; player <= 3; player++)
                here.Add(Joined(player, 157.5f + player * 2, Character(), seed));
            Pc wick = JoinedHere(4, 165.5f, Character());
            int on = 0, off = 0, moved = 0, left = 0;
            for (double end = now + 40; now < end;)
            {
                PlayATick();
                foreach (Pc pc in here.Append(wick))
                {
                    Bag bag = pc.Character.Bag;
                    switch (random.Next(30))
                    {
                        case 0:
                        case 1:
                            int[] fits = Enumerable.Range(1, Bag.Places - 1).Where(place => !bag[place].IsNothing && Item.Of(bag[place].Kind).Worn != WearKind.None).ToArray();
                            if (fits.Length > 0 && pc.Guest.Wear(fits[random.Next(fits.Length)], pc.Body) == Refusal.None)
                                on++;
                            break;
                        case 2:
                            if (pc.Guest.TakeOff(new WearPlace((WearKind)random.Next(0, 8)), pc.Body) == Refusal.None)
                                off++;
                            break;
                        case 3:
                            if (pc.Guest.MoveInBag(random.Next(1, 20), random.Next(1, 20), false, pc.Body) == Refusal.None)
                                moved++;
                            break;
                        case 4 when random.Next(4) == 0:
                            pc.Guest.Throw(random.Next(1, 20), 1, 0, 0, pc.Body);
                            break;
                        case 5 when pc.Guest.IsIn && pc.Guest.Loose.Count > 0:
                            pc.Guest.PickUp(pc.Guest.Loose.Keys.ElementAt(random.Next(pc.Guest.Loose.Count)), pc.Body);
                            break;
                    }
                }
                if (random.Next(100) == 0)
                {
                    int who = random.Next(here.Count);
                    Pc gone = here[who];
                    Leave(gone);
                    here[who] = Connect(gone.Player, gone.Body.X, Character(), seed + ++left);
                    here[who].Guest.Join();
                }
            }
            Play(5);
            Assert.IsTrue(on > 40 && off > 20 && moved > 20 && left > 1, $"otherwise it was too tame: {on}, {off}, {moved}, {left}");
            foreach (Pc pc in here.Append(wick))
            {
                AssertTheSameWorn(pc);
                CollectionAssert.AreEqual(HostsBag(pc).Pack(), pc.Character.Bag.Pack());
            }
        }
    }
}
