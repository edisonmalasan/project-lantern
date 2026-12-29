using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Where somebody wakes: docs/sandbox/modes-and-together.md, section 2.</summary>
    public sealed class WakingTests
    {
        private static readonly Block Stone = new Block(BlockKind.Stone);
        private World world;
        private WorldObjects objects;

        [SetUp]
        public void AHall() => Use(Drawing.Hall());

        private void Use(World it)
        {
            world = it;
            objects = new WorldObjects(it);
        }

        private Spot Put(ObjectKind kind, int x, int y = 1)
        {
            objects.Put(new WorldObject(kind, new Spot(x, y)));
            return new Spot(x, y);
        }

        private void Build(params (int X, int Y)[] spots)
        {
            foreach ((int x, int y) in spots)
                world[new Spot(x, y)] = Stone;
        }

        [Test]
        public void GoingHomeTriesOnlyMyLampsThenFirstThenNearbyGround()
        {
            Spot first = Put(ObjectKind.Lamp, 3), old = Put(ObjectKind.Lamp, 12);
            var newest = new Spot(25, 1);
            objects.Put(new WorldObject((Thing)ItemKind.Lamp, newest));
            var lamps = new LastLamps();
            Guid a = Guid.NewGuid(), b = Guid.NewGuid();
            lamps.Touch(a, world, objects[old]);
            lamps.Touch(a, world, objects[newest]);
            Body Home(Guid id) => Waking.Home(world, objects, lamps.Of(id), Places.Standing(30, 1), _ => false).Value.Body;
            Assert.AreEqual(Places.Standing(26, 1), Home(a));
            Assert.AreEqual(Places.Standing(4, 1), Home(b));
            world[new Spot(25, 0)] = default;
            objects.LetGo(new Spot(25, 0), new LooseItems());
            Assert.IsNull(objects[newest]);
            Assert.AreEqual(Places.Standing(13, 1), Home(a));
            Build((12, 1));
            Assert.AreEqual(Places.Standing(4, 1), Home(a));
            Places.Fill(world, 2, 1, 4, world.Height - 1, Stone);
            var near = Waking.Home(world, objects, lamps.Of(a), Places.Standing(1, 1), _ => false).Value;
            Assert.AreEqual(first, near.Lamp.Spot);
            Assert.AreEqual(Places.Standing(5, 1), near.Body);
            CollectionAssert.AreEqual(new[] { newest, old }, lamps.Of(a));
        }

        [Test]
        public void GoingHomeNeverUsesAnUncheckedSpotOrAnOccupiedOne()
        {
            Use(Places.Solid(40, 40));
            world[new Spot(20, 10)] = default;
            Put(ObjectKind.Lamp, 20, 10);
            Places.Fill(world, 8, 5, 8, 6, default);
            var me = Places.Standing(30, 1);
            Assert.IsNull(Waking.Home(world, objects, Array.Empty<Spot>(), me, _ => true));
            Assert.AreEqual(Places.Standing(8, 5), Waking.Home(world, objects, Array.Empty<Spot>(), me, _ => false).Value.Body);
            Build((8, 5));
            Assert.IsNull(Waking.Home(world, objects, Array.Empty<Spot>(), me, _ => false));
        }

        [Test]
        public void GoingHomeNeedsSupportAndOnlyUsesTheEndsOfABedAtItsOwnLevel()
        {
            Spot bed = Put(ObjectKind.Bed, 20), first = Put(ObjectKind.Lamp, 5);
            Body Home(Body me) => Waking.Home(world, objects, new[] { bed }, me, _ => false).Value.Body;
            Body away = Places.Standing(30, 1);
            Assert.AreEqual(Places.Standing(22, 1), Home(away));
            Assert.AreEqual(Places.Standing(19, 1), Home(Places.Standing(22, 1)));
            Build((22, 1), (19, 1));
            Assert.AreEqual(Places.Standing(6, 1), Home(away));
            Spot high = Put(ObjectKind.PaperLantern, 12, 4);
            var down = Waking.Home(world, objects, new[] { high }, away, body => body.X == 13.5f).Value;
            Assert.AreEqual(high, down.Lamp.Spot);
            Assert.AreEqual(Places.Standing(11, 1), down.Body);
            Spot highBed = Put(ObjectKind.Bed, 25, 3);
            Assert.AreEqual(first, Waking.Home(world, objects, new[] { highBed }, away, _ => false).Value.Lamp.Spot);
        }

        [Test]
        public void GoingHomeToTheirOwnBedNeedsThatBedAndAFreeEndOfIt()
        {
            Spot bed = Put(ObjectKind.Bed, 20);
            Body away = Places.Standing(30, 1);
            Body? Home(Spot at, Body me, Func<Body, bool> occupied = null) =>
                Waking.OwnBed(world, objects, at, me, occupied ?? (_ => false))?.Body;
            Assert.AreEqual(Places.Standing(22, 1), Home(bed, away));
            Assert.AreEqual(Places.Standing(19, 1), Home(bed, Places.Standing(22, 1)), "not where they are");
            Assert.AreEqual(Places.Standing(19, 1), Home(bed, away, body => body.X == 22.5f));
            Assert.IsNull(Home(bed, away, _ => true));
            Assert.IsNull(Home(new Spot(21, 1), away), "it begins elsewhere");
            Assert.IsNull(Home(Put(ObjectKind.Lamp, 10), away));
            Assert.IsNull(Home(Put(ObjectKind.OldBed, 12), away), "for springs");
            Assert.IsNull(Home(Put(ObjectKind.Bed, 25, 3), away), "nothing holds them at its ends");
            Build((22, 1), (19, 1));
            Assert.IsNull(Home(bed, away));
        }

        private Body Wake(params Spot[] lamps) => Waking.Place(world, objects, lamps, Places.Wide, Places.High);

        private void WakesAt(int x, int y, params Spot[] lamps) => Assert.AreEqual(Places.Standing(x, y), Wake(lamps));

        [Test]
        public void BesideTheNewestLampAtItsRight()
        {
            Spot old = Put(ObjectKind.Lamp, 5), newest = Put(ObjectKind.Lamp, 20);

            WakesAt(21, 1, newest, old);
            WakesAt(6, 1, old, newest);
        }

        [Test]
        public void AtItsLeftOrInFrontOfItIfThereIsNoRoomAtItsRight()
        {
            Spot lamp = Put(ObjectKind.Lamp, 20);
            Build((21, 1));
            WakesAt(19, 1, lamp);
            Build((19, 2));
            WakesAt(20, 1, lamp);
        }

        [Test]
        public void AWalledInLampIsSkippedAndCountsAgainWhenThereIsRoom()
        {
            Spot old = Put(ObjectKind.Lamp, 5), newest = Put(ObjectKind.Lamp, 20);
            Build((21, 1), (19, 1), (20, 2));
            WakesAt(6, 1, newest, old);

            world[new Spot(21, 1)] = default;
            WakesAt(21, 1, newest, old);
        }

        [Test]
        public void ALampThatWasTakenAwayIsSkippedAndSoIsWhatStandsThereInstead()
        {
            Spot old = Put(ObjectKind.Lamp, 5), gone = new Spot(20, 1), chair = Put(ObjectKind.Chair, 25);
            Spot upperPartOfAPost = new Spot(Put(ObjectKind.LampPost, 30).X, 2);

            WakesAt(6, 1, gone, chair, upperPartOfAPost, old);
        }

        [Test]
        public void ABedIsTwoWideAndAShutDoorIsAWall()
        {
            Spot bed = Put(ObjectKind.Bed, 20);
            WakesAt(22, 1, bed);

            Spot lamp = Put(ObjectKind.Lamp, 10), door = Put(ObjectKind.Door, 11);
            WakesAt(9, 1, lamp);
            Body near = Places.Standing(12, 1);
            Assert.AreEqual(Refusal.None, new ObjectHost(objects, new LooseItems())
                .Decide(1, ObjectRequest.UseDoor(1, door, near.X, near.Y, true), near, new Body[0], new Bag(), Guid.Empty).Refusal);
            WakesAt(11, 1, lamp);
        }

        [Test]
        public void UnderALampThatHangsButNotUnderAFloorOrAShutDoor()
        {
            Build((10, 6));
            Spot lantern = Put(ObjectKind.PaperLantern, 10, 5);
            WakesAt(11, 4, lantern);

            Put(ObjectKind.Door, 11, 5);
            WakesAt(9, 4, lantern);

            Build((9, 5));
            WakesAt(10, 4, lantern);
        }

        [Test]
        public void ALampTooHighAboveTheGroundIsSkipped()
        {
            Spot old = Put(ObjectKind.Lamp, 30);
            WakesAt(31, 1, Put(ObjectKind.PaperLantern, 10, 8), old);
            WakesAt(16, 4, Put(ObjectKind.PaperLantern, 15, 7), old);
        }

        [Test]
        public void WithoutALampOfTheirOwnTheyWakeAtTheFirstOfTheWorld()
        {
            Put(ObjectKind.Lamp, 3);
            Put(ObjectKind.Start, 24);
            Put(ObjectKind.Lamp, 27);
            objects.Put(new WorldObject((Thing)ItemKind.Lamp, new Spot(23, 1)));
            Put(ObjectKind.Hook, 25);

            WakesAt(28, 1);
            WakesAt(28, 1, new Spot(9, 9));

            Put(ObjectKind.Lamp, 21);
            WakesAt(22, 1);
        }

        [Test]
        public void IfTheFirstLampIsWalledInTheNearestRoomIsTakenHoweverFar()
        {
            Use(Places.Solid(200, 60));
            world[new Spot(20, 10)] = default;
            Put(ObjectKind.Lamp, 20, 10);
            Places.Fill(world, 150, 30, 160, 32, default);
            Places.Fill(world, 170, 10, 180, 12, default);
            // Too low to stand in.
            Places.Fill(world, 40, 10, 50, 10, default);

            WakesAt(150, 30);
        }

        [Test]
        public void ARoomStraightDownIsNearerThanOneInTheCorner()
        {
            Use(Places.Solid(40, 40));
            Places.Fill(world, 10, 29, 10, 30, default);
            Places.Fill(world, 20, 27, 20, 28, default);

            WakesAt(20, 27);
        }

        [Test]
        public void TheNearestRoomIsTheNearest([Range(1, 30)] int seed)
        {
            var random = new Random(seed);
            Use(new World(40, 30));
            Places.Fill(world, 0, 0, 39, 29, Stone);
            for (int hole = 0; hole < 1 + seed / 3; hole++)
            {
                int x = random.Next(38), y = random.Next(27);
                Places.Fill(world, x, y, x + random.Next(2), y + 1 + random.Next(2), default);
            }

            // No World maker made it, so it is as if the first lamp were in the middle of the top.
            Spot from = new Spot(20, 29), woke = Places.Feet(Wake());

            Spot[] good = world.Chunks.SelectMany(chunk => Enumerable.Range(0, Chunk.Size * Chunk.Size)
                    .Select(i => new Spot(chunk.Corner.X + i % Chunk.Size, chunk.Corner.Y + i / Chunk.Size)))
                .Where(spot => world.Contains(spot) && Places.IsGood(world, objects, spot)).ToArray();
            CollectionAssert.Contains(good, woke);
            Assert.AreEqual(good.Min(spot => Places.Away(spot, from)), Places.Away(woke, from));
        }

        /// <summary>Ring after ring over every row would be thousands of millions of looks here.</summary>
        [TestCase(40, 60000)]
        [TestCase(60000, 40)]
        public void ARoomFarAwayInALongWorldIsFoundInTime(int width, int height)
        {
            Use(Places.Solid(width, height));
            world[new Spot(20, 20)] = default;
            Put(ObjectKind.Lamp, 20, 20);
            int x = width - 5, y = height - 5;
            Places.Fill(world, x, y, x, y + 1, default);

            var watch = System.Diagnostics.Stopwatch.StartNew();
            WakesAt(x, y);

            // It takes far less than a second. Seconds are for a slow machine.
            Assert.Less(watch.Elapsed.TotalSeconds, 10);
        }

        [Test]
        public void NobodyIsPutWhereTheyCanNeitherGoNorDig()
        {
            Use(new World(40, 16));
            Places.Fill(world, 0, 0, 39, 15, new Block(BlockKind.Frame));
            Places.Fill(world, 20, 10, 20, 11, default);
            Places.Fill(world, 5, 3, 5, 4, default);
            world[new Spot(6, 3)] = Stone;

            WakesAt(5, 3);

            Places.Fill(world, 30, 10, 31, 11, default);
            WakesAt(30, 10);
        }

        [Test]
        public void AnotherSizeNeedsAnotherRoom()
        {
            Spot lamp = Put(ObjectKind.Lamp, 20);
            Build((21, 3));

            Assert.AreEqual(new Body(21.5f, 1.9f, 0.8f, 1.8f), Waking.Place(world, objects, new[] { lamp }, 0.8f, 1.8f));
            Assert.AreEqual(new Body(19.5f, 2.3f, 0.8f, 2.6f), Waking.Place(world, objects, new[] { lamp }, 0.8f, 2.6f));
            foreach ((float width, float height) in new[] { (0f, 1f), (1f, 0f), (3f, 1f), (1f, 5f), (float.NaN, 1f), (1f, float.NaN) })
                Assert.Throws<ArgumentOutOfRangeException>(() => Waking.Place(world, objects, new[] { lamp }, width, height));
        }
    }
}
