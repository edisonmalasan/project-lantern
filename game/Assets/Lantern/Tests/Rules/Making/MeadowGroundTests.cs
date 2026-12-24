using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The ground of the Long Meadow: slice 2 of docs/sandbox/ticket-meadow.md, with the forms of lands-fit.md.</summary>
    public sealed class MeadowGroundTests
    {
        private const int Flat = 190, From = 208, To = 591, Down = 177;

        private static MadeWorld Make(int seed) => WorldMaker.Make((ulong)seed, WorldRecipe.Larger);

        private static MeadowLayout LayoutOf(WorldPlan plan)
        {
            MeadowLayout layout = MeadowLayout.Draw(plan.Seed, plan.Attempt);
            return plan.Belfry.X < 400 ? layout.Mirrored() : layout;
        }

        // The column of a part's own column i, counted as it is drawn before it is mirrored.
        private static int ColumnOf(MeadowPart part, int i) => part.Flipped ? part.Right - i : part.X + i;

        // How far above the flat each column of a part stands, in that order.
        private static int[] Rises(WorldPlan plan, MeadowPart part) =>
            Enumerable.Range(0, part.Width).Select(i => plan.Surface[ColumnOf(part, i)] - Flat).ToArray();

        [Test]
        public void TheGroundOfSeedsOneToAHundredCanBeWalkedAndIsMostlySoil()
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                MadeWorld made = Make(seed);
                string of = $"seed {seed}";
                CollectionAssert.IsEmpty(made.Faults, of);
                CollectionAssert.IsEmpty(made.Failures, of);
                Assert.IsNotNull(made.World, of);
                CheckLine(made.Plan, of);
                CheckWalking(made.World, made.Plan, of);
                CheckSoil(made.World, made.Plan, of);
                CheckMobStretches(made.Plan, of);
            }
        }

        private static void CheckLine(WorldPlan plan, string of)
        {
            int[] surface = plan.Surface;
            for (int x = From; x <= To; x++)
                Assert.That(surface[x], Is.InRange(186, 196), $"{of}, column {x}");
            // A bank is the one place where a step is 3.
            var banks = new HashSet<int>();
            foreach (MeadowPart part in LayoutOf(plan).Parts)
            {
                int[] rises = Rises(plan, part);
                Assert.AreEqual(0, rises[0], $"{of}: {part} begins");
                Assert.AreEqual(0, rises[part.Width - 1], $"{of}: {part} ends");
                if (part.Form == MeadowForm.Burrow)
                    banks.Add(Math.Min(ColumnOf(part, part.Width - 5), ColumnOf(part, part.Width - 4)));
            }
            for (int x = From - 1; x <= To; x++)
            {
                int step = Math.Abs(surface[x + 1] - surface[x]);
                if (banks.Contains(x))
                    Assert.AreEqual(3, step, $"{of}: the bank at column {x}");
                else
                    Assert.LessOrEqual(step, 2, $"{of}: column {x}");
            }
        }

        private static void CheckWalking(World world, WorldPlan plan, string of)
        {
            Walk walk = new Walker(world, plan.Finds).From(plan.Start, digs: false);
            for (int x = From; x <= To; x++)
            {
                // Under a trunk or a ledge there is the ground and the Platform over it.
                for (int y = plan.Surface[x] + 1; y <= 197; y++)
                {
                    var spot = new Spot(x, y);
                    if (Walker.IsStanding(world, spot) && !plan.Belfry.Contains(spot))
                        Assert.IsTrue(walk.ReachesAndReturns(spot), $"{of}: {spot}");
                }
            }
            Assert.IsNull(walk.Trap, of);
        }

        private static void CheckSoil(World world, WorldPlan plan, string of)
        {
            int natural = 0, soil = 0;
            var stones = new HashSet<int>(LayoutOf(plan).Parts.Where(part => part.Form == MeadowForm.StreamHollow)
                .SelectMany(part => Enumerable.Range(part.X, part.Width)));
            for (int x = From; x <= To; x++)
            {
                for (int y = Down; y <= plan.Surface[x]; y++)
                {
                    BlockKind kind = world[new Spot(x, y)].Kind;
                    if (!Slopes.IsNatural(kind))
                        continue;
                    natural++;
                    soil += kind == BlockKind.MeadowSoil ? 1 : 0;
                }
                // Grass is on top, but on the stepping stones of a stream and on the Belfry.
                var top = new Spot(x, plan.Surface[x]);
                if (!stones.Contains(x) && !plan.Belfry.Contains(top))
                    Assert.AreEqual(BlockKind.MeadowSoil, world[top].Kind, $"{of}: {top}");
            }
            Assert.GreaterOrEqual(soil * 5, natural * 4, $"{of}: {soil} of {natural} are soil");
            // There is stone, in patches.
            Assert.Greater(natural - soil, 100, of);
        }

        private static void CheckMobStretches(WorldPlan plan, string of)
        {
            Assert.GreaterOrEqual(plan.MobStretches.Count, 4, of);
            foreach (Area stretch in plan.MobStretches)
            {
                Assert.That(stretch.Width, Is.InRange(12, 20), $"{of}: {stretch}");
                Assert.IsTrue(stretch.X >= From && stretch.Right <= To, $"{of}: {stretch}");
                Assert.IsTrue(stretch.Right <= 360 || stretch.X >= 440, $"{of}: {stretch} is too near the start");
                for (int x = stretch.X; x <= stretch.Right; x++)
                {
                    Assert.AreEqual(stretch.Y, plan.Surface[x], $"{of}: {stretch}");
                    Assert.IsFalse(plan.Reserved.Any(area => area.HasColumn(x)), $"{of}: {stretch}");
                }
            }
        }

        [Test]
        public void EveryFormHasItsShape()
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 100; seed++)
            {
                MadeWorld made = Make(seed);
                foreach (MeadowPart part in LayoutOf(made.Plan).Parts)
                {
                    CheckShape(made.World, made.Plan, part, $"seed {seed}: {part}");
                    seen.Add(part.Kind == MeadowKind.Stretch ? part.Form.ToString() : part.Kind.ToString());
                }
            }

            foreach (string one in new[] { "RollingHill", "StreamHollow", "Burrow", "FallenTrunk", "MillHill" })
                CollectionAssert.Contains(seen, one);
        }

        private static void CheckShape(World world, WorldPlan plan, MeadowPart part, string of)
        {
            int[] rises = Rises(plan, part);
            int[] steps = Enumerable.Range(1, part.Width - 1).Select(i => Math.Abs(rises[i] - rises[i - 1])).ToArray();
            bool Platform(int i, int row) => world[new Spot(ColumnOf(part, i), row)].Shape == BlockShape.Platform;
            if (part.Kind == MeadowKind.MillHill)
            {
                // Up to row 196, with room on top for the mill.
                Assert.AreEqual(6, rises.Max(), of);
                Assert.GreaterOrEqual(rises.Count(rise => rise == 6), 12, of);
                Assert.AreEqual(1, steps.Max(), of);
            }
            else if (part.Form == MeadowForm.RollingHill)
            {
                Assert.That(rises.Max(), Is.InRange(4, 6), of);
                Assert.AreEqual(0, rises.Min(), of);
                Assert.AreEqual(1, steps.Max(), of);
            }
            else if (part.Form == MeadowForm.StreamHollow)
            {
                Assert.AreEqual(-3, rises.Min(), of);
                Assert.AreEqual(0, rises.Max(), of);
                // Stepping stones: one high on its floor.
                int[] stones = Enumerable.Range(0, part.Width)
                    .Where(i => world[new Spot(ColumnOf(part, i), plan.Surface[ColumnOf(part, i)])].Kind == BlockKind.Stone).ToArray();
                CollectionAssert.IsNotEmpty(stones, of);
                foreach (int i in stones)
                    Assert.AreEqual(-2, rises[i], of);
            }
            else if (part.Form == MeadowForm.FallenTrunk)
            {
                // A ditch 4 deep, 8 wide, with the trunk across it at the height of the ground.
                Assert.AreEqual(-4, rises.Min(), of);
                Assert.AreEqual(8, rises.Count(rise => rise < 0), of);
                for (int i = 0; i < part.Width; i++)
                    Assert.AreEqual(rises[i] < 0, Platform(i, Flat), $"{of}, column {i}");
            }
            else if (part.Form == MeadowForm.Burrow)
            {
                // A face 3 high with a ledge half way up it.
                Assert.AreEqual(3, rises.Max(), of);
                Assert.AreEqual(0, rises.Min(), of);
                Assert.AreEqual(3, rises[part.Width - 5], of);
                Assert.AreEqual(0, rises[part.Width - 4], of);
                Assert.IsTrue(Platform(part.Width - 4, Flat + 2), of);
            }
            else
                Assert.IsTrue(rises.All(rise => rise == 0), of);
        }
    }
}
