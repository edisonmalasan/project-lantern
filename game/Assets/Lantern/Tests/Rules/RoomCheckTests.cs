using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Whether the space behind a door counts as a room: docs/sandbox/ticket-rooms.md, 1 to 3 (#90).</summary>
    public sealed class RoomCheckTests
    {
        // The door of the usual room stands at its left, and its first Spot inside is at the right of that.
        private const int X = 21, Y = 21;
        private static readonly Spot Door = new Spot(X - 1, Y);
        private const float Inside = X + 1.5f, Outside = X - 3;

        private World world;
        private WorldObjects objects;

        [SetUp]
        public void OpenAir()
        {
            world = new World(110, 90);
            objects = new WorldObjects(world);
        }

        private void Put(int x, int y, BlockKind kind = BlockKind.Stone, BlockShape shape = BlockShape.Full) =>
            At(x, y, block => kind == BlockKind.None ? block.Dug() : new Block(kind, shape, block.Wall));

        private void Back(int x, int y, WallKind wall = WallKind.BuiltBrick) => At(x, y, block => block.Walled(wall));

        // What would be outside the World is left out.
        private void At(int x, int y, Func<Block, Block> become)
        {
            var spot = new Spot(x, y);
            if (world.Contains(spot))
                world[spot] = become(world[spot]);
        }

        private void Put(ObjectKind kind, int x, int y) => objects.Put(new WorldObject(kind, new Spot(x, y)));

        private void PutDoor(int x, int y)
        {
            Put(x, y, BlockKind.None);
            Put(x, y + 1, BlockKind.None);
            Put(ObjectKind.Door, x, y);
        }

        // Stone all round, and a back wall behind all of it.
        private void Box(int wide, int high, int x = X, int y = Y)
        {
            for (int column = x - 1; column <= x + wide; column++)
                for (int row = y - 1; row <= y + high; row++)
                    if (column < x || column == x + wide || row < y || row == y + high)
                        Put(column, row);
                    else
                        Back(column, row);
        }

        private void Furnish(int x = X, int y = Y)
        {
            Put(ObjectKind.Lamp, x, y);
            Put(ObjectKind.Table, x + 1, y);
            Put(ObjectKind.Chair, x + 3, y);
        }

        private void Room(int wide, int high)
        {
            Box(wide, high);
            PutDoor(Door.X, Door.Y);
            Furnish();
        }

        private FoundRoom Found(float playerX = Inside, Spot? door = null) => RoomCheck.FromDoor(world, objects, door ?? Door, playerX);

        private RoomReport Asked(float playerX = Inside, Spot? door = null) => Found(playerX, door).Report;

        // Only that one is wrong.
        private static void Lacks(RoomReport report, Func<RoomReport, bool> what, string why = null)
        {
            Assert.IsFalse(what(report), why);
            Assert.AreEqual((7, false), (report.PassedCount, report.IsRoom), why);
        }

        // ---- A room

        [Test]
        public void ARoomWithAllEightIsOne()
        {
            Room(10, 3);
            FoundRoom found = Found();
            RoomReport report = found.Report;
            Assert.AreEqual((true, 8, Door, 30, 3), (report.IsRoom, report.PassedCount, report.Door, report.Size, report.Height));
            Assert.AreEqual((true, true, true, true, true, true, false), (report.HasDoor, report.HasLight, report.HasTable, report.HasChair,
                report.WallsClosed, report.BackWallsComplete, report.TooLarge));
            Assert.AreEqual((true, (int?)null, false, (Spot?)null, (Spot?)null),
                (report.SafeFromSickness, report.SickDistance, report.InBossPlace, report.NearestGap, report.NearestMissingBack));
            Assert.AreEqual((ResidentKind.None, 0L, ResidentKind.None), (report.Resident, report.MovedInBright, report.WaitingResident));
            Assert.AreEqual((true, new Spot(X, Y), 30), (found.IsRight, found.First, found.Inside.Count));
            Assert.IsTrue(found.Has(new Spot(X + 9, Y + 2)));
            Assert.IsFalse(found.Has(new Spot(X + 10, Y + 2)));
            CollectionAssert.AreEqual(new[] { Door }, found.Doors);
        }

        [Test]
        public void ThirtySpotsAreEnoughAndOneFewerIsNot()
        {
            Room(10, 3);
            Put(X + 9, Y + 2);
            Assert.AreEqual(29, Asked().Size);
            Lacks(Asked(), report => report.HasGoodSize);
        }

        [Test]
        public void FourHundredAreNotTooManyAndOneMoreIs()
        {
            Room(20, 20);
            Assert.AreEqual((true, 400, 20), (Asked().IsRoom, Asked().Size, Asked().Height));
            // One Spot into the wall, closed behind.
            Put(X + 20, Y + 5, BlockKind.None);
            Back(X + 20, Y + 5);
            Put(X + 21, Y + 5);
            RoomReport report = Asked();
            Assert.AreEqual((false, false, true, 400, (Spot?)null), (report.IsRoom, report.WallsClosed, report.TooLarge, report.Size, report.NearestGap));
            Assert.AreEqual((true, true, true, true), (report.HasLight, report.HasTable, report.HasChair, report.BackWallsComplete));
        }

        [Test]
        public void ItIsThreeHighSomewhere()
        {
            Room(15, 2);
            Assert.AreEqual((30, 2), (Asked().Size, Asked().Height));
            Lacks(Asked(), report => report.HasGoodSize);
        }

        [Test]
        public void ALowCornerDoesNoHarm()
        {
            Room(12, 3);
            Put(X + 10, Y + 2);
            Put(X + 11, Y + 2);
            Assert.AreEqual((true, 34, 3), (Asked().IsRoom, Asked().Size, Asked().Height));
        }

        [TestCase(ObjectKind.Lamp)]
        [TestCase(ObjectKind.Table)]
        [TestCase(ObjectKind.Chair)]
        public void EachOfTheThreeThingsIsNeeded(ObjectKind missing)
        {
            Box(10, 3);
            PutDoor(Door.X, Door.Y);
            foreach ((ObjectKind kind, int x) in new[] { (ObjectKind.Lamp, X), (ObjectKind.Table, X + 1), (ObjectKind.Chair, X + 3) })
                if (kind != missing)
                    Put(kind, x, Y);
            // None of these is one of them.
            Put(ObjectKind.UnlitLamp, X + 4, Y);
            Put(ObjectKind.Lampcap, X + 5, Y);
            Put(ObjectKind.Workbench, X + 6, Y);
            Put(ObjectKind.Bed, X + 8, Y);
            Lacks(Asked(), report => missing == ObjectKind.Lamp ? report.HasLight : missing == ObjectKind.Table ? report.HasTable : report.HasChair);
            Assert.AreEqual((missing != ObjectKind.Lamp, missing != ObjectKind.Table, missing != ObjectKind.Chair),
                (Asked().HasLight, Asked().HasTable, Asked().HasChair));
        }

        [TestCase(ObjectKind.LampPost, 0)]
        [TestCase(ObjectKind.PaperLantern, 2)]
        [TestCase(ObjectKind.PearlLamp, 0)]
        public void AnyLampIsALight(ObjectKind lamp, int high)
        {
            Box(10, 3);
            PutDoor(Door.X, Door.Y);
            Put(lamp, X + 5, Y + high);
            Put(ObjectKind.Table, X + 1, Y);
            Put(ObjectKind.Chair, X + 3, Y);
            Assert.IsTrue(Asked().IsRoom);
        }

        [Test]
        public void WhatStandsOutsideDoesNotCount()
        {
            Box(10, 3);
            PutDoor(Door.X, Door.Y);
            Furnish(X + 11);
            Assert.AreEqual((false, false, false, 5), (Asked().HasLight, Asked().HasTable, Asked().HasChair, Asked().PassedCount));
        }

        // ---- What closes it

        [Test]
        public void PlatformsAndDoorsCloseARoomToo([Values] bool isOpen)
        {
            Room(10, 3);
            Put(X + 4, Y + 3, BlockKind.Timber, BlockShape.Platform);
            PutDoor(X + 10, Y);
            var host = new ObjectHost(objects, new LooseItems());
            int number = 0;
            foreach (Spot door in new[] { Door, new Spot(X + 10, Y) })
            {
                var beside = new Body(door.X + 1.5f, door.Y + 0.9f, 0.8f, 1.8f);
                if (isOpen)
                    host.Decide(1, ObjectRequest.UseDoor(++number, door, beside.X, beside.Y, true), beside, Array.Empty<Body>(), new Bag(), Guid.NewGuid());
                Assert.AreEqual(isOpen, objects[door].IsOpen);
            }
            Assert.AreEqual((true, 30), (Asked().IsRoom, Asked().Size));
        }

        [Test]
        public void ABlockThatIsSwitchedOffIsAHole()
        {
            Room(10, 3);
            var spot = new Spot(X + 10, Y + 1);
            world[spot] = world[spot].Switched(true);
            Assert.AreEqual((Spot?)spot, Asked().NearestGap);
            Lacks(Asked(), report => report.WallsClosed);
        }

        [Test]
        public void NothingLeaksThroughACorner()
        {
            Room(10, 3);
            foreach (int x in new[] { X - 1, X + 10 })
                foreach (int y in new[] { Y - 1, Y + 3 })
                    Put(x, y, BlockKind.None);
            Assert.IsTrue(Asked().IsRoom);
        }

        [Test]
        public void TheLastRowOfTheWorldClosesItButNotIfItIsOpen()
        {
            Box(10, 3, X, 1);
            PutDoor(Door.X, 1);
            Furnish(X, 1);
            var door = new Spot(Door.X, 1);
            Assert.IsTrue(Asked(door: door).IsRoom);
            Put(X + 5, 0, BlockKind.None);
            Assert.AreEqual((Spot?)new Spot(X + 5, 0), Asked(door: door).NearestGap);
            Lacks(Asked(door: door), report => report.WallsClosed);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void AtTheSideOfTheWorldTooItNeedsItsWall(bool atTheRight)
        {
            // Its own wall is missing, so its last column is the World's.
            int x = atTheRight ? world.Width - 10 : 0;
            Box(10, 3, Math.Max(1, x), Y);
            if (!atTheRight)
                for (int y = Y - 1; y <= Y + 3; y++)
                    Put(0, y, y == Y - 1 || y == Y + 3 ? BlockKind.Stone : BlockKind.None);
            var door = new Spot(atTheRight ? x - 1 : 11, Y);
            PutDoor(door.X, door.Y);
            RoomReport report = Asked(atTheRight ? x + 2 : 5, door);
            Assert.AreEqual((false, true, (Spot?)null), (report.WallsClosed, report.TooLarge, report.NearestGap));
        }

        [Test]
        public void SoItIsAtTheTopOfTheWorld()
        {
            int y = world.Height - 3;
            for (int x = X - 1; x <= X + 10; x++)
                Put(x, y - 1);
            for (int row = y; row < world.Height; row++)
            {
                Put(X - 1, row);
                Put(X + 10, row);
            }
            PutDoor(X - 1, y);
            Assert.AreEqual((false, true, 30), (Asked(door: new Spot(X - 1, y)).WallsClosed, Asked(door: new Spot(X - 1, y)).TooLarge, Asked(door: new Spot(X - 1, y)).Size));
        }

        // ---- Which side of the door

        [Test]
        public void EitherSpotOfTheDoorWillDoAndWithoutADoorThereIsNoAnswer()
        {
            Room(10, 3);
            Assert.AreEqual((Door, true), (Asked(door: new Spot(Door.X, Door.Y + 1)).Door, Asked(door: new Spot(Door.X, Door.Y + 1)).IsRoom));
            Assert.Throws<ArgumentException>(() => Asked(door: new Spot(X, Y)), "a lamp");
            Assert.Throws<ArgumentException>(() => Asked(door: new Spot(X, Y + 1)));
        }

        [Test]
        public void FromOutsideItIsTheRoomBehindTheDoor()
        {
            Room(10, 3);
            Assert.AreEqual((true, true), (Found(Outside).IsRight, Asked(Outside).IsRoom));
        }

        [Test]
        public void BetweenTwoRoomsItIsTheOneInWhichTheyStand()
        {
            Box(12, 3, X - 13);
            Room(10, 3);
            Assert.AreEqual((false, 36), (Found(Door.X + 0.49f).IsRight, Asked(Door.X + 0.49f).Size));
            Assert.AreEqual((true, 30), (Found(Door.X + 0.5f).IsRight, Asked(Door.X + 0.5f).Size));
            // With a hole in it theirs is still the smaller, but the other is closed.
            Put(X + 10, Y, BlockKind.None);
            Assert.AreEqual((false, 36), (Found().IsRight, Asked().Size));
        }

        [Test]
        public void IfNeitherIsClosedItIsTheSmaller([Values] bool fromInside)
        {
            Room(10, 3);
            Put(X + 10, Y, BlockKind.None);
            Assert.AreEqual((true, 30), (Found(fromInside ? Inside : Outside).IsRight, Asked(fromInside ? Inside : Outside).Size));
        }

        [Test]
        public void InTheOpenItIsTheirOwnSide([Values] bool fromTheRight)
        {
            Put(ObjectKind.Door, Door.X, Door.Y);
            FoundRoom found = Found(fromTheRight ? Inside : Outside);
            Assert.AreEqual((fromTheRight, 400, true, false), (found.IsRight, found.Report.Size, found.Report.TooLarge, found.Report.WallsClosed));
        }

        [Test]
        public void ASideThatIsWalledUpIsNoSide([Values] bool isTheOtherClosed)
        {
            Room(10, 3);
            Put(X - 2, Y);
            Put(X - 2, Y + 1);
            if (!isTheOtherClosed)
                Put(X + 10, Y, BlockKind.None);
            Assert.AreEqual((true, 30), (Found(Outside).IsRight, Asked(Outside).Size));
        }

        [Test]
        public void BetweenTwoWallsThereIsNothing([Values] bool fromTheRight)
        {
            Put(ObjectKind.Door, Door.X, Door.Y);
            foreach (int x in new[] { Door.X - 1, Door.X + 1 })
                for (int y = Y; y <= Y + 1; y++)
                    Put(x, y);
            FoundRoom found = Found(fromTheRight ? Inside : Outside);
            RoomReport report = found.Report;
            Assert.AreEqual((fromTheRight, (Spot?)null, 0, 0), (found.IsRight, found.First, report.Size, report.Height));
            Assert.AreEqual((false, false, false, (Spot?)null), (report.WallsClosed, report.BackWallsComplete, report.TooLarge, report.NearestGap));
        }

        [Test]
        public void HalfADoorIsEnoughToGoOnFrom([Values(0, 1)] int free)
        {
            Box(10, 3);
            PutDoor(Door.X, Door.Y);
            // The other half has a Block before it.
            Put(X, Y + 1 - free);
            Assert.AreEqual((29, true), (Asked().Size, Asked().WallsClosed));
        }

        [Test]
        public void ARoomKnowsAllItsDoorsAndIsTheSameFromEach()
        {
            Room(10, 3);
            PutDoor(X + 10, Y);
            var second = new Spot(X + 10, Y);
            // One that does not lead into it.
            Put(ObjectKind.Door, X + 14, Y);
            CollectionAssert.AreEqual(new[] { Door, second }, Found().Doors);
            CollectionAssert.AreEqual(new[] { second, Door }, Found(door: second).Doors);
            Assert.AreEqual((Found().First, false), (Found(door: second).First, Found(door: second).IsRight));
            CollectionAssert.AreEquivalent(Found().Inside, Found(door: second).Inside);
        }

        // ---- The nearest gap

        // Highest row first, its left column and lowest row at the door's column and the floor.
        private void Drawn(params string[] rows)
        {
            for (int row = 0; row < rows.Length; row++)
                for (int column = 0; column < rows[row].Length; column++)
                    if (rows[row][column] == '#')
                        Put(Door.X + column, Door.Y - 1 + rows.Length - 1 - row);
            Put(ObjectKind.Door, Door.X, Door.Y);
        }

        // As the drawings count: from the door's column and the floor.
        private static Spot? Of(int x, int y) => new Spot(Door.X + x, Door.Y - 1 + y);

        private void HasGap(Spot? gap, int size, int height)
        {
            RoomReport report = Asked();
            Assert.AreEqual((false, false, gap, size, height), (report.WallsClosed, report.TooLarge, report.NearestGap, report.Size, report.Height));
        }

        [Test]
        public void ALowRoomOpenAtItsFarEndHasItsGapThere()
        {
            Drawn(
                "............",
                "##########..",
                "D...........",
                "D...........",
                "############");
            HasGap(Of(9, 1), 16, 2);
        }

        [Test]
        public void AHoleInTheCeiling()
        {
            Drawn(
                "............",
                "#####.######",
                "#..........#",
                "#..........#",
                "D..........#",
                "D..........#",
                "############");
            HasGap(Of(5, 5), 40, 4);
        }

        [Test]
        public void OfTwoHolesTheNearerFirstAndThenTheOther()
        {
            Drawn(
                ".............",
                "#####.######.",
                "#..........#.",
                "#..........#.",
                "D............",
                "D..........#.",
                "#############");
            Furnish(X + 6);
            HasGap(Of(5, 5), 40, 4);
            Assert.AreEqual((true, true, true), (Asked().HasLight, Asked().HasTable, Asked().HasChair));
            Put(Door.X + 5, Door.Y - 1 + 5);
            HasGap(Of(11, 2), 40, 4);
            Put(Door.X + 11, Door.Y - 1 + 2);
            Assert.AreEqual((true, (Spot?)null), (Asked().WallsClosed, Asked().NearestGap));
        }

        [Test]
        public void WithoutItsFarWallThereIsNoSmallGapToName()
        {
            Drawn(
                ".............",
                "###########..",
                "#............",
                "#............",
                "D............",
                "D............",
                "#############");
            Furnish();
            RoomReport report = Asked();
            Assert.AreEqual((false, true, (Spot?)null, 400), (report.WallsClosed, report.TooLarge, report.NearestGap, report.Size));
            Assert.AreEqual((true, true, true), (report.HasLight, report.HasTable, report.HasChair));
        }

        [Test]
        public void AHoleTwoWideIsClosedAsAWholeAlsoWhereOneHalfIsCovered([Values] bool isCovered)
        {
            Room(10, 4);
            Put(X + 4, Y + 4, BlockKind.None);
            Put(X + 5, Y + 4, BlockKind.None);
            if (isCovered)
                Put(X + 4, Y + 5);
            HasGap(new Spot(X + 4, Y + 4), 40, 4);
        }

        [Test]
        public void AHoleThreeWideIsNoGap()
        {
            Room(10, 4);
            for (int x = X + 4; x <= X + 6; x++)
                Put(x, Y + 4, BlockKind.None);
            Assert.AreEqual((true, (Spot?)null), (Asked().TooLarge, Asked().NearestGap));
        }

        [Test]
        public void OfTwoHolesThatAreEquallyNearTheLowerFirst()
        {
            Room(10, 3);
            // Nine steps to each: from the upper half of the door to the ceiling, from the lower to the floor.
            Put(X + 7, Y + 3, BlockKind.None);
            Put(X + 8, Y - 1, BlockKind.None);
            Assert.AreEqual((Spot?)new Spot(X + 8, Y - 1), Asked().NearestGap);
        }

        [Test]
        public void ALargeRoomWithHolesBesideTheDoorIsStillARoom()
        {
            // The open comes in there long before the far end of the room is seen.
            Room(20, 20);
            Put(Door.X, Y + 3, BlockKind.None);
            Put(X + 1, Y - 1, BlockKind.None);
            HasGap(new Spot(X + 1, Y - 1), 400, 20);
            Lacks(Asked(), report => report.WallsClosed);
        }

        [Test]
        public void AHallThatIsClosedIsTooLargeAndHasNoGap()
        {
            Box(41, 20);
            PutDoor(Door.X, Door.Y);
            Furnish();
            RoomReport report = Asked();
            Assert.AreEqual((false, true, (Spot?)null, 400, 6), (report.WallsClosed, report.TooLarge, report.NearestGap, report.Size, report.PassedCount));
        }

        // ---- Back walls

        [Test]
        public void AnyBuiltWallWillDoAlsoSeveral()
        {
            Room(10, 3);
            for (int i = 0; i < 4; i++)
                Back(X + i, Y + 1, (WallKind)((int)WallKind.BuiltStone + i));
            Assert.IsTrue(Asked().IsRoom);
        }

        [TestCase(WallKind.None)]
        [TestCase(WallKind.Stone)]
        [TestCase(WallKind.FrozenSoil)]
        [TestCase(WallKind.Sandstone)]
        public void WhereNobodyBuiltOneItIsMissingTheNearestFirst(WallKind wall)
        {
            Room(10, 3);
            // Seven from the door, all of them but the last: of those the lower first.
            Spot[] missing = { new Spot(X + 6, Y), new Spot(X + 5, Y + 1), new Spot(X + 4, Y + 2), new Spot(X + 9, Y) };
            foreach (Spot spot in missing)
                Back(spot.X, spot.Y, wall);
            foreach (Spot spot in missing)
            {
                Assert.AreEqual((Spot?)spot, Asked().NearestMissingBack);
                Lacks(Asked(), report => report.BackWallsComplete);
                Back(spot.X, spot.Y);
            }
            Assert.AreEqual((true, (Spot?)null), (Asked().IsRoom, Asked().NearestMissingBack));
        }

        [Test]
        public void ItIsMeasuredFromTheDoorAlsoOnItsLeft()
        {
            Box(10, 3, X - 11);
            PutDoor(Door.X, Door.Y);
            Back(X - 3, Y, WallKind.None);
            Back(X - 8, Y, WallKind.None);
            Assert.AreEqual((Spot?)new Spot(X - 3, Y), Asked(Outside).NearestMissingBack);
        }

        // ---- What makes it unsafe

        [TestCase(12, 0, 12)]
        [TestCase(13, 0, null)]
        [TestCase(8, 8, 12)]
        [TestCase(9, 8, null)]
        [TestCase(3, 4, 5)]
        [TestCase(0, 12, 12)]
        [TestCase(0, 13, null)]
        public void SickGroundIsTooNearUpToTwelve(int aside, int up, int? distance)
        {
            foreach ((bool right, bool above) in new[] { (true, true), (true, false), (false, true), (false, false) })
            {
                OpenAir();
                Room(10, 3);
                var spot = new Spot(right ? X + 9 + aside : X - aside, above ? Y + 2 + up : Y - up);
                world[spot] = new Block(BlockKind.Stone).Turned(Sickness.Crumble);
                Assert.AreEqual(distance, Asked().SickDistance, $"{spot}");
                if (distance == null)
                    Assert.IsTrue(Asked().IsRoom);
                else
                    Lacks(Asked(), report => report.SafeFromSickness);
            }
        }

        [TestCase(Sickness.Hush)]
        [TestCase(Sickness.Crumble)]
        [TestCase(Sickness.Hurry)]
        public void EveryEvilCountsAndTheNearestOfAll(Sickness sickness)
        {
            Room(10, 3);
            foreach (int far in new[] { 9, 6, 8 })
                world[new Spot(X + 9 + far, Y + 1)] = new Block(BlockKind.Stone).Turned(sickness);
            Assert.AreEqual(6, Asked().SickDistance);
        }

        [Test]
        public void NoRoomInTheHouseOfABossAndNoDoorEither()
        {
            Room(10, 3);
            void In(bool isUnsafe, params Spot[] place)
            {
                RoomReport report = RoomCheck.FromDoor(world, objects, Door, Inside, spot => place.Contains(spot)).Report;
                Assert.AreEqual((isUnsafe, isUnsafe ? 7 : 8), (report.InBossPlace, report.PassedCount));
            }
            In(true, new Spot(X + 9, Y + 2));
            In(true, Door);
            In(true, new Spot(Door.X, Door.Y + 1));
            In(false, new Spot(X + 10, Y + 2), new Spot(Door.X - 1, Door.Y));
        }

        [Test]
        public void EverythingIsStillToldWhileMuchIsMissing()
        {
            Box(10, 3);
            PutDoor(Door.X, Door.Y);
            Put(ObjectKind.Chair, X + 3, Y);
            Put(X + 10, Y + 1, BlockKind.None);
            Back(X + 2, Y, WallKind.None);
            RoomReport report = RoomCheck.FromDoor(world, objects, Door, Inside, spot => true).Report;
            Assert.AreEqual((true, false, false, true, false, false, true, true), (report.HasDoor, report.HasLight, report.HasTable, report.HasChair,
                report.WallsClosed, report.BackWallsComplete, report.HasGoodSize, report.InBossPlace));
            Assert.AreEqual((3, (Spot?)new Spot(X + 10, Y + 1), (Spot?)new Spot(X + 2, Y)), (report.PassedCount, report.NearestGap, report.NearestMissingBack));
        }

        [Test]
        public void TheNumbersOfResidentsNeverChange() => Assert.AreEqual("None=0 Crumb=1 Peg=2",
            string.Join(" ", Enum.GetValues(typeof(ResidentKind)).Cast<ResidentKind>().Select(one => $"{one}={(int)one}")));
    }
}
