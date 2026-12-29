using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The letter of the Lost Postman that is a map to a chest (#96, slice 4).
    public sealed partial class WorldMessagesTests
    {
        private const byte TellsChestNamed = 144;

        private static SavedCharacter WithLetters(int many = 3) => With(new Stack(ItemKind.MapLetter, many));

        private Refusal Reads(Pc pc)
        {
            Assert.AreEqual(Refusal.None, pc.Guest.UseUp(10, pc.Body));
            Play(0.5);
            return AnswerTo(pc);
        }

        private int LettersOf(Pc pc) => HostsBag(pc).CountOf(ItemKind.MapLetter);

        // In a hole in the rock, with no way in.
        private Spot Buried(int x, int deep)
        {
            var spot = new Spot(x, Ground - deep);
            truth[spot] = default(Block);
            objects.Put(new WorldObject(ObjectKind.Chest, spot));
            return spot;
        }

        [Test]
        public void AMapLetterNamesTheNearestChestAlsoThroughRockAndToItsReaderAlone([Values] bool isTheHosts)
        {
            // Of a player, and nearer than all.
            ChestWith(new Stack(ItemKind.Felt, 9));
            Stands(ObjectKind.Chest, 172);
            Stands(ObjectKind.Pot, 163);
            // 9.2 Blocks away in a straight line, 13 along the rows and columns; the one on the ground is 12 away.
            Spot nearest = Buried(166, 7);
            // Right under the reader, but 20 Blocks deep.
            Buried(160, 20);
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, WithLetters()) : Joined(1, character: WithLetters()), friend = Joined(2, 163.5f);
            Assert.IsNull(reed.Guest.NamedChest);
            var told = new List<Spot>();
            reed.Guest.ChestNamed += told.Add;
            Assert.AreEqual(Refusal.None, reed.Guest.UseUp(10, reed.Body));
            Play(0.5);
            Assert.AreEqual((Spot?)nearest, reed.Guest.NamedChest);
            Assert.AreEqual((Spot?)nearest, harbour.Named.Of(reed.Character.Id));
            CollectionAssert.AreEqual(new[] { nearest }, told, "letter.named");
            Assert.AreEqual((2, 2), (LettersOf(reed), reed.Character.Bag.CountOf(ItemKind.MapLetter)));
            Assert.IsNull(friend.Guest.NamedChest);
            Assert.IsFalse(friend.ToGuest.Sent.Any(message => message[0] == TellsChestNamed), "it is nobody else's");
            Assert.IsNull(reed.Guest.ChestAt(nearest), "it names and does not open");
        }

        [Test]
        public void OfTwoChestsAsFarAwayItIsAlwaysTheSame([Values] bool leftFirst)
        {
            foreach (int x in leftFirst ? new[] { 155, 165 } : new[] { 165, 155 })
                Stands(ObjectKind.Chest, x);
            Pc reed = Joined(1, character: WithLetters());
            Assert.AreEqual(Refusal.None, Reads(reed));
            Assert.AreEqual((Spot?)new Spot(155, Ground), reed.Guest.NamedChest);
        }

        [Test]
        public void ASecondLetterIsNotUsedUpWhileAChestIsNamed()
        {
            Spot first = Stands(ObjectKind.Chest, 164);
            Stands(ObjectKind.Chest, 190);
            Pc reed = Joined(1, character: WithLetters());
            Assert.AreEqual(Refusal.None, Reads(reed));
            // The other one is the nearest now.
            Move(reed, 188.5f);
            Play(1);
            Assert.AreEqual(Refusal.NotNeeded, Reads(reed));
            Assert.AreEqual(((Spot?)first, 2), (reed.Guest.NamedChest, LettersOf(reed)));
            AssertTheSame(reed);
        }

        [Test]
        public void WhoeverHasOpenedThemAllKeepsTheLetter()
        {
            Spot only = Stands(ObjectKind.Chest, 161);
            ChestWith(new Stack(ItemKind.Felt, 9));
            Pc reed = Joined(1, character: WithLetters()), friend = Joined(2, 163.5f, WithLetters());
            Assert.AreEqual(Refusal.None, reed.Guest.OpenChest(only, reed.Body));
            Play(0.5);
            Assert.AreEqual(Refusal.NotNeeded, Reads(reed));
            Assert.IsNull(reed.Guest.NamedChest);
            Assert.AreEqual(3, LettersOf(reed));
            // The friend has not.
            Assert.AreEqual(Refusal.None, Reads(friend));
            Assert.AreEqual((Spot?)only, friend.Guest.NamedChest);
        }

        [Test]
        public void TheNameGoesWhenThatChestIsOpenedAndTheNextLetterNamesTheNext()
        {
            Spot named = Stands(ObjectKind.Chest, 161), other = Stands(ObjectKind.Chest, 163), far = Stands(ObjectKind.Chest, 190);
            Pc reed = Joined(1, character: WithLetters()), friend = Joined(2, 162.5f);
            Assert.AreEqual(Refusal.None, Reads(reed));
            friend.Guest.OpenChest(named, friend.Body);
            Play(0.5);
            Assert.AreEqual((Spot?)named, reed.Guest.NamedChest, "a friend opened it for themselves");
            reed.Guest.OpenChest(other, reed.Body);
            Play(0.5);
            Assert.AreEqual((Spot?)named, reed.Guest.NamedChest, "another chest");
            reed.Guest.OpenChest(named, reed.Body);
            Play(0.5);
            Assert.IsNull(reed.Guest.NamedChest);
            Assert.IsNull(harbour.Named.Of(reed.Character.Id));
            Assert.AreEqual(Refusal.None, Reads(reed));
            Assert.AreEqual(((Spot?)far, 1), (reed.Guest.NamedChest, LettersOf(reed)));
        }

        [Test]
        public void AChestOfOnesOwnIsPassedOverAndOpeningItLeavesTheNameAlone()
        {
            SafeRoad();
            Pc reed = Joined(1, 270, WithLetters());
            Assert.Greater(Caravan(), 0);
            host.Tick(now += 54.9);
            Play(0.5);
            (Guid key, Spot at) = reed.Guest.PersonalChests.Select(one => (one.Key, one.Value)).Single();
            Spot far = Stands(ObjectKind.Chest, 290);
            Assert.AreEqual(Refusal.None, Reads(reed));
            Assert.AreEqual((Spot?)far, reed.Guest.NamedChest);
            // As if one of the World stood at the same Spot.
            harbour.Named.Unpack(NamesOf((reed.Character.Id, at)));
            reed.Guest.OpenPersonal(key, reed.Body);
            Play(0.5);
            Assert.AreEqual(Refusal.None, AnswerTo(reed));
            Assert.AreEqual((Spot?)at, harbour.Named.Of(reed.Character.Id));
            Assert.AreEqual((Spot?)far, reed.Guest.NamedChest, "nothing was told");
        }

        // As NamedChests.Pack writes them.
        private static byte[] NamesOf(params (Guid Who, Spot Chest)[] names)
        {
            byte[] record = new byte[] { (byte)'C', 1 }.Concat(BitConverter.GetBytes(names.Length))
                .Concat(names.SelectMany(one => one.Who.ToByteArray().Concat(BitConverter.GetBytes(one.Chest.X)).Concat(BitConverter.GetBytes(one.Chest.Y)))).ToArray();
            uint number = 2166136261;
            foreach (byte one in record)
                number = unchecked((number ^ one) * 16777619);
            return record.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        [Test]
        public void TheNameIsThereForWhoeverComesBackAlsoAfterASave([Values] bool isTheHosts, [Values] bool saved)
        {
            Spot chest = Stands(ObjectKind.Chest, 164);
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, WithLetters()) : Joined(1, character: WithLetters());
            reed.Guest.UseUp(10, reed.Body);
            Play(0.5);
            Assert.AreEqual(1, reed.ToGuest == null ? 1 : reed.ToGuest.Sent.Count(message => message[0] == TellsChestNamed), "nothing to say as they came in");
            if (saved)
            {
                harbour = SavedAndOpened();
                (truth, objects, visits, loose) = (harbour.World, harbour.Objects, harbour.Visits, harbour.Loose);
                IsGone(reed);
                host = new WorldHost(harbour);
                now = 0;
            }
            else if (isTheHosts)
            {
                pcs.Remove(reed);
                host.Disconnect(1);
            }
            else
                Leave(reed);
            // With another number.
            Pc again = isTheHosts ? JoinedHere(3, 160.5f, AsTheyWere(reed)) : Joined(3, character: AsTheyWere(reed));
            Assert.AreEqual((Spot?)chest, again.Guest.NamedChest);
            if (!isTheHosts)
                Assert.AreEqual(1, again.ToGuest.Sent.Single(message => message[0] == TellsChestNamed)[1], "no news");
            again.Guest.OpenChest(chest, again.Body);
            Play(0.5);
            Assert.IsNull(again.Guest.NamedChest);
            if (isTheHosts)
            {
                pcs.Remove(again);
                host.Disconnect(3);
            }
            else
                Leave(again);
            again = isTheHosts ? JoinedHere(4, 160.5f, AsTheyWere(reed)) : Joined(4, character: AsTheyWere(reed));
            Assert.IsNull(again.Guest.NamedChest);
        }

        [Test]
        public void ADamagedNameChangesNothing()
        {
            Spot chest = Stands(ObjectKind.Chest, 164);
            Pc reed = Joined(1, character: WithLetters());
            Assert.AreEqual(Refusal.None, Reads(reed));
            byte[] whole = reed.ToGuest.Sent.Last(message => message[0] == TellsChestNamed);
            Assert.AreEqual(6, whole.Length);
            for (int length = 1; length <= 7; length++)
                if (length != 6)
                {
                    byte[] bad = whole.Concat(new byte[1]).Take(length).ToArray();
                    if (length > 2)
                        bad[2] ^= 1;
                    reed.Guest.Hear(bad);
                    Assert.AreEqual((Spot?)chest, reed.Guest.NamedChest, $"{length} bytes");
                }
            byte[] neither = whole.ToArray();
            (neither[1], neither[2]) = (3, (byte)(neither[2] ^ 1));
            reed.Guest.Hear(neither);
            reed.Guest.Hear(new byte[] { TellsChestNamed, 0, 0 });
            Assert.AreEqual((Spot?)chest, reed.Guest.NamedChest);

            // Whoever comes back hears the name without the news.
            var told = new List<Spot>();
            reed.Guest.ChestNamed += told.Add;
            byte[] again = whole.ToArray();
            again[1] = 1;
            reed.Guest.Hear(again);
            reed.Guest.Hear(new byte[] { TellsChestNamed, 0 });
            Assert.IsEmpty(told);
            Assert.IsNull(reed.Guest.NamedChest);
            reed.Guest.Hear(whole);
            CollectionAssert.AreEqual(new[] { chest }, told);
        }

        [Test]
        public void NoLetterIsLostAndNoneNamesTwiceWhateverTheyDo([Range(1, 3)] int seed)
        {
            const int Each = 8;
            var random = new Random(seed);
            Spot[] chests = Enumerable.Range(0, 7).Select(i => Stands(ObjectKind.Chest, 154 + 2 * i)).ToArray();
            var here = new List<Pc> { Joined(1, 158.5f, WithLetters(Each), seed), Joined(2, 162.5f, WithLetters(Each), seed), JoinedHere(3, 160.5f, WithLetters(Each)) };
            var read = new Dictionary<Pc, int>();
            foreach (Pc pc in here)
                read[pc] = 0;
            var before = new Dictionary<Pc, Spot?>();
            foreach (Pc pc in here)
                before[pc] = null;
            for (double end = now + 60; now < end;)
            {
                PlayATick();
                foreach (Pc pc in here)
                {
                    if (random.Next(20) == 0)
                        pc.Guest.UseUp(10, pc.Body);
                    See(pc);
                    if (random.Next(60) == 0)
                        pc.Guest.OpenChest(chests[random.Next(chests.Length)], pc.Body);
                    See(pc);
                }
            }
            Play(3);
            Assert.Greater(read.Values.Sum(), 6, "otherwise it was too tame");
            foreach (Pc pc in here)
            {
                See(pc);
                Assert.AreEqual(Each, LettersOf(pc) + read[pc]);
                Assert.AreEqual(harbour.Named.Of(pc.Character.Id), pc.Guest.NamedChest);
                Assert.IsFalse(pc.Guest.NamedChest is Spot one && harbour.Finds.HasOpened(pc.Character.Id, one));
            }

            void See(Pc pc)
            {
                Spot? names = harbour.Named.Of(pc.Character.Id);
                if (names != null && names != before[pc])
                    read[pc]++;
                before[pc] = names;
            }
        }
    }
}
