using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The Whitewood and the Singing Dunes of a Small World, with the ways at 386, the ice hall and the tomb: slice 5 of
    /// docs/sandbox/ticket-small-ground.md. Columns are those of the World that is not turned round.
    /// </summary>
    public sealed class SmallSidesTests
    {
        private const int Flat = 420, WayFloor = 386;

        // A World and its Plan, with or without the checks.
        internal sealed class Ground
        {
            public World World;
            public WorldPlan Plan;
            public bool IsTurned => Plan.Small.Mirrored;
            public string Of => $"seed {Plan.Seed}, attempt {Plan.Attempt}, turned {IsTurned}";
            public int ColumnOf(int x) => IsTurned ? 1999 - x : x;
            public Spot SpotOf(int x, int y) => new Spot(ColumnOf(x), y);
            public Block At(int x, int y) => World[SpotOf(x, y)];
            public IReadOnlyList<SideLayout> Sides => SmallLayouts.Of(Plan.Seed, Plan.Attempt, Plan.Small).Sides;
            // What a chamber puts in its floor and its roof is not the land's.
            public bool IsAtAChamber(Spot spot) => Plan.Chambers.Exists(chamber => !chamber.IsGreatPlace && chamber.Inside.Around(1, 6).Contains(spot));
            public Area Place(string name) => Plan.Small.Places.Single(place => place.Name == name).Bounds;
        }

        private sealed class Side
        {
            public bool IsWhitewood;
            // Its whole band, those columns of it where no border wanders, and those that no piece stands in.
            public (int From, int To) Band, Core, Level;
            public BlockKind Soil => IsWhitewood ? BlockKind.FrozenSoil : BlockKind.Sandstone;
            public BlockKind Top => IsWhitewood ? BlockKind.Snow : BlockKind.Sand;
            public WallKind Wall => IsWhitewood ? WallKind.FrozenSoil : WallKind.Sandstone;
            public (int Least, int Most) Deep => IsWhitewood ? (3, 6) : (2, 8);
            public bool Counts(BlockKind kind) => kind == Soil || kind == Top || kind == (IsWhitewood ? BlockKind.Ice : BlockKind.PackedSand);
        }

        private static readonly Side[] Lands =
        {
            new Side { IsWhitewood = true, Band = (462, 681), Core = (462, 673), Level = (462, 495) },
            new Side { Band = (1108, 1347), Core = (1116, 1347), Level = (1294, 1347) }
        };

        private static bool IsAPlant(Find find) => find.Kind == FindKind.Tree || find.Kind >= FindKind.Fir;

        private Ground[] whole;
        private static List<Ground> ten;

        [OneTimeSetUp]
        public void OneOfEachSide() =>
            whole = new[] { false, true }.Select(mirror => SmallMeadowTests.Make(1, mirror)).Select(made => new Ground { World = made.World, Plan = made.Plan }).ToArray();

        // Ten seeds, each other one turned round. Without the checks, which take the most time.
        internal static List<Ground> Ten => ten ??= Enumerable.Range(1, 10).Select(seed => Run((ulong)seed, seed % 2 == 0)).ToList();

        internal static Ground Run(ulong seed, bool mirror, Action<SmallPlan> change = null)
        {
            (World world, WorldPlan plan) = SmallMeadowTests.Run(seed, mirror, change);
            return new Ground { World = world, Plan = plan };
        }

        [Test]
        public void EachLandHasItsOwnGroundDownToAWavyLineAndNotBeyond()
        {
            foreach (Ground made in whole)
                foreach (Side side in Lands)
                {
                    string of = $"{made.Of}, {side.Soil}";
                    var rows = new List<int>();
                    int natural = 0, counting = 0, stone = 0;
                    for (int x = side.Core.From; x <= side.Core.To; x++)
                    {
                        int first = 280;
                        for (; first <= Flat && made.At(x, first).Wall != side.Wall; first++)
                            Assert.IsTrue(!side.Counts(made.At(x, first).Kind) || made.IsAtAChamber(made.SpotOf(x, first)), $"{of}: {x}, {first}");
                        Assert.That(first, Is.InRange(293, 300), $"{of}: column {x}");
                        if (rows.Count > 0)
                            Assert.LessOrEqual(Math.Abs(first - rows.Last()), 1, $"{of}: column {x}");
                        rows.Add(first);
                        // The lowest piece begins at 407.
                        for (int y = first; y < 407; y++)
                        {
                            Block block = made.At(x, y);
                            Assert.AreEqual(side.Wall, block.Wall, $"{of}: behind {x}, {y}");
                            if (!Slopes.IsNatural(block.Kind) || made.IsAtAChamber(made.SpotOf(x, y)))
                                continue;
                            natural++;
                            counting += side.Counts(block.Kind) ? 1 : 0;
                            stone += block.Kind == BlockKind.Stone ? 1 : 0;
                            Assert.IsTrue(block.Kind != side.Top && (side.Counts(block.Kind) || block.Kind == BlockKind.Stone), $"{of}: {block.Kind} at {x}, {y}");
                        }
                    }
                    Assert.Greater(rows.Distinct().Count(), 3, of);
                    Assert.GreaterOrEqual(counting * 5, natural * 4, of);
                    Assert.Greater(stone, 200, of);
                    // The next land begins in the next column, and past the border to the Meadow all is over after eight.
                    int outside = side.IsWhitewood ? 461 : 1348;
                    int[] meadow = side.IsWhitewood ? new[] { 690, 691, 692, 693 } : new[] { 1096, 1097, 1098, 1099 };
                    foreach (int x in meadow.Append(outside))
                        for (int y = 280; y <= Flat; y++)
                            Assert.IsFalse(side.Counts(made.At(x, y).Kind) && !made.IsAtAChamber(made.SpotOf(x, y)) || made.At(x, y).Wall == side.Wall, $"{of}: {x}, {y}");
                    // On the grass it is where the sheet says.
                    int last = side.IsWhitewood ? 681 : 1108;
                    Assert.IsTrue(side.Counts(made.At(last, Flat).Kind), of);
                    Assert.AreEqual(BlockKind.MeadowSoil, made.At(last + (side.IsWhitewood ? 1 : -1), Flat).Kind, of);
                }
        }

        [Test]
        public void WhereNoPieceStandsItIsLevelAndNothingGrows()
        {
            foreach (Ground made in whole)
                foreach (Side side in Lands)
                {
                    var depths = new HashSet<int>();
                    for (int x = side.Level.From; x <= side.Level.To; x++)
                    {
                        string of = $"{made.Of}: column {x}";
                        Assert.AreEqual(Flat, made.Plan.Surface[made.ColumnOf(x)], of);
                        for (int y = Flat + 1; y <= Flat + 47; y++)
                            Assert.AreEqual(default(Block), made.At(x, y), $"{of}, row {y}");
                        int deep = 0;
                        while (made.At(x, Flat - deep).Kind == side.Top)
                            deep++;
                        Assert.That(deep, Is.InRange(side.Deep.Least, side.Deep.Most), of);
                        depths.Add(deep);
                        Assert.IsFalse(made.Plan.Finds.Any(find => find.Kind != FindKind.ScrapHeap && find.Spot.X == made.ColumnOf(x) && find.Spot.Y > 401), of);
                    }
                    Assert.Greater(depths.Count, 2, made.Of);
                }
        }

        [Test]
        public void ThePiecesStandAsDrawnInEveryOrderOfTenSeeds()
        {
            var seen = new HashSet<(SideKind, bool)>();
            var orders = new HashSet<string>();
            foreach (Ground made in Ten)
                foreach (SideLayout side in made.Sides)
                {
                    Assert.AreEqual((side.Land == SideLand.SingingDunes) != made.IsTurned, side.IsEast, made.Of);
                    orders.Add(string.Join(" ", side.Parts.Select(part => part.Kind)));
                    foreach (SidePart part in side.Parts)
                    {
                        seen.Add((part.Kind, part.Flipped));
                        SidePiecesTests.Drawing drawing = SidePiecesTests.Drawings[SidePiecesTests.NameOf(part)];
                        BlockKind top = side.Land == SideLand.Whitewood ? BlockKind.Snow : BlockKind.Sand;
                        for (int i = 0; i < part.Width; i++)
                        {
                            int x = part.Flipped ? part.Right - i : part.X + i;
                            string of = $"{made.Of}: {part}, column {i}";
                            Assert.AreEqual(Flat + drawing.Surface[i], made.Plan.Surface[x], of);
                            bool isWayDown = made.Plan.Entrances.Any(entrance => entrance.HasColumn(x));
                            bool isBesideOne = made.Plan.Entrances.Any(entrance => entrance.Around(1).HasColumn(x));
                            for (int rise = drawing.Low; rise <= drawing.High; rise++)
                            {
                                if (rise <= 0 && isWayDown)
                                    continue;
                                char letter = drawing.At(i, rise);
                                BlockKind wanted = SidePiecesTests.Letters.TryGetValue(letter, out BlockKind kind) ? kind : BlockKind.None;
                                if (wanted == BlockKind.Sand && isBesideOne)
                                    wanted = BlockKind.Sandstone;
                                var spot = new Spot(x, Flat + rise);
                                Block block = made.World[spot];
                                if (block.Kind != wanted || (block.Shape == BlockShape.Platform) != (letter == '-'))
                                    Assert.Fail($"{of}: {block.Kind}, {block.Shape} at {rise}, drawn as {letter}");
                                if (SidePiecesTests.Things.TryGetValue(letter, out FindKind thing)
                                    && !made.Plan.Finds.Any(find => find.Kind == thing && find.Spot == spot))
                                    Assert.Fail($"{of}: no {thing} at {rise}");
                            }
                            // Under it neither snow nor sand.
                            for (int y = Flat + drawing.Low - 1; y > 300; y--)
                                Assert.IsTrue(made.World[new Spot(x, y)].Kind != top || made.IsAtAChamber(new Spot(x, y)), $"{of}, row {y}");
                        }
                    }
                }
            Assert.AreEqual(20, seen.Count, "each piece both ways round");
            Assert.Greater(orders.Count, 12);
        }

        [Test]
        public void TheHallAndTheTombStandAsDrawn()
        {
            var hallTurns = new HashSet<bool>();
            foreach (Ground made in Ten.Concat(whole))
                foreach (bool isHall in new[] { true, false })
                {
                    Area box = made.Place(isHall ? "ice_hall" : "tucked_in_tomb_stamp");
                    GreatPlacesTests.Drawing drawing = GreatPlacesTests.DrawingOf(isHall ? "hall" : "tomb");
                    Assert.AreEqual((drawing.Width, drawing.Rows.Length, WayFloor + drawing.Low), (box.Width, box.Height, box.Y));

                    string Wrong(bool isFlipped)
                    {
                        for (int row = drawing.Low; row <= drawing.High; row++)
                            for (int i = 0; i < drawing.Width; i++)
                            {
                                var spot = new Spot(isFlipped ? box.Right - i : box.X + i, WayFloor + row);
                                char letter = drawing.Rows[drawing.High - row][i];
                                Block block = made.World[spot];
                                BlockKind wanted = GreatPlacesTests.Letters.TryGetValue(letter, out BlockKind kind) ? kind : BlockKind.None;
                                if (block.Kind != wanted || (block.Shape == BlockShape.Platform) != (letter == '-')
                                    || block.Wall != (isHall ? WallKind.FrozenSoil : WallKind.Sandstone))
                                    return $"{block.Kind}, {block.Shape}, {block.Wall} at {spot}, drawn as {letter}";
                                Find[] there = made.Plan.Finds.Where(find => find.Spot == spot).ToArray();
                                bool isThing = GreatPlacesTests.Things.TryGetValue(letter, out FindKind thing);
                                if (isThing ? there.Length != 1 || there[0].Kind != thing : there.Length != 0)
                                    return $"{string.Join(", ", there)} at {spot}, drawn as {letter}";
                            }
                        return null;
                    }

                    // The tomb is drawn for the springs beside it. Which way round the hall is, the seed says.
                    string plain = Wrong(made.IsTurned), other = Wrong(!made.IsTurned);
                    Assert.IsTrue(plain == null || isHall && other == null, $"{made.Of}, {(isHall ? "hall" : "tomb")}: {plain}");
                    if (isHall)
                        hallTurns.Add(plain == null);
                    Chamber chamber = made.Plan.Chambers.Single(one => one.Kind == (isHall ? ChamberKind.IceHall : ChamberKind.Tomb));
                    Assert.AreEqual(WayFloor + 1, chamber.Floor, made.Of);
                    Assert.AreEqual(made.IsTurned ? isHall ? 30 : 13 : isHall ? 10 : 27, chamber.Slot, made.Of);
                }
            Assert.AreEqual(2, hallTurns.Count);
        }

        [Test]
        public void FromEachShaftOneWalksThroughTheHallOrPastTheTombAndBack()
        {
            foreach (Ground made in Ten.Concat(whole))
                foreach ((string name, string land, int from, int to) in new[] { ("upper_ice_way", "whitewood", 480, 681), ("upper_dunes_way", "dunes", 1108, 1343) })
                {
                    Area way = made.Place(name);
                    SmallPlace[] shafts = made.Plan.Small.Places.Where(place => place.Name.StartsWith(land + "_shaft_")
                        && place.Bounds.Y < WayFloor && place.Bounds.Top > WayFloor).ToArray();
                    Assert.AreEqual(2, shafts.Length, made.Of);
                    foreach (SmallPlace shaft in shafts)
                    {
                        var at = new Spot(shaft.Bounds.X + 1, WayFloor + 1);
                        Assert.AreEqual(BlockShape.Platform, made.World[new Spot(at.X, WayFloor)].Shape, $"{made.Of}: {shaft}");
                        foreach (int end in new[] { from, to })
                            Assert.IsTrue(WorldCheck.OnFoot(made.World, way, at, made.SpotOf(end, WayFloor + 1)), $"{made.Of}: from {shaft} to {end}");
                    }
                    // Its floor is the Block at 386, and the ground beside its ends is whole.
                    foreach (int end in new[] { from, to })
                    {
                        Assert.IsTrue(MeadowBurrowsTests.IsWhole(made.World, made.SpotOf(end, WayFloor)), $"{made.Of}: under {end}");
                        Assert.IsTrue(MeadowBurrowsTests.IsWhole(made.World, made.SpotOf(end, WayFloor + 4)), $"{made.Of}: over {end}");
                        // Towards the Meadow it goes on into the City.
                        Assert.AreEqual(end == 480 || end == 1343, MeadowBurrowsTests.IsWhole(made.World, made.SpotOf(end == from ? end - 1 : end + 1, WayFloor + 1)), $"{made.Of}: beside {end}");
                    }
                }
        }

        [Test]
        public void EachLandIsThatLandFromTheStreetUpAndTheMeadowFromItsBurrows()
        {
            foreach (Ground made in whole)
            {
                var objects = new WorldObjects(made.World);
                foreach ((LandKind land, int from, int to, int lowest, int needed) in new[]
                {
                    (LandKind.Whitewood, 494, 649, 351, 330), (LandKind.SingingDunes, 1140, 1315, 351, 330), (LandKind.LongMeadow, 714, 1075, 411, 220)
                })
                {
                    int asked = 0;
                    for (int x = from; x <= to; x++)
                        for (int y = lowest; y < 468; y++)
                        {
                            Spot spot = made.SpotOf(x, y);
                            if (!Walker.IsStanding(made.World, spot) || land == LandKind.LongMeadow && made.Plan.Belfry.Contains(spot))
                                continue;
                            asked++;
                            bool holds = LandTable.Real.Holds(made.World, objects, spot, land, out int count);
                            Assert.IsTrue(holds && (count >= needed || land == LandKind.LongMeadow && y > Flat), $"{made.Of}: {land} at {spot}, {count}");
                        }
                    Assert.Greater(asked, 400, $"{made.Of}: {land}");
                }
            }
        }

        [Test]
        public void BothLandsAreGrownOverAndNothingGrowsInAPlaceOfThePlan()
        {
            foreach (Ground made in Ten.Concat(whole))
            {
                int Count(FindKind kind) => made.Plan.Finds.Count(find => find.Kind == kind);
                Assert.That(Count(FindKind.Fir), Is.InRange(12, 40), made.Of);
                Assert.That(Count(FindKind.Cactus), Is.InRange(8, 40), made.Of);
                Assert.AreEqual(2, Count(FindKind.Palm), made.Of);
                Assert.That(Count(FindKind.FrostMint), Is.InRange(16, 20), made.Of);
                Assert.That(Count(FindKind.Saltwort), Is.InRange(16, 20), made.Of);
                foreach (Find plant in made.Plan.Finds.Where(IsAPlant))
                {
                    var stands = new Area(plant.Spot.X, plant.Spot.Y, 1, Math.Max(1, plant.Size));
                    SmallPlace inside = made.Plan.Small.Places.FirstOrDefault(place => SmallPlan.Share(place.Bounds, stands));
                    Assert.IsNull(inside, $"{made.Of}: {plant}");
                }
            }
        }

        // No place of today's table lies where something would grow. One of a later step may.
        [Test]
        public void ANewPlaceOfThePlanIsKeptFreeOfPlants()
        {
            var kept = new[] { new Area(540, Flat + 1, 90, 12), new Area(1150, Flat + 1, 90, 12) };
            Ground before = Run(1, false), after = Run(1, false, small => typeof(SmallPlan).GetProperty(nameof(SmallPlan.Places)).SetValue(small,
                small.Places.Concat(kept.Select((area, i) => new SmallPlace(SmallKind.Footprint, $"new_{i}", area, SmallSide.Both))).ToArray()));
            foreach (Area area in kept)
            {
                bool Grows(Ground made) => made.Plan.Finds.Any(find => IsAPlant(find) && area.Contains(find.Spot));
                Assert.IsTrue(Grows(before), area.ToString());
                Assert.IsFalse(Grows(after), area.ToString());
            }
        }

        [Test]
        public void MobsHaveRoomInAllThreeLands()
        {
            foreach (Ground made in Ten.Concat(whole))
            {
                foreach ((int from, int to, int least) in new[] { (496, 681, 3), (693, 1096, 1), (1108, 1293, 5) })
                    Assert.GreaterOrEqual(made.Plan.MobStretches.Count(stretch => stretch.X >= Math.Min(made.ColumnOf(from), made.ColumnOf(to))
                        && stretch.Right <= Math.Max(made.ColumnOf(from), made.ColumnOf(to))), least, $"{made.Of}: {from} to {to}");
                foreach (Area stretch in made.Plan.MobStretches)
                {
                    Assert.That(stretch.Width, Is.InRange(12, 20), $"{made.Of}: {stretch}");
                    for (int x = stretch.X; x <= stretch.Right; x++)
                        Assert.IsTrue(made.Plan.Surface[x] == stretch.Y && !made.Plan.Entrances.Any(entrance => entrance.HasColumn(x)), $"{made.Of}: {stretch}, column {x}");
                }
            }
        }

        // Of snow or sand, but of the wrong one, too deep down, or not there.
        [TestCase(1300, 418, BlockKind.Snow, "S3 shared_water_1")]
        [TestCase(1330, 419, BlockKind.None, "S3 shared_water_2")]
        [TestCase(470, 420, BlockKind.MeadowSoil, "S3 snowy_approach")]
        [TestCase(591, 401, BlockKind.Snow, "S3 rare_1")]
        [TestCase(591, 401, BlockKind.Sandstone, "S3 rare_1")]
        [TestCase(485, 388, BlockKind.Stone, "S1 upper_ice_way")]
        [TestCase(485, 389, BlockKind.Stone, "S4 upper_ice_way")]
        [TestCase(485, 390, BlockKind.Snow, "S4 upper_ice_way")]
        [TestCase(1343, 387, BlockKind.Stone, "S1 upper_dunes_way")]
        // In the doors of both, where the way goes through.
        [TestCase(530, 387, BlockKind.Ice, "C67")]
        [TestCase(1310, 387, BlockKind.Sandstone, "C67")]
        [TestCase(1330, 390, BlockKind.None, "C67")]
        public void TheCheckNamesWhatIsWrongInASideLand(int x, int y, BlockKind kind, string check)
        {
            foreach (Ground made in whole)
            {
                WallKind wall = made.At(x, y).Wall;
                AssertFails(made, new[] { (made.SpotOf(x, y), new Block(kind, wall: wall)) }, check);
            }
        }

        [TestCase(BlockKind.FrozenSoil)]
        [TestCase(BlockKind.Stone)]
        public void AWallOfAnotherLandBehindAReservedPlaceIsWrong(BlockKind kind)
        {
            foreach (Ground made in whole)
                AssertFails(made, new[] { (made.SpotOf(591, 401), new Block(kind, wall: WallKind.Stone)) }, "S3 rare_1");
        }

        [Test]
        public void AChestThatIsMissingInTheTombFailsC67()
        {
            Area tomb = whole[0].Place("tucked_in_tomb_stamp");
            List<Find> finds = whole[0].Plan.Finds;
            int at = finds.FindIndex(find => find.Kind == FindKind.Chest && tomb.Contains(find.Spot));
            Find chest = finds[at];
            finds.RemoveAt(at);
            try
            {
                AssertFails(whole[0], Array.Empty<(Spot, Block)>(), "C67");
            }
            finally
            {
                finds.Insert(at, chest);
            }
        }

        [TestCase(580, 640)]
        [TestCase(1160, 1220)]
        public void ALandWithoutItsGroundFailsC66(int from, int to)
        {
            Ground made = whole[0];
            var changes = new List<(Spot, Block)>();
            for (int x = from; x <= to; x++)
                for (int y = 404; y <= 440; y++)
                    if (Lands.Any(side => side.Counts(made.At(x, y).Kind)))
                        changes.Add((new Spot(x, y), new Block(BlockKind.Stone, made.At(x, y).Shape, made.At(x, y).Wall)));
            Assert.Greater(changes.Count, 330);
            AssertFails(made, changes, "C66");
        }

        // What is seen from the street, 16 rows up and down. From row 415 up nobody sees it.
        [TestCase(520, 620)]
        [TestCase(1180, 1280)]
        public void AStreetWithoutTheGroundOfItsLandFailsC66(int from, int to)
        {
            foreach (Ground made in whole)
            {
                var changes = new List<(Spot, Block)>();
                for (int x = from; x <= to; x++)
                    for (int y = 335; y <= 367; y++)
                        if (Lands.Any(side => side.Counts(made.At(x, y).Kind)))
                            changes.Add((made.SpotOf(x, y), new Block(BlockKind.Stone, made.At(x, y).Shape, made.At(x, y).Wall)));
                Assert.Greater(changes.Count, 330, made.Of);
                AssertFails(made, changes, "C66");
            }
        }

        private static void AssertFails(Ground made, IReadOnlyList<(Spot Spot, Block Block)> changes, string check)
        {
            Block[] before = changes.Select(change => made.World[change.Spot]).ToArray();
            try
            {
                foreach ((Spot spot, Block block) in changes)
                    made.World[spot] = block;
                IReadOnlyList<string> errors = WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Small);
                Assert.IsTrue(errors.Any(error => error.StartsWith(check)), $"{made.Of}: {check} is missing in: {string.Join("\n", errors)}");
            }
            finally
            {
                for (int i = 0; i < changes.Count; i++)
                    made.World[changes[i].Spot] = before[i];
            }
        }
    }
}
