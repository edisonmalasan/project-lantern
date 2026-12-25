using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Loose ground and ores of the larger World: slice 2b-2c of docs/sandbox/ticket-lands-maker.md, with the numbers of
    /// first-world-maker.md, section 11.
    /// </summary>
    public sealed class CityGroundTests
    {
        [Test]
        public void LooseGroundAndOresOfSeedsOneToAHundredAreAsTheSheetSays()
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                MadeWorld made = MeadowGroundTests.Make(seed);
                string of = $"seed {seed}";
                Assert.IsNotNull(made.World, of);
                var spots = new Dictionary<BlockKind, List<Spot>>();
                foreach (BlockKind kind in new[] { BlockKind.Silt, BlockKind.Rubble, BlockKind.BrassOre, BlockKind.ColdIronOre })
                    spots.Add(kind, new List<Spot>());
                for (int x = 0; x < 800; x++)
                    for (int y = 0; y < 240; y++)
                        if (spots.TryGetValue(made.World[new Spot(x, y)].Kind, out List<Spot> there))
                            there.Add(new Spot(x, y));
                CheckSilt(made, spots[BlockKind.Silt], of);
                CheckStreams(made, of);
                CheckRubble(made, spots[BlockKind.Rubble], of);
                CheckOres(made, spots[BlockKind.BrassOre], spots[BlockKind.ColdIronOre], of);
            }
        }

        // The floor that a bed is part of, in one of the two lower rows.
        private static Chamber ChamberOver(WorldPlan plan, Area bed, int floor, string of) =>
            plan.Chambers.Where(chamber => !chamber.IsSmallRoom && !chamber.IsUpper && chamber.Floor == floor
                && chamber.Inside.X <= bed.X && chamber.Inside.Right >= bed.Right).SingleOrDefault()
            ?? throw new AssertionException($"{of}: {bed} is in no chamber of the lower rows");

        private static void CheckSilt(MadeWorld made, List<Spot> silt, string of)
        {
            WorldPlan plan = made.Plan;
            Assert.That(plan.SiltBeds.Count, Is.InRange(16, 24), of);
            Assert.AreEqual(plan.SiltBeds.Sum(bed => bed.Width * 3), silt.Count, of);
            // One in a chamber. A second one only where there would be fewer than 16.
            if (plan.SiltBeds.Select(bed => ChamberOver(plan, bed, bed.Top + 1, of)).Distinct().Count() < plan.SiltBeds.Count)
                Assert.AreEqual(16, plan.SiltBeds.Count, of);
            foreach (Area bed in plan.SiltBeds)
            {
                Assert.That(bed.Width, Is.InRange(10, 14), of);
                Assert.AreEqual(3, bed.Height, of);
                Assert.IsTrue(silt.Count(bed.Contains) == bed.Width * 3, $"{of}: {bed}");
                // It fills in no way.
                Assert.IsFalse(plan.Ways.Any(way => way.Space.ColumnsFrom(bed) < 0 && way.Space.Y <= bed.Top && way.Space.Top >= bed.Y),
                    $"{of}: {bed} is in a way");
            }
        }

        private static void CheckStreams(MadeWorld made, string of)
        {
            WorldPlan plan = made.Plan;
            Assert.That(plan.StreamBeds.Count, Is.InRange(12, 20), of);
            Assert.GreaterOrEqual(plan.StreamBeds.Sum(bed => bed.Width), 110, $"{of}: room for every flat stone");
            Assert.AreEqual(plan.StreamBeds.Count, plan.StreamBeds.Select(bed => ChamberOver(plan, bed, bed.Y, of)).Distinct().Count(), of);
            foreach (Area bed in plan.StreamBeds)
            {
                Assert.That(bed.Width, Is.InRange(6, 10), of);
                for (int x = bed.X; x <= bed.Right; x++)
                {
                    var under = new Spot(x, bed.Y - 1);
                    Assert.IsTrue(MeadowBurrowsTests.IsWhole(made.World, under), $"{of}: {bed} runs over a way down");
                    Assert.AreNotEqual(BlockKind.Silt, made.World[under].Kind, $"{of}: {bed}");
                }
            }
        }

        private static void CheckRubble(MadeWorld made, List<Spot> rubble, string of)
        {
            Assert.That(rubble.Count, Is.InRange(80 * 3, 120 * 8), of);
            // The Caverns run on under both side lands.
            Assert.IsTrue(rubble.Any(spot => spot.X < 208) && rubble.Any(spot => spot.X > 591), of);
            var beside = new HashSet<Spot>();
            foreach (Way way in made.Plan.Ways)
            {
                Area around = way.Space.Around(1);
                for (int x = around.X; x <= around.Right; x++)
                    for (int y = around.Y; y <= around.Top; y++)
                        beside.Add(new Spot(x, y));
            }
            foreach (Spot spot in rubble)
            {
                Assert.IsTrue(MeadowBurrowsTests.IsWhole(made.World, new Spot(spot.X, spot.Y - 1)), $"{of}: nothing under {spot}");
                Assert.IsFalse(made.Plan.Reserved.Any(place => place.Contains(spot)), $"{of}: {spot} is in a reserved place");
                Assert.IsFalse(beside.Contains(spot), $"{of}: a way hangs on {spot}");
                // Only in the ground of the City and the Caverns.
                Assert.Less(spot.Y, spot.X >= 208 && spot.X <= 591 ? 177 : 108, $"{of}: {spot}");
            }
        }

        private static void CheckOres(MadeWorld made, List<Spot> brass, List<Spot> iron, string of)
        {
            // The Mother Lode has more, which GreatPlacesTests knows.
            Area[] greatPlaces = GreatPlacesTests.WholesOf(made.World, made.Plan);
            brass = brass.Where(spot => !greatPlaces.Any(place => place.Contains(spot))).ToList();
            Assert.That(brass.Count, Is.InRange(640, 768), of);
            Assert.That(iron.Count, Is.InRange(160, 220), of);
            int[] veins = Veins(brass), ironVeins = Veins(iron);
            Assert.AreEqual(64, veins.Length, of);
            Assert.AreEqual(20, ironVeins.Length, of);
            Assert.IsTrue(veins.All(size => size >= 10 && size <= 12), of);
            Assert.IsTrue(ironVeins.All(size => size >= 8 && size <= 11), of);
            Assert.GreaterOrEqual(brass.Min(spot => spot.Y), 42, of);
            Assert.LessOrEqual(iron.Max(spot => spot.Y), 38, of);
            Assert.GreaterOrEqual(brass.Count(spot => Math.Abs(spot.X - 400) <= 60), 30, $"{of}: three veins near the start");
            foreach (Spot spot in brass)
            {
                Assert.IsFalse(made.Plan.Reserved.Any(place => place.Contains(spot)), $"{of}: {spot} is in a reserved place");
                Assert.IsFalse(spot.X >= 208 && spot.X <= 591 && spot.Y >= 177, $"{of}: {spot} is in the Meadow");
            }
        }

        // How large each piece is, whose Blocks touch by a side.
        private static int[] Veins(List<Spot> spots)
        {
            var left = new HashSet<Spot>(spots);
            var sizes = new List<int>();
            foreach (Spot first in spots)
            {
                if (!left.Remove(first))
                    continue;
                var piece = new List<Spot> { first };
                for (int i = 0; i < piece.Count; i++)
                    foreach ((int x, int y) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                        if (left.Remove(new Spot(piece[i].X + x, piece[i].Y + y)))
                            piece.Add(new Spot(piece[i].X + x, piece[i].Y + y));
                sizes.Add(piece.Count);
            }
            return sizes.ToArray();
        }
    }
}
