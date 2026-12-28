using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// What is saved with a character besides the bag, and with a World besides its Blocks and objects: flames, bad luck,
    /// what bosses gave, what somebody is owed, coins, and what each has found.
    /// </summary>
    public sealed class SavedFindsTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc);
        private static readonly Guid Reed = new Guid("7c9e6679-7425-40de-944b-e07fc1f90ae7"), Harbour = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");
        private const ItemKind Iron = ItemKind.SnipperIron, Note = ItemKind.LowNote, Bow = ItemKind.Springbow;
        private static readonly ItemKind[] Both = { Bow, Note };

        private static SavedCharacter Character(int iron = 0)
        {
            var character = new SavedCharacter(Reed, "Reed", new Bag());
            if (iron > 0)
                character.Bag.Add(new Stack(Iron, iron));
            return character;
        }

        private static SavedWorld World(Guid? id = null) => new SavedWorld(id ?? Harbour, "Old Harbour", new World(40, 35));

        private static bool Has(SavedCharacter character, ItemKind kind) => character.Bag.CountOf(kind) > 0;

        /// <summary>A bag in which nothing more has room.</summary>
        private static void Fill(Bag bag)
        {
            for (int place = 1; place < Bag.Places; place++)
                if (bag[place].IsNothing)
                    bag.Put(place, new Stack(ItemKind.Stone, 999));
        }

        /// <summary>Something of everything that goes with a character.</summary>
        private static SavedCharacter Rich()
        {
            SavedCharacter reed = Character(5);
            reed.Coins = 1240;
            reed.Finds.TakeFlame(Harbour, new Spot(300, 90));
            reed.Finds.BadLuck.Happens(Odds.SecondThing, Counter.ChestSpecial, new Rolls(below => below - 1), 0);
            reed.Gifts.Offer(new[] { Bow, Note }, kind => false);
            reed.Gifts.Choose(Note);
            reed.Gifts.Offer(new[] { ItemKind.GrumpyBox, Bow }, kind => false);
            reed.Owed.Add(new Stack(Iron, 3));
            reed.Owed.AddCoins(30);
            return reed;
        }

        private static string Text(Owed owed) => $"{string.Join(", ", owed.Things)} and {owed.Coins} coins";

        private static string Text(SavedCharacter character) =>
            $"coins {character.Coins}, flames {character.Finds.Flames}, misses {character.Finds.BadLuck.Misses(Counter.ChestSpecial)}, "
            + $"given {string.Join(" ", character.Gifts.Given.OrderBy(kind => kind))}, cards {string.Join(" ", character.Gifts.Cards)}, "
            + $"owed {Text(character.Owed)}, iron {character.Bag.CountOf(Iron)}";

        private static byte[] Closed(byte[] bytes)
        {
            uint number = 2166136261;
            foreach (byte one in bytes)
                number = unchecked((number ^ one) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        /// <summary>A record as a changed game could write it: its check number is right.</summary>
        private static byte[] Record(char mark, params byte[][] parts) =>
            Closed(new[] { (byte)mark, (byte)1 }.Concat(parts.SelectMany(part => part)).ToArray());

        private static byte[] Kinds(params ItemKind[] kinds) =>
            new[] { (byte)kinds.Length }.Concat(kinds.SelectMany(kind => BitConverter.GetBytes((ushort)kind))).ToArray();

        /// <summary>Refused without first setting aside what the record only says it holds.</summary>
        private static void Refused(TestDelegate unpack, string what)
        {
            long before = GC.GetAllocatedBytesForCurrentThread();
            Assert.Throws<InvalidDataException>(unpack, what);
            Assert.Less(GC.GetAllocatedBytesForCurrentThread() - before, 1_000_000, what);
        }

        // What somebody is owed

        [Test]
        public void WhatIsOwedGoesIntoTheBagAsFarAsThereIsRoom()
        {
            SavedCharacter reed = Character();
            Assert.IsTrue(reed.Owed.IsNothing);
            Assert.IsFalse(reed.TakeOwed());
            Fill(reed.Bag);
            reed.Coins = 7;
            reed.Owed.Add(new Stack(Iron, 3));
            reed.Owed.Add(default);
            reed.Owed.Add(new Stack(Iron, 2));
            reed.Owed.AddCoins(30);
            Assert.AreEqual("5 x " + new Thing(Iron) + " and 30 coins", Text(reed.Owed), "The same things lie together.");
            Assert.IsFalse(reed.Owed.IsNothing);

            Assert.IsTrue(reed.TakeOwed());
            Assert.AreEqual((37, 0, 5), (reed.Coins, reed.Owed.Coins, reed.Owed.Things.Single().Count), "Coins need no room.");
            Assert.IsFalse(reed.TakeOwed(), "There is still no room.");
            Assert.IsFalse(reed.Owed.IsNothing);

            // Room for two, and later for all.
            reed.Bag.Put(20, new Stack(Iron, 997));
            Assert.IsTrue(reed.TakeOwed());
            Assert.AreEqual((999, 3), (reed.Bag.CountOf(Iron), reed.Owed.Things.Single().Count));
            reed.Bag.Put(21, default);
            Assert.IsTrue(reed.TakeOwed());
            Assert.AreEqual((1002, true), (reed.Bag.CountOf(Iron), reed.Owed.IsNothing));
            Assert.IsFalse(reed.TakeOwed(), "Nothing comes twice.");
        }

        [Test]
        public void TwoKindsAreOwedApartAndAFullPlaceStopsOnlyItself()
        {
            SavedCharacter reed = Character();
            Fill(reed.Bag);
            reed.Bag.Put(20, new Stack(ItemKind.Felt, 900));
            reed.Owed.Add(new Stack(Iron, 3));
            reed.Owed.Add(new Stack(ItemKind.Felt, 4));

            Assert.IsTrue(reed.TakeOwed());

            Assert.AreEqual(new Stack(Iron, 3), reed.Owed.Things.Single());
            Assert.AreEqual(904, reed.Bag.CountOf(ItemKind.Felt));
        }

        [Test]
        public void MoreOfOneKindThanFitsInAPlaceIsOwedToo()
        {
            SavedCharacter reed = Character();
            reed.Owed.Add(new Stack(Iron, 900));
            reed.Owed.Add(new Stack(Iron, 900));
            Assert.AreEqual(1800, reed.Owed.Things.Sum(stack => stack.Count));
            reed.TakeOwed();
            Assert.AreEqual(1800, reed.Bag.CountOf(Iron));
        }

        [Test]
        public void CoinsAreNeverFewerThanNoneAndNeverRunOver()
        {
            SavedCharacter reed = Character();
            Assert.AreEqual(0, reed.Coins);
            Assert.Throws<ArgumentOutOfRangeException>(() => reed.Coins = -1);
            Assert.Throws<ArgumentOutOfRangeException>(() => reed.Owed.AddCoins(-1));
            reed.Coins = int.MaxValue - 1;
            reed.Owed.AddCoins(int.MaxValue);
            reed.Owed.AddCoins(int.MaxValue);
            Assert.AreEqual(int.MaxValue, reed.Owed.Coins);
            reed.TakeOwed();
            Assert.AreEqual((int.MaxValue, 0), (reed.Coins, reed.Owed.Coins));
        }

        [Test]
        public void WhatIsOwedComesBackFromItsBytes()
        {
            var owed = new Owed();
            owed.Add(new Stack(Iron, 3));
            owed.Add(new Stack(new Thing(ItemKind.StrayHand, 2, Tuning.Snappy, 3), 1));
            owed.AddCoins(30);
            byte[] packed = owed.Pack();
            var read = new Owed();
            read.AddCoins(5);

            read.Unpack(packed);

            Assert.AreEqual(Text(owed), Text(read));
            Assert.AreEqual(packed, read.Pack());
            Assert.AreEqual(Record('S', new byte[8]), new Owed().Pack(), "coins, and how many things");
            Assert.AreEqual(packed, Record('S', packed.Skip(2).SkipLast(4).ToArray()), "This is how the next test forges.");
        }

        [Test]
        public void WhatCannotBeOwedIsRefusedAndNothingChanges()
        {
            var owed = new Owed();
            owed.Add(new Stack(Iron, 3));
            byte[] packed = owed.Pack(), none = BitConverter.GetBytes(0), one = BitConverter.GetBytes(1);
            byte[] stack = packed.Skip(2 + 4 + 4).SkipLast(4).ToArray();
            void Bad(string what, params byte[][] parts) => Refused(() => owed.Unpack(Record('S', parts)), what);

            Bad("coins below nothing", BitConverter.GetBytes(-1), none);
            Bad("fewer things than none", none, BitConverter.GetBytes(-1));
            Bad("more things than there are", none, BitConverter.GetBytes(200_000_000), stack);
            Bad("nothing of something", none, one, new byte[2], stack.Skip(2).ToArray());
            Bad("more than one place holds", none, one, BitConverter.GetBytes((ushort)1000), stack.Skip(2).ToArray());
            Bad("a kind of a newer game", none, one, stack.Take(2).ToArray(), BitConverter.GetBytes((ushort)60000), stack.Skip(4).ToArray());
            Bad("more behind it", none, one, stack, new byte[1]);
            Refused(() => owed.Unpack(Record('G', none, none)), "another record");
            Refused(() => owed.Unpack(packed.SkipLast(1).ToArray()), "cut off");
            Assert.Throws<ArgumentNullException>(() => owed.Unpack(null));
            Assert.AreEqual(packed, owed.Pack());
            owed.Unpack(Record('S', none, one, stack));
        }

        // What bosses gave

        [Test]
        public void GiftsAndOpenCardsComeBackFromTheirBytesInTheirOrder()
        {
            var gifts = new BossGifts(new[] { ItemKind.GrumpyBox, ItemKind.PocketCandle }, new[] { Note, Bow });
            var read = new BossGifts(new[] { Iron }, new[] { Iron });

            read.Unpack(gifts.Pack());

            CollectionAssert.AreEquivalent(gifts.Given, read.Given);
            CollectionAssert.AreEqual(new[] { Note, Bow }, read.Cards);
            Assert.AreEqual(Record('G', Kinds(ItemKind.PocketCandle, ItemKind.GrumpyBox), Kinds(Note, Bow)), read.Pack());
            Assert.AreEqual(Record('G', Kinds(), Kinds()), new BossGifts().Pack());
        }

        [Test]
        public void GiftsThatCannotBeAreRefusedAndNothingChanges()
        {
            var gifts = new BossGifts(new[] { ItemKind.GrumpyBox }, new[] { Note });
            byte[] before = gifts.Pack();
            void Bad(string what, params byte[][] parts) => Refused(() => gifts.Unpack(Record('G', parts)), what);

            Bad("given twice", Kinds(Bow, Bow), Kinds());
            Bad("given in another order", Kinds(Note, Bow), Kinds());
            Bad("nothing was given", Kinds(ItemKind.None), Kinds());
            Bad("a kind of a newer game was given", Kinds((ItemKind)60000), Kinds());
            Bad("a card with nothing", Kinds(), Kinds(ItemKind.None));
            Bad("a card with a kind of a newer game", Kinds(), Kinds((ItemKind)60000));
            Bad("a card twice", Kinds(), Kinds(Bow, Bow));
            Bad("a card with what was given", Kinds(Bow), Kinds(Note, Bow));
            Bad("three cards", Kinds(), Kinds(Bow, Note, ItemKind.GrumpyBox));
            Bad("cut off", Kinds(), new byte[] { 2, 1 });
            Bad("more behind it", Kinds(), Kinds(), new byte[1]);
            Refused(() => gifts.Unpack(Record('S', Kinds(), Kinds())), "another record");
            Assert.Throws<ArgumentNullException>(() => gifts.Unpack(null));
            Assert.AreEqual(before, gifts.Pack());
        }

        // The character's file

        private static byte[] FileOf(Saved it)
        {
            var disk = new PretendDisk();
            if (it is SavedWorld world)
                new Saves(disk).Save(world, Evening);
            else
                new Saves(disk).Save((SavedCharacter)it, Evening);
            return disk.Files.Single(file => file.Key.EndsWith(".world") || file.Key.EndsWith(".character")).Value;
        }

        private static Saves With(string ending, byte[] file) =>
            new Saves(new PretendDisk(new Dictionary<string, byte[]> { [(ending == ".world" ? Harbour : Reed).ToString("N") + ending] = file }));

        private static SavedCharacter OpenCharacter(byte[] file) => With(".character", file).OpenCharacter(Reed).It;
        private static SavedWorld OpenWorld(byte[] file) => With(".world", file).OpenWorld(Harbour).It;

        [Test]
        public void EverythingThatGoesWithACharacterIsInTheirFile()
        {
            SavedCharacter saved = Rich(), opened = OpenCharacter(FileOf(saved));

            Assert.AreEqual("coins 1240, flames 1, misses 1, given LowNote, cards GrumpyBox Springbow, owed 3 x " + new Thing(Iron) + " and 30 coins, iron 5", Text(opened));
            Assert.IsTrue(opened.Finds.HasTaken(Harbour, new Spot(300, 90)));
            Assert.AreEqual(Text(saved), Text(SavedCharacter.Visitor(saved.Pack())), "and in what their PC sends");
        }

        private static byte[] Part(byte[] record) => BitConverter.GetBytes(record.Length).Concat(record).ToArray();

        /// <summary>What version 4 added to a character's file: three records and the coins.</summary>
        private static byte[] End(SavedCharacter character) => Part(character.Finds.Pack()).Concat(Part(character.Gifts.Pack()))
            .Concat(Part(character.Owed.Pack())).Concat(BitConverter.GetBytes(character.Coins)).ToArray();

        private static byte[] OfVersion(byte version, IEnumerable<byte> body)
        {
            byte[] bytes = body.ToArray();
            bytes[5] = version;
            return Closed(bytes);
        }

        [Test]
        public void AnOlderCharacterHasNoneOfItAndADamagedPartIsNoticed()
        {
            SavedCharacter rich = Rich();
            byte[] file = FileOf(rich), end = End(rich);
            // The open pots, the face, the kinds they have held and whom they have met follow the coins.
            byte[] rest = new byte[27 + 3].Concat(Part(rich.PackKnown())).Concat(Part(rich.Met.Pack())).ToArray(),
                start = file.Take(file.Length - 4 - rest.Length - end.Length).ToArray();
            Assert.AreEqual(file, Closed(start.Concat(end).Concat(rest).ToArray()), "This is how it is written.");

            foreach (byte version in new byte[] { 2, 3 })
                Assert.AreEqual("coins 0, flames 0, misses 0, given , cards , owed  and 0 coins, iron 5", Text(OpenCharacter(OfVersion(version, start))));
            SavedCharacter fourth = OpenCharacter(OfVersion(4, start.Concat(end)));
            Assert.AreEqual(Text(rich), Text(fourth));
            Assert.IsEmpty(fourth.Met.Mobs);
            Assert.IsEmpty(fourth.Met.Bosses, "Nothing of theirs is a boss's.");

            void Damaged(IEnumerable<byte> bytes, string what) => Assert.AreEqual(SaveRefusal.Damaged,
                Assert.Throws<SaveRefusedException>(() => SavedCharacter.Visitor(OfVersion(4, bytes)), what).Why, what);
            Damaged(start, "none of it in version 4");
            Damaged(start.Concat(end).SkipLast(4).Concat(BitConverter.GetBytes(-1)), "coins below nothing");
            // The last byte of each record is one of its own check number.
            int finds = 4 + rich.Finds.Pack().Length, gifts = finds + 4 + rich.Gifts.Pack().Length, owed = gifts + 4 + rich.Owed.Pack().Length;
            foreach (int behind in new[] { finds, gifts, owed })
                Damaged(start.Concat(end.Select((one, i) => i == behind - 1 ? (byte)(one ^ 1) : one)), $"the record before {behind}");
        }

        // The World's file

        [Test]
        public void WhatEachHasFoundIsInTheWorldsFile()
        {
            SavedWorld world = World();
            var chest = new Spot(7, 1);
            Chest reeds = world.Finds.Open(Reed, chest, () => new Loot(), out _);
            reeds.Put(4, new Stack(Iron, 6));
            world.Finds.TakeOnce(Reed, new Spot(39, 34));
            byte[] file = FileOf(world);

            SavedWorld opened = OpenWorld(file);

            Assert.IsTrue(opened.Finds.HasOpened(Reed, chest));
            Assert.AreEqual(new Stack(Iron, 6), opened.Finds.Open(Reed, chest, null, out _)[4]);
            Assert.IsTrue(opened.Finds.HasTaken(Reed, new Spot(39, 34)));
            Assert.IsFalse(opened.Finds.HasOpened(Harbour, chest));

            byte[] noLamps = Part(new LastLamps().Pack()).Concat(new byte[3]).Concat(SavedBossesTests.NoneYet).ToArray(), nothingLoose = Part(new LooseItems().Pack()), end = Part(world.Finds.Pack()).Concat(nothingLoose).ToArray();
            byte[] start = file.Take(file.Length - 4 - noLamps.Length - end.Length).ToArray();
            Assert.AreEqual(file, Closed(start.Concat(end).Concat(noLamps).ToArray()), "This is how it is written.");
            Assert.AreEqual(new WorldFinds().Pack(), OpenWorld(OfVersion(3, start)).Finds.Pack(), "An older World has none.");
            void Damaged(byte[] finds, string what) => Assert.AreEqual(SaveRefusal.Damaged,
                Assert.Throws<SaveRefusedException>(() => OpenWorld(OfVersion(4, start.Concat(finds))), what).Why, what);
            Damaged(new byte[0], "none in version 4");
            int last = end.Length - nothingLoose.Length - 1;
            Damaged(end.Select((one, i) => i == last ? (byte)(one ^ 1) : one).ToArray(), "a wrong check number");
        }

        [TestCase(40, 1)]
        [TestCase(1, 35)]
        [TestCase(-1, 1)]
        [TestCase(1, -1)]
        public void NobodyHasFoundAnythingOutsideTheWorld(int x, int y)
        {
            foreach (bool isChest in new[] { true, false })
            {
                SavedWorld world = World();
                if (isChest)
                    world.Finds.Open(Reed, new Spot(x, y), () => new Loot(), out _);
                else
                    world.Finds.TakeOnce(Reed, new Spot(x, y));
                Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => OpenWorld(FileOf(world))).Why);
            }
        }

        // Which copy counts

        /// <summary>
        /// The Guest was in the World. Its file is of one moment and the Guest's own file of a later one. Then the Host's PC
        /// crashed.
        /// </summary>
        private static (SavedWorld World, SavedCharacter Guest) AfterACrash(SavedCharacter guest, Action<SavedCharacter> beforeTheWorldIsSaved,
            Action<SavedCharacter> beforeTheGuestSaves)
        {
            SavedWorld world = World();
            SavedCharacter visitor = SavedCharacter.Visitor(guest.Pack());
            var visit = Guid.NewGuid();
            world.Visits.Enter(visitor, visit);
            guest.StartVisit(visit, visitor.Pack());
            beforeTheWorldIsSaved(visitor);
            byte[] file = FileOf(world);
            guest.VisitIsSaved(visit);
            beforeTheGuestSaves(visitor);
            guest.Follow(visitor.Pack());
            return (OpenWorld(file), OpenCharacter(FileOf(guest)));
        }

        /// <summary>The Guest comes back into the World, straight or from another one, and this is how they are then.</summary>
        private static SavedCharacter ComesBack(SavedWorld world, SavedCharacter guest, bool wasElsewhere)
        {
            if (wasElsewhere)
            {
                SavedWorld own = World(Reed);
                own.Visits.Enter(guest, Guid.NewGuid());
                var saves = new Saves(new PretendDisk());
                saves.Save(guest, own, Evening);
                own.Visits.Leave(guest.Id);
                saves.Save(guest, own, Evening);
            }
            SavedCharacter visitor = SavedCharacter.Visitor(guest.Pack());
            var visit = Guid.NewGuid();
            Assert.AreEqual(wasElsewhere ? Entered.AsBrought : Entered.AsKept, world.Visits.Enter(visitor, visit));
            guest.StartVisit(visit, visitor.Pack());
            Assert.AreEqual(Text(visitor), Text(guest), "Both PCs know the same.");
            return visitor;
        }

        private static void Steal(SavedCharacter from)
        {
            int place = Enumerable.Range(1, Bag.Places - 1).First(i => from.Bag[i].Kind == Iron);
            Stack there = from.Bag[place];
            from.Bag.Put(place, new Stack(there.Thing, there.Count - 3));
            from.Owed.Add(new Stack(there.Thing, 3));
            from.Coins -= 30;
            from.Owed.AddCoins(30);
        }

        // A thief takes 3 iron and 30 coins, and is beaten later. The Host's file and the Guest's own are of any two moments.
        [Test]
        public void WhatAThiefHeldIsThereExactlyOnceWhicheverCopyCounts([Values] bool worldKnowsTheTheft, [Values] bool worldKnowsTheEnd,
            [Values] bool wasElsewhere)
        {
            SavedCharacter guest = Character(20);
            guest.Coins = 100;
            void Beaten(SavedCharacter visitor) => Assert.IsTrue(visitor.TakeOwed());

            (SavedWorld world, SavedCharacter home) = AfterACrash(guest,
                visitor =>
                {
                    if (worldKnowsTheTheft)
                        Steal(visitor);
                    if (worldKnowsTheTheft && worldKnowsTheEnd)
                        Beaten(visitor);
                },
                visitor =>
                {
                    if (!worldKnowsTheTheft)
                        Steal(visitor);
                    else if (!worldKnowsTheEnd)
                        Beaten(visitor);
                    if (!worldKnowsTheTheft && worldKnowsTheEnd)
                        Beaten(visitor);
                });
            SavedCharacter back = ComesBack(world, home, wasElsewhere);

            Assert.AreEqual((20, 100, true), (back.Bag.CountOf(Iron), back.Coins, back.Owed.IsNothing));
        }

        [Test]
        public void BadLuckCoinsAndGiftsGoByTheCopyThatCounts([Values] bool wasElsewhere)
        {
            void Miss(SavedCharacter visitor, int times)
            {
                for (; times > 0; times--)
                    visitor.Finds.BadLuck.Happens(Odds.SecondThing, Counter.ChestSpecial, new Rolls(below => below - 1), 0);
            }
            (SavedWorld world, SavedCharacter guest) = AfterACrash(Character(),
                visitor =>
                {
                    visitor.Coins = 10;
                    Miss(visitor, 2);
                },
                visitor =>
                {
                    visitor.Coins = 25;
                    Miss(visitor, 1);
                    visitor.Gifts.Offer(Both, kind => Has(visitor, kind));
                    visitor.Bag.Add(new Stack(visitor.Gifts.Choose(Note), 1));
                });

            SavedCharacter back = ComesBack(world, guest, wasElsewhere);

            Assert.AreEqual(wasElsewhere ? (25, 3, 1, true) : (10, 2, 0, false),
                (back.Coins, back.Finds.BadLuck.Misses(Counter.ChestSpecial), back.Gifts.Given.Count, Has(back, Note)),
                "The weapon and the note of it are never apart.");
        }

        [Test]
        public void SpareFlamesAreJoinedFromBothCopiesAndNoneCountsTwice([Values] bool wasElsewhere)
        {
            var guest = Character();
            guest.Finds.TakeFlame(Reed, new Spot(1, 1));
            (SavedWorld world, SavedCharacter home) = AfterACrash(guest,
                visitor => visitor.Finds.TakeFlame(Harbour, new Spot(1, 1)),
                visitor => visitor.Finds.TakeFlame(Harbour, new Spot(2, 1)));
            // The World knows one that the file does not: the Host's PC wrote, and the Guest's never heard.
            SavedCharacter older = Character();
            older.Finds.TakeFlame(Harbour, new Spot(2, 1));
            older.Finds.TakeFlame(Harbour, new Spot(3, 1));
            home.Finds.Unpack(older.Finds.Pack());

            SavedCharacter back = ComesBack(world, home, wasElsewhere);

            Assert.AreEqual((4, 180), (back.Finds.Flames, back.Finds.Health));
            Assert.IsTrue(back.Finds.HasTaken(Reed, new Spot(1, 1)));
            foreach (int x in new[] { 1, 2, 3 })
                Assert.IsTrue(back.Finds.HasTaken(Harbour, new Spot(x, 1)), x.ToString());
        }

        [Test]
        public void BothCopiesTogetherHaveTenFlamesAtTheMost()
        {
            (SavedWorld world, SavedCharacter guest) = AfterACrash(Character(),
                visitor =>
                {
                    for (int x = 0; x < 9; x++)
                        visitor.Finds.TakeFlame(Harbour, new Spot(x, 1));
                }, visitor => { });
            SavedCharacter other = Character();
            for (int x = 0; x < 8; x++)
                other.Finds.TakeFlame(Reed, new Spot(x, 1));
            guest.Finds.Unpack(other.Finds.Pack());

            SavedCharacter back = ComesBack(world, guest, false);

            Assert.AreEqual((10, 300), (back.Finds.Flames, back.Finds.Health));
            Assert.AreEqual(10, SavedCharacter.Visitor(back.Pack()).Finds.Flames, "and it can be saved");
        }

        // Cards nobody chose from

        [Test]
        public void OpenCardsGiveExactlyOneWeaponAfterACrash([Values] bool worldKnowsTheWin, [Values] bool wasElsewhere)
        {
            void Win(SavedCharacter visitor) => visitor.Gifts.Offer(Both, kind => Has(visitor, kind));
            (SavedWorld world, SavedCharacter guest) = AfterACrash(Character(),
                visitor =>
                {
                    if (worldKnowsTheWin)
                        Win(visitor);
                },
                visitor =>
                {
                    if (!worldKnowsTheWin)
                        Win(visitor);
                });

            SavedCharacter back = ComesBack(world, guest, wasElsewhere);

            bool won = worldKnowsTheWin || wasElsewhere;
            Assert.IsEmpty(back.Gifts.Cards);
            Assert.AreEqual((won ? 1 : 0, 0), (back.Bag.CountOf(Bow), back.Bag.CountOf(Note)), "the first card");
            CollectionAssert.AreEqual(won ? new[] { Bow } : new ItemKind[0], back.Gifts.Given);
        }

        [Test]
        public void WhoLeavesWithoutChoosingGetsTheFirstCardTheyDoNotHave()
        {
            SavedWorld world = World();
            SavedCharacter reed = Character();
            world.Visits.Enter(reed, Guid.NewGuid());
            reed.Gifts.Offer(Both, kind => false);
            reed.Bag.Add(new Stack(Bow, 1));

            world.Visits.Leave(Reed);

            Assert.IsEmpty(reed.Gifts.Cards);
            Assert.AreEqual((1, 1), (reed.Bag.CountOf(Bow), reed.Bag.CountOf(Note)));
            SavedCharacter kept = Character();
            // Never saved, so its file knows of no visit, as before the first one.
            Assert.AreEqual(Entered.AsKept, world.Visits.Enter(kept, Guid.NewGuid()));
            Assert.AreEqual((1, 1), (kept.Bag.CountOf(Bow), kept.Bag.CountOf(Note)), "The World keeps them as they left.");
        }

        [Test]
        public void AWeaponWithoutRoomInTheBagIsOwed()
        {
            SavedWorld world = World();
            SavedCharacter reed = Character();
            world.Visits.Enter(reed, Guid.NewGuid());
            Fill(reed.Bag);
            reed.Gifts.Offer(Both, kind => false);

            world.Visits.Leave(Reed);

            Assert.AreEqual(new Stack(Bow, 1), reed.Owed.Things.Single());
            CollectionAssert.AreEqual(new[] { Bow }, reed.Gifts.Given);
            SavedCharacter back = Character();
            world.Visits.Enter(back, Guid.NewGuid());
            Assert.AreEqual(new Stack(Bow, 1), back.Owed.Things.Single(), "still no room");
            back.Bag.Put(30, default);
            Assert.IsTrue(back.TakeOwed());
            Assert.AreEqual(1, back.Bag.CountOf(Bow));
        }

        [Test]
        public void AWeaponThatIsOwedIsNotGivenASecondTime()
        {
            SavedWorld world = World();
            SavedCharacter reed = Character();
            world.Visits.Enter(reed, Guid.NewGuid());
            Fill(reed.Bag);
            // Found somewhere, so no boss knows of it, and there was no room.
            reed.Owed.Add(new Stack(Bow, 1));
            Assert.AreEqual((true, false, true), (reed.Has(Bow), reed.Has(Note), reed.Has(ItemKind.Stone)));
            reed.Gifts.Offer(Both, kind => false);

            world.Visits.Leave(Reed);

            Assert.AreEqual(new[] { new Stack(Bow, 1), new Stack(Note, 1) }, reed.Owed.Things);
        }

        [Test]
        public void WhatIsOwedIsInTheBagOfWhoLeaves()
        {
            SavedWorld world = World();
            SavedCharacter reed = Character(20);
            reed.Coins = 30;
            world.Visits.Enter(reed, Guid.NewGuid());
            Steal(reed);

            world.Visits.Leave(Reed);

            Assert.AreEqual((20, 30, true), (reed.Bag.CountOf(Iron), reed.Coins, reed.Owed.IsNothing));
        }

        // Files written by version 4, by a GitHub run. Never make them again: they stand for what players already have.
        private const string FourthCharacter = "TE5UTgIEAgB5Zp58JXTeQJRL4H/B+QrnAQAAAAAAAAAAFKuu/GHfCARSZWVkAAAAAAAAAADeAQAAQgIvAQDnAwEAAQAAAAIA5wMBAAEAAAADAOcDAQABAAAABADnAwEAAQAAAAUA5wMBAAEAAAAGAOcDAQABAAAABwDnAwEAAQAAAAgACAAQAAIAAAAJAOcDAQABAAAACgDnAwEAAQAAAAsA5wMBAAEAAAAMAOcDAQABAAAADQDnAwEAAQAAAA4A5wMBAAEAAAAPAOcDAQABAAAAEADnAwEAAQAAABEA5wMBAAEAAAASAOcDAQABAAAAEwDnAwEAAQAAABQA5wMBAAEAAAAVAOcDAQABAAAAFgDnAwEAAQAAABcA5wMBAAEAAAAYAOcDAQABAAAAGQDnAwEAAQAAABoA5wMBAAEAAAAbAOcDAQABAAAAHADnAwEAAQAAAB0A5wMBAAEAAAAeAOcDAQABAAAAHwDnAwEAAQAAACAA5wMBAAEAAAAhAOcDAQABAAAAIgDnAwEAAQAAACMA5wMBAAEAAAAkAOcDAQABAAAAJQDnAwEAAQAAACYA5wMBAAEAAAAnAOcDAQABAAAAKADnAwEAAQAAACkA5wMBAAEAAAAqAOcDAQABAAAAKwDnAwEAAQAAACwA5wMBAAEAAAAtAOcDAQABAAAALgDnAwEAAQAAAC8A5wMBAAEAAAAAjICvB1utjw/L2Z9GoWVwhncolQ4wAAAASAENAAAATQEBAAIAAAEAIXVPnAFbrY8Py9mfRqFlcIZ3KJUOLAEAAFoAAAAHr1c0DgAAAEcBAjUANgABGgDHpAcTHgAAAFMBBQAAAAIAAAABADYAAgAAAAMAEAACAAAACuKlpPYEAABPZJst";
        private const string FourthWorld = "TE5UTgEEAgBbrY8Py9mfRqFlcIZ3KJUOAQAAAAAAAAAAFKuu/GHfCAtPbGQgSGFyYm91cgAAAAAAAAAAKAAjAE0AAAABKAAjAAAAAABiGAWjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCgA27EAAAaM6sYmUAAAABKAAjAAEAAABigAJGHAAqzYBDmnFUHhICo+GDPQQgocMwmn6wB8+gyT+weBqlR0NgNARGQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQEABs+IQAAdFYR0lMAAAABKAAjAAAAAQBioDFgHAWjITAaAoM2BGic/UeNHw2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQAGwAQwAAp9e6F14AAAABKAAjAAEAAQBigAJGHAAqzYBDmpGQPC59o+KjITAaAgMfArD8O0qPhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAgANvxCAAAQ6CrRAQBbrY8Py9mfRqFlcIZ3KJUOAAAAAAAAAAAAAAAAAAAAAJcCAABMTlROAgQCAHlmnnwldN5AlEvgf8H5CucAAAAAAAAAAAAAAAAAAAAABFJlZWQAAAAAAAAAAN4BAABCAi8BAOcDAQABAAAAAgDnAwEAAQAAAAMA5wMBAAEAAAAEAOcDAQABAAAABQDnAwEAAQAAAAYA5wMBAAEAAAAHAOcDAQABAAAACAAIABAAAgAAAAkA5wMBAAEAAAAKAOcDAQABAAAACwDnAwEAAQAAAAwA5wMBAAEAAAANAOcDAQABAAAADgDnAwEAAQAAAA8A5wMBAAEAAAAQAOcDAQABAAAAEQDnAwEAAQAAABIA5wMBAAEAAAATAOcDAQABAAAAFADnAwEAAQAAABUA5wMBAAEAAAAWAOcDAQABAAAAFwDnAwEAAQAAABgA5wMBAAEAAAAZAOcDAQABAAAAGgDnAwEAAQAAABsA5wMBAAEAAAAcAOcDAQABAAAAHQDnAwEAAQAAAB4A5wMBAAEAAAAfAOcDAQABAAAAIADnAwEAAQAAACEA5wMBAAEAAAAiAOcDAQABAAAAIwDnAwEAAQAAACQA5wMBAAEAAAAlAOcDAQABAAAAJgDnAwEAAQAAACcA5wMBAAEAAAAoAOcDAQABAAAAKQDnAwEAAQAAACoA5wMBAAEAAAArAOcDAQABAAAALADnAwEAAQAAAC0A5wMBAAEAAAAuAOcDAQABAAAALwDnAwEAAQAAAACMgK8HW62PD8vZn0ahZXCGdyiVDjAAAABIAQ0AAABNAQEAAgAAAQAhdU+cAVutjw/L2Z9GoWVwhncolQ4sAQAAWgAAAAevVzQOAAAARwECNQA2AAEaAMekBxMeAAAAUwEFAAAAAgAAAAEANgACAAAAAwAQAAIAAAAK4qWk9gQAAK9J83kAAAAAAAAAUwAAAEYBAQAAAHlmnnwldN5AlEvgf8H5CucMAAAABwAAABEAAABDAQABBAYAEAACAAAAGihOdwEAAAB5Zp58JXTeQJRL4H/B+QrnJwAAACIAAADnsu0rGgAAAEwBAQAAAAcAEAACAAAAFAAAAAMAAADdn13lSX8m3Q==";

        /// <summary>What is in those files. Reed has been in the World with a full bag, so that they are still owed things.</summary>
        private static (SavedCharacter, SavedWorld) Fourth()
        {
            SavedWorld world = World();
            SavedCharacter reed = Rich();
            Fill(reed.Bag);
            world.Finds.Open(Reed, new Spot(12, 7), () => new Loot(), out _).Put(4, new Stack(Iron, 6));
            world.Finds.TakeOnce(Reed, new Spot(39, 34));
            world.Loose.Add(new Stack(Iron, 7), new Spot(20, 3));
            world.Visits.Enter(reed, Harbour);
            // A boss has just fallen, and a thief holds something.
            reed.Gifts.Offer(new[] { Bow }, kind => false);
            reed.Owed.Add(new Stack(Iron, 3));
            reed.Owed.AddCoins(5);
            return (reed, world);
        }

        [Test]
        public void FilesOfTheFourthVersionStillOpen()
        {
            (SavedCharacter reed, SavedWorld world) = Fourth();

            SavedCharacter opened = OpenCharacter(Convert.FromBase64String(FourthCharacter));
            SavedWorld openedWorld = OpenWorld(Convert.FromBase64String(FourthWorld));

            Assert.AreEqual(Text(reed), Text(opened));
            Assert.AreEqual((1, 2, 5), (opened.Gifts.Cards.Count, opened.Owed.Things.Count, opened.Owed.Coins));
            Assert.IsTrue(opened.Finds.HasTaken(Harbour, new Spot(300, 90)));
            Assert.AreEqual(world.Finds.Pack(), openedWorld.Finds.Pack());
            LandFactsTests.AssertIsAllSunkCity(openedWorld.World);
            Assert.AreEqual(new Stack(Iron, 6), openedWorld.Finds.Open(Reed, new Spot(12, 7), null, out _)[4]);
            Assert.AreEqual((new Stack(Iron, 7), new Spot(20, 3)), (openedWorld.Loose[1], openedWorld.Loose.At(1)));
            opened.Coins = 0;
            Assert.AreEqual(Entered.AsKept, openedWorld.Visits.Enter(opened, Guid.NewGuid()));
            Assert.AreEqual(1275, opened.Coins, "as the World kept them, and what was owed");
        }

        // On the Guest's PC

        [Test]
        public void AGuestFollowsOnlyTheirOwnCharacterAndAVisitorNobody()
        {
            SavedCharacter guest = Character(), rich = Rich(), other = new SavedCharacter(Harbour, "Wren", new Bag());

            guest.Follow(rich.Pack());

            Assert.AreEqual(Text(rich), Text(guest));
            Assert.Throws<ArgumentException>(() => guest.Follow(other.Pack()));
            Assert.Throws<SaveRefusedException>(() => guest.Follow(new byte[50]));
            Assert.AreEqual(Text(rich), Text(guest));
            SavedCharacter visitor = SavedCharacter.Visitor(guest.Pack());
            Assert.Throws<InvalidOperationException>(() => visitor.Follow(rich.Pack()));
        }
    }
}
