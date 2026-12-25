using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>What lies under the Long Meadow: slice 4 of docs/sandbox/ticket-meadow.md.</summary>
    public sealed class MeadowBurrowsTests
    {
        private const int Flat = 190, From = 208, To = 591, Lowest = 178;

        [Test]
        public void TheBurrowsOfSeedsOneToAHundredAreSafeAndEveryDenIsReached()
        {
            var counts = new HashSet<int>();
            int banks = 0, open = 0, floors = 0;
            for (int seed = 1; seed <= 100; seed++)
            {
                MadeWorld made = MeadowGroundTests.Make(seed);
                World world = made.World;
                WorldPlan plan = made.Plan;
                IReadOnlyList<MeadowPart> parts = MeadowGroundTests.LayoutOf(plan).Parts;
                Walk walk = new Walker(world, plan.Finds).From(plan.Start, digs: false);
                string of = $"seed {seed}";
                Assert.IsNull(walk.Trap, of);

                Area[] dens = plan.Reserved.Where(area => area.Width == 10 && area.Height == 7)
                    .Select(area => new Area(area.X + 1, area.Y + 1, 8, 5)).ToArray();
                Assert.That(dens.Length, Is.InRange(3, 4), of);
                counts.Add(dens.Length);
                foreach (Area den in dens)
                    CheckDen(world, plan, walk, den, $"{of}: {den}");
                for (int i = 1; i < dens.Length; i++)
                    Assert.IsTrue(dens.Take(i).All(other => other.ColumnsFrom(dens[i]) >= 4), $"{of}: {dens[i]} is too near to another");

                Assert.AreEqual(1, plan.Finds.Count(find => find.Kind == FindKind.Chest
                    && dens.Any(den => den.Y == find.Spot.Y && den.HasColumn(find.Spot.X))), $"{of}: a chest in one of the dens");

                // Three ways down, each open to the sky or under one platform, and each leads into a burrow.
                int[][] shafts = parts.Select(part => MeadowGroundTests.ShaftOf(part).ToArray()).Where(shaft => shaft.Length > 0).ToArray();
                Assert.AreEqual(3, shafts.Length, of);
                int near = shafts.Min(shaft => shaft.Min(x => Math.Abs(x - 400)));
                foreach (int[] shaft in shafts)
                {
                    bool isNear = shaft.Any(x => Math.Abs(x - 400) == near);
                    foreach (int x in shaft)
                    {
                        Assert.AreEqual(isNear ? BlockKind.None : BlockKind.Timber, world[new Spot(x, Flat)].Kind, $"{of}: over the way down at {x}");
                        // It goes on down to the City. Platforms lie across it where the burrow comes by.
                        Assert.IsTrue(Enumerable.Range(Lowest, 4).Any(y => world[new Spot(x, y - 1)].Shape == BlockShape.Platform
                            && new[] { shaft[0] - 1, shaft[3] + 1 }.Any(side => Math.Abs(FloorAt(world, plan, side) - y) <= 1)
                            && walk.ReachesAndReturns(new Spot(x, y))), $"{of}: down at {x}");
                    }
                }

                var stairs = new HashSet<int>();
                foreach (MeadowPart bank in parts.Where(part => part.Form == MeadowForm.Burrow))
                {
                    banks++;
                    int face = MeadowGroundTests.ColumnOf(bank, bank.Width - 5);
                    if (world[new Spot(face, Flat)].Kind != BlockKind.None)
                        continue;
                    open++;
                    Assert.IsTrue(walk.ReachesAndReturns(new Spot(face, Flat)), $"{of}: into {bank}");
                    bool meets = false;
                    int[] own = Enumerable.Range(0, Flat - Lowest + 1).Select(down => MeadowGroundTests.ColumnOf(bank, bank.Width - 5 - down)).ToArray();
                    Assert.IsFalse(shafts.Any(shaft => shaft.Any(x => own.Contains(x - 1) || own.Contains(x) || own.Contains(x + 1))),
                        $"{of}: the stairs of {bank} meet a way down");
                    for (int down = 0; down <= Flat - Lowest; down++)
                    {
                        int x = MeadowGroundTests.ColumnOf(bank, bank.Width - 5 - down), stair = Flat - down, floor = FloorAt(world, plan, x);
                        // Down where a burrow may be, a column is the stairs' only while the burrow lies below them. From where
                        // they meet it is a burrow like any other.
                        if (stair > 181 || floor < stair)
                            stairs.Add(x);
                        // One walks down them, also where a burrow has taken the ground away. The last step is one down to its floor.
                        if (floor < stair - 1)
                            Assert.AreNotEqual(BlockKind.None, world[new Spot(x, stair - 1)].Kind, $"{of}: a hole in the stairs at {x}");
                        meets |= stair <= 181 && floor != stair;
                    }
                    // They end in a burrow, not in the ground.
                    Assert.IsTrue(meets || FloorAt(world, plan, MeadowGroundTests.ColumnOf(bank, bank.Width - 6 - (Flat - Lowest))) > 0,
                        $"{of}: the stairs of {bank} end nowhere");
                }
                stairs.UnionWith(shafts.SelectMany(shaft => shaft));
                foreach (Area den in dens)
                    Assert.IsFalse(stairs.Any(x => den.Around(1).HasColumn(x)), $"{of}: {den} lies under a way in");
                CheckRoofs(world, plan, walk, stairs, x => shafts.Any(shaft => shaft.Contains(x)), dens, of);
                // Of the burrows alone, without the stairs and Crumb's pocket.
                floors += Enumerable.Range(From, To - From + 1).Where(x => x != 400 && !stairs.Contains(x))
                    .Select(x => FloorAt(world, plan, x)).Where(floor => floor > 0).Distinct().Count();
            }
            Assert.AreEqual(2, counts.Count, "three dens and four");
            // Most banks have their hole, and the burrows go up and down.
            Assert.Greater(open * 2, banks, $"{open} of {banks} banks are open");
            Assert.Greater(floors, 300);
        }

        // Rare, so these seeds are looked for: a narrow bank beside a way down, whose stairs would run into it.
        [Test]
        public void ABankBesideAWayDownKeepsItsFaceWhole()
        {
            int looked = 0, first = 0;
            for (int seed = 1; seed <= 5000 && looked < 8; seed++)
            {
                if (!BanksBesideAWayDown(MeadowLayout.Draw((ulong)seed)).Any())
                    continue;
                looked++;
                MadeWorld made = MeadowGroundTests.Make(seed);
                // Another attempt has another Meadow.
                if (made.Plan.Attempt > 0)
                    continue;
                first++;
                foreach (MeadowPart bank in BanksBesideAWayDown(MeadowGroundTests.LayoutOf(made.Plan)))
                    Assert.AreNotEqual(BlockKind.None, made.World[new Spot(MeadowGroundTests.ColumnOf(bank, bank.Width - 5), Flat)].Kind, $"seed {seed}: {bank}");
            }
            Assert.AreEqual(8, looked);
            // Stairs that ran into a way down would have the World thrown away.
            Assert.GreaterOrEqual(first, 4);
        }

        // Rarer still, two Worlds in 400: a bank with no burrow under it, so its stairs would lead into the ground. When the maker
        // changes and one of these no longer has such a bank, look for another seed.
        [TestCase(124)]
        [TestCase(243)]
        public void ABankWithNoBurrowUnderItKeepsItsFaceWhole(int seed)
        {
            MadeWorld made = MeadowGroundTests.Make(seed);
            MeadowLayout layout = MeadowGroundTests.LayoutOf(made.Plan);
            IEnumerable<MeadowPart> others = layout.Parts.Where(part => part.Form == MeadowForm.Burrow).Except(BanksBesideAWayDown(layout));
            Assert.IsTrue(others.Any(bank => made.World[new Spot(MeadowGroundTests.ColumnOf(bank, bank.Width - 5), Flat)].Kind != BlockKind.None));
        }

        private static IEnumerable<MeadowPart> BanksBesideAWayDown(MeadowLayout layout)
        {
            var ways = new HashSet<int>(layout.Parts.SelectMany(MeadowGroundTests.ShaftOf).SelectMany(x => new[] { x - 1, x, x + 1 }));
            return layout.Parts.Where(part => part.Form == MeadowForm.Burrow
                && Enumerable.Range(0, Flat - Lowest + 1).Any(down => ways.Contains(MeadowGroundTests.ColumnOf(part, part.Width - 5 - down))));
        }

        // Nobody goes through it. A Platform lets everybody through.
        internal static bool IsWhole(World world, Spot spot) =>
            world[spot].Kind != BlockKind.None && world[spot].Shape != BlockShape.Platform;

        // The lowest air of a column, or 0 if its ground is whole.
        private static int FloorAt(World world, WorldPlan plan, int x)
        {
            for (int y = Lowest; y <= plan.Surface[x]; y++)
                if (!IsWhole(world, new Spot(x, y)))
                    return y;
            return 0;
        }

        private static void CheckDen(World world, WorldPlan plan, Walk walk, Area den, string of)
        {
            for (int x = den.X; x <= den.Right; x++)
            {
                for (int y = den.Y; y <= den.Top; y++)
                    Assert.IsFalse(IsWhole(world, new Spot(x, y)), $"{of}: {x}, {y}");
                Assert.IsTrue(walk.ReachesAndReturns(new Spot(x, den.Y)), $"{of}: {x}");
                Assert.AreEqual(BlockKind.None, world[new Spot(x, den.Top)].Kind, $"{of}: nothing hangs in it");
            }
            // Not one that somebody else has kept.
            Assert.IsFalse(plan.Reserved.Any(area => !(area.Width == 10 && area.Height == 7) && area.ColumnsFrom(den) < 0
                && area.Y <= den.Top && area.Top >= den.Y), of);
        }

        private static void CheckRoofs(World world, WorldPlan plan, Walk walk, HashSet<int> open, Predicate<int> isWayDown, Area[] dens, string of)
        {
            for (int x = From; x <= To; x++)
            {
                // Crumb's pocket is LargerWorldTests'.
                if (x == 400)
                    continue;
                // Below are the chambers.
                for (int y = 175; y < Lowest && !isWayDown(x); y++)
                    Assert.IsTrue(IsWhole(world, new Spot(x, y)), $"{of}: cut too deep at {x}, {y}");
                int floor = FloorAt(world, plan, x);
                if (floor == 0)
                    continue;
                Assert.IsTrue(open.Contains(x) || floor <= 181, $"{of}: the floor at {x} is {floor}");
                int top = floor;
                while (!IsWhole(world, new Spot(x, top + 1)))
                    top++;
                if (open.Contains(x))
                    continue;
                Assert.AreEqual(dens.Any(den => den.HasColumn(x)) ? 5 : 3, top - floor + 1, $"{of}: how high it is at {x}");
                Assert.IsTrue(walk.ReachesAndReturns(new Spot(x, floor)), $"{of}: no way to {x}, {floor}");
                Assert.GreaterOrEqual(plan.Surface[x] - top, 3, $"{of}: the roof at {x}");
                for (int y = top + 1; y <= plan.Surface[x]; y++)
                    Assert.IsTrue(IsWhole(world, new Spot(x, y)), $"{of}: a second hole at {x}, {y}");
            }
        }
    }
}
