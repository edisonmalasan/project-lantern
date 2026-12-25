using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The card of a door, over a slow line that loses messages: docs/sandbox/ticket-rooms.md (#90). What a room is, is
    // RoomCheckTests' matter, and who lives there that of WorldRoomsTests.
    public sealed partial class WorldMessagesTests
    {
        // The room is 10 wide and 3 high. They stand in it, and its door is at its left.
        private const int RoomX = 158;
        private static readonly Spot RoomDoor = new Spot(RoomX - 1, Ground), FarWall = new Spot(RoomX + 10, Ground + 1);

        private void ARoomRoundThem()
        {
            for (int x = RoomX - 1; x <= RoomX + 10; x++)
            {
                truth[new Spot(x, Ground + 3)] = new Block(BlockKind.Stone);
                for (int y = Ground; y < Ground + 3; y++)
                    truth[new Spot(x, y)] = x < RoomX ? y < Ground + 2 ? default : new Block(BlockKind.Stone)
                        : x == RoomX + 10 ? new Block(BlockKind.Stone)
                        : default(Block).Walled(WallKind.BuiltBrick);
            }
            objects.Put(new WorldObject(ItemKind.Door, RoomDoor));
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(RoomX + 5, Ground)));
            objects.Put(new WorldObject(ItemKind.Table, new Spot(RoomX + 6, Ground)));
            objects.Put(new WorldObject(ItemKind.Chair, new Spot(RoomX + 8, Ground)));
        }

        // Something else than a player did it.
        private void Becomes(Spot spot, Block block)
        {
            truth[spot] = block;
            host.Changed(spot);
        }

        private void Opens(Pc pc, Spot? door = null)
        {
            Assert.AreEqual(Refusal.None, pc.Guest.WatchDoor(door ?? RoomDoor, pc.Body));
            Play(1);
        }

        private int CardsTold(Pc pc) => pc.ToGuest.Sent.Count(message => message[0] == 131);

        private static string All(RoomReport one) => string.Join(" ", typeof(RoomReport).GetProperties().Select(what => $"{what.Name}={what.GetValue(one)}"));

        [Test]
        public void TheCardSaysOnEveryPcWhatTheHostKnows([Values(0, 1, 2)] int how)
        {
            ARoomRoundThem();
            if (how > 0)
            {
                harbour.Clock.Passes(2 * WorldClock.DayLasts);
                Assert.AreEqual(Refusal.None, harbour.Rooms.Assign(ResidentKind.Peg, RoomDoor, RoomX + 2));
            }
            if (how > 1)
            {
                truth[FarWall] = default;
                truth[new Spot(RoomX + 3, Ground + 1)] = default;
                truth[new Spot(RoomX + 14, Ground)] = new Block(BlockKind.Stone).Turned(Sickness.Hurry);
                host.SetBoss(new BossState(7, new Area(0, 0, 9, 9), BossPhase.Waiting, 0, 1, 100, 0));
                host.BossKeeps(7, new Area(RoomX, Ground, 1, 1));
            }
            Pc reed = Joined(1), wick = JoinedHere(2, 159.5f, NewCharacter("Wick"));
            Opens(reed);
            Opens(wick, new Spot(RoomDoor.X, Ground + 1));

            string expected = All(harbour.Rooms.ReportFor(RoomDoor, 160));
            Assert.AreEqual((expected, expected), (All(reed.Guest.DoorSays), All(wick.Guest.DoorSays)));
            RoomReport says = reed.Guest.DoorSays;
            Assert.AreEqual((how < 2, 30, 3), (says.IsRoom, says.Size, says.Height));
            Assert.AreEqual(how == 0 ? (ResidentKind.None, 0L) : (ResidentKind.Peg, 3L), (says.Resident, says.MovedInBright));
            if (how == 2)
                Assert.AreEqual(((Spot?)FarWall, (Spot?)new Spot(RoomX + 3, Ground + 1), (int?)5, true, 5),
                    (says.NearestGap, says.NearestMissingBack, says.SickDistance, says.InBossPlace, says.PassedCount));
        }

        [Test]
        public void ThePicturesChangeWhileSomebodyBuilds()
        {
            ARoomRoundThem();
            truth[FarWall] = default;
            truth[new Spot(RoomX + 3, Ground + 1)] = default;
            var bag = With(new Stack(ItemKind.Brick, 5), new Stack(ItemKind.BrickWall, 5), new Stack(ItemKind.Chair, 1));
            Pc reed = Joined(1, 164.5f, bag);
            // The chair is taken away first: then all three are missing.
            Assert.AreEqual(Refusal.None, reed.Guest.TakeObject(new Spot(RoomX + 8, Ground), reed.Body));
            Play(1);
            reed.Body = new Body(161.5f, reed.Body.Y, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Play(2);
            Opens(reed);
            Assert.AreEqual((5, 1), (reed.Guest.DoorSays.PassedCount, CardsTold(reed)));

            int Place(ItemKind kind) => Enumerable.Range(0, Bag.Places).First(place => reed.Character.Bag[place].Thing?.Kind == kind);
            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(Place(ItemKind.Chair), new Spot(RoomX, Ground), reed.Body, Nobody));
            Play(1);
            Assert.AreEqual((true, 6), (reed.Guest.DoorSays.HasChair, reed.Guest.DoorSays.PassedCount));
            Assert.AreEqual(Refusal.None, reed.Guest.PlaceWall(new Spot(RoomX + 3, Ground + 1), WallKind.BuiltBrick, reed.Body));
            Play(1);
            Assert.AreEqual((true, 7), (reed.Guest.DoorSays.BackWallsComplete, reed.Guest.DoorSays.PassedCount));
            reed.Body = new Body(165.5f, reed.Body.Y, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Assert.AreEqual(Refusal.None, reed.Guest.Place(Place(ItemKind.Brick), FarWall, BlockShape.Full, reed.Body, Nobody));
            Play(1);
            Assert.AreEqual((true, 8, 4), (reed.Guest.DoorSays.IsRoom, reed.Guest.DoorSays.PassedCount, CardsTold(reed)), "once for each");
            Play(5);
            Assert.AreEqual(4, CardsTold(reed), "and nothing while nothing changes");
        }

        [Test]
        public void ADoorInTheOpenSaysOnEveryPcThatThereIsTooMuchBehindIt()
        {
            objects.Put(new WorldObject(ItemKind.Door, RoomDoor));
            Pc reed = Joined(1), wick = JoinedHere(2, 159.5f, NewCharacter("Wick"));
            Opens(reed);
            Opens(wick);
            Assert.AreEqual((true, true), (reed.Guest.DoorSays.TooLarge, wick.Guest.DoorSays.TooLarge));
            Assert.AreEqual(All(harbour.Rooms.ReportFor(RoomDoor, 160)), All(reed.Guest.DoorSays));
        }

        [Test]
        public void WhoMovesInIsToldToWhoLooks()
        {
            ARoomRoundThem();
            Pc reed = Joined(1);
            Opens(reed);
            harbour.Rooms.Assign(ResidentKind.Crumb, RoomDoor, RoomX + 2);
            Play(1);
            Assert.AreEqual((ResidentKind.Crumb, 1L), (reed.Guest.DoorSays.Resident, reed.Guest.DoorSays.MovedInBright));
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        public void TwoWhoLookAreEachToldAndOneMayStop(bool isTheOthersDoorAnother, bool isTheirConnectionLost)
        {
            ARoomRoundThem();
            var second = new Spot(RoomX + 10, Ground);
            truth[second] = truth[new Spot(second.X, Ground + 1)] = default;
            objects.Put(new WorldObject(ItemKind.Door, second));
            Pc reed = Joined(1), wick = Joined(2, 165.5f);
            Opens(reed);
            if (!isTheOthersDoorAnother)
                wick.Body = reed.Body;
            host.See(2, wick.Body);
            Opens(wick, isTheOthersDoorAnother ? second : RoomDoor);
            Assert.AreEqual((true, true), (reed.Guest.DoorSays.IsRoom, wick.Guest.DoorSays.IsRoom));

            var hole = new Spot(RoomX + 4, Ground + 3);
            Becomes(hole, default);
            Play(1);
            Assert.AreEqual(((Spot?)hole, (Spot?)hole), (reed.Guest.DoorSays.NearestGap, wick.Guest.DoorSays.NearestGap));

            int told = CardsTold(reed);
            if (isTheirConnectionLost)
                Leave(reed);
            else
                reed.Guest.StopWatching(reed.Body);
            Play(1);
            Becomes(hole, new Block(BlockKind.Stone));
            Play(1);
            Assert.AreEqual((true, told), (wick.Guest.DoorSays.IsRoom, CardsTold(reed)));
            if (!isTheirConnectionLost)
                Assert.IsNull(reed.Guest.DoorSays);
        }

        [Test]
        public void ClosingACardIgnoresALateReportAndStopsCheckingTheRoom()
        {
            ARoomRoundThem();
            Pc reed = Joined(1);
            Opens(reed);
            // Refreshing the same card must not leave the first watch behind either.
            Opens(reed);
            byte[] late = reed.ToGuest.Sent.Last(message => message[0] == 131);
            reed.Guest.StopWatching(reed.Body);
            reed.Guest.Hear(late);
            Assert.IsFalse(reed.Guest.IsDoorWatched);
            Assert.IsNull(reed.Guest.DoorSays);
            Play(1);
            int looks = harbour.Rooms.Looks;
            Becomes(FarWall, default);
            Play(1);
            Assert.AreEqual(looks, harbour.Rooms.Looks);
        }

        [Test]
        public void ANewCardShutsTheOneBefore()
        {
            ARoomRoundThem();
            var second = new Spot(RoomX + 3, Ground);
            objects.Put(new WorldObject(ItemKind.Door, second));
            truth[new Spot(second.X, Ground + 2)] = new Block(BlockKind.Stone);
            Pc reed = Joined(1, 162.2f);
            Opens(reed);
            Assert.AreEqual(RoomDoor, reed.Guest.DoorSays.Door);
            byte[] late = reed.ToGuest.Sent.Last(message => message[0] == 131);
            // Both are asked for at once: the answer to the first is for a card that is not open any longer.
            reed.Guest.WatchDoor(RoomDoor, reed.Body);
            Opens(reed, second);
            reed.Guest.Hear(late);
            Assert.AreEqual(second, reed.Guest.DoorSays.Door);
            Pc wick = Joined(2, 159.5f);
            Opens(wick);
            int told = CardsTold(reed);
            Becomes(new Spot(RoomX + 1, Ground + 3), default);
            Play(1);
            Assert.AreEqual(2, CardsTold(wick), "The first room changed, so its watcher heard again.");
            Assert.AreEqual((second, told), (reed.Guest.DoorSays.Door, CardsTold(reed)), "The hole is behind the first door only.");
        }

        [Test]
        public void TheSideStaysAlsoWhenTheyGoThroughTheDoor()
        {
            ARoomRoundThem();
            Pc reed = Joined(1);
            Opens(reed);
            reed.Body = new Body(RoomX - 2.5f, reed.Body.Y, 0.8f, 0.8f);
            host.See(1, reed.Body);
            Becomes(FarWall, default);
            Play(1);
            Assert.AreEqual((Spot?)FarWall, reed.Guest.DoorSays.NearestGap);
            Assert.AreEqual(30, reed.Guest.DoorSays.Size);
        }

        [Test]
        public void ACardShutsWithItsDoor([Values] bool isTheHosts)
        {
            ARoomRoundThem();
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, NewCharacter("Reed")) : Joined(1);
            Opens(reed);
            Assert.IsNotNull(reed.Guest.DoorSays);
            Assert.AreEqual(Refusal.None, reed.Guest.TakeObject(RoomDoor, reed.Body));
            if (isTheHosts)
                Assert.IsNull(reed.Guest.DoorSays, "the object is gone before the next report");
            Play(1);
            Assert.AreEqual((false, (RoomReport)null), (reed.Guest.IsDoorWatched, reed.Guest.DoorSays));
            // Another one in the same place is another door.
            objects.Put(new WorldObject(ItemKind.Door, RoomDoor));
            host.ObjectsChanged(Chunk.Of(RoomDoor));
            Play(1);
            Assert.IsNull(reed.Guest.DoorSays);
        }

        [Test]
        public void ARefusedCardIsShutAndOneBeforeItDoesNotMatter([Values] bool isTheHosts)
        {
            ARoomRoundThem();
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, NewCharacter("Reed")) : Joined(1);
            Assert.IsFalse(reed.Guest.IsDoorWatched);
            var far = new Body(170, reed.Body.Y, 0.8f, 0.8f);
            reed.Guest.WatchDoor(RoomDoor, far);
            Assert.AreEqual(!isTheHosts, reed.Guest.IsDoorWatched, "until the Host has said no");
            Play(1);
            Assert.IsFalse(reed.Guest.IsDoorWatched);
            // The no to the first comes while the second is open.
            reed.Guest.WatchDoor(RoomDoor, far);
            Opens(reed);
            Assert.AreEqual((true, true), (reed.Guest.IsDoorWatched, reed.Guest.DoorSays != null));
            reed.Guest.StopWatching(reed.Body);
            Assert.IsFalse(reed.Guest.IsDoorWatched);
        }

        [Test]
        public void ADoorsUpperCellWaitsForItsOwnChunk()
        {
            var bottom = new Spot(162, 159);
            var top = new Spot(162, 160);
            objects.Put(new WorldObject(ItemKind.Door, bottom));
            Pc near = Joined(1), far = Joined(2, 10);
            // Objects travel with their feet. Only that first Chunk has arrived.
            Chunk first = Chunk.Of(bottom);
            far.Guest.Hear(near.ToGuest.Sent.First(message => message[0] == 66
                && System.BitConverter.ToUInt16(message, 1) == first.X && System.BitConverter.ToUInt16(message, 3) == first.Y));
            Assert.IsTrue(far.Guest.Ground.IsUnknown(top));
            Assert.AreEqual(ObjectKind.Door, far.Guest.Objects[top].Kind);
            Assert.AreEqual(Refusal.NothingThere, far.Guest.WatchDoor(top, far.Body));
        }

        [Test]
        public void ADoorThatIsFarOrNoneIsNotLookedAt()
        {
            ARoomRoundThem();
            Pc reed = Joined(1);
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.WatchDoor(new Spot(RoomX + 5, Ground), reed.Body), "a lamp");
            Assert.AreEqual(Refusal.NothingThere, reed.Guest.WatchDoor(new Spot(5, 5), reed.Body), "unknown ground");
            Assert.AreEqual(Refusal.None, reed.Guest.WatchDoor(RoomDoor, new Body(170, reed.Body.Y, 0.8f, 0.8f)));
            Play(1);
            Assert.AreEqual((0, (RoomReport)null), (CardsTold(reed), reed.Guest.DoorSays), "They are not where they say.");
            Body near = reed.Body;
            host.See(1, reed.Body = new Body(170, near.Y, 0.8f, 0.8f));
            Assert.AreEqual(Refusal.None, reed.Guest.WatchDoor(RoomDoor, reed.Body));
            Play(2);
            Assert.AreEqual(Refusal.None, reed.Guest.WatchDoor(RoomDoor, near));
            Play(1);
            Assert.AreEqual(0, CardsTold(reed), "A distant player cannot claim to stand beside the door.");
            host.See(1, reed.Body = near);
            Play(2);
            Assert.AreEqual((0, (RoomReport)null), (CardsTold(reed), reed.Guest.DoorSays));

            // The Host's World has none there any longer.
            reed.Guest.WatchDoor(RoomDoor, reed.Body);
            TakesAwayTheDoor();
            Play(1);
            Assert.AreEqual((0, (RoomReport)null), (CardsTold(reed), reed.Guest.DoorSays));
        }

        private void TakesAwayTheDoor()
        {
            Spot below = new Spot(RoomDoor.X, Ground - 1), above = new Spot(RoomDoor.X, Ground + 2);
            Block floor = truth[below], lintel = truth[above];
            truth[below] = truth[above] = default;
            objects.LetGo(below, loose);
            (truth[below], truth[above]) = (floor, lintel);
            Assert.IsNull(objects[RoomDoor]);
        }

        [Test]
        public void WhoeverAsksTooOftenIsNotAnswered()
        {
            ARoomRoundThem();
            Pc reed = Joined(1);
            for (int i = 0; i < 60; i++)
                reed.Guest.WatchDoor(RoomDoor, reed.Body);
            Play(1);
            Assert.That(CardsTold(reed), Is.InRange(20, 30));
            // Whoever shuts a card is always heard.
            for (int i = 0; i < 60; i++)
                reed.Guest.WatchDoor(RoomDoor, reed.Body);
            reed.Guest.StopWatching(reed.Body);
            Play(1);
            int told = CardsTold(reed);
            Becomes(FarWall, default);
            Play(1);
            Assert.AreEqual(told, CardsTold(reed));
        }

        [Test]
        public void TheHouseOfABossIsNoRoomFromTheMomentItIsKept()
        {
            ARoomRoundThem();
            Pc reed = Joined(1);
            Opens(reed);
            host.SetBoss(new BossState(7, new Area(0, 0, 9, 9), BossPhase.Waiting, 0, 1, 100, 0));
            host.BossKeeps(7, new Area(RoomX, Ground, 3, 3));
            Play(1);
            Assert.IsTrue(reed.Guest.DoorSays.InBossPlace);
            host.BossKeeps(7);
            Play(1);
            Assert.IsTrue(reed.Guest.DoorSays.IsRoom);
        }

        [Test]
        public void NeitherTheBelfryNorAPlotIsARoom([Values] bool isBelfry)
        {
            ARoomRoundThem();
            var plan = new WorldPlan { Belfry = isBelfry ? new Area(RoomX, Ground, 10, 3) : new Area(0, 0, 1, 1) };
            if (!isBelfry)
                objects.Put(new WorldObject(ObjectKind.EmptyPlot, new Spot(RoomX - 9, Ground)));
            var world = new WorldRooms(truth, objects, harbour.Clock);
            var own = new WorldHost(truth, objects, loose, visits, plan: plan, rooms: world);
            Assert.IsNotNull(own);
            Assert.AreEqual(isBelfry, world.ReportFor(RoomDoor, RoomX + 2).InBossPlace);
            if (!isBelfry)
                Assert.IsTrue(world.IsBossPlace(new Spot(RoomX - 5, Ground + 2)));
        }

        [Test]
        public void WhoLivesThereIsStillKnownAfterASaveAndAReturn()
        {
            ARoomRoundThem();
            Assert.AreEqual(Refusal.None, harbour.Rooms.Assign(ResidentKind.Crumb, RoomDoor, RoomX + 2));
            Leave(Joined(1));
            harbour = Reopened(harbour);
            (truth, objects, visits, loose) = (harbour.World, harbour.Objects, harbour.Visits, harbour.Loose);
            host = new WorldHost(harbour);
            Pc again = Joined(1);
            Opens(again);
            Assert.AreEqual((ResidentKind.Crumb, 1L, true), (again.Guest.DoorSays.Resident, again.Guest.DoorSays.MovedInBright, again.Guest.DoorSays.IsRoom));
        }

        [Test]
        public void AReportThatCannotBeIsNotHeard()
        {
            ARoomRoundThem();
            Pc reed = Joined(1);
            Opens(reed);
            byte[] good = reed.ToGuest.Sent.Last(message => message[0] == 131);
            string says = All(reed.Guest.DoorSays);
            int start = good.Length - 18;
            // From its eight bits on: 1, size 2, height 2, sick 1, no gap 1, no missing wall 1, who 1, since when 8, who waits 1.
            Assert.AreEqual(0b0011_1111, good[start], "This is how it is written.");
            void Refused(string what, params (int At, byte Is)[] bytes)
            {
                var wrong = (byte[])good.Clone();
                wrong[start] = 0;
                foreach ((int at, byte value) in bytes)
                    wrong[start + at] = value;
                reed.Guest.Hear(wrong);
                Assert.AreEqual(says, All(reed.Guest.DoorSays), what);
            }
            Refused("401 Spots", (1, 0x91), (2, 1));
            Refused("higher than it is large", (3, 31));
            Refused("sick 13 away", (5, 13));
            Refused("somebody unknown lives there", (8, 3), (9, 1));
            Refused("somebody since never", (8, 1));
            Refused("nobody since a while", (9, 1));
            Refused("before the World began", (8, 1), (16, 0x80));
            Refused("nobody, since before the World began", (16, 0x80));
            Refused("somebody unknown waits", (17, 3));
            // A gap, perhaps: neither yes nor no, and then its Spot, as after a yes.
            var perhaps = (byte[])good.Clone();
            perhaps[start] = 0;
            perhaps[start + 6] = 2;
            reed.Guest.Hear(perhaps.Take(start + 7).Concat(new byte[4]).Concat(perhaps.Skip(start + 7)).ToArray());
            Assert.AreEqual(says, All(reed.Guest.DoorSays), "a gap, perhaps");
            reed.Guest.Hear(good.Append((byte)0).ToArray());
            reed.Guest.Hear(good.SkipLast(1).ToArray());
            Assert.AreEqual(says, All(reed.Guest.DoorSays));

            var other = (byte[])good.Clone();
            other[start] = 0;
            other[start + 8] = 2;
            other[start + 9] = 7;
            other[start + 17] = 1;
            reed.Guest.Hear(other);
            Assert.AreEqual((false, ResidentKind.Peg, 7L, ResidentKind.Crumb),
                (reed.Guest.DoorSays.HasDoor, reed.Guest.DoorSays.Resident, reed.Guest.DoorSays.MovedInBright, reed.Guest.DoorSays.WaitingResident));
        }
    }
}
