using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// The ice hall and the tomb stand as docs/sandbox/ticket-great-places.md draws them, which is read here from the sheet
    /// itself.
    /// </summary>
    public sealed class GreatPlacesTests
    {
        private const int Seeds = 40;

        private static readonly Dictionary<char, BlockKind> Letters = new Dictionary<char, BlockKind>
        {
            ['I'] = BlockKind.Ice, ['u'] = BlockKind.Sandstone, ['U'] = BlockKind.CutSandstone, ['-'] = BlockKind.Timber
        };

        private static readonly Dictionary<char, FindKind> Things = new Dictionary<char, FindKind> { ['p'] = FindKind.Pot, ['c'] = FindKind.Chest };

        // One of them in one World. Columns from 0 and rows from 1, as on the sheet.
        private sealed class Place
        {
            public MadeWorld Made;
            public Chamber Chamber;
            public string[] Rows;
            public bool IsHall => Chamber.Kind == ChamberKind.IceHall;
            // Of the hall, two columns of its wall are no inside.
            public int Left => Chamber.Inside.X - (IsHall ? 2 : 0);
            public bool IsFlipped;
            public int Low => -1;
            public int High => Low + Rows.Length - 1;
            public char At(int i, int row) => Rows[High - row][i];
            public Spot SpotOf(int i, int row) => new Spot(Left + (IsFlipped ? 39 - i : i), Chamber.Floor - 1 + row);
            public bool IsWay(int i, int row) => Made.Plan.Ways.Any(way => way.Space.Contains(SpotOf(i, row)));
            public string Of => $"seed {Made.Plan.Seed}: {Chamber.Kind} at {Chamber.Inside}" + (IsFlipped ? ", flipped" : "");
        }

        private static string[] Drawing(string name)
        {
            Match match = Regex.Match(Sheets.Read("docs/sandbox/ticket-great-places.md"), $"```place name={name} w=40 low=-1 [^\n]*\n([^`]*)```");
            Assert.IsTrue(match.Success, name);
            return match.Groups[1].Value.Trim().Split('\n');
        }

        private static List<Place> places;

        // Made once for all the tests.
        private static List<Place> Places
        {
            get
            {
                if (places != null)
                    return places;
                string[] hall = Drawing("hall"), tomb = Drawing("tomb");
                var all = new List<Place>();
                for (int seed = 1; seed <= Seeds; seed++)
                {
                    MadeWorld made = MeadowGroundTests.Make(seed);
                    foreach (Chamber chamber in made.Plan.Chambers.Where(chamber => chamber.IsGreatPlace))
                    {
                        var place = new Place { Made = made, Chamber = chamber, Rows = chamber.Kind == ChamberKind.IceHall ? hall : tomb };
                        // The chest tells which way round it is.
                        int row = Enumerable.Range(1, place.High).Single(one => place.Rows[place.High - one].Contains('c'));
                        Spot chest = place.SpotOf(place.Rows[place.High - row].IndexOf('c'), row);
                        place.IsFlipped = !made.Plan.Finds.Any(find => find.Kind == FindKind.Chest && find.Spot == chest);
                        all.Add(place);
                    }
                }
                return places = all;
            }
        }

        [Test]
        public void EachWorldHasOneHallInItsWhitewoodAndOneTombInItsDunes()
        {
            for (int seed = 1; seed <= Seeds; seed++)
            {
                WorldPlan plan = MeadowGroundTests.Make(seed).Plan;
                Place[] both = Places.Where(place => place.Made.Plan == plan).ToArray();
                CollectionAssert.AreEquivalent(new[] { ChamberKind.IceHall, ChamberKind.Tomb }, both.Select(place => place.Chamber.Kind), $"seed {seed}");
                bool isWhitewoodEast = SideLayout.Draw(plan.Seed, plan.Attempt).Single(side => side.IsEast).Land == SideLand.Whitewood;
                foreach (Place place in both)
                {
                    int slot = place.Chamber.Slot;
                    bool isEast = place.IsHall == isWhitewoodEast;
                    Assert.That(slot, isEast ? Is.InRange(12, place.IsHall ? 14 : 15) : Is.InRange(place.IsHall ? 1 : 0, 3), place.Of);
                    Assert.IsFalse(plan.Entrances.Any(entrance => (entrance.X - 16) / 48 == slot), $"{place.Of}: a way down comes there");
                    Assert.GreaterOrEqual(place.Left, 16 + 48 * slot + 3, place.Of);
                    Assert.LessOrEqual(place.Left + 39, 63 + 48 * slot - 3, place.Of);
                    Assert.AreEqual(place.IsHall ? (36, 10) : (40, 3), (place.Chamber.Inside.Width, place.Chamber.Inside.Height), place.Of);
                    Assert.AreEqual(place.IsHall ? 4 : 2, place.Chamber.Ledges.Count, place.Of);
                    Assert.That(place.Chamber.Floor, Is.InRange(156, place.IsHall ? 165 : 161), place.Of);
                }
            }
        }

        [Test]
        public void TheSeedDrawsWhereItIsAndWhichWayRound()
        {
            foreach (var kind in Places.GroupBy(place => place.IsHall))
            {
                Assert.AreEqual(2, kind.Select(place => place.IsFlipped).Distinct().Count());
                Assert.AreEqual(3, kind.Select(place => (place.Left - 16) % 48).Distinct().Count());
                Assert.GreaterOrEqual(kind.Select(place => place.Chamber.Slot).Distinct().Count(), 5);
                Assert.GreaterOrEqual(kind.Select(place => place.Chamber.Floor).Distinct().Count(), kind.Key ? 8 : 5);
            }
        }

        [Test]
        public void EveryBlockIsAsDrawnButForTheWaysIntoIt()
        {
            foreach (Place place in Places)
            {
                WallKind own = place.IsHall ? WallKind.FrozenSoil : WallKind.Sandstone;
                for (int row = place.Low; row <= place.High; row++)
                    for (int i = 0; i < 40; i++)
                    {
                        if (place.IsWay(i, row))
                            continue;
                        char letter = place.At(i, row);
                        Block block = place.Made.World[place.SpotOf(i, row)];
                        BlockKind wanted = Letters.TryGetValue(letter, out BlockKind kind) ? kind : BlockKind.None;
                        if (block.Kind != wanted || (block.Shape == BlockShape.Platform) != (letter == '-'))
                            Assert.Fail($"{place.Of}: {block.Kind}, {block.Shape} at {i}, {row}, drawn as {letter}");
                        Assert.AreEqual(own, block.Wall, $"{place.Of}: behind {i}, {row}");
                    }
            }
        }

        // Only at the doors, or through the middle of the floor.
        [Test]
        public void NoWayCutsIntoItAnywhereElse()
        {
            int fromUnder = 0;
            foreach (Place place in Places)
            {
                int middle = place.Chamber.Middle;
                foreach (Way way in place.Made.Plan.Ways)
                    for (int x = Math.Max(way.Space.X, place.Left); x <= Math.Min(way.Space.Right, place.Left + 39); x++)
                        for (int y = Math.Max(way.Space.Y, place.Chamber.Floor - 2); y <= Math.Min(way.Space.Top, place.Chamber.Floor + place.High - 1); y++)
                        {
                            bool isDoor = place.IsHall && y >= place.Chamber.Floor && y < place.Chamber.Floor + 3 && (x < place.Left + 2 || x > place.Left + 37);
                            bool isUnder = way.IsShaft && y < place.Chamber.Floor && x >= middle - 1 && x <= middle + 2;
                            fromUnder += isUnder ? 1 : 0;
                            Assert.IsTrue(isDoor || isUnder, $"{place.Of}: {way.Space}");
                        }
            }
            Assert.Greater(fromUnder, 0);
        }

        [Test]
        public void WhatIsDrawnInItIsThereAndNothingElse()
        {
            foreach (Place place in Places)
            {
                var drawn = new List<Find>();
                for (int row = place.Low; row <= place.High; row++)
                    for (int i = 0; i < 40; i++)
                        if (Things.TryGetValue(place.At(i, row), out FindKind kind))
                            drawn.Add(new Find(kind, place.SpotOf(i, row)));
                Assert.AreEqual(3, drawn.Count, place.Of);
                Find[] there = place.Made.Plan.Finds.Where(find => find.Spot.X >= place.Left && find.Spot.X <= place.Left + 39
                    && find.Spot.Y >= place.Chamber.Floor - 1 && find.Spot.Y < place.Chamber.Floor + place.High
                    // A pot may stand in a door, as in every way.
                    && !(find.Kind == FindKind.Pot && place.Made.Plan.Ways.Any(way => way.Space.Contains(find.Spot)))).ToArray();
                CollectionAssert.AreEquivalent(drawn.Select(find => (find.Kind, find.Spot)), there.Select(find => (find.Kind, find.Spot)), place.Of);
            }
        }

        [Test]
        public void OneWalksToItsChestAndItsPotsAndHomeWithoutDigging()
        {
            foreach (Place place in Places)
            {
                Walk walk = new Walker(place.Made.World, place.Made.Plan.Finds).From(place.Made.Plan.Start, digs: false);
                for (int row = 1; row <= place.High; row++)
                    for (int i = 0; i < 40; i++)
                        if (Things.ContainsKey(place.At(i, row)))
                            Assert.IsTrue(walk.ReachesAndReturns(place.SpotOf(i, row)), $"{place.Of}: to {i}, {row}");
                // Through it from one end to the other.
                foreach (int x in new[] { place.Left, place.Left + 39 })
                    Assert.IsTrue(walk.ReachesAndReturns(new Spot(x, place.Chamber.Floor)), $"{place.Of}: at column {x}");
            }
        }

        private static string[] Failures(MadeWorld made) => WorldCheck.Failures(made.World, made.Plan, WorldRecipe.Larger)
            .Where(line => line.StartsWith("C67:", StringComparison.Ordinal)).ToArray();

        [TestCase(ChamberKind.IceHall)]
        [TestCase(ChamberKind.Tomb)]
        public void AGreatPlaceThatIsNotAsDrawnFailsC67(ChamberKind kind)
        {
            // Never one that another test looks at: it is broken.
            MadeWorld made = WorldMaker.Make(1, WorldRecipe.Larger);
            Chamber chamber = made.Plan.Chambers.Single(one => one.Kind == kind);
            Place drawn = Places.Single(place => place.Made.Plan.Seed == 1 && place.Chamber.Kind == kind);
            CollectionAssert.IsEmpty(Failures(made));

            void Try(Action breaks, Action mends, string what)
            {
                breaks();
                Assert.AreEqual(1, Failures(made).Length, what);
                mends();
                CollectionAssert.IsEmpty(Failures(made), what);
            }
            void TryBlock(Spot spot, Block instead, string what)
            {
                Block old = made.World[spot];
                Try(() => made.World[spot] = instead, () => made.World[spot] = old, what);
            }

            // Its roof, its air and a ledge.
            TryBlock(drawn.SpotOf(20, drawn.High), new Block(BlockKind.Stone), "stone in the roof");
            TryBlock(drawn.SpotOf(20, 8), new Block(BlockKind.Ice), "a Block in its air");
            Area ledge = chamber.Ledges[0];
            TryBlock(new Spot(ledge.X, ledge.Y), default, "a gap in a ledge");
            TryBlock(new Spot(ledge.X, ledge.Y), new Block(BlockKind.Timber), "timber for a ledge");
            Find chest = made.Plan.Finds.Single(find => find.Kind == FindKind.Chest && Enumerable.Range(1, drawn.High).Any(row => Enumerable.Range(0, 40).Any(i => drawn.SpotOf(i, row) == find.Spot)));
            Try(() => made.Plan.Finds.Remove(chest), () => made.Plan.Finds.Add(chest), "no chest");
            Try(() => made.Plan.Chambers.Remove(chamber), () => made.Plan.Chambers.Add(chamber), "none of it");
            Try(() => made.Plan.Chambers.Add(chamber), () => made.Plan.Chambers.Remove(chamber), "two of it");
        }
    }
}
