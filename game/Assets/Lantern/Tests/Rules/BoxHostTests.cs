using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What the Host answers about a Grumpy Box.</summary>
    public sealed class BoxHostTests
    {
        private const int Anna = 1, Ben = 2, Dummy = 7;

        private World world;
        private WorldObjects objects;
        private WeaponHost host;
        private Bag bag;
        private int uses;

        [SetUp]
        public void OnFlatGround()
        {
            world = new World(60, 20);
            for (int x = 0; x < 60; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
            objects = new WorldObjects(world);
            host = new WeaponHost(objects.Lamps, objects.Boxes);
            bag = new Bag();
            bag.Put(1, new Stack(ItemKind.GrumpyBox, 1));
            bag.Put(2, new Stack(ItemKind.StrayHand, 1));
            uses = 0;
        }

        private static Body Seen(float x = 10.5f, float y = 1.4f) => new Body(x, y, 0.8f, 0.8f);

        private int Use(double now, ItemKind weapon = ItemKind.GrumpyBox)
        {
            Assert.AreEqual(HitRefusal.None, host.Use(
                new Blow(Anna, ++uses, weapon, weapon, 10.5f, 1.4f, 1, 0, now), bag, Seen(), now, out _));
            return uses;
        }

        private HitRefusal Place(int use, int column = 12, float seen = 10.5f, double now = 100.3) =>
            host.PlaceBox(Anna, use, world, new Spot(column, 1), objects, Seen(seen), now);

        private void Placed() => Assert.AreEqual(HitRefusal.None, Place(Use(100)));

        private HitRefusal Start(double at, double now, float x = 12.5f) => host.StartBox(Anna, at, Seen(x, 2.4f), now);

        [Test]
        public void ABatonSwingHitsFor10()
        {
            Use(100);

            HitAnswer hit = host.Hit(Anna, 1, Dummy, new Body(11.8f, 1.4f, 0.8f, 0.8f), 100.1);
            Assert.AreEqual((HitRefusal.None, 10, 1), (hit.Refusal, hit.Damage, hit.Light));
            Assert.AreEqual(HitRefusal.None, host.Hit(Anna, 1, Dummy + 1, new Body(13.5f, 1.4f, 0.8f, 0.8f), 100.1).Refusal,
                "It hits all it touches, as far as 1.4 and the room that is given.");
        }

        [Test]
        public void ABoxIsPutDownByAHeldBatonOnce()
        {
            Assert.AreEqual(HitRefusal.UnknownUse, Place(9));
            Assert.AreEqual(HitRefusal.UnknownUse, Place(Use(100, ItemKind.StrayHand)));
            int use = Use(101);

            Assert.AreEqual(HitRefusal.None, Place(use, now: 101.3));
            Assert.AreEqual(new Spot(12, 1), objects.Boxes.Of(Anna).Cell);
            Assert.AreEqual(HitRefusal.UnknownUse, Place(use, 14, now: 101.4));
        }

        [Test]
        public void TooFarOrNoPlaceAndItStaysWhereItWas()
        {
            Placed();
            int use = Use(101);

            Assert.AreEqual(HitRefusal.TooFar, Place(use, 17, now: 101.3), "More than 4, and a little for a late picture.");
            Assert.AreEqual(HitRefusal.TooFar, Place(use, 12, 30f, 101.3));
            world[new Spot(13, 1)] = new Block(BlockKind.Stone);
            Assert.AreEqual(HitRefusal.NothingThere, Place(use, 13, now: 101.3));
            Assert.AreEqual(new Spot(12, 1), objects.Boxes.Of(Anna).Cell);
            // Seen a little late: 5.4 away.
            Assert.AreEqual(HitRefusal.None, Place(use, 15, 10.1f, 101.3));
        }

        [Test]
        public void ATuneThatAPcBeganCountsIfTheNewsIsFresh()
        {
            Assert.AreEqual(HitRefusal.NothingThere, Start(100, 100));
            Placed();

            Assert.AreEqual(HitRefusal.TooLate, Start(101, 102.01));
            Assert.IsNull(objects.Boxes.Of(Anna).TuneFrom);
            Assert.AreEqual(HitRefusal.None, Start(101, 101.99));
            Assert.AreEqual(101, objects.Boxes.Of(Anna).TuneFrom);
        }

        [Test]
        public void OnlyFromNearTheLid()
        {
            Placed();

            Assert.AreEqual(HitRefusal.TooFar, Start(101, 101, 15.5f), "Its near side is 2.1 from the lid.");
            Assert.AreEqual(HitRefusal.None, Start(101, 101, 15.3f));
        }

        [Test]
        public void NotWhileItSulksAndNotFromTheFuture()
        {
            Placed();
            Assert.AreEqual(HitRefusal.None, Start(101, 101));
            Assert.IsTrue(objects.Boxes.Of(Anna).FiresBy(102));

            Assert.AreEqual(HitRefusal.TooOften, Start(103.9, 104.1));
            Assert.AreEqual(HitRefusal.None, Start(999, 105));
            Assert.LessOrEqual(objects.Boxes.Of(Anna).TuneFrom, 105.11);
        }

        [Test]
        public void ThereIsNoFistWithoutItsWholeTune()
        {
            // Put down at 100.3, and at once a Guest says that its tune began 0.9 ago.
            Placed();
            Assert.AreEqual(HitRefusal.NothingThere, Start(99.4, 100.3));
            Assert.IsFalse(objects.Boxes.Of(Anna).FiresBy(100.3));

            Assert.AreEqual(HitRefusal.None, Start(100.3, 100.3));
            Assert.IsFalse(objects.Boxes.Of(Anna).FiresBy(101.19));
            Assert.IsTrue(objects.Boxes.Of(Anna).FiresBy(101.2));
        }

        [Test]
        public void LateNewsOfATuneDoesNotFollowAMovedBox()
        {
            Placed();
            Assert.AreEqual(HitRefusal.None, Place(Use(101), 13, now: 101.3));

            Assert.AreEqual(HitRefusal.NothingThere, Start(101.2, 101.4));
            Assert.IsNull(objects.Boxes.Of(Anna).TuneFrom);
        }

        [Test]
        public void NeitherPuttingItAwayNorLeavingEndsTheSulk()
        {
            Placed();
            Assert.AreEqual(HitRefusal.None, Start(101, 101));
            Assert.IsTrue(objects.Boxes.Of(Anna).FiresBy(101.9));

            bag.Put(1, default);
            host.CheckBox(Anna, bag);
            bag.Put(1, new Stack(ItemKind.GrumpyBox, 1));
            Assert.AreEqual(HitRefusal.None, Place(Use(102), now: 102.3));
            Assert.AreEqual(HitRefusal.TooOften, Start(102.4, 102.4));

            // Gone and back: the uses are counted from the start again, the sulk is not.
            host.Forget(Anna);
            uses = 0;
            Assert.AreEqual(HitRefusal.None, Place(Use(102.5), now: 102.8));
            Assert.AreEqual(HitRefusal.TooOften, Start(103.9, 103.9));
            Assert.AreEqual(HitRefusal.None, Start(104, 104));
        }

        [Test]
        public void TheFistDoes38AndAQuarterMoreOnAnOpenTargetAndGivesNoLight()
        {
            HitAnswer fist = host.BoxHit(Dummy, 100);
            Assert.AreEqual((HitRefusal.None, 38, 0), (fist.Refusal, fist.Damage, fist.Light));

            host.Doors.TryOpen(Dummy, false, 100);
            Assert.AreEqual(48, host.BoxHit(Dummy, 101).Damage);
        }

        [Test]
        public void ItComesBackWhenItIsNoLongerCarriedAndWhenTheyLeave()
        {
            Placed();
            Assert.IsFalse(host.CheckBox(Anna, bag));
            Assert.IsNotNull(objects.Boxes.Of(Anna));

            bag.Put(1, default);
            Assert.IsTrue(host.CheckBox(Anna, bag));
            Assert.IsNull(objects.Boxes.Of(Anna));
            Assert.IsFalse(host.CheckBox(Ben, bag));

            bag.Put(1, new Stack(ItemKind.GrumpyBox, 1));
            Assert.AreEqual(HitRefusal.None, Place(Use(105), now: 105.3));
            host.Forget(Anna);
            Assert.IsNull(objects.Boxes.Of(Anna));
        }

        [Test]
        public void WithoutAWorldWithObjectsTheHostKeepsItsOwnList()
        {
            var alone = new WeaponHost();
            Assert.IsTrue(alone.Boxes.Stand(world, Anna, new Spot(12, 1), null, 100));
        }
    }
}
