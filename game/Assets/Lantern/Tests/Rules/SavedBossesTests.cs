using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// What lasts of the bosses in a World's file (#74), and its hour. A fight is not saved, but the ground it was on is as it
    /// was when the boss woke, whenever the game ended.
    /// </summary>
    public sealed class SavedBossesTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 25, 20, 30, 0, DateTimeKind.Utc);
        private static readonly Guid Harbour = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");
        private static readonly string Name = Harbour.ToString("N") + ".world";
        private const int Newer = 9;

        // Nothing was bought, there is no trap, nobody has been anywhere, no Night has come yet, no chest is named, and nobody has a bed.
        private static readonly byte[] NothingBought = Part(new WorldShop().Pack()).Concat(Part(new WorldTraps().Pack()))
            .Concat(Part(new WorldQuests().Pack())).Concat(Part(new WorldBeen().Pack())).Concat(Part(new WorldNight().Pack()))
            .Concat(Part(new NamedChests().Pack())).Concat(Part(new OwnBeds().Pack())).ToArray();

        // Nobody lives in a room, and the World has no Resident find.
        private static readonly byte[] NoRooms = Part(new SavedWorld(Harbour, "Old Harbour", new World(40, 35)).Rooms.Pack())
            .Concat(Part(new WorldResidents().Pack())).Concat(new byte[4]).Concat(NothingBought).ToArray(); // No personal chests.

        /// <summary>How a World's file ends in its first hour when no boss has lost, before the check number.</summary>
        internal static readonly byte[] NoneYet = new byte[8].Concat(Part(new WorldBosses(new WorldClock()).Pack())).Concat(new byte[4]).Concat(NoRooms).ToArray();

        // Columns 5 to 14, rows 5 to 14. The highest Blocks are in row 9.
        private static readonly Area Place = new Area(5, 5, 10, 10), Elsewhere = new Area(20, 5, 10, 10);

        private SavedWorld saved;

        [SetUp]
        public void AFlatWorld()
        {
            var world = new World(40, 35);
            for (int x = 0; x < 40; x++)
                for (int y = 0; y < 10; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Silt, wall: WallKind.Stone);
            saved = new SavedWorld(Harbour, "Old Harbour", world);
        }

        private static byte[] FileOf(SavedWorld world)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            return disk.Files[Name];
        }

        /// <summary>The file without its number, its time and its check number.</summary>
        private static byte[] BodyOf(SavedWorld world) => BodyOf(FileOf(world));

        private static byte[] BodyOf(byte[] file) => file.Skip(40).SkipLast(4).ToArray();

        private static SavedWorld Open(byte[] file) =>
            new Saves(new PretendDisk(new Dictionary<string, byte[]> { [Name] = file })).OpenWorld(Harbour).It;

        private static IEnumerable<byte> Part(byte[] record) => BitConverter.GetBytes(record.Length).Concat(record);

        private static byte[] Closed(IEnumerable<byte> bytes)
        {
            uint number = 2166136261;
            foreach (byte one in bytes)
                number = unchecked((number ^ one) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        private static byte[] Two(int number) => BitConverter.GetBytes((ushort)number);

        // ---- What lasts

        [Test]
        public void ItsFirstWinInAWorldIsItsFirstOnlyOnceAndLeavesSomethingOnce()
        {
            WorldBosses bosses = saved.Bosses;
            Assert.AreEqual((false, (long?)null, false), (bosses.WasBeaten(Uncle.Number), bosses.BeatenOn(Uncle.Number), bosses.IsStillToLeave(Uncle.Number)));
            Assert.Throws<InvalidOperationException>(() => bosses.HasLeft(Uncle.Number), "Nobody has beaten him.");
            saved.Clock.Passes(2 * WorldClock.DayLasts);

            Assert.IsTrue(bosses.IsBeaten(Uncle.Number));
            Assert.AreEqual((true, (long?)2, true), (bosses.WasBeaten(Uncle.Number), bosses.BeatenOn(Uncle.Number), bosses.IsStillToLeave(Uncle.Number)));
            Assert.IsFalse(bosses.WasBeaten(Hush.Number), "Each for itself.");
            saved.Clock.Passes(WorldClock.DayLasts);
            Assert.IsFalse(bosses.IsBeaten(Uncle.Number));
            Assert.AreEqual(((long?)3, true), (bosses.BeatenOn(Uncle.Number), bosses.IsStillToLeave(Uncle.Number)));

            bosses.HasLeft(Uncle.Number);
            Assert.IsFalse(bosses.IsStillToLeave(Uncle.Number));
            Assert.IsFalse(bosses.IsBeaten(Uncle.Number));
            Assert.IsFalse(bosses.IsStillToLeave(Uncle.Number), "Never again.");
            Assert.Throws<InvalidOperationException>(() => bosses.HasLeft(Uncle.Number));
            foreach (int wrong in new[] { -1, 65536 })
                Assert.Throws<ArgumentOutOfRangeException>(() => bosses.IsBeaten(wrong));
            Assert.IsTrue(bosses.IsBeaten(65535));
        }

        [Test]
        public void TheHourAndWhoWasBeatenComeBackWithTheWorld()
        {
            saved.Clock.Passes(4.7 * WorldClock.DayLasts);
            saved.Bosses.IsBeaten(Uncle.Number);
            saved.Clock.Passes(1.6 * WorldClock.DayLasts);
            saved.Bosses.IsBeaten(Hush.Number);
            saved.Bosses.HasLeft(Hush.Number);

            SavedWorld opened = Open(FileOf(saved));

            Assert.AreEqual(saved.Clock.Time, opened.Clock.Time);
            Assert.AreEqual(((long?)4, (long?)6), (opened.Bosses.BeatenOn(Uncle.Number), opened.Bosses.BeatenOn(Hush.Number)));
            Assert.AreEqual((true, false), (opened.Bosses.IsStillToLeave(Uncle.Number), opened.Bosses.IsStillToLeave(Hush.Number)));
            Assert.AreEqual(BodyOf(saved), BodyOf(opened));
            Assert.IsFalse(opened.Bosses.IsBeaten(Uncle.Number), "not his first win");
        }

        private static readonly UncleGreen Green = new UncleGreen(new Area(1, 10, 38, 18), 9);

        private static UnclePond Fed(SavedWorld world, params ItemKind[] things)
        {
            var pond = new UnclePond(world, Green);
            foreach (ItemKind kind in things)
            {
                var bag = new Bag();
                bag.Put(1, new Stack(kind, 1));
                world.Loose.Throw(bag, 1, bag[1].Thing, 1, 1, 0, new Spot(Green.Bed.X + 3, Green.Bed.Y));
                pond.Eats();
            }
            return pond;
        }

        [Test]
        public void WhatHeHasEatenTodayIsSaved()
        {
            saved.Clock.Passes(3 * WorldClock.DayLasts + 1);
            Fed(saved, ItemKind.Honey, ItemKind.Stone);

            SavedWorld opened = Open(FileOf(saved));
            Assert.AreEqual(2, new UnclePond(opened, Green).EyesOpen);
            Assert.AreEqual(2, Fed(opened, ItemKind.Honey).EyesOpen, "He has had that today.");
            Assert.AreEqual((0, true), (Fed(opened, ItemKind.Jelly).EyesOpen, Fed(opened).IsFed));

            // Fed he stays, on any later day.
            opened.Clock.Passes(5 * WorldClock.DayLasts);
            opened = Open(FileOf(opened));
            UnclePond pond = Fed(opened);
            Assert.IsTrue(pond.IsFed);
            Assert.IsTrue(pond.IsBeaten());
            opened = Open(FileOf(opened));
            Assert.AreEqual((false, 0), (Fed(opened, ItemKind.Honey).IsFed, Fed(opened).EyesOpen), "Beaten today.");
            opened.Clock.Passes(WorldClock.DayLasts);
            Assert.AreEqual(2, Fed(opened, ItemKind.Stone).EyesOpen, "The honey still lay in his pond.");

            SavedWorld late = Open(FileOf(saved));
            late.Clock.Passes(WorldClock.DayLasts);
            var again = new UnclePond(late, Green);
            again.Eats();
            Assert.AreEqual(0, again.EyesOpen, "A new Bright.");
        }

        [Test]
        public void AnOlderWorldBeginsWithItsFirstBrightAndNobodyIsBeaten()
        {
            saved.Clock.Passes(5000);
            saved.Bosses.IsBeaten(Uncle.Number);
            Fight(HostOf(saved), Uncle.Number, Place);
            Dig(saved, 8, 9);
            byte[] sixth = FileOf(saved);
            // How many have something to stand there. Of the ground: how many bosses, which, how many Spots, and one of 12 bytes.
            sixth = sixth.SkipLast(4 + NoRooms.Length + 2 + 2 + 2 + 4 + 12 + 4 + saved.Bosses.Pack().Length + 8).ToArray();
            sixth[5] = 6;

            foreach (SavedWorld opened in new[] { Open(Closed(sixth)), Open(Convert.FromBase64String(LandFactsTests.SixthWorld)) })
            {
                Assert.AreEqual(NoneYet, EndOf(opened));
                Assert.AreEqual((0d, false), (opened.Clock.Time, opened.Bosses.WasBeaten(Uncle.Number)));
                Assert.IsEmpty(opened.Bosses.Grounds);
            }
        }

        private static byte[] EndOf(SavedWorld world) => BodyOf(world).TakeLast(NoneYet.Length).ToArray();

        // ---- Bytes that Pack does not write

        private static byte[] Boss(int number, long day, int hasLeft, params byte[] own) =>
            Two(number).Concat(BitConverter.GetBytes(day)).Append((byte)hasLeft).Concat(Part(own)).ToArray();

        private static byte[] Record(char mark, int count, params byte[][] bosses) =>
            Closed(new[] { (byte)mark, (byte)1 }.Concat(Two(count)).Concat(bosses.SelectMany(boss => boss)));

        private static byte[] Meals(long day, int isFed, int count, params ItemKind[] things) =>
            BitConverter.GetBytes(day).Append((byte)isFed).Append((byte)count).Concat(things.SelectMany(kind => Two((int)kind))).ToArray();

        // As the save rules say: a newer game may add a boss without a new version.
        [Test]
        public void ABossThisGameDoesNotKnowStaysInTheFileAsItIs()
        {
            saved.Clock.Passes(3 * WorldClock.DayLasts);
            byte[] newer = Boss(Newer, 2, 1, 7, 0, 255), nothingYet = Boss(Newer + 1, -1, 0, 1);
            saved.Bosses.Unpack(Record('V', 2, newer, nothingYet));

            SavedWorld opened = Open(FileOf(saved));
            Assert.IsTrue(opened.Bosses.WasBeaten(Newer));
            opened.Bosses.IsBeaten(Hush.Number);
            Fed(opened, ItemKind.Honey);

            Assert.AreEqual(Record('V', 4, Boss(Hush.Number, 3, 0), Boss(Uncle.Number, -1, 0, Meals(3, 0, 1, ItemKind.Honey)), newer, nothingYet), opened.Bosses.Pack());
        }

        [Test]
        public void WhatPackDoesNotWriteIsRefusedAndChangesNothing()
        {
            saved.Clock.Passes(3 * WorldClock.DayLasts);
            Fed(saved, ItemKind.Honey, ItemKind.Stone);
            saved.Bosses.IsBeaten(Hush.Number);
            byte[] before = saved.Bosses.Pack();
            Assert.AreEqual(Record('V', 2, Boss(Hush.Number, 3, 0), Boss(Uncle.Number, -1, 0,
                Meals(3, 0, 2, new[] { ItemKind.Honey, ItemKind.Stone }.OrderBy(kind => kind).ToArray()))), before, "This is how it is written.");

            void Refused(byte[] bytes, string what)
            {
                Assert.Throws<InvalidDataException>(() => saved.Bosses.Unpack(bytes), what);
                Assert.AreEqual(before, saved.Bosses.Pack(), what);
            }
            Refused(new byte[0], "nothing at all");
            Refused(before.SkipLast(1).Append((byte)(before[^1] ^ 1)).ToArray(), "a wrong check number");
            Refused(Record('W', 0), "another record");
            Refused(Record('V', 2, Boss(1, 0, 0)), "one too few");
            Refused(Record('V', 0, Boss(1, 0, 0)), "one too many");
            Refused(Record('V', 2, Boss(1, 0, 0), Boss(1, 0, 0)), "somebody twice");
            Refused(Record('V', 2, Boss(3, 0, 0), Boss(1, 0, 0)), "not in order");
            Refused(Record('V', 1, Boss(1, 4, 0)), "beaten tomorrow");
            Refused(Record('V', 1, Boss(1, -2, 0)), "beaten before the World began");
            Refused(Record('V', 1, Boss(1, 0, 2)), "neither yes nor no");
            Refused(Record('V', 1, Boss(1, -1, 1)), "it left something and was never beaten");
            Refused(Record('V', 1, Two(1).Concat(BitConverter.GetBytes(0L)).Append((byte)0).Concat(BitConverter.GetBytes(int.MaxValue)).ToArray()), "a part longer than all");

            void NeverAte(byte[] meals, string what) => Refused(Record('V', 1, Boss(Uncle.Number, 0, 0, meals)), what);
            NeverAte(new byte[0], "nothing about what he ate");
            NeverAte(Meals(4, 0, 0), "he ate tomorrow");
            NeverAte(Meals(-1, 0, 0), "he ate before the World began");
            NeverAte(Meals(0, 2, 0), "neither fed nor not");
            NeverAte(Meals(0, 1, 1, ItemKind.Honey), "fed, and not all of it eaten");
            NeverAte(Meals(0, 0, 2, ItemKind.Honey), "one thing too few");
            NeverAte(Meals(0, 0, 0, ItemKind.Honey), "one thing too many");
            NeverAte(Meals(0, 0, 2, ItemKind.Honey, ItemKind.Honey), "the same thing twice");
            NeverAte(Meals(0, 0, 1, ItemKind.None), "nothing eaten");
            NeverAte(Meals(0, 0, 1, (ItemKind)60000), "what no game knows");
            NeverAte(Meals(0, 0, 3, ItemKind.Honey, ItemKind.Stone, ItemKind.Jelly), "three, and he still sleeps");
            saved.Bosses.Unpack(Record('V', 1, Boss(Uncle.Number, 3, 1, Meals(3, 1, 0))));
        }

        private static byte[] Ground(int boss, int count, params byte[][] spots) =>
            Two(boss).Concat(BitConverter.GetBytes(count)).Concat(spots.SelectMany(spot => spot)).ToArray();

        private static byte[] Was(int x, int y, int kind = (int)BlockKind.Silt, int wall = 1, int shape = 0, int marks = 0,
            byte paint = 0, byte wallPaint = 0) =>
            Two(x).Concat(Two(y)).Concat(Two(kind)).Concat(Two(wall)).Append((byte)shape).Append((byte)marks)
                .Append(paint).Append(wallPaint).ToArray();

        [Test]
        public void ADamagedHourAndDamagedGroundAreRefused()
        {
            Dig(saved, 8, 9);
            byte[] start = FileOf(saved).SkipLast(4 + NoneYet.Length).ToArray(), nobody = Part(new WorldBosses(new WorldClock()).Pack()).ToArray();
            byte[] With(double time, int count, params byte[][] grounds) =>
                Closed(start.Concat(BitConverter.GetBytes(time)).Concat(nobody).Concat(Two(count)).Concat(grounds.SelectMany(ground => ground)).Concat(Two(0)).Concat(NoRooms));
            byte[] good = With(77.5, 2, Ground(Uncle.Number, 1, Was(8, 9, paint: 27, wallPaint: 13)), Ground(Newer, 1, Was(8, 9, (int)BlockKind.Brick, 0, 1, 11)));
            Assert.AreEqual(BodyOf(good), BodyOf(Open(good)), "This is how it is written.");
            Assert.AreEqual(77.5, Open(good).Clock.Time);

            void Damaged(byte[] file, string what) =>
                Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => Open(file), what).Why, what);
            foreach (double time in new[] { -1, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
                Damaged(With(time, 0), $"the hour {time}");
            Damaged(With(0, 1), "the ground of nobody");
            Damaged(With(0, 0, Ground(2, 0)), "more than it says");
            Damaged(With(0, 2, Ground(2, 1, Was(8, 9)), Ground(2, 1, Was(9, 9))), "the same boss twice");
            Damaged(With(0, 1, Ground(2, -1)), "fewer Spots than none");
            Damaged(With(0, 1, Ground(2, 2, Was(8, 9))), "one Spot too few");
            Damaged(With(0, 1, Ground(2, 0, Was(8, 9))), "one Spot too many");
            Damaged(With(0, 1, Ground(2, 2, Was(8, 9), Was(8, 9))), "a Spot twice");
            Damaged(With(0, 1, Ground(2, 1, Was(40, 9))), "beside the World");
            Damaged(With(0, 1, Ground(2, 1, Was(8, 35))), "above the World");
            Damaged(With(0, 1, Ground(2, 1, Was(8, 9, kind: 60000))), "an unknown Block");
            Damaged(With(0, 1, Ground(2, 1, Was(8, 9, wall: 60000))), "an unknown wall");
            Damaged(With(0, 1, Ground(2, 1, Was(8, 9, shape: 200))), "an unknown shape");
            Damaged(With(0, 1, Ground(2, 1, Was(8, 9, marks: 16))), "an unknown mark");
            Damaged(With(0, 1, Ground(2, 1, Was(8, 9, paint: 28))), "unknown front colour");
            Damaged(With(0, 1, Ground(2, 1, Was(8, 9, wallPaint: 32))), "a coating on the wall");

            byte[] forged = With(0, 1, Ground(2, int.MaxValue));
            long before = GC.GetAllocatedBytesForCurrentThread();
            Assert.Throws<SaveRefusedException>(() => Open(forged));
            Assert.Less(GC.GetAllocatedBytesForCurrentThread() - before, 5_000_000);
        }

        private static byte[] ToStand(int boss, int count, params byte[][] things) => Ground(boss, count, things);

        private static byte[] It(ItemKind kind, int x, int y) => Two((int)kind).Concat(Two(x)).Concat(Two(y)).ToArray();

        [Test]
        public void WhatIsToStandAgainIsReadWholeOrNotAtAll()
        {
            byte[] start = FileOf(saved).SkipLast(4 + NoRooms.Length + 2).ToArray();
            byte[] With(int count, params byte[][] bosses) => Closed(start.Concat(Two(count)).Concat(bosses.SelectMany(boss => boss)).Concat(NoRooms));
            byte[] good = With(2, ToStand(Uncle.Number, 2, It(ItemKind.Boat, 8, 10), It(ItemKind.AppleTree, 39, 34)), ToStand(Newer, 1, It(ItemKind.Chair, 0, 0)));
            Assert.AreEqual(BodyOf(good), BodyOf(Open(good)), "This is how it is written.");

            void Damaged(byte[] file, string what) =>
                Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => Open(file), what).Why, what);
            byte[] boat = It(ItemKind.Boat, 8, 10);
            Damaged(With(1), "things of nobody");
            Damaged(With(0, ToStand(2, 1, boat)), "more than it says");
            Damaged(With(2, ToStand(2, 1, boat), ToStand(2, 1, boat)), "the same boss twice");
            Damaged(With(1, ToStand(2, 0)), "a boss with nothing");
            Damaged(With(1, ToStand(2, -1)), "fewer than none");
            Damaged(With(1, ToStand(2, 2, boat)), "one too few");
            Damaged(With(1, ToStand(2, 1, boat, boat)), "one too many");
            Damaged(With(1, ToStand(2, int.MaxValue, boat)), "far too few");
            Damaged(With(1, ToStand(2, 1, It(ItemKind.Boat, 40, 10))), "beside the World");
            Damaged(With(1, ToStand(2, 1, It(ItemKind.Boat, 8, 35))), "above the World");
            foreach (ItemKind wrong in new[] { ItemKind.None, ItemKind.Honey, ItemKind.Timber, (ItemKind)60000 })
                Damaged(With(1, ToStand(2, 1, It(wrong, 8, 10))), $"{wrong} does not stand in a World");
        }

        // ---- The ground of a fight

        private static WorldHost HostOf(SavedWorld world) =>
            new WorldHost(world.World, world.Objects, world.Loose, world.Visits, lamps: world.Lamps, bosses: world.Bosses);

        private static void Fight(WorldHost host, int boss, Area place, params ItemKind[] swallows)
        {
            var sleeps = new BossState(boss, place, BossPhase.Waiting, 0, 1, 100, 0);
            host.SetBoss(sleeps);
            host.BossFightsOn(boss, place, swallows);
            host.SetBoss(sleeps.In(BossPhase.Fighting, 0));
        }

        private static void Dig(SavedWorld world, int x, int y) => world.World[new Spot(x, y)] = world.World[new Spot(x, y)].Dug();

        private static void Put(SavedWorld world, int x, int y, BlockKind kind = BlockKind.Timber) =>
            world.World[new Spot(x, y)] = world.World[new Spot(x, y)].Placed(kind);

        /// <summary>All objects of its Chunk.</summary>
        private void TakeAway(Spot spot) => saved.Objects.Unpack(Chunk.Of(spot), new WorldObjects(saved.World).Pack(Chunk.Of(spot)));

        private static BlockKind At(SavedWorld world, int x, int y) => world.World[new Spot(x, y)].Kind;

        private static byte[][] Blocks(SavedWorld world) => world.World.Chunks.Select(world.World.Pack).ToArray();

        private static string Lying(SavedWorld world) => string.Join("; ", world.Loose.Ids.Select(id => $"{world.Loose[id]} at {world.Loose.At(id)}"));

        [Test]
        public void AfterACrashInTheFightTheGroundIsAsItWasAndEveryThingIsThereOnce()
        {
            // From before: a hole, and a wall of Timber.
            Dig(saved, 6, 9);
            Put(saved, 12, 10);
            byte[][] before = Blocks(saved);
            Fight(HostOf(saved), Uncle.Number, Place);
            Dig(saved, 8, 9);
            Dig(saved, 8, 8);
            Dig(saved, 10, 9);
            Put(saved, 10, 9, BlockKind.Brick);
            Put(saved, 7, 10, BlockKind.Glass);
            byte[][] inTheFight = Blocks(saved);

            SavedWorld opened = Open(FileOf(saved));
            Assert.AreEqual(inTheFight, Blocks(opened), "To open it changes no Block.");
            Assert.IsEmpty(opened.Loose.Ids);
            Assert.AreEqual(BodyOf(saved), BodyOf(opened));

            HostOf(opened);
            Assert.AreEqual(before, Blocks(opened));
            CollectionAssert.AreEquivalent(new[] { new Stack(ItemKind.Brick, 1), new Stack(ItemKind.Glass, 1) }, opened.Loose.Ids.Select(id => opened.Loose[id]));
            Assert.IsTrue(opened.Bosses.Grounds.Values.All(ground => ground.IsWhole));

            string lying = Lying(opened);
            SavedWorld again = Open(FileOf(opened));
            HostOf(again);
            Assert.AreEqual((lying, NoneYet), (Lying(again), EndOf(again)));
            Assert.AreEqual(before, Blocks(again));
        }

        // The Saver copies one Chunk after the other. The place lies in two of them.
        [Test]
        public void WhatIsDugWhileTheFightIsSavedIsNotInTheFileInAnyPartOfIt()
        {
            byte[][] before = Blocks(saved);
            var disk = new PretendDisk();
            var wren = new SavedCharacter(Guid.NewGuid(), "Wren", new Bag());
            saved.Visits.Enter(wren, Guid.NewGuid());
            var saver = new Saver(new Saves(disk), wren, saved);
            WorldHost host = HostOf(saved);
            Fight(host, Uncle.Number, new Area(28, 5, 10, 10));
            foreach (int x in new[] { 31, 35 })
            {
                Dig(saved, x, 9);
                Put(saved, x, 10, BlockKind.Brick);
            }
            Saving saving = saver.Ask();
            saver.Continue(Evening, 1);
            Assert.Greater(saver.ChunksLeft, 0, "It is still being saved.");
            foreach (int x in new[] { 30, 36 })
            {
                Dig(saved, x, 9);
                Put(saved, x, 10, BlockKind.Glass);
            }
            Put(saved, 35, 9);
            // And it is over before the file is written.
            host.SetBoss(host.BossNow(Uncle.Number).Value.In(BossPhase.Beaten, 1));
            host.GroundGoesBackNow();
            Assert.AreEqual(before, Blocks(saved));
            saver.Finish(Evening);
            Assert.IsTrue(saving.IsOver);

            SavedWorld opened = Open(disk.Files[Name]);
            Assert.AreEqual((BlockKind.None, BlockKind.None, BlockKind.Silt, BlockKind.Silt), (At(opened, 31, 9), At(opened, 35, 9), At(opened, 30, 9), At(opened, 36, 9)));
            HostOf(opened);
            Assert.AreEqual(before, Blocks(opened));
            CollectionAssert.AreEqual(new[] { new Stack(ItemKind.Brick, 1), new Stack(ItemKind.Brick, 1) }, opened.Loose.Ids.Select(id => opened.Loose[id]));
        }

        [Test]
        public void ItIsTheSameHoweverOftenItIsSavedBeforeAnybodyPlays()
        {
            Fight(HostOf(saved), Uncle.Number, Place);
            Dig(saved, 8, 9);
            Put(saved, 9, 10);
            byte[] file = BodyOf(saved);
            for (int i = 0; i < 3; i++)
                Assert.AreEqual(file, BodyOf(saved = Open(FileOf(saved))));
        }

        // A Block that a player had put there and somebody dug lies loose or is in a bag.
        [Test]
        public void WhatWasBuiltBeforeAndDugInTheFightDoesNotComeBack()
        {
            Put(saved, 12, 10);
            Fight(HostOf(saved), Uncle.Number, Place);
            Dig(saved, 12, 10);
            saved.Loose.Add(new Stack(ItemKind.Timber, 1), new Spot(12, 10));

            SavedWorld opened = Open(FileOf(saved));
            HostOf(opened);

            Assert.AreEqual((BlockKind.None, 1), (At(opened, 12, 10), opened.Loose.Ids.Count()));
        }

        [Test]
        public void TwoSpotsInAnOlderFightUseSixBytesEachForTheBlock()
        {
            Dig(saved, 8, 9);
            Dig(saved, 9, 9);
            byte[] start = FileOf(saved).SkipLast(4 + 2 + 2 + NoRooms.Length).ToArray();
            start[5] = 12;
            byte[] rows = Ground(Uncle.Number, 2, Was(8, 9).Take(10).ToArray(),
                Was(9, 9, (int)BlockKind.Glass, (int)WallKind.FrozenSoil).Take(10).ToArray());
            SavedWorld opened = Open(Closed(start.Concat(Two(1)).Concat(rows).Concat(Two(0)).Concat(NoRooms.SkipLast(NothingBought.Length))));
            HostOf(opened);
            Assert.AreEqual(new Block(BlockKind.Silt, wall: WallKind.Stone), opened.World[new Spot(8, 9)]);
            Assert.AreEqual(new Block(BlockKind.Glass, wall: WallKind.FrozenSoil), opened.World[new Spot(9, 9)]);
        }

        [Test]
        public void ACrashRestoresThePaintOfBothSurfacesUnderTheBoss()
        {
            var at = new Spot(8, 9);
            Block before = saved.World[at].Painted(27).WallPainted(14);
            saved.World[at] = before;
            Fight(HostOf(saved), Uncle.Number, Place);
            saved.World[at] = default;
            SavedWorld opened = Open(FileOf(saved));
            HostOf(opened);
            Assert.AreEqual(before, opened.World[at]);
        }

        [Test]
        public void AfterACrashInTheFightTheBackWallsAreAsTheyWereToo()
        {
            Spot natural = new Spot(8, 9), built = new Spot(12, 12);
            Dig(saved, 8, 9);
            saved.World[natural] = saved.World[natural].WallPainted(27);
            WallKind was = saved.World[natural].Wall;
            Assert.AreNotEqual(WallKind.None, was);
            Fight(HostOf(saved), Uncle.Number, Place);
            // Nothing but the walls has changed.
            saved.World[natural] = saved.World[natural].Walled(WallKind.None);
            saved.World[built] = saved.World[built].Walled(WallKind.BuiltBrick);

            SavedWorld opened = Open(FileOf(saved));
            HostOf(opened);

            Assert.AreEqual((was, WallKind.None), (opened.World[natural].Wall, opened.World[built].Wall));
            Assert.AreEqual(27, opened.World[natural].WallPaint);
            int thing = opened.Loose.Ids.Single();
            Assert.AreEqual((ItemKind.BrickWall, 1, built), (opened.Loose[thing].Kind, opened.Loose[thing].Count, opened.Loose.At(thing)));
        }

        [Test]
        public void WhatLiesInAHoleComesUpAndAChestKeepsItOpenUntilItIsGone()
        {
            Fight(HostOf(saved), Uncle.Number, Place);
            foreach (int y in new[] { 7, 8, 9 })
                Dig(saved, 8, y);
            Dig(saved, 10, 9);
            var stands = new Spot(8, 8);
            saved.Objects.Put(new WorldObject(ItemKind.Chest, stands));
            saved.Loose.Add(new Stack(ItemKind.Honey, 1), new Spot(10, 9));

            // Saved and opened twice: it waits as long as it has to.
            for (int i = 0; i < 2; i++)
            {
                saved = Open(FileOf(saved));
                HostOf(saved);
                Assert.AreEqual((BlockKind.Silt, BlockKind.None, BlockKind.None, BlockKind.Silt), (At(saved, 8, 7), At(saved, 8, 8), At(saved, 8, 9), At(saved, 10, 9)));
                Assert.IsNotNull(saved.Objects[stands].Chest);
                Assert.AreEqual(new Spot(10, 10), saved.Loose.At(saved.Loose.Ids.Single()));
                BossGround ground = saved.Bosses.Grounds[Uncle.Number];
                Assert.AreEqual((true, true, false, false), (ground.IsLent(stands), ground.IsLent(new Spot(8, 9)), ground.IsLent(new Spot(8, 7)), ground.IsLent(new Spot(7, 9))),
                    "Whoever digs what comes back there has nothing from it.");
            }

            WorldHost host = HostOf(saved);
            TakeAway(stands);
            host.Tick(1);
            Assert.AreEqual((BlockKind.Silt, BlockKind.Silt, true), (At(saved, 8, 8), At(saved, 8, 9), saved.Bosses.Grounds[Uncle.Number].IsWhole));
        }

        [Test]
        public void WhatStillWaitsAfterTheFightIsSavedToo()
        {
            WorldHost host = HostOf(saved);
            Fight(host, Uncle.Number, Place);
            Dig(saved, 8, 9);
            Dig(saved, 10, 9);
            host.Mobs = new[] { new Body(8.5f, 9.4f, 0.8f, 0.8f) };
            host.SetBoss(host.BossNow(Uncle.Number).Value.In(BossPhase.Beaten, 1));
            host.Tick(1);
            Assert.AreEqual((BlockKind.None, BlockKind.Silt), (At(saved, 8, 9), At(saved, 10, 9)));

            SavedWorld opened = Open(FileOf(saved));
            HostOf(opened);

            Assert.AreEqual(BlockKind.Silt, At(opened, 8, 9));
        }

        private static string Standing(SavedWorld world) => string.Join("; ", world.Objects.All.Select(it => $"{it.Kind} at {it.Spot}").OrderBy(it => it));

        [Test]
        public void AfterACrashWhatHeHadSwallowedAndWhatHeLeftStandsThereOnce()
        {
            saved.Objects.Put(new WorldObject(ItemKind.Boat, new Spot(6, 10)));
            string before = Standing(saved);
            WorldHost host = HostOf(saved);
            Fight(host, Uncle.Number, Place, Uncle.Swallows);
            Assert.IsEmpty(saved.Objects.All);
            Dig(saved, 8, 9);
            saved = Open(FileOf(saved));
            Assert.AreEqual(BodyOf(saved), BodyOf(Open(FileOf(saved))));
            Assert.IsEmpty(saved.Objects.All, "To open it changes nothing.");
            host = HostOf(saved);
            Assert.AreEqual((before, NoneYet), (Standing(saved), EndOf(saved)));

            Fight(host, Uncle.Number, Place, Uncle.Swallows);
            host.BossLeaves(Uncle.Number, ItemKind.AppleTree, new Spot(12, 10));
            Assert.IsEmpty(saved.Objects.All);
            SavedWorld opened = Open(FileOf(saved));
            HostOf(opened);
            Assert.AreEqual($"AppleTree at {new Spot(12, 10)}; {before}", Standing(opened));
            string after = Standing(opened);
            opened = Open(FileOf(opened));
            HostOf(opened);
            Assert.AreEqual((after, 0), (Standing(opened), opened.Loose.Ids.Count()));
        }

        [Test]
        public void TheNextFightRemembersHowItWasBeforeTheOneThatBrokeOff()
        {
            Fight(HostOf(saved), Uncle.Number, Place);
            Dig(saved, 8, 9);
            saved.Objects.Put(new WorldObject(ItemKind.Chest, new Spot(8, 9)));
            saved = Open(FileOf(saved));
            WorldHost host = HostOf(saved);

            Fight(host, Uncle.Number, Place);
            TakeAway(new Spot(8, 9));
            host.GroundGoesBackNow();

            Assert.AreEqual(BlockKind.Silt, At(saved, 8, 9));
        }

        [Test]
        public void EachBossHasItsOwnGround()
        {
            WorldHost host = HostOf(saved);
            Fight(host, Uncle.Number, Place);
            Fight(host, Newer, Elsewhere);
            Dig(saved, 8, 9);
            Dig(saved, 22, 9);
            Assert.AreEqual(new[] { Uncle.Number, Newer }, Open(FileOf(saved)).Bosses.Grounds.Keys.OrderBy(boss => boss));

            host.SetBoss(host.BossNow(Newer).Value.In(BossPhase.Lost, 1));
            host.Tick(1);
            Assert.AreEqual((BlockKind.None, BlockKind.Silt), (At(saved, 8, 9), At(saved, 22, 9)), "He still fights.");

            SavedWorld opened = Open(FileOf(saved));
            CollectionAssert.AreEqual(new[] { Uncle.Number }, opened.Bosses.Grounds.Keys);
            HostOf(opened);
            Assert.AreEqual(BlockKind.Silt, At(opened, 8, 9));
        }

        // ---- The file of the seventh version

        private SavedWorld Seventh()
        {
            saved.Clock.Passes(2.25 * WorldClock.DayLasts);
            saved.Bosses.IsBeaten(Hush.Number);
            saved.Bosses.HasLeft(Hush.Number);
            saved.Bosses.IsBeaten(Uncle.Number);
            saved.Clock.Passes(WorldClock.DayLasts);
            Fed(saved, ItemKind.Honey, ItemKind.Stone);
            Put(saved, 12, 10);
            Fight(HostOf(saved), Uncle.Number, Place);
            Dig(saved, 8, 9);
            Dig(saved, 12, 10);
            Put(saved, 9, 10, BlockKind.Brick);
            return saved;
        }

        // Written by version 7, by a GitHub run. Never make it again: it stands for what players already have.
        private const string SeventhWorld = "TE5UTgEHBABbrY8Py9mfRqFlcIZ3KJUOAQAAAAAAAAAA1BTZxWLfCAtPbGQgSGFyYm91cgAAAAAAAAAAKAAjAGEAAAABKAAjAAAAAABiGQVEhQADDlUMMMAFY4zSoyEwGgKjITAaAqMhMPhDgHEUUBQCgz+GR104GgKjITAaAqMhMBoCoyEwGgKjITAaAqMhQPUQ4KC6iaMGjoYAYDQPAQAx5Y5deAAAAAEoACMAAQAAAGKBAkYcACrNgkOacaTLM0ABrvCBSjOMymMPgdHwgYQA9tBhZITIMtA8/cDsGaVHQ2A0BEZOCMDKHVw+HpWHhACu8BkVHw2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA0BwIZCCAAAlvHBhVMAAAABKAAjAAAAAQBioDFgHAWjITAaAoM2BGic/UeNHw2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQAGwAQwAAp9e6F14AAAABKAAjAAEAAQBigAJGHAAqzYBDmpGQPC59o+KjITAaAgMfArD8O0qPhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAgANvxCAAAQ6CrRAAAAAAAAAAAADgAAAEYBAAAAAAAAAAAoxANMCgAAAEwBAAAAAH4hqhQKAAAAVwEAAAAAxWj+gAAAAAAAAAAASLJANAAAAFYBAgABAAIAAAAAAAAAAQAAAAACAAIAAAAAAAAAAA4AAAADAAAAAAAAAAACAQBAAJ4puMABAAIAAwAAAAgACQAEAAEAAAAJAAoAAAAAAAAADAAKAAUAAAAACFOPkVk=";

        [Test]
        public void AFileOfTheSeventhVersionStillOpens()
        {
            byte[] now = FileOf(Seventh());
            Assert.IsNotEmpty(SeventhWorld, "Write this down: " + Convert.ToBase64String(now));
            Assert.AreEqual(BodyOf(now), BodyOf(Open(Convert.FromBase64String(SeventhWorld))));
        }

        // ---- The file of the eighth version

        private SavedWorld Eighth()
        {
            saved.Objects.Put(new WorldObject(ItemKind.Boat, new Spot(6, 10)));
            WorldHost host = HostOf(saved);
            Fight(host, Uncle.Number, Place, Uncle.Swallows);
            Dig(saved, 8, 9);
            host.BossLeaves(Uncle.Number, ItemKind.AppleTree, new Spot(12, 10));
            return saved;
        }

        // Written by version 8, by a GitHub run. Never make it again: it stands for what players already have.
        private const string EighthWorld = "TE5UTgEIBABbrY8Py9mfRqFlcIZ3KJUOAQAAAAAAAAAA1BTZxWLfCAtPbGQgSGFyYm91cgAAAAAAAAAAKAAjAFcAAAABKAAjAAAAAABiGQVEhQADDlUMo2A0BEZDYDQERkNgNASGYAgwjgKKQmAIRvmok0dDYDQERkNgNARGQ2A0BEZDYDQERkNgNARGQ2A0BAAbgSEAAL3aVSp4AAAAASgAIwABAAAAYoECRhwAKs2CQ5pxpMszQAGu8IFKM4zKYw+B0fCBhAD20GFkhMgy0Dz9wOwZpUdDYDQERk4IwModXD4elYeEAK7wGRUfDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDQHAhkIIAACW8cGFUwAAAAEoACMAAAABAGKgMWAcBaMhMBoCgzYEaJz9R40fDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAYDYHREBgNgdEQGA2B0RAAbABDAACn17oXXgAAAAEoACMAAQABAGKAAkYcACrNgEOakZA8Ln2j4qMhMBoCAx8CsPw7So+GwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCAA2/EIAABDoKtEAAAAAAAAAAAAOAAAARgEAAAAAAAAAACjEA0wKAAAATAEAAAAAfiGqFAoAAABXAQAAAADFaP6AAAAAAAAAAAAAAAAIAAAAVgEAAHjwCmQBAAIAAQAAAAgACQAEAAEAAAABAAIAAgAAAFIABgAKAFMADAAKAC7ncHg=";

        [Test]
        public void AFileOfTheEighthVersionStillOpens()
        {
            byte[] now = FileOf(Eighth());
            Assert.IsNotEmpty(EighthWorld, "Write this down: " + Convert.ToBase64String(now));
            Assert.AreEqual(BodyOf(now), BodyOf(Open(Convert.FromBase64String(EighthWorld))));
        }
    }
}
