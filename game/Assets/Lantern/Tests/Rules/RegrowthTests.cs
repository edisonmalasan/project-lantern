using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What grows comes back: docs/sandbox/first-world-maker.md, "Enough for four players" (#62).</summary>
    public sealed class RegrowthTests
    {
        private static readonly DateTime Evening = new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc);
        private static readonly Guid Harbour = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");
        private static readonly Body[] Nobody = new Body[0];

        private static Rolls First => new Rolls(below => 0);

        /// <summary>A hall in which the World maker set these. Every plant is picked already.</summary>
        private sealed class Hall
        {
            public readonly World World = Drawing.Hall();
            public readonly WorldPlan Plan = new WorldPlan();
            public readonly WorldObjects Objects;

            public Hall(params Find[] finds)
            {
                Plan.Finds.AddRange(finds);
                Objects = WorldObjects.Of(World, Plan);
                PickAll(Objects);
            }

            public Regrowth Regrowth() => new Regrowth(Objects, Plan);
        }

        private static void PickAll(WorldObjects objects)
        {
            foreach (WorldObject it in objects.All.Where(it => it.Kind == ObjectKind.Lampcap || it.Kind == ObjectKind.Glowbud).ToArray())
                Assert.IsTrue(objects.UseUp(it.Spot, it.Kind));
        }

        private static Find Lampcap(int x, int y = 1) => new Find(FindKind.Lampcap, new Spot(x, y));
        private static Find Glowbud(int x, int y = 1) => new Find(FindKind.Glowbud, new Spot(x, y));

        private static int Count(WorldObjects objects, ObjectKind kind) => objects.All.Count(it => it.Kind == kind);

        [Test]
        public void EachMinuteOneOfEachKindGrows()
        {
            var world = new Hall(Lampcap(3), Lampcap(5), Glowbud(7), Glowbud(9), new Find(FindKind.Pot, new Spot(11, 1)));
            var regrowth = world.Regrowth();

            Assert.IsEmpty(regrowth.Continue(59.9, Nobody, First));
            Assert.IsEmpty(world.Objects.All.Where(it => it.Kind != ObjectKind.Pot));
            CollectionAssert.AreEquivalent(new[] { "Lampcap at (3, 1)", "Glowbud at (7, 1)" }, regrowth.Continue(0.2, Nobody, First).Select(it => it.ToString()));
            Assert.AreEqual((ObjectKind.Lampcap, ObjectKind.Glowbud), (world.Objects[new Spot(3, 1)].Kind, world.Objects[new Spot(7, 1)].Kind));
            Assert.IsTrue(world.Objects[new Spot(3, 1)].IsOfTheWorld);

            Assert.IsEmpty(regrowth.Continue(59.8, Nobody, First), "The next minute begins where the last one ended.");
            Assert.AreEqual(2, regrowth.Continue(0.2, Nobody, First).Count);
            Assert.IsEmpty(regrowth.Continue(600, Nobody, First), "Never more than the World maker set.");
            Assert.AreEqual(5, world.Objects.All.Count());
        }

        [Test]
        public void TheHerbsOfTheSideLandsGrowTooEachInItsTurn()
        {
            var world = new Hall(Lampcap(3), new Find(FindKind.FrostMint, new Spot(5, 1)), new Find(FindKind.FrostMint, new Spot(6, 1)),
                new Find(FindKind.Saltwort, new Spot(8, 1)));
            foreach (int x in new[] { 5, 6, 8 })
                Assert.IsTrue(world.Objects.UseUp(new Spot(x, 1), x == 8 ? ObjectKind.Saltwort : ObjectKind.FrostMint));

            CollectionAssert.AreEquivalent(new[] { "Lampcap at (3, 1)", "FrostMint at (5, 1)", "Saltwort at (8, 1)" },
                world.Regrowth().Continue(60, Nobody, First).Select(it => it.ToString()));
        }

        // A hall with one cactus that was made 3 high and is so high now.
        private static Hall WithCactus(int high, int made = 3)
        {
            var world = new Hall(new Find(FindKind.Cactus, new Spot(3, 1), made));
            Assert.AreEqual(made, world.Objects[new Spot(3, 1)].Height);
            Assert.IsTrue(world.Objects.UseUp(new Spot(3, 1), ObjectKind.Cactus));
            if (high > 0)
                world.Objects.Put(new WorldObject(ObjectKind.Cactus, new Spot(3, 1), high));
            return world;
        }

        private static int High(Hall world) => world.Objects[new Spot(3, 1)]?.Height ?? 0;

        [Test]
        public void ACactusGrowsSpotBySpotUpToTheHeightItWasMadeWith()
        {
            var world = WithCactus(0);
            var regrowth = world.Regrowth();
            for (int high = 1; high <= 3; high++)
            {
                WorldObject grown = regrowth.Continue(60, Nobody, First).Single();
                Assert.AreEqual((ObjectKind.Cactus, new Spot(3, 1), high), (grown.Kind, grown.Spot, grown.Height));
                Assert.AreSame(grown, world.Objects[new Spot(3, high)]);
                Assert.IsNull(world.Objects[new Spot(3, high + 1)]);
            }
            Assert.IsEmpty(regrowth.Continue(600, Nobody, First));
            Assert.AreEqual(1, world.Objects.All.Count());

            Assert.AreEqual(2, WithCactus(1).Regrowth().Continue(180, Nobody, First).Count, "one that was cut in the middle");
        }

        [Test]
        public void OneCactusAMinuteIsASpotHigherByLot()
        {
            var world = new Hall(new Find(FindKind.Cactus, new Spot(3, 1), 3), new Find(FindKind.Cactus, new Spot(9, 1), 3), new Find(FindKind.Cactus, new Spot(15, 1), 3));
            world.Objects.UseUp(new Spot(3, 1), ObjectKind.Cactus);
            world.Objects.UseUp(new Spot(15, 1), ObjectKind.Cactus);
            var asked = new List<int>();
            var last = new Rolls(below => { asked.Add(below); return below - 1; });

            Assert.AreEqual(new Spot(15, 1), world.Regrowth().Continue(60, Nobody, last).Single().Spot);

            Assert.AreEqual(new[] { 2 }, asked, "The one that is whole takes no part.");
        }

        [Test]
        public void ACactusWaitsForRoomAboveIt()
        {
            var top = new Spot(3, 2);
            void Grows(int to, string what, Action<Hall> change, params Body[] standing)
            {
                var world = WithCactus(1);
                change(world);
                world.Regrowth().Continue(60, standing, First);
                Assert.AreEqual(to, High(world), what);
            }
            Grows(2, "nothing in the way", world => { });
            Grows(1, "a Block", world => world.World[top] = new Block(BlockKind.Stone));
            Grows(1, "a hook", world => world.Objects.Put(new WorldObject(ObjectKind.Hook, top)));
            Grows(1, "somebody on it", world => { }, Places.Standing(3, 2));
            Grows(2, "somebody beside it", world => { }, Places.Standing(4, 1));
            Hall taken = WithCactus(0);
            taken.Objects.Put(new WorldObject((Thing)ItemKind.Chair, new Spot(3, 1)));
            Assert.IsEmpty(taken.Regrowth().Continue(60, Nobody, First), "a chair where it stood");
        }

        [Test]
        public void SeveralMinutesAtOnceCountEach()
        {
            var world = new Hall(Enumerable.Range(1, 10).Select(x => Lampcap(x)).ToArray());

            Assert.AreEqual(3, world.Regrowth().Continue(200, Nobody, First).Count);
            Assert.AreEqual(3, Count(world.Objects, ObjectKind.Lampcap));
        }

        [Test]
        public void OneKindGrowsWhileNoneOfTheOtherIsMissing()
        {
            foreach (ObjectKind there in new[] { ObjectKind.Lampcap, ObjectKind.Glowbud })
            {
                var world = new Hall(Lampcap(3), Glowbud(7));
                world.Objects.Put(new WorldObject(there, new Spot(there == ObjectKind.Lampcap ? 3 : 7, 1)));

                string grown = world.Regrowth().Continue(60, Nobody, First).Single().ToString();

                Assert.AreEqual(there == ObjectKind.Lampcap ? "Glowbud at (7, 1)" : "Lampcap at (3, 1)", grown);
            }
        }

        [Test]
        public void WhichOneIsByLotAmongTheEmptyOnes()
        {
            var world = new Hall(Lampcap(3), Lampcap(5), Lampcap(7));
            var regrowth = world.Regrowth();
            var asked = new List<int>();
            var last = new Rolls(below => { asked.Add(below); return below - 1; });

            regrowth.Continue(180, Nobody, last);

            Assert.AreEqual(new[] { 3, 2, 1 }, asked);
            var rolls = new Rolls(new Random(1).Next);
            int[] first = Enumerable.Range(0, 60).Select(i =>
                new Hall(Lampcap(3), Lampcap(5), Lampcap(7)).Regrowth().Continue(60, Nobody, rolls).Single().Spot.X).ToArray();
            CollectionAssert.AreEquivalent(new[] { 3, 5, 7 }, first.Distinct());
        }

        [Test]
        public void NothingGrowsWhereItHasNoPlace()
        {
            var spot = new Spot(3, 1);
            void Grows(bool grows, string what, Action<Hall> change, params Body[] standing)
            {
                var world = new Hall(Lampcap(3));
                change(world);
                Assert.AreEqual(grows ? 1 : 0, world.Regrowth().Continue(60, standing, First).Count, what);
            }
            Grows(true, "nothing in the way", world => { });
            Grows(false, "a Block", world => world.World[spot] = new Block(BlockKind.Stone));
            Grows(false, "a Block that is switched off", world => world.World[spot] = new Block(BlockKind.Stone).Switched(true));
            Grows(false, "a chair", world => world.Objects.Put(new WorldObject((Thing)ItemKind.Chair, spot)));
            Grows(false, "a planted Street Lamp", world => Assert.IsTrue(world.Objects.Lamps.Stand(world.World, 1, spot, null)));
            Grows(false, "a Grumpy Box", world => Assert.IsTrue(world.Objects.Boxes.Stand(world.World, 1, spot, null, 0)));
            Grows(false, "no ground", world => world.World[new Spot(3, 0)] = default);
            Grows(true, "a platform is ground", world => world.World[new Spot(3, 0)] = new Block(BlockKind.Timber, BlockShape.Platform));
            Grows(false, "somebody in it", world => { }, Places.Standing(20, 1), Places.Standing(3, 1));
            Grows(true, "somebody beside it", world => { }, Places.Standing(4, 1), Places.Standing(2, 1));
        }

        [Test]
        public void WhenThePlaceIsFreeAgainItGrowsThere()
        {
            var world = new Hall(Lampcap(3));
            var regrowth = world.Regrowth();
            world.World[new Spot(3, 1)] = new Block(BlockKind.Stone);
            Assert.IsEmpty(regrowth.Continue(600, Nobody, First));

            world.World[new Spot(3, 1)] = default;

            Assert.IsEmpty(regrowth.Continue(59, Nobody, First), "The minutes that gave nothing are over.");
            Assert.AreEqual(1, regrowth.Continue(1.1, Nobody, First).Count);
        }

        [Test]
        public void ATimeThatIsNoneAndAWorldWithoutAPlanGiveNothing()
        {
            var world = new Hall(Lampcap(3), Lampcap(5));
            var regrowth = world.Regrowth();
            foreach (double none in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity, -1000, 0 })
                Assert.IsEmpty(regrowth.Continue(none, Nobody, First));
            Assert.AreEqual(1, regrowth.Continue(60, Nobody, First).Count, "and they spoil nothing");

            Assert.IsEmpty(new Regrowth(world.Objects, null).Continue(600, Nobody, First));
        }

        [Test]
        public void AnEmptiedCellarIsFullAgainAfterHalfAnHourAlsoAfterClosingTheWorld()
        {
            var world = new SavedWorld(Harbour, "Old Harbour", WorldMaker.Make(1, WorldRecipe.First));
            string[] Plants(SavedWorld it) => it.Objects.All.Where(one => one.Kind == ObjectKind.Lampcap).Select(one => one.ToString()).OrderBy(one => one).ToArray();
            string[] made = Plants(world);
            int all = world.Objects.All.Count();
            Assert.That(made.Length, Is.InRange(28, 34));
            PickAll(world.Objects);
            var rolls = new Rolls(new Random(5).Next);

            new Regrowth(world.Objects, world.Plan).Continue(10 * 60, Nobody, rolls);
            Assert.AreEqual(10, Count(world.Objects, ObjectKind.Lampcap));
            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            SavedWorld opened = new Saves(new PretendDisk(new Dictionary<string, byte[]>(disk.Files))).OpenWorld(Harbour).It;
            var regrowth = new Regrowth(opened.Objects, opened.Plan);
            regrowth.Continue((made.Length - 11) * 60, Nobody, rolls);
            Assert.AreEqual(made.Length - 1, Plants(opened).Length);
            regrowth.Continue(60, Nobody, rolls);

            Assert.AreEqual(made, Plants(opened));
            regrowth.Continue(3 * 3600, Nobody, rolls);
            Assert.AreEqual(made, Plants(opened));
            Assert.AreEqual(all, opened.Objects.All.Count(), "The glowbuds are all there too, and nothing else came.");
        }

        // What lies there for each player once

        [Test]
        public void WhatIsThereForEachPlayerIsNeverUsedUp()
        {
            var world = new Hall();
            foreach (ObjectKind kind in Enum.GetValues(typeof(ObjectKind)).Cast<ObjectKind>().Skip(1))
            {
                var spot = new Spot((int)kind, 1);
                if (world.Objects[spot] != null || ObjectType.Of(kind).IsAsHighAsMade)
                    continue;
                bool isForEach = kind == ObjectKind.ScrapHeap || kind == ObjectKind.OldBed || kind == ObjectKind.FlatStone || kind == ObjectKind.StreetLamp
                    || kind == ObjectKind.SpareFlame;
                Assert.AreEqual(isForEach, ObjectType.Of(kind).IsForEach, kind.ToString());
                if (!isForEach)
                    continue;
                world.Objects.Put(new WorldObject(kind, spot));
                Assert.IsFalse(world.Objects.UseUp(spot, kind), "It is there for the others.");
                Assert.IsNotNull(world.Objects[spot]);
            }
        }

        [Test]
        public void FourPlayersEachTakeEachFlatStoneOnceAlsoAfterComingBack()
        {
            var world = new SavedWorld(Harbour, "Old Harbour", WorldMaker.Make(1, WorldRecipe.First));
            Spot[] stones = world.Objects.All.Where(it => it.Kind == ObjectKind.FlatStone).Select(it => it.Spot).ToArray();
            Guid[] players = Enumerable.Range(1, 4).Select(i => new Guid(i, 0, 0, new byte[8])).ToArray();
            int Taken(SavedWorld from) => players.Sum(player => stones.Count(stone => from.Finds.TakeOnce(player, stone)));

            Assert.AreEqual(4 * stones.Length, Taken(world));
            Assert.AreEqual(0, Taken(world), "not twice");

            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            SavedWorld opened = new Saves(new PretendDisk(new Dictionary<string, byte[]>(disk.Files))).OpenWorld(Harbour).It;
            Assert.AreEqual(0, Taken(opened), "nor the next evening");
            Assert.AreEqual(stones.Length, opened.Objects.All.Count(it => it.Kind == ObjectKind.FlatStone));
        }
    }
}
