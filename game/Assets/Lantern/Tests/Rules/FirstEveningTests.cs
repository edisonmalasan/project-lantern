using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [TestCase("127.0.0.1")]
        [TestCase("localhost")]
        [TestCase("LOCALHOST")]
        [TestCase("::1")]
        public void FirstEveningOnlyALocalGuestUsesTheSecondFolder(string address)
        {
            Assert.AreEqual("FirstEvening-second", FirstEvening.Folder(false, address));
            Assert.AreEqual("FirstEvening", FirstEvening.Folder(true, address));
        }

        [TestCase("localhost.example.org")]
        [TestCase("127.0.0.10")]
        [TestCase("192.168.0.1")]
        [TestCase("2001:db8::1")]
        public void FirstEveningJoiningAFriendAwayKeepsTheUsualCharacter(string address) =>
            Assert.AreEqual("FirstEvening", FirstEvening.Folder(false, address));

        [Test]
        public void FirstEveningPickWaitsForDiggableGroundThenLeavesAtTheLastBlow()
        {
            Set(162, 150, BlockKind.Stone);
            Set(158, 150, BlockKind.HardStone);
            (Pc pc, WorldHand hand) = Handed();
            var help = new FirstEvening(pc.Character.Bag);
            Use(hand, pc, Point(158.5f, 150.5f), Tick);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false));
            Use(hand, pc, Point(162.5f, 150.5f), Tick);
            Assert.AreEqual(WorldHint.Dig, help.Show(hand, Tick, false));
            Use(hand, pc, Point(162.5f, 150.5f, true), 0.3);
            Assert.AreEqual(WorldHint.Dig, help.Show(hand, 0.3, false));
            Use(hand, pc, Point(162.5f, 150.5f, true), 0.38);
            Assert.AreEqual(1, hand.Progress);
            Assert.AreEqual(WorldHint.None, help.Show(hand, 0.38, false));
            Use(hand, pc, Push(0, -1), Tick);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false));
        }

        [Test]
        public void FirstEveningOnlyABlockInHandTeachesPlacing()
        {
            (Pc pc, WorldHand hand) = Handed((3, new Stack(ItemKind.StoneWall, 1)), (4, new Stack(ItemKind.Stone, 3)));
            var help = new FirstEvening(pc.Character.Bag);
            foreach (int place in new[] { 1, 2, 3, 5 })
            {
                Use(hand, pc, new HandInput { Choose = place }, Tick);
                Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false));
            }
            Use(hand, pc, new HandInput { Choose = 4 }, Tick);
            Assert.AreEqual(WorldHint.Place, help.Show(hand, Tick, false), "before aiming");
            Use(hand, pc, Point(162.5f, 150.5f, true), Tick);
            Assert.AreEqual(WorldHand.Deed.Place, hand.Action);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false));
            Use(hand, pc, default, Tick);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false));
        }

        [Test]
        public void FirstEveningNewThingsWaitThroughARefusalAndLeaveWhenChosen()
        {
            (Pc pc, WorldHand hand) = Handed();
            Bag bag = pc.Character.Bag;
            var help = new FirstEvening(bag);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false), "the starting bag");
            bag.Put(2, new Stack(ItemKind.Lamp, 1));
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false), "one fewer");
            bag.Put(2, new Stack(ItemKind.Lamp, 2));
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, true));
            Assert.AreEqual(WorldHint.QuickBar, help.Show(hand, Tick, false));
            Assert.AreEqual(WorldHint.None, help.Show(hand, 10, true));
            Assert.AreEqual(WorldHint.QuickBar, help.Show(hand, Tick, false));
            Use(hand, pc, new HandInput { Turn = 1 }, Tick);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false));
            bag.Put(5, new Stack(ItemKind.Stone, 1));
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false));
        }

        [Test]
        public void FirstEveningOneLineAtATimeForFourVisibleSecondsEach()
        {
            (Pc pc, WorldHand hand) = Handed();
            var help = new FirstEvening(pc.Character.Bag);
            Use(hand, pc, Push(0, -1), Tick);
            Assert.AreEqual(WorldHint.None, help.Show(hand, 1, true));
            Assert.AreEqual(WorldHint.Dig, help.Show(hand, Tick, false));
            pc.Character.Bag.Put(47, new Stack(ItemKind.Stone, 1));
            Assert.AreEqual(WorldHint.Dig, help.Show(hand, 3.75, false));
            Assert.AreEqual(WorldHint.None, help.Show(hand, 6, true));
            Assert.AreEqual(WorldHint.QuickBar, help.Show(hand, 0.25, false));
            Assert.AreEqual(WorldHint.QuickBar, help.Show(hand, 3.75, false));
            Assert.AreEqual(WorldHint.None, help.Show(hand, 0.25, false));
            pc.Character.Bag.Put(3, new Stack(ItemKind.Stone, 1));
            Assert.AreEqual(WorldHint.None, help.Show(hand, 1, false));
        }

        [Test]
        public void FirstEveningChangingSlotsDismissesTheDigLineAndPlacingTimesOut()
        {
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(163, 150), 5));
            (Pc pc, WorldHand hand) = Handed((4, new Stack(ItemKind.Stone, 1)));
            var help = new FirstEvening(pc.Character.Bag);
            Use(hand, pc, Point(163.5f, 150.5f), Tick);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false), "a tree needs the axe");
            Use(hand, pc, Push(0, -1), Tick);
            Assert.AreEqual(WorldHint.Dig, help.Show(hand, Tick, false));
            Use(hand, pc, new HandInput { Choose = 1 }, Tick);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false));
            Use(hand, pc, new HandInput { Choose = 4 }, Tick);
            Assert.AreEqual(WorldHint.Place, help.Show(hand, Tick, false));
            Assert.AreEqual(WorldHint.None, help.Show(hand, 4, false));
            Use(hand, pc, new HandInput { Choose = 0 }, Tick);
            Use(hand, pc, Push(0, -1), Tick);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false));
        }

        [Test]
        public void FirstEveningMovingAStackIsNotFindingSomething()
        {
            (Pc pc, WorldHand hand) = Handed();
            Bag bag = pc.Character.Bag;
            var help = new FirstEvening(bag);
            bag.Put(2, new Stack(ItemKind.Lamp, 1));
            bag.Put(4, new Stack(ItemKind.Lamp, 1));
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false));
            bag.Put(4, new Stack(ItemKind.Stone, 1));
            Assert.AreEqual(WorldHint.QuickBar, help.Show(hand, Tick, false));
        }

        [Test]
        public void FirstEveningPuttingDownAWallDoesNotTeachPlacingABlock()
        {
            (Pc pc, WorldHand hand) = Handed((3, new Stack(ItemKind.StoneWall, 2)), (4, new Stack(ItemKind.Stone, 2)));
            var wall = Point(162.5f, 150.5f, true);
            wall.Choose = 3;
            var help = new FirstEvening(pc.Character.Bag);
            Use(hand, pc, wall, Tick);
            Assert.AreEqual(WorldHand.Deed.Place, hand.Action);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false));
            Use(hand, pc, new HandInput { Choose = 4 }, Tick);
            Assert.AreEqual(WorldHint.Place, help.Show(hand, Tick, false));
            Use(hand, pc, new HandInput { Choose = 2 }, Tick);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false), "the lamp is not a Block");
            Use(hand, pc, new HandInput { Choose = 4 }, Tick);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false), "already shown");
        }

        [Test]
        public void FirstEveningARefusalDoesNotSaveAnOldTargetOrDelayACompletedAction()
        {
            (Pc pc, WorldHand hand) = Handed((3, new Stack(ItemKind.Stone, 2)));
            var help = new FirstEvening(pc.Character.Bag);
            Use(hand, pc, Push(0, -1), Tick);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, true));
            Use(hand, pc, default, Tick);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false));
            var place = Point(162.5f, 150.5f, true);
            place.Choose = 3;
            Use(hand, pc, place, Tick);
            Assert.AreEqual(WorldHand.Deed.Place, hand.Action);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, true));
            Use(hand, pc, default, Tick);
            Assert.AreEqual(WorldHint.None, help.Show(hand, Tick, false));
        }
    }
}
