using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;
using static Lantern.Tests.Rules.HushPlace;
using static Lantern.Tests.Rules.Strikes;

namespace Lantern.Tests.Rules
{
    /// <summary>What Great-Uncle Gulp does, on his green: docs/sandbox/boss-fights.md, sections 2 and 7.</summary>
    public sealed class UncleStrikeTests
    {
        // Between the walls lie the columns 11 to 56, and one stands at 20.
        private static readonly UncleGreen Green = new UncleGreen(new Area(10, 20, 48, 18), 19);

        private World world;

        [SetUp]
        public void AFlatGreen()
        {
            world = new World(70, 45);
            for (int x = 0; x < 70; x++)
                for (int y = 0; y < 20; y++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone);
        }

        private void Dig(int left, int right, int bottom, int top = 19)
        {
            for (int x = left; x <= right; x++)
                for (int y = bottom; y <= top; y++)
                    world[new Spot(x, y)] = default;
        }

        private static bool Hurts(BossStrike strike, float time, float x, float feet = 20) => Meets(strike.Hurting(time), Standing(x, feet));

        private static bool EverHurts(BossStrike strike, float x, float feet = 20)
        {
            for (float time = 0; time < strike.Length; time += 1 / 120f)
                if (Hurts(strike, time, x, feet))
                    return true;
            return false;
        }

        // ---- His numbers

        [Test]
        public void HisHealthIsThatOfTheBalance()
        {
            Match health = Regex.Match(Sheets.Read("tools/balance.json"), @"""name"": ""Great-Uncle Gulp"",[^}]*""health"": (\d+)");
            Assert.AreEqual(health.Groups[1].Value, Uncle.Health.ToString());
            CollectionAssert.AreEqual(new[] { 1050, 1400, 2100, 2800 }, Enumerable.Range(1, 4).Select(players => Boss.HealthFor(Uncle.Health, players)));
        }

        [Test]
        public void HisAttacksAreTheSheets()
        {
            string text = Sheets.Read("docs/sandbox/boss-fights.md");
            Dictionary<string, string[]> rows = Sheets.Table(text, "## 7. His numbers").ToDictionary(row => row[1]);
            void Says(string attack, float warning, string size, string open)
            {
                Assert.AreEqual(warning, float.Parse(rows[attack][2], CultureInfo.InvariantCulture), attack);
                StringAssert.StartsWith(size, rows[attack][4], attack);
                StringAssert.StartsWith(open, rows[attack][5], attack);
            }
            string Say(FormattableString words) => FormattableString.Invariant(words);

            Says("Flop", Uncle.FlopWarning, Say($"Falls {Uncle.FlopFar} forward, {Uncle.FlopHigh} high, in {Uncle.FlopTakes} s"), Say($"{Uncle.FlopOpen}"));
            Says("Pips", Uncle.PipsWarning, Say($"Six in a row, {Uncle.PipsApart} s apart, each mark 1 wide, {Uncle.PipEvery - 1} Blocks free"), Say($"{Uncle.PipsOpen}"));
            Assert.AreEqual(6, Uncle.Pips);
            Says("Pour", Uncle.PourWarning, Say($"A wave {Uncle.WaveHigh} high and {Uncle.WaveLong} long, up to {Uncle.PourFar} far at {Uncle.PourSpeed} a second"),
                Say($"{Uncle.Sets:0.0}, while he sets"));
            Says("Topples, as a tower", Uncle.ToppleWarning, Say($"{Uncle.ToppleLong} long, {Uncle.ToppleHigh} high"),
                Say($"{Uncle.ToppleOpen:0.0}, lying; {Uncle.ToppleOpenWithNotch:0.0} with a notch"));
            Says("Claps down, as a pancake", Uncle.ClapWarning, Say($"{Uncle.ClapLong} long, {Uncle.ClapHigh} high. Walks {Uncle.PancakeSpeed} a second"), Say($"{Uncle.ClapOpen:0.0}"));

            string hill = string.Join(", ", Uncle.Hill.Select(box => $"{box.Wide} × {box.High}"));
            StringAssert.Contains($"hill {hill}; tower {Uncle.TowerWide} × {Uncle.TowerHigh}; pancake {Uncle.PancakeWide} × {Uncle.PancakeHigh};", text);
            StringAssert.Contains(Say($"**Setting takes {Uncle.Sets} s,** {Uncle.SetsHeld} s if somebody holds"), text);
            StringAssert.Contains(Say($"the others {Uncle.PipEvery} columns apart, each in {Uncle.PipFalls} s"), text);
            StringAssert.Contains(Say($"{Uncle.ToppleHigh} high, in {Uncle.ToppleTakes} s. **Claps down:**"), text);
            StringAssert.Contains(Say($"{Uncle.ClapHigh} high, in {Uncle.ClapTakes} s. Both can be jumped."), text);
        }

        // ---- What is warned is what hurts

        [Test]
        public void WhatHurtsIsWhatWasWarned([Range(1, 60)] int seed)
        {
            var random = new Random(seed);
            for (int x = 11; x < 57; x++)
                switch (random.Next(8))
                {
                    case 0: Dig(x, x, 20 - random.Next(1, 7)); break;
                    case 1: Dig(x, Math.Min(56, x + random.Next(1, 7)), 20 - random.Next(1, 7)); break;
                    case 2: Dig(Math.Max(11, x - random.Next(9)), x, 16, 16); break;
                    case 3: world.Natural(x, 20, (BlockShape)random.Next(0, 6)); break;
                    case 4: world.Placed(x, 20).Placed(x, 21).Placed(x, 22 + random.Next(6)); break;
                }
            float at = 18 + 32 * (float)random.NextDouble();
            bool right = random.Next(2) == 0;
            foreach (BossStrike strike in new BossStrike[]
            {
                new UncleFlop(world, Green, 14, 9, at, right), new UncleFlop(world, Green, 8, 6, at, right),
                UncleFall.Topple(world, Green, at, right, false), UncleFall.Clap(world, Green, at, right),
                new UnclePips(world, Green, 14, 9, at, new[] { 11 + 46 * (float)random.NextDouble() }),
                new UnclePour(world, Green, 14, at, right)
            })
                WhatHurtsWasWarnedAndWhatIsWarnedHurts(strike);
        }

        // ---- Flop

        [Test]
        public void AFlopHurtsWhereHeLandsAndNobodyHePassesOver([Values] bool right)
        {
            float X(float x) => right ? x : 68 - x;
            var flop = new UncleFlop(world, Green, 14, 9, 34, right);

            Assert.AreEqual((X(42), 1.2f, 2.7f), (flop.LandsAt, (float)Math.Round(flop.Lands, 3), (float)Math.Round(flop.Length, 3)));
            Assert.AreEqual(right ? (35.15f, 48.85f) : (19.15f, 32.85f), Ends(flop.Warned));
            Assert.IsTrue(flop.Warned.All(strip => strip.BottomLeft == 20 && Math.Abs(strip.TopLeft - 28.85f) < Close));

            Assert.IsFalse(EverHurts(flop, X(30)), "Under him when he leaps.");
            Assert.IsFalse(Hurts(flop, 1.0f, X(42)), "He is right over them, 4 high.");
            Assert.IsTrue(Hurts(flop, 1.2f, X(42)));
            Assert.IsTrue(Hurts(flop, 1.24f, X(36)));
            Assert.IsTrue(Hurts(flop, 1.24f, X(48)));
            Assert.IsFalse(Hurts(flop, 1.26f, X(42)), "He lies there, and touching him does not hurt.");
            Assert.IsFalse(EverHurts(flop, X(49.5f)));
        }

        [Test]
        public void OnlyOnTheWayDown()
        {
            var flop = new UncleFlop(world, Green, 14, 9, 34, true);
            Assert.IsFalse(Hurts(flop, 0.99f, 38, 25), "He goes up through them.");
            Assert.IsTrue(Hurts(flop, 1.03f, 38, 25));
        }

        [Test]
        public void HisBoxFliesFromWhereHeStoodToWhereHeLands()
        {
            var flop = new UncleFlop(world, Green, 12, 8, 34, true);
            foreach ((float time, float x, float feet) in new[] { (0f, 34f, 20f), (0.8f, 34f, 20f), (0.9f, 36f, 23f), (1.0f, 38f, 24f), (1.2f, 42f, 20f), (2.7f, 42f, 20f) })
            {
                Body body = flop.BodyAt(time);
                Assert.AreEqual((12f, 8f), (body.Width, body.Height));
                Assert.AreEqual(x, body.X, 0.01f, $"at {time}");
                Assert.AreEqual(feet, body.Y - 4, 0.01f, $"at {time}");
            }
        }

        [Test]
        public void AtAGardenWallHeLandsAsNearAsItLetsHim()
        {
            Assert.AreEqual(50, new UncleFlop(world, Green, 14, 9, 46, true).LandsAt);
            Assert.AreEqual(18, new UncleFlop(world, Green, 14, 9, 22, false).LandsAt);
            Assert.AreEqual(53, new UncleFlop(world, Green, 8, 6, 50, true).LandsAt);
        }

        [Test]
        public void AHoleIsNoShelterFromAFlop()
        {
            Dig(44, 45, 14);
            var flop = new UncleFlop(world, Green, 14, 9, 34, true);
            Assert.IsTrue(Hurts(flop, flop.Lands, 45, 14));
        }

        [Test]
        public void WhatWasPlacedWhereHeLandsBreaksWhenHeIsThere()
        {
            world.Placed(45, 20).Placed(45, 21).Placed(50, 20).Natural(46, 20);
            var flop = new UncleFlop(world, Green, 14, 9, 34, true);
            Assert.IsEmpty(flop.Shattered(world, 0, 1.0f));
            CollectionAssert.AreEquivalent(new[] { new Spot(45, 20), new Spot(45, 21) }, flop.Shattered(world, 1.0f, flop.Length));
        }

        // ---- Pips

        private int[] Marks(float from, params float[] targets) =>
            new UnclePips(world, Green, 14, 9, from, targets).Warned.Select(strip => (int)strip.Left).ToArray();

        [Test]
        public void OnePipFallsWhereTheyStoodAndTheOthersInARowFromHim()
        {
            CollectionAssert.AreEqual(new[] { 28, 32, 36, 40, 44, 48 }, Marks(20, 40.5f));
            CollectionAssert.AreEqual(new[] { 38, 34, 30, 26, 22, 18 }, Marks(48, 30.5f));
            CollectionAssert.AreEqual(new[] { 27, 31, 35, 39, 43, 47 }, Marks(20, 27.5f), "Right at his edge.");
            CollectionAssert.AreEqual(new[] { 21, 25, 29, 33, 37, 41 }, Marks(20, 21.5f), "They stand in him.");
            CollectionAssert.AreEqual(new[] { 31, 35, 39, 43, 47, 51 }, Marks(18, 47.5f), "Always one behind them.");
        }

        [Test]
        public void NearTheWallTheRowBeginsNearerToHim()
        {
            CollectionAssert.AreEqual(new[] { 34, 38, 42, 46, 50, 54 }, Marks(18, 54.5f));
            CollectionAssert.AreEqual(new[] { 34, 38, 42, 46, 50, 54 }, Marks(18, 50.5f));
            CollectionAssert.AreEqual(new[] { 33, 29, 25, 21, 17, 13 }, Marks(50, 13.5f));
            CollectionAssert.AreEqual(new[] { 51, 55 }, Marks(43, 55.5f), "There is no room for more.");
        }

        [Test]
        public void TwoRowsLeaveTheSameRoomBetweenTwoPips([Range(1, 20)] int seed)
        {
            var random = new Random(seed);
            float At() => 11 + 46 * (float)random.NextDouble();
            int[] marks = Marks(18 + 32 * (float)random.NextDouble(), At(), At()).OrderBy(x => x).ToArray();
            CollectionAssert.AllItemsAreUnique(marks);
            Assert.IsTrue(marks.All(x => (x - marks[0]) % 4 == 0 && x >= 11 && x <= 56), string.Join(" ", marks));
        }

        [Test]
        public void TheSecondRowGoesTowardsTheSecondPlayer()
        {
            CollectionAssert.AreEqual(new[] { 41, 45, 49, 53, 25, 21, 17, 13 }, Marks(34, 45.5f, 20.5f));
        }

        [Test]
        public void TheyFallOneAfterTheOther()
        {
            var pips = new UnclePips(world, Green, 14, 9, 20, new[] { 40.5f });
            Assert.AreEqual(0.7f + 5 * 0.15f + 0.3f + 0.8f, pips.Length, Close);
            for (int i = 0; i < 6; i++)
            {
                float lands = 0.7f + i * 0.15f + 0.3f, x = 28.5f + 4 * i;
                Assert.IsFalse(Hurts(pips, lands - 0.15f, x), "It is still in the air.");
                Assert.IsTrue(Hurts(pips, lands, x));
                Assert.IsFalse(Hurts(pips, lands + 0.06f, x));
                Assert.IsFalse(EverHurts(pips, x + 2));
            }
            Assert.IsTrue(Hurts(pips, 0.71f, 28.5f, 27.5f), "It comes from as high as he is.");
        }

        [Test]
        public void ARoofOfTheWorldStopsAPipAndAPlacedBlockBreaks()
        {
            world.Natural(28, 23).Placed(32, 23);
            var pips = new UnclePips(world, Green, 14, 9, 20, new[] { 40.5f });
            Assert.IsFalse(EverHurts(pips, 28.5f));
            Assert.IsTrue(EverHurts(pips, 28.5f, 24));
            Assert.IsTrue(EverHurts(pips, 32.5f));
            CollectionAssert.AreEqual(new[] { new Spot(32, 23) }, pips.Shattered(world, 0, pips.Length));
        }

        // ---- Pour

        [Test]
        public void HisWaveRunsAlongTheGroundAndFourteenBeyondHisEdge([Values] bool right)
        {
            float X(float x) => right ? x : 68 - x;
            var pour = new UnclePour(world, Green, 14, 34, right);

            Assert.AreEqual(UncleShape.Hill, pour.Mould.Shape);
            Assert.AreEqual(right ? (34f, 55f) : (13f, 34f), Ends(pour.Warned));
            Assert.IsTrue(pour.Warned.All(strip => strip.BottomLeft == 20 && strip.TopRight == 21));
            Assert.AreEqual(1 + 21 / 8f, pour.Stops, Close);
            Assert.AreEqual(pour.Stops, pour.Arrives);
            Assert.AreEqual(pour.Stops + 2, pour.Length, Close);

            // After a second of running its front is at 42 and its tail at 39.
            Assert.IsFalse(Hurts(pour, 2, X(38.5f)));
            Assert.IsTrue(Hurts(pour, 2, X(39.5f)));
            Assert.IsTrue(Hurts(pour, 2, X(41.5f)));
            Assert.IsFalse(Hurts(pour, 2, X(42.5f)));
            Assert.IsFalse(Hurts(pour, 2, X(40), 21.01f), "They jumped.");
            Assert.IsFalse(EverHurts(pour, X(55.5f)));
        }

        [Test]
        public void NotBeyondTheGardenWalls()
        {
            Assert.AreEqual((48f, 57f), Ends(new UnclePour(world, Green, 14, 48, true).Warned));
            Assert.AreEqual((11f, 20f), Ends(new UnclePour(world, Green, 14, 20, false).Warned));
        }

        [Test]
        public void ItEndsInTheHoleHeStopsAt([Values] bool right)
        {
            float X(float x) => right ? x : 68 - x;
            if (right)
                Dig(45, 47, 15);
            else
                Dig(20, 22, 15);
            var pour = new UnclePour(world, Green, 14, 34, right);

            Assert.AreEqual(UncleShape.Tower, pour.Mould.Shape);
            Assert.AreEqual(right ? (34f, 48f) : (20f, 34f), Ends(pour.Warned));
            Assert.AreEqual(1 + 11 / 8f, pour.Arrives, Close);
            Assert.AreEqual(1 + 14 / 8f, pour.Stops, Close);
            Assert.AreEqual(pour.Stops + 2, pour.Length, Close);
            Assert.IsTrue(EverHurts(pour, X(46.5f), 15));
            Assert.IsFalse(EverHurts(pour, X(46.5f), 18), "Hanging in it is as good as jumping.");
            Assert.IsFalse(EverHurts(pour, X(49)));
        }

        [Test]
        public void OrInTheThirdOfThreeSmallOnes()
        {
            Dig(38, 39, 18);
            Dig(42, 43, 18);
            Dig(46, 47, 18);
            var pour = new UnclePour(world, Green, 14, 34, true);
            Assert.AreEqual(UncleShape.Three, pour.Mould.Shape);
            Assert.AreEqual((34f, 48f), Ends(pour.Warned));
            Assert.AreEqual(1 + 4 / 8f, pour.Arrives, Close);
        }

        [Test]
        public void ItRunsThroughADentAndOn()
        {
            Dig(40, 40, 17);
            var pour = new UnclePour(world, Green, 14, 34, true);
            Assert.AreEqual((34f, 55f), Ends(pour.Warned));
            Assert.IsTrue(EverHurts(pour, 40.5f, 17));
            Assert.IsFalse(EverHurts(pour, 40.5f));
        }

        [Test]
        public void InAHoleItGoesIntoEverySideTunnel([Values] bool right)
        {
            float X(float x) => right ? x : 68 - x;
            void Tunnel(int from, int to, int row)
            {
                for (int x = from; x <= to; x++)
                    Dig(right ? x : 67 - x, right ? x : 67 - x, row, row);
            }
            for (int row = 15; row < 20; row++)
                Tunnel(45, 47, row);
            Tunnel(48, 49, 17);
            Tunnel(43, 44, 16);
            var pour = new UnclePour(world, Green, 14, 34, right);
            Assert.AreEqual(new Area(right ? 43 : 18, 15, 7, 5), pour.Mould.Holes.Single().Area);
            CollectionAssert.AllItemsAreUnique(pour.Warned);

            // Its front is at the mouth, 45, after 11 of its 8 a second, and then runs both ways.
            float mouth = 1 + 11 / 8f;
            Assert.IsFalse(Hurts(pour, mouth - 0.1f, X(44), 16));
            Assert.IsTrue(Hurts(pour, mouth + 2 / 8f, X(44), 16));
            Assert.IsFalse(Hurts(pour, mouth + 5 / 8f, X(44), 16));
            Assert.IsTrue(Hurts(pour, mouth + 4 / 8f, X(48.5f), 17));
            Assert.IsTrue(EverHurts(pour, X(43.5f)), "On the grass over it all is as before.");
        }

        [Test]
        public void ALongTunnelBackLastsUntilTheWaveIsThroughIt()
        {
            Dig(45, 46, 18);
            Dig(20, 44, 18, 18);
            var pour = new UnclePour(world, Green, 14, 34, true);
            Assert.AreEqual(1 + (11 + 25 + 3) / 8f, pour.Length, Close);
            Assert.IsTrue(EverHurts(pour, 20.5f, 18));
        }

        [Test]
        public void AHoleUnderHimIsOnHisWay()
        {
            Dig(33, 35, 15);
            var pour = new UnclePour(world, Green, 14, 34, true);
            Assert.AreEqual(UncleShape.Tower, pour.Mould.Shape);
            Assert.AreEqual(1, pour.Arrives, Close);
            Assert.IsTrue(EverHurts(pour, 33.4f, 15));
        }

        [Test]
        public void ItClimbsOverBlocksAndBreaksNone()
        {
            world.Placed(40, 20).Placed(40, 21).Placed(40, 22);
            var pour = new UnclePour(world, Green, 14, 34, true);
            Assert.IsTrue(EverHurts(pour, 40.5f, 23));
            Assert.IsTrue(EverHurts(pour, 42.5f));
            Assert.IsEmpty(pour.Shattered(world, 0, pour.Length));
        }

        [Test]
        public void WhatIsDugAfterTheWarningChangesHisShapeAndNotTheWarning()
        {
            var pour = new UnclePour(world, Green, 14, 34, true);
            List<DangerStrip> before = pour.Warned.ToList();
            Dig(40, 42, 15);
            CollectionAssert.AreEqual(before, pour.Warned);
            Assert.AreEqual(UncleShape.Tower, UnclePour.Shape(world, Green, 14, 34, true).Shape);
        }

        // ---- Topple and clap

        [Test]
        public void ATowerTopplesToOneSide([Values] bool right)
        {
            float X(float x) => right ? x : 68 - x;
            UncleFall topple = UncleFall.Topple(world, Green, 34, right, hasNotch: false);

            Assert.AreEqual(right ? (35.15f, 44.85f) : (23.15f, 32.85f), Ends(topple.Warned));
            Assert.IsTrue(topple.Warned.All(strip => strip.BottomLeft == 20 && Math.Abs(strip.TopLeft - 21.85f) < Close));
            Assert.AreEqual((0.8f, 1.1f, 4.1f), (topple.Warning, (float)Math.Round(topple.Lands, 3), (float)Math.Round(topple.Length, 3)));
            Assert.AreEqual(6.1f, UncleFall.Topple(world, Green, 34, right, hasNotch: true).Length, Close);

            Assert.IsFalse(Hurts(topple, 0.95f, X(40)), "He is still over them.");
            Assert.IsTrue(Hurts(topple, 1.09f, X(40)));
            Assert.IsTrue(Hurts(topple, 1.14f, X(40)));
            Assert.IsFalse(Hurts(topple, 1.16f, X(40)));
            Assert.IsFalse(EverHurts(topple, X(40), 22), "They jumped.");
            Assert.IsFalse(EverHurts(topple, X(34)));
            Assert.IsFalse(EverHurts(topple, X(28)));

            AssertIs(34, 2, 10, topple.BodyAt(1.05f));
            AssertIs(X(40), 10, 2, topple.BodyAt(1.11f));
            AssertIs(X(40), 10, 2, topple.BodyAt(4.0f));
            AssertIs(34, 2, 10, topple.BodyAt(topple.Length));
        }

        [Test]
        public void AtTheWallThereIsLessOfHim()
        {
            Assert.AreEqual((51.15f, 56.85f), Ends(UncleFall.Topple(world, Green, 50, true, false).Warned));
            Assert.AreEqual((11.15f, 16.85f), Ends(UncleFall.Topple(world, Green, 18, false, false).Warned));
        }

        [Test]
        public void APancakeTurnsOver([Values] bool right)
        {
            float X(float x) => right ? x : 68 - x;
            UncleFall clap = UncleFall.Clap(world, Green, 34, right);

            Assert.AreEqual(right ? (38.15f, 45.85f) : (22.15f, 29.85f), Ends(clap.Warned));
            Assert.AreEqual((1f, 1.3f, 3.3f), (clap.Warning, (float)Math.Round(clap.Lands, 3), (float)Math.Round(clap.Length, 3)));
            Assert.IsTrue(Hurts(clap, 1.3f, X(42)));
            Assert.IsFalse(EverHurts(clap, X(42), 22));
            Assert.IsFalse(EverHurts(clap, X(34)));
            AssertIs(34, 8, 2, clap.BodyAt(1.2f));
            AssertIs(X(42), 8, 2, clap.BodyAt(1.31f));
            AssertIs(X(42), 8, 2, clap.BodyAt(clap.Length));
            Assert.AreEqual((49.15f, 56.85f), Ends(UncleFall.Clap(world, Green, 50, true).Warned));
        }

        [Test]
        public void BothBreakWhatWasPlacedThere()
        {
            world.Placed(40, 20).Placed(40, 23).Placed(30, 20).Natural(41, 20);
            CollectionAssert.AreEqual(new[] { new Spot(40, 20) }, UncleFall.Topple(world, Green, 34, true, false).Shattered(world, 0, 4));
            CollectionAssert.AreEqual(new[] { new Spot(40, 20) }, UncleFall.Clap(world, Green, 34, true).Shattered(world, 0, 4));
        }

        private static void AssertIs(float x, float wide, float high, Body body)
        {
            Assert.AreEqual((wide, high), (body.Width, body.Height));
            Assert.AreEqual(x, body.X, Close);
            Assert.AreEqual(20 + high / 2, body.Y, Close);
        }
    }
}
