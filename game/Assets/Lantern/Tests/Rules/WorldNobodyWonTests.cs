using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        // Start from a save made between the win and the building of the house.
        private void PendingHome()
        {
            OpenTheCrookedHouse(false);
            Assert.IsTrue(harbour.Bosses.IsBeaten(NobodyHome.Number));
            Use(Reopened(harbour));
        }

        [Test]
        public void NobodyWonTheNewsComesOnceAfterTheHouseAndNeverOnJoining()
        {
            PendingHome();
            WorldGuest own = host.JoinHere(1, With(), InHouse(1.5f));
            Pc reed = Comes(2, 6);
            int mine = 0, theirs = 0;
            own.HomeIsYours += () => mine++;
            reed.Guest.HomeIsYours += () =>
            {
                theirs++;
                Assert.AreEqual(BlockKind.Timber, reed.Guest.World[At(1, 2)].Kind);
                Assert.AreEqual(ObjectKind.Door, reed.Guest.Objects[At(1, 0)].Kind);
                Assert.AreEqual(ObjectKind.Chair, reed.Guest.Objects[At(11, 0)].Kind);
                Assert.AreEqual(0, reed.Guest.Bosses[NobodyHome.Number].PartHealth);
            };
            Assert.AreEqual(house.Whole, NobodyHouse.Outline(reed.Guest.Bosses[NobodyHome.Number]));
            Assert.IsTrue(house.ShowsWait(Home, InHouse(1.5f)));
            Assert.IsTrue(house.ShowsWait(Home, InHouse(19.5f, 2)));
            Assert.IsFalse(house.ShowsWait(Home, InHouse(19.5f)));
            Assert.IsFalse(house.ShowsWait(Home, reed.Body));
            host.See(1, InHouse(0.5f));
            Play(1);
            Assert.AreEqual((1, 1), (mine, theirs));
            Assert.IsNull(NobodyHouse.Outline(Home));
            Assert.IsFalse(house.ShowsWait(Home, InHouse(1.5f)));
            Pc wick = Connect(3, house.Whole.X + 12);
            Stand(wick, 12);
            wick.Guest.HomeIsYours += () => theirs++;
            wick.Guest.Join();
            Play(2);
            Assert.AreEqual(0, wick.Guest.Bosses[NobodyHome.Number].PartHealth);
            Assert.AreEqual((1, 1), (mine, theirs));
        }

        [Test]
        public void NobodyWonSavesTheWinBeforeTakingDownTheShutters()
        {
            Pc reed = ByHisStove();
            WaitForTheOpenStove();
            host.SetBoss(Home.With(1, 0));
            SavedWorld pending = null;
            host.HouseChanged += () =>
            {
                if (Home.PartHealth != 1)
                    return;
                Assert.IsTrue(harbour.Bosses.IsStillToLeave(NobodyHome.Number));
                AssertShut(0, true);
                AssertShut(1, true);
                Assert.IsNull(pending);
                pending = Reopened(harbour);
            };
            Hit(reed, Swing(reed), Stove);
            Fight(1);
            Assert.IsNotNull(pending);
            CheckWonRoom();
            Use(pending);
            Assert.AreEqual(1, Home.PartHealth);
            Play(1);
            CheckWonRoom();
        }

        [Test]
        public void NobodyWonFurnishingLeadsToTheSameRoom()
        {
            Pc reed = Furnish();
            int wins = 0;
            reed.Guest.HomeIsYours += () => wins++;
            Fight(31);
            CheckWonRoom();
            Assert.AreEqual(1, wins);
            Assert.AreEqual(ObjectKind.PearlLamp, objects[At(8, 0)].Kind);
            Assert.AreEqual(1, objects.All.Count(it => house.Inside.Contains(it.Spot) && it.Type.IsRoomLight));
        }

        private void CheckWonRoom()
        {
            Assert.AreEqual((BossPhase.Beaten, 0), (Home.Phase, Home.PartHealth));
            Assert.IsFalse(harbour.Bosses.IsStillToLeave(NobodyHome.Number));
            int frame = 0;
            for (int x = 0; x < 20; x++)
                for (int y = -2; y < 10; y++)
                {
                    Spot at = At(x, y);
                    Assert.IsFalse(harbour.Rooms.IsBossPlace(at));
                    if (house.Inside.Contains(at) || y >= 0 && y < 2)
                        Assert.AreEqual(BlockKind.None, truth[at].Kind, at.ToString());
                    else
                    {
                        Assert.AreEqual((BlockKind.Timber, BlockShape.Full), (truth[at].Kind, truth[at].Shape), at.ToString());
                        frame++;
                    }
                }
            Assert.AreEqual(104, frame);
            foreach (int x in new[] { 1, 18 })
            {
                Assert.AreEqual(ObjectKind.Door, objects[At(x, 0)].Kind);
                RoomReport room = harbour.Rooms.ReportFor(At(x, 0), At(10, 0).X);
                Assert.AreEqual((128, 8, 8), (room.Size, room.Height, room.PassedCount));
                Assert.IsTrue(harbour.Rooms.IsFreeRoom(At(x, 0), At(10, 0).X));
            }
        }

        [Test]
        public void NobodyWonAReopenedWinMakesOneRoomOnce()
        {
            PendingHome();
            Assert.AreEqual((BossPhase.Beaten, 1), (Home.Phase, Home.PartHealth));
            Play(1);
            CheckWonRoom();
            for (int x = 2; x <= 17; x++)
                for (int y = 0; y < 8; y++)
                    Assert.AreEqual(WallKind.BuiltTimber, truth[At(x, y)].Wall);
            Assert.AreEqual(ObjectKind.Lamp, objects[At(8, 0)].Kind);
            Assert.AreEqual(ObjectKind.Table, objects[At(9, 0)].Kind);
            Assert.AreSame(objects[At(9, 0)], objects[At(10, 0)]);
            Assert.AreEqual(ObjectKind.Chair, objects[At(11, 0)].Kind);
            Assert.IsNull(objects[At(2, 0)]);
            Assert.IsNull(objects[At(17, 0)]);
            truth[At(9, 9)] = default(Block).Placed(BlockKind.Brick);
            truth[At(1, 2)] = default;
            objects.LetGo(At(1, 2), loose);
            for (int i = 0; i < 2; i++)
            {
                Use(Reopened(harbour));
                Play(1);
                Assert.AreEqual(0, Home.PartHealth);
                Assert.AreEqual(BlockKind.Brick, truth[At(9, 9)].Kind);
                Assert.IsNull(objects[At(1, 0)]);
                Assert.AreEqual(BlockKind.None, truth[At(1, 2)].Kind);
            }
        }

        [Test]
        public void NobodyWonReturnsOnlyWhatLosesSupport()
        {
            PendingHome();
            truth[At(4, 0)] = default(Block).Placed(BlockKind.Timber, BlockShape.Platform);
            Furniture(ItemKind.Chair, 4, 1);
            Furniture(ItemKind.Chair, 9);
            WorldObject kept = objects[At(9, 0)];
            truth[At(7, 6)] = default(Block).Walled(WallKind.BuiltGlass).WallPainted(7);
            Block wall = truth[At(7, 6)];
            Play(1);
            CheckWonRoom();
            Assert.AreSame(kept, objects[At(9, 0)]);
            Assert.AreEqual(wall, truth[At(7, 6)]);
            Assert.AreEqual(1, Lies(ItemKind.Platform));
            Assert.AreEqual(1, Lies(ItemKind.Chair));
            Assert.IsNull(objects[At(11, 0)]);
            Assert.AreEqual(ObjectKind.Table, objects[At(3, 0)].Kind);
            Assert.AreEqual(ObjectKind.Lamp, objects[At(8, 0)].Kind);
            Assert.IsNull(objects[At(4, 1)]);
        }

        [TestCase(1, 0)]
        [TestCase(18, 0)]
        [TestCase(0, 2)]
        [TestCase(19, 2)]
        public void NobodyWonWaitsForTheDoorAndLintelAcrossSaves(int column, int row)
        {
            PendingHome();
            for (int i = 0; i < 2; i++)
            {
                Body body = InHouse(column + 0.5f, row);
                WorldGuest own = host.JoinHere(1, With(new Stack(ItemKind.Brick, 9)), body);
                Play(0.5);
                Assert.AreEqual(1, own.Bosses[NobodyHome.Number].PartHealth);
                Assert.IsTrue(harbour.Bosses.IsStillToLeave(NobodyHome.Number));
                AssertShut(0, false);
                AssertShut(1, false);
                int near = column < 10 ? 1 : 18;
                own.Place(10, At(near, 1), BlockShape.Full, body, Nobody);
                Assert.AreEqual(BlockKind.None, truth[At(near, 1)].Kind);
                if (i == 0)
                    Use(Reopened(harbour));
            }
            host.See(1, InHouse(10));
            Play(1);
            CheckWonRoom();
        }
    }
}
