using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The City's own row at 386, Peg, the Lampcap Cellars, the Lamplighter's Room and the finds of a Small World: slice 7 of
    /// docs/sandbox/ticket-small-ground.md, with docs/sandbox/small-city.md. Columns are those of the World that is not
    /// turned round.
    /// </summary>
    public sealed class SmallCityTests
    {
        private const int CityFloor = 386, West = 682, East = 1107;

        private SmallSidesTests.Ground[] whole;

        [OneTimeSetUp]
        public void OneOfEachSide() => whole = new[] { false, true }.Select(mirror => SmallMeadowTests.Make(1, mirror))
            .Select(made => new SmallSidesTests.Ground { World = made.World, Plan = made.Plan }).ToArray();

        private IEnumerable<SmallSidesTests.Ground> All => SmallSidesTests.Ten.Concat(whole);

        private static int SlotOf(SmallSidesTests.Ground made, Chamber chamber) => made.IsTurned ? 40 - chamber.Slot : chamber.Slot;
        private static Area AreaOf(SmallSidesTests.Ground made, Area area) =>
            made.IsTurned ? new Area(2000 - area.X - area.Width, area.Y, area.Width, area.Height) : area;
        private static Chamber[] CityOf(SmallSidesTests.Ground made) =>
            made.Plan.Chambers.Where(chamber => !chamber.IsGreatPlace && chamber.Floor == CityFloor + 1).ToArray();
        private static Spot PegOf(SmallSidesTests.Ground made) => made.Plan.Finds.Single(find => find.Kind == FindKind.Peg).Spot;
        // As before a World is turned round.
        private static int PegSlotOf(SmallSidesTests.Ground made) => (made.ColumnOf(PegOf(made).X) - 16) / 48;

        // --- One chamber ---

        private static SmallPlace Place(SmallKind kind, string name, int x, int y, int width, int height) =>
            new SmallPlace(kind, name, new Area(x, y, width, height), SmallSide.Both);

        // The first row of a drift is its floor.
        [TestCase(403, 14)]
        [TestCase(402, 14)]
        [TestCase(401, 13)]
        [TestCase(399, 11)]
        [TestCase(398, 10)]
        [TestCase(396, 8)]
        [TestCase(395, 0)]
        public void WhatLiesOverAChamberOfTheCityMakesItLower(int driftFloor, int wanted)
        {
            SmallPlace[] places = { Place(SmallKind.Approach, "drift", 700, driftFloor, 60, 4) };
            SmallChamber chamber = SmallChambers.InTheCity(places, 14, 30, 14, 8);
            Assert.AreEqual(wanted == 0 ? "drift" : null, chamber.Skipped);
            if (wanted > 0)
                Assert.AreEqual(new Area(16 + 48 * 14 + 9, CityFloor + 1, 30, wanted), chamber.Inside);
            // It is over that slot only, and a road is no reason.
            void AssertWhole(int slot)
            {
                SmallChamber free = SmallChambers.InTheCity(places, slot, 30, 14, 8);
                Assert.IsNull(free.Skipped);
                Assert.AreEqual(14, free.Inside.Height);
            }
            AssertWhole(17);
            places[0] = Place(SmallKind.Road, "road", 700, driftFloor, 60, 4);
            AssertWhole(14);
        }

        [TestCase(22, 40, 1084, 24)]
        [TestCase(22, 24, 1084, 24)]
        [TestCase(22, 20, 1086, 20)]
        [TestCase(21, 40, 1028, 40)]
        public void TheLastChamberEndsWhereTheDunesBegin(int slot, int width, int x, int wanted) =>
            Assert.AreEqual(new Area(x, CityFloor + 1, wanted, 9), SmallChambers.InTheCity(Array.Empty<SmallPlace>(), slot, width, 9, 8).Inside);

        [Test]
        public void TheCityIsDrawnAfterTheOtherRowsAndNoPlaceMovesANumber()
        {
            Amount width = new Amount(20, 40), height = new Amount(8, 14);
            IReadOnlyList<SmallChamber> Draw(params SmallPlace[] places)
            {
                var chance = new Chance(3, 0, 57);
                SmallChambers.DrawAlone(SmallPlaces.All, chance, width, height);
                return SmallChambers.DrawCity(places, chance, width, height);
            }
            var numbers = new Chance(3, 0, 57);
            for (int i = 0; i < 2 * 41; i++)
            {
                numbers.Range(20, 40);
                numbers.Range(8, 14);
            }
            IReadOnlyList<SmallChamber> free = Draw(), low = Draw(Place(SmallKind.Approach, "low", 690, 395, 90, 4));
            CollectionAssert.AreEqual(Enumerable.Range(14, 9), free.Select(chamber => chamber.Slot));
            for (int i = 0; i < 9; i++)
            {
                int wide = numbers.Range(20, 40), high = numbers.Range(8, 14);
                Assert.AreEqual((i == 8 ? Math.Min(wide, 24) : wide, high), (free[i].Inside.Width, free[i].Inside.Height), $"{i}");
                Assert.AreEqual(i < 2 ? "low" : null, low[i].Skipped, $"{i}");
                if (i >= 2)
                    Assert.AreEqual(free[i].Inside, low[i].Inside, $"{i}");
            }
        }

        // --- Attempts with something in the way ---

        // Over the way through the City and too low for the lowest chamber.
        private static SmallPlace Over(int slot) => Place(SmallKind.Footprint, $"over_{slot}", 16 + 48 * slot + 20, 392, 8, 3);

        private static Action<SmallPlan> Adding(params SmallPlace[] places) =>
            plan => typeof(SmallPlan).GetProperty("Places").SetValue(plan, plan.Places.Concat(places).ToArray());

        // Why the first attempt with a Plan is over, or null.
        private static string Refusal(ulong seed, params SmallPlace[] places)
        {
            const BindingFlags inside = BindingFlags.NonPublic | BindingFlags.Instance;
            int attempt = 0;
            SmallPlan small;
            while ((small = SmallPlan.Draw(seed, attempt, false, out _)) == null)
                attempt++;
            Adding(places)(small);
            object maker = Activator.CreateInstance(typeof(WorldMaker), inside, null, new object[] { seed, attempt, WorldRecipe.SmallFor(small) }, null);
            try
            {
                typeof(WorldMaker).GetMethod("RunSteps", inside).Invoke(maker, new object[] { small, false });
                return null;
            }
            catch (TargetInvocationException thrown)
            {
                return thrown.InnerException.Message;
            }
        }

        [Test]
        public void FiveChambersAreNoCityAndSixAre()
        {
            Assert.AreEqual("no room for the City: only 5 chambers", Refusal(1, Over(16), Over(17), Over(18), Over(19)));
            StringAssert.DoesNotContain("the City", Refusal(1, Over(16), Over(17), Over(18)) ?? "");
        }

        [Test]
        public void WithoutAChamberOverThemPegHasNoPlace() =>
            Assert.AreEqual("no room for Peg's cellar", Refusal(1, Over(14), Over(15)));

        [Test]
        public void PegIsUnderTheOneThatIsLeft()
        {
            foreach ((int wanted, SmallPlace[] places) in new[]
            {
                (15, new[] { Over(14) }), (14, new[] { Over(15) }),
                // The chamber stands, and its cellar would touch a place on either side.
                (15, new[] { Place(SmallKind.Footprint, "west", 698, 376, 1, 1), Place(SmallKind.Footprint, "east", 727, 376, 1, 1) }),
                (15, new[] { Place(SmallKind.Footprint, "shaft", 711, 383, 1, 1) }),
                // Or a way down.
                (15, new[] { Place(SmallKind.Road, "west", 695, 350, 4, 71), Place(SmallKind.Road, "east", 727, 350, 4, 71) }),
                // One column more to each side is enough.
                (14, new[] { Over(15), Place(SmallKind.Road, "west", 694, 350, 4, 71), Place(SmallKind.Road, "east", 728, 350, 4, 71) })
            })
                Assert.AreEqual(wanted, PegSlotOf(SmallSidesTests.Run(2, false, Adding(places))), string.Join(", ", places.Select(place => place.ToString())));
        }

        // --- In whole Worlds ---

        [Test]
        public void TheCityStandsAsTheSeedDrewItAndOneWalksThroughIt()
        {
            var counts = new HashSet<int>();
            foreach (SmallSidesTests.Ground made in All)
            {
                Chamber[] city = CityOf(made);
                Assert.That(city.Length, Is.InRange(6, 9), made.Of);
                Assert.IsTrue(city.All(chamber => chamber.IsUpper), made.Of);
                var chance = new Chance(made.Plan.Seed, made.Plan.Attempt, 57);
                SmallPlace[] places = made.Plan.Small.Places.Select(place => made.IsTurned ? place.Mirrored() : place).ToArray();
                SmallChambers.DrawAlone(places, chance, new Amount(20, 40), new Amount(8, 14));
                foreach (SmallChamber wanted in SmallChambers.DrawCity(places, chance, new Amount(20, 40), new Amount(8, 14)))
                {
                    Chamber there = city.SingleOrDefault(chamber => SlotOf(made, chamber) == wanted.Slot);
                    Assert.AreEqual(wanted.Skipped == null, there != null, $"{made.Of}: {wanted}");
                    if (there != null && !there.IsSmallRoom)
                        Assert.AreEqual(AreaOf(made, wanted.Inside), there.Inside, $"{made.Of}: {wanted}");
                    if (there != null)
                        counts.Add(there.Inside.Height);
                }

                // From the way under the Whitewood to that under the Dunes, and back, in these rows alone.
                Area row = AreaOf(made, new Area(West - 1, CityFloor - 5, East - West + 3, 20));
                Assert.IsTrue(WorldCheck.OnFoot(made.World, row, new Spot(row.X, CityFloor + 1), new Spot(row.Right, CityFloor + 1)), $"{made.Of}: through the City");
                Walk walk = new Walker(made.World, made.Plan.Finds).From(made.Plan.Start, digs: false);
                foreach (Chamber chamber in city)
                    foreach (int door in new[] { chamber.Inside.X - 1, chamber.Inside.Right + 1 })
                        Assert.IsTrue(walk.ReachesAndReturns(new Spot(door, CityFloor + 1)), $"{made.Of}: the door at {door}");
            }
            Assert.Greater(counts.Count, 4);
        }

        [Test]
        public void PegWaitsUnderTheFirstOrTheSecondChamber()
        {
            var slots = new HashSet<int>();
            foreach (SmallSidesTests.Ground made in All)
            {
                slots.Add(PegSlotOf(made));
                Spot peg = PegOf(made);
                Chamber over = CityOf(made).Single(chamber => SlotOf(made, chamber) == PegSlotOf(made));
                Assert.IsFalse(over.IsSmallRoom, made.Of);
                Assert.AreEqual(374, peg.Y, made.Of);
                Assert.Greater(Math.Abs(peg.X - made.Plan.Start.X), 100, $"{made.Of}: their knocks are never heard at once");
                Area cellar = made.Plan.Reserved.Single(area => area.Width == 12 && area.Height == 8 && area.Contains(peg));
                Assert.AreEqual((373, 380), (cellar.Y, cellar.Top), made.Of);
                Assert.IsFalse(made.Plan.Small.Places.Any(place => SmallPlan.Share(place.Bounds, cellar.Around(1))), made.Of);
                Way down = made.Plan.Ways.Single(way => way.IsShaft && way.Space.Y == 374 && over.Inside.HasColumn(way.Space.X));
                Assert.AreEqual((CityFloor, 4), (down.Space.Top, down.Space.Width), made.Of);
                bool isDoorRight = down.Space.X > cellar.X;
                var walker = new Walker(made.World, made.Plan.Finds);
                Walk walk = walker.From(made.Plan.Start, digs: false), digging = walker.From(made.Plan.Start, digs: true);
                Assert.IsTrue(walk.ReachesAndReturns(new Spot(isDoorRight ? cellar.Right + 1 : cellar.X - 1, 374)), $"{made.Of}: to the door");
                Assert.IsFalse(walk.Reaches(peg), $"{made.Of}: the door is shut");
                Assert.IsTrue(digging.ReachesAndReturns(peg), $"{made.Of}: to Peg and back");
            }
            for (ulong seed = 11; slots.Count < 2 && seed <= 20; seed++)
                slots.Add(PegSlotOf(SmallSidesTests.Run(seed, false)));
            CollectionAssert.AreEquivalent(new[] { 14, 15 }, slots);
        }

        [Test]
        public void ThreeLampcapCellarsAndTheLamplightersRoom()
        {
            var rooms = new HashSet<int>();
            foreach (SmallSidesTests.Ground made in All)
            {
                bool HasAWay(Area area) => made.Plan.Small.Places.Any(place => place.Kind == SmallKind.Road && SmallPlan.Share(place.Bounds, area));
                Chamber[] small = made.Plan.Chambers.Where(chamber => chamber.IsSmallRoom).ToArray();
                Chamber[] cellars = small.Where(chamber => chamber.Floor == CityFloor + 1).ToArray();
                Assert.AreEqual(3, cellars.Length, made.Of);
                foreach (Chamber cellar in cellars)
                {
                    string of = $"{made.Of}: {cellar.Inside}";
                    Assert.AreEqual((24, 8, 3), (cellar.Inside.Width, cellar.Inside.Height, cellar.Ledges.Count), of);
                    Assert.AreNotEqual(PegSlotOf(made), SlotOf(made, cellar), of);
                    Assert.IsFalse(HasAWay(new Area(16 + 48 * cellar.Slot, CityFloor + 1, 48, 14)), of);
                    Assert.That(made.Plan.Finds.Count(find => find.Kind == FindKind.Lampcap && cellar.Inside.Contains(find.Spot)), Is.InRange(28, 34), of);
                }
                Chamber room = small.Except(cellars).Single();
                Assert.AreEqual((191, 10, 6, 0), (room.Floor, room.Inside.Width, room.Inside.Height, room.Ledges.Count), made.Of);
                Assert.IsFalse(HasAWay(new Area(16 + 48 * room.Slot, 191, 48, 14)), made.Of);
                Assert.IsTrue(room.Inside.Contains(made.Plan.GrumpyBoxChest), made.Of);
                Assert.AreEqual(1, made.Plan.Finds.Count(find => find.Kind == FindKind.Chest && room.Inside.Contains(find.Spot)), made.Of);
                Assert.AreEqual(1, made.Plan.Finds.Count(find => find.Kind == FindKind.Lamp && room.Inside.Contains(find.Spot)), made.Of);
                rooms.Add(SlotOf(made, room));
            }
            Assert.Greater(rooms.Count, 4);
        }

        [Test]
        public void TheFindsAreAsManyAsInTheWorldBeforeAndNoneIsStrewnInAPlaceOfThePlan()
        {
            foreach (SmallSidesTests.Ground made in All)
            {
                foreach ((FindKind kind, int least, int most) in new[]
                {
                    (FindKind.FlatStone, 90, 110), (FindKind.ScrapHeap, 60, 72), (FindKind.Glowbud, 32, 40), (FindKind.Lampcap, 3 * 28, 3 * 34),
                    (FindKind.Pot, 520, 580), (FindKind.Chest, 20, 20), (FindKind.SpareFlame, 2, 2), (FindKind.StreetLamp, 1, 1),
                    (FindKind.PipeMouth, 48, 72), (FindKind.Lamp, 2, 2), (FindKind.Bed, 6, 6), (FindKind.Peg, 1, 1), (FindKind.Crumb, 1, 1)
                })
                    Assert.That(made.Plan.Finds.Count(find => find.Kind == kind), Is.InRange(least, most), $"{made.Of}: {kind}");

                // Those have what their drawings say.
                Area[] drawn = new[] { "ice_hall", "tucked_in_tomb_stamp", "great_cave", "old_mine", "mother_lode" }.Select(made.Place).ToArray();
                SmallPlace[] places = made.Plan.Small.Places.ToArray();
                var strewn = new HashSet<FindKind>
                {
                    FindKind.FlatStone, FindKind.ScrapHeap, FindKind.Glowbud, FindKind.Lampcap, FindKind.Pot, FindKind.Chest, FindKind.SpareFlame,
                    FindKind.StreetLamp, FindKind.PipeMouth, FindKind.Lamp, FindKind.Bed
                };
                Find[] inside = made.Plan.Finds.Where(find => strewn.Contains(find.Kind) && !drawn.Any(area => area.Contains(find.Spot))
                    && places.Any(place => place.Bounds.Contains(find.Spot))).ToArray();
                // The pot that shows the near way down.
                Assert.AreEqual(1, inside.Length, $"{made.Of}: {string.Join(", ", inside.Select(find => find.ToString()))}");
                Assert.IsTrue(inside[0].Kind == FindKind.Pot && made.Plan.Entrances[0].HasColumn(inside[0].Spot.X) && inside[0].Spot.Y > 410, $"{made.Of}: {inside[0]}");
            }
        }

        [Test]
        public void CornersAreCutOffTheCeilingsAndNotInAPlaceOfThePlan()
        {
            foreach (SmallSidesTests.Ground made in All)
            {
                SmallPlace[] places = made.Plan.Small.Places.ToArray();
                int cut = 0;
                for (int y = 100; y < 440; y++)
                    for (int x = 2; x < 1998; x++)
                    {
                        BlockShape shape = made.World[new Spot(x, y)].Shape;
                        if (shape != BlockShape.CeilingRisesLeft && shape != BlockShape.CeilingRisesRight)
                            continue;
                        cut++;
                        Assert.IsFalse(places.Any(place => place.Bounds.Contains(new Spot(x, y))), $"{made.Of}: {x}, {y}");
                    }
                Assert.Greater(cut, 20, made.Of);
            }
        }

        // The chamber lies across the border, and its middle is in the land.
        [TestCase(9, 461, true)]
        [TestCase(13, 682, true)]
        [TestCase(27, 1348, false)]
        public void WhatALandLaysInAChamberEndsAtItsBorder(int slot, int beyond, bool isWhitewood)
        {
            BlockKind[] own = isWhitewood ? new[] { BlockKind.Snow, BlockKind.Ice, BlockKind.ClearIce } : new[] { BlockKind.Sand, BlockKind.CutSandstone };
            int inTheLand = 0, columns = 0;
            for (int seed = 1; seed <= 30 && (inTheLand == 0 || columns == 0 || seed <= 10); seed++)
            {
                SmallSidesTests.Ground made = seed <= 10 ? SmallSidesTests.Ten[seed - 1] : SmallSidesTests.Run((ulong)seed, false);
                Chamber chamber = made.Plan.Chambers.Single(one => one.Floor == 305 && SlotOf(made, one) == slot);
                Area inside = AreaOf(made, chamber.Inside);
                // A narrow one ends before it.
                if (!inside.HasColumn(beyond))
                    continue;
                for (int x = inside.X; x <= inside.Right; x++)
                {
                    bool isBeyond = slot == 9 ? x <= beyond : x >= beyond;
                    columns += isBeyond ? 1 : 0;
                    // The ground itself strays over the border to the City, so there only the room is asked.
                    for (int y = slot == 13 && isBeyond ? inside.Y : inside.Y - 6; y <= (slot == 13 && isBeyond ? inside.Top : inside.Top + 2); y++)
                        if (own.Contains(made.At(x, y).Kind))
                        {
                            Assert.IsFalse(isBeyond, $"{made.Of}, {chamber.Kind}: {made.At(x, y).Kind} at {x}, {y}");
                            inTheLand++;
                        }
                }
            }
            Assert.Greater(inTheLand, 0);
            Assert.Greater(columns, 0);
        }

        // --- The checks ---

        private void AssertFails(string wanted, string[] errors) =>
            Assert.IsTrue(errors.Any(error => error.StartsWith(wanted)), $"{wanted} is missing in: {string.Join("; ", errors)}");

        [Test]
        public void EachBlockOfTheCityAndOfPegsCellarIsAskedFor()
        {
            SmallSidesTests.Ground made = whole[0];
            Chamber middle = CityOf(made).First(chamber => chamber.Slot > 16);
            Spot peg = PegOf(made);
            Area cellar = made.Plan.Reserved.Single(area => area.Width == 12 && area.Height == 8 && area.Contains(peg));
            int door = made.World[new Spot(cellar.X, 374)].Kind == BlockKind.Timber ? cellar.X : cellar.Right;
            foreach ((Area area, Block block, string wanted) in new[]
            {
                (new Area(middle.Inside.X - 1, CityFloor + 1, 1, 3), SmallCavesTests.Stone, "S2 no way to the City"),
                (new Area(door, 374, 1, 1), new Block(BlockKind.None, wall: WallKind.Stone), "C64"),
                // A corner that nobody cut.
                (new Area(middle.Inside.X + 3, middle.Inside.Top + 1, 1, 1), new Block(BlockKind.Stone, BlockShape.CeilingRisesLeft, WallKind.Stone), "C21")
            })
                AssertFails(wanted.Replace(" no", ": no"), SmallCavesTests.With(made, area, block));
        }

        [Test]
        public void EachThingInThePlanIsAskedFor()
        {
            WorldPlan plan = whole[0].Plan;
            void AssertWith(string wanted, Action change, Action back)
            {
                change();
                try
                {
                    AssertFails(wanted, WorldCheck.Failures(whole[0].World, plan, WorldRecipe.Small).ToArray());
                }
                finally
                {
                    back();
                }
            }
            void Without(string wanted, Predicate<Find> isGone)
            {
                Find[] all = plan.Finds.ToArray();
                AssertWith(wanted, () => plan.Finds.RemoveAll(isGone), () =>
                {
                    plan.Finds.Clear();
                    plan.Finds.AddRange(all);
                });
            }
            Without("C03", find => find.Spot == plan.GrumpyBoxChest);
            Without("C18", find => find.Kind == FindKind.ScrapHeap && Math.Abs(find.Spot.X - plan.Start.X) <= 40);
            Without("C64", find => find.Kind == FindKind.Peg);
            Without("C65", find => find.Kind == FindKind.Tree);

            int lamp = plan.Finds.FindIndex(find => find.Kind == FindKind.StreetLamp);
            Find buried = plan.Finds[lamp];
            // Behind the edge of the World.
            AssertWith("C06", () => plan.Finds[lamp] = new Find(FindKind.StreetLamp, new Spot(0, 8)), () => plan.Finds[lamp] = buried);

            Area[] entrances = plan.Entrances.ToArray(), beds = plan.SiltBeds.ToArray();
            AssertWith("C19", () => plan.Entrances.Clear(), () => plan.Entrances.AddRange(entrances));
            AssertWith("C20", () => plan.SiltBeds.Clear(), () => plan.SiltBeds.AddRange(beds));

            Chamber[] chambers = plan.Chambers.ToArray();
            foreach (Predicate<Chamber> isGone in new Predicate<Chamber>[]
            {
                chamber => chamber.IsSmallRoom && chamber.Floor == 191, chamber => chamber == chambers.First(one => one.IsSmallRoom && one.Floor == CityFloor + 1),
                chamber => !chamber.IsSmallRoom && chamber.Floor == CityFloor + 1
            })
                AssertWith("C15", () => plan.Chambers.RemoveAll(isGone), () =>
                {
                    plan.Chambers.Clear();
                    plan.Chambers.AddRange(chambers);
                });
        }
    }
}
