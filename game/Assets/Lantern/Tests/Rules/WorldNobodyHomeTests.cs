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

            Assert.IsNull(theirs.OutOfTheDoorway(truth, objects, waiting, InHouse(inTheDoor)));
            Assert.IsNull(theirs.OutOfTheDoorway(truth, objects, fighting, InHouse(beside)));
            Assert.AreEqual((InHouse(beside).X, InHouse(beside).Y), Where(theirs.OutOfTheDoorway(truth, objects, fighting, InHouse(inTheDoor, 1))));
            truth[At(side == 0 ? 2 : 17, 0)] = new Block(BlockKind.Brick);
            Assert.AreEqual((InHouse(further).X, InHouse(further).Y), Where(theirs.OutOfTheDoorway(truth, objects, fighting, InHouse(inTheDoor))));
        }

        private static (float, float) Where(Body? body) => (body.Value.X, body.Value.Y);

        private BossState Fighting => new BossState(NobodyHome.Number, house.Whole, BossPhase.Fighting, 0, 1, 0, 0);

        // Where somebody is moved to from the doorway of that side; walking against its shutter ends in the same place.
        private Body? Lands(int side, float tall = 0.8f, System.Func<Spot, bool> isUnknown = null)
        {
            Body Own(float column) => new Body(house.Whole.X + column, house.Inside.Y + tall / 2f, 0.8f, tall);
            Body? moved = house.OutOfTheDoorway(truth, objects, Fighting, Own(side == 0 ? 1.5f : 18.5f), isUnknown);
            Body? let = house.LetIn(truth, objects, Fighting, Own(side == 0 ? -0.4f : 20.4f), side == 0 ? 1 : -1, true, isUnknown);
            Assert.AreEqual(moved.HasValue ? Where(moved) : ((float, float)?)null, let.HasValue ? Where(let) : ((float, float)?)null);
            return moved;
        }

        // Where a body of that height stands in this column, on the floor or so far above it.
        private (float, float) On(float column, int row = 0, float tall = 0.8f) =>
            (house.Whole.X + column, house.Inside.Y + row + tall / 2f);

        private void Fill(int rows)
        {
            foreach (Spot spot in from x in Enumerable.Range(2, 16) from y in Enumerable.Range(0, rows) select At(x, y))
                truth[spot] = new Block(BlockKind.Stone);
        }

        [Test]
        public void NobodyLandsInAShutDoor([Values(0, 1)] int side)
        {
            OpenTheCrookedHouse();
            objects.Put(new WorldObject(ObjectKind.Door, At(side == 0 ? 2 : 17, 0)));
            Assert.AreEqual(On(side == 0 ? 3.5f : 16.5f), Where(Lands(side)));
        }

        [Test]
        public void NobodyLandsWithTheirHeadInABlock([Values(0, 1)] int side)
        {
            OpenTheCrookedHouse();
            truth[At(side == 0 ? 2 : 17, 1)] = new Block(BlockKind.Brick);
            Assert.AreEqual(On(side == 0 ? 3.5f : 16.5f, 0, 1.4f), Where(Lands(side, 1.4f)));
        }

        [Test]
        public void WithTheFloorBuiltUpTheyLandOnTopOfIt([Values(0, 1)] int side)
        {
            OpenTheCrookedHouse();
            Fill(2);
            Assert.AreEqual(On(side == 0 ? 2.5f : 17.5f, 2), Where(Lands(side)));
        }

        [Test]
        public void InAFullRoomTheyWaitUntilAPlaceIsFree([Values(0, 1)] int side)
        {
            OpenTheCrookedHouse();
            Fill(8);
            Assert.IsNull(Lands(side));
            truth[At(9, 5)] = default;
            Assert.AreEqual(On(9.5f, 5), Where(Lands(side)));
        }

        [Test]
        public void NobodyIsPutWithTheirHeadAboveTheRoom()
        {
            OpenTheCrookedHouse();
            Fill(8);
            truth[At(9, 7)] = default;
            truth[At(9, 8)] = default;
            Assert.IsNull(Lands(0, 1.4f));
            Assert.AreEqual(On(9.5f, 7), Where(Lands(0)));
        }

        [Test]
        public void NobodyIsPutOverAHole([Values(0, 1)] int side)
        {
            OpenTheCrookedHouse();
            truth[At(side == 0 ? 2 : 17, -1)] = default;
            Assert.AreEqual(On(side == 0 ? 3.5f : 16.5f), Where(Lands(side)));
        }

        [Test]
        public void AGuestLandsOnlyInGroundThatHasArrived([Values(0, 1)] int side)
        {
            OpenTheCrookedHouse();
            int left = house.Whole.X + 10;
            // Only the right half has arrived, or only the left.
            Assert.AreEqual(On(side == 0 ? 10.5f : 17.5f), Where(Lands(side, isUnknown: spot => spot.X < left)));
            Assert.AreEqual(On(side == 0 ? 2.5f : 9.5f), Where(Lands(side, isUnknown: spot => spot.X >= left)));
            Assert.IsNull(Lands(side, isUnknown: spot => true));
            // What lies under them too.
            Assert.IsNull(Lands(side, isUnknown: spot => spot.Y < house.Inside.Y));
        }

        [Test]
        public void WhoeverComesBackInAFightWakesOutsideThoughTheirLampIsInside()
        {
            OpenTheCrookedHouse();
            var inside = new WorldObject(ObjectKind.Lamp, At(10, 0));
            SavedCharacter who = With();
            objects.Put(inside);
            harbour.Lamps.Touch(who.Id, truth, inside);
            Comes(1, 9);
            Pc wick = Comes(2, 12, who);
            Assert.AreEqual(2, Home.Players);

            host.Hurt(2, 1000, HurtFrom.Boss);
            Play(0.5);
            Leave(wick);
            Play(1);
            // Not with Comes: it would move them again after the Host has.
            wick = Connect(2, house.Whole.X - 3, new SavedCharacter(who.Id, "Reed", Bag.ToStartWith()));
            Stand(wick, -3);
            wick.Guest.Join();
            Play(8);

            Assert.AreEqual(LifeState.Stands, Life(2).State);
            Assert.IsFalse(house.Whole.Contains(FeetSpot(wick.Body)), $"woke at {wick.Body.X}, {wick.Body.Y}");
            Assert.AreEqual(2, Home.Players);
            CollectionAssert.Contains(harbour.Lamps.Of(who.Id), inside.Spot, "not forgotten");

            Stand(wick, 12);
            Play(0.5);
            Assert.AreEqual((true, 2), (IsFighting, Home.Players));
        }

        [Test]
        public void AfterTheFightALampInsideCountsAgain()
        {
            OpenTheCrookedHouse(isDim: false);
            var inside = new WorldObject(ObjectKind.Lamp, At(10, 0));
            objects.Put(inside);
            SavedCharacter who = With();
            harbour.Lamps.Touch(who.Id, truth, inside);
            Pc reed = Comes(1, -3, who);

            host.Hurt(1, 1000, HurtFrom.Boss);
            Play(4);

            Assert.IsTrue(house.Whole.Contains(FeetSpot(reed.Body)), $"woke at {reed.Body.X}, {reed.Body.Y}");
        }

        private static Spot FeetSpot(Body body) => new Spot((int)body.X, (int)(body.Y - body.Height / 2f + 0.1f));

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
            Mob postman = Mob.Of(MobKind.LostPostman);
            var both = new[] { At(12, 0), At(-3, 0) };
            CollectionAssert.AreEqual(both, host.LeftByTheHouse(postman, both));

            Comes(1, 9);

            CollectionAssert.AreEqual(new[] { At(-3, 0) }, host.LeftByTheHouse(postman, both));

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
            truth[At(40, -1)] = new Block(BlockKind.Stone);
            truth[At(40, 0)] = new Block(BlockKind.None);
            objects.Put(new WorldObject(ObjectKind.Lamp, At(40, 0)));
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

        // A house of our own at column 160, where a Chunk begins, with its floor on the ground of the small World.
        private void BuildAHouseAtAChunkEdge()
        {
            var whole = new Area(160, Ground - 2, 20, 12);
            var plan = new WorldPlan();
            plan.Reserved.Add(whole);
            string[] drawing = Sheets.Read("docs/sandbox/first-world-maker.md").Split(new[] { "```nobody-home\n" }, System.StringSplitOptions.None)[1]
                .Split(new[] { "\n```" }, System.StringSplitOptions.None)[0].Split('\n');
            for (int up = 0; up < 12; up++)
                for (int i = 0; i < 20; i++)
                    truth[new Spot(whole.X + i, whole.Y + up)] = drawing[11 - up][i] == '='
                        ? new Block(BlockKind.Frame)
                        : new Block(BlockKind.None, wall: WallKind.Stone);
            foreach (int column in new[] { 6, 13 })
                plan.Finds.Add(new Find(FindKind.Hook, new Spot(whole.X + column, whole.Y + 7)));
            host = new WorldHost(truth, objects, loose, visits, lamps: harbour.Lamps, bosses: harbour.Bosses, finds: harbour.Finds,
                plan: plan, id: harbour.Id, rooms: harbour.Rooms);
            house = NobodyHouse.Find(truth, plan, false);
            Assert.AreEqual(whole, house.Whole);
        }

        [Test]
        public void HisHouseIsNoRoomBeforeItHasSatDownForGood()
        {
            OpenTheCrookedHouse();
            var door = new WorldObject(ObjectKind.Door, At(1, 0));
            objects.Put(door);
            bool IsHis() => harbour.Rooms.ReportFor(door.Spot, door.Spot.X + 1.5f).InBossPlace;
            Assert.IsTrue(IsHis(), "he waits");
            Assert.IsTrue(harbour.Rooms.IsBossPlace(new Spot(house.Whole.X, house.Whole.Y)));
            Assert.IsTrue(harbour.Rooms.IsBossPlace(new Spot(house.Whole.Right, house.Whole.Top)));
            Assert.IsFalse(harbour.Rooms.IsBossPlace(At(-1, 0)) || harbour.Rooms.IsBossPlace(At(20, 0)), "beside it anybody may live");

            harbour.Bosses.IsBeaten(NobodyHome.Number);
            Assert.IsTrue(IsHis(), "beaten, and the house has not sat down yet");
            harbour.Bosses.HasLeft(NobodyHome.Number);
            Assert.IsFalse(IsHis());
        }

        [Test]
        public void ThePaintOnTheWallOfADoorwayOutlastsTheFight()
        {
            OpenTheCrookedHouse();
            Spot his = At(1, 1), built = At(18, 2);
            truth[his] = truth[his].Walled(WallKind.Stone).WallPainted(5);
            truth[built] = truth[built].Walled(WallKind.BuiltTimber).WallPainted(6);
            Pc reed = Comes(1, 9);
            Play(1);
            AssertShut(0, true);
            AssertShut(1, true);
            Assert.AreEqual((5, 6), (truth[his].WallPaint, truth[built].WallPaint));
            Assert.AreEqual(truth[his], reed.Guest.World[his]);

            Stand(reed, -6);
            Play(4);
            AssertShut(0, false);
            AssertShut(1, false);
            Assert.AreEqual((WallKind.Stone, 5, WallKind.BuiltTimber, 6),
                (truth[his].Wall, truth[his].WallPaint, truth[built].Wall, truth[built].WallPaint));
        }

        private int Lies(ItemKind kind) => loose.Ids.Where(id => loose[id].Kind == kind).Sum(id => loose[id].Count);

        [Test]
        public void WhatStandsInADoorwayComesBackOnTheFloorInsideOnce()
        {
            BuildAHouseAtAChunkEdge();
            // A table of two that begins left of the house, in the Chunk before, and reaches into the left doorway.
            truth[At(-1, -1)] = new Block(BlockKind.Stone);
            var table = new WorldObject(ItemKind.Table, At(-1, 0));
            objects.Put(table);
            Assert.AreNotEqual(Chunk.Of(At(-1, 0)), Chunk.Of(At(0, 0)));
            // In the other doorway a full chest, and a Block of a player's in front of a wall of theirs.
            var chest = new WorldObject(ItemKind.Chest, At(18, 0));
            objects.Put(chest);
            chest.Chest.Put(0, new Stack(ItemKind.Brick, 7));
            chest.Chest.Put(5, new Stack(ItemKind.Timber, 3));
            truth[At(19, 1)] = new Block(BlockKind.None, wall: WallKind.BuiltTimber).Placed(BlockKind.Brick);
            Assert.IsTrue(truth[At(19, 1)].IsPlaced);
            // Something that somebody dropped in a doorway before.
            loose.Add(new Stack(ItemKind.Stone, 4), At(1, 0));
            TheDimBegins();
            Pc wick = Comes(2, -3);
            Assert.IsNotNull(wick.Guest.Objects[At(0, 0)], "their PC has the table");
            Assert.IsNotNull(wick.Guest.Objects[At(18, 0)]);

            Comes(1, 9);
            Play(1);

            Assert.IsNull(wick.Guest.Objects[At(0, 0)], "and hears that it is gone");
            Assert.IsNull(wick.Guest.Objects[At(18, 0)]);
            Assert.IsNull(objects[At(0, 0)]);
            Assert.IsNull(objects[At(18, 0)]);
            AssertShut(0, true);
            AssertShut(1, true);
            Assert.AreEqual(WallKind.BuiltTimber, truth[At(19, 1)].Wall);
            var brick = Item.Dug(new Block(BlockKind.Brick)).Kind;
            Assert.AreEqual((1, 1, 7 + 1, 3), (Lies(ItemKind.Table), Lies(ItemKind.Chest), Lies(brick), Lies(ItemKind.Timber)));
            foreach (int id in loose.Ids)
                Assert.IsTrue(house.Inside.Contains(loose.At(id)), $"{loose[id].Kind} lies at {loose.At(id)}");

            Stand(wick, -3);
            Stand(pcs.Single(pc => pc.Player == 1), -3);
            Play(4);

            Assert.AreEqual(BossPhase.Waiting, Home.Phase);
            AssertShut(0, false);
            AssertShut(1, false);
            Assert.AreEqual((BlockKind.None, WallKind.BuiltTimber), (truth[At(19, 1)].Kind, truth[At(19, 1)].Wall));
            Assert.AreEqual((1, 1, 7 + 1, 3), (Lies(ItemKind.Table), Lies(ItemKind.Chest), Lies(brick), Lies(ItemKind.Timber)),
                "nothing a second time");
        }

        private BossState Quiet => new BossState(NobodyHome.Number, house.Whole, BossPhase.Waiting, 0, 1, 0, 0);

        [Test]
        public void WhoeverWalksAgainstAShutterFromOutsideComesInAndJoins([Values(0, 1)] int side)
        {
            OpenTheCrookedHouse();
            Comes(1, 9);
            float against = side == 0 ? -0.4f : 20.4f, away = side == 0 ? -0.6f : 20.6f, inside = side == 0 ? 2.5f : 17.5f;
            int walks = side == 0 ? 1 : -1;
            Pc wick = Comes(2, away);
            BossState heard = wick.Guest.Bosses[NobodyHome.Number];
            var theirs = new NobodyHouse(heard.Place);

            Assert.IsNull(theirs.LetIn(wick.Guest.World, wick.Guest.Objects, heard, InHouse(away), walks, true), "not yet there");
            Assert.IsNull(theirs.LetIn(wick.Guest.World, wick.Guest.Objects, heard, InHouse(against), 0, true), "only beside it");
            Assert.IsNull(theirs.LetIn(wick.Guest.World, wick.Guest.Objects, heard, InHouse(against), -walks, true), "walking off");
            Assert.IsNull(theirs.LetIn(wick.Guest.World, wick.Guest.Objects, heard, InHouse(against, 4), walks, true), "above the door");
            Assert.IsNull(theirs.LetIn(wick.Guest.World, wick.Guest.Objects, Quiet, InHouse(against), walks, true), "no fight");
            Body? to = theirs.LetIn(wick.Guest.World, wick.Guest.Objects, heard, InHouse(against), walks, true);
            Assert.AreEqual((InHouse(inside).X, InHouse(inside).Y), Where(to));

            Assert.IsNull(theirs.LetIn(wick.Guest.World, wick.Guest.Objects, heard, InHouse(against), walks, false), "a Ghost");

            Stand(wick, inside);
            Play(0.5);
            Assert.AreEqual(2, Home.Players);
        }

        [Test]
        public void TheLineForWhoeverIsOutsideShowsWithinThreeBlocksBeforeAShutter([Values(0, 1)] int side)
        {
            OpenTheCrookedHouse();
            Comes(1, 9);
            float Before(float blocks) => side == 0 ? -blocks : 20 + blocks;

            Assert.IsTrue(house.ShowsHomeIn(Home, InHouse(Before(3)), true));
            Assert.IsTrue(house.ShowsHomeIn(Home, InHouse(Before(0.5f)), true));
            Assert.IsFalse(house.ShowsHomeIn(Home, InHouse(Before(3.1f)), true));
            Assert.IsFalse(house.ShowsHomeIn(Home, InHouse(side == 0 ? 2.5f : 17.5f), true), "gone with the first step inside");
            Assert.IsFalse(house.ShowsHomeIn(Home, InHouse(Before(1), 2), true), "not on the floor");
            Assert.IsFalse(house.ShowsHomeIn(Home, InHouse(Before(1)), false), "a Ghost");
            Assert.IsFalse(house.ShowsHomeIn(Quiet, InHouse(Before(1)), true), "no fight");
        }

        [Test]
        public void TheViewShowsTheWholeHouseAndStandsStillForWhoeverIsInTheFight()
        {
            OpenTheCrookedHouse();
            Comes(1, 9);

            foreach (Body own in new[] { InHouse(2.4f), InHouse(17.6f), InHouse(9, 5) })
                Assert.AreEqual((Area?)house.Whole, house.View(Home, own));
            foreach (int column in new[] { 6, 13 })
                Assert.IsTrue(house.Whole.Contains(At(column, 5)), "the hooks");
            Assert.IsTrue(house.Whole.Contains(At(9, -1)), "and the floor");
            Assert.IsNull(house.View(Home, InHouse(-3)));
            Assert.IsNull(house.View(Quiet, InHouse(9)));
        }

        [Test]
        public void HisChimneySmokesBeforeTheDimAndHisWindowIsLitInIt()
        {
            OpenTheCrookedHouse(isDim: false);
            var beaten = Quiet.In(BossPhase.Beaten, 0);
            (bool, bool) Signs(double into, BossState state)
            {
                var clock = new WorldClock(into);
                return (NobodyHouse.Smokes(clock, state), NobodyHouse.IsLit(clock, state));
            }

            Assert.AreEqual((false, false), Signs(WorldClock.BrightLasts - 181, Quiet));
            Assert.AreEqual((true, false), Signs(WorldClock.BrightLasts - 180, Quiet));
            Assert.AreEqual((false, true), Signs(WorldClock.BrightLasts, Quiet));
            Assert.AreEqual((false, false), Signs(WorldClock.DayLasts, Quiet));
            Assert.AreEqual((false, false), Signs(WorldClock.BrightLasts - 1, beaten));
            Assert.AreEqual((false, false), Signs(WorldClock.BrightLasts + 1, beaten));
        }

        [Test]
        public void TheyNeverWakeAtALampInsideTheHouse()
        {
            OpenTheCrookedHouse();
            var outside = new WorldObject(ObjectKind.Lamp, At(-4, 0));
            objects.Put(outside);
            truth[At(-4, -1)] = new Block(BlockKind.Stone);
            Pc reed = Comes(1, 9);
            // Put down in the fight, and nearer to the middle than any other.
            truth[At(10, 0)] = new Block(BlockKind.None);
            objects.Put(new WorldObject(ObjectKind.Lamp, At(10, 0)));

            host.Hurt(1, 1000, HurtFrom.Boss);
            Play(4);

            Assert.Less(System.Math.Abs(reed.Body.X - outside.Spot.X), 3);
            AssertShut(0, false);
        }

        [Test]
        public void WhatADoorwayGivesBackStaysInTheHouseThoughItsFloorIsBuiltUp([Values] bool isAllFull)
        {
            OpenTheCrookedHouse(isDim: false);
            var chest = new WorldObject(ItemKind.Chest, At(0, 0));
            objects.Put(chest);
            chest.Chest.Put(0, new Stack(ItemKind.Brick, 7));
            foreach (Spot spot in from x in Enumerable.Range(2, 16) from y in Enumerable.Range(0, isAllFull ? 8 : 1) select At(x, y))
                truth[spot] = new Block(BlockKind.Stone);
            Comes(1, 9);
            pcs.Single().Body = InHouse(9, 1);
            host.See(1, pcs.Single().Body);

            TheDimBegins();
            Play(0.2);

            Assert.IsTrue(IsFighting);
            Assert.IsNotEmpty(loose.Ids);
            foreach (int id in loose.Ids)
                Assert.IsTrue(house.Inside.Contains(loose.At(id)), $"{loose[id].Kind} lies at {loose.At(id)}");
            if (!isAllFull)
                Assert.IsTrue(loose.Ids.All(id => loose.At(id).Y == house.Inside.Y + 1), "on the next row up");
        }

        [Test]
        public void NothingIsBuiltInADoorwayUntilItsGroundIsBack()
        {
            OpenTheCrookedHouse(isDim: false);
            // In the left doorway, with something outside to hold on to.
            Spot free = At(0, 2);
            truth[free] = new Block(BlockKind.None);
            truth[At(-1, 2)] = new Block(BlockKind.Stone);
            // Holds the left doorway open.
            Comes(2, 1.5f);
            Comes(1, 9);
            Pc builder = JoinedHere(9, house.Whole.X - 2, With(new Stack(ItemKind.Brick, 9), new Stack(ItemKind.StoneWall, 9)));
            Stand(builder, -1.5f);
            TheDimBegins();
            Play(1);
            AssertShut(0, false);
            AssertShut(1, true);

            host.Hurt(1, 1000, HurtFrom.Boss);
            for (int tick = 0; Home.Phase != BossPhase.Lost; tick++)
            {
                Assert.Less(tick, 100);
                PlayATick();
            }
            builder.Guest.PlaceWall(free, WallKind.BuiltStone, builder.Body);
            builder.Guest.Place(10, free, BlockShape.Full, builder.Body, Nobody);

            Assert.AreEqual((BlockKind.None, WallKind.None), (truth[free].Kind, truth[free].Wall));

            Play(1);
            Assert.AreEqual(Refusal.None, builder.Guest.PlaceWall(free, WallKind.BuiltStone, builder.Body));
            Play(1);
            Assert.AreEqual(WallKind.BuiltStone, truth[free].Wall, "and then they may");
        }

        [Test]
        public void ASwitchedOffBlockIsNoObstacleForWhoeverIsMovedInside()
        {
            OpenTheCrookedHouse();
            var state = new BossState(NobodyHome.Number, house.Whole, BossPhase.Fighting, 0, 1, 0, 0);
            truth[At(2, 0)] = new Block(BlockKind.Brick).Switched(true);

            Assert.AreEqual((InHouse(2.5f).X, InHouse(2.5f).Y), Where(house.OutOfTheDoorway(truth, objects, state, InHouse(1.5f))));
        }

        [Test]
        public void WhatBelongsToTheWorldStaysInADoorway()
        {
            OpenTheCrookedHouse(isDim: false);
            var its = new WorldObject(ObjectKind.Lamp, At(1, 0));
            objects.Put(its);
            Comes(1, 9);

            TheDimBegins();
            Play(0.2);

            Assert.IsTrue(IsFighting);
            Assert.AreSame(its, objects[At(1, 0)]);
            Assert.IsEmpty(loose.Ids);
        }

        [Test]
        public void AHouseThatWasWonAndTurnedStaysQuietThoughItsFrameIsRebuilt()
        {
            OpenTheCrookedHouse();
            foreach (Spot spot in from x in Enumerable.Range(house.Whole.X, house.Whole.Width)
                                  from y in Enumerable.Range(house.Whole.Y, house.Whole.Height)
                                  select new Spot(x, y))
                if (truth[spot].Kind == BlockKind.Frame)
                    truth[spot] = truth[spot].Dug().Placed(BlockKind.Brick);
            harbour.Bosses.IsBeaten(NobodyHome.Number);
            harbour.Bosses.HasLeft(NobodyHome.Number);
            Use(Reopened(harbour));
            TheDimBegins();

            Comes(1, 9);
            Play(1);

            Assert.AreEqual(BossPhase.Beaten, Home.Phase);
            AssertShut(0, false);
            AssertShut(1, false);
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
