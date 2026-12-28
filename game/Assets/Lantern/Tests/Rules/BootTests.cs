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
    }
}
