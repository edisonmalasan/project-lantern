using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Who lives in which room, and when a room is looked at again: docs/sandbox/ticket-rooms.md, 4 (#90).</summary>
    public sealed class WorldRoomsTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 25, 20, 30, 0, DateTimeKind.Utc);
        private static readonly Guid Harbour = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");
        private static readonly string Name = Harbour.ToString("N") + ".world";

        // The door of the usual room stands at its left. It is 12 wide and 6 high.
        private const int X = 21, Y = 21, Wide = 12, High = 6;
        private static readonly Spot Door = new Spot(X - 1, Y), First = new Spot(X, Y);
        private const float Inside = X + 1.5f;

        private SavedWorld saved;
        private WorldRooms Rooms => saved.Rooms;

        [SetUp]
        public void ARoomInTheOpenAir()
        {
            saved = new SavedWorld(Harbour, "Old Harbour", new World(90, 60));
            Room(X, Y);
        }

        private void Set(int x, int y, Block block)
        {
            saved.World[new Spot(x, y)] = block;
            Rooms.ChangedAt(new Spot(x, y));
        }

        private void Put(int x, int y, BlockKind kind = BlockKind.Stone) => Set(x, y, new Block(kind, wall: saved.World[new Spot(x, y)].Wall));

        private void Dig(int x, int y) => Set(x, y, saved.World[new Spot(x, y)].Dug());

        // As the hole in a wall that is behind somebody's room too.
        private void DigAndWall(int x, int y) => Set(x, y, new Block(BlockKind.None, wall: WallKind.BuiltBrick));

        private void Put(ItemKind kind, int x, int y)
        {
            var it = new WorldObject(kind, new Spot(x, y));
            saved.Objects.Put(it);
            foreach (Spot spot in it.Spots)
                Rooms.ChangedAt(spot);
        }

        private void PutDoor(int x, int y)
        {
            Dig(x, y);
            Dig(x, y + 1);
            Put(ItemKind.Door, x, y);
        }

        private void TakeDoor(int x, int y)
        {
            Spot below = new Spot(x, y - 1), above = new Spot(x, y + 2);
            Block floor = saved.World[below], lintel = saved.World[above];
            saved.World[below] = saved.World[above] = default;
            saved.Objects.LetGo(below, saved.Loose);
            saved.World[below] = floor;
            saved.World[above] = lintel;
            Assert.IsNull(saved.Objects[new Spot(x, y)]);
            Rooms.ChangedAt(new Spot(x, y));
        }

        private void WallUpDoor(int x, int y)
        {
            TakeDoor(x, y);
            Put(x, y);
            Put(x, y + 1);
        }

        private void Furnish(int x, int y)
        {
            Put(ItemKind.Lamp, x, y);
            Put(ItemKind.Table, x + 1, y);
            Put(ItemKind.Chair, x + 3, y);
        }

        // Its door at the left, and its light, table and chair at the right.
        private void Room(int x, int y, int wide = Wide, int high = High)
        {
            for (int column = x - 1; column <= x + wide; column++)
                for (int row = y - 1; row <= y + high; row++)
                    if (column < x || column == x + wide || row < y || row == y + high)
                        Put(column, row);
                    else
                        DigAndWall(column, row);
            PutDoor(x - 1, y);
            Furnish(x + wide - 4, y);
        }

        private void MovesIn(ResidentKind who = ResidentKind.Crumb) => Assert.AreEqual(Refusal.None, Rooms.Assign(who, Door, Inside));

        private RoomReport Asked(int doorX = X - 1, float playerX = Inside) => Rooms.ReportFor(new Spot(doorX, Y), playerX);

        // ---- Moving in and out

        [Test]
        public void WhoeverMovesInLivesThereAndNobodyElse()
        {
            Assert.IsTrue(Rooms.IsFreeRoom(Door, Inside));
            Assert.AreEqual((ResidentKind.None, 0L, (Spot?)null), (Asked().Resident, Asked().MovedInBright, Rooms.HomeOf(ResidentKind.Crumb)));

            MovesIn();
            Assert.AreEqual((true, ResidentKind.Crumb, 1L, (Spot?)First), (Asked().IsRoom, Asked().Resident, Asked().MovedInBright, Rooms.HomeOf(ResidentKind.Crumb)));
            Assert.IsFalse(Rooms.IsFreeRoom(Door, Inside));
            Assert.AreEqual(Refusal.Taken, Rooms.Assign(ResidentKind.Peg, Door, Inside));
            Assert.IsNull(Rooms.HomeOf(ResidentKind.Peg));

            Assert.IsTrue(Rooms.Vacate(ResidentKind.Crumb));
            Assert.IsFalse(Rooms.Vacate(ResidentKind.Crumb));
            Assert.AreEqual((ResidentKind.None, 0L, true), (Asked().Resident, Asked().MovedInBright, Rooms.IsFreeRoom(Door, Inside)));
        }

        [Test]
        public void TheDayTheyMovedInIsToldAsTheBrightOfTheWorld()
        {
            saved.Clock.Passes(2.5 * WorldClock.DayLasts);
            MovesIn();
            Assert.AreEqual(3, Asked().MovedInBright);
            saved.Clock.Passes(WorldClock.DayLasts);
            MovesIn();
            Assert.AreEqual(3, Asked().MovedInBright, "It was their room already.");
        }

        [Test]
        public void WhatIsNoRoomIsNoHome()
        {
            Dig(X + Wide, Y + 2);
            Assert.AreEqual(Refusal.NotNeeded, Rooms.Assign(ResidentKind.Crumb, Door, Inside));
            Assert.IsNull(Rooms.HomeOf(ResidentKind.Crumb));
            Assert.IsFalse(Rooms.IsFreeRoom(Door, Inside));
            Assert.Throws<ArgumentException>(() => Rooms.Assign(ResidentKind.Crumb, First, Inside), "no door");
            Assert.Throws<ArgumentOutOfRangeException>(() => Rooms.Assign(ResidentKind.None, Door, Inside));
            Assert.Throws<ArgumentOutOfRangeException>(() => Rooms.Assign((ResidentKind)99, Door, Inside));
        }

        [Test]
        public void TheHouseOfABossIsNoHome()
        {
            Rooms.IsBossPlace = spot => spot == First;
            Assert.IsTrue(Asked().InBossPlace);
            Assert.AreEqual(Refusal.NotNeeded, Rooms.Assign(ResidentKind.Crumb, Door, Inside));
        }

        [Test]
        public void WhoeverMovesLeavesTheirOldRoom()
        {
            const int Other = X + 30;
            Room(Other, Y);
            MovesIn();
            saved.Clock.Passes(WorldClock.DayLasts);
            Assert.AreEqual(Refusal.None, Rooms.Assign(ResidentKind.Crumb, new Spot(Other - 1, Y), Other + 1));
            Assert.AreEqual((ResidentKind.None, ResidentKind.Crumb, 2L), (Asked().Resident, Asked(Other - 1, Other + 1).Resident, Asked(Other - 1, Other + 1).MovedInBright));
            MovesIn(ResidentKind.Peg);
            Assert.AreEqual(ResidentKind.Peg, Asked().Resident);
            Assert.AreEqual(Refusal.Taken, Rooms.Assign(ResidentKind.Crumb, Door, Inside));
            Assert.AreEqual(ResidentKind.Crumb, Asked(Other - 1, Other + 1).Resident, "Whoever may not move stays.");
        }

        [Test]
        public void EitherDoorOfARoomKnowsWhoLivesThere()
        {
            PutDoor(X + Wide, Y);
            MovesIn();
            Assert.AreEqual((ResidentKind.Crumb, 1L), (Asked(X + Wide).Resident, Asked(X + Wide).MovedInBright));
            Assert.AreEqual(Refusal.Taken, Rooms.Assign(ResidentKind.Peg, new Spot(X + Wide, Y), Inside));
        }

        // ---- What becomes of the room

        [Test]
        public void ABlockOnTheirSpotMovesItOn()
        {
            MovesIn();
            Put(X, Y);
            Assert.AreEqual((Spot?)new Spot(X + 1, Y), Rooms.HomeOf(ResidentKind.Crumb));
            Put(X + 1, Y);
            Put(X + 2, Y);
            Assert.AreEqual((ResidentKind.Crumb, (Spot?)new Spot(X + 3, Y)), (Asked().Resident, Rooms.HomeOf(ResidentKind.Crumb)));
        }

        [Test]
        public void ACornerThatIsWalledOffIsNoRoom()
        {
            const int Right = X + Wide;
            PutDoor(Right, Y);
            WallUpDoor(Door.X, Y);
            Assert.AreEqual(Refusal.None, Rooms.Assign(ResidentKind.Crumb, new Spot(Right, Y), Inside));
            Put(X, Y + 1);
            Put(X + 1, Y);
            Assert.AreEqual((ResidentKind.Crumb, (Spot?)new Spot(X + 2, Y)), (Asked(Right).Resident, Rooms.HomeOf(ResidentKind.Crumb)));
        }

        [Test]
        public void OfTwoHalvesTheyStayInTheirs([Values] bool hasTheirsADoor)
        {
            PutDoor(X + Wide, Y);
            MovesIn();
            if (!hasTheirsADoor)
                WallUpDoor(Door.X, Y);
            for (int y = Y; y < Y + High; y++)
                Put(X + 5, y);
            Assert.AreEqual((Spot?)First, Rooms.HomeOf(ResidentKind.Crumb));
            Assert.AreEqual(ResidentKind.None, Asked(X + Wide, X + 8).Resident);
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        public void IfTheWallStandsOnTheirSpotItIsTheHalfWithADoorAndThenTheLeft(bool isDoorLeft, bool isDoorRight)
        {
            // The lowest Spot is a hole in the floor, and the wall begins in it.
            Put(X + 5, Y - 2);
            DigAndWall(X + 5, Y - 1);
            PutDoor(X + Wide, Y);
            MovesIn();
            Assert.AreEqual((Spot?)new Spot(X + 5, Y - 1), Rooms.HomeOf(ResidentKind.Crumb));
            if (!isDoorLeft)
                WallUpDoor(Door.X, Y);
            if (!isDoorRight)
                WallUpDoor(X + Wide, Y);
            for (int y = Y - 1; y < Y + High; y++)
                Put(X + 5, y);
            Assert.AreEqual((Spot?)new Spot(isDoorLeft ? X : X + 6, Y), Rooms.HomeOf(ResidentKind.Crumb));
        }

        [Test]
        public void ABrokenRoomIsStillTheirs()
        {
            MovesIn();
            Dig(X + Wide, Y + 2);
            Assert.AreEqual((false, (Spot?)new Spot(X + Wide, Y + 2), ResidentKind.Crumb), (Asked().WallsClosed, Asked().NearestGap, Asked().Resident));
            Assert.AreEqual((Spot?)First, Rooms.HomeOf(ResidentKind.Crumb));
            for (int y = Y; y < Y + High; y++)
                Dig(X + Wide, y);
            Assert.AreEqual((true, ResidentKind.Crumb), (Asked().TooLarge, Asked().Resident));
            Put(X, Y);
            Assert.AreEqual((Spot?)new Spot(X + 1, Y), Rooms.HomeOf(ResidentKind.Crumb));
            for (int y = Y; y < Y + High; y++)
                Put(X + Wide, y);
            Assert.AreEqual((true, ResidentKind.Crumb), (Asked().WallsClosed, Asked().Resident));
        }

        [Test]
        public void AFilledRoomIsStillTheirsOnceItIsDugOut()
        {
            MovesIn();
            for (int x = X; x < X + Wide; x++)
                for (int y = Y; y < Y + High; y++)
                    Put(x, y);
            Assert.AreEqual((Spot?)First, Rooms.HomeOf(ResidentKind.Crumb));
            for (int x = X; x < X + Wide; x++)
                for (int y = Y; y < Y + High; y++)
                    DigAndWall(x, y);
            Assert.AreEqual((ResidentKind.Crumb, true), (Asked().Resident, Asked().IsRoom));
        }

        // Two rooms side by side, each with its door at its far end. Theirs is the left one.
        private void TwoRooms(ResidentKind left, ResidentKind right)
        {
            MovesIn(left);
            Room(X + Wide + 1, Y);
            // Its own door is in the wall between them. It gets one at its right instead.
            WallUpDoor(X + Wide, Y);
            PutDoor(X + 2 * Wide + 1, Y);
            Assert.AreEqual(Refusal.None, Rooms.Assign(right, new Spot(X + 2 * Wide + 1, Y), X + 2 * Wide));
        }

        [Test]
        public void InTwoRoomsThatBecomeOneBothStillLive([Values] bool isCrumbAtTheLeft)
        {
            ResidentKind left = isCrumbAtTheLeft ? ResidentKind.Crumb : ResidentKind.Peg, right = isCrumbAtTheLeft ? ResidentKind.Peg : ResidentKind.Crumb;
            TwoRooms(left, right);
            int second = X + 2 * Wide + 1;
            DigAndWall(X + Wide, Y + 2);
            Assert.AreEqual((true, 2 * Wide * High + 1), (Asked().IsRoom, Asked().Size));
            Assert.AreEqual((left, right), (Asked().Resident, Asked(second, second - 1).Resident));
            Assert.IsFalse(Rooms.IsFreeRoom(Door, Inside));
            Assert.AreEqual(Refusal.Taken, Rooms.Assign(left, Door, Inside), "Somebody else lives there too.");

            Put(X + Wide, Y + 2);
            Assert.AreEqual((left, right), (Asked().Resident, Asked(second, second - 1).Resident));
        }

        [Test]
        public void OfTwoEquallyNearTheFirstIsTold([Values] bool isCrumbAtTheLeft)
        {
            TwoRooms(isCrumbAtTheLeft ? ResidentKind.Crumb : ResidentKind.Peg, isCrumbAtTheLeft ? ResidentKind.Peg : ResidentKind.Crumb);
            // The door in the middle is 12 from the left one. The right one moves on until it is as far away.
            const int Middle = X + Wide;
            for (int x = Middle + 1; x < Middle + 12; x++)
                Put(x, Y);
            DigAndWall(Middle, Y + 3);
            PutDoor(Middle, Y);
            RoomReport report = Asked(Middle, Middle - 1);
            Assert.AreEqual((true, ResidentKind.Crumb), (report.WallsClosed, report.Resident));
            Assert.AreEqual((Spot?)new Spot(Middle + 12, Y), Rooms.HomeOf(isCrumbAtTheLeft ? ResidentKind.Peg : ResidentKind.Crumb));
        }

        // ---- When it is looked at

        [Test]
        public void ARoomIsLookedAtOnlyWhenSomethingChangedNearIt()
        {
            MovesIn();
            RoomWatch watch = Rooms.Watch(Door, Inside);
            Assert.IsEmpty(Rooms.TakeChanged());
            int looks = Rooms.Looks;
            for (int tick = 0; tick < 100; tick++)
                Assert.IsEmpty(Rooms.TakeChanged());
            Put(X + Wide - 1 + 15, Y);
            Put(X, Y + High - 1 + 13);
            Assert.IsEmpty(Rooms.TakeChanged());
            Rooms.HomeOf(ResidentKind.Crumb);
            Rooms.Pack();
            Assert.AreEqual(looks, Rooms.Looks, "Nobody asked, and nothing near it changed.");

            Set(X + Wide - 1 + 12, Y, new Block(BlockKind.Stone).Turned(Sickness.Hush));
            CollectionAssert.AreEqual(new[] { watch }, Rooms.TakeChanged());
            Assert.AreEqual((12, looks + 2), (watch.Report.SickDistance, Rooms.Looks), "The door and the home, once each.");
            Assert.IsEmpty(Rooms.TakeChanged());
            Assert.AreEqual(looks + 2, Rooms.Looks);
        }

        [Test]
        public void ManyChangesAtOnceAreLookedAtOnce()
        {
            Rooms.Watch(Door, Inside);
            int looks = Rooms.Looks;
            for (int x = X; x < X + 8; x++)
                Put(x, Y + 3);
            Assert.AreEqual(1, Rooms.TakeChanged().Count);
            Assert.AreEqual(looks + 1, Rooms.Looks);
        }

        // ---- A card that is open

        [Test]
        public void ACardFollowsEveryStepOfTheBuilding()
        {
            saved = new SavedWorld(Harbour, "Old Harbour", new World(90, 60));
            Put(ItemKind.Door, Door.X, Door.Y);
            RoomWatch watch = Rooms.Watch(new Spot(Door.X, Door.Y + 1), Inside);
            Assert.AreEqual((Door, true, true), (watch.Door, watch.IsRight, watch.Report.TooLarge));

            for (int x = X - 1; x <= X + 10; x++)
            {
                Put(x, Y - 1);
                Put(x, Y + 3);
            }
            Put(Door.X, Y + 2);
            Put(X + 10, Y);
            Put(X + 10, Y + 2);
            Rooms.TakeChanged();
            Assert.AreEqual(((Spot?)new Spot(X + 10, Y + 1), 30, 3), (watch.Report.NearestGap, watch.Report.Size, watch.Report.PassedCount));

            void Step(Action does, int passed)
            {
                does();
                CollectionAssert.AreEqual(new[] { watch }, Rooms.TakeChanged());
                Assert.AreEqual(passed, watch.Report.PassedCount);
            }
            Step(() => Put(X + 10, Y + 1), 4);
            Step(() => Put(ItemKind.Lamp, X, Y), 5);
            Step(() => Put(ItemKind.Table, X + 1, Y), 6);
            Step(() => Put(ItemKind.Chair, X + 3, Y), 7);
            for (int x = X; x < X + 10; x++)
                for (int y = Y; y < Y + 3; y++)
                    if (x < X + 9 || y < Y + 2)
                        DigAndWall(x, y);
            Step(() => { }, 7);
            Assert.AreEqual((Spot?)new Spot(X + 9, Y + 2), watch.Report.NearestMissingBack);
            Step(() => DigAndWall(X + 9, Y + 2), 8);
            Step(() => MovesIn(), 8);
            Assert.AreEqual(ResidentKind.Crumb, watch.Report.Resident);
            Step(() => Rooms.Vacate(ResidentKind.Crumb), 8);
            Assert.AreEqual(ResidentKind.None, watch.Report.Resident);
        }

        [Test]
        public void AChangeThatTheCardDoesNotShowIsNotTold()
        {
            Rooms.Watch(Door, Inside);
            Set(X + 1, Y + 1, new Block(BlockKind.None, wall: WallKind.BuiltGlass));
            Put(X + Wide + 1, Y);
            Assert.IsEmpty(Rooms.TakeChanged());
        }

        [Test]
        public void AFarHoleIsNoticedWhileTheRoomIsOpen()
        {
            // A small hole leads into a closed hall, so that all of it is one large room.
            Dig(X + Wide, Y + 2);
            for (int x = X + Wide; x <= X + Wide + 46; x++)
            {
                Put(x, Y - 1);
                Put(x, Y + 15);
            }
            for (int y = Y; y < Y + 15; y++)
            {
                Put(X + Wide + 46, y);
                if (y >= Y + High)
                    Put(X + Wide, y);
            }
            RoomWatch watch = Rooms.Watch(Door, Inside);
            Assert.AreEqual((true, (Spot?)null), (watch.Report.TooLarge, watch.Report.NearestGap));
            // Its far wall opens: now that is outside, and the small hole is the gap.
            for (int y = Y + 3; y < Y + 8; y++)
                Dig(X + Wide + 46, y);
            Assert.AreEqual(1, Rooms.TakeChanged().Count);
            Assert.AreEqual(((Spot?)new Spot(X + Wide, Y + 2), Wide * High), (watch.Report.NearestGap, watch.Report.Size));
        }

        [Test]
        public void TheSideStaysTheSame()
        {
            // Another room at the left of the same door, and theirs is the open one now.
            for (int x = X - 14; x < X - 1; x++)
                for (int y = Y - 1; y <= Y + 3; y++)
                    if (x == X - 14 || y == Y - 1 || y == Y + 3)
                        Put(x, y);
            RoomWatch watch = Rooms.Watch(Door, Inside);
            Dig(X + Wide, Y + 2);
            Rooms.TakeChanged();
            Assert.AreEqual((true, (Spot?)new Spot(X + Wide, Y + 2)), (watch.IsRight, watch.Report.NearestGap));
            Assert.IsTrue(Asked().WallsClosed, "Whoever asks anew hears of the closed one.");
        }

        [Test]
        public void TwoWhoLookAtOneDoorAreToldApart()
        {
            RoomWatch one = Rooms.Watch(Door, Inside), two = Rooms.Watch(Door, Inside);
            Dig(X + Wide, Y + 2);
            CollectionAssert.AreEquivalent(new[] { one, two }, Rooms.TakeChanged());
            Rooms.Stop(one);
            Put(X + Wide, Y + 2);
            CollectionAssert.AreEqual(new[] { two }, Rooms.TakeChanged());
            Assert.AreEqual((false, true), (one.Report.WallsClosed, two.Report.WallsClosed));
        }

        [Test]
        public void AWatchEndsWithItsDoor()
        {
            RoomWatch watch = Rooms.Watch(Door, Inside);
            TakeDoor(Door.X, Y);
            CollectionAssert.AreEqual(new[] { watch }, Rooms.TakeChanged());
            Assert.IsNull(watch.Report);
            Dig(X + Wide, Y + 2);
            Assert.IsEmpty(Rooms.TakeChanged());
        }

        [Test]
        public void WhereBossesAreIsAskedAnew()
        {
            RoomWatch watch = Rooms.Watch(Door, Inside);
            Rooms.IsBossPlace = spot => spot == First;
            Assert.IsEmpty(Rooms.TakeChanged());
            Rooms.AllChanged();
            Assert.AreEqual(1, Rooms.TakeChanged().Count);
            Assert.IsTrue(watch.Report.InBossPlace);
        }

        // ---- In the World's file

        private static byte[] FileOf(SavedWorld world)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            return disk.Files[Name];
        }

        private static SavedWorld Open(byte[] file) =>
            new Saves(new PretendDisk(new Dictionary<string, byte[]> { [Name] = file })).OpenWorld(Harbour).It;

        private static byte[] BodyOf(byte[] file) => file.Skip(40).SkipLast(4).ToArray();

        private static byte[] Closed(IEnumerable<byte> bytes)
        {
            uint number = 2166136261;
            foreach (byte one in bytes)
                number = unchecked((number ^ one) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        private SavedWorld Tenth()
        {
            saved.Clock.Passes(1.5 * WorldClock.DayLasts);
            TwoRooms(ResidentKind.Peg, ResidentKind.Crumb);
            saved.Clock.Passes(WorldClock.DayLasts);
            return saved;
        }

        [Test]
        public void TheyLiveThereTheNextEveningAlsoInABrokenRoom([Values] bool isBroken)
        {
            Tenth();
            if (isBroken)
                Dig(X + 2, Y + High);
            saved = Open(FileOf(saved));
            RoomReport left = Asked(), right = Asked(X + 2 * Wide + 1, X + 2 * Wide);
            Assert.AreEqual((ResidentKind.Peg, 2L, !isBroken), (left.Resident, left.MovedInBright, left.WallsClosed));
            Assert.AreEqual((ResidentKind.Crumb, 2L, true), (right.Resident, right.MovedInBright, right.WallsClosed));
            Assert.AreEqual((Spot?)First, Rooms.HomeOf(ResidentKind.Peg));
        }

        [Test]
        public void WhatHappenedJustBeforeASaveIsInIt()
        {
            MovesIn();
            Put(X, Y);
            saved = Open(FileOf(saved));
            Assert.AreEqual((Spot?)new Spot(X + 1, Y), Rooms.HomeOf(ResidentKind.Crumb));
        }

        [Test]
        public void InAnOlderWorldNobodyLivesAnywhere()
        {
            MovesIn();
            byte[] ninth = FileOf(saved).SkipLast(4 + 4 + Rooms.Pack().Length + 4 + saved.Residents.Pack().Length + 4 + 4 + saved.Shop.Pack().Length + 4 + saved.Traps.Pack().Length + 4 + saved.Quests.Pack().Length + 4 + saved.Been.Pack().Length + 4 + saved.Night.Pack().Length + 4 + saved.Named.Pack().Length + 4 + saved.Beds.Pack().Length).ToArray();
            ninth[5] = 9;
            SavedWorld opened = Open(Closed(ninth));
            Assert.IsNull(opened.Rooms.HomeOf(ResidentKind.Crumb));
            Assert.IsTrue(opened.Rooms.IsFreeRoom(Door, Inside));
        }

        // Written by version 10, by a GitHub run. Never make it again: it stands for what players already have.
        private const string TenthWorld = "TE5UTgEKBQBbrY8Py9mfRqFlcIZ3KJUOAQAAAAAAAAAA1BTZxWLfCAtPbGQgSGFyYm91cgAAAAAAAAAAWgA8AGgAAAABWgA8AAAAAABiGAWjITDIQoAJCdDCaUwEDKW5PI39R8B7o9KjITAaAqMhMBoCoyEwNEOADQGwegAhzTYo5bE6alRwNARGQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQEAKNtCAAAyQwII3oAAAABWgA8AAEAAABiGAWjITCAIcCECjBdwoQphCJCkjwWxShCKByINShCKByi5FG9h0U/xJRRcjQERkNgNARGQ2A0BEZDACkE2BjYkACSBJQ52OWhzhylRkNgNARGQ2A0BEZDYDQERkNgNARGQ2A0BEZDALABDwEAGqqzvGUAAAABWgA8AAIAAABiwAkYwQCnNANYmnFUHlcIjIYPKARwhQ7DaPoBBc8gzj+4Y25UZjQERkNgNARGQ2A0BEZDYDQERkNgNARGQ2A0BEZDYDQERkNgNARGQ2A0BEZDALChEQIA82SS+lMAAAABWgA8AAAAAQBiGAWjITAaAgMWAowDDAbM46MWj4bAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIAEbzEAAAqPh3b1MAAAABWgA8AAEAAQBiGAWjITAaAgMWAowDDAbM46MWj4bAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIAEbzEAAA/UevNWQAAAABWgA8AAIAAQBiwAkYwQCnNANYmnFUHlcIjIYPKARwhQ7DaPoBBc+AY9zxMyozGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEwGgKjITAaAqMhMBoCoyEA2FAPAQDhE316AAAAAAIAAAAAAAAAKQAAAE8BAwARFBUCAR8AAQAAAA0dFQEBBgABAAAAEh4VAQEgAAEAAACtSDCAAQAAAD8AAABPAQUAEwAVAQEhAAEAAAANChUBAQYAAQAAABILFQEBIAABAAAAEw0VAQEhAAEAAAARDhUCAR8AAQAAAPZON5MADgAAAEYBAAAAAAAAAAAoxANMGgAAAEwBAQAAAAEAHwABAAAAIQAAABUAAABslqBACgAAAFcBAAAAAMVo/oAAAAAAAAAAACCsQAgAAABWAQAAePAKZAAAAAApAAAAUgECASIAAAAVAAAAAQAAAAAAAAACFQAAABUAAAABAAAAAAAAAE5kfRfTKSqJ";

        [Test]
        public void AFileOfTheTenthVersionStillOpens()
        {
            byte[] now = FileOf(Tenth());
            Assert.IsNotEmpty(TenthWorld, "Write this down: " + Convert.ToBase64String(now));
            // Opened too: a door that fell where a wall is now moves out of it then.
            SavedWorld opened = Open(Convert.FromBase64String(TenthWorld));
            Assert.AreEqual(BodyOf(FileOf(Open(now))), BodyOf(FileOf(opened)));
            Assert.AreEqual(((Spot?)First, (Spot?)new Spot(X + Wide + 1, Y)), (opened.Rooms.HomeOf(ResidentKind.Peg), opened.Rooms.HomeOf(ResidentKind.Crumb)));
        }

        private static byte[] Record(char mark, int count, params byte[][] homes) =>
            Closed(new[] { (byte)mark, (byte)1, (byte)count }.Concat(homes.SelectMany(home => home)));

        private static byte[] Home(int who, int x, int y, long day) =>
            new[] { (byte)who }.Concat(BitConverter.GetBytes(x)).Concat(BitConverter.GetBytes(y)).Concat(BitConverter.GetBytes(day)).ToArray();

        [Test]
        public void WhatPackDoesNotWriteIsRefusedAndChangesNothing()
        {
            saved.Clock.Passes(2 * WorldClock.DayLasts);
            MovesIn();
            byte[] before = Rooms.Pack();
            Assert.AreEqual(before, Record('R', 1, Home(1, X, Y, 2)), "This is how it is written.");

            void Refused(byte[] bytes, string what)
            {
                Assert.Throws<InvalidDataException>(() => Rooms.Unpack(bytes), what);
                Assert.AreEqual(before, Rooms.Pack(), what);
            }
            Refused(new byte[0], "nothing at all");
            Refused(Record('W', 1, Home(1, X, Y, 2)), "another record");
            Refused(Record('R', 2, Home(1, X, Y, 2)), "one too few");
            Refused(Record('R', 0, Home(1, X, Y, 2)), "one too many");
            Refused(Record('R', 1, Home(0, X, Y, 2)), "nobody");
            Refused(Record('R', 1, Home(3, X, Y, 2)), "somebody this game does not know");
            Refused(Record('R', 2, Home(1, X, Y, 2), Home(1, X, Y, 2)), "somebody twice");
            Refused(Record('R', 2, Home(2, X, Y, 2), Home(1, X, Y, 2)), "not in order");
            Refused(Record('R', 1, Home(1, X, Y, 3)), "tomorrow");
            Refused(Record('R', 1, Home(1, X, Y, -1)), "before the World began");
            foreach ((int x, int y) in new[] { (-1, Y), (90, Y), (X, -1), (X, 60) })
                Refused(Record('R', 1, Home(1, x, y, 2)), $"({x}, {y}) is outside");

            Rooms.Unpack(Record('R', 2, Home(1, 0, 0, 0), Home(2, 89, 59, 2)));
            Assert.AreEqual(((Spot?)new Spot(0, 0), (Spot?)new Spot(89, 59)), (Rooms.HomeOf(ResidentKind.Crumb), Rooms.HomeOf(ResidentKind.Peg)));
        }
    }
}
