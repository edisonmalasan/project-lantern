using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Where Nobody Home's house is in a saved World (docs/sandbox/ticket-nobody-home.md, section 1).</summary>
    public sealed class NobodyHouseTests
    {
        private static readonly Guid Id = new Guid(1, 2, 3, new byte[8]);
        private static readonly DateTime Evening = new DateTime(2026, 12, 26, 19, 0, 0, DateTimeKind.Utc);

        // Seed 1 lays the house one way round, seed 2 the other.
        private static readonly Dictionary<int, SavedWorld> Kept = new Dictionary<int, SavedWorld>();

        private static SavedWorld Opened(int seed)
        {
            lock (Kept)
            {
                if (!Kept.TryGetValue(seed, out SavedWorld opened))
                {
                    var disk = new PretendDisk();
                    new Saves(disk).Save(new SavedWorld(Id, "Old Harbour", WorldMaker.Make((ulong)seed, WorldRecipe.Larger)), Evening);
                    Kept.Add(seed, opened = new Saves(disk).OpenWorld(Id).It);
                }
                return opened;
            }
        }

        // A plan and a World of its own, so that a test may spoil either.
        private static (World World, WorldPlan Plan, Area Whole) Made()
        {
            MadeWorld made = WorldMaker.Make(1, WorldRecipe.Larger);
            return (made.World, made.Plan, NobodyHouse.Find(made.World, made.Plan, false).Whole);
        }

        private static string[] Drawing => Sheets.Read("docs/sandbox/first-world-maker.md").Replace("\r", "")
            .Split(new[] { "```nobody-home\n" }, StringSplitOptions.None)[1].Split(new[] { "\n```" }, StringSplitOptions.None)[0]
            .Split('\n');

        private static IEnumerable<Spot> Frame(Area whole) =>
            from up in Enumerable.Range(0, 12)
            from i in Enumerable.Range(0, 20)
            where Drawing[11 - up][i] == '='
            select new Spot(whole.X + i, whole.Y + up);

        [Test]
        public void ItIsFoundInASavedWorldWhicheverWayRoundItLies([Values(1, 2)] int seed)
        {
            SavedWorld saved = Opened(seed);

            NobodyHouse house = NobodyHouse.Find(saved.World, saved.Plan, false);

            Area whole = house.Whole;
            Assert.AreEqual((20, 12), (whole.Width, whole.Height));
            CollectionAssert.Contains(saved.Plan.Reserved, whole);
            Assert.AreEqual((whole.X + 2, whole.Y + 2, 16, 8), (house.Inside.X, house.Inside.Y, house.Inside.Width, house.Inside.Height));
            Assert.AreEqual(191, house.Inside.Y, "row 0 of today's larger World");
            CollectionAssert.AreEqual(new[] { (whole.X, 191, 2, 3), (whole.X + 18, 191, 2, 3) },
                house.Gaps.Select(gap => (gap.X, gap.Y, gap.Width, gap.Height)).ToArray());
        }

        [Test]
        public void SeedsOneAndTwoLayItOppositeWays()
        {
            bool IsLeftOfTheBelfry(int seed) => NobodyHouse.Find(Opened(seed).World, Opened(seed).Plan, false).Whole.X < Opened(seed).Plan.Belfry.X;

            Assert.AreNotEqual(IsLeftOfTheBelfry(1), IsLeftOfTheBelfry(2));
        }

        [Test]
        public void NeitherTheSeedNorTheCottagesSayWhereItIs()
        {
            (World world, WorldPlan plan, Area whole) = Made();
            plan.Seed = 99;
            plan.Attempt = 99;
            plan.Houses.Clear();

            Assert.AreEqual(whole, NobodyHouse.Find(world, plan, false).Whole);
        }

        [Test]
        public void WithoutAPlanOrItsReservationThereIsNone()
        {
            (World world, WorldPlan plan, Area whole) = Made();

            Assert.IsNull(NobodyHouse.Find(world, null, false));
            plan.Reserved.Remove(whole);
            Assert.IsNull(NobodyHouse.Find(world, plan, false));
            Assert.IsNull(NobodyHouse.Find(world, plan, true));
        }

        [Test]
        public void APlaceThatLacksOneOfTheTwoHooksIsNotTheHouse([Values(6, 13)] int column)
        {
            (World world, WorldPlan plan, Area whole) = Made();
            plan.Finds.RemoveAll(find => find.Kind == FindKind.Hook && find.Spot.Equals(new Spot(whole.X + column, whole.Y + 7)));

            Assert.IsNull(NobodyHouse.Find(world, plan, false));
            Assert.IsNull(NobodyHouse.Find(world, plan, true));
        }

        [Test]
        public void ADecoyWithOneHookAndFurtherHooksChangeNothing()
        {
            (World world, WorldPlan plan, Area whole) = Made();
            var decoy = new Area(10, 10, 20, 12);
            plan.Reserved.Insert(0, decoy);
            plan.Finds.Add(new Find(FindKind.Hook, new Spot(decoy.X + 6, decoy.Y + 7)));
            plan.Finds.Add(new Find(FindKind.Hook, new Spot(whole.X + 9, whole.Y + 4)));

            Assert.AreEqual(whole, NobodyHouse.Find(world, plan, true).Whole);
        }

        [Test]
        public void WithTwoPlacesThatMatchItLeavesTheWorldAlone()
        {
            (World world, WorldPlan plan, Area whole) = Made();
            var twin = new Area(10, 10, 20, 12);
            plan.Reserved.Add(twin);
            foreach (int column in new[] { 6, 13 })
                plan.Finds.Add(new Find(FindKind.Hook, new Spot(twin.X + column, twin.Y + 7)));
            foreach (Spot spot in Frame(twin))
                world[spot] = new Block(BlockKind.Frame);

            Assert.IsNull(NobodyHouse.Find(world, plan, false));
            Assert.AreEqual(100, Frame(whole).Count());
        }

        [Test]
        public void UntilItHasTurnedEveryOneOfTheHundredFrameSpotsMustStand()
        {
            (World world, WorldPlan plan, Area whole) = Made();
            foreach (Spot spot in Frame(whole).ToArray())
            {
                Block was = world[spot];
                world[spot] = new Block(BlockKind.Stone, wall: was.Wall);

                Assert.IsNull(NobodyHouse.Find(world, plan, false), $"{spot}");
                world[spot] = was;
            }
            Assert.AreEqual(whole, NobodyHouse.Find(world, plan, false).Whole);
        }

        [Test]
        public void WhatStandsInTheGapsAndInsideDoesNotCount()
        {
            (World world, WorldPlan plan, Area whole) = Made();
            var frame = new HashSet<Spot>(Frame(whole));
            foreach (int up in Enumerable.Range(0, 12))
                foreach (int i in Enumerable.Range(0, 20))
                {
                    var spot = new Spot(whole.X + i, whole.Y + up);
                    if (!frame.Contains(spot))
                        // Shutters that a crash left, somebody's blocks, another wall.
                        world[spot] = new Block(up < 5 ? BlockKind.Frame : BlockKind.Stone);
                }

            Assert.AreEqual(whole, NobodyHouse.Find(world, plan, false).Whole);
        }

        [Test]
        public void OnceItHasTurnedNoBuildingIsAskedFor()
        {
            (World world, WorldPlan plan, Area whole) = Made();
            foreach (Spot spot in Frame(whole))
                world[spot] = default;

            Assert.IsNull(NobodyHouse.Find(world, plan, false));
            Assert.AreEqual(whole, NobodyHouse.Find(world, plan, true).Whole);
        }

        // The middle of a player is so many Spots from the left of the house, and so many rows above its floor.
        private static Body At(NobodyHouse house, float column, float row = 0) =>
            new Body(house.Whole.X + column, house.Inside.Y + row + 0.5f, 0.6f, 0.9f);

        [Test]
        public void ItsPlaceIsColumnsTwoToSeventeenAndRowsNoughtToSeven()
        {
            (World world, WorldPlan plan, _) = Made();
            NobodyHouse house = NobodyHouse.Find(world, plan, false);

            Assert.IsFalse(house.Holds(At(house, 1.9f)));
            Assert.IsTrue(house.Holds(At(house, 2)));
            Assert.IsTrue(house.Holds(At(house, 17.9f)));
            Assert.IsFalse(house.Holds(At(house, 18)));
            Assert.IsTrue(house.Holds(At(house, 9, 7)));
            Assert.IsFalse(house.Holds(At(house, 9, 8)));
            Assert.IsFalse(house.Holds(At(house, 9, -1)));
        }

        [Test]
        public void HeWakesForAMiddleFromFourToSixteen()
        {
            (World world, WorldPlan plan, _) = Made();
            NobodyHouse house = NobodyHouse.Find(world, plan, false);

            Assert.IsFalse(house.Wakes(At(house, 3.9f)));
            Assert.IsTrue(house.Wakes(At(house, 4)));
            Assert.IsTrue(house.Wakes(At(house, 16)));
            Assert.IsFalse(house.Wakes(At(house, 16.1f)));
            Assert.IsFalse(house.Wakes(At(house, 9, 8)));
        }
    }
}
