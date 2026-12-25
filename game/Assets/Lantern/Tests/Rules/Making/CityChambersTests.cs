using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The chambers of the larger World and the ways between them: slice 2b-2 of docs/sandbox/ticket-lands-maker.md, with
    /// the numbers of first-world-maker.md, section 11.
    /// </summary>
    public sealed class CityChambersTests
    {
        private static readonly (int Least, int Most)[] Rows = { (48, 68), (84, 104), (120, 140), (156, 174) };

        private static int SlotOf(int x) => (x - 16) / 48;
        private static int RowOf(Chamber chamber) => Array.FindIndex(Rows, row => chamber.Floor >= row.Least && chamber.Floor <= row.Most);

        [Test]
        public void TheChambersOfSeedsOneToAHundredAreWhereTheSheetSaysAndEveryoneComesHome()
        {
            var cellarSlots = new HashSet<int>();
            var roomRows = new HashSet<int>();
            var counts = new HashSet<int>();
            for (int seed = 1; seed <= 100; seed++)
            {
                MadeWorld made = MeadowGroundTests.Make(seed);
                string of = $"seed {seed}";
                Assert.IsNotNull(made.World, of);
                CheckChambers(made.Plan, of);
                CheckSmallRooms(made.Plan, cellarSlots, roomRows, of);
                CheckEntrances(made.World, made.Plan, of);
                CheckWays(made.Plan, counts, of);
                CheckRoofs(made.World, made.Plan, of);
                CheckWalking(made.World, made.Plan, of);
            }
            // The seed draws them.
            CollectionAssert.AreEquivalent(new[] { 4, 6, 7, 8, 9, 11 }, cellarSlots);
            Assert.AreEqual(2, roomRows.Count);
            CollectionAssert.IsSubsetOf(new[] { 6, 10 }, counts);
        }

        private static void CheckChambers(WorldPlan plan, string of)
        {
            Assert.AreEqual(64, plan.Chambers.Select(chamber => (chamber.Slot, RowOf(chamber))).Distinct().Count(), of);
            Assert.AreEqual(60, plan.Chambers.Count(chamber => !chamber.IsSmallRoom), of);
            foreach (Chamber chamber in plan.Chambers)
            {
                Area inside = chamber.Inside;
                int row = RowOf(chamber);
                string at = $"{of}: {inside}";
                Assert.GreaterOrEqual(row, 0, at);
                Assert.LessOrEqual(inside.Top, Rows[row].Most, at);
                Assert.AreEqual(row >= 2, chamber.IsUpper, at);
                Assert.That(chamber.Slot, Is.InRange(0, 15), at);
                Assert.GreaterOrEqual(inside.X, 16 + 48 * chamber.Slot + 3, at);
                Assert.LessOrEqual(inside.Right, 63 + 48 * chamber.Slot - 3, at);
                if (chamber.IsSmallRoom)
                    continue;
                Assert.That(inside.Width, Is.InRange(20, 40), at);
                Assert.That(inside.Height, Is.InRange(8, 14), at);
                Assert.IsNotEmpty(chamber.Ledges, at);
                Assert.AreEqual(inside.Width >= 30 ? 1 : 0,
                    plan.Finds.Count(find => find.Kind == FindKind.Hook && inside.Contains(find.Spot)), at);
            }
        }

        private static void CheckSmallRooms(WorldPlan plan, HashSet<int> cellarSlots, HashSet<int> roomRows, string of)
        {
            int[] entranceSlots = plan.Entrances.Select(entrance => SlotOf(entrance.X)).ToArray();
            Chamber[] small = plan.Chambers.Where(chamber => chamber.IsSmallRoom).ToArray();
            Assert.IsFalse(small.Any(chamber => entranceSlots.Contains(chamber.Slot)), of);
            Chamber[] cellars = small.Where(chamber => chamber.Inside.Width == 24).ToArray();
            Assert.AreEqual(3, cellars.Length, of);
            foreach (Chamber cellar in cellars)
            {
                Assert.AreEqual(8, cellar.Inside.Height, of);
                Assert.That(cellar.Slot, Is.InRange(4, 11), $"{of}: in the City");
                Assert.GreaterOrEqual(RowOf(cellar), 2, of);
                cellarSlots.Add(cellar.Slot);
            }
            Chamber room = small.Single(chamber => chamber.Inside.Width == 10);
            Assert.AreEqual(6, room.Inside.Height, of);
            Assert.LessOrEqual(RowOf(room), 1, of);
            roomRows.Add(RowOf(room));
        }

        private static void CheckEntrances(World world, WorldPlan plan, string of)
        {
            Assert.AreEqual(5, plan.Entrances.Count, of);
            int[] meadow = MeadowGroundTests.LayoutOf(plan).Parts.Where(part => part.ShaftX != null).Select(part => part.ShaftX.Value).ToArray();
            CollectionAssert.AreEquivalent(meadow, plan.Entrances.Take(3).Select(entrance => entrance.X), of);
            // The near one is the first.
            Assert.That(plan.Entrances[0].X, Is.InRange(360, 436), of);
            CollectionAssert.AreEqual(new[] { 1, 14 }, plan.Entrances.Skip(3).Select(entrance => SlotOf(entrance.X)), of);
            CollectionAssert.AreEqual(new[] { 1, 14 }, plan.Entrances.Skip(3).Select(entrance => SlotOf(entrance.Right)), of);
            foreach (Area entrance in plan.Entrances)
            {
                string at = $"{of}: {entrance}";
                Assert.AreEqual((190, 4, 1), (entrance.Y, entrance.Width, entrance.Height), at);
                Chamber chamber = plan.Chambers.Single(one => RowOf(one) == 3 && one.Slot == SlotOf(entrance.X));
                Assert.IsTrue(plan.Ways.Any(way => way.IsShaft && way.Space.X == entrance.X && way.Space.Y == chamber.Floor && way.Space.Top == 190), at);
                for (int x = entrance.X; x <= entrance.Right; x++)
                {
                    for (int y = chamber.Floor; y <= 190; y++)
                        Assert.IsFalse(MeadowBurrowsTests.IsWhole(world, new Spot(x, y)), $"{at}: {x}, {y}");
                    // Only the near one is an open hole.
                    Assert.AreEqual(entrance.Equals(plan.Entrances[0]) ? BlockKind.None : BlockKind.Timber, world[new Spot(x, 190)].Kind, at);
                }
            }
        }

        private static void CheckWays(WorldPlan plan, HashSet<int> counts, string of)
        {
            foreach (Way way in plan.Ways)
                Assert.AreEqual(way.IsShaft ? 4 : 3, way.IsShaft ? way.Space.Width : way.Space.Height, of);
            // Five rows under the upper row, each in a slot column of its own, and none at a small room.
            for (int upper = 1; upper < 4; upper++)
            {
                Way[] crossings = plan.Ways.Where(way => !way.IsShaft && way.Space.Y == Rows[upper].Least - 5).ToArray();
                Assert.That(crossings.Length, Is.InRange(6, 10), $"{of}, row {upper}");
                counts.Add(crossings.Length);
                int[] slots = crossings.Select(way => SlotOf(way.Space.X)).ToArray();
                Assert.AreEqual(slots.Length, slots.Distinct().Count(), of);
                Assert.IsFalse(plan.Chambers.Any(chamber => chamber.IsSmallRoom && slots.Contains(chamber.Slot)
                    && (RowOf(chamber) == upper || RowOf(chamber) == upper - 1)), of);
            }
        }

        // The thread needs stone to hold on to. And nothing of the City is cut above its highest row, but the ways down.
        private static void CheckRoofs(World world, WorldPlan plan, string of)
        {
            foreach (Chamber chamber in plan.Chambers)
                for (int x = chamber.Inside.X; x <= chamber.Inside.Right; x++)
                    for (int y = chamber.Inside.Top + 1; y <= chamber.Inside.Top + 2; y++)
                        if (world[new Spot(x, y)].Kind != BlockKind.Stone)
                            Assert.IsTrue(plan.Ways.Any(way => way.Space.Contains(new Spot(x, y))), $"{of}: the roof at {x}, {y}");
            for (int x = 2; x < 798; x++)
                if (!plan.Entrances.Any(entrance => entrance.HasColumn(x)))
                    for (int y = 175; y <= 177; y++)
                        Assert.IsTrue(MeadowBurrowsTests.IsWhole(world, new Spot(x, y)), $"{of}: {x}, {y}");
        }

        private static void CheckWalking(World world, WorldPlan plan, string of)
        {
            Walk walk = new Walker(world, plan.Finds).From(plan.Start, digs: false);
            Assert.IsNull(walk.Trap, of);
            foreach (Chamber chamber in plan.Chambers)
                foreach (Area floor in chamber.Ledges.Append(new Area(chamber.Inside.X, chamber.Floor - 1, chamber.Inside.Width, 1)))
                    for (int x = floor.X; x <= floor.Right; x++)
                        Assert.IsTrue(walk.ReachesAndReturns(new Spot(x, floor.Y + 1)), $"{of}: {x}, {floor.Y + 1}");
        }
    }
}
