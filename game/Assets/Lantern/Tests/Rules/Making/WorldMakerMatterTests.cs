using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMakerTests
    {
        // From the lowest row up; a is the inner left column. Written from the words of the sheet, not from the code.
        private static readonly string[] Belfry =
        {
            "================================",
            "================================",
            "................................",
            "................................",
            "......----............----......",
            "==............................==",
            "==............................==",
            "==.....o.......o........o.....==",
            "==............................==",
            "==............................==",
            "==............................==",
            "==............................==",
            "==............................==",
            "==............................==",
            "==............................==",
            "================================",
            "================================",
        };

        [Test]
        public void TheBelfryIsItsDrawing([Range(1, 8)] int seed)
        {
            Look(seed);

            for (int row = 0; row < 17; row++)
            {
                string found = string.Concat(Enumerable.Range(plan.Belfry.X, 32).Select(x =>
                    plan.Finds.Any(find => find.Kind == FindKind.Hook && find.Spot == new Spot(x, 79 + row)) ? 'o'
                    : At(x, 79 + row) == BlockKind.Frame ? '='
                    : IsPlatform(x, 79 + row) ? '-'
                    : At(x, 79 + row) == BlockKind.None ? '.' : '?'));
                Assert.AreEqual(Belfry[row], found, $"row {79 + row}");
            }
            Assert.IsTrue(SpotsOf(plan.Belfry).All(spot => world[spot].Wall == WallKind.Stone));
        }

        [Test]
        public void AHouseHasTimberWallsARoofAndTwoDoorways([Range(1, 8)] int seed)
        {
            Look(seed);

            foreach (Area house in plan.Houses)
                foreach (Spot spot in SpotsOf(house))
                {
                    bool isSide = spot.X == house.X || spot.X == house.Right;
                    BlockKind expected = spot.Y == 85 || isSide && spot.Y >= 83 ? BlockKind.HouseTimber : BlockKind.None;
                    if (spot.Y == 80)
                        Assert.IsTrue(IsSolid(spot.X, spot.Y), "the ground is its floor");
                    else
                        Assert.AreEqual(expected, world[spot].Kind, $"at {spot} of {house}");
                }
        }

        [Test]
        public void AboutAQuarterOfTheChambersSideWallsIsNotched()
        {
            int notched = 0, all = 0;
            for (int seed = 1; seed <= 8; seed++)
            {
                Look(seed);
                foreach (Chamber chamber in OpenChambers)
                    foreach (int x in new[] { chamber.Inside.X - 1, chamber.Inside.Right + 1 })
                        for (int y = chamber.Inside.Y; y <= chamber.Inside.Top; y++)
                        {
                            if (plan.Ways.Any(way => way.Space.Contains(new Spot(x, y))))
                                continue;
                            all++;
                            if (IsSolid(x, y))
                                continue;
                            notched++;
                            Assert.IsTrue(IsSolid(x, y - 1), $"the notch at {x}, {y} has a floor");
                        }
            }
            Assert.That(notched / (double)all, Is.InRange(0.12, 0.27));
        }

        [Test]
        public void EveryRubbleBlockLiesOnSomething([Range(1, 8)] int seed)
        {
            Look(seed);

            Spot[] rubble = SpotsWith(BlockKind.Rubble).ToArray();
            Assert.That(rubble.Length, Is.InRange(20 * 3, 30 * 8));
            foreach (Spot spot in rubble)
            {
                Assert.IsTrue(IsSolid(spot.X, spot.Y - 1), $"at {spot}");
                Assert.IsFalse(plan.Reserved.Any(place => place.Contains(spot)));
            }
        }

        [Test]
        public void SiltFillsTheFloorOfFourToSixLowerChambers([Range(1, 8)] int seed)
        {
            Look(seed);

            Assert.That(plan.SiltBeds.Count, Is.InRange(4, 6));
            Assert.AreEqual(plan.SiltBeds.Sum(bed => bed.Width * 3), SpotsWith(BlockKind.Silt).Count());
            foreach (Area bed in plan.SiltBeds)
            {
                Assert.AreEqual(3, bed.Height);
                Assert.That(bed.Width, Is.InRange(10, 14));
                Assert.IsTrue(SpotsOf(bed).All(spot => world[spot].Kind == BlockKind.Silt));
                Assert.AreEqual(1, OpenChambers.Count(chamber => !chamber.IsUpper && chamber.Inside.Y == bed.Top + 1
                    && chamber.Inside.X <= bed.X && chamber.Inside.Right >= bed.Right), "a floor of its own");
            }
        }

        [Test]
        public void StreamBedsLieOnTheFloorBesideTheSilt([Range(1, 8)] int seed)
        {
            Look(seed);

            Assert.That(plan.StreamBeds.Count, Is.InRange(3, 5));
            Assert.That(plan.StreamBeds.Sum(bed => bed.Width), Is.GreaterThanOrEqualTo(36), "room for every flat stone");
            foreach (Area bed in plan.StreamBeds)
            {
                Assert.That(bed.Width, Is.InRange(6, 10));
                Assert.AreEqual(1, OpenChambers.Count(chamber => !chamber.IsUpper && chamber.Inside.Y == bed.Y
                    && chamber.Inside.X <= bed.X && chamber.Inside.Right >= bed.Right));
                Assert.IsTrue(SpotsOf(bed).All(spot => At(spot.X, spot.Y - 1) != BlockKind.Silt));
            }
        }

        [Test]
        public void BrassLiesInSixteenVeinsAndColdIronInFive([Range(1, 8)] int seed)
        {
            Look(seed);

            List<Spot[]> brass = Pieces(BlockKind.BrassOre), iron = Pieces(BlockKind.ColdIronOre);
            Assert.AreEqual(16, brass.Count);
            Assert.AreEqual(5, iron.Count);
            foreach (Spot[] vein in brass)
                Assert.That(vein.Length, Is.InRange(10, 12));
            foreach (Spot[] vein in iron)
                Assert.That(vein.Length, Is.InRange(8, 11));
            Assert.That(brass.Min(vein => vein.Min(spot => spot.Y)), Is.GreaterThanOrEqualTo(15));
            Assert.That(iron.Max(vein => vein.Max(spot => spot.Y)), Is.LessThanOrEqualTo(14));
            Assert.That(brass.Count(vein => vein.All(spot => Math.Abs(spot.X - Start) <= 60)), Is.GreaterThanOrEqualTo(3));
            Assert.IsFalse(brass.SelectMany(vein => vein).Any(spot => plan.Reserved.Any(place => place.Contains(spot))));
        }

        // Which Blocks of a kind touch each other by a side.
        private List<Spot[]> Pieces(BlockKind kind)
        {
            var left = new HashSet<Spot>(SpotsWith(kind));
            var pieces = new List<Spot[]>();
            while (left.Count > 0)
            {
                var piece = new List<Spot> { left.First() };
                left.Remove(piece[0]);
                for (int i = 0; i < piece.Count; i++)
                    foreach ((int x, int y) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                        if (left.Remove(new Spot(piece[i].X + x, piece[i].Y + y)))
                            piece.Add(new Spot(piece[i].X + x, piece[i].Y + y));
                pieces.Add(piece.ToArray());
            }
            return pieces;
        }
    }
}
