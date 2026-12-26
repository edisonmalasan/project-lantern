using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Crumb moves in: docs/sandbox/ticket-crumb.md, A home for one (#92, slice 2G-4).
    public sealed partial class WorldMessagesTests
    {
        private const int LampX = 163;

        // A room beside its door, ten wide and three high: thirty Spots, the fewest that make one.
        private void House(int door, bool toTheRight = true, int width = 10, bool isDoorAtBothEnds = false, int up = 0)
        {
            int floor = Ground + up, left = toTheRight ? door + 1 : door - width;
            for (int x = left - 1; x <= left + width; x++)
            {
                truth[new Spot(x, floor + 3)] = new Block(BlockKind.Stone);
                for (int y = floor; y < floor + 3; y++)
                    truth[new Spot(x, y)] = x >= left && x < left + width ? default(Block).Walled(WallKind.BuiltBrick)
                        : (x == door || isDoorAtBothEnds) && y < floor + 2 ? default : new Block(BlockKind.Stone);
            }
            if (objects[OnGround(door, up)] == null)
                objects.Put(new WorldObject(ItemKind.Door, OnGround(door, up)));
            if (isDoorAtBothEnds)
                objects.Put(new WorldObject(ItemKind.Door, OnGround(left + width, up)));
            objects.Put(new WorldObject(ItemKind.Lamp, OnGround(left + 5, up)));
            objects.Put(new WorldObject(ItemKind.Table, OnGround(left + 6, up)));
            objects.Put(new WorldObject(ItemKind.Chair, OnGround(left + 8, up)));
        }

        private static Spot OnGround(int x, int up = 0) => new Spot(x, Ground + up);

        // How far over the ground the first lamp's row is.
        private int lampUp;

        // Awake, with the first lamp's waiting place at lamp. Peg is not built yet, so the test makes them by hand.
        private void AtTheLamp(int lamp = LampX, params ResidentState[] who)
        {
            var plan = new WorldPlan
            {
                Surface = new int[truth.Width], LayerBorder = new int[truth.Width],
                Start = OnGround(lamp, lampUp), Belfry = new Area(1, 1, 3, 3)
            };
            plan.Finds.Add(new Find(FindKind.Crumb, OnGround(LampX)));
            typeof(SavedWorld).GetProperty(nameof(SavedWorld.Plan)).SetValue(harbour, plan);
            MethodInfo set = typeof(WorldResidents).GetMethod("Set", BindingFlags.Instance | BindingFlags.NonPublic);
            if (who.Length == 0)
                who = new[] { Waiting(ResidentKind.Crumb, lamp) };
            foreach (ResidentState it in who)
                set.Invoke(harbour.Residents, new object[] { it });
            host = new WorldHost(harbour);
        }

        private static ResidentState Waiting(ResidentKind kind, int x) => new ResidentState(kind, ResidentAct.Waiting, OnGround(x));

        [SetUp]
        public void TheLampStandsOnTheGround() => lampUp = 0;

        private void Reopen()
        {
            harbour = Reopened(harbour);
            (truth, objects, visits, loose) = (harbour.World, harbour.Objects, harbour.Visits, harbour.Loose);
            host = new WorldHost(harbour);
        }

        private void DigAPitUnderTheWay()
        {
            foreach (int x in new[] { 164, 165, 166 })
                for (int y = -3; y < 0; y++)
                    Becomes(OnGround(x, y), default);
        }

        private ResidentState Walker => host.Crumb.Value;
        private ResidentState Peg => harbour.Residents.All[ResidentKind.Peg];
        private RoomReport Card(int door) => harbour.Rooms.ReportFor(OnGround(door), door + 0.5f);

        private (ResidentAct, Spot?, bool) Intention(ResidentState it) => (it.Act, it.Door, it.Right);

        // As a player's digging does it: it loses its hold. The Blocks are as before at once.
        private void TakeAway(int x)
        {
            Spot below = OnGround(x, -1), above = OnGround(x, 2);
            Block floor = truth[below], lintel = truth[above];
            truth[below] = truth[above] = default;
            objects.LetGo(below, loose);
            (truth[below], truth[above]) = (floor, lintel);
            Assert.IsNull(objects[OnGround(x)]);
        }

        // The way there and back is cut, up to the top of the World so that nothing climbs over.
        private void Plug(int x, bool gone = false)
        {
            for (int y = Ground; y < truth.Height; y++)
                Becomes(new Spot(x, y), gone ? default : new Block(BlockKind.Stone));
        }

        [Test]
        public void MoveInShowsWhoIsComingAtBothDoorsAndThenWhoLivesThere()
        {
            House(170, isDoorAtBothEnds: true);
            AtTheLamp(153);
            int saves = 0, near = 0, far = 0, waits = 0;
            host.ResidentChanged += () => saves++;
            harbour.Clock.Passes(WorldClock.DayLasts);
            Pc wick = JoinedHere(2, 168.5f, NewCharacter("Wick"));
            Pc reed = Connect(1, 182.5f);
            wick.Guest.BakerMovedIn += () => near++;
            reed.Guest.BakerMovedIn += () => far++;
            reed.Guest.BakerWaits += () => waits++;
            reed.Guest.Join();
            Play(1);
            Opens(wick, OnGround(170));
            Opens(reed, OnGround(181));
            Assert.AreEqual((ResidentKind.Crumb, ResidentKind.Crumb), (wick.Guest.DoorSays.WaitingResident, reed.Guest.DoorSays.WaitingResident));
            Assert.AreEqual((ResidentKind.None, 0L), (reed.Guest.DoorSays.Resident, reed.Guest.DoorSays.MovedInBright), "not theirs yet");
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(170), true), Intention(reed.Guest.Residents[ResidentKind.Crumb]));
            Assert.AreEqual(0, saves, "setting out is no moment to save");

            Play(5);
            foreach (RoomReport says in new[] { wick.Guest.DoorSays, reed.Guest.DoorSays })
                Assert.AreEqual((ResidentKind.Crumb, 2L, ResidentKind.None), (says.Resident, says.MovedInBright, says.WaitingResident));
            Assert.AreEqual((ResidentAct.Housed, OnGround(171)), (Walker.Act, Walker.Feet));
            Assert.AreEqual(ResidentAct.Housed, reed.Guest.Residents[ResidentKind.Crumb].Act);
            Assert.AreEqual((1, 1, 1, 0), (saves, near, far, waits));

            int late = 0;
            Pc third = Connect(3);
            third.Guest.BakerMovedIn += () => late++;
            third.Guest.Join();
            Play(5);
            Assert.AreEqual((ResidentAct.Housed, 0, 1), (third.Guest.Residents[ResidentKind.Crumb].Act, late, far));
        }

        [Test]
        public void MoveInIsHeardByWhoeverJoinsOnTheWayThere()
        {
            House(180);
            AtTheLamp();
            Play(1);
            int heard = 0;
            Pc reed = Connect(1);
            reed.Guest.BakerMovedIn += () => heard++;
            reed.Guest.Join();
            Play(1);
            ResidentState seen = reed.Guest.Residents[ResidentKind.Crumb];
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(180), true), Intention(seen));
            Assert.IsTrue(seen.Next.HasValue);
            Play(5);
            Assert.AreEqual((ResidentAct.Housed, 1), (reed.Guest.Residents[ResidentKind.Crumb].Act, heard));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void MoveInAtTheLampItselfIsHeardToo(bool isStillWalking)
        {
            House(170);
            if (!isStillWalking)
                TakeAway(179);
            AtTheLamp(171, new ResidentState(ResidentKind.Crumb, isStillWalking ? ResidentAct.ToLamp : ResidentAct.Waiting,
                OnGround(isStillWalking ? 175 : 171)));
            int heard = 0, waits = 0;
            Pc reed = Connect(1);
            reed.Guest.BakerMovedIn += () => heard++;
            reed.Guest.BakerWaits += () => waits++;
            reed.Guest.Join();
            Play(2);
            if (!isStillWalking)
                objects.Put(new WorldObject(ItemKind.Chair, OnGround(179)));
            Play(2);
            Assert.AreEqual((ResidentAct.Housed, OnGround(171), 1, 0), (Walker.Act, Walker.Feet, heard, waits));
        }

        [TestCase("chair")]
        [TestCase("wall")]
        [TestCase("back wall")]
        public void MoveInTakesARoomFinishedLaterWithoutAnybodyReadingACard(string missing)
        {
            House(170);
            var far = OnGround(181, 1);
            var bare = OnGround(174, 1);
            if (missing == "chair")
                TakeAway(179);
            else if (missing == "wall")
                truth[far] = default;
            else
                truth[bare] = default;
            AtTheLamp();
            Play(3);
            Assert.AreEqual((ResidentAct.Waiting, OnGround(LampX)), (Walker.Act, Walker.Feet));

            if (missing == "chair")
                objects.Put(new WorldObject(ItemKind.Chair, OnGround(179)));
            else if (missing == "wall")
                Becomes(far, new Block(BlockKind.Stone));
            else
                Becomes(bare, default(Block).Walled(WallKind.BuiltBrick));
            Play(3);
            Assert.AreEqual(ResidentAct.Housed, Walker.Act);
            Assert.AreEqual(ResidentKind.Crumb, Card(170).Resident);
        }

        [Test]
        public void MoveInIsChosenOnlyOnceAtTheLampAndThenNobodySpeaksOfWaiting()
        {
            House(140, toTheRight: false);
            AtTheLamp(LampX, new ResidentState(ResidentKind.Crumb, ResidentAct.ToLamp, OnGround(200)));
            int waits = 0;
            Pc reed = Joined(1, 141.5f);
            reed.Guest.BakerWaits += () => waits++;
            Opens(reed, OnGround(140));
            // Six seconds have passed, and they are still on the way to the lamp.
            Assert.AreEqual((ResidentAct.ToLamp, ResidentKind.None), (Walker.Act, reed.Guest.DoorSays.WaitingResident));
            Play(5);
            Assert.AreEqual((ResidentAct.ToRoom, ResidentKind.Crumb), (Walker.Act, reed.Guest.DoorSays.WaitingResident));
            Play(8);
            Assert.AreEqual((ResidentAct.Housed, OnGround(139), 0), (Walker.Act, Walker.Feet, waits));
        }

        [TestCase(163, 170, true)]
        [TestCase(190, 181, false)]
        public void MoveInTakesTheShorterWayOfTwoDoors(int lamp, int door, bool right)
        {
            House(170, isDoorAtBothEnds: true);
            AtTheLamp(lamp);
            host.Tick(0.1);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(door), right), Intention(Walker));
        }

        [TestCase(163, 156, false, TestName = "MoveInOfTwoRoomsAsFarTakesTheLowerColumn")]
        [TestCase(164, 170, true, TestName = "MoveInOfTwoRoomsTakesTheNearer")]
        public void MoveInChoosesBetweenTwoRooms(int lamp, int door, bool right)
        {
            House(170);
            House(156, toTheRight: false);
            AtTheLamp(lamp);
            host.Tick(0.1);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(door), right), Intention(Walker));
        }

        [Test]
        public void MoveInOfTheTwoSidesOfOneDoorTakesTheLeft()
        {
            House(LampX);
            House(LampX, toTheRight: false);
            // The second House has put the door anew, with a room on each side.
            AtTheLamp();
            host.Tick(0.1);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(LampX), false), Intention(Walker));
            host.Tick(2);
            Assert.AreEqual(ResidentAct.Housed, Walker.Act);
            Assert.Less(harbour.Rooms.HomeOf(ResidentKind.Crumb).Value.X, LampX);
        }

        [Test]
        public void MoveInOfTwoDoorsInOneColumnAsFarTakesTheLowerRow()
        {
            House(170);
            House(170, up: 4);
            // Stairs of boards, as far down to the one door as up to the other.
            truth[OnGround(160, 1)] = new Block(BlockKind.Stone);
            truth[OnGround(161, 0)] = truth[OnGround(161, 2)] = new Block(BlockKind.Stone, BlockShape.Platform);
            for (int x = 162; x < 170; x++)
                truth[OnGround(x, 3)] = new Block(BlockKind.Stone, BlockShape.Platform);
            lampUp = 2;
            AtTheLamp(160, new ResidentState(ResidentKind.Crumb, ResidentAct.Waiting, OnGround(160, 2)));
            host.Tick(0.1);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(170), true), Intention(Walker));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void MoveInPromisesOneRoomToOneOfTwoAlsoByItsOtherDoor(bool isThereASecondRoom)
        {
            House(170, isDoorAtBothEnds: true);
            if (isThereASecondRoom)
                House(150, toTheRight: false);
            AtTheLamp(LampX, Waiting(ResidentKind.Peg, LampX), Waiting(ResidentKind.Crumb, LampX));
            host.Tick(0.1);
            // Crumb first, by their number.
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(170), true), Intention(Walker));
            Assert.AreEqual(isThereASecondRoom ? (ResidentAct.ToRoom, (Spot?)OnGround(150), false) : (ResidentAct.Waiting, (Spot?)null, false),
                Intention(Peg));
            Assert.AreEqual((ResidentKind.Crumb, ResidentKind.Crumb), (Card(170).WaitingResident, Card(181).WaitingResident));
            host.Tick(8);
            Assert.AreEqual(ResidentKind.Crumb, Card(181).Resident);
            Assert.AreEqual(isThereASecondRoom ? ResidentAct.Housed : ResidentAct.Waiting, Peg.Act);
            if (isThereASecondRoom)
                Assert.AreEqual(ResidentKind.Peg, Card(150).Resident);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void MoveInGivesWayToWhoeverGetsThereFirst(bool isThereASecondRoom)
        {
            House(170);
            if (isThereASecondRoom)
                House(150, toTheRight: false);
            AtTheLamp();
            Pc reed = Connect(1, 168.5f);
            int heard = 0;
            reed.Guest.BakerMovedIn += () => heard++;
            reed.Guest.Join();
            Play(1);
            Opens(reed, OnGround(170));
            Assert.AreEqual(ResidentKind.Crumb, reed.Guest.DoorSays.WaitingResident);
            Assert.AreEqual(Refusal.None, harbour.Rooms.Assign(ResidentKind.Peg, OnGround(170), 172));
            Play(0.3);
            Assert.AreEqual((ResidentKind.Peg, ResidentKind.None), (reed.Guest.DoorSays.Resident, reed.Guest.DoorSays.WaitingResident));
            Assert.AreEqual(isThereASecondRoom ? (ResidentAct.ToRoom, (Spot?)OnGround(150), false) : (ResidentAct.ToLamp, (Spot?)null, false),
                Intention(Walker));
            Play(10);
            Assert.AreEqual(isThereASecondRoom ? (ResidentAct.Housed, 1) : (ResidentAct.Waiting, 0), (Walker.Act, heard));
            Assert.AreEqual(isThereASecondRoom ? OnGround(149) : OnGround(LampX), Walker.Feet);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void MoveInTurnsBackHalfwayWhenSomebodyElseGetsTheRoom(bool isThereASecondRoom)
        {
            House(180);
            if (isThereASecondRoom)
                House(140, toTheRight: false);
            AtTheLamp();
            Play(1);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(180), true), Intention(Walker));
            Assert.AreEqual(Refusal.None, harbour.Rooms.Assign(ResidentKind.Peg, OnGround(180), 182));
            Play(0.3);
            Assert.Less(Walker.Feet.X, 175, "still far from the door");
            Assert.AreEqual(isThereASecondRoom ? (ResidentAct.ToRoom, (Spot?)OnGround(140), false) : (ResidentAct.ToLamp, (Spot?)null, false),
                Intention(Walker));
        }

        [Test]
        public void MoveInWaitsWhenTheRouteBreaksAndGoesAgainWhenItIsOpen()
        {
            House(190);
            AtTheLamp();
            int waits = 0, saves = 0;
            host.ResidentChanged += () => saves++;
            Pc reed = Connect(1, 188.5f);
            reed.Guest.BakerWaits += () => waits++;
            reed.Guest.Join();
            Play(0.6);
            Opens(reed, OnGround(190));
            Assert.AreEqual(ResidentKind.Crumb, reed.Guest.DoorSays.WaitingResident);
            // Too far from the door for the room to hear of it.
            Plug(175);
            Play(1);
            Assert.AreEqual((ResidentKind.None, ResidentKind.None), (reed.Guest.DoorSays.WaitingResident, reed.Guest.DoorSays.Resident),
                "a room cut off stays free, and the card hears it though the room has not changed");
            Play(8);
            Assert.AreEqual((ResidentAct.Waiting, OnGround(LampX), 1), (Walker.Act, Walker.Feet, waits));
            Plug(175, gone: true);
            Play(10);
            Assert.AreEqual((ResidentAct.Housed, OnGround(191)), (Walker.Act, Walker.Feet));
            Assert.AreEqual(ResidentKind.Crumb, reed.Guest.DoorSays.Resident);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void MoveInDropsADoorThatIsTakenAway(bool isThereASecondRoom)
        {
            House(170);
            if (isThereASecondRoom)
                House(150, toTheRight: false);
            AtTheLamp();
            host.Tick(0.1);
            host.Tick(0.6);
            WorldObject door = objects[OnGround(170)];
            TakeAway(170);
            host.Tick(0.7);
            Assert.AreEqual(isThereASecondRoom ? (ResidentAct.ToRoom, (Spot?)OnGround(150), false) : (ResidentAct.ToLamp, (Spot?)null, false),
                Intention(Walker));
            objects.Put(door);
            host.Tick(12);
            // Once chosen they keep to their choice; with none they come back for the door that is back.
            Assert.AreEqual((ResidentAct.Housed, OnGround(isThereASecondRoom ? 149 : 171)), (Walker.Act, Walker.Feet));
            Assert.AreEqual(ResidentKind.Crumb, Card(isThereASecondRoom ? 150 : 170).Resident);
        }

        [Test]
        public void MoveInNeedsTheSpotInsideTheDoorToBeClearOnArrival()
        {
            // Thirty-three Spots: one Block inside and it is still a room.
            House(170, width: 11);
            AtTheLamp();
            host.Tick(0.6);
            Becomes(OnGround(171), new Block(BlockKind.Stone));
            host.Tick(8);
            Assert.IsTrue(Card(170).IsRoom);
            Assert.AreEqual((ResidentAct.Waiting, ResidentKind.None), (Walker.Act, Card(170).Resident));
        }

        [Test]
        public void MoveInNeedsAFloorJustInsideTheDoor()
        {
            House(170);
            // A floor one row lower, and a firm Block to cling to beside the place where one would step in.
            for (int x = 171; x <= 180; x++)
                truth[OnGround(x, -1)] = default(Block).Walled(WallKind.BuiltBrick);
            truth[OnGround(172)] = new Block(BlockKind.Stone);
            AtTheLamp();
            host.Tick(0.1);
            host.Tick(8);
            Assert.IsTrue(Card(170).IsRoom);
            Assert.AreEqual((ResidentAct.Waiting, ResidentKind.None), (Walker.Act, Card(170).Resident));
        }

        [Test]
        public void MoveInLooksAgainWhenABossNoLongerHasThePlace()
        {
            House(170);
            AtTheLamp();
            host.SetBoss(new BossState(7, new Area(0, 0, 9, 9), BossPhase.Waiting, 0, 1, 100, 0));
            host.BossKeeps(7, new Area(175, Ground, 1, 1));
            host.Tick(3);
            Assert.AreEqual(ResidentAct.Waiting, Walker.Act);
            host.BossKeeps(7, new Area(0, 0, 1, 1));
            host.Tick(3.1);
            Assert.AreEqual(ResidentAct.ToRoom, Walker.Act);
        }

        [Test]
        public void MoveInLooksAgainWhenSomebodyMovesOut()
        {
            House(170);
            AtTheLamp();
            Assert.AreEqual(Refusal.None, harbour.Rooms.Assign(ResidentKind.Peg, OnGround(170), 172));
            host.Tick(3);
            Assert.AreEqual(ResidentAct.Waiting, Walker.Act);
            harbour.Rooms.Vacate(ResidentKind.Peg);
            host.Tick(3.1);
            Assert.AreEqual(ResidentAct.ToRoom, Walker.Act);
        }

        [Test]
        public void MoveInKeepsTheWayInTheFileWhileTheGroundGivesOut()
        {
            House(170);
            AtTheLamp();
            host.Tick(0.1);
            host.Tick(0.6);
            Assert.AreEqual(OnGround(165), Walker.Feet);
            DigAPitUnderTheWay();
            host.Tick(0.7);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(165, -1)), (Walker.Act, Walker.Next));
            Assert.AreEqual(0x84, harbour.Residents.Pack()[2]);
            Assert.AreEqual(ResidentKind.Crumb, Card(170).WaitingResident);
            Reopen();
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(170), true), Intention(Walker));
            Assert.AreEqual(0x84, harbour.Residents.Pack()[2]);
            host.Tick(0.1);
            host.Tick(8);
            Assert.AreEqual((ResidentAct.Housed, OnGround(171)), (Walker.Act, Walker.Feet));
        }

        [TestCase(true, false)]
        [TestCase(true, true)]
        [TestCase(false, false)]
        [TestCase(false, true)]
        public void MoveInChoosesAgainOnLandingWhenTheRoomWentInMidAir(bool isTheDoorGone, bool isReopened)
        {
            House(170);
            House(150, toTheRight: false);
            AtTheLamp();
            host.Tick(0.1);
            host.Tick(0.6);
            DigAPitUnderTheWay();
            host.Tick(0.7);
            TakeAway(isTheDoorGone ? 170 : 179);
            host.Tick(0.8);
            // Still in the air: the file keeps where they were going, but the room is promised to nobody.
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(170), true), Intention(Walker));
            Assert.IsTrue(Walker.Next.HasValue);
            if (!isTheDoorGone)
                Assert.AreEqual(ResidentKind.None, Card(170).WaitingResident);
            if (isReopened)
                Reopen();
            host.Tick(2);
            host.Tick(30);
            Assert.AreEqual((ResidentAct.Housed, OnGround(149)), (Walker.Act, Walker.Feet));
            Assert.AreEqual(ResidentKind.Crumb, Card(150).Resident);
        }

        [Test]
        public void MoveInPromisesNothingByADoorThatIsGone()
        {
            House(170, isDoorAtBothEnds: true);
            AtTheLamp();
            host.Tick(0.1);
            host.Tick(0.6);
            DigAPitUnderTheWay();
            host.Tick(0.7);
            Assert.AreEqual(ResidentKind.Crumb, Card(181).WaitingResident);
            TakeAway(170);
            Becomes(OnGround(170), new Block(BlockKind.Stone));
            Becomes(OnGround(170, 1), new Block(BlockKind.Stone));
            host.Tick(0.8);
            Assert.AreEqual((true, ResidentKind.None), (Card(181).IsRoom, Card(181).WaitingResident));
        }

        [Test]
        public void MoveInIsNotChosenOnLandingFromAFallOnTheWayToTheLamp()
        {
            House(150, toTheRight: false);
            AtTheLamp(LampX, new ResidentState(ResidentKind.Crumb, ResidentAct.ToLamp, OnGround(167)));
            host.Tick(0.1);
            host.Tick(0.6);
            DigAPitUnderTheWay();
            host.Tick(0.7);
            // Falling, on the way to the lamp.
            Assert.AreEqual(0x82, harbour.Residents.Pack()[2]);
            Reopen();
            host.Tick(1);
            // Three rows down, and not yet back at the lamp.
            host.Tick(1.76);
            Assert.AreEqual((ResidentAct.ToLamp, (Spot?)null, Ground - 3), (Walker.Act, Walker.Door, Walker.Feet.Y));
        }

        [Test]
        public void MoveInWakesWhoeverPassedARoomByWhenItIsGivenUpLaterInTheSameTick()
        {
            House(170);
            AtTheLamp(LampX, new ResidentState(ResidentKind.Peg, ResidentAct.ToRoom, OnGround(155), OnGround(170), true),
                Waiting(ResidentKind.Crumb, LampX));
            host.Tick(0.1);
            Assert.AreEqual(ResidentAct.Waiting, Walker.Act);
            // Only Peg's way is cut. Crumb looks first and still finds the room promised.
            Plug(158);
            host.Tick(0.2);
            Assert.AreEqual(((Spot?)null, ResidentAct.Waiting), (Peg.Door, Walker.Act));
            host.Tick(0.3);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(170), true), Intention(Walker));
            Assert.AreEqual(ResidentKind.Crumb, Card(170).WaitingResident);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void MoveInLeavesAMergedRoomToTheFirstOfTwo(bool isAllInOneUpdate)
        {
            // Two rooms with one wall between them. Peg is nearer to theirs.
            House(170);
            House(192, toTheRight: false);
            AtTheLamp(LampX, new ResidentState(ResidentKind.Crumb, ResidentAct.ToRoom, OnGround(LampX), OnGround(170), true),
                new ResidentState(ResidentKind.Peg, ResidentAct.ToRoom, OnGround(197), OnGround(192), false));
            host.Tick(0.1);
            for (int y = 0; y < 3; y++)
                Becomes(OnGround(181, y), default(Block).Walled(WallKind.BuiltBrick));
            if (!isAllInOneUpdate)
            {
                host.Tick(0.2);
                Assert.AreEqual(((Spot?)null, (Spot?)OnGround(170)), (Peg.Door, Walker.Door));
                Assert.AreEqual(ResidentKind.Crumb, Card(192).WaitingResident);
            }
            host.Tick(30);
            Assert.AreEqual((ResidentAct.Housed, OnGround(171)), (Walker.Act, Walker.Feet));
            Assert.AreEqual((ResidentAct.Waiting, OnGround(LampX)), (Peg.Act, Peg.Feet));
            Assert.AreEqual(ResidentKind.Crumb, Card(192).Resident);
            Assert.IsNull(harbour.Rooms.HomeOf(ResidentKind.Peg));
        }

        [Test]
        public void MoveInDecidesAgainAtOnceWhenTheRoomIsRefused()
        {
            House(170);
            AtTheLamp();
            Pc reed = Connect(1, 178.5f);
            reed.Guest.Join();
            Play(0.6);
            // A wall that goes without a word, so that only the moving in itself can find out.
            truth[OnGround(181, 1)] = default;
            while (Walker.Door != null)
            {
                Assert.Less(now, 20);
                PlayATick();
                Assert.IsTrue(!Walker.Next.HasValue || now < Walker.Since + ResidentState.StepSeconds, "a step is told when it is taken");
            }
            Assert.AreEqual((ResidentAct.ToLamp, OnGround(171), (Spot?)OnGround(170)), (Walker.Act, Walker.Feet, Walker.Next));
            Play(0.1);
            ResidentState seen = reed.Guest.Residents[ResidentKind.Crumb];
            Assert.AreEqual((ResidentAct.ToLamp, OnGround(171), (Spot?)OnGround(170)), (seen.Act, seen.Feet, seen.Next));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void MoveInSavesTheArrivalAtTheLampOnce(bool isAllInOneUpdate)
        {
            House(170);
            AtTheLamp(LampX, new ResidentState(ResidentKind.Crumb, ResidentAct.ToLamp, OnGround(166)));
            int saves = 0;
            host.ResidentChanged += () => saves++;
            host.Tick(0.1);
            if (!isAllInOneUpdate)
            {
                host.Tick(0.9);
                Assert.AreEqual((ResidentAct.ToRoom, 1), (Walker.Act, saves));
            }
            host.Tick(10);
            Assert.AreEqual((ResidentAct.Housed, isAllInOneUpdate ? 1 : 2), (Walker.Act, saves));
        }

        [Test]
        public void MoveInLooksAtNoRoomAnewWhileSomebodyDigsFarAway()
        {
            House(170);
            TakeAway(179);
            House(150, toTheRight: false);
            TakeAway(148);
            AtTheLamp();
            host.Tick(0.1);
            int looks = harbour.Rooms.Looks, searches = host.Searches;
            Assert.AreEqual(2, looks);
            for (int i = 0; i < 10; i++)
            {
                Becomes(OnGround(230 + i, -1), default);
                host.Tick(1 + i);
            }
            // The way is searched again each time, once, and no room.
            Assert.AreEqual((looks, searches + 10), (harbour.Rooms.Looks, host.Searches));
            objects.Put(new WorldObject(ItemKind.Chair, OnGround(179)));
            host.Tick(20);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(170), true), Intention(Walker));
            Assert.AreEqual(looks + 1, harbour.Rooms.Looks);
        }

        [Test]
        public void MoveInFindsTheWayThatADigFarAwayOpens()
        {
            House(200);
            Plug(172);
            AtTheLamp();
            host.Tick(0.1);
            Assert.AreEqual(ResidentAct.Waiting, Walker.Act);
            Plug(172, gone: true);
            host.Tick(1);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(200), true), Intention(Walker));
        }

        [Test]
        public void MoveInLooksAtNoRoomWithoutAFloorAndAWallInsideTheDoor()
        {
            objects.Put(new WorldObject(ItemKind.Door, OnGround(170)));
            House(150, toTheRight: false);
            truth[OnGround(149, -1)] = default;
            AtTheLamp();
            host.Tick(0.1);
            Assert.AreEqual((ResidentAct.Waiting, 0), (Walker.Act, harbour.Rooms.Looks));
        }

        [Test]
        public void MoveInNeverTakesOneSideOfADoorForTheOther()
        {
            // A built wall on the open side too, so that it is looked at.
            House(170);
            truth[OnGround(169)] = default(Block).Walled(WallKind.BuiltBrick);
            AtTheLamp();
            host.Tick(0.1);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(170), true), Intention(Walker));
        }

        [Test]
        public void MoveInKeepsTheHomeAndItsDayWhileAWallIsRepaired()
        {
            House(170);
            AtTheLamp();
            harbour.Clock.Passes(WorldClock.DayLasts);
            Pc reed = Connect(1, 168.5f);
            int heard = 0, waits = 0;
            reed.Guest.BakerMovedIn += () => heard++;
            reed.Guest.BakerWaits += () => waits++;
            reed.Guest.Join();
            Play(5);
            Opens(reed, OnGround(170));
            harbour.Clock.Passes(2 * WorldClock.DayLasts);
            Becomes(OnGround(181, 1), default);
            Play(3);
            RoomReport says = reed.Guest.DoorSays;
            Assert.AreEqual((false, ResidentKind.Crumb, 2L, ResidentKind.None),
                (says.IsRoom, says.Resident, says.MovedInBright, says.WaitingResident));
            Assert.AreEqual((ResidentAct.Housed, OnGround(171)), (Walker.Act, Walker.Feet));
            Becomes(OnGround(181, 1), new Block(BlockKind.Stone));
            Play(3);
            says = reed.Guest.DoorSays;
            Assert.AreEqual((true, ResidentKind.Crumb, 2L), (says.IsRoom, says.Resident, says.MovedInBright));
            Assert.AreEqual((1, 0), (heard, waits));
        }

        [Test]
        public void MoveInIsStillTheSameDayWhenTheWorldIsOpenedLater()
        {
            House(170);
            AtTheLamp();
            harbour.Clock.Passes(2 * WorldClock.DayLasts);
            host.Tick(0.1);
            host.Tick(5);
            harbour.Clock.Passes(3 * WorldClock.DayLasts);
            harbour = Reopened(harbour);
            (truth, objects, visits, loose) = (harbour.World, harbour.Objects, harbour.Visits, harbour.Loose);
            host = new WorldHost(harbour);
            int heard = 0;
            Pc reed = Connect(1, 168.5f);
            reed.Guest.BakerMovedIn += () => heard++;
            reed.Guest.Join();
            Play(5);
            Opens(reed, OnGround(170));
            Assert.AreEqual((ResidentKind.Crumb, 3L), (reed.Guest.DoorSays.Resident, reed.Guest.DoorSays.MovedInBright));
            Assert.AreEqual((ResidentAct.Housed, OnGround(171), 0), (reed.Guest.Residents[ResidentKind.Crumb].Act, Walker.Feet, heard));
        }

        [Test]
        public void MoveInGoesOnAfterTheWorldIsOpenedOnTheWay()
        {
            House(175);
            AtTheLamp();
            host.Tick(0.1);
            host.Tick(1);
            harbour = Reopened(harbour);
            (truth, objects, visits, loose) = (harbour.World, harbour.Objects, harbour.Visits, harbour.Loose);
            host = new WorldHost(harbour);
            Assert.AreEqual((ResidentAct.ToRoom, (Spot?)OnGround(175), true), Intention(Walker));
            Assert.AreEqual(ResidentKind.Crumb, Card(175).WaitingResident, "before anybody takes a step");
            int heard = 0;
            Pc reed = Connect(1, 173.5f);
            reed.Guest.BakerMovedIn += () => heard++;
            reed.Guest.Join();
            Play(8);
            Assert.AreEqual((ResidentAct.Housed, OnGround(176), 1), (Walker.Act, Walker.Feet, heard));
        }
    }
}
