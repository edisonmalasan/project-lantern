using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// What grows in the Whitewood and the Singing Dunes: "Where the maker strews the other trees and the herbs" in
    /// docs/sandbox/ticket-side-drawings.md, and "exactly" in lands-table.md (#81).
    /// </summary>
    public sealed class SidePlantsTests
    {
        private const int Seeds = 100, Flat = 190;

        private static readonly BlockKind[] Cold = { BlockKind.Snow, BlockKind.FrozenSoil },
            Dry = { BlockKind.Sand, BlockKind.PackedSand, BlockKind.Sandstone };

        // One side land of one World, with its columns counted from the World's edge.
        private sealed class Side
        {
            public MadeWorld Made;
            public SideLayout Layout;

            public bool IsWhitewood => Layout.Land == SideLand.Whitewood;
            public string Of => $"seed {Made.Plan.Seed}, {Layout.Land}";
            public int InwardsOf(int x) => Layout.IsEast ? 799 - x : x;
            public Find[] All(params FindKind[] kinds) => Made.Plan.Finds
                .Where(find => kinds.Contains(find.Kind) && InwardsOf(find.Spot.X) < 208).OrderBy(find => InwardsOf(find.Spot.X)).ToArray();
            public Find[] Trees => All(FindKind.Fir, FindKind.Palm, FindKind.Cactus);
            public Find[] Herbs => All(IsWhitewood ? FindKind.FrostMint : FindKind.Saltwort);
            public SidePart? PartAt(int x) => Layout.Parts.Where(part => x >= part.X && x <= part.Right).Select(part => (SidePart?)part).FirstOrDefault();
        }

        private static List<Side> sides;

        private static List<Side> Sides => sides ??= Enumerable.Range(1, Seeds).Select(MeadowGroundTests.Make)
            .SelectMany(made => SideLayout.Draw(made.Plan.Seed, made.Plan.Attempt).Select(layout => new Side { Made = made, Layout = layout })).ToList();

        [Test]
        public void EachLandHasItsOwnAndEnoughOfThem()
        {
            foreach (Side side in Sides)
            {
                Assert.GreaterOrEqual(side.All(FindKind.Fir).Length, side.IsWhitewood ? 12 : 0, side.Of);
                Assert.GreaterOrEqual(side.All(FindKind.Cactus).Length, side.IsWhitewood ? 0 : 8, side.Of);
                Assert.AreEqual(side.IsWhitewood ? 0 : 2, side.All(FindKind.Palm).Length, side.Of);
                Assert.That(side.Herbs.Length, Is.InRange(16, 20), side.Of);
                Assert.IsEmpty(side.IsWhitewood ? side.All(FindKind.Cactus, FindKind.Saltwort) : side.All(FindKind.Fir, FindKind.FrostMint), side.Of);
            }
            // And none anywhere else.
            foreach (Side side in Sides)
                Assert.IsEmpty(side.Made.Plan.Finds.Where(find => find.Kind >= FindKind.Fir && find.Kind <= FindKind.Saltwort
                    && find.Spot.X >= 208 && find.Spot.X <= 591), side.Of);
        }

        [Test]
        public void EachStandsOnItsGroundInFreeAirAndNotOverAWayDown()
        {
            foreach (Side side in Sides)
            {
                World world = side.Made.World;
                foreach (Find it in side.Trees.Concat(side.Herbs))
                {
                    string of = $"{side.Of}: {it}, {it.Size} high";
                    CollectionAssert.Contains(side.IsWhitewood ? Cold : Dry, world[new Spot(it.Spot.X, it.Spot.Y - 1)].Kind, of);
                    Assert.AreEqual(side.Made.Plan.Surface[it.Spot.X] + 1, it.Spot.Y, of);
                    for (int up = 0; up < it.Size; up++)
                        Assert.AreEqual(BlockKind.None, world[new Spot(it.Spot.X, it.Spot.Y + up)].Kind, of);
                    Assert.IsFalse(side.Made.Plan.Entrances.Any(entrance => entrance.HasColumn(it.Spot.X)), of);
                }
            }
        }

        [Test]
        public void TreesAreAsHighAsTheSheetSaysAndLowerOnlyUnderAHook()
        {
            var heights = new HashSet<(FindKind, int)>();
            foreach (Side side in Sides)
                foreach (Find tree in side.Trees)
                {
                    heights.Add((tree.Kind, tree.Size));
                    (int least, int most) = tree.Kind == FindKind.Fir ? (6, 12) : tree.Kind == FindKind.Palm ? (6, 9) : (3, 3);
                    bool isUnderAHook = side.Made.Plan.Finds.Contains(new Find(FindKind.Hook, new Spot(tree.Spot.X, tree.Spot.Y + tree.Size)));
                    Assert.That(tree.Size, Is.InRange(isUnderAHook ? 1 : least, most), $"{side.Of}: {tree}");
                }
            CollectionAssert.IsSupersetOf(heights, Enumerable.Range(6, 7).Select(high => (FindKind.Fir, high)));
        }

        // The drawings have their own trees, and those may stand nearer.
        [Test]
        public void TheOthersStandOnLevelGroundFiveApartAndLeaveTheBossesTheirRoom()
        {
            foreach (Side side in Sides)
            {
                var drawn = new HashSet<int>(DrawnTrees(side));
                Find[] trees = side.Trees;
                foreach (Find tree in trees.Where(tree => !drawn.Contains(tree.Spot.X)))
                {
                    int x = tree.Spot.X;
                    string of = $"{side.Of}: {tree}";
                    int[] surface = side.Made.Plan.Surface;
                    Assert.AreEqual((surface[x], surface[x]), (surface[x - 1], surface[x + 1]), of);
                    Assert.IsTrue(trees.All(other => other.Spot.X == x || Math.Abs(other.Spot.X - x) >= 5), of);
                    if (side.PartAt(x) is SidePart part)
                    {
                        Assert.IsTrue(part.Kind != SideKind.NeverbackRun && part.Kind != SideKind.SandglassGround, of);
                        int i = part.Flipped ? part.Right - x : x - part.X;
                        Assert.IsTrue(part.Kind != SideKind.FrozenFall || i < 24, of + ", on the Ringing field");
                    }
                }
                // As many as there is room for: some stand in the level strip before the Meadow too.
                Assert.IsTrue(trees.Any(tree => side.InwardsOf(tree.Spot.X) >= 200), side.Of);
            }
        }

        private static IEnumerable<int> DrawnTrees(Side side) => side.Layout.Parts.SelectMany(part =>
            (part.Kind == SideKind.FirWood ? new[] { 2, 7, 12, 20, 25 } : part.Kind == SideKind.FrozenLake ? new[] { 16 }
                : part.Kind == SideKind.SandglassGround ? new[] { 6, 15 } : part.Kind == SideKind.StoneShelf ? new[] { 1, 14 } : new int[0])
            .Select(i => part.Flipped ? part.Right - i : part.X + i));

        [Test]
        public void ADrawnTreeStandsUnlessAWayDownTookItsPlace()
        {
            foreach (Side side in Sides)
                foreach (int x in DrawnTrees(side))
                    Assert.AreEqual(!side.Made.Plan.Entrances.Any(entrance => entrance.HasColumn(x)), side.Trees.Any(tree => tree.Spot.X == x),
                        $"{side.Of}: column {x}");
        }

        [Test]
        public void NoCactusStandsNearAHook()
        {
            foreach (Side side in Sides.Where(side => !side.IsWhitewood))
                foreach (Find hook in side.All(FindKind.Hook))
                    foreach (Find cactus in side.All(FindKind.Cactus))
                        for (int up = 0; up < cactus.Size; up++)
                        {
                            int across = hook.Spot.X - cactus.Spot.X, over = hook.Spot.Y - cactus.Spot.Y - up;
                            Assert.Greater(across * across + over * over, 9, $"{side.Of}: {cactus}, {hook}");
                        }
        }

        [Test]
        public void HerbsAreFourApartAndHalfOfThemNearTheMeadow()
        {
            foreach (Side side in Sides)
            {
                int[] at = side.Herbs.Select(herb => side.InwardsOf(herb.Spot.X)).ToArray();
                for (int i = 1; i < at.Length; i++)
                    Assert.GreaterOrEqual(at[i] - at[i - 1], 4, side.Of);
                Assert.IsTrue(at.All(x => x >= 14 && x <= 207), side.Of);
                int nearer = at.Count(x => x >= 105);
                Assert.GreaterOrEqual(nearer, at.Length - nearer, side.Of);
                Assert.LessOrEqual(nearer, at.Length - nearer + 4, side.Of);
            }
        }

        [Test]
        public void OneWalksToEachHerbAndEachFootAndHome()
        {
            foreach (Side side in Sides.Where(side => side.Made.Plan.Seed <= 20))
            {
                Walk walk = new Walker(side.Made.World, side.Made.Plan.Finds).From(side.Made.Plan.Start, digs: false);
                foreach (Find it in side.Herbs.Concat(side.Trees))
                    Assert.IsTrue(Enumerable.Range(-1, 3).Any(across => new[] { 0, 1 }.Any(down =>
                        walk.ReachesAndReturns(new Spot(it.Spot.X + across, it.Spot.Y - down)))), $"{side.Of}: {it}");
            }
        }

        [Test]
        public void TheCheckMissesThem([Values(FindKind.Fir, FindKind.Palm, FindKind.Cactus, FindKind.FrostMint, FindKind.Saltwort)] FindKind kind)
        {
            MadeWorld made = WorldMaker.Make(3, WorldRecipe.Larger);
            Assert.IsEmpty(WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Larger));
            made.Plan.Finds.RemoveAll(find => find.Kind == kind);
            Assert.IsTrue(WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Larger).Any(line => line.StartsWith("C03:", StringComparison.Ordinal)
                && line.Contains($"0 of {kind}")));
        }
    }
}
