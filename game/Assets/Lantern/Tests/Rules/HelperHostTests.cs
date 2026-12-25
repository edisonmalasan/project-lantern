using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What the Host answers about the Helpers that walk.</summary>
    public sealed class HelperHostTests
    {
        private const int Anna = 1, Ben = 2, Dummy = 7;

        private World world;
        private WorldObjects objects;
        private WeaponHost host;
        private Bag bag, friends;
        private int uses, friendsUses;

        [SetUp]
        public void OnFlatGround()
        {
            world = new World(60, 20);
            for (int x = 0; x < 60; x++)
                world[new Spot(x, 0)] = new Block(BlockKind.Stone);
            objects = new WorldObjects(world);
            host = new WeaponHost(objects.Lamps, objects.Boxes);
            bag = new Bag();
            bag.Put(1, new Stack(ItemKind.WalkingKettle, 1));
            bag.Put(2, new Stack(ItemKind.GrumpyBox, 1));
            bag.Put(3, new Stack(ItemKind.StrayHand, 1));
            friends = new Bag();
            friends.Put(1, new Stack(ItemKind.StrayHand, 1));
            friends.Put(2, new Stack(ItemKind.Springbow, 1));
            friends.Put(3, new Stack(ItemKind.LowNote, 1));
            friends.Put(4, new Stack(ItemKind.NineSkips, 1));
            uses = friendsUses = 0;
        }

        private static Body Seen(float x = 10.5f) => new Body(x, 1.4f, 0.8f, 0.8f);

        private int Use(double now, ItemKind weapon = ItemKind.WalkingKettle, float x = 10.5f)
        {
            Assert.AreEqual(HitRefusal.None, host.Use(
                new Blow(Anna, ++uses, weapon, weapon, x, 1.4f, 1, 0, now), bag, Seen(x), now, out _));
            return uses;
        }

        // Ben swings, shoots or sounds from here to the right.
        private int Friends(double now, ItemKind weapon = ItemKind.StrayHand, float x = 8.5f, int strength = 1)
        {
            Assert.AreEqual(HitRefusal.None, host.Use(
                new Blow(Ben, ++friendsUses, weapon, weapon, x, 1.4f, 1, 0, now, strength), friends, Seen(x), now, out _));
            return friendsUses;
        }

        private Helper Kettle => host.Helpers.Of(Anna);

        // Called and standing behind Anna, at 9.5; then it boils on a Mob there, and whistles from the time returned.
        private double Whistling()
        {
            Use(100);
            var mobs = new[] { (Dummy, Seen(8.4f)) };
            double now = 100;
            while (Kettle.Mood != HelperMood.Whistles)
            {
                now += 0.02;
                Kettle.Step(world, new HelperOwner(Seen(), false), mobs, now, 0.02);
                Assert.Less(now, 110);
            }
            return now;
        }

        private void Out()
        {
            Use(100);
            Kettle.Step(world, new HelperOwner(Seen(), false), new (int, Body)[0], 100.02, 0.02);
        }

        [Test]
        public void TheFirstSwingWithTheKettleBringsItAndTheBoxGoesBack()
        {
            Assert.AreEqual(HitRefusal.None, host.PlaceBox(Anna, Use(100, ItemKind.GrumpyBox), world, new Spot(12, 1), objects, Seen(), 100.3));
            Assert.IsNull(Kettle);

            Use(101);

            Assert.AreSame(HelperKind.WalkingKettle, Kettle.Kind);
            Assert.IsNull(objects.Boxes.Of(Anna), "One helper key.");
            Helper first = Kettle;
            Use(102);
            Assert.AreSame(first, Kettle);
            Use(103, ItemKind.StrayHand);
            Assert.AreSame(first, Kettle, "It stays when you hold something else.");
        }

        // Ben throws a Big Spark from where he stands.
        private int Throws(double now, ItemKind weapon)
        {
            friends.Put(5, new Stack(weapon, 1));
            Assert.AreEqual(HitRefusal.None, host.Use(
                new Blow(Ben, ++friendsUses, weapon, weapon, 8.5f, 1.4f, 1, 0, now, isBig: true), friends, Seen(8.5f), now, out _, 3));
            return friendsUses;
        }

        [Test]
        public void ABigFlameKicksItAlsoAfterItHitSomebody()
        {
            double now = Whistling();
            int use = Throws(now, ItemKind.PocketCandle);
            Assert.AreEqual(HitRefusal.None, host.Hit(Ben, use, Dummy, Seen(9f), now + 0.1).Refusal);
            Assert.AreEqual(HitRefusal.None, host.Kick(Ben, use, Anna, world, now + 0.1));
            Assert.AreEqual(HitRefusal.None, host.Hit(Ben, use, Dummy + 1, Seen(9f), now + 0.1).Refusal, "and flies on");
        }

        [Test]
        public void AnyOfTheFourLinesOfABigNoteKicksIt()
        {
            double now = Whistling();
            friends.Put(5, new Stack(ItemKind.LowNote, 1));
            // He stands to its right and strikes to the right: the line to the left reaches it.
            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(Ben, ++friendsUses, ItemKind.LowNote, ItemKind.LowNote, 14f, 1.4f, 1, 0, now, isBig: true),
                friends, Seen(14f), now, out _, 3));
            Assert.AreEqual(HitRefusal.None, host.Kick(Ben, friendsUses, Anna, world, now + 0.1));
        }

        [Test]
        public void MothsThatSeekATargetNeitherKickNorBat()
        {
            double now = Whistling();
            int use = Throws(now, ItemKind.PorchLight);
            Assert.AreEqual(HitRefusal.TooFar, host.Kick(Ben, use, Anna, world, now + 0.1));
            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(Ben, ++friendsUses, ItemKind.NineSkips, ItemKind.NineSkips, 8.5f, 1.4f, 1, 0, now + 0.1),
                friends, Seen(8.5f), now + 0.1, out _));
            Assert.AreEqual(HitRefusal.UnknownUse, host.Bat(Ben, use, Ben, friendsUses, 0, 8.7f, 1.4f, 1, 0, false, now + 0.15, 0, world, now + 0.15, out _));
        }

        [Test]
        public void PuttingTheBoxDownSendsTheKettleBack()
        {
            Out();
            int use = Use(101, ItemKind.GrumpyBox);
            Assert.IsNotNull(Kettle, "A swing of the box's baton alone does not.");

            Assert.AreEqual(HitRefusal.None, host.PlaceBox(Anna, use, world, new Spot(12, 1), objects, Seen(), 101.3));

            Assert.IsNull(Kettle);
        }

        [Test]
        public void ARefusedSwingCallsNothing()
        {
            bag.Put(1, default);
            Assert.AreEqual(HitRefusal.NotCarried, host.Use(
                new Blow(Anna, ++uses, ItemKind.WalkingKettle, ItemKind.WalkingKettle, 10.5f, 1.4f, 1, 0, 100), bag, Seen(), 100, out _));

            Assert.IsNull(Kettle);
        }

        [Test]
        public void AnotherThingsSwingCallsNothing()
        {
            bag.Put(4, new Stack(new Thing(ItemKind.StrayHand, 0, Tuning.None, 0, ItemKind.WalkingKettle), 1));

            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(Anna, ++uses, ItemKind.StrayHand, ItemKind.WalkingKettle,
                10.5f, 1.4f, 1, 0, 100), bag, Seen(), 100, out _));

            Assert.IsNull(Kettle, "It is not in their hand.");
        }

        [Test]
        public void TheBatonHitsFor7AndMarksTheMob()
        {
            Out();
            int use = Use(101);

            HitAnswer hit = host.Hit(Anna, use, Dummy, Seen(11.8f), 101.1);
            Assert.AreEqual((HitRefusal.None, 7, 1), (hit.Refusal, hit.Damage, hit.Light));

            // The marked Mob is further than it would look by itself.
            var mobs = new[] { (Dummy, Seen(22.5f)) };
            Kettle.Step(world, new HelperOwner(Seen(), false), mobs, 101.2, 0.1);
            Assert.Greater(Kettle.X, 9.6f);
        }

        [Test]
        public void AnyFlockBatonMarksForItAndNoOtherWeapon()
        {
            Out();
            int use = Use(101, ItemKind.StrayHand);
            Assert.AreEqual(HitRefusal.None, host.Hit(Anna, use, Dummy, Seen(11.8f), 101.1).Refusal);

            Kettle.Step(world, new HelperOwner(Seen(), false), new[] { (Dummy, Seen(22.5f)) }, 101.2, 0.1);
            Assert.AreEqual(9.5f, Kettle.X, 0.01f);

            // The newest wish: it ends an order too.
            Assert.AreEqual(HitRefusal.None, host.Order(Anna, Use(101.5), world, new Spot(5, 1), Seen(), 101.8));
            int box = Use(102, ItemKind.GrumpyBox);
            Assert.AreEqual(HitRefusal.None, host.Hit(Anna, box, Dummy, Seen(11.8f), 102.1).Refusal);
            Kettle.Step(world, new HelperOwner(Seen(), false), new[] { (Dummy, Seen(22.5f)) }, 102.2, 0.1);

            Assert.Greater(Kettle.X, 9.6f);
        }

        [Test]
        public void TheHeldBatonSendsItOnceWithin10InClearView()
        {
            Out();
            Assert.AreEqual(HitRefusal.UnknownUse, host.Order(Anna, 9, world, new Spot(15, 1), Seen(), 100.3));
            Assert.AreEqual(HitRefusal.UnknownUse, host.Order(Anna, Use(101, ItemKind.StrayHand), world, new Spot(15, 1), Seen(), 101.3));
            Assert.AreEqual(HitRefusal.UnknownUse, host.Order(Anna, Use(102, ItemKind.GrumpyBox), world, new Spot(15, 1), Seen(), 102.3));
            int use = Use(103);

            Assert.AreEqual(HitRefusal.TooFar, host.Order(Anna, use, world, new Spot(23, 1), Seen(), 103.3), "10, and a little for a late picture.");
            world[new Spot(13, 1)] = new Block(BlockKind.Stone);
            Assert.AreEqual(HitRefusal.NothingThere, host.Order(Anna, use, world, new Spot(15, 1), Seen(), 103.3));
            world[new Spot(13, 1)] = default;
            Assert.AreEqual(HitRefusal.None, host.Order(Anna, use, world, new Spot(21, 1), Seen(), 103.3));
            Assert.AreEqual(HitRefusal.UnknownUse, host.Order(Anna, use, world, new Spot(15, 1), Seen(), 103.4));

            Kettle.Step(world, new HelperOwner(Seen(), false), new (int, Body)[0], 103.5, 0.1);
            Assert.AreEqual(10.5f, Kettle.X, 0.01f);
        }

        [Test]
        public void YourOwnSwingKicksItWhereYouAim()
        {
            double now = Whistling();
            Assert.AreEqual(HitRefusal.None, host.Kick(Anna, Use(now), Anna, world, now + 0.05));

            Assert.AreEqual(HelperMood.Flies, Kettle.Mood);
            Kettle.Step(world, new HelperOwner(Seen(), false), new (int, Body)[0], now + 0.1, 0.05);
            Assert.AreEqual(10.4f, Kettle.X, 0.01f);
        }

        [Test]
        public void AFriendKicksItAndTheFirstKickCounts()
        {
            double now = Whistling();
            int first = Friends(now), second = Friends(now + 0.4);

            Assert.AreEqual(HitRefusal.None, host.Kick(Ben, first, Anna, world, now + 0.05));
            Assert.AreEqual(HitRefusal.TooLate, host.Kick(Ben, second, Anna, world, now + 0.45));
        }

        [Test]
        public void OnlyWhileItWhistlesAndOnlyWhatCanReachIt()
        {
            Assert.AreEqual(HitRefusal.UnknownUse, host.Kick(Ben, 1, Anna, world, 100));
            Out();
            Assert.AreEqual(HitRefusal.NothingThere, host.Kick(Ben, Friends(100.5), Anna, world, 100.55), "It does not whistle.");
            Assert.AreEqual(HitRefusal.NothingThere, host.Kick(Ben, friendsUses, Ben, world, 100.55), "He has none.");

            host.Helpers.Clear();
            uses = 0;
            host.Forget(Anna);
            double now = Whistling();
            Assert.AreEqual(HitRefusal.TooFar, host.Kick(Ben, Friends(now, x: 3f), Anna, world, now + 0.05));
            Assert.AreEqual(HitRefusal.None, host.Kick(Ben, Friends(now + 0.4, x: 5.5f), Anna, world, now + 0.45));
        }

        [Test]
        public void AnArrowKicksItAndIsSpent()
        {
            double now = Whistling();
            // Shot from beyond it and on, away from it.
            Assert.AreEqual(HitRefusal.TooFar, host.Kick(Ben, Friends(now, ItemKind.Springbow, x: 30f), Anna, world, now + 0.6));
            int arrow = Friends(now + 2, ItemKind.Springbow, x: 3f);

            Assert.AreEqual(HitRefusal.None, host.Kick(Ben, arrow, Anna, world, now + 2.6));

            Assert.AreEqual(HitRefusal.AlreadyHit, host.Hit(Ben, arrow, Dummy, Seen(8f), now + 2.6).Refusal);
            Assert.AreEqual(HitRefusal.AlreadyHit, host.Kick(Ben, arrow, Anna, world, now + 2.65));
        }

        [Test]
        public void ANoteKicksItAlongItsLine()
        {
            double now = Whistling();
            Assert.AreEqual(HitRefusal.TooFar, host.Kick(Ben, Friends(now, ItemKind.LowNote, x: 30f), Anna, world, now + 0.2));
            Assert.AreEqual(HitRefusal.None, host.Kick(Ben, Friends(now + 2, ItemKind.LowNote, x: 6.5f), Anna, world, now + 2.2));
        }

        [Test]
        public void ASkippedStoneKicksItOnlyIfItPassesNearIt()
        {
            double now = Whistling();
            // Thrown from beyond it and on, away from it.
            Assert.AreEqual(HitRefusal.TooFar, host.Kick(Ben, Friends(now, ItemKind.NineSkips, x: 30f), Anna, world, now + 0.3));

            int stone = Friends(now + 1, ItemKind.NineSkips, x: 5.5f);
            Assert.AreEqual(HitRefusal.None, host.Kick(Ben, stone, Anna, world, now + 1.3));
        }

        // Her swing with the Street Lamp has left it standing in column 12.
        private void Planted()
        {
            bag.Put(4, new Stack(ItemKind.StreetLamp, 1));
            Assert.AreEqual(HitRefusal.None, host.Plant(Anna, Use(90, ItemKind.StreetLamp), world, new Spot(12, 1), null, Seen(), 90.2));
        }

        private int PullOut(double now)
        {
            Assert.AreEqual(HitRefusal.None, host.Use(
                new Blow(Anna, ++uses, ItemKind.StreetLamp, ItemKind.StreetLamp, 10.5f, 1.4f, 1, 0, now, 2), bag, Seen(), now, out _));
            return uses;
        }

        [Test]
        public void APullOutThatKicksItTakesTheLampUp()
        {
            Planted();
            double now = Whistling();

            Assert.AreEqual(HitRefusal.None, host.Kick(Anna, PullOut(now), Anna, world, now + 0.05));

            Assert.AreEqual(HelperMood.Flies, Kettle.Mood);
            Assert.IsNull(host.Lamps.Of(Anna));
            Assert.AreEqual(HitRefusal.None, host.Pull(Anna, uses, now + 0.1), "It is up already: the same blow.");
        }

        [Test]
        public void APullOutWithoutItsLampKicksNothing()
        {
            Planted();
            double now = Whistling();
            int use = PullOut(now);
            Assert.AreEqual(HitRefusal.None, host.Recall(Anna, bag));

            Assert.AreEqual(HitRefusal.NothingThere, host.Kick(Anna, use, Anna, world, now + 0.05));

            Assert.AreEqual(HelperMood.Whistles, Kettle.Mood);
        }

        [Test]
        public void AKickThatIsRefusedLeavesTheLampStanding()
        {
            Planted();
            Out();

            Assert.AreEqual(HitRefusal.NothingThere, host.Kick(Anna, PullOut(101), Anna, world, 101.05), "It does not whistle.");

            Assert.IsNotNull(host.Lamps.Of(Anna));
        }

        [Test]
        public void AStoneThatIsGoneKicksNothing()
        {
            double now = Whistling();
            // Between two walls it has broken within a second, right by the Kettle.
            for (int y = 1; y <= 3; y++)
                world[new Spot(7, y)] = world[new Spot(11, y)] = new Block(BlockKind.Stone);
            int stone = Friends(now, ItemKind.NineSkips);

            Assert.AreEqual(HitRefusal.TooFar, host.Kick(Ben, stone, Anna, world, now + 4));
        }

        [Test]
        public void AStoneThatAnotherHasBattedKicksNothingForItsThrower()
        {
            double now = Whistling();
            // Thrown from beyond it and on, away from it; then she bats it back past it.
            int stone = Friends(now, ItemKind.NineSkips, x: 14.5f);
            int bat = Use(now + 0.1, ItemKind.StrayHand, x: 17f);
            Assert.AreEqual(HitRefusal.None, host.Bat(Anna, bat, Ben, stone, 0, 17f, 1.6f, -1f, 0f, true, now + 0.2, 0,
                world, now + 0.2, out _));

            Assert.AreEqual(HitRefusal.TooFar, host.Kick(Ben, stone, Anna, world, now + 0.7));
        }

        [Test]
        public void OnlyTheBatonInYourHandSendsIt()
        {
            bag.Put(4, new Stack(new Thing(ItemKind.StrayHand, 0, Tuning.None, 0, ItemKind.WalkingKettle), 1));
            Out();
            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(Anna, ++uses, ItemKind.StrayHand, ItemKind.WalkingKettle,
                10.5f, 1.4f, 1, 0, 101), bag, Seen(), 101, out _));

            Assert.AreEqual(HitRefusal.UnknownUse, host.Order(Anna, uses, world, new Spot(15, 1), Seen(), 101.3));
        }

        [Test]
        public void ABlowOfAPartOfTheBatonDoesNotSendIt()
        {
            // The Kettle's baton with a Stray Hand joined to it, in your hand: the Stray Hand's blow is no order.
            bag.Put(4, new Stack(new Thing(ItemKind.WalkingKettle, 0, Tuning.None, 0, ItemKind.StrayHand), 1));
            Out();
            Assert.AreEqual(HitRefusal.None, host.Use(new Blow(Anna, ++uses, ItemKind.WalkingKettle, ItemKind.StrayHand,
                10.5f, 1.4f, 1, 0, 101), bag, Seen(), 101, out _));
            Assert.AreEqual(HitRefusal.UnknownUse, host.Order(Anna, uses, world, new Spot(15, 1), Seen(), 101.3));

            // The baton's own swing at the same place does send it.
            Assert.AreEqual(HitRefusal.None, host.Order(Anna, Use(102), world, new Spot(15, 1), Seen(), 102.3));
        }

        [Test]
        public void ItsHitsGiveNoLightAndTakeMoreOfAnOpenTarget()
        {
            HitAnswer hit = host.HelperHit(Dummy, 9, 100);
            Assert.AreEqual((HitRefusal.None, 9, 0), (hit.Refusal, hit.Damage, hit.Light));

            host.Doors.TryOpen(Dummy, false, 100);
            Assert.AreEqual(34, host.HelperHit(Dummy, 27, 101).Damage);
        }

        [Test]
        public void ItGoesWhenItIsNoLongerCarriedAndWhenTheyLeave()
        {
            Out();
            Assert.IsFalse(host.CheckHelper(Anna, bag));
            Assert.IsNotNull(Kettle);

            bag.Put(1, default);
            Assert.IsTrue(host.CheckHelper(Anna, bag));
            Assert.IsNull(Kettle);
            Assert.IsFalse(host.CheckHelper(Ben, friends));

            bag.Put(1, new Stack(ItemKind.WalkingKettle, 1));
            Use(105);
            host.Forget(Anna);
            Assert.IsNull(Kettle);
        }
    }
}
