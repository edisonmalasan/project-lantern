using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The great places, the ordinary chambers at 190 and 304 and the lamp stands of a Small World: slice 6 of
    /// docs/sandbox/ticket-small-ground.md. Columns are those of the World that is not turned round.
    /// </summary>
    public sealed class SmallCavesTests
    {
        private const int Low = 190, High = 304;

        private static readonly ChamberKind[] Whitewood = { ChamberKind.IcicleHall, ChamberKind.FrozenStore, ChamberKind.SnowCellar, ChamberKind.Crevasse },
            Dunes = { ChamberKind.SandFunnel, ChamberKind.PaintedHall, ChamberKind.JarCellar, ChamberKind.WellShaft },
            City = { ChamberKind.Street, ChamberKind.PipeWorks, ChamberKind.Workshop, ChamberKind.StoreHouse, ChamberKind.PotRun, ChamberKind.ClockPit },
            Caverns = { ChamberKind.Dripstone, ChamberKind.DryLake, ChamberKind.OldMine, ChamberKind.GemGrotto, ChamberKind.TallShaft, ChamberKind.RubbleSlope };

        private SmallSidesTests.Ground[] whole;

        [OneTimeSetUp]
        public void OneOfEachSide() => whole = new[] { false, true }.Select(mirror => SmallMeadowTests.Make(1, mirror))
            .Select(made => new SmallSidesTests.Ground { World = made.World, Plan = made.Plan }).ToArray();

        private IEnumerable<SmallSidesTests.Ground> All => SmallSidesTests.Ten.Concat(whole);

        private static Chamber[] Ordinary(SmallSidesTests.Ground made) =>
            made.Plan.Chambers.Where(chamber => !chamber.IsGreatPlace && !chamber.IsSmallRoom && chamber.Floor < 380).ToArray();
        private static int SlotOf(SmallSidesTests.Ground made, Chamber chamber) => made.IsTurned ? 40 - chamber.Slot : chamber.Slot;
        private static Area Turned(Area area) => new Area(2000 - area.X - area.Width, area.Y, area.Width, area.Height);
        private static Area AreaOf(SmallSidesTests.Ground made, Area area) => made.IsTurned ? Turned(area) : area;

        // --- Which slots are free ---

        // Counted by a script of its own from docs/sandbox/maker/places.toml, before the code was written.
        private static readonly string[] Refused =
        {
            // Floor, size, and each slot with what is in the way. A star: the passage and not the chamber.
            "190 40 14 6 lampcap_cave_1 7 lampcap_cave_1 8 lampcap_cave_1 10 great_cave 11 great_cave 12 great_cave 14 old_mine_lift 15* old_mine_lift "
                + "16 great_pipe 17 great_pipe 24 trap_hour_weight 25 trap_hour_weight 27 cistern_tank 28 cistern_tank 31 lampcap_cave_2 32 lampcap_cave_2 "
                + "35 star_machine 36 star_machine 37 star_machine 38* star_machine 39* star_machine 40* star_machine",
            "190 20 8 7 lampcap_cave_1 10 great_cave 11 great_cave 12 great_cave 15* old_mine_lift 16 great_pipe 24 trap_hour_weight 25 trap_hour_weight "
                + "27 cistern_tank 28* cistern_tank 31 lampcap_cave_2 32 lampcap_cave_2 35 star_machine 36 star_machine 37* star_machine 38* star_machine "
                + "39* star_machine 40* star_machine",
            "304 40 14 0* library 1* library 2* library 3 library 4 library 14 trap_pin_organ_way_west 15 trap_pin_organ 16 trap_pin_organ_way_east "
                + "17 trap_pin_organ_way_east 18 trap_pin_organ_way_east 19 stitch_hall",
            "304 20 8 0* library 1* library 2* library 3 library 4 library 14 trap_pin_organ_way_west 15 trap_pin_organ 16 trap_pin_organ_way_east "
                + "17 trap_pin_organ_way_east 18 trap_pin_organ_way_east 19 stitch_hall"
        };

        [TestCaseSource(nameof(Refused))]
        public void EachSlotOfTheTableIsFreeOrSaysWhatIsInTheWay(string row)
        {
            string[] words = row.Split(' ');
            int floor = int.Parse(words[0]), width = int.Parse(words[1]), height = int.Parse(words[2]);
            var refused = new Dictionary<int, (string Name, bool IsPassage)>();
            for (int i = 3; i < words.Length; i += 2)
                refused.Add(int.Parse(words[i].TrimEnd('*')), (words[i + 1], words[i].EndsWith("*")));
            for (int slot = 0; slot < 41; slot++)
            {
                SmallChamber chamber = SmallChambers.At(SmallPlaces.All, slot, floor, width, height);
                Assert.AreEqual(new Area(16 + 48 * slot + (48 - width) / 2, floor + 1, width, height), chamber.Inside);
                bool isRefused = refused.TryGetValue(slot, out (string Name, bool IsPassage) why);
                Assert.AreEqual(isRefused ? why.Name : null, chamber.Skipped, $"slot {slot} at {floor}");
                if (isRefused)
                    Assert.AreEqual(!why.IsPassage, SmallPlan.Share(chamber.Inside.Around(1), SmallPlaces.All.Single(place => place.Name == why.Name).Bounds),
                        $"slot {slot} at {floor}: the chamber or its passage");
            }
        }

        [TestCase(20, High, 1100)]
        [TestCase(21, High, 1100)]
        [TestCase(12, High, 700)]
        [TestCase(11, High, 500)]
        [TestCase(0, Low, 300)]
        [TestCase(13, Low, 700)]
        public void ThePassageGoesAlongTheFloorToTheNearestShaftThatItReaches(int slot, int floor, int shaft)
        {
            SmallChamber chamber = SmallChambers.At(SmallPlaces.All, slot, floor, 30, 10);
            Area way = chamber.Passage.Value;
            Assert.AreEqual((floor + 1, 3), (way.Y, way.Height));
            Assert.AreEqual(shaft > chamber.Inside.X ? (chamber.Inside.Right + 1, shaft - 1) : (shaft + 4, chamber.Inside.X - 1), (way.X, way.Right));
        }

        [Test]
        public void WhereAShaftTouchesItThereIsNoPassage()
        {
            foreach (int slot in new[] { 5, 18, 22, 26, 30 })
            {
                SmallChamber chamber = SmallChambers.At(SmallPlaces.All, slot, Low, 40, 14);
                Assert.IsTrue(chamber.Skipped == null && chamber.Passage == null, chamber.ToString());
            }
            // One column between the two is a passage.
            Assert.AreEqual(new Area(299, Low + 1, 1, 3), SmallChambers.At(SmallPlaces.All, 5, Low, 38, 14).Passage);
        }

        private static SmallPlace Shaft(int x) => new SmallPlace(SmallKind.Road, $"shaft_{x}", new Area(x, 56, 4, 301), SmallSide.Top);
        private static SmallPlace Place(string name, int x, int y, int width = 1, int height = 1) =>
            new SmallPlace(SmallKind.Footprint, name, new Area(x, y, width, height), SmallSide.Both);
        private static IReadOnlyList<SmallChamber> Draw(params SmallPlace[] places) =>
            SmallChambers.Draw(places, new Chance(7, 0, 57), new Amount(20, 40), new Amount(8, 14));

        [Test]
        public void WhatWouldTouchAPlaceIsSkippedAndTheNextOneIsNotDrawnAnew()
        {
            SmallPlace[] shafts = { Shaft(300), Shaft(1700) };
            IReadOnlyList<SmallChamber> free = Draw(shafts);
            Assert.AreEqual(82, free.Count);
            Assert.IsTrue(free.All(chamber => chamber.Skipped == null));
            Assert.Greater(free.Select(chamber => (chamber.Inside.Width, chamber.Inside.Height)).Distinct().Count(), 40);

            Area ninth = free[9].Inside, tenth = free[10].Inside, eleventh = free[11].Inside;
            IReadOnlyList<SmallChamber> drawn = Draw(shafts.Concat(new[]
            {
                // One Spot beside a corner, one Spot over the roof, and one with a row or a column between.
                Place("corner", ninth.X - 1, ninth.Top + 1), Place("roof", tenth.X + 5, tenth.Top + 1),
                Place("far roof", eleventh.X + 5, eleventh.Top + 2), Place("far side", eleventh.X - 2, eleventh.Top),
                // Under the passage from slot 14 to the west, and over that of slot 30 to the east with a row between.
                Place("passage", 16 + 48 * 14 + 1, Low), Place("far passage", 16 + 48 * 31 + 1, Low + 5)
            }).ToArray());
            for (int i = 0; i < 82; i++)
            {
                Assert.AreEqual(free[i].Inside, drawn[i].Inside, $"{i}");
                string wanted = i == 9 ? "corner" : i == 10 ? "roof" : i >= 14 && i < 20 ? "passage" : null;
                // In the middle of the World the other shaft may be the nearer one.
                if (i > 18 && i < 23)
                    continue;
                Assert.AreEqual(wanted, drawn[i].Skipped, drawn[i].ToString());
            }
        }

        [Test]
        public void APassageEndsAtTheNextChamberThatIsBuiltAndNotAtASkippedOne()
        {
            SmallPlace shaft = Shaft(300);
            IReadOnlyList<SmallChamber> free = Draw(shaft);
            for (int i = 7; i < 41; i++)
                Assert.AreEqual(free[i - 1].Inside.Right + 1, free[i].Passage.Value.X, $"{i}");
            Assert.AreEqual(304, free[6].Passage.Value.X);
            // Those to the west of the shaft go east.
            Assert.AreEqual((free[2].Inside.Right + 1, free[3].Inside.X - 1), (free[2].Passage.Value.X, free[2].Passage.Value.Right));

            Area eighth = free[8].Inside;
            IReadOnlyList<SmallChamber> drawn = Draw(shaft, Place("roof", eighth.X + 5, eighth.Top + 1));
            Assert.AreEqual("roof", drawn[8].Skipped);
            Assert.AreEqual((free[7].Inside.Right + 1, free[9].Inside.X - 1), (drawn[9].Passage.Value.X, drawn[9].Passage.Value.Right));
        }

        // Slot 20: 976 to 1023. The near shaft is to the west.
        [TestCase(Low, false, null)]
        [TestCase(Low, true, "west")]
        [TestCase(High, false, null)]
        [TestCase(High, true, null)]
        public void OnlyTheUpperRowTriesTheOtherSide(int floor, bool isWestBlocked, string skipped)
        {
            var places = new List<SmallPlace> { Shaft(900), Shaft(1140), Shaft(1300) };
            if (isWestBlocked)
                places.Add(Place("west", 950, floor + 1));
            SmallChamber chamber = SmallChambers.At(places, 20, floor, 30, 10);
            Assert.AreEqual(skipped, chamber.Skipped);
            if (skipped != null)
                return;
            Area way = chamber.Passage.Value;
            Assert.AreEqual(isWestBlocked ? (chamber.Inside.Right + 1, 1139) : (904, chamber.Inside.X - 1), (way.X, way.Right));
            places.Add(Place("east", 1100, floor + 1));
            Assert.AreEqual(isWestBlocked ? "west" : null, SmallChambers.At(places, 20, floor, 30, 10).Skipped);
        }

        // --- In whole Worlds ---

        [Test]
        public void TheChambersStandWhereTheSeedDrewThem()
        {
            foreach (SmallSidesTests.Ground made in All)
            {
                var chance = new Chance(made.Plan.Seed, made.Plan.Attempt, 57);
                Chamber[] there = Ordinary(made);
                int built = 0;
                foreach (int floor in new[] { Low, High })
                    for (int slot = 0; slot < 41; slot++)
                    {
                        int width = chance.Range(20, 40), height = chance.Range(8, 14);
                        SmallChamber wanted = SmallChambers.At(SmallPlaces.All, slot, floor, width, height);
                        string of = $"{made.Of}: {wanted}";
                        // The Lamplighter's Room is SmallCityTests'.
                        if (made.Plan.Chambers.Any(one => one.IsSmallRoom && one.Floor == floor + 1 && SlotOf(made, one) == slot))
                            continue;
                        Chamber chamber = there.SingleOrDefault(one => one.Floor == floor + 1 && SlotOf(made, one) == slot);
                        Assert.AreEqual(wanted.Skipped == null, chamber != null, of);
                        if (chamber == null)
                            continue;
                        built++;
                        Assert.AreEqual(AreaOf(made, wanted.Inside), chamber.Inside, of);
                        // Its floor is the Block at 190 or 304, and its way begins where a player stands.
                        Assert.IsTrue(wanted.Passage == null || made.Plan.Ways.Any(way => !way.IsShaft && way.Space.Y == floor + 1 && way.Space.Height == 3
                            && AreaOf(made, way.Space) is Area space && (space.X == wanted.Inside.Right + 1 || space.Right == wanted.Inside.X - 1)), of);
                    }
                Assert.AreEqual(there.Length, built, made.Of);
                Assert.That(built, Is.InRange(47, 56), made.Of);
            }
        }

        [Test]
        public void EachKindIsInItsLandAndNoTwoBesideEachOtherAreAlike()
        {
            var seen = new HashSet<ChamberKind>();
            foreach (SmallSidesTests.Ground made in All)
            {
                Chamber[] there = Ordinary(made);
                foreach (Chamber chamber in there)
                {
                    int middle = made.ColumnOf(chamber.Middle);
                    string of = $"{made.Of}: {chamber.Kind} at {chamber.Inside}";
                    ChamberKind[] allowed = chamber.Floor == Low + 1 ? Caverns : middle >= 682 && middle <= 1107 ? City
                        : middle >= 462 && middle <= 681 ? Whitewood : middle >= 1108 && middle <= 1347 ? Dunes : Caverns;
                    CollectionAssert.Contains(allowed, chamber.Kind, of);
                    seen.Add(chamber.Kind);
                    foreach (Chamber other in there)
                        if (other.Floor == chamber.Floor && Math.Abs(other.Slot - chamber.Slot) == 1 || other.Slot == chamber.Slot && other.Floor != chamber.Floor)
                            Assert.AreNotEqual(chamber.Kind, other.Kind, $"{of} and {other.Inside}");
                }
                Assert.AreEqual(1, made.Plan.Chambers.Count(chamber => chamber.Kind == ChamberKind.PotRun), made.Of);
            }
            Assert.Greater(seen.Count, 17, string.Join(", ", seen));
        }

        [Test]
        public void TheDeepPlacesStandAsDrawnWithTheirWaysIn()
        {
            var turns = new HashSet<(string, bool)>();
            foreach (SmallSidesTests.Ground made in All)
                foreach ((string name, string sheet, ChamberKind kind, int feet, string way) in new[]
                {
                    ("great_cave", "cave", ChamberKind.GreatCave, 141, null), ("old_mine", "mine", ChamberKind.MineGallery, 141, "old_mine_lift"),
                    ("mother_lode", "lode", ChamberKind.MotherLode, 89, "mother_lode_shaft")
                })
                {
                    Area box = made.Place(name);
                    GreatPlacesTests.Drawing drawing = GreatPlacesTests.DrawingOf(sheet);
                    Assert.AreEqual((drawing.Width, drawing.Rows.Length, feet - 1 + drawing.Low), (box.Width, box.Height, box.Y));
                    Area? wayIn = way == null ? (Area?)null : made.Place(way);

                    string Wrong(bool isFlipped)
                    {
                        for (int row = drawing.Low; row <= drawing.High; row++)
                            for (int i = 0; i < drawing.Width; i++)
                            {
                                var spot = new Spot(isFlipped ? box.Right - i : box.X + i, feet - 1 + row);
                                if (wayIn is Area cut && cut.HasColumn(spot.X) && row > 0)
                                    continue;
                                char letter = drawing.At(kind, i, row);
                                Block block = made.World[spot];
                                // No ore before 3b.
                                BlockKind wanted = letter == 'v' ? BlockKind.Stone
                                    : GreatPlacesTests.Letters.TryGetValue(letter, out BlockKind known) ? known : BlockKind.None;
                                if (block.Kind != wanted || (block.Shape == BlockShape.Platform) != (letter == '-'))
                                    return $"{block.Kind}, {block.Shape} at {spot}, drawn as {letter}";
                                Find[] there = made.Plan.Finds.Where(find => find.Spot == spot).ToArray();
                                bool isThing = GreatPlacesTests.Things.TryGetValue(letter, out FindKind thing);
                                if (isThing ? there.Length != 1 || there[0].Kind != thing : there.Length != 0)
                                    return $"{string.Join(", ", there)} at {spot}, drawn as {letter}";
                            }
                        return null;
                    }

                    string plain = Wrong(made.IsTurned), other = Wrong(!made.IsTurned);
                    Assert.IsTrue(plain == null || kind != ChamberKind.MotherLode && other == null, $"{made.Of}, {name}: {plain}; {other}");
                    turns.Add((name, plain == null));
                }
            Assert.AreEqual(5, turns.Count, "the cave and the mine both ways round, the lode as its shaft stands");
        }

        [Test]
        public void OneClimbsOutOfTheMineAndTheLodeAndWalksThroughTheCaveOnFoot()
        {
            foreach (SmallSidesTests.Ground made in All)
            {
                foreach ((int x, int feet, int top) in new[] { (729, 141, 251), (1022, 89, 141) })
                {
                    Area shaft = AreaOf(made, new Area(x, feet - 1, 4, top - feet + 3));
                    Assert.IsTrue(WorldCheck.OnFoot(made.World, shaft, new Spot(shaft.X + 1, feet), new Spot(shaft.X + 1, top)), $"{made.Of}: {x}");
                }
                foreach ((int from, int to) in new[] { (528, 621), (708, 801) })
                {
                    Area road = AreaOf(made, new Area(from, 140, to - from + 1, 7));
                    Assert.IsTrue(WorldCheck.OnFoot(made.World, road, new Spot(road.X, 141), new Spot(road.Right, 141)), $"{made.Of}: {from}");
                }
            }
        }

        [Test]
        public void NothingLooseLiesOverAWayOrInAPlaceOfThePlan()
        {
            foreach (SmallSidesTests.Ground made in All)
            {
                bool IsLoose(Spot spot) => made.World[spot].Kind == BlockKind.Rubble || made.World[spot].Kind == BlockKind.Silt || made.World[spot].Kind == BlockKind.Sand;
                foreach (Way way in made.Plan.Ways.Where(way => way.Space.Top < 360))
                    for (int x = way.Space.X; x <= way.Space.Right; x++)
                    {
                        int y = way.Space.Top + 1;
                        while (y < 430 && !MeadowBurrowsTests.IsWhole(made.World, new Spot(x, y)))
                            y++;
                        Assert.IsFalse(IsLoose(new Spot(x, y)), $"{made.Of}: {made.World[new Spot(x, y)].Kind} at {x}, {y} over {way.Space}");
                    }
                int rubble = 0;
                for (int y = 100; y < 380; y++)
                    for (int x = 2; x < 1998; x++)
                        if (made.World[new Spot(x, y)].Kind == BlockKind.Rubble || made.World[new Spot(x, y)].Kind == BlockKind.Silt)
                        {
                            rubble++;
                            SmallPlace inside = made.Plan.Small.Places.FirstOrDefault(place => place.Bounds.Contains(new Spot(x, y)));
                            Assert.IsNull(inside, $"{made.Of}: {x}, {y}");
                        }
                Assert.Greater(rubble, 500, made.Of);
                Assert.That(made.Plan.SiltBeds.Count, Is.InRange(16, 24), made.Of);
                Assert.That(made.Plan.StreamBeds.Count, Is.InRange(12, 20), made.Of);
            }
        }

        [Test]
        public void AnUnlitLampStandsAtTheFootOfEachShaft()
        {
            foreach (SmallSidesTests.Ground made in All)
            {
                var feet = new List<Area>();
                foreach (SmallPlace place in made.Plan.Small.Places)
                {
                    bool isOfTheSeed = place.Name.StartsWith("whitewood_shaft_") || place.Name.StartsWith("meadow_shaft_") || place.Name.StartsWith("dunes_shaft_");
                    if ((isOfTheSeed || place.Name.StartsWith("shaft_") || place.Name.StartsWith("library_drop_shaft_") || place.Name == "big_green_rare_2_shaft")
                        && place.Bounds.Y != 402)
                        feet.Add(new Area(place.Bounds.X, place.Bounds.Y + 1, 4, 1));
                }
                feet.Add(AreaOf(made, new Area(729, 141, 4, 1)));
                feet.Add(AreaOf(made, new Area(1022, 89, 4, 1)));
                Assert.AreEqual(20, feet.Count, made.Of);
                Spot[] stands = made.Plan.Finds.Where(find => find.Kind == FindKind.UnlitLamp).Select(find => find.Spot).ToArray();
                foreach (Area foot in feet)
                    Assert.AreEqual(1, stands.Count(foot.Contains), $"{made.Of}: {foot}");
                // One more is Great-Uncle Gulp's. Lit are that at the start and that in the Lamplighter's Room.
                Assert.AreEqual(21, stands.Length, made.Of);
                Assert.IsTrue(stands.All(stand => MeadowBurrowsTests.IsWhole(made.World, new Spot(stand.X, stand.Y - 1))), made.Of);
                Assert.AreEqual(2, made.Plan.Finds.Count(find => find.Kind == FindKind.Lamp), made.Of);
            }
        }

        [Test]
        public void FourToSixNichesOfClearIceWithTheOneUnderTheFrozenFall()
        {
            var counts = new HashSet<int>();
            foreach (SmallSidesTests.Ground made in All)
            {
                int inFloors = 0;
                for (int x = 0; x < 2000; x++)
                    if (made.World[new Spot(x, High)].Kind == BlockKind.ClearIce)
                    {
                        inFloors++;
                        Assert.IsTrue(Ordinary(made).Any(chamber => chamber.Floor == High + 1 && chamber.Inside.HasColumn(x) && Whitewood.Contains(chamber.Kind)), $"{made.Of}: {x}");
                        for (int y = High - 3; y <= High; y++)
                            Assert.IsFalse(made.Plan.Small.Places.Any(place => place.Bounds.Contains(new Spot(x, y))), $"{made.Of}: {x}, {y}");
                    }
                Assert.AreEqual(0, inFloors % 3, made.Of);
                Assert.That(inFloors / 3, Is.InRange(3, 5), made.Of);
                counts.Add(inFloors / 3);
            }
            Assert.Greater(counts.Count, 1);
        }

        // --- The checks ---

        private string[] With(Area area, Block block) => With(whole[0], area, block);

        internal static string[] With(SmallSidesTests.Ground made, Area area, Block block)
        {
            var old = new List<(Spot Spot, Block Block)>();
            try
            {
                for (int x = area.X; x <= area.Right; x++)
                    for (int y = area.Y; y <= area.Top; y++)
                    {
                        old.Add((new Spot(x, y), made.World[new Spot(x, y)]));
                        made.World[new Spot(x, y)] = block;
                    }
                return WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Small).ToArray();
            }
            finally
            {
                foreach ((Spot spot, Block before) in old)
                    made.World[spot] = before;
            }
        }

        internal static readonly Block Stone = new Block(BlockKind.Stone, wall: WallKind.Stone), Air = new Block(BlockKind.None, wall: WallKind.Stone);

        [Test]
        public void EachPlaceOfTheseCavesIsAskedFor()
        {
            Chamber first = Ordinary(whole[0]).First(chamber => chamber.Floor == Low + 1 && chamber.Slot < 4);
            foreach ((Area area, Block block, string wanted) in new[]
            {
                // Its passage is shut.
                (new Area(first.Inside.Right + 1, Low + 1, 1, 3), Stone, "C16"),
                (new Area(first.Inside.X + 5, first.Inside.Top + 2, 1, 1), Air, "C17"),
                // The roof of the cave, a step on its floor either way round, and the timber on that of the mine.
                (new Area(560, 195, 1, 1), Air, "C67"), (new Area(562, 141, 1, 1), Air, "C67"), (new Area(710, 139, 90, 1), Air, "C67"),
                // A Platform of the lift over the drawing, and the shaft of the lode shut.
                (new Area(729, 200, 4, 1), Air, "S4 old_mine_lift"), (new Area(1022, 120, 4, 1), Stone, "S1 mother_lode_shaft"),
                // One cannot go over it, and no place of the Plan is there.
                (new Area(146, 421, 3, 170), Stone, "S2")
            })
            {
                string[] errors = With(area, block);
                Assert.IsTrue(errors.Any(error => error.StartsWith(wanted)), $"{wanted} is missing in: {string.Join("; ", errors)}");
            }
        }

        [TestCase('-', BlockKind.HouseTimber, BlockShape.Platform)]
        [TestCase('-', BlockKind.Timber, BlockShape.Full)]
        [TestCase('#', BlockKind.Stone, BlockShape.Half)]
        [TestCase('#', BlockKind.Stone, BlockShape.Platform)]
        [TestCase('#', BlockKind.HardStone, BlockShape.Full)]
        public void AGreatPlaceOfAnotherMaterialOrShapeIsNotAsDrawn(char letter, BlockKind kind, BlockShape shape)
        {
            foreach (SmallSidesTests.Ground made in whole)
            {
                // One such cell of the cave, not in its outermost columns and over the road.
                Area cave = made.Place("great_cave");
                Block drawn = letter == '-' ? new Block(BlockKind.Timber, BlockShape.Platform, WallKind.Stone) : Stone;
                Spot spot = (from y in Enumerable.Range(cave.Y + 12, cave.Height - 12)
                             from x in Enumerable.Range(cave.X + 2, cave.Width - 4)
                             select new Spot(x, y)).First(at => made.World[at] == drawn);
                string[] errors = With(made, new Area(spot.X, spot.Y, 1, 1), new Block(kind, shape, WallKind.Stone));
                Assert.IsTrue(errors.Any(error => error.StartsWith("C67")), $"{made.Of}, {spot}: C67 is missing in: {string.Join("; ", errors)}");
            }
        }

        [Test]
        public void ALedgeGoesOnBehindAShaftOnBothSides()
        {
            var turns = new Dictionary<bool, int> { [false] = 0, [true] = 0 };
            foreach (SmallSidesTests.Ground made in All)
                foreach (Chamber chamber in Ordinary(made))
                    foreach (Way way in made.Plan.Ways.Where(way => way.IsShaft && SmallPlan.Share(way.Space, chamber.Inside)))
                    {
                        Area shaft = way.Space;
                        foreach (Area left in chamber.Ledges.Where(ledge => ledge.Right == shaft.X - 1))
                        {
                            if (!chamber.Ledges.Any(ledge => ledge.Y == left.Y && ledge.X == shaft.Right + 1))
                                continue;
                            turns[made.IsTurned]++;
                            string of = $"{made.Of}: {left} at {shaft}";
                            Assert.IsTrue(IsPlatform(made.World, shaft.X - 1, left.Y) && IsPlatform(made.World, shaft.Right + 1, left.Y), of);
                            // Only its own, each third row from its foot.
                            for (int y = Math.Max(shaft.Y, chamber.Inside.Y); y <= chamber.Inside.Top && y < shaft.Top; y++)
                                for (int x = shaft.X; x <= shaft.Right; x++)
                                    Assert.AreEqual((y - shaft.Y) % 3 == 2, IsPlatform(made.World, x, y), $"{of}: {x}, {y}");
                        }
                    }
            Assert.IsTrue(turns[false] > 0 && turns[true] > 0, $"{turns[false]}, {turns[true]}");
        }

        private static bool IsPlatform(World world, int x, int y) => world[new Spot(x, y)].Shape == BlockShape.Platform;

        // The only one of the first 600 seeds in which the niches run out without it. Otherwise the next attempt would do.
        [Test]
        public void AnyChamberOfTheWhitewoodMayHaveASecondNiche()
        {
            SmallSidesTests.Ground made = SmallSidesTests.Run(456, false);
            Assert.AreEqual(0, made.Plan.Attempt);
            Chamber hall = Ordinary(made).Single(chamber => chamber.Kind == ChamberKind.IcicleHall && chamber.Slot == 9);
            Assert.AreEqual(6, Enumerable.Range(hall.Inside.X, hall.Inside.Width).Count(x => made.World[new Spot(x, High)].Kind == BlockKind.ClearIce));
        }
    }
}
