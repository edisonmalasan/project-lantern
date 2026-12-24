using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>A ping, on the Host's side and where one aims: modes-and-together.md, section 3.</summary>
    public sealed class PingTests
    {
        private sealed class Sights : IPingSights
        {
            public readonly Dictionary<int, Body> MobsThere = new Dictionary<int, Body>();
            public readonly Dictionary<int, Body> ThingsThere = new Dictionary<int, Body>();
            public readonly HashSet<Spot> Dark = new HashSet<Spot>();

            public IEnumerable<int> Mobs => MobsThere.Keys;
            public IEnumerable<int> Things => ThingsThere.Keys;
            public Body? Mob(int id) => MobsThere.TryGetValue(id, out Body body) ? body : (Body?)null;
            public Body? Thing(int id) => ThingsThere.TryGetValue(id, out Body body) ? body : (Body?)null;
            public bool IsLit(Spot spot) => !Dark.Contains(spot);
        }

        private World world;
        private WorldObjects objects;
        private Sights sights;
        private Pings pings;
        private readonly Body me = new Body(20.5f, 11f, 0.6f, 1.4f);

        [SetUp]
        public void AFloorAChestAMobAndSomethingOnTheGround()
        {
            world = new World(100, 60);
            for (int x = 0; x < 100; x++)
                world[new Spot(x, 9)] = new Block(BlockKind.Stone);
            objects = new WorldObjects(world);
            objects.Put(new WorldObject(ObjectKind.Chest, new Spot(26, 10)));
            sights = new Sights();
            sights.MobsThere[7] = new Body(30.5f, 11f, 1, 1);
            sights.ThingsThere[4] = new Body(23.5f, 10.25f, 0.5f, 0.5f);
            pings = new Pings(world, objects, sights);
        }

        private static PingRequest At(float x, float y, PingOn on = PingOn.Place, int id = 0, PingWord word = PingWord.Here) =>
            new PingRequest(word, on, id, x, y);

        private PingAnswer Ask(PingRequest request, int player = 1) => pings.Ask(player, me, request);

        private Ping The(int player = 1) => pings.All.Single(ping => ping.Player == player);

        private static void IsAt(float x, float y, Ping ping)
        {
            Assert.AreEqual(x, ping.X, 0.001f);
            Assert.AreEqual(y, ping.Y, 0.001f);
        }

        [Test]
        public void APlaceKeepsItsPingForTenSecondsEvenIfTheBlockIsDug()
        {
            Assert.AreEqual(PingAnswer.Set, Ask(At(24.5f, 9.5f, word: PingWord.Look)));
            Assert.AreEqual(PingWord.Look, The().Word);
            Assert.AreEqual(PingOn.Place, The().On);
            world[new Spot(24, 9)] = default;
            Assert.IsEmpty(pings.Passes(9.9f));
            IsAt(24.5f, 9.5f, The());
            Assert.AreEqual(0.1f, The().Left, 0.001f);
            CollectionAssert.AreEqual(new[] { 1 }, pings.Passes(0.2f));
            Assert.IsEmpty(pings.All);
        }

        [Test]
        public void ANewPingReplacesTheLastOneOfThatPlayerAndNobodyElses()
        {
            Ask(At(24, 12));
            Ask(At(25, 13), player: 2);
            Ask(At(26, 14));
            Assert.AreEqual(2, pings.All.Count);
            IsAt(26, 14, The(1));
            IsAt(25, 13, The(2));
        }

        [Test]
        public void WhoLeavesTakesTheirPing()
        {
            Ask(At(24, 12));
            pings.Leave(1);
            Assert.IsEmpty(pings.All);
            Ask(At(24, 12));
            Ask(At(24, 12));
            Ask(At(24, 12));
            pings.Leave(1);
            Assert.AreEqual(PingAnswer.Set, Ask(At(24, 12)), "Their count goes with them.");
        }

        [Test]
        public void ThreeInAnyFiveSecondsAndARefusedOneDoesNotCount()
        {
            Assert.AreEqual(PingAnswer.Set, Ask(At(24, 12)));
            pings.Passes(2);
            Assert.AreEqual(PingAnswer.Set, Ask(At(24, 12, word: PingWord.Come)));
            Assert.AreEqual(PingAnswer.Set, Ask(At(24, 12)));
            Assert.AreEqual(PingAnswer.TooMany, Ask(At(30, 12)));
            IsAt(24, 12, The());
            Assert.AreEqual(PingAnswer.Set, Ask(At(30, 12), player: 2), "Each player has their own count.");
            pings.Passes(2.9f);
            Assert.AreEqual(PingAnswer.TooMany, Ask(At(24, 12)));
            pings.Passes(0.2f);
            Assert.AreEqual(PingAnswer.Set, Ask(At(24, 12)), "The first one is 5 seconds old.");
            Assert.AreEqual(PingAnswer.TooMany, Ask(At(24, 12)), "The other two are not.");
            pings.Passes(2);
            Assert.AreEqual(PingAnswer.Set, Ask(At(24, 12)));
        }

        [Test]
        public void TheHostRefusesWhatIsTooFarFromTheSender()
        {
            Assert.AreEqual(PingAnswer.Set, Ask(At(52.5f, 11)));
            Assert.AreEqual(PingAnswer.TooFar, Ask(At(52.6f, 11)));
            Assert.AreEqual(PingAnswer.Set, Ask(At(20.5f, 31)));
            Assert.AreEqual(PingAnswer.TooFar, Ask(At(20.5f, 31.1f)));
        }

        [Test]
        public void TheHostRefusesWhatIsNotThereOrOutsideTheWorld()
        {
            Assert.AreEqual(PingAnswer.NotThere, Ask(At(-0.1f, 11)));
            Assert.AreEqual(PingAnswer.NotThere, Ask(At(5, -1)));
            Assert.AreEqual(PingAnswer.NotThere, Ask(At(100.1f, 11)));
            Assert.AreEqual(PingAnswer.NotThere, Ask(At(11, 60.1f)));
            Assert.AreEqual(PingAnswer.NotThere, Ask(At(float.NaN, 11)));
            Assert.AreEqual(PingAnswer.NotThere, Ask(At(11, float.PositiveInfinity)));
            Assert.AreEqual(PingAnswer.NotThere, Ask(At(25.5f, 10.5f, PingOn.Chest)), "No chest there.");
            Assert.AreEqual(PingAnswer.NotThere, Ask(At(30, 11, PingOn.Mob, 8)));
            Assert.AreEqual(PingAnswer.NotThere, Ask(At(23, 10, PingOn.Thing, 5)));
            Assert.AreEqual(PingAnswer.NotThere, Ask(At(24, 12, (PingOn)4)));
            Assert.AreEqual(PingAnswer.NotThere, Ask(At(24, 12, word: (PingWord)5)));
            Assert.IsEmpty(pings.All);
            for (int i = 0; i < 3; i++)
                Assert.AreEqual(PingAnswer.Set, Ask(At(24, 12)), "None of those counted.");
        }

        [Test]
        public void APingFollowsItsMobUntilTheMobIsGone()
        {
            Assert.AreEqual(PingAnswer.Set, Ask(At(1, 1, PingOn.Mob, 7)));
            IsAt(30.5f, 11, The());
            Assert.AreEqual(7, The().Id);
            sights.MobsThere[7] = new Body(33, 12, 1, 1);
            Assert.IsEmpty(pings.Passes(1));
            IsAt(33, 12, The());
            sights.MobsThere.Remove(7);
            CollectionAssert.AreEqual(new[] { 1 }, pings.Passes(0.1f));
            Assert.IsEmpty(pings.All);
        }

        [Test]
        public void APingFollowsAThingOnTheGroundUntilItIsPickedUp()
        {
            Ask(At(23.5f, 10.25f, PingOn.Thing, 4));
            sights.ThingsThere[4] = new Body(22, 10.25f, 0.5f, 0.5f);
            pings.Passes(1);
            IsAt(22, 10.25f, The());
            Assert.AreEqual(PingOn.Thing, The().On);
            sights.ThingsThere.Remove(4);
            pings.Passes(0.1f);
            Assert.IsEmpty(pings.All);
        }

        [Test]
        public void APingOnAChestEndsWhenTheChestIsGone()
        {
            objects.Put(new WorldObject(ItemKind.Chest, new Spot(27, 10)));
            Assert.AreEqual(PingAnswer.Set, Ask(At(27.2f, 10.9f, PingOn.Chest)));
            IsAt(27.5f, 10.5f, The());
            pings.Passes(1);
            Assert.AreEqual(1, pings.All.Count);
            var near = new Body(24.5f, 11, 0.6f, 1.4f);
            ObjectRequest take = ObjectRequest.Take(1, new Spot(27, 10), near.X, near.Y, ObjectKind.Chest);
            Assert.AreEqual(Refusal.None, new ObjectHost(objects, new LooseItems())
                .Decide(1, take, near, new Body[0], new Bag(), System.Guid.NewGuid()).Refusal);
            pings.Passes(0.1f);
            Assert.IsEmpty(pings.All);
        }

        [Test]
        public void InTheDarkAChestAndAThingAreOnlyHere()
        {
            sights.Dark.Add(new Spot(26, 10));
            sights.Dark.Add(new Spot(23, 10));
            sights.Dark.Add(new Spot(40, 12));
            Assert.AreEqual(PingAnswer.Set, Ask(At(26.7f, 10.9f, PingOn.Chest)));
            Assert.AreEqual(PingOn.Place, The().On);
            IsAt(26.7f, 10.9f, The());
            Assert.AreEqual(PingAnswer.Set, Ask(At(40.5f, 12.5f, PingOn.Chest), 2), "Whether there is a chest or not.");
            Assert.AreEqual(PingOn.Place, The(2).On);
            Assert.AreEqual(PingAnswer.Set, Ask(At(24, 11, PingOn.Thing, 4)));
            Assert.AreEqual(PingOn.Place, The().On);
            IsAt(24, 11, The());
            Assert.AreEqual(0, The().Id);
        }

        [Test]
        public void AMobIsNamedInTheDarkToo()
        {
            sights.Dark.Add(new Spot(30, 11));
            Ask(At(1, 1, PingOn.Mob, 7));
            Assert.AreEqual(PingOn.Mob, The().On);
        }

        [Test]
        public void TheMouseTakesAMobBeforeAThingBeforeAChestBeforeTheBlock()
        {
            sights.MobsThere[7] = new Body(26.5f, 10.5f, 1, 1);
            sights.ThingsThere[4] = new Body(26.5f, 10.5f, 0.5f, 0.5f);
            Assert.AreEqual(PingOn.Mob, Point(26.5f, 10.5f).On);
            Assert.AreEqual(7, Point(26.5f, 10.5f).Id);
            sights.MobsThere.Clear();
            Assert.AreEqual(PingOn.Thing, Point(26.5f, 10.5f).On);
            Assert.AreEqual(4, Point(26.5f, 10.5f).Id);
            sights.ThingsThere.Clear();
            Assert.AreEqual(PingOn.Chest, Point(26.5f, 10.5f).On);
            Assert.AreEqual(PingOn.Place, Point(24.5f, 9.5f).On);
            Assert.AreEqual(PingOn.Place, Point(24.5f, 14f).On);
        }

        private PingRequest Point(float x, float y) => PingAim.At(objects, sights, x, y, PingWord.Wait);

        [Test]
        public void TheMouseKeepsTheWordAndThePlaceItPointsAt()
        {
            PingRequest request = Point(24.3f, 14.7f);
            Assert.AreEqual(PingWord.Wait, request.Word);
            Assert.AreEqual(24.3f, request.X);
            Assert.AreEqual(14.7f, request.Y);
        }

        [Test]
        public void ASmallThingIsNotHardToPointAt()
        {
            Assert.AreEqual(PingOn.Thing, Point(23.05f, 10.7f).On);
            Assert.AreEqual(PingOn.Place, Point(22.9f, 10.7f).On);
        }

        [Test]
        public void NeitherTheMouseNorTheStickFeelsForWhatIsInTheDark()
        {
            sights.ThingsThere[4] = new Body(23.5f, 10.75f, 0.5f, 0.5f);
            sights.Dark.Add(new Spot(26, 10));
            sights.Dark.Add(new Spot(23, 10));
            Assert.AreEqual(PingOn.Place, Point(26.5f, 10.5f).On);
            Assert.AreEqual(PingOn.Place, Point(23.5f, 10.75f).On);
            sights.MobsThere.Clear();
            PingRequest request = Stick(-1, 55);
            Assert.AreEqual(PingOn.Place, request.On);
            Assert.AreEqual(31.5f, request.X, 0.001f, "Past both, to the last Spot that is whole in the picture.");
            Assert.AreEqual(10.5f, request.Y, 0.001f);
        }

        private readonly Picture view = new Picture(20.5f, 11f);

        private PingRequest Stick(float y, float x) => PingAim.Toward(world, objects, sights, view, me, x, y, PingWord.Here);

        [Test]
        public void TheStickTakesTheFirstThingThatWay()
        {
            // The thing on the ground at 23.5, then the chest at 26, then the Mob at 30.
            Assert.AreEqual(PingOn.Thing, Stick(-0.6f, 3).On);
            sights.ThingsThere.Clear();
            PingRequest chest = Stick(-0.6f, 5.7f);
            Assert.AreEqual(PingOn.Chest, chest.On);
            Assert.AreEqual(26.5f, chest.X, 0.001f);
            Assert.AreEqual(10.5f, chest.Y, 0.001f);
            PingRequest mob = Stick(0.1f, 10);
            Assert.AreEqual(PingOn.Mob, mob.On);
            Assert.AreEqual(7, mob.Id);
        }

        [Test]
        public void AWallStandsInTheWayOfTheStick()
        {
            world[new Spot(28, 10)] = new Block(BlockKind.Stone);
            world[new Spot(28, 11)] = new Block(BlockKind.Stone);
            PingRequest request = Stick(0.1f, 10);
            Assert.AreEqual(PingOn.Place, request.On);
            Assert.AreEqual(28f, request.X, 0.02f);
            Assert.AreEqual(11.075f, request.Y, 0.01f);
        }

        [Test]
        public void WithNothingThatWayItIsHereOnTheLastWholeSpotInThePicture()
        {
            PingRequest up = Stick(1, 0);
            Assert.AreEqual(PingOn.Place, up.On);
            Assert.AreEqual(20.5f, up.X, 0.001f);
            Assert.AreEqual(17.5f, up.Y, 0.001f);
            PingRequest left = Stick(0, -0.5f);
            Assert.AreEqual(9.5f, left.X, 0.001f);
        }

        [Test]
        public void WhatLiesWhereYouStandIsNotTakenWhenTheStickPointsAway()
        {
            // Its middle is a little to your left and below yours.
            sights.ThingsThere[4] = new Body(20.2f, 10.75f, 0.5f, 0.5f);
            Assert.AreEqual(PingOn.Thing, Stick(0, -1).On, "Toward it.");
            world[new Spot(12, 10)] = world[new Spot(12, 11)] = new Block(BlockKind.Stone);
            Assert.AreEqual(PingOn.Thing, Stick(0, -1).On, "Toward it, it comes before the wall that way.");
            world[new Spot(12, 10)] = world[new Spot(12, 11)] = default;
            Assert.AreEqual(PingOn.Mob, Stick(0.1f, 10).On);
            sights.MobsThere.Clear();
            objects = new WorldObjects(world);
            world[new Spot(28, 11)] = new Block(BlockKind.Stone);
            PingRequest wall = Stick(0.1f, 10);
            Assert.AreEqual(PingOn.Place, wall.On);
            Assert.AreEqual(28f, wall.X, 0.02f);
            world[new Spot(28, 11)] = default;
            PingRequest alone = Stick(0.1f, 10);
            Assert.AreEqual(PingOn.Thing, alone.On, "With nothing else that way it may.");
            Assert.AreEqual(4, alone.Id);
        }

        [Test]
        public void NorIsAChestThatYouStandAt()
        {
            objects.Put(new WorldObject(ObjectKind.Chest, new Spot(20, 10)));
            sights.ThingsThere.Clear();
            Assert.AreEqual(PingOn.Mob, Stick(0.1f, 10).On);
            sights.MobsThere.Clear();
            objects = new WorldObjects(world);
            objects.Put(new WorldObject(ObjectKind.Chest, new Spot(20, 10)));
            PingRequest alone = Stick(1, 0);
            Assert.AreEqual(PingOn.Chest, alone.On);
            Assert.AreEqual(20.5f, alone.X, 0.001f);
        }

        [Test]
        public void AMobThatTouchesYouIsTakenWhereverYouPoint()
        {
            sights.MobsThere[9] = new Body(20.2f, 11, 1, 1);
            PingRequest mob = Stick(0.1f, 10);
            Assert.AreEqual(9, mob.Id);
        }

        [Test]
        public void TheStickTakesNothingBeyondThePicture()
        {
            sights.MobsThere.Clear();
            sights.MobsThere[9] = new Body(35, 14, 1, 1);
            Assert.AreEqual(PingOn.Place, Stick(3, 14.5f).On);
        }

        [Test]
        public void TheStickStopsAtTheEndOfTheWorld()
        {
            var corner = new Body(2, 58, 0.6f, 1.4f);
            PingRequest up = PingAim.Toward(world, objects, sights, new Picture(12.5f, 53), corner, 0, 1, PingWord.Here);
            Assert.AreEqual(59.5f, up.Y, 0.01f);
            Assert.AreEqual(PingAnswer.Set, pings.Ask(1, corner, up));
            up = PingAim.Toward(world, objects, sights, new Picture(12.5f, 57), corner, 0, 1, PingWord.Here);
            Assert.AreEqual(59.5f, up.Y, 0.01f, "A picture that shows past the end.");
        }
    }
}
