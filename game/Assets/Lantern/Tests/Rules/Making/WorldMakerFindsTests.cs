using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMakerTests
    {
        private Spot[] All(FindKind kind) => plan.Finds.Where(find => find.Kind == kind).Select(find => find.Spot).ToArray();
        private static int FromStart(Spot spot) => Math.Abs(spot.X - Start);
        private int LampColumn => All(FindKind.Lamp).Single(spot => spot.Y == 81).X;

        [TestCase(FindKind.Start, 1, 1)]
        [TestCase(FindKind.Lamp, 2, 2)]
        [TestCase(FindKind.Tree, 40, 46)]
        [TestCase(FindKind.ScrapHeap, 30, 36)]
        [TestCase(FindKind.Glowbud, 16, 20)]
        [TestCase(FindKind.Bed, 8, 10)]
        [TestCase(FindKind.Lampcap, 28, 34)]
        [TestCase(FindKind.FlatStone, 30, 36)]
        [TestCase(FindKind.Pot, 130, 145)]
        [TestCase(FindKind.Chest, 8, 8)]
        [TestCase(FindKind.SpareFlame, 1, 1)]
        [TestCase(FindKind.StreetLamp, 1, 1)]
        [TestCase(FindKind.PipeMouth, 12, 18)]
        public void ThereAreAsManyAsTheSheetSays(FindKind kind, int least, int most)
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                Look(seed);
                Assert.That(All(kind).Length, Is.InRange(least, most), $"seed {seed}");
            }
        }

        [Test]
        public void NothingSharesASpotAndEverythingLiesOnSomething([Range(1, 8)] int seed)
        {
            Look(seed);

            var spots = new HashSet<Spot>();
            foreach (Find find in plan.Finds)
                for (int up = 0; up < find.Size; up++)
                {
                    var spot = new Spot(find.Spot.X, find.Spot.Y + up);
                    Assert.IsTrue(spots.Add(spot), $"two things at {spot}");
                    Assert.AreEqual(find.Kind == FindKind.StreetLamp ? BlockKind.Stone : BlockKind.None, world[spot].Kind, find.ToString());
                }
            foreach (Find find in plan.Finds)
                if (find.Kind != FindKind.Hook && find.Kind != FindKind.PipeMouth)
                    Assert.AreNotEqual(BlockKind.None, At(find.Spot.X, find.Spot.Y - 1), find.ToString());
        }

        [Test]
        public void TheStartLampStandsOnTheSideAwayFromTheBelfry([Range(1, 8)] int seed)
        {
            Look(seed);

            int away = plan.Belfry.X < Start ? 1 : -1;
            Assert.That((LampColumn - Start) * away, Is.InRange(3, 6));
        }

        [Test]
        public void TreesStandApartUnderTheSky([Range(1, 8)] int seed)
        {
            Look(seed);

            Find[] trees = plan.Finds.Where(find => find.Kind == FindKind.Tree).OrderBy(find => find.Spot.X).ToArray();
            Assert.That(trees.Zip(trees.Skip(1), (a, b) => b.Spot.X - a.Spot.X).Min(), Is.GreaterThanOrEqualTo(4));
            foreach (Find tree in trees)
            {
                int x = tree.Spot.X;
                Assert.That(tree.Size, Is.InRange(4, 7));
                Assert.AreEqual(plan.Surface[x] + 1, tree.Spot.Y);
                Assert.That(Math.Abs(x - Start), Is.GreaterThanOrEqualTo(3));
                Assert.That(Math.Abs(x - LampColumn), Is.GreaterThanOrEqualTo(3));
                Assert.IsFalse(plan.Houses.Append(plan.Belfry).Concat(plan.Entrances).Any(place => place.HasColumn(x)));
            }
            Assert.That(trees.Where(tree => FromStart(tree.Spot) <= 40).Sum(tree => tree.Size), Is.GreaterThanOrEqualTo(24), "timber near the start");
        }

        // Luck alone would do in most Worlds, but not in all of these.
        [Test]
        public void TheFirstThingsAPlayerNeedsAreNearInEveryWorld()
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                Look(seed);
                Assert.That(plan.Finds.Where(find => find.Kind == FindKind.Tree && FromStart(find.Spot) <= 40).Sum(tree => tree.Size),
                    Is.GreaterThanOrEqualTo(24), $"timber, seed {seed}");
                Assert.That(SpotsWith(BlockKind.BrassOre).Count(spot => FromStart(spot) <= 60), Is.GreaterThanOrEqualTo(24), $"brass, seed {seed}");
            }
        }

        [Test]
        public void ThereIsEnoughNearTheStart([Range(1, 8)] int seed)
        {
            Look(seed);

            Assert.That(All(FindKind.ScrapHeap).Count(spot => FromStart(spot) <= 40), Is.GreaterThanOrEqualTo(6));
            Assert.That(All(FindKind.Glowbud).Count(spot => Math.Abs(spot.X - LampColumn) <= 12), Is.GreaterThanOrEqualTo(4));
            Assert.That(SpotsWith(BlockKind.BrassOre).Count(spot => FromStart(spot) <= 60), Is.GreaterThanOrEqualTo(24));
        }

        [Test]
        public void ChestsLieFarApartAndTwoHoldAWeapon([Range(1, 8)] int seed)
        {
            Look(seed);

            Spot[] chests = All(FindKind.Chest);
            foreach (Spot a in chests)
                foreach (Spot b in chests)
                    Assert.IsTrue(a == b || Math.Abs(a.X - b.X) >= 30 || Math.Abs(a.Y - b.Y) >= 30, $"{a} and {b}");
            Assert.IsTrue(chests.Contains(plan.GrumpyBoxChest) && chests.Contains(plan.LowNoteChest));
            Assert.IsTrue(plan.Chambers.Single(chamber => chamber.IsSmallRoom && !chamber.IsUpper).Inside.Contains(plan.GrumpyBoxChest));
            Assert.IsTrue(OpenChambers.Any(chamber => !chamber.IsUpper && chamber.Inside.Contains(plan.LowNoteChest)));
        }

        private static bool AreApart(Spot a, Spot b) => Math.Abs(a.X - b.X) >= 30 || Math.Abs(a.Y - b.Y) >= 30;
        private bool IsStandingRoom(Spot spot) => !IsSolid(spot.X, spot.Y) && At(spot.X, spot.Y - 1) != BlockKind.None && At(spot.X, spot.Y) == BlockKind.None;
        private Chamber NearChamber => plan.Chambers.Single(one => one.IsUpper && one.Slot == (plan.Entrances[0].X - 8) / 48);

        [Test]
        public void EachOfTheEightChestsLiesInItsPlace([Range(1, 8)] int seed)
        {
            Look(seed);

            Spot[] chests = All(FindKind.Chest);
            foreach (Chamber chamber in plan.Chambers)
                Assert.That(chests.Count(chamber.Inside.Contains), Is.LessThanOrEqualTo(1), $"in {chamber.Inside}");

            // The third goes elsewhere only if the first two leave no place for it.
            bool isNear = chests.Any(NearChamber.Inside.Contains);
            if (!isNear)
                Assert.IsFalse(SpotsOf(NearChamber.Inside).Where(IsStandingRoom)
                    .Any(spot => AreApart(spot, plan.GrumpyBoxChest) && AreApart(spot, plan.LowNoteChest)), "room under the near entrance");
            else
            {
                Assert.AreEqual(3, OpenChambers.Where(chamber => chamber.IsUpper).Sum(chamber => chests.Count(chamber.Inside.Contains)));
                Assert.AreEqual(3, OpenChambers.Where(chamber => !chamber.IsUpper).Sum(chamber => chests.Count(chamber.Inside.Contains)));
            }

            // One in the house nearest to the start that is far enough from the others.
            int Far(Area house) => house.X > Start ? house.X - Start : Start - house.Right;
            Area home = plan.Houses.OrderBy(Far).First(house => chests.Any(house.Contains));
            foreach (Area nearer in plan.Houses.Where(house => Far(house) < Far(home)))
                for (int x = nearer.X + 1; x < nearer.Right; x++)
                    Assert.IsFalse(chests.Where(chest => !plan.Houses.Any(house => house.Contains(chest))).All(chest => AreApart(chest, new Spot(x, 81))),
                        $"room in the nearer house at {x}");
        }

        // With chests this near to each other, only the rule itself keeps two out of one chamber.
        [Test]
        public void AChamberHoldsOneChestHoweverNearChestsMayBe([Range(1, 8)] int seed)
        {
            WorldRecipe near = WorldRecipe.First;
            near.ChestsApart = 1;

            MadeWorld made = WorldMaker.Make((ulong)seed, near);

            Assert.IsNotNull(made.World);
            Spot[] chests = made.Plan.Finds.Where(find => find.Kind == FindKind.Chest).Select(find => find.Spot).ToArray();
            Assert.AreEqual(8, chests.Length);
            foreach (Chamber chamber in made.Plan.Chambers)
                Assert.That(chests.Count(chamber.Inside.Contains), Is.LessThanOrEqualTo(1), $"in {chamber.Inside}");
        }

        [Test]
        public void MostNearEntrancesLeadToAChest()
        {
            int found = 0;
            for (int seed = 1; seed <= 20; seed++)
            {
                Look(seed);
                found += All(FindKind.Chest).Any(NearChamber.Inside.Contains) ? 1 : 0;
            }
            Assert.That(found, Is.GreaterThanOrEqualTo(12));
        }

        [Test]
        public void TheFirstPotsStandInTheHousesAtTheNearEntranceAndInEachChamber([Range(1, 8)] int seed)
        {
            Look(seed);

            Spot[] pots = All(FindKind.Pot);
            foreach (Area house in plan.Houses)
            {
                int inside = pots.Count(house.Contains);
                bool isFull = Enumerable.Range(house.X + 1, house.Width - 2).All(x => plan.Finds.Any(find => find.Spot == new Spot(x, 81)));
                Assert.IsTrue(inside == 2 || inside < 2 && isFull, $"{inside} pots in the house at {house.X}");
            }
            foreach (Chamber chamber in OpenChambers)
                Assert.That(pots.Count(chamber.Inside.Contains), Is.GreaterThanOrEqualTo(2), $"in {chamber.Inside}");

            Area near = plan.Entrances[0];
            int highest = Enumerable.Range(60, 21).Last(y => IsPlatform(near.X, y));
            Assert.AreEqual(1, pots.Count(spot => near.HasColumn(spot.X) && spot.Y > 70), "in the shaft of the near entrance");
            Assert.AreEqual(1, pots.Count(spot => near.HasColumn(spot.X) && spot.Y == highest + 1), "on its highest platform");
        }

        // The widest house has ten Spots inside.
        [Test]
        public void AHouseWithTooLittleRoomGetsAsManyPotsAsFit()
        {
            WorldRecipe many = WorldRecipe.First;
            many.PotsInAHouse = 11;

            MadeWorld made = WorldMaker.Make(1, many);

            Assert.IsNotNull(made.World);
            Assert.IsEmpty(made.Failures);
        }

        [Test]
        public void AGlowbudStandsAtTheLipOfTheNearEntrance([Range(1, 20)] int seed)
        {
            Look(seed);

            Area near = plan.Entrances[0];
            Assert.IsTrue(All(FindKind.Glowbud).Any(spot => spot.X == near.X - 1 || spot.X == near.Right + 1));
        }

        [Test]
        public void EachKindLiesWhereItBelongs([Range(1, 8)] int seed)
        {
            Look(seed);

            Chamber cellar = plan.Chambers.Single(chamber => chamber.IsSmallRoom && chamber.IsUpper);
            Chamber room = plan.Chambers.Single(chamber => chamber.IsSmallRoom && !chamber.IsUpper);
            Assert.IsTrue(All(FindKind.Lampcap).All(cellar.Inside.Contains));
            Assert.AreEqual(1, All(FindKind.Lamp).Count(room.Inside.Contains));
            Assert.IsTrue(All(FindKind.FlatStone).All(spot => plan.StreamBeds.Any(bed => bed.Contains(spot))));
            Assert.IsTrue(plan.Houses.All(house => All(FindKind.Bed).Count(house.Contains) <= 2));
            Assert.IsTrue(All(FindKind.Bed).All(spot => plan.Houses.Any(house => house.Contains(spot))));

            Spot flame = All(FindKind.SpareFlame).Single();
            Assert.That(FromStart(flame), Is.GreaterThanOrEqualTo(80));
            Assert.IsTrue(OpenChambers.Any(chamber => !chamber.IsUpper && chamber.Inside.Contains(flame)));

            Spot lamp = All(FindKind.StreetLamp).Single();
            Assert.That(FromStart(lamp), Is.InRange(40, 100));
            Assert.That(plan.Surface[lamp.X] - lamp.Y, Is.InRange(3, 10));

            foreach (Spot spot in All(FindKind.Glowbud))
                Assert.AreEqual(plan.Surface[spot.X] + 1, spot.Y);
            foreach (Spot spot in All(FindKind.ScrapHeap))
                Assert.AreEqual(plan.Surface[spot.X] + 1, spot.Y);
            foreach (Spot spot in All(FindKind.Pot))
                Assert.IsTrue(OpenChambers.Any(chamber => chamber.Inside.Contains(spot)) || plan.Houses.Any(house => house.Contains(spot))
                    || plan.Ways.Any(way => !way.IsShaft && way.Space.Contains(spot)) || plan.Entrances[0].HasColumn(spot.X) && spot.Y > 70, $"the pot at {spot}");
        }

        [Test]
        public void PipeMouthsStickOutOfTheSideWallsThreeInAChamber([Range(1, 8)] int seed)
        {
            Look(seed);

            var perChamber = All(FindKind.PipeMouth).GroupBy(spot => OpenChambers.Single(chamber => chamber.Inside.Around(1).Contains(spot))).ToArray();
            Assert.That(perChamber.Length, Is.InRange(4, 6));
            foreach (var mouths in perChamber)
            {
                Assert.AreEqual(3, mouths.Count());
                foreach (Spot spot in mouths)
                    Assert.IsTrue(IsSolid(spot.X - 1, spot.Y) || IsSolid(spot.X + 1, spot.Y), $"at {spot}");
            }
        }

        // A Block in a mouth's Spot or right in front of it shuts it, so a new World must leave both free. And each
        // looks away from its wall.
        [Test]
        public void EveryPipeMouthOfANewWorldIsOpenAndLooksAwayFromItsWall([Range(1, 100)] int seed)
        {
            Look(seed);

            PipeMouth[] mouths = PipeMouths.GroupsIn(plan).SelectMany(group => group).ToArray();
            CollectionAssert.AreEquivalent(All(FindKind.PipeMouth), mouths.Select(mouth => mouth.At).ToArray());
            foreach (PipeMouth[] group in PipeMouths.GroupsIn(plan))
                Assert.AreEqual(3, group.Length);
            foreach (PipeMouth mouth in mouths)
            {
                Assert.IsFalse(PipeMouths.IsShut(world, mouth), $"at {mouth.At}, in front {mouth.Front}");
                Assert.IsTrue(IsSolid(2 * mouth.At.X - mouth.Front.X, mouth.At.Y), $"no wall behind {mouth.At}");
            }
        }

        // The two drawings of the sheet, section 5.
        [Test]
        public void ANotchOneWideStaysSquareAndAWiderOneLosesACorner()
        {
            AssertCorners(new[] { "#######", "###.###", "......." });
            AssertCorners(new[] { "########", "#####...", "........" }, new Spot(4, 1));
        }

        private static void AssertCorners(string[] rows, params Spot[] cut)
        {
            World drawn = new DrawnWorld(rows).World;
            Spot[] found = SpotsOf(new Area(0, 0, drawn.Width, drawn.Height)).Where(spot => Slopes.IsNatural(drawn[spot].Kind)
                && Slopes.ShapeAt(drawn, spot, cutFloors: false) != BlockShape.Full).ToArray();
            Assert.AreEqual(cut, found);
        }

        // The rule of the sheet, written a second time: d is the side of the step.
        [Test]
        public void CornersAreCutExactlyWhereTheRuleSays([Range(1, 8)] int seed)
        {
            Look(seed);

            int cut = 0;
            foreach (Spot spot in SpotsOf(new Area(0, 0, Width, Height)))
            {
                (int x, int y) = (spot.X, spot.Y);
                BlockShape shape = world[spot].Shape;
                if (shape == BlockShape.Platform)
                    continue;
                var expected = BlockShape.Full;
                if ("#hrsvi".Contains(Letter(spot)) && !plan.Reserved.Any(place => place.Contains(spot)))
                    foreach (int d in new[] { 1, -1 })
                        if (!Hard(x, y - 1) && !Hard(x + d, y) && !Hard(x + 2 * d, y) && !Hard(x + d, y - 1)
                            && Hard(x + d, y + 1) && Hard(x, y + 1) && Hard(x - d, y) && !Hard(x - d, y - 1))
                            expected = d == 1 ? BlockShape.CeilingRisesRight : BlockShape.CeilingRisesLeft;
                Assert.AreEqual(expected, shape, $"at {spot}");
                cut += shape == BlockShape.Full ? 0 : 1;
            }
            TestContext.WriteLine($"{cut} corners");

            bool Hard(int x, int y) => x < 0 || y < 0 || x >= Width || y >= Height || IsSolid(x, y);
        }

        private char Letter(Spot spot) => At(spot.X, spot.Y) switch
        {
            BlockKind.Stone => '#', BlockKind.HardStone => 'h', BlockKind.Rubble => 'r', BlockKind.Silt => 's',
            BlockKind.BrassOre => 'v', BlockKind.ColdIronOre => 'i', _ => '.'
        };
    }
}
