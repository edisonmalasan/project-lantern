using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMakerTests
    {
        private IEnumerable<Chamber> OpenChambers => plan.Chambers.Where(chamber => !chamber.IsSmallRoom);
        private bool IsSolid(int x, int y) => At(x, y) != BlockKind.None && world[new Spot(x, y)].Shape != BlockShape.Platform;
        private bool IsPlatform(int x, int y) => world[new Spot(x, y)].Shape == BlockShape.Platform;

        [Test]
        public void FourteenChambersFillTheSlots([Range(1, 8)] int seed)
        {
            Look(seed);

            Assert.AreEqual(14, OpenChambers.Count());
            Assert.AreEqual(16, plan.Chambers.Select(chamber => (chamber.Slot, chamber.IsUpper)).Distinct().Count());
            foreach (Chamber chamber in OpenChambers)
            {
                Area inside = chamber.Inside;
                Assert.That(inside.Width, Is.InRange(20, 40));
                Assert.That(inside.Height, Is.InRange(8, 14));
                Assert.That(inside.X, Is.GreaterThanOrEqualTo(8 + 48 * chamber.Slot + 3));
                Assert.That(inside.Right, Is.LessThanOrEqualTo(55 + 48 * chamber.Slot - 3));
                Assert.That(inside.Y, Is.GreaterThanOrEqualTo(chamber.IsUpper ? 44 : 18));
                Assert.That(inside.Top, Is.LessThanOrEqualTo(chamber.IsUpper ? 64 : 40));
                Assert.IsFalse(SpotsOf(inside).Any(spot => IsSolid(spot.X, spot.Y)), "nothing solid inside");
            }
        }

        [Test]
        public void TheTwoSmallRoomsAreInOneRowEachAndNotUnderAnEntrance([Range(1, 8)] int seed)
        {
            Look(seed);

            Chamber cellar = plan.Chambers.Single(chamber => chamber.IsSmallRoom && chamber.IsUpper);
            Chamber room = plan.Chambers.Single(chamber => chamber.IsSmallRoom && !chamber.IsUpper);
            Assert.AreEqual((24, 8), (cellar.Inside.Width, cellar.Inside.Height));
            Assert.AreEqual((10, 6), (room.Inside.Width, room.Inside.Height));
            Assert.AreNotEqual(cellar.Slot, room.Slot);
            foreach (Area entrance in plan.Entrances)
                foreach (int slot in new[] { cellar.Slot, room.Slot })
                    Assert.AreNotEqual(slot, (entrance.X - 8) / 48);
        }

        [Test]
        public void LedgesClimbInStepsAJumpCanTake([Range(1, 8)] int seed)
        {
            Look(seed);

            foreach (Chamber chamber in OpenChambers)
            {
                Area inside = chamber.Inside;
                int perRow = inside.Width >= 28 ? 2 : 1;
                int rows = Enumerable.Range(1, 3).Count(level => 3 * level + 1 < inside.Height);
                Assert.AreEqual(perRow * rows, chamber.Ledges.Count);
                foreach (Area ledge in chamber.Ledges)
                {
                    Assert.That(ledge.Width, Is.InRange(5, 8));
                    Assert.That(ledge.X, Is.GreaterThanOrEqualTo(inside.X));
                    Assert.That(ledge.Right, Is.LessThanOrEqualTo(inside.Right));
                    Assert.Contains(ledge.Y + 1 - inside.Y, new[] { 3, 6, 9 });
                    if (ledge.Y + 1 - inside.Y > 3)
                        Assert.IsTrue(chamber.Ledges.Any(below => below.Y == ledge.Y - 3 && below.ColumnsFrom(ledge) <= 4), "one to jump from");
                    Assert.IsTrue(SpotsOf(ledge).All(spot => IsPlatform(spot.X, spot.Y)
                        || plan.Finds.Any(find => find.Kind == FindKind.Hook && find.Spot == spot)));
                }
                foreach (var row in chamber.Ledges.GroupBy(ledge => ledge.Y).Where(row => row.Count() == 2))
                    Assert.That(row.First().ColumnsFrom(row.Last()), Is.GreaterThanOrEqualTo(1), "two ledges, not one long one");
            }
        }

        [Test]
        public void AWideChamberHasAHookInTheMiddle([Range(1, 8)] int seed)
        {
            Look(seed);

            foreach (Chamber chamber in plan.Chambers)
            {
                Find[] hooks = plan.Finds.Where(find => find.Kind == FindKind.Hook && chamber.Inside.Contains(find.Spot)).ToArray();
                Assert.AreEqual(chamber.Inside.Width >= 30 ? 1 : 0, hooks.Length);
                if (hooks.Length == 0)
                    continue;
                Assert.AreEqual(chamber.Inside.X + chamber.Inside.Width / 2, hooks[0].Spot.X);
                Assert.That(hooks[0].Spot.Y - chamber.Inside.Y, Is.InRange(5, 6));
                Assert.AreEqual(BlockKind.None, At(hooks[0].Spot.X, hooks[0].Spot.Y));
                Assert.IsFalse(chamber.Ledges.Any(ledge => ledge.Contains(hooks[0].Spot)), "in the middle of a ledge");
            }
        }

        // In the Worlds of the last four, only the tunnel of the entrance itself joins it to the chamber.
        [Test]
        public void AnEntranceLeadsIntoItsChamber([Values(1, 2, 3, 4, 5, 6, 7, 8, 335, 376, 432, 447)] int seed)
        {
            Look(seed);

            foreach (Area entrance in plan.Entrances)
            {
                Chamber chamber = plan.Chambers.Single(one => one.IsUpper && one.Slot == (entrance.X - 8) / 48);
                int from = Math.Min(entrance.X, chamber.Inside.X), to = Math.Max(entrance.Right, chamber.Inside.Right);
                foreach (Spot spot in SpotsOf(new Area(from, chamber.Inside.Y, to - from + 1, 3)))
                    Assert.IsFalse(IsSolid(spot.X, spot.Y), $"between the shaft and the chamber at {spot}");
                foreach (Spot spot in SpotsOf(new Area(entrance.X, chamber.Inside.Y, 4, 81 - chamber.Inside.Y)))
                    Assert.IsFalse(IsSolid(spot.X, spot.Y), $"in the shaft at {spot}");
            }
        }

        [Test]
        public void ASmallRoomIsOpenOnlyWhereATunnelComesInAtItsSide([Range(1, 30)] int seed)
        {
            Look(seed);

            foreach (Chamber room in plan.Chambers.Where(chamber => chamber.IsSmallRoom))
                foreach (Spot spot in SpotsOf(room.Inside.Around(1)))
                    if (!room.Inside.Contains(spot) && !(spot.Y >= room.Inside.Y && spot.Y < room.Inside.Y + 3))
                        Assert.IsTrue(IsSolid(spot.X, spot.Y), $"a hole at {spot}");
        }

        [Test]
        public void AboveAChamberIsStoneOrAWay([Range(1, 8)] int seed)
        {
            Look(seed);

            foreach (Chamber chamber in plan.Chambers)
                foreach (Spot spot in SpotsOf(new Area(chamber.Inside.X, chamber.Inside.Top + 1, chamber.Inside.Width, 2)))
                    if (!plan.Ways.Any(way => way.Space.Contains(spot)))
                        Assert.AreEqual(BlockKind.Stone, world[spot].Kind, $"at {spot}");
        }

        [Test]
        public void TunnelsAreThreeHighAndShaftsHaveAPlatformEveryThreeRows([Range(1, 8)] int seed)
        {
            Look(seed);

            Assert.That(plan.Ways.Count(way => way.IsShaft), Is.InRange(3 + 2 * 4, 3 + 2 * 6 + 14));
            foreach (Way way in plan.Ways)
            {
                Assert.IsFalse(SpotsOf(way.Space).Any(spot => IsSolid(spot.X, spot.Y)));
                if (!way.IsShaft)
                {
                    Assert.AreEqual(3, way.Space.Height);
                    continue;
                }
                Assert.AreEqual(4, way.Space.Width);
                int[] rows = Enumerable.Range(way.Space.Y, way.Space.Height)
                    .Where(y => Enumerable.Range(way.Space.X, 4).Count(x => IsPlatform(x, y)) >= 3).ToArray();
                // The near entrance is an open hole. A jump leads out of it from its highest platform.
                if (way.Space.Top == 80 && way.Space.X == plan.Entrances[0].X)
                    Assert.That(rows.Max(), Is.InRange(77, 79));
                else
                    Assert.Contains(way.Space.Top, rows, "a platform at the top");
                foreach (int row in rows)
                    Assert.IsTrue(row - way.Space.Y <= 2 || rows.Any(below => row - below >= 1 && row - below <= 3), $"nothing below {row} to climb from");
            }
        }

        // Fills the open space from the start like water that also runs up, and looks where it comes.
        [Test]
        public void OneOpenSpaceJoinsEverything([Range(1, 8)] int seed)
        {
            Look(seed);

            var seen = new HashSet<Spot> { plan.Start };
            var next = new Queue<Spot>(seen);
            while (next.Count > 0)
            {
                Spot spot = next.Dequeue();
                foreach (Spot side in new[] { new Spot(spot.X - 1, spot.Y), new Spot(spot.X + 1, spot.Y), new Spot(spot.X, spot.Y - 1), new Spot(spot.X, spot.Y + 1) })
                    if (world.Contains(side) && !IsSolid(side.X, side.Y) && seen.Add(side))
                        next.Enqueue(side);
            }
            foreach (Chamber chamber in plan.Chambers)
                Assert.IsTrue(seen.Contains(new Spot(chamber.Inside.X, chamber.Inside.Y)), $"chamber in slot {chamber.Slot}");
        }

        [Test]
        public void FourToSixWaysCrossFromTheUpperToTheLowerChambers([Range(1, 8)] int seed)
        {
            Look(seed);

            int[] slots = plan.Ways.Where(way => !way.IsShaft && way.Space.Y == 41).Select(way => (way.Space.X - 8) / 48).ToArray();

            Assert.That(slots.Length, Is.InRange(4, 6));
            Assert.AreEqual(slots.Length, slots.Distinct().Count());
        }
    }
}
