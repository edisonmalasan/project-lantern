using System.Collections.Generic;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The Host's answer to a swing, a planting, a pull-out and a call of the Street Lamp.</summary>
    public sealed class LampHostTests
    {
        private const int Anna = 1, Dummy = 7;

        private WeaponHost host;
        private World world;
        private Bag bag;
        private int uses;

        [SetUp]
        public void OnFlatGround()
        {
            host = new WeaponHost();
            world = new World(60, 20);
            for (int x = 0; x < 60; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
            bag = new Bag();
            bag.Put(1, new Stack(ItemKind.StreetLamp, 1));
            uses = 0;
        }

        private HitRefusal Use(double now, int strength = 1, float x = 10.5f) => host.Use(
            new Blow(Anna, ++uses, ItemKind.StreetLamp, ItemKind.StreetLamp, x, 1.4f, 1, 0, now, strength), bag,
            new Body(x, 1.4f, 0.8f, 0.8f), now, out _);

        private HitRefusal Plant(int use, int column = 12, double now = 100.2, float seen = 10.5f) =>
            host.Plant(Anna, use, world, new Spot(column, 1), null, new Body(seen, 1.4f, 0.8f, 0.8f), now);

        [Test]
        public void ASwingHits35AndCanLeaveItStanding()
        {
            Assert.AreEqual(HitRefusal.None, Use(100));

            HitAnswer hit = host.Hit(Anna, 1, Dummy, new Body(12, 1.4f, 0.8f, 0.8f), 100.1);
            Assert.AreEqual((HitRefusal.None, 35, 1), (hit.Refusal, hit.Damage, hit.Light));
            Assert.AreEqual(HitRefusal.None, Plant(1));
            Assert.AreEqual(new Spot(12, 1), host.Lamps.Of(Anna).Value.Foot);
            Assert.AreEqual(HitRefusal.UnknownUse, Plant(1, 11), "A swing plants once.");
        }

        [Test]
        public void ASwingHitsEverythingItTouchesAsFarAsItReaches()
        {
            Use(100);
            Assert.AreEqual(HitRefusal.None, host.Hit(Anna, 1, Dummy, new Body(12, 1.4f, 0.8f, 0.8f), 100.1).Refusal);

            HitAnswer far = host.Hit(Anna, 1, Dummy + 1, new Body(15, 1.4f, 0.8f, 0.8f), 100.1);
            Assert.AreEqual((HitRefusal.None, 35, 0), (far.Refusal, far.Damage, far.Light));
            Assert.AreEqual(HitRefusal.AlreadyHit, host.Hit(Anna, 1, Dummy, new Body(12, 1.4f, 0.8f, 0.8f), 100.1).Refusal);
            Assert.AreEqual(HitRefusal.TooFar,
                host.Hit(Anna, 1, Dummy + 2, new Body(17, 1.4f, 0.8f, 0.8f), 100.1).Refusal);
        }

        [Test]
        public void APlantingThatCanNotBeIsRefused()
        {
            Use(100);
            Assert.AreEqual(HitRefusal.UnknownUse, Plant(9));
            Assert.AreEqual(HitRefusal.TooFar, Plant(1, 18));
            Assert.AreEqual(HitRefusal.TooFar,
                host.Plant(Anna, 1, world, new Spot(12, 8), null, new Body(10.5f, 1.4f, 0.8f, 0.8f), 100.2));
            world[new Spot(12, 2)] = new Block(BlockKind.Stone);
            Assert.AreEqual(HitRefusal.NothingThere, Plant(1), "The Spot is taken: it jumps back.");
            Assert.IsNull(host.Lamps.Of(Anna));

            Use(101);
            host.Stopped(Anna, 2);
            Assert.AreEqual(HitRefusal.UnknownUse, Plant(2, 11, 101.2), "A dash broke it off.");
        }

        [Test]
        public void WhileItStandsItCanNotBeSwungAndOnlyThenCanItBePulled()
        {
            Assert.AreEqual(HitRefusal.NothingThere, Use(100, 2));
            Use(101);
            Plant(2, now: 101.2);

            Assert.AreEqual(HitRefusal.NotCarried, Use(102));
            Assert.AreEqual(HitRefusal.TooFar, Use(103, 2, 6f), "More than 3 from the post, and a little for a late picture.");
            Assert.IsNotNull(host.Lamps.Of(Anna));
            Assert.AreEqual(HitRefusal.None, Use(104, 2, 9.5f));
            Assert.IsNotNull(host.Lamps.Of(Anna), "Still in the ground: the blow has not come.");
            Assert.AreEqual(52, host.Hit(Anna, uses, Dummy, new Body(12, 1.4f, 0.8f, 0.8f), 104.1).Damage);
            Assert.IsNull(host.Lamps.Of(Anna), "A hit is a blow.");
            Assert.AreEqual(HitRefusal.UnknownUse, Plant(uses, now: 104.2), "A pull-out plants nothing.");
        }

        [Test]
        public void APlantingIsJudgedWhereThePlayerIsThen()
        {
            Use(100);

            // They have run on 8 Blocks during the swing, and it goes in beside them.
            Assert.AreEqual(HitRefusal.None, Plant(1, 20, seen: 18.5f));
            host.Lamps.Remove(Anna);
            Use(103);
            // Where they swung is no help once they are far off.
            Assert.AreEqual(HitRefusal.TooFar, Plant(uses, 12, 103.2, seen: 25f));
        }

        [Test]
        public void APullOutThatIsBrokenOffLeavesItStanding()
        {
            Use(100);
            Plant(1);
            Assert.AreEqual(HitRefusal.None, Use(101, 2, 11f));
            host.Stopped(Anna, uses);

            Assert.IsNotNull(host.Lamps.Of(Anna));
            Assert.AreEqual(HitRefusal.UnknownUse, host.Pull(Anna, uses, 101.1));
            Assert.IsNotNull(host.Lamps.Of(Anna));
        }

        [Test]
        public void TheBlowOfAPullOutTakesItOutOfTheGround()
        {
            Use(100);
            Plant(1);
            Assert.AreEqual(HitRefusal.UnknownUse, host.Pull(Anna, 1, 100.3), "A swing pulls nothing out.");
            Assert.AreEqual(HitRefusal.None, Use(101, 2, 11f));

            Assert.AreEqual(HitRefusal.None, host.Pull(Anna, uses, 101.1));
            Assert.IsNull(host.Lamps.Of(Anna));
            Assert.AreEqual(52, host.Hit(Anna, uses, Dummy, new Body(12, 1.4f, 0.8f, 0.8f), 101.2).Damage);
        }

        [Test]
        public void APullOutCanNotHitOnceTheLampIsBackInTheHand()
        {
            Use(100);
            Plant(1);
            Use(101, 2, 11f);
            host.Recall(Anna, bag);

            Assert.AreEqual(HitRefusal.NothingThere, host.Pull(Anna, uses, 101.1));
            Assert.AreEqual(HitRefusal.NothingThere,
                host.Hit(Anna, uses, Dummy, new Body(12, 1.4f, 0.8f, 0.8f), 101.2).Refusal);
        }

        [Test]
        public void CalledItComesBack()
        {
            Use(100);
            Plant(1);

            Assert.AreEqual(HitRefusal.NotCarried, host.Recall(Anna, new Bag()));
            Assert.AreEqual(HitRefusal.None, host.Recall(Anna, bag));
            Assert.AreEqual(HitRefusal.NothingThere, host.Recall(Anna, bag));
            Assert.IsNull(host.Lamps.Of(Anna));
        }

        // One lamp, and it is in the bag, where it always was: nothing of it lies about or stays behind.
        [Test]
        public void WhoLeavesTakesTheirLampAlong()
        {
            Use(100);
            Plant(1);

            host.Forget(Anna);

            Assert.IsNull(host.Lamps.Of(Anna));
            Assert.AreEqual(HitRefusal.UnknownUse, Plant(1), "Its planting, late.");
        }
    }
}
