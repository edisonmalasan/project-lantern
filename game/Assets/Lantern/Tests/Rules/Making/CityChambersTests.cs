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
            var pegSlots = new HashSet<int>();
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
                pegSlots.Add(CheckPeg(made.World, made.Plan, of));
            }
            CollectionAssert.AreEquivalent(new[] { 4, 5, 10, 11 }, pegSlots);
            // The seed draws them.
            CollectionAssert.AreEquivalent(new[] { 4, 6, 7, 8, 9, 11 }, cellarSlots);
            Assert.AreEqual(2, roomRows.Count);
            CollectionAssert.IsSubsetOf(new[] { 6, 10 }, counts);
        }

        private static void CheckChambers(WorldPlan plan, string of)
        {
            // The Mother Lode lies under one of them.
            Chamber[] chambers = plan.Chambers.Where(chamber => chamber.Kind != ChamberKind.MotherLode).ToArray();
            Assert.AreEqual(64, chambers.Select(chamber => (chamber.Slot, RowOf(chamber))).Distinct().Count(), of);
            Assert.AreEqual(60, chambers.Count(chamber => !chamber.IsSmallRoom), of);
            foreach (Chamber chamber in chambers)
            {
                Area inside = chamber.Inside;
                int row = RowOf(chamber);
                string at = $"{of}: {inside}";
                Assert.GreaterOrEqual(row, 0, at);
                Assert.AreEqual(row >= 2, chamber.IsUpper, at);
                Assert.That(chamber.Slot, Is.InRange(0, 15), at);
                // Some of the great places take more than one. They are GreatPlacesTests'.
                if (chamber.IsGreatPlace)
                    continue;
                Assert.LessOrEqual(inside.Top, Rows[row].Most, at);
                Assert.GreaterOrEqual(inside.X, 16 + 48 * chamber.Slot + 3, at);
                Assert.LessOrEqual(inside.Right, 63 + 48 * chamber.Slot - 3, at);
                if (chamber.IsSmallRoom)
                    continue;
                Assert.That(inside.Width, Is.InRange(20, 40), at);
                Assert.That(inside.Height, Is.InRange(8, 14), at);
                Assert.IsNotEmpty(chamber.Ledges, at);
                Assert.AreEqual(inside.Width >= 30 || chamber.Kind == ChamberKind.ClockPit || chamber.Kind == ChamberKind.TallShaft ? 1 : 0,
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
            // Those of the side lands are SideRoadsTests'.
            Assert.AreEqual(3 + 4, plan.Entrances.Count, of);
            int[] meadow = MeadowGroundTests.LayoutOf(plan).Parts.Where(part => part.ShaftX != null).Select(part => part.ShaftX.Value).ToArray();
            CollectionAssert.AreEquivalent(meadow, plan.Entrances.Take(3).Select(entrance => entrance.X), of);
            // The near one is the first.
            Assert.That(plan.Entrances[0].X, Is.InRange(360, 436), of);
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

        // The cellar as drawn in first-world-maker.md, section 11, with its door to the shaft. Gives its slot column.
        private static int CheckPeg(World world, WorldPlan plan, string of)
        {
            Spot peg = plan.Finds.Single(find => find.Kind == FindKind.Peg).Spot;
            int slot = SlotOf(peg.X);
            Chamber over = plan.Chambers.Single(chamber => chamber.Slot == slot && RowOf(chamber) == 3);
            Assert.IsFalse(over.IsSmallRoom, of);
            int middle = over.Inside.X + over.Inside.Width / 2;
            bool isRight = middle <= 16 + 48 * slot + 23;
            var cellar = new Area(isRight ? middle + 3 : middle - 13, 143, 12, 8);
            CollectionAssert.Contains(plan.Reserved, cellar, of);
            Assert.AreEqual(new Spot(cellar.X + (isRight ? 6 : 5), 144), peg, of);
            Assert.GreaterOrEqual(Math.Abs(peg.X - 400), 100, $"{of}: their knocks are never heard at once");
            for (int x = cellar.X; x <= cellar.Right; x++)
                for (int y = cellar.Y; y <= cellar.Top; y++)
                {
                    int across = isRight ? x - cellar.X : cellar.Right - x, up = y - cellar.Y;
                    BlockKind wanted = across == 0 && (up == 1 || up == 2) ? BlockKind.Timber
                        : across == 0 || across == 11 || up == 0 || up == 7 ? BlockKind.Stone : BlockKind.None;
                    Assert.AreEqual(new Block(wanted, wall: WallKind.Stone), world[new Spot(x, y)], $"{of}: {x}, {y}");
                }
            Assert.IsTrue(plan.Ways.Any(way => way.IsShaft && way.Space.X == middle - 1 && way.Space.Y == 144 && way.Space.Top == over.Floor - 1), of);
            Assert.IsFalse(plan.Ways.Any(way => !way.IsShaft && way.Space.Y == 151 && SlotOf(way.Space.X) == slot), $"{of}: no other way down there");
            return slot;
        }

        [Test]
        public void OneComesToPegsDoorAndDigsIn()
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                MadeWorld made = MeadowGroundTests.Make(seed);
                var walker = new Walker(made.World, made.Plan.Finds);
                Spot peg = made.Plan.Finds.Single(find => find.Kind == FindKind.Peg).Spot;
                Chamber over = made.Plan.Chambers.Single(chamber => chamber.Slot == SlotOf(peg.X) && RowOf(chamber) == 3);
                int middle = over.Inside.X + over.Inside.Width / 2;
                Walk walk = walker.From(made.Plan.Start, digs: false), digging = walker.From(made.Plan.Start, digs: true);
                Assert.IsTrue(walk.ReachesAndReturns(new Spot(peg.X > middle ? middle + 2 : middle - 1, 144)), $"seed {seed}: to the door");
                Assert.IsFalse(walk.Reaches(peg), $"seed {seed}: the door is shut");
                Assert.IsTrue(digging.ReachesAndReturns(peg), $"seed {seed}: to Peg and back");
                var objects = WorldObjects.Of(made.World, made.Plan);
                Assert.AreEqual(ObjectKind.Peg, objects[peg]?.Kind);
                Assert.AreSame(objects[peg], objects[new Spot(peg.X, peg.Y + 1)], "Peg is two high.");
            }
        }

        private static void CheckWays(WorldPlan plan, HashSet<int> counts, string of)
        {
            foreach (Way way in plan.Ways)
                // The road below the side lands is SideRoadsTests'.
                if (way.IsShaft || way.Space.Y != 120 || way.Space.X >= 216 && way.Space.Right < 584)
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

        // Of the side lands too.
        private static readonly BlockKind[] Roofs = { BlockKind.Stone, BlockKind.FrozenSoil, BlockKind.Ice, BlockKind.Sandstone };

        // The thread needs stone to hold on to. And nothing of the City is cut above its highest row, but the ways down.
        private static void CheckRoofs(World world, WorldPlan plan, string of)
        {
            foreach (Chamber chamber in plan.Chambers.Where(chamber => !chamber.IsGreatPlace))
                for (int x = chamber.Inside.X; x <= chamber.Inside.Right; x++)
                    for (int y = chamber.Inside.Top + 1; y <= chamber.Inside.Top + 2; y++)
                        if (!Roofs.Contains(world[new Spot(x, y)].Kind))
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
            // The islands in the middle of the Great Cave are for who falls off its hooks: GreatPlacesTests.
            Chamber[] cave = plan.Chambers.Where(chamber => chamber.Kind == ChamberKind.GreatCave).ToArray();
            int stairs = 0;
            foreach (Chamber chamber in plan.Chambers)
            {
                foreach (Area ledge in chamber.Ledges)
                {
                    if (chamber.Kind == ChamberKind.GreatCave)
                    {
                        if (ledge.X > cave.Min(part => part.Inside.X) + 9 && ledge.Right < cave.Max(part => part.Inside.Right) - 9)
                            continue;
                        stairs++;
                    }
                    for (int x = ledge.X; x <= ledge.Right; x++)
                        Assert.IsTrue(walk.ReachesAndReturns(new Spot(x, ledge.Y + 1)), $"{of}: {x}, {ledge.Y + 1}");
                }
                // A kind may put something up to 3 high on the floor, or let it dip by up to 4: ChamberKindsTests. A ledge is no floor.
                (int down, int up) = chamber.Kind == ChamberKind.None ? (0, 0) : (4, 3);
                // The upper chambers of the Great Cave are over the lower ones.
                for (int x = chamber.Inside.X; x <= chamber.Inside.Right && (chamber.Kind != ChamberKind.GreatCave || RowOf(chamber) == 0); x++)
                    Assert.IsTrue(Enumerable.Range(chamber.Floor - down, down + up + 1).Any(y =>
                        !chamber.Ledges.Exists(ledge => ledge.Contains(new Spot(x, y - 1))) && walk.ReachesAndReturns(new Spot(x, y))), $"{of}: {chamber.Kind}, {x}, {chamber.Floor}");
            }
            // 17 up each side wall. A landing may be one with a ledge of its stair.
            Assert.GreaterOrEqual(stairs, 34, of);
        }
    }
}
