using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The hand on Blocks: where it aims, what holding and pressing do with what is in it.
    // The player stands at 160.5 with their feet in row 150; rows below are stone.
    public sealed partial class WorldMessagesTests
    {
        private static HandInput Point(float x, float y, bool use = false) => new HandInput { Pointer = (x, y), Use = use };

        private static HandInput Push(float x, float y, bool use = false) => new HandInput { Stick = (x, y), Use = use };

        // The same buttons for so long. It gives what the hand said no to on the way.
        private List<Refusal> Use(WorldHand hand, Pc pc, HandInput input, double seconds)
        {
            var said = new List<Refusal>();
            for (double end = now + seconds; now < end - Tick / 2;)
            {
                Refusal refusal = hand.Step(Tick, input, pc.Body, Nobody, now + Tick);
                if (refusal != Refusal.None)
                    said.Add(refusal);
                PlayATick();
            }
            return said;
        }

        // A press: down for one step, up again, and time for the Host's answer.
        private List<Refusal> Press(WorldHand hand, Pc pc, HandInput input)
        {
            input.Use = true;
            List<Refusal> said = Use(hand, pc, input, Tick);
            input.Use = false;
            input.Choose = null;
            said.AddRange(Use(hand, pc, input, 1));
            return said;
        }

        private (Pc, WorldHand) Handed(params (int Place, Stack Stack)[] holds)
        {
            var bag = Bag.ToStartWith();
            foreach ((int place, Stack stack) in holds)
                bag.Put(place, stack);
            Pc pc = Joined(1, character: new SavedCharacter(System.Guid.NewGuid(), "Reed", bag));
            return (pc, new WorldHand(pc.Guest, pc.Character));
        }

        private void Set(int x, int y, BlockKind kind) => truth[new Spot(x, y)] = new Block(kind);

        private BlockKind KindAt(int x, int y) => truth[new Spot(x, y)].Kind;

        [Test]
        public void HoldingUseDigsAColumnTwoHighWhenTheSwingIsOver()
        {
            Set(162, 150, BlockKind.Stone);
            Set(162, 151, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();

            Use(hand, reed, Point(162.5f, 150.5f, use: true), 0.5);

            Assert.AreEqual(new Spot(162, 150), hand.Target);
            Assert.AreEqual(new Spot(162, 151), hand.Second);
            Assert.AreEqual(Refusal.None, hand.Why);
            Assert.AreEqual(0.75, hand.Progress, 0.05, "a scrap pick takes two thirds of a second in stone");
            Assert.AreEqual(BlockKind.Stone, KindAt(162, 150), "not yet");

            Use(hand, reed, Point(162.5f, 150.5f, use: true), 0.25);
            Play(1);

            Assert.AreEqual(BlockKind.None, KindAt(162, 150));
            Assert.AreEqual(BlockKind.None, KindAt(162, 151));
        }

        [Test]
        public void ASwingTakesAsLongAsTheSlowestOfTheColumn()
        {
            Set(162, 150, BlockKind.Silt);
            Set(162, 151, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();

            Use(hand, reed, Point(162.5f, 150.5f, use: true), 0.5);
            Assert.AreEqual(BlockKind.Silt, KindAt(162, 150), "silt alone would be through");
            Assert.AreEqual(WorldHand.Deed.Dig, hand.Action);
            Assert.AreEqual(2.0 / 3, hand.Duration, 0.0001, "the slower Block");
            Assert.IsNull(hand.Push);

            Use(hand, reed, Point(162.5f, 150.5f, use: true), 0.18);
            Assert.AreEqual(1, hand.Progress, "the last blow");
            Assert.AreEqual(WorldHand.Deed.Dig, hand.Action);
            Assert.AreEqual(2.0 / 3, hand.Duration, 0.0001);
            Use(hand, reed, new HandInput(), Tick);
            Assert.AreEqual(WorldHand.Deed.None, hand.Action);
            Assert.AreEqual(0, hand.Duration);
            Assert.AreEqual(0, hand.Progress);
            Play(1);
            Assert.AreEqual(BlockKind.None, KindAt(162, 150));
            Assert.AreEqual(BlockKind.None, KindAt(162, 151));
        }

        [Test]
        public void LettingGoOrAimingElsewhereStartsTheSwingAnew()
        {
            Set(162, 150, BlockKind.Stone);
            Set(158, 150, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();

            Use(hand, reed, Point(162.5f, 150.5f, use: true), 0.5);
            Use(hand, reed, Point(162.5f, 150.5f), 0.1);
            Assert.AreEqual(0, hand.Progress);
            Use(hand, reed, Point(162.5f, 150.5f, use: true), 0.5);
            Use(hand, reed, Point(158.5f, 150.5f, use: true), 0.5);
            Play(1);

            Assert.AreEqual(BlockKind.Stone, KindAt(162, 150));
            Assert.AreEqual(BlockKind.Stone, KindAt(158, 150));
        }

        [TestCase(161, TestName = "{m}(Stone in front)")]
        [TestCase(163, TestName = "{m}(Stone behind)")]
        public void ABlockThatThePickCannotOpenIsShownWithWhyNotAndSaidAtThePress(int stoneX)
        {
            Set(162, 150, BlockKind.HardStone);
            Set(stoneX, 150, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();

            List<Refusal> said = Use(hand, reed, Point(162.5f, 150.5f, use: true), 2);

            Assert.AreEqual(new Spot(162, 150), hand.Target, "the HardStone under the mouse");
            Assert.AreEqual(Refusal.PickTooWeak, hand.Why);
            Assert.AreEqual(WorldHand.Deed.None, hand.Action);
            Assert.AreEqual(0, hand.Duration);
            CollectionAssert.AreEqual(new[] { Refusal.PickTooWeak }, said, "once for the press");
            Assert.AreEqual(BlockKind.Stone, KindAt(stoneX, 150));
        }

        [Test]
        public void APointerOutOfReachWithNothingOnTheWayShowsTooFar()
        {
            Set(170, 150, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();

            Use(hand, reed, Point(170.5f, 150.5f), Tick);

            Assert.AreEqual(new Spot(170, 150), hand.Target);
            Assert.AreEqual(Refusal.TooFar, hand.Why);
        }

        [TestCase(162.5f, TestName = "{m}(short of it)")]
        [TestCase(180.5f, TestName = "{m}(far beyond it)")]
        public void APointerOnNothingTakesTheFirstThingThatWay(float x)
        {
            Set(164, 150, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();

            Use(hand, reed, Point(x, 150.5f), Tick);

            Assert.AreEqual(new Spot(164, 150), hand.Target);
            Assert.AreEqual(Refusal.None, hand.Why);
        }

        [Test]
        public void TheStickTakesTheFirstThingThatWayAlsoOneThatOnlyBarsTheHead()
        {
            Set(163, 151, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();

            Use(hand, reed, Push(1, 0), Tick);
            Assert.AreEqual(new Spot(163, 151), hand.Target);
            Assert.IsNull(hand.Second, "nothing under it");

            Use(hand, reed, Push(0, -1), Tick);
            Assert.AreEqual(new Spot(160, 149), hand.Target);
            Assert.AreEqual(new Spot(160, 148), hand.Second, "downwards the column goes on down");
        }

        [Test]
        public void TheStickCountsBeforeTheMouseAndWithNeitherNothingIsAimed()
        {
            Set(158, 150, BlockKind.Stone);
            Set(162, 150, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();

            var both = Point(162.5f, 150.5f);
            both.Stick = (-1, 0);
            Use(hand, reed, both, Tick);
            Assert.AreEqual(new Spot(158, 150), hand.Target);

            List<Refusal> said = Use(hand, reed, new HandInput { Use = true }, 1);
            Assert.IsNull(hand.Target);
            CollectionAssert.IsEmpty(said);
            Assert.AreEqual(BlockKind.Stone, KindAt(162, 150));
        }

        [TestCase(ItemKind.Stone)]
        [TestCase(ItemKind.StoneWall)]
        public void HoldingUsePlacesAtOnceThenOnceEachPush(ItemKind kind)
        {
            (Pc reed, WorldHand hand) = Handed((1, new Stack(kind, 5)));
            var first = Point(162.5f, 150.5f, use: true);
            first.Choose = 1;
            Use(hand, reed, first, Tick);
            Assert.AreEqual(WorldHand.Deed.Place, hand.Action);
            Assert.AreEqual(new Spot(162, 150), hand.Push);
            var next = Point(163.5f, 150.5f, use: true);
            Use(hand, reed, next, 0.14);
            Assert.IsNull(hand.Push);
            Assert.IsFalse(IsBuilt(163), "too soon");
            Use(hand, reed, next, Tick);
            Assert.AreEqual(new Spot(163, 150), hand.Push, "0.16 seconds");
            Use(hand, reed, Push(1, -0.1f, use: true), 0.14);
            Assert.IsFalse(IsBuilt(161), "each push takes its time");
            Use(hand, reed, Push(1, -0.1f, use: true), Tick);
            Assert.AreEqual(new Spot(161, 150), hand.Push);

            Use(hand, reed, new HandInput(), Tick);
            Press(hand, reed, Point(164.5f, 150.5f));
            for (int x = 161; x <= 164; x++)
                Assert.IsTrue(IsBuilt(x), $"column {x}");
            Assert.AreEqual(1, reed.Character.Bag[1].Count);
            AssertTheSame(reed);

            bool IsBuilt(int x)
            {
                Block block = reed.Guest.World[new Spot(x, 150)];
                return kind == ItemKind.Stone ? block.Kind == BlockKind.Stone : block.Wall == WallKind.BuiltStone;
            }
        }

        [Test]
        public void HoldingUseAfterTheLastBlockDoesNotDigItBackUp()
        {
            (Pc reed, WorldHand hand) = Handed((1, new Stack(ItemKind.Stone, 1)));
            var at = Point(162.5f, 150.5f, use: true);
            at.Choose = 1;
            CollectionAssert.IsEmpty(Use(hand, reed, at, 2));
            Assert.IsTrue(reed.Character.Bag[1].IsNothing);
            Assert.AreEqual(BlockKind.Stone, KindAt(162, 150));
            Assert.AreEqual(WorldHand.Deed.None, hand.Action);
            AssertTheSame(reed);
        }

        [Test]
        public void HoldingUseDoesNotKeepAskingWhereTheHostSaidNo()
        {
            (Pc reed, WorldHand hand) = Handed((1, new Stack(ItemKind.Stone, 5)));
            var said = new List<Refusal>();
            reed.Guest.HostRefused += said.Add;
            // Only the Host knows there is a lamp here.
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(161, 150)));
            var at = Point(161.5f, 150.5f, use: true);
            at.Choose = 1;
            CollectionAssert.IsEmpty(Use(hand, reed, at, 1));
            Play(1);
            CollectionAssert.AreEqual(new[] { Refusal.Protected }, said);
            Assert.AreEqual(BlockKind.None, KindAt(161, 150));
            Assert.IsNull(hand.Push);
            Assert.AreEqual(Refusal.Protected, hand.Why);
            Use(hand, reed, Point(162.5f, 150.5f, use: true), Tick);
            Assert.AreEqual(new Spot(162, 150), hand.Push, "a different Spot is free");
            Use(hand, reed, new HandInput(), Tick);
            Use(hand, reed, at, Tick);
            Assert.AreEqual(new Spot(161, 150), hand.Push, "a new press tries again");
        }

        [Test]
        public void APointerOnABlockPlacesBeforeItAndTheStickTakesTheFirstFreePlace()
        {
            Set(163, 150, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed((1, new Stack(ItemKind.Stone, 5)));
            var on = Point(163.5f, 150.5f);
            on.Choose = 1;

            Use(hand, reed, on, Tick);
            Assert.AreEqual(new Spot(162, 150), hand.Target);
            Assert.AreEqual(Refusal.None, hand.Why);
            Assert.IsNull(hand.Second);

            Use(hand, reed, Push(1, 0), Tick);
            Assert.AreEqual(new Spot(161, 150), hand.Target);
        }

        [Test]
        public void ABlockedStickShowsTheNearestRejectionButStillPrefersALegalPlace()
        {
            for (int x = 161; x <= 166; x++)
                Set(x, 150, BlockKind.Stone);
            Set(161, 151, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed((1, new Stack(ItemKind.Stone, 5)));
            var right = Push(1, 0, use: true);
            right.Choose = 1;
            CollectionAssert.AreEqual(new[] { Refusal.Taken }, Use(hand, reed, right, 0.5));
            Assert.AreEqual(new Spot(161, 150), hand.Target);
            Assert.AreEqual(Refusal.Taken, hand.Why);
            Assert.IsNull(hand.Push);
            Assert.AreEqual(5, reed.Character.Bag[1].Count);

            // The first cell above us is taken, but the one beyond it can be built on.
            Use(hand, reed, Push(1, 1), Tick);
            Assert.AreEqual(Refusal.None, hand.Why);
            Assert.AreNotEqual(new Spot(161, 150), hand.Target);
            Assert.NotNull(hand.Target);
        }

        [Test]
        public void UnarrivedGroundIsRefusedWithoutDiggingStaleBlocks()
        {
            (Pc reed, WorldHand hand) = Handed();
            Spot at = new Spot(162, 150);
            reed.Guest.Ground.Forget(Chunk.Of(at));
            Assert.AreEqual(Refusal.Protected, hand.Step(Tick, Point(162.5f, 150.5f, true), reed.Body, Nobody, now));
            Assert.AreEqual(at, hand.Target);
            Assert.AreEqual(WorldHand.Deed.None, hand.Action);
            Assert.IsNull(hand.Push);
        }

        [Test]
        public void APlaceWithNothingToHoldOnIsShownSoAndSaidAtThePress()
        {
            (Pc reed, WorldHand hand) = Handed((1, new Stack(ItemKind.Stone, 5)));
            var up = Point(160.5f, 154.5f);
            up.Choose = 1;

            up.Use = true;
            List<Refusal> said = Use(hand, reed, up, 1);

            Assert.IsNull(hand.Push);
            Assert.AreEqual(new Spot(160, 154), hand.Target);
            Assert.AreEqual(Refusal.NothingToHoldOn, hand.Why);
            CollectionAssert.AreEqual(new[] { Refusal.NothingToHoldOn }, said);
            Assert.AreEqual(5, reed.Character.Bag[1].Count);
            Use(hand, reed, Point(162.5f, 150.5f, use: true), Tick);
            Assert.AreEqual(new Spot(162, 150), hand.Push, "the frame is free now");
        }

        [Test]
        public void APlatformIsPlacedAsOne()
        {
            (Pc reed, WorldHand hand) = Handed((2, new Stack(ItemKind.Platform, 3)));
            var at = Point(162.5f, 150.5f);
            at.Choose = 2;

            CollectionAssert.IsEmpty(Press(hand, reed, at));

            Assert.AreEqual(BlockShape.Platform, truth[new Spot(162, 150)].Shape);
        }

        [Test]
        public void HoldingUsePutsDownOnlyOneLamp()
        {
            (Pc reed, WorldHand hand) = Handed((1, new Stack(ItemKind.Lamp, 2)));
            var at = Point(162.5f, 150.5f, use: true);
            at.Choose = 1;

            Use(hand, reed, at, Tick);
            Assert.AreEqual(new Spot(162, 150), hand.Push);
            CollectionAssert.IsEmpty(Use(hand, reed, Point(164.5f, 150.5f, use: true), 1));

            Assert.IsNull(hand.Push);
            Assert.AreEqual(ObjectKind.Lamp, objects[new Spot(162, 150)]?.Kind);
            Assert.IsNull(objects[new Spot(164, 150)]);
        }

        [Test]
        public void APressTakesBackWhatAPlayerPutDownAndLeavesWhatIsTheWorlds()
        {
            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(162, 150)));
            objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(158, 150)));
            (Pc reed, WorldHand hand) = Handed();

            CollectionAssert.IsEmpty(Press(hand, reed, Point(158.5f, 150.5f)));
            Assert.IsNull(hand.Target, "nothing to be done with it");
            Use(hand, reed, Point(162.5f, 150.5f, use: true), Tick);
            Assert.AreEqual(WorldHand.Deed.TakeBack, hand.Action);
            Assert.AreEqual(new Spot(162, 150), hand.Push);
            Play(1);

            Assert.IsNull(objects[new Spot(162, 150)]);
            Assert.IsNotNull(objects[new Spot(158, 150)]);
        }

        [Test]
        public void TheFirstLampIsRecognisedAndRefusedEvenWithAnEarlierLampToTheLeft()
        {
            var first = new Spot(162, 150);
            objects.Put(new WorldObject(ObjectKind.Start, new Spot(163, 150)));
            objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(157, 150)));
            objects.Put(new WorldObject(ObjectKind.Lamp, first));
            (Pc reed, WorldHand hand) = Handed();
            Assert.IsTrue(Waking.IsFirstLamp(reed.Guest.Objects, first));
            Assert.IsFalse(Waking.IsFirstLamp(reed.Guest.Objects, new Spot(157, 150)));
            CollectionAssert.AreEqual(new[] { Refusal.Protected }, Press(hand, reed, Point(162.5f, 150.5f)));
            Assert.AreEqual(first, hand.Target);
            Assert.IsNull(hand.Push);
            Assert.IsNotNull(objects[first]);
        }

        [Test]
        public void HoldingOnATreeCutsItInTheAxesTime()
        {
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(163, 150), 5));
            (Pc reed, WorldHand hand) = Handed();

            Use(hand, reed, Point(163.5f, 150.5f, use: true), 1.2);
            Assert.AreEqual(0.8, hand.Progress, 0.05, "a second and a half");
            Assert.AreEqual(WorldHand.Deed.Cut, hand.Action);
            Assert.AreEqual(1.5, hand.Duration);
            Assert.IsNotNull(objects[new Spot(163, 150)]);

            Use(hand, reed, Point(163.5f, 150.5f, use: true), 0.4);
            Play(1);
            Assert.IsNull(objects[new Spot(163, 150)]);
        }

        [Test]
        public void APressPicksWhatGrows()
        {
            objects.Put(new WorldObject(ObjectKind.Glowbud, new Spot(162, 150)));
            (Pc reed, WorldHand hand) = Handed();

            Use(hand, reed, Point(162.5f, 150.5f, use: true), Tick);
            Assert.AreEqual(WorldHand.Deed.Pick, hand.Action);
            Assert.AreEqual(new Spot(162, 150), hand.Push);
            Use(hand, reed, Point(162.5f, 150.5f, use: true), Tick);
            Assert.IsNull(hand.Push);
            Play(1);

            Assert.IsNull(objects[new Spot(162, 150)]);
        }

        [Test]
        public void WithAWeaponInTheHandTheButtonNeitherDigsNorShowsAFrame()
        {
            Set(162, 150, BlockKind.Stone);
            (Pc reed, WorldHand hand) = Handed();
            Assert.AreEqual(ItemKind.StrayHand, reed.Character.Bag[1].Thing.Kind, "a new character's");
            var at = Point(162.5f, 150.5f, use: true);
            at.Choose = 1;

            Use(hand, reed, at, Tick);
            Assert.IsNull(hand.Target, "no frame");
            CollectionAssert.IsEmpty(Use(hand, reed, at, 2));

            Assert.AreEqual(BlockKind.Stone, KindAt(162, 150));
        }

        [Test]
        public void TheQuickBarIsChosenByNumberAndByStepsRound()
        {
            (Pc reed, WorldHand hand) = Handed();
            Assert.AreEqual(0, hand.Held, "the tools");

            Use(hand, reed, new HandInput { Turn = -1 }, Tick);
            Assert.AreEqual(7, hand.Held);
            Use(hand, reed, new HandInput { Turn = 1 }, Tick);
            Assert.AreEqual(0, hand.Held);
            Use(hand, reed, new HandInput { Choose = 5 }, Tick);
            Assert.AreEqual(5, hand.Held);
            Use(hand, reed, new HandInput { Choose = 8 }, Tick);
            Assert.AreEqual(5, hand.Held, "there are only eight");
        }

        [Test]
        public void BeforeTheyAreInTheHandDoesNothing()
        {
            SavedCharacter character = NewCharacter("Reed");
            var hand = new WorldHand(new WorldGuest(character, bytes => Assert.Fail("nothing is asked")), character);

            Assert.AreEqual(Refusal.None, hand.Step(1, Point(1.5f, 1.5f, use: true), new Body(0.5f, 0.4f, 0.8f, 0.8f), Nobody, 1));
            Assert.IsNull(hand.Target);
        }
    }
}
