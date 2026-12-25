using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// What stands in the Long Meadow: the pond green, the mill, the dead tree, the cottages, the crooked house and the plot
    /// of the stall. Slice 3 of docs/sandbox/ticket-meadow.md, whose drawings are read from the sheets.
    /// </summary>
    public sealed class MeadowPlacesTests
    {
        private const int Flat = 190, From = 208, To = 591, Down = 177;

        // Each with its highest row first.
        private static string[] Mill => Drawing("docs/sandbox/ticket-meadow.md", "....wwwwww....");
        private static string[] DeadTree => Drawing("docs/sandbox/ticket-meadow.md", "!........!");
        private static string[] CrookedHouse => Drawing("docs/sandbox/first-world-maker.md", "```nobody-home", skip: 1);

        private static string[] Drawing(string path, string from, int skip = 0)
        {
            string[] rows = Sheets.Read(path).Split('\n').SkipWhile(line => line != from).Skip(skip)
                .TakeWhile(line => !line.StartsWith("```")).ToArray();
            Assert.IsNotEmpty(rows, $"There is no drawing at {from}.");
            return rows;
        }

        // One World and where its parts are.
        private sealed class Made
        {
            public readonly World World;
            public readonly WorldPlan Plan;
            public readonly IReadOnlyList<MeadowPart> Parts;
            public readonly WorldObjects Objects;
            public readonly Walk Walk;
            private readonly string of;

            public Made(int seed)
            {
                MadeWorld made = MeadowGroundTests.Make(seed);
                World = made.World;
                Plan = made.Plan;
                Parts = MeadowGroundTests.LayoutOf(Plan).Parts;
                // Throws if two things stand in one Spot.
                Objects = WorldObjects.Of(World, Plan);
                Walk = new Walker(World, Plan.Finds).From(Plan.Start, digs: false);
                of = $"seed {seed}";
            }

            public MeadowPart Only(MeadowKind kind) => Parts.Single(part => part.Kind == kind);

            public string At(MeadowPart part, int i, int row) => $"{of}: {part}, column {i}, row {row}";

            public Spot SpotOf(MeadowPart part, int i, int row) => new Spot(MeadowGroundTests.ColumnOf(part, i), row);

            public bool HasFree(Spot spot) => World[spot].Kind == BlockKind.None && Objects[spot] == null;

            // Somebody can stand beside it and has come there, and can go home, without digging.
            public bool IsAtHand(Spot spot) => Enumerable.Range(-1, 3)
                .Any(across => new[] { 0, -1 }.Any(down => Walk.ReachesAndReturns(new Spot(spot.X + across, spot.Y + down))));
        }

        [Test]
        public void ThePlacesOfSeedsOneToAHundredStandAsDrawn()
        {
            string[] mill = Mill, tree = DeadTree, house = CrookedHouse;
            for (int seed = 1; seed <= 100; seed++)
            {
                var made = new Made(seed);
                CheckDrawing(made, made.Only(MeadowKind.MillHill), 8, Flat + 7, mill, 2, 11);
                CheckDrawing(made, made.Only(MeadowKind.DarkWood), 10, Flat + 1, tree, 1, 0);
                CheckDrawing(made, made.Only(MeadowKind.CrookedHouse), 4, Flat - 1, house, 0, 19);
                CheckDarkWood(made);
                CheckPond(made);
                CheckCottages(made);
                CheckStallPlot(made);
                CheckCrookedDoors(made);
                CheckSignposts(made);
                CheckFinds(made, $"seed {seed}");
            }
        }

        // Cell for cell. from: the part's own column where the drawing begins. The columns wallLeft to wallRight have a back
        // wall, but in a row of walls and roof only what lies between them.
        private static void CheckDrawing(Made made, MeadowPart part, int from, int lowest, string[] rows, int wallLeft, int wallRight)
        {
            for (int down = 0; down < rows.Length; down++)
            {
                string row = rows[down];
                int left = row.Contains('w') ? row.IndexOf('w') : wallLeft, right = row.Contains('w') ? row.LastIndexOf('w') : wallRight;
                for (int i = 0; i < row.Length; i++)
                {
                    int up = lowest + rows.Length - 1 - down;
                    Spot spot = made.SpotOf(part, from + i, up);
                    string at = made.At(part, from + i, up);
                    Block block = made.World[spot];
                    BlockKind kind = row[i] == '=' ? BlockKind.Frame : row[i] == 'w' || row[i] == '-' ? BlockKind.HouseTimber : BlockKind.None;
                    Assert.AreEqual(kind, block.Kind, at);
                    Assert.AreEqual(row[i] == '-' ? BlockShape.Platform : BlockShape.Full, block.Shape, at);
                    Assert.AreEqual(i >= left && i <= right ? WallKind.Stone : WallKind.None, block.Wall, at);
                    ObjectKind? there = row[i] == 'o' ? ObjectKind.Hook : row[i] == 'p' ? ObjectKind.Pot : (ObjectKind?)null;
                    Assert.AreEqual(there, made.Objects[spot]?.Kind, at);
                }
            }
        }

        private static void CheckDarkWood(Made made)
        {
            MeadowPart wood = made.Only(MeadowKind.DarkWood);
            int[] trees = Enumerable.Range(0, wood.Width)
                .Where(i => made.Objects[made.SpotOf(wood, i, Flat + 1)]?.Kind == ObjectKind.Tree).ToArray();
            string of = made.At(wood, 0, 0);
            Assert.GreaterOrEqual(trees.Length, 6, of);
            Assert.IsFalse(trees.Any(i => i >= 8 && i <= 21), of);
            Assert.IsTrue(trees.Any(i => i < 8) && trees.Any(i => i > 21), of);
            for (int i = 1; i < trees.Length; i++)
                Assert.GreaterOrEqual(trees[i] - trees[i - 1], 2, $"{of}: two trees side by side");
            foreach (int i in trees)
                Assert.That(made.Objects[made.SpotOf(wood, i, Flat + 1)].Height, Is.InRange(6, 8), made.At(wood, i, Flat + 1));
        }

        // The piece from the outer end: a free column, the plot of 8, a free column, the green of 48, two of grass.
        private static void CheckPond(Made made)
        {
            const int Plot = 1, Green = 10, Wide = 48;
            MeadowPart pond = made.Only(MeadowKind.Pond);
            for (int i = 0; i < pond.Width; i++)
            {
                int green = i - Green, x = MeadowGroundTests.ColumnOf(pond, i);
                bool isGreen = green >= 0 && green < Wide, isWall = green == 0 || green == Wide - 1, isBed = green >= 1 && green <= 14;
                for (int row = Down; row <= Flat + 18; row++)
                {
                    var spot = new Spot(x, row);
                    string at = made.At(pond, i, row);
                    Block block = made.World[spot];
                    // The low walls, and in the bed the step out of it.
                    BlockKind kind = isWall && (row == Flat + 1 || row == Flat + 2) ? BlockKind.Brick
                        : green == 1 && row == Flat ? BlockKind.Timber
                        : row > Flat || isBed && row > Flat - 3 ? BlockKind.None
                        // Eight rows of soil without one stone, then rock.
                        : isGreen && row <= Flat - 8 ? BlockKind.Stone
                        : BlockKind.MeadowSoil;
                    Assert.AreEqual(kind, block.Kind, at);
                    Assert.AreEqual(green == 1 && row == Flat ? BlockShape.Platform : BlockShape.Full, block.Shape, at);
                    // Two old lime trees, each a hook 6 above whoever stands on the grass.
                    bool isHook = (green == 6 || green == 42) && row == Flat + 7;
                    bool isPlot = i >= Plot && i < Plot + 8, isSign = (x == From || x == To) && row > Flat && row <= Flat + 2;
                    ObjectKind? there = isHook ? ObjectKind.Hook
                        // The whole plot is one object, as high as the cottage that comes there. His lamp stands beside it.
                        : isPlot && row > Flat && row <= Flat + 5 ? ObjectKind.EmptyPlot
                        : i == Plot + 8 && row == Flat + 1 ? ObjectKind.UnlitLamp
                        : isSign ? ObjectKind.Signpost : (ObjectKind?)null;
                    Assert.AreEqual(there, made.Objects[spot]?.Kind, at);
                    // Nobody digs or builds there.
                    if (isPlot && row >= Flat && row <= Flat + 5)
                        Assert.IsTrue(made.Objects.IsProtected(spot), at);
                }
                // Whoever is in the bed can walk out, to both sides.
                if (isBed)
                    Assert.IsTrue(made.Walk.ReachesAndReturns(new Spot(x, Flat - 2)), made.At(pond, i, Flat - 2));
                Assert.IsTrue(made.Plan.Reserved.Any(area => area.Contains(new Spot(x, Down)) && area.Contains(new Spot(x, Flat + 1))),
                    $"{made.At(pond, i, Down)}: nothing is cut there");
            }
            Assert.IsTrue(made.Walk.ReachesAndReturns(made.SpotOf(pond, Plot, Flat + 1)), made.At(pond, Plot, Flat + 1));
        }

        private static void CheckCottages(Made made)
        {
            MeadowPart[] gardens = made.Parts.Where(part => part.Form == MeadowForm.CottageGarden).ToArray();
            Assert.AreEqual(3, gardens.Length);
            Assert.AreEqual(3, made.Plan.Houses.Count, made.At(gardens[0], 0, 0));
            foreach (MeadowPart garden in gardens)
            {
                Area house = made.Plan.Houses.Single(one => one.X >= garden.X && one.X <= garden.Right);
                string of = made.At(garden, 0, 0);
                Assert.AreEqual((8, 6, Flat), (house.Width, house.Height, house.Y), of);
                Assert.IsTrue(house.X >= garden.X + 2 && house.Right <= garden.Right - 2, $"{of}: {house}");
                CollectionAssert.Contains(made.Plan.Reserved.Select(area => area.ToString()), house.ToString(), of);
                int beds = 0;
                for (int x = house.X; x <= house.Right; x++)
                    for (int y = Flat + 1; y <= house.Top; y++)
                    {
                        var spot = new Spot(x, y);
                        bool isSide = x == house.X || x == house.Right;
                        // A doorway 2 high in each side.
                        bool isWood = y == house.Top || isSide && y > Flat + 2;
                        Assert.AreEqual(isWood ? BlockKind.HouseTimber : BlockKind.None, made.World[spot].Kind, $"{of}: {spot}");
                        Assert.AreEqual(WallKind.Stone, made.World[spot].Wall, $"{of}: {spot}");
                        if (made.Objects[spot]?.Kind == ObjectKind.OldBed)
                            beds++;
                        else if (y > Flat + 1 || !(made.Objects[spot]?.Kind is ObjectKind.Pot or ObjectKind.ScrapHeap or ObjectKind.Chest))
                            Assert.IsNull(made.Objects[spot], $"{of}: {spot}");
                    }
                Assert.AreEqual(2, beds, of);
            }
        }

        // C25: 30 wide, flat, and nothing on it up to 14 rows.
        private static void CheckStallPlot(Made made)
        {
            MeadowPart plot = made.Only(MeadowKind.StallPlot);
            for (int i = 2; i < 32; i++)
            {
                Assert.AreEqual(BlockKind.MeadowSoil, made.World[made.SpotOf(plot, i, Flat)].Kind, made.At(plot, i, Flat));
                for (int row = Flat + 1; row <= 204; row++)
                    Assert.IsTrue(made.HasFree(made.SpotOf(plot, i, row)), made.At(plot, i, row));
                foreach (int row in new[] { Flat, 204 })
                    Assert.IsTrue(made.Plan.Reserved.Any(area => area.Contains(made.SpotOf(plot, i, row))), made.At(plot, i, row));
            }
        }

        // C62: in at one door and out at the other. The house stands across the whole way.
        private static void CheckCrookedDoors(Made made)
        {
            MeadowPart house = made.Only(MeadowKind.CrookedHouse);
            foreach (int i in new[] { 3, 4, 14, 23, 24 })
                Assert.IsTrue(made.Walk.ReachesAndReturns(made.SpotOf(house, i, Flat + 1)), made.At(house, i, Flat + 1));
        }

        // One in the outermost column at each border, and one walks past it.
        private static void CheckSignposts(Made made)
        {
            CollectionAssert.AreEquivalent(new[] { new Spot(From, Flat + 1), new Spot(To, Flat + 1) },
                made.Plan.Finds.Where(find => find.Kind == FindKind.Signpost).Select(find => find.Spot));
            foreach (int x in new[] { From - 1, From, From + 1, To - 1, To, To + 1 })
                Assert.IsTrue(made.Walk.ReachesAndReturns(new Spot(x, made.Plan.Surface[x] + 1)), made.At(made.Parts[0], x, Flat + 1));
        }

        private static void CheckFinds(Made made, string of)
        {
            foreach (Find find in made.Plan.Finds)
            {
                // Below are the pots of the City.
                if (find.Kind != FindKind.Pot && find.Kind != FindKind.Bed && find.Kind != FindKind.Tree || find.Spot.Y < Down)
                    continue;
                // The pieces of the side lands have pots too: SidePiecesTests.
                if (find.Kind == FindKind.Pot && (find.Spot.X < From || find.Spot.X > To))
                    continue;
                Assert.That(find.Spot.X, Is.InRange(From, To), $"{of}: {find}");
                Assert.IsTrue(made.IsAtHand(find.Spot), $"{of}: {find}");
            }
            Assert.AreEqual(6, made.Plan.Finds.Count(find => find.Kind == FindKind.Bed), of);
        }

        [Test]
        public void OneSwingsThroughEveryGroveAndThereIsTimberForFour()
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                var made = new Made(seed);
                MeadowPart[] groves = made.Parts.Where(part => part.Form == MeadowForm.OakGrove).ToArray();
                CollectionAssert.IsNotEmpty(groves, $"seed {seed}");
                foreach (MeadowPart grove in groves)
                    CheckGrove(made, grove);
                CheckTimber(made, $"seed {seed}");
            }
        }

        private static void CheckGrove(Made made, MeadowPart grove)
        {
            string of = made.At(grove, 0, 0);
            Spot[] hooks = made.Plan.Finds.Where(find => find.Kind == FindKind.Hook && find.Spot.Y > Flat && find.Spot.X >= grove.X && find.Spot.X <= grove.Right)
                .Select(find => find.Spot).OrderBy(spot => spot.X).ToArray();
            Assert.GreaterOrEqual(hooks.Length, 3, of);
            // As many as there is room for.
            Assert.Less(grove.Width - (hooks.Last().X - hooks.First().X), 10, of);
            foreach (Spot hook in hooks)
            {
                Assert.AreEqual(made.Plan.Surface[hook.X] + 7, hook.Y, $"{of}: {hook}");
                Assert.IsTrue(made.Walk.ReachesAndReturns(new Spot(hook.X, hook.Y - 6)), $"{of}: under {hook}");
                // Nothing is between the ground and the hook, so the thread takes it from there.
                for (int y = hook.Y - 6; y <= hook.Y; y++)
                    Assert.AreEqual(BlockKind.None, made.World[new Spot(hook.X, y)].Kind, $"{of}: under {hook}, row {y}");
                Assert.IsTrue(hook.X > grove.X && hook.X < grove.Right, $"{of}: {hook}");
            }
            for (int i = 1; i < hooks.Length; i++)
            {
                Spot left = hooks[i - 1], right = hooks[i];
                Assert.That(right.X - left.X, Is.InRange(7, 9), $"{of}: {left} and {right}");
                Assert.LessOrEqual(Math.Abs(right.Y - left.Y), 2, $"{of}: {left} and {right}");
                for (int x = left.X; x <= right.X; x++)
                    for (int y = Math.Min(left.Y, right.Y) - 2; y <= Math.Max(left.Y, right.Y); y++)
                        Assert.AreEqual(BlockKind.None, made.World[new Spot(x, y)].Kind, $"{of}: in the way at {x}, {y}");
            }
        }

        private static void CheckTimber(Made made, string of)
        {
            Find[] trees = made.Plan.Finds.Where(find => find.Kind == FindKind.Tree).OrderBy(tree => tree.Spot.X).ToArray();
            // C65, and what a new player finds without going far.
            Assert.GreaterOrEqual(trees.Sum(tree => tree.Size), 177, of);
            Assert.GreaterOrEqual(trees.Where(tree => Math.Abs(tree.Spot.X - 400) <= 40).Sum(tree => tree.Size), 24, of);
            MeadowPart wood = made.Only(MeadowKind.DarkWood);
            var closed = new HashSet<int>();
            foreach (MeadowPart part in made.Parts)
                if (part.Kind is MeadowKind.Pond or MeadowKind.WayDown or MeadowKind.Belfry)
                    closed.UnionWith(Enumerable.Range(part.X, part.Width));
                else if (part.Kind == MeadowKind.StallPlot)
                    closed.UnionWith(Enumerable.Range(2, 30).Select(i => MeadowGroundTests.ColumnOf(part, i)));
            foreach (Area house in made.Plan.Houses)
                closed.UnionWith(Enumerable.Range(house.X, house.Width));
            closed.UnionWith(Enumerable.Range(394, 13));
            for (int i = 0; i < trees.Length; i++)
            {
                Find tree = trees[i];
                string at = $"{of}: {tree}, {tree.Size} high";
                Assert.IsFalse(closed.Contains(tree.Spot.X), at);
                Assert.AreEqual(made.Plan.Surface[tree.Spot.X] + 1, tree.Spot.Y, at);
                Assert.GreaterOrEqual(tree.Spot.Y, Flat + 1, $"{at}: not in a stream or a ditch");
                Assert.AreEqual(BlockKind.MeadowSoil, made.World[new Spot(tree.Spot.X, tree.Spot.Y - 1)].Kind, at);
                for (int up = 0; up < tree.Size; up++)
                    Assert.AreEqual(BlockKind.None, made.World[new Spot(tree.Spot.X, tree.Spot.Y + up)].Kind, at);
                // Those of the dark wood have their own rule.
                bool isInWood = wood.X <= tree.Spot.X && tree.Spot.X <= wood.Right;
                if (!isInWood)
                    Assert.That(tree.Size, Is.InRange(5, 8), at);
                if (i > 0 && !(isInWood && trees[i - 1].Spot.X >= wood.X))
                    Assert.GreaterOrEqual(tree.Spot.X - trees[i - 1].Spot.X, 3, at);
                Assert.IsFalse(made.Plan.Finds.Any(find => find.Kind == FindKind.Hook && find.Spot.Y == Flat + 7
                    && Math.Abs(find.Spot.X - tree.Spot.X) < 2 && !(find.Spot.X >= wood.X && find.Spot.X <= wood.Right)), $"{at}: at the foot of an oak");
            }
        }

        [Test]
        public void ThePlacesAreMirroredToo()
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 40; seed++)
                foreach (MeadowPart part in MeadowGroundTests.LayoutOf(MeadowGroundTests.Make(seed).Plan).Parts)
                    if (part.Kind is MeadowKind.Pond or MeadowKind.MillHill or MeadowKind.DarkWood)
                        seen.Add($"{part.Kind} {part.Flipped}");
            Assert.AreEqual(6, seen.Count, string.Join(", ", seen));
        }

        [Test]
        public void NineteenOfTwentyWorldsAreMadeAtTheFirstAttempt()
        {
            int first = Enumerable.Range(1, 200).Count(seed => MeadowGroundTests.Make(seed).Plan?.Attempt == 0);
            Assert.GreaterOrEqual(first, 190);
        }
    }
}
