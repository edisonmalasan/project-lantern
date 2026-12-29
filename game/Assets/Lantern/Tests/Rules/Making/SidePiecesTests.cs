using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The pieces of the Whitewood and the Singing Dunes stand as docs/sandbox/ticket-side-drawings.md draws them, which is
    /// read here from the sheet itself: slices 2 and 3 of ticket-lands-places.md.
    /// </summary>
    public sealed class SidePiecesTests
    {
        private const int Seeds = 40, Flat = 190;

        // One drawing of the sheet, its highest row first.
        internal sealed class Drawing
        {
            public string[] Rows;
            public int Low;
            public int[] Surface;
            public int High => Low + Rows.Length - 1;
            public char At(int i, int rise) => Rows[High - rise][i];
        }

        internal static readonly Dictionary<char, BlockKind> Letters = new Dictionary<char, BlockKind>
        {
            ['n'] = BlockKind.Snow, ['z'] = BlockKind.FrozenSoil, ['I'] = BlockKind.Ice, ['j'] = BlockKind.ClearIce, ['a'] = BlockKind.Sand,
            ['A'] = BlockKind.PackedSand, ['u'] = BlockKind.Sandstone, ['U'] = BlockKind.CutSandstone, ['#'] = BlockKind.Stone,
            ['w'] = BlockKind.HouseTimber, ['-'] = BlockKind.HouseTimber, ['t'] = BlockKind.Timber, ['E'] = BlockKind.Frame
        };

        internal static readonly Dictionary<char, FindKind> Things = new Dictionary<char, FindKind>
        {
            ['o'] = FindKind.Hook, ['p'] = FindKind.Pot, ['c'] = FindKind.Chest, ['H'] = FindKind.ScrapHeap
        };

        private static Dictionary<string, Drawing> drawings;

        internal static Dictionary<string, Drawing> Drawings
        {
            get
            {
                if (drawings != null)
                    return drawings;
                var found = new Dictionary<string, Drawing>();
                foreach (Match match in Regex.Matches(Sheets.Read("docs/sandbox/ticket-side-drawings.md"),
                    "```side name=([a-z]+) width=[0-9]+ low=(-?[0-9]+)[^\n]*\n([^`]*)```\\s*Surface, column 0 first: `([^`]*)`"))
                    found.Add(match.Groups[1].Value, new Drawing
                    {
                        Low = int.Parse(match.Groups[2].Value), Rows = match.Groups[3].Value.Trim().Split('\n'),
                        Surface = match.Groups[4].Value.Split(' ').Select(int.Parse).ToArray()
                    });
                Assert.AreEqual(14, found.Count);
                return drawings = found;
            }
        }

        internal static string NameOf(SidePart part) => part.Kind switch
        {
            SideKind.WhiteStair => "stair",
            SideKind.FrozenFall => "fall",
            SideKind.FrozenLake => "lake",
            SideKind.FirWood => "firs",
            SideKind.NeverbackRun => "run",
            SideKind.SandglassGround => "sandglass",
            SideKind.LeaningTower => "tower",
            SideKind.Ribs => "ribs",
            SideKind.StoneShelf => "shelf",
            _ => part.Form switch
            {
                SideForm.SnowField => "field",
                SideForm.Drifts => "drifts",
                SideForm.Crevasse => "crevasse",
                SideForm.Ruin => "ruin",
                _ => "hare"
            }
        };

        // A piece of a World, with its columns as they are drawn.
        private sealed class Piece
        {
            public MadeWorld Made;
            public SideLand Land;
            public SidePart Part;
            public Drawing Drawn;

            public string Of => $"seed {Made.Plan.Seed}: {Part}";
            // Nothing is strewn there: the grounds of bosses and what one climbs.
            public bool IsBare => Part.Kind == SideKind.WhiteStair || Part.Kind == SideKind.FrozenFall || Part.Kind == SideKind.NeverbackRun
                || Part.Kind == SideKind.SandglassGround;

            public Spot SpotOf(int i, int rise) => new Spot(Part.Flipped ? Part.Right - i : Part.X + i, Flat + rise);
            public Block At(int i, int rise) => Made.World[SpotOf(i, rise)];
            // From row 177 up, where nothing of the chambers is.
            public Find[] Finds => Made.Plan.Finds.Where(find => find.Spot.X >= Part.X && find.Spot.X <= Part.Right && find.Spot.Y >= 177).ToArray();
        }

        private static List<Piece> pieces;
        private static readonly Dictionary<ulong, Walk> Walks = new Dictionary<ulong, Walk>();

        // Made once for all the tests.
        private static List<Piece> Pieces
        {
            get
            {
                if (pieces != null)
                    return pieces;
                var all = new List<Piece>();
                for (int seed = 1; seed <= Seeds; seed++)
                {
                    MadeWorld made = MeadowGroundTests.Make(seed);
                    Assert.IsNotNull(made.World, $"seed {seed}: {string.Join("; ", made.Failures)}");
                    foreach (SideLayout side in SideLayout.Draw(made.Plan.Seed, made.Plan.Attempt))
                        all.AddRange(side.Parts.Select(part => new Piece { Made = made, Land = side.Land, Part = part, Drawn = Drawings[NameOf(part)] }));
                }
                return pieces = all;
            }
        }

        private static Walk WalkOf(MadeWorld made)
        {
            if (!Walks.TryGetValue(made.Plan.Seed, out Walk walk))
                Walks[made.Plan.Seed] = walk = new Walker(made.World, made.Plan.Finds).From(made.Plan.Start, digs: false);
            return walk;
        }

        private static bool IsAtHand(MadeWorld made, Spot spot) => Enumerable.Range(-1, 3)
            .Any(across => new[] { 0, 1 }.Any(down => WalkOf(made).ReachesAndReturns(new Spot(spot.X + across, spot.Y - down))));

        [Test]
        public void FortySeedsHaveEveryPieceAndEveryFormBothWaysRound()
        {
            Assert.AreEqual(2 * 14, Pieces.Select(piece => (piece.Part.Kind, piece.Part.Form, piece.Part.Flipped)).Distinct().Count());
        }

        [Test]
        public void EveryBlockIsAsDrawn()
        {
            foreach (Piece piece in Pieces)
                for (int i = 0; i < piece.Part.Width; i++)
                {
                    int x = piece.SpotOf(i, 0).X;
                    bool isWayDown = piece.Made.Plan.Entrances.Any(entrance => entrance.HasColumn(x));
                    bool isBesideOne = piece.Made.Plan.Entrances.Any(entrance => entrance.Around(1).HasColumn(x));
                    for (int rise = piece.Drawn.Low; rise <= piece.Drawn.High; rise++)
                    {
                        // A way down goes through the ground at its ends.
                        if (rise <= 0 && isWayDown)
                            continue;
                        char letter = piece.Drawn.At(i, rise);
                        BlockKind wanted = Letters.TryGetValue(letter, out BlockKind kind) ? kind : BlockKind.None;
                        // No sand is the wall of one.
                        if (wanted == BlockKind.Sand && isBesideOne)
                            wanted = BlockKind.Sandstone;
                        Block block = piece.At(i, rise);
                        if (block.Kind != wanted || (block.Shape == BlockShape.Platform) != (letter == '-'))
                            Assert.Fail($"{piece.Of}: {block.Kind}, {block.Shape} at {i}, {rise}, drawn as {letter}");
                    }
                }
        }

        [Test]
        public void TheGroundIsAsHighAsTheSheetSays()
        {
            foreach (Piece piece in Pieces)
                CollectionAssert.AreEqual(piece.Drawn.Surface,
                    Enumerable.Range(0, piece.Part.Width).Select(i => piece.Made.Plan.Surface[piece.SpotOf(i, 0).X] - Flat).ToArray(), piece.Of);
        }

        [Test]
        public void MobsHaveRoomInBothLandsOnLevelGroundUnderOpenSkyAndNotOverAWayDown()
        {
            foreach (var land in Pieces.GroupBy(piece => (piece.Made, piece.Land)))
            {
                WorldPlan plan = land.Key.Made.Plan;
                string of = $"seed {plan.Seed}, {land.Key.Land}";
                Dictionary<int, char[]> above = land.SelectMany(piece => Enumerable.Range(0, piece.Part.Width).Select(i => (piece.SpotOf(i, 0).X,
                        Over: Enumerable.Range(piece.Drawn.Surface[i] + 1, piece.Drawn.High - piece.Drawn.Surface[i]).Select(rise => piece.Drawn.At(i, rise)).ToArray())))
                    .ToDictionary(column => column.X, column => column.Over);
                Area[] stretches = plan.MobStretches.Where(stretch => above.ContainsKey(stretch.X)).ToArray();
                // Neverback's run has room for five, the field beside the fall for three.
                Assert.GreaterOrEqual(stretches.Length, land.Key.Land == SideLand.SingingDunes ? 5 : 3, of);
                foreach (Area stretch in stretches)
                {
                    Assert.That(stretch.Width, Is.InRange(12, 20), $"{of}: {stretch}");
                    for (int x = stretch.X; x <= stretch.Right; x++)
                    {
                        Assert.AreEqual(stretch.Y, plan.Surface[x], $"{of}: {stretch}, column {x}");
                        Assert.IsTrue(above.ContainsKey(x) && above[x].All(letter => ".!o".Contains(letter)), $"{of}: {stretch}, column {x}");
                        Assert.IsFalse(plan.Entrances.Any(entrance => entrance.HasColumn(x)), $"{of}: {stretch}, column {x}");
                    }
                }
            }
        }

        [Test]
        public void WhatIsDrawnInItIsThereAndNothingElseButHeapsAndWhatGrows()
        {
            var withMoreHeaps = new HashSet<SideKind>();
            foreach (Piece piece in Pieces)
            {
                Find[] there = piece.Finds;
                var drawn = new HashSet<Spot>();
                for (int i = 0; i < piece.Part.Width; i++)
                    for (int rise = piece.Drawn.Low; rise <= piece.Drawn.High; rise++)
                        if (Things.TryGetValue(piece.Drawn.At(i, rise), out FindKind kind))
                        {
                            Spot spot = piece.SpotOf(i, rise);
                            Assert.IsTrue(there.Any(find => find.Kind == kind && find.Spot == spot), $"{piece.Of}: no {kind} at {i}, {rise}");
                            drawn.Add(spot);
                        }
                foreach (Find find in there.Where(find => find.Kind < FindKind.Fir && !drawn.Contains(find.Spot)))
                {
                    Assert.IsTrue(find.Kind == FindKind.ScrapHeap && !piece.IsBare, $"{piece.Of}: {find}");
                    withMoreHeaps.Add(piece.Part.Kind);
                    // Under the open sky.
                    for (int y = find.Spot.Y; y <= Flat + piece.Drawn.High; y++)
                        Assert.AreEqual(BlockKind.None, piece.Made.World[new Spot(find.Spot.X, y)].Kind, $"{piece.Of}: {find}");
                }
            }
            CollectionAssert.IsSubsetOf(new[] { SideKind.FrozenLake, SideKind.FirWood, SideKind.Stretch, SideKind.Ribs }, withMoreHeaps);
        }

        [Test]
        public void TheWallBehindIsTheLandsBelowGroundAndAHousesInsideOne()
        {
            foreach (Piece piece in Pieces)
            {
                WallKind own = piece.Land == SideLand.Whitewood ? WallKind.FrozenSoil : WallKind.Sandstone;
                WallKind Wall(int i, int rise) => piece.At(i, rise).Wall;
                for (int i = 0; i < piece.Part.Width; i++)
                    for (int rise = piece.Drawn.Low; rise <= piece.Drawn.Surface[i]; rise++)
                        Assert.AreEqual(own, Wall(i, rise), $"{piece.Of}: {i}, {rise}");
                if (piece.Part.Kind == SideKind.WhiteStair)
                {
                    // The hut, at its doorway too, and nothing beside or over it.
                    Assert.AreEqual((WallKind.Stone, WallKind.Stone, WallKind.Stone), (Wall(14, 33), Wall(17, 35), Wall(21, 34)), piece.Of);
                    Assert.AreEqual((WallKind.None, WallKind.None, WallKind.None), (Wall(13, 33), Wall(22, 35), Wall(17, 39)), piece.Of);
                }
                else if (piece.Part.Kind == SideKind.LeaningTower)
                {
                    Assert.AreEqual((own, own, own), (Wall(5, 1), Wall(8, 5), Wall(14, 27)), piece.Of);
                    Assert.AreEqual((WallKind.None, WallKind.None, WallKind.None), (Wall(3, 1), Wall(14, 5), Wall(5, 27)), piece.Of);
                }
                else if (piece.Part.Form == SideForm.Ruin)
                    Assert.AreEqual((WallKind.Stone, WallKind.None), (Wall(7, 2), Wall(3, 2)), piece.Of);
                else
                    for (int i = 0; i < piece.Part.Width; i++)
                        for (int rise = piece.Drawn.Surface[i] + 1; rise <= piece.Drawn.High; rise++)
                            Assert.AreEqual(WallKind.None, Wall(i, rise), $"{piece.Of}: {i}, {rise}");
            }
        }

        [Test]
        public void OneWalksOutOverAllOfItAndHomeWithoutDigging()
        {
            foreach (MadeWorld made in Pieces.Select(piece => piece.Made).Distinct())
                foreach (int edge in new[] { 2, 797 })
                    Assert.IsTrue(WalkOf(made).ReachesAndReturns(new Spot(edge, Flat + 1)), $"seed {made.Plan.Seed}: to column {edge}");
            // Up into the hut and to the top of the tower too.
            foreach (Piece piece in Pieces)
                foreach (Find chest in piece.Finds.Where(find => find.Kind == FindKind.Chest))
                    Assert.IsTrue(IsAtHand(piece.Made, chest.Spot), $"{piece.Of}: {chest}");
        }

        [Test]
        public void ThePotInTheTowersNicheIsForTwoWhoHangOneFromTheOther()
        {
            foreach (Piece piece in Pieces.Where(piece => piece.Part.Kind == SideKind.LeaningTower))
            {
                Spot pot = piece.SpotOf(22, 13), hook = piece.SpotOf(21, 24);
                Assert.IsTrue(piece.Finds.Any(find => find.Kind == FindKind.Pot && find.Spot == pot), piece.Of);
                Assert.IsFalse(IsAtHand(piece.Made, pot), piece.Of);
                Assert.IsTrue(piece.Finds.Any(find => find.Kind == FindKind.Hook && find.Spot == hook), piece.Of);
                // Open air from the hook down to the niche.
                for (int i = 20; i <= 22; i++)
                    for (int rise = 13; rise <= 24; rise++)
                        Assert.AreEqual(BlockKind.None, piece.At(i, rise).Kind, $"{piece.Of}: {i}, {rise}");
            }
        }

        // Snow and sand are only as deep as the piece draws them: under it the land's ground begins.
        [Test]
        public void UnderAPieceLiesNeitherSnowNorSand()
        {
            foreach (Piece piece in Pieces)
                for (int i = 0; i < piece.Part.Width; i++)
                    // Down to the roofs of the highest chambers.
                    for (int y = Flat + piece.Drawn.Low - 1; y > 176; y--)
                    {
                        BlockKind kind = piece.Made.World[new Spot(piece.SpotOf(i, 0).X, y)].Kind;
                        Assert.IsTrue(kind != BlockKind.Snow && kind != BlockKind.Sand, $"{piece.Of}: {kind} at {i}, row {y}");
                    }
        }

        // The arches of the Ribs and the Ringing Wood stand there: a tree would grow through them.
        [Test]
        public void NothingGrowsIntoAPicture()
        {
            foreach (Piece piece in Pieces)
                foreach (Find find in piece.Finds.Where(find => find.Kind >= FindKind.Fir))
                {
                    int i = Enumerable.Range(0, piece.Part.Width).Single(column => piece.SpotOf(column, 0).X == find.Spot.X);
                    for (int rise = find.Spot.Y - Flat; rise < find.Spot.Y - Flat + Math.Max(1, find.Size) && rise <= piece.Drawn.High; rise++)
                        Assert.AreNotEqual('!', piece.Drawn.At(i, rise), $"{piece.Of}: {find} at {i}, {rise}");
                }
        }

        [Test]
        public void APotUnderABlockPassesC05OnlyIfThatIsClearIceAndOneGetsToIt()
        {
            // Never one that another test looks at: it is broken.
            MadeWorld made = WorldMaker.Make(1, WorldRecipe.Larger);
            SidePart ribs = SideLayout.Draw(made.Plan.Seed, made.Plan.Attempt).SelectMany(side => side.Parts).Single(part => part.Kind == SideKind.Ribs);
            var pot = new Spot(ribs.Flipped ? ribs.Right - 4 : ribs.X + 4, Flat + 1);
            Assert.IsTrue(made.Plan.Finds.Any(find => find.Kind == FindKind.Pot && find.Spot == pot));
            // A heap over it, 5 wide and 2 high, which one can climb. Nothing else may be in it.
            made.Plan.Finds.RemoveAll(find => find.Spot != pot && Math.Abs(find.Spot.X - pot.X) <= 2 && find.Spot.Y <= pot.Y + 2 && find.Spot.Y >= pot.Y);
            void Lay(int from, int to, BlockKind kind)
            {
                for (int x = pot.X - 2; x <= pot.X + 2; x++)
                    for (int y = from; y <= to; y++)
                        if (new Spot(x, y) != pot)
                            made.World[new Spot(x, y)] = new Block(kind);
            }
            string[] Failures() => WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Larger)
                .Where(line => line.StartsWith("C05:", StringComparison.Ordinal)).ToArray();

            Lay(pot.Y, pot.Y + 1, BlockKind.ClearIce);
            CollectionAssert.IsEmpty(Failures(), "it lies under clear ice");
            Lay(pot.Y, pot.Y + 1, BlockKind.CutSandstone);
            Assert.IsNotEmpty(Failures(), "it lies under sandstone");
            Lay(pot.Y, pot.Y + 1, BlockKind.ClearIce);
            Lay(pot.Y + 2, pot.Y + 2, BlockKind.CutSandstone);
            Assert.IsNotEmpty(Failures(), "nobody gets to the ice");
        }

        [Test]
        public void AnyOtherPotThatNobodyReachesFailsC05()
        {
            // Never one that another test looks at: it is broken.
            MadeWorld made = WorldMaker.Make(1, WorldRecipe.Larger);
            SidePart ribs = SideLayout.Draw(made.Plan.Seed, made.Plan.Attempt).SelectMany(side => side.Parts).Single(part => part.Kind == SideKind.Ribs);
            var pot = new Spot(ribs.X + 4, Flat + 1);
            if (ribs.Flipped)
                pot = new Spot(ribs.Right - 4, Flat + 1);
            Assert.IsTrue(made.Plan.Finds.Any(find => find.Kind == FindKind.Pot && find.Spot == pot));
            for (int x = pot.X - 2; x <= pot.X + 2; x++)
                for (int y = pot.Y; y <= pot.Y + 2; y++)
                    if (new Spot(x, y) != pot)
                        made.World[new Spot(x, y)] = new Block(BlockKind.CutSandstone);
            Assert.IsTrue(WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Larger).Any(line => line.StartsWith("C05:", StringComparison.Ordinal)));
        }

        [Test]
        public void ThePotUnderTheFallIsSeenAndNotReached()
        {
            foreach (Piece piece in Pieces.Where(piece => piece.Part.Kind == SideKind.FrozenFall))
            {
                Spot pot = piece.SpotOf(11, -2);
                Assert.IsTrue(piece.Finds.Any(find => find.Kind == FindKind.Pot && find.Spot == pot), piece.Of);
                Assert.IsFalse(IsAtHand(piece.Made, pot), piece.Of);
                Assert.IsTrue(WalkOf(piece.Made).ReachesAndReturns(piece.SpotOf(11, 1)), piece.Of);
                // Clear ice all round, which nobody digs.
                for (int i = 9; i <= 13; i++)
                    for (int rise = -3; rise <= 0; rise++)
                        if (i == 9 || i == 13 || rise == -3 || rise == 0)
                            Assert.AreEqual(BlockKind.ClearIce, piece.At(i, rise).Kind, $"{piece.Of}: {i}, {rise}");
            }
        }
    }
}
