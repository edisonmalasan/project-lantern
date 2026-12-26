using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Nobody Home's Gust (#93): docs/sandbox/ticket-nobody-home.md, section 3. Columns are those of the house.
    public class NobodyGustTests
    {
        private const int Floor = 12;
        private const float Step = 0.02f;

        private static readonly NobodyHouse House = new NobodyHouse(new Area(40, Floor - 2, 20, 12));

        private static NobodyGust Gust(bool toTheRight) => (NobodyGust)NobodyOrders.Strike(
            new BossAttack(1, (int)NobodyMove.Gust, 1, 0, 45.5f, NobodyOrders.Gust(toTheRight ? 0 : 16, toTheRight)), House);

        private static Body At(float column, float up = 0) => new Body(40 + column, Floor + up + 0.4f, 0.8f, 0.8f);

        private static float Column(Body body) => (float)System.Math.Round(body.X - 40, 2);

        // One PC's own player through a whole Gust. What it does in a step is done to the body before the set moves them.
        private static (Body End, int Hits, List<Body> Way) Stands(NobodyGust gust, Body own, System.Func<float, Body, (Body, bool)> does = null,
            bool stands = true, World world = null, System.Func<Spot, bool> isUnknown = null,
            WorldObjects objects = null)
        {
            world ??= new World(100, 40);
            var ride = new GustRide(House, gust, world, objects ?? new WorldObjects(world), isUnknown);
            var way = new List<Body>();
            int hits = 0;
            for (float since = 0, time = Step; since < gust.Length + 0.2f; since = time, time += Step)
            {
                bool jumps = false;
                if (does != null)
                    (own, jumps) = does(time, own);
                bool isHit;
                (own, isHit) = ride.Step(own, since, time, jumps, stands);
                hits += isHit ? 1 : 0;
                way.Add(own);
            }
            return (own, hits, way);
        }

        [Test]
        public void TheLeftEdgeIsAt0And8And16After0And08And16SecondsBothWays([Values] bool toTheRight)
        {
            NobodyGust gust = Gust(toTheRight);
            var edges = new[] { 0f, 0.5f, 0.8f, 1.6f, 2.4f, 3f }.Select(time => (float)System.Math.Round(gust.LeftAt(time) - 40, 3));
            CollectionAssert.AreEqual(toTheRight ? new[] { 0f, 0, 0, 8, 16, 16 } : new[] { 16f, 16, 16, 8, 0, 0 }, edges);
            Assert.AreEqual((0.8f, 2.4f), (gust.Warning, gust.Length));
        }

        [Test]
        public void ATripFromHalfWayIsShorter()
        {
            var gust = (NobodyGust)NobodyOrders.Strike(
                new BossAttack(1, (int)NobodyMove.Gust, 1, 0, 45.5f, NobodyOrders.Gust(10, false)), House);
            Assert.AreEqual(1.8f, gust.Length, 0.001f);
            Assert.AreEqual(40, gust.LeftAt(2), 0.001f);
        }

        [Test]
        public void WhatTheGustHurtsWasWarnedAndWhatItWarnsHurts([Values] bool toTheRight)
        {
            Strikes.WhatHurtsWasWarnedAndWhatIsWarnedHurts(Gust(toTheRight));
        }

        [Test]
        public void ItWarnsItsWholeWayInsideTheRoomAndHurtsNobodyOnTop()
        {
            (float left, float right) = Strikes.Ends(Gust(true).Warned);
            Assert.AreEqual((42f, 58f), (left, right), "columns 2 to 17");
            Assert.IsTrue(Gust(true).Warned.All(strip => strip.TopLeft <= Floor + 2 - Boss.Margin + 0.001f));
        }

        [Test]
        public void ItHurtsNobodyInItsWarningNorAtRest()
        {
            Assert.IsEmpty(Gust(true).Hurting(0.79f));
            Assert.IsNotEmpty(Gust(true).Hurting(2.39f));
            Assert.IsEmpty(Gust(true).Hurting(2.41f));
        }

        [Test]
        public void ItBreaksNothing()
        {
            var world = new World(100, 40);
            world[new Spot(50, Floor)] = new Block(BlockKind.None).Placed(BlockKind.Timber);
            Assert.IsEmpty(Gust(true).Shattered(world, 0, 3));
        }

        [Test]
        public void AnOrderThatIsNoneOfHisMakesNoGust()
        {
            Assert.IsNull(NobodyOrders.Strike(new BossAttack(1, (int)NobodyMove.Gust, 1, 0, 0, new float[1]), House));
        }

        [Test]
        public void WhoStandsInTheWayIsHitOnceAndCarriedToTheWall([Values] bool toTheRight)
        {
            var (end, hits, way) = Stands(Gust(toTheRight), At(9));
            Assert.AreEqual((1, toTheRight ? 17.6f : 2.4f), (hits, Column(end)));
            Assert.IsTrue(way.All(body => body.X - 0.4f >= 42 - 0.001f && body.X + 0.4f <= 58 + 0.001f), "wholly inside the room");
            // They go with the front: just ahead of it while it moves.
            NobodyGust gust = Gust(toTheRight);
            int step = (int)(1.6f / Step) - 1;
            float front = gust.LeftAt((step + 1) * Step) + (toTheRight ? 4 : 0);
            Assert.AreEqual(front + (toTheRight ? 0.4f : -0.4f), way[step].X, 0.21f);
        }

        [Test]
        public void WhoStandsUnderTheSetWhenItStartsIsHitAndCarriedToo()
        {
            var (end, hits, _) = Stands(Gust(true), At(2.4f));
            Assert.AreEqual((1, 17.6f), (hits, Column(end)));
        }

        [Test]
        public void AJumpEndsTheRideAndNothingHitsTwice()
        {
            // Carried from column 9, they jump at 1.5 s, fall back to the floor at once and stay.
            var (end, hits, _) = Stands(Gust(true), At(9), (time, own) => (own, time >= 1.5f && time < 1.5f + Step));
            Assert.AreEqual(1, hits);
            Assert.That(Column(end), Is.LessThan(13));
            Assert.That(Column(end), Is.GreaterThan(11));
        }

        [Test]
        public void WhoIsInTheAirAboveItIsNotTouched()
        {
            var (end, hits, _) = Stands(Gust(true), At(9, 2));
            Assert.AreEqual(0, hits);
            (end, hits, _) = Stands(Gust(true), At(9, 1.8f));
            Assert.AreEqual(1, hits, "not high enough");
        }

        [Test]
        public void TheSetCarriesARiderUnharmed([Values] bool toTheRight)
        {
            // On the set where it shows: its left half lies under a shutter at either end.
            float on = toTheRight ? 3 : 17;
            var (end, hits, _) = Stands(Gust(toTheRight), At(on, 2));
            Assert.AreEqual((0, toTheRight ? 17.6f : 2.4f), (hits, Column(end)), "as far as the set, but inside the room");
            (end, hits, _) = Stands(Gust(toTheRight), At(toTheRight ? 3.4f : 16.6f, 2), (time, own) => (own, false));
            Assert.AreEqual(0, hits);
        }

        [Test]
        public void ARiderGoesAsFarAsTheSet()
        {
            var (end, _, _) = Stands(Gust(true), At(2.4f, 2));
            Assert.AreEqual(17.6f, Column(end), 0.01f);
            (end, _, _) = Stands(Gust(true), At(9, 2.5f));
            Assert.AreEqual(9f, Column(end), "who is above the top is no rider");
        }

        [Test]
        public void ARiderWhoJumpsOffStaysWhereTheyAre()
        {
            var (end, hits, _) = Stands(Gust(true), At(3, 2), (time, own) =>
                time >= 1.4f && time < 1.4f + Step ? (new Body(own.X, Floor + 3.4f, 0.8f, 0.8f), true) : (own, false));
            Assert.AreEqual(0, hits);
            Assert.That(Column(end), Is.LessThan(10));
        }

        [Test]
        public void AGhostIsNeitherHitNorCarried()
        {
            var (end, hits, _) = Stands(Gust(true), At(9), stands: false);
            Assert.AreEqual((0, 9f), (hits, Column(end)));
        }

        private static World With(int column, int row, BlockShape shape = BlockShape.Full)
        {
            var world = new World(100, 40);
            world[Cell(column, row)] = new Block(BlockKind.None).Placed(BlockKind.Timber, shape);
            return world;
        }

        private static Spot Cell(int column, int row) => new Spot(40 + column, Floor + row);

        [Test]
        public void ACarriedPlayerStopsBeforeABlockAndIsHitOnce([Values] bool toTheRight, [Values(0, 1)] int row)
        {
            World world = With(toTheRight ? 12 : 5, row);
            var (end, hits, _) = Stands(Gust(toTheRight), At(9, row), world: world);
            Assert.AreEqual((1, toTheRight ? 11.6f : 6.4f), (hits, Column(end)));
        }

        [Test]
        public void WhoABlockStopsIsLetGo()
        {
            // It goes while the set is still on its way.
            World world = With(12, 0);
            var (end, _, _) = Stands(Gust(true), At(9), (time, own) =>
            {
                if (time > 1.9f)
                    world[Cell(12, 0)] = default;
                return (own, false);
            }, world: world);
            Assert.AreEqual(11.6f, Column(end));
        }

        [Test]
        public void ARiderStopsBeforeABlock([Values] bool toTheRight, [Values(2, 3)] int row)
        {
            // Tall enough to reach into row 3.
            var rider = new Body(40 + (toTheRight ? 3 : 17), Floor + 2.7f, 0.8f, 1.4f);
            var (end, hits, _) = Stands(Gust(toTheRight), rider, world: With(toTheRight ? 10 : 9, row));
            Assert.AreEqual((0, toTheRight ? 9.6f : 10.4f), (hits, Column(end)));
        }

        [Test]
        public void ABlockThatTouchesTheWallStopsThemThere([Values] bool toTheRight)
        {
            var (end, hits, _) = Stands(Gust(toTheRight), At(9), world: With(toTheRight ? 17 : 2, 0));
            Assert.AreEqual((1, toTheRight ? 16.6f : 3.4f), (hits, Column(end)));
        }

        [Test]
        public void APlatformStopsNobody()
        {
            var (end, _, _) = Stands(Gust(true), At(9), world: With(12, 0, BlockShape.Platform));
            Assert.AreEqual(17.6f, Column(end));
        }

        [Test]
        public void GroundThatAGuestDoesNotKnowYetCountsAsSolid()
        {
            var (end, _, _) = Stands(Gust(true), At(9), isUnknown: spot => spot.Equals(Cell(12, 0)));
            Assert.AreEqual(11.6f, Column(end));
        }

        private static (World, WorldObjects) WithADoor(int column, int row)
        {
            var world = new World(100, 40);
            var objects = new WorldObjects(world);
            objects.Put(new WorldObject(ObjectKind.Door, Cell(column, row)));
            return (world, objects);
        }

        [Test]
        public void AShutDoorStopsACarriedPlayer([Values] bool toTheRight)
        {
            var (world, objects) = WithADoor(toTheRight ? 12 : 5, 0);
            var (end, hits, _) = Stands(Gust(toTheRight), At(9), world: world, objects: objects);
            Assert.AreEqual((1, toTheRight ? 11.6f : 6.4f), (hits, Column(end)));
        }

        [Test]
        public void AShutDoorStopsARider()
        {
            var (world, objects) = WithADoor(10, 1);
            var (end, hits, _) = Stands(Gust(true), At(3, 2), world: world, objects: objects);
            Assert.AreEqual((0, 9.6f), (hits, Column(end)));
        }

        [Test]
        public void AnOpenDoorStopsNobody()
        {
            var (world, objects) = WithADoor(12, 0);
            Body beside = At(11);
            new ObjectHost(objects, new LooseItems()).Decide(1, ObjectRequest.UseDoor(1, Cell(12, 0), beside.X, beside.Y, true), beside,
                new Body[0], Bag.ToStartWith(), System.Guid.Empty);
            Assert.IsFalse(objects.IsShutDoor(Cell(12, 0)), "it is open");
            var (end, _, _) = Stands(Gust(true), At(9), world: world, objects: objects);
            Assert.AreEqual(17.6f, Column(end));
        }

        [Test]
        public void TheStoveNeverTakesTheSetsNumberNorNone()
        {
            Assert.AreEqual(255, NobodyHouse.NextPart(254, 3));
            Assert.AreEqual(1, NobodyHouse.NextPart(254, 255));
            Assert.AreEqual(1, NobodyHouse.NextPart(255, 3));
            Assert.AreEqual(2, NobodyHouse.NextPart(255, 1));
        }

        [Test]
        public void TheSetIsFourWideAndTwoHighAndCarriesWhoStandsOnIt()
        {
            Body set = House.Set(7);
            Assert.AreEqual((49f, Floor + 1f, 4f, 2f), (set.X, set.Y, set.Width, set.Height));
            Assert.IsTrue(House.SetCarries(7, At(7.2f, 2)));
            Assert.IsTrue(House.SetCarries(7, At(11.3f, 2)));
            Assert.IsFalse(House.SetCarries(7, At(11.5f, 2)), "beside it");
            Assert.IsFalse(House.SetCarries(7, At(9)), "on the floor");
            Assert.IsFalse(House.SetCarries(0, At(1, 2)), "where the shutter is");
        }
    }
}
