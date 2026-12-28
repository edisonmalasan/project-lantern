using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Slice 2 of docs/sandbox/ticket-small-world.md: the shafts of the seed, the search for the nooks and the World
    /// turned round.
    /// </summary>
    public sealed class SmallPlanTests
    {
        private const int Attempts = 20;

        // The first attempt that works out, as the World maker will take it.
        private static SmallPlan Draw(int seed, bool isMirrored, out int attempt)
        {
            for (attempt = 0; attempt < Attempts; attempt++)
            {
                SmallPlan plan = SmallPlan.Draw((ulong)seed, attempt, isMirrored, out string why);
                Assert.AreEqual(plan == null, why != null, $"seed {seed}, attempt {attempt}: {why}");
                if (plan != null)
                    return plan;
            }
            Assert.Fail($"Seed {seed} has no Plan in {Attempts} attempts.");
            return null;
        }

        private static SmallPlace Of(SmallPlan plan, string name) => plan.Places.Single(place => place.Name == name);
        private static string Lines(IEnumerable<SmallPlace> places) => string.Join("\n", places);

        private static SmallPlace Room(int x, int y, int width, int height, SmallKind kind = SmallKind.Footprint) =>
            new SmallPlace(kind, "room", new Area(x, y, width, height), SmallSide.Both);

        // --- The seed's part ---

        [Test]
        public void TheStartMovesWithTheSideOfTheDarkWood()
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 40; seed++)
            {
                SmallPlan plan = Draw(seed, false, out int attempt);
                IReadOnlyList<MeadowPart> parts = MeadowLayout.Draw((ulong)seed, attempt).Parts;
                int wood = parts.Single(part => part.Kind == MeadowKind.DarkWood).X;
                string expected = wood < 400
                    ? "(905, 421), pocket (902, 410) to (908, 416), Crumb (905, 412), Belfry (995, 419) to (1026, 435)"
                    : "(885, 421), pocket (882, 410) to (888, 416), Crumb (885, 412), Belfry (975, 419) to (1006, 435)";
                Assert.AreEqual(expected, $"{plan.Start}, pocket {plan.CrumbPocket}, Crumb {plan.Crumb}, Belfry {plan.Belfry}", $"seed {seed}");
                seen.Add(expected);

                // The Meadow's own ways down move with what is round them.
                CollectionAssert.AreEqual(parts.Where(part => part.ShaftX != null).Select(part => part.ShaftX + (part.ShaftX <= wood ? 485 : 505)),
                    Enumerable.Range(1, 3).Select(i => (int?)Of(plan, $"meadow_shaft_{i}").Bounds.X), $"seed {seed}");
            }
            Assert.AreEqual(2, seen.Count);
        }

        [Test]
        public void ALandDrawnOnTheOtherSideIsTurnedRound()
        {
            var seen = new HashSet<bool>();
            for (int seed = 1; seed <= 40; seed++)
            {
                SmallPlan plan = Draw(seed, false, out int attempt);
                foreach (SideLayout side in SideLayout.Draw((ulong)seed, attempt))
                {
                    // Counted from the World's edge, which is west of the Whitewood and east of the Dunes here.
                    IEnumerable<int> fromTheEdge = side.Shafts.Select(x => side.IsEast ? 800 - x - 4 : x);
                    bool isWhitewood = side.Land == SideLand.Whitewood;
                    string land = isWhitewood ? "whitewood" : "dunes";
                    CollectionAssert.AreEqual(fromTheEdge.Select(x => isWhitewood ? 482 + x : 508 + 800 - x - 4).OrderBy(x => x),
                        new[] { Of(plan, land + "_shaft_1").Bounds.X, Of(plan, land + "_shaft_2").Bounds.X }, $"seed {seed}, {land}");
                    seen.Add(side.IsEast == isWhitewood);
                }
            }
            Assert.AreEqual(2, seen.Count);
        }

        [TestCase(530, 515, TestName = "TheIceHallToTheEast")]
        [TestCase(552, 561, TestName = "TheIceHallToTheWest")]
        [TestCase(538, 561, TestName = "AsNearOnBothSidesItTakesTheOneNearerToTheStart")]
        [TestCase(515, 515, TestName = "OneColumnBesideTheIceHallIsEnough")]
        [TestCase(516, 515, TestName = "NoColumnBesideTheIceHallIsTooFew")]
        [TestCase(560, 561, TestName = "NorOnItsOtherSide")]
        [TestCase(743, 771, TestName = "TheDarkSquare")]
        [TestCase(658, 658, TestName = "NothingInTheWay")]
        [TestCase(579, 579, TestName = "OneColumnBesideTheWayToRare1")]
        [TestCase(595, 595, TestName = "OneColumnBesideItsLanding")]
        public void AShaftGoesDownBesideARoom(int x, int footX)
        {
            SmallShaft shaft = SmallShaft.Among(SmallPlaces.All, "shaft", x, 905, out string why);
            Assert.IsNull(why);
            Assert.AreEqual((x, footX), (shaft.X, shaft.FootX));
        }

        [Test]
        public void AsNearOnBothSidesTheStartMayBeToTheWestToo()
        {
            SmallShaft shaft = SmallShaft.Among(new[] { Room(520, 385, 40, 14) }, "shaft", 538, 100, out _);
            Assert.AreEqual(515, shaft.FootX);
        }

        [TestCase(SmallKind.LaterHall)]
        [TestCase(SmallKind.Basin)]
        public void AShaftGoesRoundWhatIsKeptForLaterToo(SmallKind kind) =>
            Assert.AreEqual(515, SmallShaft.Among(new[] { Room(520, 385, 40, 14, kind) }, "shaft", 530, 905, out _)?.FootX);

        [Test]
        public void AShaftThatTurnsAsideHasThreeParts()
        {
            Assert.AreEqual("Road s (658, 350) to (661, 420) Both", Lines(new SmallShaft("s", 658, 658).Ways()));
            Assert.AreEqual("Road s (530, 402) to (533, 420) Top\nRoad s_drift (515, 402) to (533, 405) Both\nRoad s_foot (515, 350) to (518, 402) Bottom",
                Lines(new SmallShaft("s", 530, 515).Ways()));
            Assert.AreEqual("Road s_drift (552, 402) to (564, 405) Both", Lines(new SmallShaft("s", 552, 561).Ways().Skip(1).Take(1)));
        }

        // These four are all that the Whitewood can have there.
        [TestCase(580)]
        [TestCase(586)]
        [TestCase(588)]
        [TestCase(594)]
        public void AShaftAcrossTheWayToRare1EndsTheAttempt(int x)
        {
            Assert.IsNull(SmallShaft.Among(SmallPlaces.All, "shaft", x, 905, out string why));
            StringAssert.Contains("would cut rare_1_", why);
        }

        [Test]
        public void AShaftStaysOutOfARoomAtTheSurface()
        {
            // Here its upper part would cut the room, which does not turn aside.
            Assert.IsNull(SmallShaft.Among(new[] { Room(500, 418, 10, 10) }, "shaft", 505, 905, out string why));
            Assert.AreEqual("shaft at 505 would cut room", why);
        }

        // --- The search, on made-up tables ---

        private static SmallPlace Nook(string name, int x, int y) => new SmallPlace(SmallKind.Nook, name, new Area(x, y, 4, 3), SmallSide.Both);
        private static NookWindow Window(string name, int x, int y, int width = 1, int height = 1) => new NookWindow(name, new Area(x, y, width, height));
        private static SmallShaft Shaft(int x) => new SmallShaft("shaft", x, x);

        private static readonly SmallPlace Street = new SmallPlace(SmallKind.Road, "street", new Area(10, 350, 1900, 7), SmallSide.Both);

        // What stands where, or why it does not work out.
        private static string Search(SmallPlace[] places, NookWindow[] windows, params SmallShaft[] shafts)
        {
            IReadOnlyList<SmallPlace> found = SmallPlan.PlaceNooks(places, windows, shafts, out string why);
            Assert.AreEqual(found == null, why != null);
            return why ?? string.Join(", ", found.Select(one => $"{one.Name} {new Spot(one.Bounds.X, one.Bounds.Y)}"));
        }

        [Test]
        public void OnARoadTheLeftOfTwoAsNearIsFirst()
        {
            NookWindow[] windows = { Window("flame_1", 50, 351, 100) };
            Assert.AreEqual("flame_1 (100, 351)", Search(new[] { Street, Nook("flame_1", 100, 351) }, windows));
            Assert.AreEqual("flame_1 (96, 351)", Search(new[] { Street, Nook("flame_1", 100, 351), Room(100, 351, 4, 3) }, windows));
            Assert.AreEqual("flame_1 (104, 351)", Search(new[] { Street, Nook("flame_1", 100, 351), Room(98, 351, 6, 3) }, windows));
            Assert.AreEqual("there is no room for flame_1", Search(new[] { Street, Nook("flame_1", 100, 351), Room(50, 351, 103, 1) }, windows),
                "It never leaves the row of its road.");
        }

        [Test]
        public void InACellarTheLowerRowIsFirst()
        {
            NookWindow[] windows = { Window("flame_1", 50, 395, 100, 21) };
            Assert.AreEqual("flame_1 (100, 397), flame_1_way (24, 396)",
                Search(new[] { Nook("flame_1", 100, 400), Room(100, 400, 4, 3) }, windows, Shaft(20)), "Up to 403 is as far.");
        }

        [TestCase(56, 145, "West (60, 399) to (99, 402)", TestName = "40AndTheEastOne41")]
        [TestCase(55, 144, "East (104, 399) to (143, 402)", TestName = "41AndTheEastOne40")]
        [TestCase(56, 144, "West (60, 399) to (99, 402)", TestName = "BothAsNear")]
        public void ACellarHasItsWayToTheNearestShaft(int west, int east, string expected)
        {
            IReadOnlyList<SmallPlace> found = SmallPlan.PlaceNooks(new[] { Nook("flame_1", 100, 400) }, new[] { Window("flame_1", 50, 395, 100, 21) },
                new[] { Shaft(east), Shaft(west) }, out _);
            Assert.AreEqual(2, found.Count);
            Assert.AreEqual(found[0].Side, found[1].Side, "The mouth is where the way is.");
            Assert.AreEqual($"flame_1_way for flame_1: {expected}", $"{found[1].Name} for {found[1].For}: {found[1].Side} {found[1].Bounds}");
        }

        [Test]
        public void AWayGoesToThePartOfTheShaftThatIsInItsRow()
        {
            SmallPlace[] places = { Nook("flame_1", 100, 400) };
            NookWindow[] windows = { Window("flame_1", 100, 400, 1, 2) };
            Assert.AreEqual("flame_1 (100, 400), flame_1_way (60, 399)", Search(places, windows, new SmallShaft("shaft", 30, 56)));
            // With its floor at 402 it meets the drift between the two parts.
            Assert.AreEqual("flame_1 (100, 403), flame_1_way (34, 402)",
                Search(new[] { Nook("flame_1", 100, 403) }, new[] { Window("flame_1", 100, 403, 1, 2) }, new SmallShaft("shaft", 30, 20)));
        }

        [Test]
        public void FourColumnsOfFloorLieBeforeAShaft()
        {
            SmallPlace[] places = { Nook("flame_1", 100, 400) };
            NookWindow[] windows = { Window("flame_1", 50, 395, 100, 21) };
            Assert.AreEqual("flame_1 (100, 400), flame_1_way (96, 399)", Search(places, windows, Shaft(92)));
            Assert.AreEqual("flame_1 (101, 400), flame_1_way (97, 399)", Search(places, windows, Shaft(93)));
        }

        [Test]
        public void NothingLiesAcrossAWay()
        {
            SmallPlace cellar = Nook("flame_1", 100, 400);
            NookWindow window = Window("flame_1", 100, 400, 1, 2);
            Assert.AreEqual("there is no room for flame_1", Search(new[] { cellar, Room(70, 380, 5, 60) }, new[] { window }, Shaft(20)));
            // A nook after it does not stand in its way, and its way does not go through a nook before it.
            SmallPlace[] two = { cellar, Nook("rare_1", 30, 400) };
            Assert.AreEqual("there is no room for rare_1", Search(two, new[] { window, Window("rare_1", 30, 400) }, Shaft(20)));
            Assert.AreEqual("there is no room for flame_1", Search(two, new[] { Window("rare_1", 30, 400), window }, Shaft(20)));
        }

        [Test]
        public void ANookKeepsOutOfTheSeedsShafts()
        {
            Assert.AreEqual("flame_1 (96, 351)", Search(new[] { Street, Nook("flame_1", 100, 351) }, new[] { Window("flame_1", 50, 351, 100) }, Shaft(100)));
        }

        [Test]
        public void OnlyItsOwnLandingMayHoldANook()
        {
            SmallPlace Landing(string isFor) => new SmallPlace(SmallKind.Approach, "landing", new Area(98, 399, 6, 4), SmallSide.West, isFor);
            NookWindow[] windows = { Window("rare_1", 100, 400) };
            Assert.AreEqual("rare_1 (100, 400)", Search(new[] { Nook("rare_1", 100, 400), Landing("rare_1") }, windows));
            Assert.AreEqual("there is no room for rare_1", Search(new[] { Nook("rare_1", 100, 400), Landing("rare_2") }, windows));
        }

        [Test]
        public void OnlyTheRoadUnderItsFeetMayHoldANook()
        {
            SmallPlace[] places = { Nook("flame_1", 100, 351), Room(10, 348, 300, 7, SmallKind.Road) };
            Assert.AreEqual("there is no room for flame_1", Search(places, new[] { Window("flame_1", 100, 351) }));
            // And none holds one in a cellar, which has its own way.
            places = new[] { Nook("flame_1", 100, 400), Room(100, 399, 30, 6, SmallKind.Road) };
            Assert.AreEqual("there is no room for flame_1", Search(places, new[] { Window("flame_1", 100, 400, 1, 2) }, Shaft(20)));
        }

        // The nook has columns 500 to 503 and rows 351 to 353.
        [TestCase(523, 351, false, TestName = "20ToTheEast")]
        [TestCase(524, 351, true, TestName = "21ToTheEast")]
        [TestCase(471, 351, false, TestName = "20ToTheWest")]
        [TestCase(470, 351, true, TestName = "21ToTheWest")]
        [TestCase(500, 373, false, TestName = "20Up")]
        [TestCase(500, 374, true, TestName = "21Up")]
        [TestCase(500, 322, false, TestName = "20Down")]
        [TestCase(500, 321, true, TestName = "21Down")]
        [TestCase(523, 373, false, TestName = "20ToTheEastAnd20Up")]
        public void ALaterHallKeepsMoreThan20(int x, int y, bool isEnough)
        {
            SmallPlace[] places = { Nook("flame_1", 500, 351), Room(x, y, 10, 10, SmallKind.LaterHall) };
            Assert.AreEqual(isEnough ? "flame_1 (500, 351)" : "there is no room for flame_1", Search(places, new[] { Window("flame_1", 500, 351) }));
        }

        [TestCase("flame_1", "flame_2", 149, 79, false)]
        [TestCase("flame_1", "flame_2", 150, 0, true)]
        [TestCase("flame_1", "flame_2", 0, 80, true)]
        [TestCase("rare_1", "wick_2", 149, 59, false)]
        [TestCase("rare_1", "wick_2", 150, 0, true)]
        [TestCase("rare_1", "wick_2", 0, 60, true)]
        [TestCase("flame_1", "rare_1", 59, 39, false)]
        [TestCase("flame_1", "rare_1", 60, 0, true)]
        [TestCase("flame_1", "rare_1", 0, 40, true)]
        [TestCase("rare_1", "flame_1", 59, 39, false)]
        [TestCase("rare_1", "flame_1", 60, 0, true)]
        [TestCase("rare_1", "flame_1", 0, 40, true)]
        public void TwoFindsAreFarEnoughAcrossOrUp(string one, string other, int across, int up, bool isEnough)
        {
            foreach (int side in new[] { -1, 1 })
            {
                int x = 500 + side * across, y = 200 + side * up;
                string found = Search(new[] { Nook(one, 500, 200), Nook(other, x, y) }, new[] { Window(one, 500, 200), Window(other, x, y) });
                Assert.AreEqual(isEnough ? $"{one} (500, 200), {other} ({x}, {y})" : $"there is no room for {other}", found);
                // The wick on its hook counts like one that was placed.
                if (other != "wick_2")
                    continue;
                var hook = new SmallPlace(SmallKind.Wick, "wick_1", new Area(x, y, 1, 1), SmallSide.Both);
                Assert.AreEqual(isEnough, !Search(new[] { Nook(one, 500, 200), hook }, new[] { Window(one, 500, 200) }).StartsWith("there is no"));
            }
        }

        [Test]
        public void TheOneBeforeStepsBackAndNoOther()
        {
            // Flame 1 tries 200, 199 and then 201, which is the first to be 150 from the other.
            NookWindow wide = Window("flame_1", 150, 351, 100), only = Window("flame_2", 51, 351);
            SmallPlace[] places = { Street, Nook("flame_1", 200, 351), Nook("flame_2", 51, 351), Nook("rare_1", 1000, 351) };
            Assert.AreEqual("flame_1 (201, 351), flame_2 (51, 351)", Search(places, new[] { wide, only }));
            Assert.AreEqual("flame_1 (201, 351), flame_2 (51, 351), rare_1 (1000, 351)", Search(places, new[] { wide, only, Window("rare_1", 1000, 351) }));
            Assert.AreEqual("there is no room for flame_2", Search(places, new[] { wide, Window("rare_1", 1000, 351), only }));
        }

        // --- Whole Plans ---

        // The rules of the ticket in the test's own words, for one Plan of either side.
        private static string Fault(SmallPlan plan, string[] ofTheSeed)
        {
            int Gap(int from, int to, int otherFrom, int otherTo) => otherFrom > to ? otherFrom - to : from > otherTo ? from - otherTo : 0;
            int Across(Area a, Area b) => Gap(a.X, a.Right, b.X, b.Right);
            int Up(Area a, Area b) => Gap(a.Y, a.Top, b.Y, b.Top);
            bool Meet(Area a, Area b) => Across(a, b) == 0 && Up(a, b) == 0;

            SmallPlace[] nooks = plan.Places.Where(place => place.Kind == SmallKind.Nook).ToArray();
            SmallPlace[] ways = plan.Places.Where(place => ofTheSeed.Contains(place.Name)).ToArray();
            if (nooks.Length != 23)
                return $"{nooks.Length} nooks";
            foreach (SmallPlace one in nooks.Concat(ways))
                if (one.Bounds.X < 2 || one.Bounds.Right > 1997 || one.Bounds.Y < 2 || one.Bounds.Top > 597)
                    return $"{one} is in the edge";
                else if (Meet(one.Bounds, plan.Belfry) || Meet(one.Bounds, plan.CrumbPocket))
                    return $"{one} cuts the Belfry or Crumb's pocket";

            foreach (SmallPlace nook in nooks)
                foreach (SmallPlace place in plan.Places)
                {
                    bool isItsOwn = place == nook || place.For == nook.Name
                        || place.Name == (nook.Bounds.Y == 351 ? "road_street" : nook.Bounds.Y == 141 ? "road_lower_caverns" : "");
                    if (!isItsOwn && Meet(nook.Bounds, place.Bounds))
                        return $"{nook} is in {place}";
                    if (place.Kind == SmallKind.LaterHall && Across(nook.Bounds, place.Bounds) <= 20 && Up(nook.Bounds, place.Bounds) <= 20)
                        return $"{nook} is too near {place}";
                }

            // 276 pairs.
            SmallPlace[] finds = nooks.Append(plan.Places.Single(place => place.Kind == SmallKind.Wick)).ToArray();
            for (int i = 0; i < finds.Length; i++)
                for (int j = 0; j < i; j++)
                {
                    Spot a = plan.FootOf(finds[i]), b = plan.FootOf(finds[j]);
                    int flames = (finds[i].Name.StartsWith("flame") ? 1 : 0) + (finds[j].Name.StartsWith("flame") ? 1 : 0);
                    if (Math.Abs(a.X - b.X) < (flames == 1 ? 60 : 150) && Math.Abs(a.Y - b.Y) < (flames == 2 ? 80 : flames == 1 ? 40 : 60))
                        return $"{finds[i]} is too near {finds[j]}";
                }

            // Every shaft goes from the surface to the street without a gap.
            foreach (SmallPlace shaft in ways.Where(way => way.Kind == SmallKind.Road && !way.Name.EndsWith("_drift") && !way.Name.EndsWith("_foot")))
            {
                SmallPlace foot = ways.SingleOrDefault(way => way.Name == shaft.Name + "_foot"), drift = ways.SingleOrDefault(way => way.Name == shaft.Name + "_drift");
                if (shaft.Bounds.Top != 420 || (foot ?? shaft).Bounds.Y != 350
                    || foot != null && !(Meet(shaft.Bounds, drift.Bounds) && Meet(drift.Bounds, foot.Bounds)))
                    return $"{shaft} does not reach the street";
            }
            foreach (SmallPlace way in ways)
                foreach (SmallPlace place in plan.Places)
                    if (place.Kind != SmallKind.Road && !ways.Contains(place) && Meet(way.Bounds, place.Bounds))
                        return $"{way} cuts {place}";

            foreach (string name in new[] { "flame_1", "flame_2" })
            {
                Area nook = nooks.Single(one => one.Name == name).Bounds, way = ways.Single(one => one.For == name).Bounds;
                if (way.Y != nook.Y - 1 || Across(way, nook) != 1 || way.Width < 4
                    || !ways.Any(shaft => shaft.Kind == SmallKind.Road && Across(way, shaft.Bounds) == 1 && shaft.Bounds.Y <= way.Y && shaft.Bounds.Top >= way.Y))
                    return $"{name} has no way to a shaft";
            }
            return null;
        }

        [Test]
        public void SeedsOneTo200HaveAWholePlanEitherWayRound()
        {
            string[] table = SmallPlaces.All.Select(place => place.Name).ToArray();
            int turned = 0, thrownAway = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                SmallPlan plan = Draw(seed, false, out int attempt), other = Draw(seed, true, out int otherAttempt);
                string of = $"seed {seed}, attempt {attempt}";
                Assert.AreEqual(attempt, otherAttempt, of);
                thrownAway += attempt;
                Assert.AreEqual((false, true), (plan.Mirrored, other.Mirrored));
                CollectionAssert.AreEqual(table, plan.Places.Take(table.Length).Select(place => place.Name), of);

                string[] ofTheSeed = plan.Places.Skip(table.Length).Select(place => place.Name).ToArray();
                Assert.AreEqual(9, ofTheSeed.Count(name => !name.EndsWith("_drift") && !name.EndsWith("_foot")), $"{of}: seven shafts and two ways");
                Assert.IsNull(Fault(plan, ofTheSeed), of);
                Assert.IsNull(Fault(other, ofTheSeed), $"{of}, turned round");

                Assert.AreEqual(Lines(plan.Places.Select(place => place.Mirrored())), Lines(other.Places), of);
                Assert.AreEqual((SmallPlaces.Mirrored(plan.Start), SmallPlaces.Mirrored(plan.Crumb)), (other.Start, other.Crumb), of);
                Assert.AreEqual($"{SmallPlaces.Mirrored(plan.Belfry)} {SmallPlaces.Mirrored(plan.CrumbPocket)}", $"{other.Belfry} {other.CrumbPocket}", of);
                CollectionAssert.AreEqual(plan.Places.Select(place => SmallPlaces.Mirrored(plan.FootOf(place))), other.Places.Select(other.FootOf), of);
                Assert.AreEqual(string.Join(" ", plan.Basins.Select(basin => basin.Mirrored())), string.Join(" ", other.Basins), of);

                SmallPlan drawn = SmallPlan.Draw((ulong)seed, attempt, out _);
                turned += drawn.Mirrored ? 1 : 0;
                Assert.AreEqual(Lines((drawn.Mirrored ? other : plan).Places), Lines(drawn.Places), of);
            }
            // The seed draws the side.
            Assert.That(turned, Is.InRange(70, 130));
            // About one attempt in four has a shaft across the way to rare 1.
            Assert.That(thrownAway, Is.InRange(35, 110));
        }

        // These numbers may change only when a change is meant to change the Small Worlds.
        [TestCase(1ul, 1782798964175470227ul)]
        [TestCase(2ul, 12007467212440668052ul)]
        [TestCase(42ul, 16589780614906454902ul)]
        public void TheSameSeedGivesTheSamePlanForEver(ulong seed, ulong expected)
        {
            SmallPlan plan = null;
            for (int attempt = 0; plan == null; attempt++)
                plan = SmallPlan.Draw(seed, attempt, out _);
            string all = $"{plan.Mirrored} {plan.Start} {plan.Crumb} {plan.Belfry} {plan.CrumbPocket}\n{Lines(plan.Places)}\n{string.Join("\n", plan.Basins)}";
            ulong number = 14695981039346656037;
            foreach (char one in all)
                number = unchecked((number ^ one) * 1099511628211);
            Assert.AreEqual(expected, number, all);
        }
    }
}
