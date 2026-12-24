using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>A planted Street Lamp among what stands in the World.</summary>
    public sealed class LampsAndObjectsTests
    {
        private const int Anna = 1;

        private World world;
        private WorldObjects objects;

        // Flat ground: its top is at height 1.
        [SetUp]
        public void FlatGround()
        {
            world = new World(40, 12);
            for (int x = 0; x < 40; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
            objects = new WorldObjects(world);
        }

        private bool Stand() => objects.Lamps.Stand(world, Anna, new Spot(12, 1), objects);

        [Test]
        public void ItDoesNotStandWhereSomethingElseDoes()
        {
            objects.Put(new WorldObject(ItemKind.Table, new Spot(11, 1)));

            Assert.IsFalse(Stand());
        }

        [Test]
        public void NothingIsPutIntoItsSpots()
        {
            var player = new Body(10.5f, 1.4f, 0.8f, 0.8f);
            Assert.AreEqual(Refusal.None, objects.MayPlace(ObjectKind.Chest, new Spot(12, 1), player, new Body[0]));
            Assert.IsFalse(objects.IsProtected(new Spot(12, 3)));
            Assert.IsTrue(Stand());

            Assert.AreEqual(Refusal.Taken, objects.MayPlace(ObjectKind.Chest, new Spot(12, 1), player, new Body[0]));
            Assert.IsTrue(objects.IsProtected(new Spot(12, 3)), "No Block either.");
            Assert.IsFalse(objects.IsProtected(new Spot(12, 0)), "The Block under it may be dug: it comes back.");
        }

        [Test]
        public void ItShinesAmongTheLights()
        {
            CollectionAssert.IsEmpty(objects.Lights);
            Stand();

            CollectionAssert.AreEqual(new[] { LightSource.Round(new Spot(12, 3), 8) }, objects.Lights.ToArray());
        }

        [Test]
        public void TheHostStandsItAmongTheWorldsObjects()
        {
            var host = new WeaponHost(objects.Lamps);
            var bag = new Bag();
            bag.Put(1, new Stack(ItemKind.StreetLamp, 1));
            host.Use(new Blow(Anna, 1, ItemKind.StreetLamp, ItemKind.StreetLamp, 10.5f, 1.4f, 1, 0, 100), bag,
                new Body(10.5f, 1.4f, 0.8f, 0.8f), 100, out _);

            Assert.AreEqual(HitRefusal.None, host.Plant(Anna, 1, world, new Spot(12, 1), objects, new Body(10.5f, 1.4f, 0.8f, 0.8f), 100.3));

            Assert.AreEqual(new Spot(12, 1), objects.Lamps.Of(Anna).Value.Foot);
        }
    }
}
