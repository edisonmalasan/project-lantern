using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The kick of The Other Boot by itself: docs/sandbox/ticket-boot.md, section 1. Online it is WorldBootTests' matter.</summary>
    public sealed class BootTests
    {
        private const int Floor = 10;

        private World world;
        private WorldObjects objects;

        [SetUp]
        public void AFloor()
        {
            world = new World(40, 40);
            for (int x = 0; x < 40; x++)
                for (int y = 0; y < Floor; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
            objects = new WorldObjects(world);
        }

        private static Blow Kick(float dirX, float dirY, ThreadEnd thread = default) =>
            new Blow(1, 1, ItemKind.OtherBoot, ItemKind.OtherBoot, 20.5f, Floor + 3, dirX, dirY, 0, thread: thread);

        // A thing without size, so far from the middle of the kicker.
        private bool Touches(Blow kick, float x, float y) => OtherBoot.Touches(world, objects, kick, new Body(kick.X + x, kick.Y + y, 0, 0));

        [Test]
        public void ItsNumbersAreTheTicketsAndItHasNoBeat()
        {
            Weapon boot = Weapon.OtherBoot;
            Assert.AreEqual((0.0, 0.10, 0.24, 1, WeaponClass.Steel), (boot.Start, boot.Hit, boot.Rest, boot.Strengths, boot.Class));
            Assert.AreEqual((10, 1.4f), (boot.Of(1).Damage, boot.Of(1).Reach));
            Item item = Item.Of(ItemKind.OtherBoot);
            Assert.AreEqual(("The Other Boot", ItemGroup.Weapon, 3, Rarity.Chiming), (item.Name, item.Group, item.Stage, item.Rarity));
        }

        [Test]
        public void HoldingRepeatsAndAPressALittleEarlyCarriesOver()
        {
            var hand = new Hand(Weapon.OtherBoot);
            List<(double, int)> Kicks(IEnumerable<HandEvent> said) =>
                said.Where(one => one.Kind == HandEventKind.Blow).Select(one => (System.Math.Round(one.At, 6), one.Strength)).ToList();
            var said = new List<HandEvent>(hand.Press(0));
            // Neither a dash nor a knockback breaks off what has no start.
            said.AddRange(hand.Dash(0.05));
            said.AddRange(hand.Knockback(0.2));
            said.AddRange(hand.Advance(0.68));
            CollectionAssert.AreEqual(new[] { (0.0, 1), (0.34, 1), (0.68, 1) }, Kicks(said));
            hand.Release(0.7);
            Assert.IsEmpty(Kicks(hand.Advance(5)));

            Assert.AreEqual(1, Kicks(hand.Press(10)).Count);
            hand.Release(10.01);
            // Too early is nothing.
            hand.Press(10.18);
            hand.Release(10.185);
            Assert.IsEmpty(Kicks(hand.Advance(10.4)));
            Assert.AreEqual(1, Kicks(hand.Press(11)).Count);
            hand.Release(11.01);
            hand.Press(11.2);
            hand.Release(11.21);
            CollectionAssert.AreEqual(new[] { (11.34, 1) }, Kicks(hand.Advance(12)));
        }

        [TestCase(1, 0, 1, 0)]
        [TestCase(-3, 2.9f, -1, 0)]
        [TestCase(2.9f, -3, 0, -1)]
        [TestCase(-0.1f, 0.2f, 0, 1)]
        [TestCase(5, 5, 1, 0)]
        [TestCase(-5, -5, -1, 0)]
        [TestCase(0, -1e-6f, 0, -1)]
        [TestCase(0, 0, 0, 0)]
        [TestCase(float.NaN, 1, 0, 0)]
        [TestCase(1, float.PositiveInfinity, 0, 0)]
        public void ASlantingAimIsOneOfFourWays(float dirX, float dirY, float x, float y) =>
            Assert.AreEqual((x, y), OtherBoot.Way(dirX, dirY));

        // Along the kick and across it.
        [TestCase(0, 0, true)]
        [TestCase(1.39f, 0.49f, true)]
        [TestCase(1.39f, -0.49f, true)]
        [TestCase(1.41f, 0, false)]
        [TestCase(1, 0.51f, false)]
        [TestCase(1, -0.51f, false)]
        [TestCase(-0.01f, 0, false)]
        public void ItReachesAsFarAndAsWideAsItsBoxInEachWay(float along, float across, bool touches)
        {
            Assert.AreEqual(touches, Touches(Kick(1, 0), along, across), "right");
            Assert.AreEqual(touches, Touches(Kick(-1, 0.3f), -along, across), "left");
            Assert.AreEqual(touches, Touches(Kick(0.3f, 1), across, along), "up");
            Assert.AreEqual(touches, Touches(Kick(0, -1), across, -along), "down");
        }

        [TestCase(1.39f, 0, true)]
        [TestCase(-1.39f, 0, true)]
        [TestCase(0, 1.39f, true)]
        [TestCase(0, -1.39f, true)]
        [TestCase(1.41f, 0, false)]
        [TestCase(1.1f, 1.1f, false)]
        public void OnAThreadItGoesAllRound(float x, float y, bool touches)
        {
            Assert.AreEqual(touches, Touches(Kick(1, 0, ThreadEnd.OnObject(new Spot(20, 20))), x, y));
            Assert.IsFalse(OtherBoot.Touches(world, objects, Kick(0, 0), new Body(20.5f, Floor + 3, 1, 1)), "no aim is no kick");
        }

        [Test]
        public void SolidGroundAndAShutDoorAreInTheWayAndAPlatformIsNot([Values] bool onAThread)
        {
            Blow kick = Kick(1, 0, onAThread ? ThreadEnd.OnObject(new Spot(20, 20)) : default);
            void Fill(Block block)
            {
                for (int y = Floor; y < Floor + 6; y++)
                    world[new Spot(21, y)] = block;
            }
            // Half in the column that is filled, and it begins behind the first tenth of that.
            var there = new Body(21.7f, kick.Y, 1.2f, 0.8f);
            Assert.IsTrue(OtherBoot.Touches(world, objects, kick, there));
            Fill(new Block(BlockKind.Timber, BlockShape.Platform));
            Assert.IsTrue(OtherBoot.Touches(world, objects, kick, there));
            Fill(new Block(BlockKind.Stone));
            Assert.IsFalse(OtherBoot.Touches(world, objects, kick, there));
            Fill(default);
            var door = new WorldObject(ObjectKind.Door, new Spot(21, Floor + 2));
            objects.Put(door);
            Assert.IsFalse(OtherBoot.Touches(world, objects, kick, there));
            typeof(WorldObject).GetProperty(nameof(WorldObject.IsOpen)).SetValue(door, true);
            Assert.IsTrue(OtherBoot.Touches(world, objects, kick, there));
        }

        [Test]
        public void OnlyTheFirstHitOfAKickDownwardsBounces()
        {
            Assert.IsTrue(OtherBoot.Bounces(Kick(0.2f, -1), 0));
            Assert.IsFalse(OtherBoot.Bounces(Kick(0.2f, -1), 1));
            Assert.IsFalse(OtherBoot.Bounces(Kick(1, -0.9f), 0));
            Assert.IsFalse(OtherBoot.Bounces(Kick(0, 1), 0));
        }

        // ---- Where the shadow waits

        private (float X, float Y) Toe(float x, float y, float dirX, float dirY) =>
            OtherBoot.Toe(world, objects, new Blow(1, 1, ItemKind.OtherBoot, ItemKind.OtherBoot, x, y, dirX, dirY, 0));

        // Over this toe. The floor is at 10.
        private BootShadow? Over(float x, float y, int count = 8) => OtherBoot.Shadow(world, objects, x, y, 5, count, 7);

        private void Put(int x, int y, BlockShape shape = BlockShape.Full) => world[new Spot(x, y)] = new Block(BlockKind.Stone, shape);

        private static void AssertSole(float left, float right, float top, float landing, BootShadow? seen)
        {
            Assert.IsNotNull(seen);
            Assert.AreEqual(left, seen.Value.Left, 0.003, "left");
            Assert.AreEqual(right, seen.Value.Right, 0.003, "right");
            Assert.AreEqual(top, seen.Value.Top, 0.003, "top");
            Assert.AreEqual(landing, seen.Value.Landing, 0.003, "landing");
        }

        [Test]
        public void ItGrowsFromTwoToFiveBlocksInEqualSteps()
        {
            Assert.AreEqual(2, OtherBoot.WidthOf(1));
            Assert.AreEqual(5, OtherBoot.WidthOf(8));
            for (int count = 1; count <= 8; count++)
            {
                float half = 1 + 1.5f * (count - 1) / 7;
                AssertSole(20.5f - half, 20.5f + half, 14, 10, Over(20.5f, 10.4f, count));
            }
            BootShadow one = Over(20.5f, 10.4f, 3).Value;
            Assert.AreEqual((5, 3, 7.0), (one.Use, one.Count, one.Leaves));
            foreach ((double at, float high) in new[] { (6.0, 14f), (7.0, 14f), (7.1, 12f), (7.2, 10f), (9.0, 10f) })
                Assert.AreEqual(high, one.HeightAt(at), 1e-4);
        }

        [TestCase(1, 0, 21.9f, 10.4f)]
        [TestCase(-1, 0.9f, 19.1f, 10.4f)]
        [TestCase(0, 1, 20.5f, 11.8f)]
        // Just over the floor.
        [TestCase(0, -1, 20.5f, 10.01f)]
        public void TheToeIsAsFarAsItReachesAlongItsWay(float dirX, float dirY, float x, float y)
        {
            (float toeX, float toeY) = Toe(20.5f, 10.4f, dirX, dirY);
            Assert.AreEqual(x, toeX, 0.002);
            Assert.AreEqual(y, toeY, 0.002);
        }

        [Test]
        public void TheToeStopsBeforeABlockOrAShutDoorAndOnAPlatformOnlyDownwards([Values] bool isADoor)
        {
            if (isADoor)
                objects.Put(new WorldObject(ObjectKind.Door, new Spot(21, Floor)));
            else
                Put(21, Floor);
            (float x, _) = Toe(20.5f, 10.4f, 1, 0);
            Assert.AreEqual(20.99f, x, 0.002);
            // The width is cut off there, and nowhere else.
            AssertSole(18.49f, 21, 14, 10, Over(x, 10.4f));

            Put(20, 14, BlockShape.Platform);
            Assert.AreEqual(15.01f, Toe(20.5f, 15.4f, 0, -1).Y, 0.002);
            AssertSole(18, 23, 19, 15, Over(20.5f, 15.01f));
            Assert.AreEqual(15.2f, Toe(20.5f, 13.8f, 0, 1).Y, 0.002, "up it goes through");
        }

        [Test]
        public void ATopOfAPlatformUnderTheToeIsTheLandingAndNoCeiling()
        {
            Put(21, 11, BlockShape.Platform);
            AssertSole(18, 23, 16, 12, Over(20.5f, 13));
            // From below it is not there.
            AssertSole(18, 23, 14, 10, Over(20.5f, 11.5f));
            // Nor is one that is all over it.
            Put(21, 11, BlockShape.Platform);
            AssertSole(18, 23, 14, 10, Over(20.5f, 10.4f));
        }

        [Test]
        public void OverADeepGapItEndsFourUnderTheToeAndNeverUnderTheWorld()
        {
            for (int x = 10; x < 30; x++)
                for (int y = 0; y < Floor; y++)
                    world[new Spot(x, y)] = default;
            AssertSole(18, 23, 10.4f, 6.4f, Over(20.5f, 10.4f));
            AssertSole(18, 23, 4, 0, Over(20.5f, 1.4f));
            // One leg of it stands on the edge.
            AssertSole(8.5f, 13.5f, 14, 10, Over(11, 10.4f));
        }

        [Test]
        public void AtTheEdgesOfTheWorldItIsCutOff()
        {
            AssertSole(0, 3, 14, 10, Over(0.5f, 10.4f));
            AssertSole(37, 40, 14, 10, Over(39.5f, 10.4f));
            Put(20, 36);
            AssertSole(18, 23, 40, 37, Over(20.5f, 38.5f));
            Assert.IsNull(Over(-0.5f, 10.4f));
        }

        [Test]
        public void TheLowestCeilingShortensTheTripAndTheHighestFloorToo()
        {
            Put(18, 13);
            AssertSole(18, 23, 13, 10, Over(20.5f, 10.4f));
            // Nothing is under it there with one kick.
            AssertSole(19.5f, 21.5f, 14, 10, Over(20.5f, 10.4f, 1));
            // A step under the row of the toe.
            Put(22, Floor);
            AssertSole(18, 23, 13, 11, Over(20.5f, 11.4f));
            // The row of the toe meets it.
            AssertSole(18, 22, 13, 10, Over(20.5f, 10.4f));
        }

        [TestCase(BlockShape.Half, 10.5f)]
        [TestCase(BlockShape.RisesRight, 11)]
        [TestCase(BlockShape.RisesLeft, 11)]
        [TestCase(BlockShape.CeilingRisesLeft, 11)]
        public void ItLandsOnTheTrueFaceOfAShape(BlockShape shape, float landing)
        {
            Put(20, Floor, shape);
            AssertSole(18, 23, landing + 4, landing, Over(20.5f, 11.4f));
        }

        [Test]
        public void OfASlopeOnlyThePartUnderTheSoleCounts()
        {
            // One kick reaches from 19.6 to 21.6.
            Put(21, Floor, BlockShape.RisesRight);
            AssertSole(19.6f, 21.6f, 14.6f, 10.6f, Over(20.6f, 11.4f, 1));
            Put(21, Floor, BlockShape.RisesLeft);
            AssertSole(19.6f, 21.6f, 15, 11, Over(20.6f, 11.4f, 1));
            Put(21, Floor, BlockShape.Full);
            world[new Spot(21, Floor)] = default;
            Put(21, 13, BlockShape.CeilingRisesLeft);
            AssertSole(19.6f, 21.6f, 13.4f, 10, Over(20.6f, 11.4f, 1));
            Put(21, 13, BlockShape.CeilingRisesRight);
            AssertSole(19.6f, 21.6f, 13, 10, Over(20.6f, 11.4f, 1));
        }

        [Test]
        public void ItGainsNothingBehindAWallAndIsNowhereInOne()
        {
            Put(22, Floor);
            AssertSole(19, 22, 14, 10, Over(21.5f, 10.4f));
            Assert.IsNull(Over(22.5f, 10.4f));
            Put(22, Floor, BlockShape.Half);
            Assert.IsNull(Over(22.5f, 10.4f));
            Assert.IsNotNull(Over(22.5f, 10.6f));
            objects.Put(new WorldObject(ObjectKind.Door, new Spot(25, Floor)));
            Assert.IsNull(Over(25.5f, 10.4f));
        }
    }
}
