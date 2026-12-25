using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The ways down into the Whitewood and the Singing Dunes, and the road below that leads home: slice 4 of
    /// docs/sandbox/ticket-lands-places.md. Out on top, home underneath.
    /// </summary>
    public sealed class SideRoadsTests
    {
        private const int Seeds = 40, Road = 120, High = 6;

        private static List<MadeWorld> worlds;

        // Made once for all the tests.
        private static List<MadeWorld> Worlds
        {
            get
            {
                if (worlds != null)
                    return worlds;
                worlds = new List<MadeWorld>();
                for (int seed = 1; seed <= Seeds; seed++)
                {
                    MadeWorld made = MeadowGroundTests.Make(seed);
                    Assert.IsNotNull(made.World, $"seed {seed}: {string.Join("; ", made.Failures)}");
                    worlds.Add(made);
                }
                return worlds;
            }
        }

        private static int SlotOf(int x) => (x - 16) / 48;

        // The chamber of a slot column whose floor is in one of the rows.
        private static Chamber ChamberAt(MadeWorld made, int slot, int least, int most) =>
            made.Plan.Chambers.Single(chamber => chamber.Slot == slot && chamber.Floor >= least && chamber.Floor <= most);

        private static Chamber OnTheRoad(MadeWorld made, int slot) => ChamberAt(made, slot, 120, 140);

        // From the World's edge to the City, whose chamber is the last.
        private static readonly int[][] Sides = { new[] { 0, 1, 2, 3, 4 }, new[] { 15, 14, 13, 12, 11 } };

        [Test]
        public void EachSideLandHasItsTwoWaysDownWhereItsPiecesMeet()
        {
            foreach (MadeWorld made in Worlds)
                CollectionAssert.AreEqual(SideLayout.Draw(made.Plan.Seed, made.Plan.Attempt).SelectMany(side => side.Shafts),
                    made.Plan.Entrances.Skip(3).Select(entrance => entrance.X), $"seed {made.Plan.Seed}");
        }

        [Test]
        public void WhoeverComesDownFindsTheRoadRightBelow()
        {
            foreach (MadeWorld made in Worlds)
                foreach (Area entrance in made.Plan.Entrances.Skip(3))
                {
                    int slot = SlotOf(entrance.X);
                    string at = $"seed {made.Plan.Seed}: {entrance}";
                    // The way from the highest row to the next runs in row 151.
                    Assert.AreEqual(1, made.Plan.Ways.Count(way => !way.IsShaft && way.Space.Y == 151 && SlotOf(way.Space.X) == slot), at);
                    int middle = OnTheRoad(made, slot).Inside.X + OnTheRoad(made, slot).Inside.Width / 2;
                    Assert.IsTrue(made.Plan.Ways.Any(way => way.IsShaft && way.Space.X == middle - 1 && way.Space.Y == Road && way.Space.Top == 150), at);
                }
        }

        [Test]
        public void TheRoadIsLevelAndSixHighFromTheWorldsEdgeToTheCity()
        {
            foreach (MadeWorld made in Worlds)
                foreach (int[] side in Sides)
                {
                    string of = $"seed {made.Plan.Seed}, from slot {side[0]}";
                    foreach (int slot in side.Take(4))
                        Assert.AreEqual(Road, OnTheRoad(made, slot).Floor, of);
                    // To the wall of the City's chamber, but for the last column if that one stands higher.
                    Area first = OnTheRoad(made, side[0]).Inside, city = OnTheRoad(made, side[4]).Inside;
                    bool isWest = side[0] == 0, isLevel = OnTheRoad(made, side[4]).Floor == Road;
                    int from = isWest ? first.X : city.Right + (isLevel ? 1 : 2), to = isWest ? city.X - (isLevel ? 1 : 2) : first.Right;
                    for (int x = from; x <= to; x++)
                    {
                        Block floor = made.World[new Spot(x, Road - 1)];
                        Assert.AreNotEqual(BlockKind.None, floor.Kind, $"{of}: a gap at {x}");
                        Assert.AreNotEqual(BlockKind.Sand, floor.Kind, $"{of}: sand at {x}");
                        for (int y = Road; y < Road + High; y++)
                            Assert.IsFalse(MeadowBurrowsTests.IsWhole(made.World, new Spot(x, y)), $"{of}: {x}, {y}");
                    }
                    foreach (Way way in made.Plan.Ways.Where(way => !way.IsShaft && way.Space.Y == Road && way.Space.X >= from && way.Space.Right <= to))
                        Assert.AreEqual(High, way.Space.Height, $"{of}: {way.Space}");
                }
        }

        [Test]
        public void NothingButTheStairIntoTheCityStandsInTheRoad()
        {
            foreach (MadeWorld made in Worlds)
                foreach (int[] side in Sides)
                    for (int i = 0; i < 4; i++)
                    {
                        Area one = OnTheRoad(made, side[i]).Inside, other = OnTheRoad(made, side[i + 1]).Inside;
                        int from = (one.X < other.X ? one : other).Right + 1, to = (one.X < other.X ? other : one).X - 1;
                        // Where the City begins, a stair of four columns stands beside its chamber.
                        if (i == 3 && side[0] == 0)
                            to -= 5;
                        else if (i == 3)
                            from += 5;
                        Assert.GreaterOrEqual(to, from, $"seed {made.Plan.Seed}");
                        for (int x = from; x <= to; x++)
                            for (int y = Road; y < Road + High; y++)
                                Assert.AreEqual(BlockKind.None, made.World[new Spot(x, y)].Kind, $"seed {made.Plan.Seed}: {x}, {y}");
                    }
        }

        [Test]
        public void AStairLeadsFromTheRoadIntoTheCity()
        {
            foreach (MadeWorld made in Worlds)
                foreach (int[] side in Sides)
                {
                    Chamber city = OnTheRoad(made, side[4]);
                    if (city.Floor == Road)
                        continue;
                    bool isWest = side[0] == 0;
                    int shaft = isWest ? city.Inside.X - 5 : city.Inside.Right + 2, wall = isWest ? city.Inside.X - 1 : city.Inside.Right + 1;
                    string at = $"seed {made.Plan.Seed}: {city.Inside}";
                    Assert.IsTrue(made.Plan.Ways.Any(way => way.IsShaft && way.Space.X == shaft && way.Space.Y == Road && way.Space.Top == city.Floor - 1), at);
                    for (int x = shaft; x < shaft + 4; x++)
                        Assert.AreEqual(BlockKind.Timber, made.World[new Spot(x, city.Floor - 1)].Kind, at);
                    Assert.IsTrue(made.Plan.Ways.Any(way => !way.IsShaft && way.Space.Y == city.Floor && way.Space.Height == 3 && way.Space.HasColumn(shaft)
                        && way.Space.HasColumn(wall)), at);
                }
        }

        [Test]
        public void EachChamberOfTheRoadHasAPlaceSixWideAndEightHighWithNothingInIt()
        {
            foreach (MadeWorld made in Worlds)
                foreach (int slot in Sides.SelectMany(side => side.Take(4)))
                {
                    Area inside = OnTheRoad(made, slot).Inside;
                    int free = 0, most = 0;
                    for (int x = inside.X; x <= inside.Right; x++)
                    {
                        free = Enumerable.Range(Road, 8).All(y => made.World[new Spot(x, y)].Kind == BlockKind.None) ? free + 1 : 0;
                        most = Math.Max(most, free);
                    }
                    Assert.GreaterOrEqual(most, 6, $"seed {made.Plan.Seed}: {inside}");
                }
        }

        [Test]
        public void TheCitysOwnChambersStandAsHighAsTheSeedDraws()
        {
            // Only the road is on one level.
            int[] floors = Worlds.SelectMany(made => Enumerable.Range(4, 8).Select(slot => OnTheRoad(made, slot).Floor)).ToArray();
            Assert.Greater(floors.Distinct().Count(), 5);
        }

        [Test]
        public void FromEachWayDownOneWalksToTheRoadAndBack()
        {
            foreach (MadeWorld made in Worlds)
                foreach (Area entrance in made.Plan.Entrances.Skip(3))
                {
                    // Nothing but the slot's own columns, so that no other way helps.
                    int slot = SlotOf(entrance.X);
                    var here = new Area(16 + slot * 48, Road - 1, 48, made.World.Height - Road);
                    Chamber chamber = OnTheRoad(made, slot);
                    CheckOnFoot(made, here, new Spot(entrance.X, entrance.Top + 1), new Spot(chamber.Inside.X, Road));
                }
        }

        // Where the way to the next chamber runs right under one, it has a Platform for a floor. Rare, so it is looked for.
        [Test]
        public void AWayDownKeepsItsFloorOverAnotherWay()
        {
            int over = 0;
            for (int seed = 1; seed <= 100; seed++)
            {
                MadeWorld made = MeadowGroundTests.Make(seed);
                foreach (Area entrance in made.Plan.Entrances)
                {
                    int floor = made.Plan.Chambers.Single(chamber => chamber.Slot == SlotOf(entrance.X) && chamber.Floor >= 156).Floor;
                    for (int x = entrance.X; x <= entrance.Right; x++)
                    {
                        var under = new Spot(x, floor - 1);
                        Assert.AreNotEqual(BlockKind.None, made.World[under].Kind, $"seed {seed}: {entrance}, nothing at {under}");
                        over += made.Plan.Ways.Any(way => !way.IsShaft && way.Space.Contains(under)) ? 1 : 0;
                    }
                }
            }
            Assert.Greater(over, 0);
        }

        [Test]
        public void ByTheRoadOneWalksFromEachOfItsChambersIntoTheCityAndBack()
        {
            foreach (MadeWorld made in Worlds)
                foreach (int[] side in Sides)
                {
                    // Only the rows of the road and its chambers: not the ways above it and below it.
                    Area first = OnTheRoad(made, side[0]).Inside, city = OnTheRoad(made, side[4]).Inside;
                    int left = Math.Min(first.X, city.X), right = Math.Max(first.Right, city.Right);
                    var here = new Area(left, Road - 1, right - left + 1, 151 - Road);
                    foreach (int slot in side.Take(4))
                        CheckOnFoot(made, here, new Spot(OnTheRoad(made, slot).Inside.X, Road), new Spot(city.X, city.Y));
                }
        }

        private static void CheckOnFoot(MadeWorld made, Area here, Spot from, Spot to)
        {
            string at = $"seed {made.Plan.Seed}: from {from} to {to}";
            Assert.IsTrue(Walker.IsStanding(made.World, from), $"{at}: nobody stands at the start");
            Assert.IsTrue(OnFoot(made.World, here, from).Contains(to), at);
            Assert.IsTrue(OnFoot(made.World, here, to).Contains(from), $"{at}, back");
        }

        // Where somebody comes who only walks, jumps up three and lets themselves down, one column at a time: without a pick,
        // a thread or a leap.
        private static HashSet<Spot> OnFoot(World world, Area here, Spot from)
        {
            var reached = new HashSet<Spot> { from };
            var next = new Queue<Spot>(reached);
            while (next.Count > 0)
            {
                Spot at = next.Dequeue();
                for (int up = 0; up <= 3 && !MeadowBurrowsTests.IsWhole(world, new Spot(at.X, at.Y + up + 1)); up++)
                    for (int x = at.X - 1; x <= at.X + 1; x++)
                        if (here.HasColumn(x) && !MeadowBurrowsTests.IsWhole(world, new Spot(x, at.Y + up + 1)))
                            for (int y = at.Y + up; y > here.Y && !MeadowBurrowsTests.IsWhole(world, new Spot(x, y)); y--)
                                if (Walker.IsStanding(world, new Spot(x, y)) && here.Contains(new Spot(x, y)) && reached.Add(new Spot(x, y)))
                                    next.Enqueue(new Spot(x, y));
            }
            return reached;
        }
    }
}
