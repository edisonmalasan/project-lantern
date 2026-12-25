using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Nobody Home shuts his door (#93): docs/sandbox/ticket-nobody-home.md, section 1. Columns and rows are those of the
    // house: column 0 is the outer wall, row 0 the floor.
    public sealed partial class WorldMessagesTests
    {
        private static Dictionary<string, byte[]> crooked;
        private NobodyHouse house;

        // A made World with the crooked house, as it was saved, in the Dim unless said otherwise.
        private void OpenTheCrookedHouse(bool isDim = true)
        {
            if (crooked == null)
            {
                var disk = new PretendDisk();
                new Saves(disk).Save(new SavedWorld(System.Guid.NewGuid(), "Old Harbour", WorldMaker.Make(1, WorldRecipe.Larger)), ThatEvening);
                crooked = disk.Files;
            }
            var mine = new Saves(new PretendDisk(crooked.ToDictionary(one => one.Key, one => one.Value)));
            Use(mine.OpenWorld(mine.ListWorlds().Single().Id).It);
            house = NobodyHouse.Find(truth, harbour.Plan, false);
            if (isDim)
                TheDimBegins();
        }

        private void Use(SavedWorld opened)
        {
            harbour = opened;
            truth = opened.World;
            objects = opened.Objects;
            visits = opened.Visits;
            loose = opened.Loose;
            pcs.Clear();
            host = new WorldHost(opened);
        }

        private void TheDimBegins() => harbour.Clock.Passes(WorldClock.BrightLasts - harbour.Clock.IntoDay);

        private BossState Home => host.BossNow(NobodyHome.Number).Value;

        private bool IsFighting => Home.Phase == BossPhase.Fighting;

        private Body InHouse(float column, float row = 0) =>
            new Body(house.Whole.X + column, house.Inside.Y + row + 0.4f, 0.8f, 0.8f);

        private Spot At(int column, int row) => new Spot(house.Whole.X + column, house.Inside.Y + row);

        // Where they stand, for their own PC and the Host.
        private void Stand(Pc pc, float column, float row = 0)
        {
            pc.Body = InHouse(column, row);
            host.See(pc.Player, pc.Body);
        }

        // A Guest who is let in far to the left of the house and then stands where it is said.
        private Pc Comes(int player, float column, SavedCharacter character = null)
        {
            Pc pc = Connect(player, house.Whole.X - 6, character);
            Stand(pc, -6);
            pc.Guest.Join();
            Play(5);
            Assert.IsTrue(pc.Guest.IsIn, "they are let in");
            Stand(pc, column);
            Play(0.5);
            return pc;
        }

        private IEnumerable<Spot> Shutter(int side) =>
            from x in Enumerable.Range(house.Gaps[side].X, 2)
            from y in Enumerable.Range(house.Gaps[side].Y, 3)
            select new Spot(x, y);

        private IEnumerable<Spot> Shutters => Shutter(0).Concat(Shutter(1));

        private void AssertShut(int side, bool isShut)
        {
            foreach (Spot spot in Shutter(side))
                Assert.AreEqual(isShut ? BlockKind.Frame : BlockKind.None, truth[spot].Kind, $"{spot}");
        }

        [Test]
        public void TheDoorShutsForAMiddleFromFourToSixteenAndNoNearerTheWalls([Values(4f, 16f)] float column)
        {
            OpenTheCrookedHouse();
            float outside = column < 10 ? 3.9f : 16.1f;
            Pc reed = Comes(1, outside);
            Play(1);
            Assert.AreEqual(BossPhase.Waiting, Home.Phase);
            AssertShut(0, false);
            AssertShut(1, false);

            Stand(reed, column);
            Play(0.1);

            Assert.AreEqual((BossPhase.Fighting, 1, house.Whole), (Home.Phase, Home.Players, Home.Place));
            AssertShut(0, true);
            AssertShut(1, true);
        }

        [Test]
        public void WhoeverIsInsideWhenTheDimBeginsIsShutInThatMoment()
        {
            OpenTheCrookedHouse(isDim: false);
            Comes(1, 9);
            Play(2);
            Assert.AreEqual(BossPhase.Waiting, Home.Phase, "by day it is only a house");

            TheDimBegins();
            Play(0.1);

            Assert.IsTrue(IsFighting);
        }

        [Test]
        public void AHouseThatWasWonStaysQuietThoughItsFrameStands()
        {
            OpenTheCrookedHouse();
            harbour.Bosses.IsBeaten(NobodyHome.Number);
            harbour.Bosses.HasLeft(NobodyHome.Number);
            Use(Reopened(harbour));
            TheDimBegins();

            Comes(1, 9);
            Play(1);

            Assert.AreEqual(BossPhase.Beaten, Home.Phase);
            AssertShut(0, false);
        }

        [Test]
        public void AWorldWithoutTheHouseHasNoSuchBoss()
        {
            Assert.IsNull(host.BossNow(NobodyHome.Number));
        }

        [Test]
        public void TheShuttersAreBareFrameOverTheSameWallAndStopThreadsAndShots()
        {
            OpenTheCrookedHouse();
            var walls = Shutters.ToDictionary(spot => spot, spot => truth[spot].Wall);
            Pc reed = Comes(1, 9);
            Play(1);

            foreach (Spot spot in Shutters)
            {
                Assert.AreEqual((BlockKind.Frame, BlockShape.Full, walls[spot], false),
                    (truth[spot].Kind, truth[spot].Shape, truth[spot].Wall, truth[spot].IsPlaced), $"{spot}");
                Assert.AreEqual(truth[spot], reed.Guest.World[spot], $"their PC at {spot}");
            }
            for (int row = 0; row < 3; row++)
            {
                float y = house.Inside.Y + row + 0.5f, x = house.Whole.X + 9;
                Assert.AreEqual(At(1, row), CellCast.First(truth, x, y, house.Whole.X - 3, y, 0, false).Value.Spot);
                Assert.AreEqual(At(18, row), CellCast.First(truth, x, y, house.Whole.Right + 4, y, 0, false).Value.Spot);
            }
        }

        [Test]
        public void AShutterWaitsForItsOwnDoorwayAndNothingIsBuiltInEither([Values(0, 1)] int side)
        {
            OpenTheCrookedHouse(isDim: false);
            int inTheDoor = side == 0 ? 1 : 18, other = 1 - side;
            Spot free = At(side == 0 ? 0 : 19, 0), table = At(side == 0 ? 0 : 18, 0);
            Spot inside = At(side == 0 ? 2 : 17, 0), tableInside = At(side == 0 ? 2 : 16, 0);
            truth[free] = new Block(BlockKind.None);
            truth[inside] = new Block(BlockKind.None);
            Pc wick = Comes(2, inTheDoor + 0.5f);
            Pc reed = Comes(1, side == 0 ? 4.5f : 15.5f, With(new Stack(ItemKind.Brick, 9), new Stack(ItemKind.Platform, 9),
                new Stack(ItemKind.Table, 2), new Stack(ItemKind.StoneWall, 9)));
            TheDimBegins();
            Play(1);
            Assert.IsTrue(IsFighting);
            AssertShut(other, true);
            AssertShut(side, false);

            reed.Guest.Place(10, free, BlockShape.Full, reed.Body, Nobody);
            reed.Guest.Place(11, free, BlockShape.Platform, reed.Body, Nobody);
            reed.Guest.PlaceWall(free, WallKind.BuiltStone, reed.Body);
            reed.Guest.PutObject(12, table, reed.Body, Nobody);
            Play(1);

            Assert.AreEqual((BlockKind.None, WallKind.None), (truth[free].Kind, truth[free].Wall), "no Block, Platform or wall");
            Assert.IsNull(objects[free], "nor anything that stands into it");

            // The same, one Spot further in, where nothing is in the way.
            reed.Guest.PlaceWall(inside, WallKind.BuiltStone, reed.Body);
            Play(1);
            reed.Guest.Place(11, inside, BlockShape.Platform, reed.Body, Nobody);
            Play(1);
            Assert.AreEqual((BlockShape.Platform, WallKind.BuiltStone), (truth[inside].Shape, truth[inside].Wall));
            reed.Guest.Dig(inside, reed.Body);
            Play(1);
            reed.Guest.PutObject(12, tableInside, reed.Body, Nobody);
            Play(1);
            Assert.IsNotNull(objects[tableInside]);

            Stand(wick, side == 0 ? 2.5f : 17.5f);
            Play(0.2);

            AssertShut(side, true);
        }

        [Test]
        public void TheirOwnPcMovesAPlayerOutOfTheDoorwayToTheNearestClearFloor([Values(0, 1)] int side)
        {
            OpenTheCrookedHouse();
            float inTheDoor = side == 0 ? 1.5f : 18.5f, beside = side == 0 ? 2.5f : 17.5f, further = side == 0 ? 3.5f : 16.5f;
            var waiting = new BossState(NobodyHome.Number, house.Whole, BossPhase.Waiting, 0, 1, 0, 0);
            BossState fighting = waiting.In(BossPhase.Fighting, 1);
            // A Guest's PC has only the state.
            var theirs = new NobodyHouse(fighting.Place);

            Assert.IsNull(theirs.OutOfTheDoorway(truth, waiting, InHouse(inTheDoor)));
            Assert.IsNull(theirs.OutOfTheDoorway(truth, fighting, InHouse(beside)));
            Assert.AreEqual((InHouse(beside).X, InHouse(beside).Y), Where(theirs.OutOfTheDoorway(truth, fighting, InHouse(inTheDoor, 1))));
            truth[At(side == 0 ? 2 : 17, 0)] = new Block(BlockKind.Brick);
            Assert.AreEqual((InHouse(further).X, InHouse(further).Y), Where(theirs.OutOfTheDoorway(truth, fighting, InHouse(inTheDoor))));
        }

        private static (float, float) Where(Body? body) => (body.Value.X, body.Value.Y);

        [Test]
        public void FurnitureAndPlatformsGoUpInsideButNoSolidBlock()
        {
            OpenTheCrookedHouse();
            Pc reed = Comes(1, 9, With(new Stack(ItemKind.Brick, 9), new Stack(ItemKind.Platform, 9)));

            reed.Guest.Place(10, At(11, 0), BlockShape.Full, reed.Body, Nobody);
            reed.Guest.Place(11, At(7, 1), BlockShape.Platform, reed.Body, Nobody);
            Play(0.5);

            Assert.AreEqual((BlockKind.None, BlockShape.Platform), (truth[At(11, 0)].Kind, truth[At(7, 1)].Shape));
            Assert.AreNotEqual(BlockKind.None, truth[At(7, 1)].Kind);
        }

        [Test]
        public void NoNewMobComesInsideWhileItFights()
        {
            OpenTheCrookedHouse();
            Assert.IsFalse(host.KeepsMobsOut(InHouse(12)));

            Comes(1, 9);

            Assert.IsTrue(host.KeepsMobsOut(InHouse(12)));
            Assert.IsFalse(host.KeepsMobsOut(InHouse(-3)));
        }

        [Test]
        public void AFriendWhoComesInLaterJoinsAndSeesTheShutters()
        {
            OpenTheCrookedHouse();
            Comes(1, 9);

            Pc wick = Comes(2, 12);
            Play(1);

            Assert.AreEqual(2, Home.Players);
            Assert.AreEqual((BossPhase.Fighting, 2, house.Whole),
                (wick.Guest.Bosses[NobodyHome.Number].Phase, wick.Guest.Bosses[NobodyHome.Number].Players, wick.Guest.Bosses[NobodyHome.Number].Place));
            foreach (Spot spot in Shutters)
                Assert.AreEqual(BlockKind.Frame, wick.Guest.World[spot].Kind, $"{spot}");
        }

        [Test]
        public void WithNobodyInsideForThreeSecondsItIsWholeAndOpenAgain()
        {
            OpenTheCrookedHouse();
            Pc reed = Comes(1, 9);
            var walls = Shutters.ToDictionary(spot => spot, spot => truth[spot].Wall);

            Stand(reed, -6);
            Play(2.8);
            Assert.IsTrue(IsFighting);
            Play(1);

            Assert.AreEqual(BossPhase.Waiting, Home.Phase);
            foreach (Spot spot in Shutters)
                Assert.AreEqual((BlockKind.None, walls[spot]), (truth[spot].Kind, truth[spot].Wall), $"{spot}");
            Assert.IsEmpty(loose.Ids, "nothing fell out of the shutters");
        }

        [Test]
        public void WhenAllHaveFallenTheyWakeAtTheNearestLampAndItWakesAtAnyHour()
        {
            OpenTheCrookedHouse();
            var near = new WorldObject(ObjectKind.Lamp, At(-4, 0));
            objects.Put(near);
            truth[At(-4, -1)] = new Block(BlockKind.Stone);
            Pc reed = Comes(1, 9);
            harbour.Clock.Passes(WorldClock.DimLasts);
            Assert.IsFalse(harbour.Clock.IsDim);
            Assert.IsTrue(IsFighting, "it goes on into the Bright");

            host.Hurt(1, 1000, HurtFrom.Boss);
            Play(0.2);
            Assert.AreEqual(BossPhase.Lost, Home.Phase);
            Play(3.5);

            Assert.AreEqual(LifeState.Stands, Life(1).State);
            Assert.Less(System.Math.Abs(reed.Body.X - near.Spot.X), 3, "they wake at the lamp by the door");
            Assert.AreEqual(BossPhase.Waiting, Home.Phase);
            AssertShut(0, false);
            AssertShut(1, false);

            Stand(reed, 9);
            Play(0.5);
            Assert.IsTrue(IsFighting, "by day, for they have met him");
        }

        [Test]
        public void AfterACrashInAFightBothDoorwaysAreClearAndItIsRemembered()
        {
            OpenTheCrookedHouse();
            var walls = Shutters.ToDictionary(spot => spot, spot => truth[spot].Wall);
            Comes(1, 9);
            AssertShut(0, true);

            for (int time = 0; time < 2; time++)
            {
                Use(Reopened(harbour));
                foreach (Spot spot in Shutters)
                    Assert.AreEqual((BlockKind.None, walls[spot]), (truth[spot].Kind, truth[spot].Wall), $"{spot}");
                Assert.IsEmpty(loose.Ids);
                Assert.AreEqual(BossPhase.Waiting, Home.Phase);
            }
            harbour.Clock.Passes(WorldClock.DimLasts);
            Comes(1, 9);

            Assert.IsTrue(IsFighting, "it was met, so by day too");
        }

        [Test]
        public void ByDayAHouseThatNobodyHasMetStaysQuiet()
        {
            OpenTheCrookedHouse(isDim: false);
            Comes(1, 9);
            Play(2);

            Assert.AreEqual(BossPhase.Waiting, Home.Phase);
        }
    }
}
