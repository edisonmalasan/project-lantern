using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // What lies loose, what is told of the character, the Host's own player, and how fast anybody may ask.
    public sealed partial class WorldMessagesTests
    {
        private static readonly Spot Under = new Spot(161, Ground - 1);

        // ---- What lies loose

        [Test]
        public void ADugBlockLiesThereForEverybodyUntilSomebodyPicksItUp()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            reed.Guest.Dig(Under, reed.Body);
            Play(1);
            foreach (Pc pc in new[] { reed, wick })
            {
                LooseThing lies = pc.Guest.Loose.Values.Single();
                Assert.AreEqual((new Stack(ItemKind.Stone, 1), Under), (lies.Stack, lies.Spot));
            }

            int id = wick.Guest.Loose.Keys.Single();
            Assert.AreEqual(Refusal.None, wick.Guest.PickUp(id, wick.Body));
            Assert.AreEqual(Refusal.NotYet, wick.Guest.PickUp(id, wick.Body), "asked already");
            Assert.AreEqual(1, wick.Guest.Loose.Count, "not before the answer");
            Play(1);
            Assert.AreEqual(1, HostsBag(wick).CountOf(ItemKind.Stone));
            Assert.IsEmpty(loose.Ids);
            Assert.AreEqual(Refusal.NothingThere, wick.Guest.PickUp(id, wick.Body));
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void TwoWhoPickUpTheSameThingDoNotBothGetIt()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            int id = loose.Add(new Stack(ItemKind.Felt, 1), new Spot(162, Ground));
            Play(1);
            Assert.AreEqual(Refusal.None, reed.Guest.PickUp(id, reed.Body));
            Assert.AreEqual(Refusal.None, wick.Guest.PickUp(id, wick.Body));
            Play(1);
            Assert.AreEqual(1, HostsBag(reed).CountOf(ItemKind.Felt) + HostsBag(wick).CountOf(ItemKind.Felt));
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void WhoThrewSomethingWaitsAndAFriendDoesNot()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 5))), wick = Joined(2, 163.5f);
            var thrown = new List<(int, float, float)>();
            host.Thrown += (player, id, x, y) => thrown.Add((player, x, y));
            Assert.AreEqual(Refusal.None, reed.Guest.Throw(10, 2, 165, 160, reed.Body));
            Assert.AreEqual(5, reed.Character.Bag[10].Count);
            Play(0.3);
            Assert.AreEqual((1, 165f, 160f), thrown.Single());
            Assert.AreEqual(3, HostsBag(reed)[10].Count);
            int id = reed.Guest.Loose.Keys.Single();
            Assert.AreEqual(new Spot(160, Ground), reed.Guest.Loose[id].Spot);
            Assert.AreEqual(Refusal.None, reed.Guest.PickUp(id, reed.Body));
            Play(0.3);
            Assert.AreEqual(3, HostsBag(reed)[10].Count, "not yet");
            Play(1);
            Assert.AreEqual(Refusal.None, reed.Guest.PickUp(id, reed.Body), "and one may ask again");
            Play(0.3);
            Assert.AreEqual(5, HostsBag(reed)[10].Count);

            reed.Guest.Throw(10, 9999, 0, 0, reed.Body);
            Play(0.3);
            Assert.AreEqual(Refusal.None, wick.Guest.PickUp(wick.Guest.Loose.Keys.Single(), wick.Body));
            Play(0.3);
            Assert.AreEqual(5, HostsBag(wick).CountOf(ItemKind.Brick), "all there were");
            AssertTheSame(reed);
            AssertTheSame(wick);
        }

        [Test]
        public void WhatCannotBeThrownIsNotAskedFor()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 5)));
            HostsBag(reed).Mark(10, ItemKind.Brick, true);
            Play(1);
            int sent = reed.ToHost.Sent.Count;
            Assert.AreEqual(Refusal.Changed, reed.Guest.Throw(10, 1, 0, 0, reed.Body), "a favourite");
            Assert.AreEqual(Refusal.Changed, reed.Guest.Throw(20, 1, 0, 0, reed.Body), "nothing");
            Assert.AreEqual(Refusal.Changed, reed.Guest.Throw(1, 0, 0, 0, reed.Body), "none of it");
            Assert.AreEqual(sent, reed.ToHost.Sent.Count);

            int events = 0;
            host.Thrown += (player, id, x, y) => events++;
            reed.Guest.Throw(1, 1, float.NaN, 0, reed.Body);
            reed.Guest.Throw(1, 1, 0, float.PositiveInfinity, reed.Body);
            reed.Guest.Throw(1, 1, 0, 0, new Body(170, Ground, 0.8f, 0.8f));
            Play(1);
            Assert.AreEqual(0, events);
            Assert.IsEmpty(loose.Ids);
        }

        [Test]
        public void WhatIsThrownAtTheEdgeStaysInTheWorld()
        {
            Pc reed = Joined(1);
            var edge = new Body(-0.5f, 330, 0.8f, 0.8f);
            host.See(1, edge);
            reed.Guest.Throw(1, 1, 5, 5, edge);
            Play(0.1);
            Play(0.1);
            Assert.AreEqual(new Spot(0, 319), loose.At(loose.Ids.Single()));
        }

        [Test]
        public void ThingsComeWithTheirChunkAndNeverBeforeIt()
        {
            int here = loose.Add(new Stack(ItemKind.Felt, 3), new Spot(162, Ground)), far = loose.Add(new Stack(ItemKind.Felt, 4), new Spot(5, 5));
            Pc reed = Connect(1);
            reed.Guest.Join();
            Play(5);
            List<byte[]> sent = reed.ToGuest.Sent;
            int chunk = sent.FindIndex(message => message[0] == 66 && message[1] == 5 && message[3] == 4), thing = sent.FindIndex(message => message[0] == 72);
            Assert.GreaterOrEqual(chunk, 0);
            Assert.AreEqual(chunk + 1, thing);
            CollectionAssert.AreEqual(new[] { here }, reed.Guest.Loose.Keys);

            loose.PickUp(far, new Bag(), 9, now);
            Play(1);
            Assert.AreEqual(1, sent.Count(message => message[0] == 72), "what they never heard of does not go for them");
            AssertTheSame(reed);
        }

        [Test]
        public void NothingLiesInAChunkThatArrivedDamagedBeforeItIsThere()
        {
            loose.Add(new Stack(ItemKind.Felt, 3), new Spot(162, Ground));
            Pc reed = Connect(1);
            bool spoiled = false;
            reed.ToGuest = new PretendLine(7, bytes =>
            {
                if (bytes[0] == 66 && bytes[1] == 5 && bytes[3] == 4 && !spoiled)
                {
                    spoiled = true;
                    bytes = (byte[])bytes.Clone();
                    bytes[bytes.Length / 2] ^= 1;
                }
                reed.Guest.Hear(bytes);
            });
            reed.Guest.Join();
            for (int tick = 0; tick < 250; tick++)
            {
                PlayATick();
                Assert.IsTrue(reed.Guest.Loose.Values.All(it => reed.Guest.Ground.Has(Chunk.Of(it.Spot))), "seen where no ground is yet");
            }

            Assert.IsTrue(spoiled);
            Assert.AreEqual(1, reed.Guest.Loose.Count);
            AssertTheSame(reed);
        }

        [Test]
        public void WhatComesToRestInAChunkTheyDoNotHaveIsGoneAndComesWithThatChunk()
        {
            Pc reed = Joined(1);
            int id = loose.Add(new Stack(ItemKind.Felt, 3), new Spot(162, Ground));
            Play(1);
            loose.MoveTo(id, new Spot(164, Ground));
            Play(1);
            Assert.AreEqual(new Spot(164, Ground), reed.Guest.Loose[id].Spot);
            loose.MoveTo(id, new Spot(10, 10));
            Play(1);
            Assert.IsEmpty(reed.Guest.Loose);
            Assert.AreEqual(1 + 4 + 2, reed.ToGuest.Sent.Last(message => message[0] == 72).Length, "that it is gone, and not where to");
            AssertTheSame(reed);

            reed.Body = new Body(10, 10, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Play(5);
            Assert.AreEqual(new Spot(10, 10), reed.Guest.Loose[id].Spot);
            AssertTheSame(reed);
        }

        [Test]
        public void AFullBagAsksForNothingAndWhatIsFarStaysWhereItIs()
        {
            var full = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                full.Put(place, new Stack(ItemKind.StrayHand, 99));
            Pc reed = Joined(1, character: new SavedCharacter(Guid.NewGuid(), "Reed", full)), wick = Joined(2, 170.5f);
            int id = loose.Add(new Stack(ItemKind.Felt, 3), new Spot(162, Ground));
            Play(1);
            int sent = reed.ToHost.Sent.Count;
            Assert.AreEqual(Refusal.NoRoom, reed.Guest.PickUp(id, reed.Body));
            Assert.AreEqual(sent, reed.ToHost.Sent.Count);

            Assert.AreEqual(Refusal.None, wick.Guest.PickUp(id, wick.Body));
            Play(1);
            Assert.AreEqual(Refusal.None, wick.Guest.PickUp(id, new Body(163.5f, Ground, 0.8f, 0.8f)), "they say that they are near");
            Play(1);
            Assert.AreEqual(3, loose[id].Count);
            AssertTheSame(wick);
        }

        // ---- The character

        [Test]
        public void AGuestMaySaveTheirCharacterOnlyWhenTheVisitIsOnTheHostsDisk()
        {
            var cameIn = new List<int>();
            host.CameIn += cameIn.Add;
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            CollectionAssert.AreEqual(new[] { 1, 2 }, cameIn);
            Assert.Throws<InvalidOperationException>(() => reed.Character.Pack());

            new Saves(new PretendDisk()).Save(harbour, new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc));
            Play(1);
            Assert.DoesNotThrow(() => reed.Character.Pack());
            Assert.DoesNotThrow(() => wick.Character.Pack());
            Assert.AreNotEqual(Guid.Empty, reed.Character.Visit);
            Assert.AreEqual(host.WhoIs(1).Visit, reed.Character.Visit);
            Assert.AreEqual(1, reed.ToGuest.Sent.Count(message => message[0] == 73), "once is enough");
        }

        [Test]
        public void WhatIsNotInTheBagIsToldToItsOwnerInOnePiece()
        {
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            int others = wick.ToGuest.Sent.Count;
            host.WhoIs(1).Coins = 7;
            host.CharacterChanged(1);
            host.CharacterChanged(99);
            Play(1);
            Assert.AreEqual(7, reed.Character.Coins);

            host.WhoIs(1).Owed.Add(new Stack(ItemKind.Felt, 5));
            Play(1);
            Assert.AreEqual(5, HostsBag(reed).CountOf(ItemKind.Felt));
            Assert.IsTrue(reed.Character.Owed.IsNothing);
            AssertTheSame(reed);
            Assert.AreEqual(others, wick.ToGuest.Sent.Count);

            byte[] mine = reed.ToGuest.Sent.Last(message => message[0] == 74);
            wick.Guest.Hear(mine);
            Assert.AreEqual(0, wick.Character.Coins, "that was somebody else's");
            for (int length = 0; length < mine.Length; length++)
                reed.Guest.Hear(mine.Take(length).ToArray());
            AssertTheSame(reed);
        }

        // ---- The Host's own player

        private Pc JoinedHere(int player, float x, SavedCharacter character)
        {
            var pc = new Pc { Player = player, Body = new Body(x, Ground + 0.4f, 0.8f, 0.8f), Character = character };
            pc.Guest = host.JoinHere(player, character, pc.Body);
            GoesWhereTheHostSays(pc);
            pcs.Add(pc);
            return pc;
        }

        [Test]
        public void TheHostsOwnPlayerAsksThroughTheSameDoorAndHasTheTrueWorld()
        {
            ChestWith(new Stack(ItemKind.Felt, 9));
            int lay = loose.Add(new Stack(ItemKind.Button, 1), new Spot(160, Ground));
            Pc reed = Joined(1), wick = JoinedHere(2, 163.5f, With(new Stack(ItemKind.Brick, 5)));
            Assert.AreSame(truth, wick.Guest.World);
            Assert.AreSame(objects, wick.Guest.Objects);
            Assert.IsNull(wick.Guest.Ground);
            Assert.IsTrue(wick.Guest.Loose.ContainsKey(lay));

            Assert.AreEqual(Refusal.None, wick.Guest.Dig(Under, wick.Body));
            Assert.AreEqual(BlockKind.None, truth[Under].Kind);
            Assert.AreEqual(Refusal.PickTooWeak, DigHard(), "as for a Guest");
            for (int i = 0; i < 5; i++)
                Assert.AreEqual(Refusal.None, wick.Guest.Place(10, new Spot(164 + i % 2, Ground + i / 2), BlockShape.Full, wick.Body, Nobody), $"brick {i + 1}");
            Assert.AreEqual(Refusal.NotInTheBag, wick.Guest.Place(10, new Spot(166, Ground), BlockShape.Full, wick.Body, Nobody));
            Assert.AreEqual(Refusal.None, wick.Guest.PutObject(2, new Spot(163, Ground), wick.Body, Nobody));
            Assert.AreEqual(Refusal.None, wick.Guest.PutObject(2, new Spot(160, Ground), wick.Body, Nobody));
            Assert.AreEqual(Refusal.NotInTheBag, wick.Guest.PutObject(2, new Spot(159, Ground), wick.Body, Nobody));
            Assert.AreEqual(Refusal.None, wick.Guest.UseWholeChest(Box, ChestWish.TakeAll, wick.Body));
            Assert.AreEqual(9, wick.Character.Bag.CountOf(ItemKind.Felt));
            Assert.AreEqual(Refusal.None, wick.Guest.PickUp(lay, wick.Body));
            Assert.AreEqual(1, wick.Character.Bag.CountOf(ItemKind.Button));
            Assert.AreEqual(Refusal.None, wick.Guest.Throw(1, 1, 0, 0, wick.Body));
            Play(1);
            AssertTheSame(reed);
            AssertTheSame(wick);

            Refusal DigHard()
            {
                truth[new Spot(165, Ground - 1)] = new Block(BlockKind.HardStone);
                host.Changed(new Spot(165, Ground - 1));
                return wick.Guest.Dig(new Spot(165, Ground - 1), wick.Body);
            }
        }

        [Test]
        public void TheHostsOwnPlayerIsInTheWorldOnceAndLeavesLikeEverybody()
        {
            Pc wick = JoinedHere(2, 163.5f, NewCharacter("Wick"));
            Assert.IsTrue(host.IsIn(2));
            Assert.IsTrue(visits.IsHere(wick.Character.Id));
            SavedCharacter reed = NewCharacter("Reed");
            Assert.Throws<ArgumentException>(() => host.JoinHere(2, reed, wick.Body));
            Assert.IsFalse(visits.IsHere(reed.Id), "they may still come in under another number");
            Assert.IsNull(host.JoinHere(3, new SavedCharacter(wick.Character.Id, "Wick", new Bag()), wick.Body));
            Assert.IsFalse(host.IsIn(3));
            Assert.Throws<InvalidOperationException>(() => wick.Guest.Join());
            host.CharacterChanged(2);
            Play(1);
            host.Disconnect(2);
            Assert.IsFalse(visits.IsHere(wick.Character.Id));
        }

        [Test]
        public void TheHostsOwnPlayerIsAnnouncedAndTheirBagIsLeftAlone()
        {
            var cameIn = new List<int>();
            host.CameIn += cameIn.Add;
            Pc wick = JoinedHere(2, 163.5f, With(new Stack(ItemKind.Brick, 5)));
            CollectionAssert.AreEqual(new[] { 2 }, cameIn);
            Play(1);
            int version = wick.Character.Bag.Version;
            Play(1);
            Assert.AreEqual(version, wick.Character.Bag.Version, "it is the true one, so there is nothing to tell");
        }

        [Test]
        public void WhatADugBlockLeavesIsToldAtOnce()
        {
            Pc wick = JoinedHere(2, 163.5f, With());
            Assert.AreEqual(Refusal.None, wick.Guest.Dig(new Spot(163, Ground - 1), wick.Body));
            Assert.AreEqual(ItemKind.Stone, wick.Guest.Loose.Values.Single().Stack.Kind);
        }

        [Test]
        public void NothingFliesWhenTheHostKnowsOfNothingThere()
        {
            Pc reed = Joined(1, character: With(new Stack(ItemKind.Brick, 5)));
            int events = 0;
            host.Thrown += (player, id, x, y) => events++;
            HostsBag(reed).Put(10, new Stack(ItemKind.Felt, 1));
            Assert.AreEqual(Refusal.None, reed.Guest.Throw(10, 1, 0, 0, reed.Body));
            Play(1);
            Assert.AreEqual(0, events);
            Assert.IsEmpty(loose.Ids);
            AssertTheSame(reed);
        }

        [Test]
        public void WhatWasOwedMovesIntoTheBagInOnePiece()
        {
            var full = new Bag();
            for (int place = 1; place < Bag.Places; place++)
                full.Put(place, new Stack(ItemKind.StrayHand, 1));
            Pc reed = Joined(1, character: new SavedCharacter(Guid.NewGuid(), "Reed", full));
            host.WhoIs(1).Owed.Add(new Stack(ItemKind.Felt, 3));
            host.CharacterChanged(1);
            Play(1);
            Assert.AreEqual(3, reed.Character.Owed.Things.Single().Count);

            loose.Throw(HostsBag(reed), 20, HostsBag(reed)[20].Thing, 1, 1, now, new Spot(20, Ground));
            Play(1);
            Assert.AreEqual(3, reed.Character.Bag.CountOf(ItemKind.Felt));
            Assert.IsTrue(reed.Character.Owed.IsNothing);
        }

        // ---- Nobody is faster than a person

        private static bool IsTooFast(byte[] message) =>
            message[0] == 68 && message[9] == (byte)Refusal.TooFast || message[0] == 71 && message[5] == (byte)Refusal.TooFast;

        [Test]
        public void WhoDigsFasterThanAnybodyCanGetsTheBlocksBack()
        {
            Pc cheat = Joined(1);
            int dug = 0;
            for (int x = 157; x <= 164; x++)
                for (int y = Ground - 3; y < Ground; y++)
                    if (cheat.Guest.Dig(new Spot(x, y), cheat.Body) == Refusal.None)
                        dug++;
            Assert.Greater(dug, 20);
            Play(1);
            int gone = loose.Ids.Count();
            // The first pick digs a Firm Block in 1 / 1.5 s. With all that helps, and three at once, that is 7.875 in a second.
            // One more if a late message gave them time.
            Assert.That(gone, Is.InRange(11, 12));
            Assert.AreEqual(dug - gone, cheat.ToGuest.Sent.Count(IsTooFast));
            AssertTheSame(cheat);

            Play(2);
            Spot left = Enumerable.Range(157, 8).SelectMany(x => Enumerable.Range(Ground - 3, 3).Select(y => new Spot(x, y)))
                .First(spot => truth[spot].Kind == BlockKind.Stone);
            Assert.AreEqual(Refusal.None, cheat.Guest.Dig(left, cheat.Body));
            Play(1);
            Assert.AreEqual(BlockKind.None, truth[left].Kind, "nobody is thrown out");
        }

        [Test]
        public void AnHonestPlayerWhoDigsWithoutABreakNeverHearsTooFast([Range(1, 20)] int seed)
        {
            // As fast as anybody ever will: with everything that makes it faster, three Blocks at once, and now and then
            // the line stands still for a second.
            const int row = 100;
            Pc reed = Joined(1, character: With(new Stack(ItemKind.BellPick, 1)), seed: seed);
            HostsBag(reed).Wear(10, ItemKind.BellPick);
            Play(1);
            for (int y = row; y < row + 3; y++)
                for (int x = 155; x <= 161; x++)
                {
                    truth[new Spot(x, y)] = default;
                    host.Changed(new Spot(x, y));
                }
            Walk(160.5f);
            Play(1);

            var random = new Random(seed);
            double stoodStill = now;
            double swing = Digging.SecondsFor(new Block(BlockKind.Stone), 3, 75).Value, next = now;
            int asked = 0;
            for (int x = 162; x < 212;)
            {
                PlayATick();
                if (now > stoodStill + 2 && random.Next(150) == 0)
                {
                    stoodStill = now;
                    reed.ToHost.StandStillUntil(now + 1);
                }
                if (now < next)
                    continue;
                next += swing;
                for (int y = row; y < row + 3; y++)
                {
                    Assert.AreEqual(Refusal.None, reed.Guest.Dig(new Spot(x, y), reed.Body));
                    asked++;
                }
                x++;
                Walk(x - 1.5f);
            }
            Play(3);
            Assert.AreEqual(150, asked);
            Assert.AreEqual(0, reed.ToGuest.Sent.Count(IsTooFast));
            for (int x = 162; x < 212; x++)
                Assert.AreEqual(BlockKind.None, truth[new Spot(x, row)].Kind);
            AssertTheSame(reed);

            void Walk(float x)
            {
                reed.Body = new Body(x, row + 0.4f, 0.8f, 0.8f);
                host.See(1, reed.Body);
            }
        }

        [Test]
        public void WhatWasAskedBeforeTheLineStoodStillIsJudgedFromWhereTheyWereThen()
        {
            Pc reed = Joined(1);
            byte[] soon = DugButNotSent(Under), late = DugButNotSent(new Spot(160, Ground - 1));
            host.See(1, new Body(190.5f, Ground + 0.4f, 0.8f, 0.8f));

            Play(1.4);
            host.Hear(1, soon);
            Assert.AreEqual(BlockKind.None, truth[Under].Kind);

            Play(0.2);
            host.Hear(1, late);
            Assert.AreEqual(BlockKind.Stone, truth[new Spot(160, Ground - 1)].Kind, "longer than anything waits");
            Play(1);
            AssertTheSame(reed);

            byte[] DugButNotSent(Spot spot)
            {
                Assert.AreEqual(Refusal.None, reed.Guest.Dig(spot, reed.Body));
                reed.ToHost.Cut();
                return reed.ToHost.Sent.Last();
            }
        }

        [Test]
        public void WhoPressesFasterThanAnybodyCanIsNotServedFaster()
        {
            Pc cheat = Joined(1);
            for (int i = 0; i < 200; i++)
                cheat.Guest.SortBag(cheat.Body);
            Play(1);
            int served = cheat.ToGuest.Sent.Count(message => message[0] == 71 && !IsTooFast(message));
            Assert.That(served, Is.InRange(22, 23), "15 in a second, for a second and a half");
            Play(2);
            cheat.Guest.SortBag(cheat.Body);
            Play(1);
            Assert.AreEqual(served + 1, cheat.ToGuest.Sent.Count(message => message[0] == 71 && !IsTooFast(message)));

            // Digging air costs nothing but the asking.
            cheat.Guest.Dig(Under, cheat.Body);
            byte[] dig = cheat.ToHost.Sent.Last();
            int answers = cheat.ToGuest.Sent.Count(message => message[0] == 68);
            for (int i = 0; i < 200; i++)
            {
                BitConverter.GetBytes(1000 + i).CopyTo(dig, 3);
                host.Hear(1, dig);
            }
            Play(1);
            Assert.AreEqual(200, cheat.ToGuest.Sent.Count(message => message[0] == 68) - answers);
            Assert.AreEqual(200 - 67, cheat.ToGuest.Sent.Count(message => message[0] == 68 && IsTooFast(message)), "45 in a second");
        }

        // ---- How much is sent

        // To a file, for a passing test's own words are not shown on GitHub.
        internal static void Measured(string what)
        {
            TestContext.Progress.WriteLine(what);
            string file = Environment.GetEnvironmentVariable("LANTERN_MEASURED");
            if (!string.IsNullOrEmpty(file))
                System.IO.File.AppendAllText(file, what + "\n");
        }

        // The Host's own player and three Guests dig side by side as fast as anybody ever will, and pick everything up.
        [Test]
        public void FourWhoDigQuicklyStayUnderWhatTheTicketAllows()
        {
            var four = new List<Pc>();
            for (int player = 1; player <= 3; player++)
            {
                Pc pc = Connect(player, 100.5f + 20 * player, With(new Stack(ItemKind.BellPick, 1)));
                pc.Guest.Join();
                four.Add(pc);
            }
            double most = 0;
            for (int second = 0; second < 8; second++)
            {
                int[] before = four.Select(pc => pc.ToGuest.Bytes).ToArray();
                Play(1);
                most = Math.Max(most, four.Select((pc, i) => pc.ToGuest.Bytes - before[i]).Max());
            }
            Measured($"while the ground loads, at most {most} bytes in a second to one Guest");
            Assert.Less(most, 40_960);

            four.Add(JoinedHere(4, 180.5f, With(new Stack(ItemKind.BellPick, 1))));
            foreach (Pc pc in four)
                HostsBag(pc).Wear(10, ItemKind.BellPick);
            Play(1);
            double swing = Digging.SecondsFor(new Block(BlockKind.Stone), 3, 75).Value, next = now;
            int[] start = four.Take(3).Select(pc => pc.ToGuest.Bytes).ToArray();
            double from = now;
            int dug = 0, column = 0;
            while (now < from + 10)
            {
                PlayATick();
                foreach (Pc pc in four)
                    foreach (int id in pc.Guest.Loose.Where(one => pc.Body.Reaches(one.Value.Spot)).Select(one => one.Key).ToList())
                        pc.Guest.PickUp(id, pc.Body);
                if (now < next)
                    continue;
                next += swing;
                // Down in steps of three, over seven columns.
                foreach (Pc pc in four)
                    for (int y = 1; y <= 3; y++)
                    {
                        var spot = new Spot((int)pc.Body.X - 3 + column % 7, (int)pc.Body.Y - y);
                        if (pc.Guest.Dig(spot, pc.Body) == Refusal.None)
                            dug++;
                    }
                if (++column % 7 == 0)
                    foreach (Pc pc in four)
                    {
                        pc.Body = new Body(pc.Body.X, pc.Body.Y - 3, 0.8f, 0.8f);
                        host.See(pc.Player, pc.Body);
                    }
            }
            double[] each = four.Take(3).Select((pc, i) => (pc.ToGuest.Bytes - start[i]) / 10.0).ToArray();
            Measured($"{dug / 10.0} Blocks a second by four; bytes a second to each Guest: {string.Join(", ", each)}; to all: {each.Sum()}");
            Assert.Greater(dug, 250);
            Assert.Less(each.Max(), 10_000);
            Assert.Less(each.Sum(), 120_000);
        }

        // Different ground and two unrelated colours at every Spot, which packs far worse than any World.
        [Test]
        public void TheRoughestGroundStaysUnderWhatTheTicketAllows()
        {
            var random = new Random(5);
            for (int y = 0; y < Ground; y++)
                for (int x = 0; x < truth.Width; x++)
                    truth[new Spot(x, y)] = new Block((BlockKind)random.Next(2, (int)BlockKind.Glass + 1), (BlockShape)random.Next(3), WallKind.Stone)
                        .Painted((byte)random.Next(1, 28)).WallPainted((byte)random.Next(1, 28));
            Pc reed = Connect(1);
            reed.Guest.Join();
            int most = 0, all = 0;
            for (int second = 0; second < 15; second++)
            {
                int before = reed.ToGuest.Bytes;
                Play(1);
                most = Math.Max(most, reed.ToGuest.Bytes - before);
                all = reed.ToGuest.Bytes;
            }
            Measured($"the roughest ground there can be: at most {most} bytes in a second to one Guest, {all} in all");
            Assert.Less(most, 40_960);
            AssertTheSame(reed);
        }

        [Test]
        public void HowMuchAChestFullOfThingsTakesWhenItChanges()
        {
            var stacks = Enumerable.Range(0, Chest.Places).Select(place => new Stack((ItemKind)(place % 29 + 1), 1)).ToArray();
            ChestWith(stacks);
            Pc reed = Joined(1), wick = Joined(2, 163.5f);
            int before = wick.ToGuest.Bytes;
            reed.Guest.MoveInChest(Box, Place.InChest(0), Place.InBag(20), false, reed.Body);
            Play(1);
            int one = wick.ToGuest.Bytes - before;
            Measured($"one change in a full chest is {one} bytes for each Guest");
            Assert.Less(one, 1_000);
        }
    }
}
