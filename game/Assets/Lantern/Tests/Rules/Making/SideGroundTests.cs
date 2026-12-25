using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The ground of the Whitewood and the Singing Dunes, slice 2b-3 of docs/sandbox/ticket-lands-maker.md: as if both lay to
    /// the west. Column 207 is the last of theirs, 208 the first of the middle.
    /// </summary>
    public sealed class SideGroundTests
    {
        private const int Seeds = 24, Flat = 190;

        private sealed class Side
        {
            public MadeWorld Made;
            public bool IsEast, IsWhitewood;
            public string Of;

            public int ColumnOf(int x) => IsEast ? 799 - x : x;
            public Spot SpotOf(int x, int y) => new Spot(ColumnOf(x), y);
            public Block At(int x, int y) => Made.World[SpotOf(x, y)];
            public bool IsReserved(int x, int y) => Made.Plan.Reserved.Any(area => area.Contains(SpotOf(x, y)));

            // What a kind of chamber puts in it, in its floor and in its ceiling: ChamberKindsTests.
            public bool IsOfAChamber(int x, int y) => Made.Plan.Chambers.Any(chamber =>
                chamber.Kind != ChamberKind.None && chamber.Inside.Around(0, 3).Contains(SpotOf(x, y)));

            // GreatPlacesTests knows what those are made of.
            public bool IsOfAGreatPlace(int x, int y) => Made.Plan.Chambers.Any(chamber => chamber.IsGreatPlace
                && (chamber.Kind == ChamberKind.IceHall ? chamber.Inside.Around(2) : new Area(chamber.Inside.X, chamber.Floor - 2, 40, 16)).Contains(SpotOf(x, y)));

            public BlockKind Ground => IsWhitewood ? BlockKind.FrozenSoil : BlockKind.Sandstone;
            public BlockKind Top => IsWhitewood ? BlockKind.Snow : BlockKind.Sand;
            public WallKind Wall => IsWhitewood ? WallKind.FrozenSoil : WallKind.Sandstone;
            public bool Counts(BlockKind kind) => kind == Ground || kind == Top || kind == (IsWhitewood ? BlockKind.Ice : BlockKind.PackedSand);
        }

        private static List<Side> sides;

        // Made once for all the tests.
        private static List<Side> Sides
        {
            get
            {
                if (sides != null)
                    return sides;
                sides = new List<Side>();
                for (int seed = 1; seed <= Seeds; seed++)
                {
                    MadeWorld made = WorldMaker.Make((ulong)seed, WorldRecipe.Larger);
                    CollectionAssert.IsEmpty(made.Failures, $"seed {seed}");
                    foreach (SideLayout layout in SideLayout.Draw((ulong)seed))
                        sides.Add(new Side
                        {
                            Made = made, IsEast = layout.IsEast, IsWhitewood = layout.Land == SideLand.Whitewood, Of = $"seed {seed}, {layout.Land}"
                        });
                }
                return sides;
            }
        }

        [Test]
        public void EachSideIsOneLandAndTheSeedDrawsWhich()
        {
            foreach (Side side in Sides)
            {
                var objects = WorldObjects.Of(side.Made.World, side.Made.Plan);
                LandKind land = side.IsWhitewood ? LandKind.Whitewood : LandKind.SingingDunes;
                foreach (Spot spot in new[] { side.SpotOf(40, Flat + 1), side.SpotOf(100, Flat + 1), side.SpotOf(175, Flat + 1), side.SpotOf(100, 148) })
                    Assert.AreEqual(new LandHere(land), LandTable.Real.At(side.Made.World, objects, spot), $"{side.Of}: {spot}");
            }
            Assert.That(Sides.Count(side => side.IsWhitewood && side.IsEast), Is.InRange(Seeds / 4, Seeds * 3 / 4));
        }

        [Test]
        public void SnowAndSandLieOnTheirGroundAsDeepAsTheSheetSays()
        {
            var all = new HashSet<int>();
            foreach (Side side in Sides)
            {
                var depths = new HashSet<int>();
                // From 14 to 199 a piece stands, whose drawing says how deep: SidePiecesTests.
                for (int x = 2; x <= 13; x++)
                {
                    if (side.Made.Plan.Ways.Any(way => way.Space.Around(1).HasColumn(side.ColumnOf(x)) && way.Space.Top >= 175)
                        // Ore may lie in it too.
                        || Enumerable.Range(176, 15).Any(y => side.At(x, y).Kind == BlockKind.BrassOre))
                        continue;
                    int deep = 0;
                    while (side.At(x, Flat - deep).Kind == side.Top)
                        deep++;
                    depths.Add(deep);
                    for (int y = Flat - deep; y >= 176; y--)
                        Assert.AreNotEqual(side.Top, side.At(x, y).Kind, $"{side.Of}: {x}, {y}");
                }
                Assert.That(depths.Min(), Is.GreaterThanOrEqualTo(side.IsWhitewood ? 3 : 2), side.Of);
                Assert.That(depths.Max(), Is.LessThanOrEqualTo(side.IsWhitewood ? 6 : 8), side.Of);
                all.UnionWith(depths);
            }
            Assert.Greater(all.Count, 5);
        }

        [Test]
        public void FourInFiveCountForTheLandAndTheRestIsStoneAndOre()
        {
            foreach (Side side in Sides)
            {
                int natural = 0, counting = 0, stone = 0, ice = 0;
                for (int x = 2; x <= 199; x++)
                    for (int y = 117; y <= Flat; y++)
                    {
                        BlockKind kind = side.At(x, y).Kind;
                        if (!Slopes.IsNatural(kind) || side.IsReserved(x, y) || side.IsOfAGreatPlace(x, y))
                            continue;
                        natural++;
                        counting += side.Counts(kind) ? 1 : 0;
                        stone += kind == BlockKind.Stone ? 1 : 0;
                        ice += kind == BlockKind.Ice ? 1 : 0;
                        Assert.IsTrue(side.Counts(kind) || kind == BlockKind.Stone || kind == BlockKind.BrassOre, $"{side.Of}: {kind} at {x}, {y}");
                    }
                Assert.GreaterOrEqual(counting * 5, natural * 4, $"{side.Of}: {counting} of {natural}");
                Assert.Greater(stone * 30, natural, $"{side.Of}: {stone} stone of {natural}");
                Assert.AreEqual(side.IsWhitewood, ice * 40 > natural, $"{side.Of}: {ice} ice of {natural}");
            }
        }

        // The wall shows a border best: no patch and no ore is in it.
        [Test]
        public void ABorderWandersByOneARowAndNoFurtherThanEight()
        {
            var seen = new HashSet<int>();
            foreach (Side side in Sides)
            {
                int before = 0;
                for (int y = Flat; y >= 117; y--)
                {
                    int x = 230;
                    while (side.At(x, y).Wall != side.Wall)
                        x--;
                    // Something handmade keeps its own wall, also where the border runs through it.
                    if (Enumerable.Range(196, 24).Any(near => side.IsReserved(near, y) || side.IsOfAGreatPlace(near, y) || side.Made.World[side.SpotOf(near, y)].Kind == BlockKind.None && y >= 177))
                    {
                        before = int.MaxValue;
                        continue;
                    }
                    int reach = x - 207;
                    Assert.That(reach, Is.InRange(-8, 8), $"{side.Of}: row {y}");
                    if (y == Flat)
                        Assert.AreEqual(0, reach, $"{side.Of}: on the grass");
                    else if (before != int.MaxValue)
                        Assert.LessOrEqual(Math.Abs(reach - before), 1, $"{side.Of}: row {y}");
                    before = reach;
                    seen.Add(reach);
                    // Past the border nothing of the land, and before it nothing of the Meadow.
                    for (int past = x + 1; past <= 230; past++)
                        if (!side.IsOfAChamber(past, y))
                            Assert.IsFalse(side.Counts(side.At(past, y).Kind), $"{side.Of}: {past}, {y}");
                    for (int inside = 190; inside <= Math.Min(x, 207); inside++)
                        Assert.AreNotEqual(BlockKind.MeadowSoil, side.At(inside, y).Kind, $"{side.Of}: {inside}, {y}");
                    if (y >= 177)
                        for (int past = x + 1; past < 208; past++)
                            CollectionAssert.Contains(new[] { BlockKind.MeadowSoil, BlockKind.BrassOre }, side.At(past, y).Kind, $"{side.Of}: {past}, {y}");
                }
            }
            Assert.Greater(seen.Count, 10);
        }

        [Test]
        public void AgainstTheCavernsTheBorderWandersToo()
        {
            foreach (Side side in Sides)
            {
                var rows = new List<int>();
                for (int x = 2; x <= 190; x++)
                {
                    int y = 100;
                    while (side.At(x, y).Wall != side.Wall)
                    {
                        Assert.IsFalse(side.Counts(side.At(x, y).Kind), $"{side.Of}: {x}, {y}");
                        y++;
                    }
                    Assert.That(y, Is.InRange(108, 116), $"{side.Of}: column {x}");
                    if (rows.Count > 0)
                        Assert.LessOrEqual(Math.Abs(y - rows.Last()), 1, $"{side.Of}: column {x}");
                    rows.Add(y);
                }
                Assert.Greater(rows.Distinct().Count(), 3, side.Of);
            }
        }

        [Test]
        public void NothingThatFallsRestsOnAirOrLiesAtAWay()
        {
            foreach (Side side in Sides.Where(side => !side.IsWhitewood))
            {
                World world = side.Made.World;
                var beside = new HashSet<Spot>();
                foreach (Way way in side.Made.Plan.Ways)
                {
                    Area space = way.Space.Around(1);
                    for (int x = space.X; x <= space.Right; x++)
                        for (int y = space.Y; y <= space.Top; y++)
                            beside.Add(new Spot(x, y));
                }
                for (int x = 0; x < world.Width; x++)
                    for (int y = 1; y < world.Height; y++)
                        if (world[new Spot(x, y)].Kind == BlockKind.Sand)
                        {
                            Assert.IsTrue(MeadowBurrowsTests.IsWhole(world, new Spot(x, y - 1)), $"{side.Of}: {x}, {y}");
                            Assert.IsFalse(beside.Contains(new Spot(x, y)), $"{side.Of}: {x}, {y} is at a way");
                        }
            }
        }

        [Test]
        public void WhatStandsOnTheMeadowsGrassKeepsItsSoil()
        {
            foreach (Side side in Sides)
                foreach (Find find in side.Made.Plan.Finds)
                    if (find.Kind == FindKind.Tree || find.Kind == FindKind.Glowbud)
                        Assert.AreEqual(BlockKind.MeadowSoil, side.Made.World[new Spot(find.Spot.X, find.Spot.Y - 1)].Kind, $"{side.Of}: {find}");
        }
    }
}
