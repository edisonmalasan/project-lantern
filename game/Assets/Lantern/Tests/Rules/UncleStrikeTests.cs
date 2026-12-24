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
            Says("Claps down, as a pancake", Uncle.ClapWarning, Say($"{Uncle.ClapLong} long, {Uncle.ClapHigh} high, beside him"), Say($"{Uncle.ClapOpen:0.0}"));

            Says("Rolls, as a ball", Uncle.RollWarning, Say($"{Uncle.BallSize} high, {Uncle.RollSpeed} a second"), Say($"{Uncle.Dizzy:0.0}, dizzy"));
            Says("Little flop, as three", Uncle.LittleWarning, Say($"Each {Uncle.LittleFar} forward, {Uncle.LittleHigh} high."), Say($"{Uncle.LittleOpen:0.0}"));
            Says("Bite, below half", Uncle.BiteWarning, Say($"Takes {Uncle.BiteSize} × {Uncle.BiteSize} out of the ground"), Say($"{Uncle.BiteOpen:0.0}"));
            StringAssert.Contains(Say($"over the edge of a hole at least {Uncle.StopsWide} wide and {Uncle.HidesDeep} deep"), text);
            StringAssert.Contains(Say($"**In a hole less than {Uncle.StopsWide} wide and at least {Uncle.HidesDeep} deep you are safe;**"), text);
            StringAssert.Contains(Say($"the ball limps: {Uncle.LimpSpeed} a second, dizzy for {Uncle.DizzyWithNotch} s."), text);
            StringAssert.Contains(Say($"***Little flop:*** an arc of {Uncle.LittleTakes} s."), text);
            StringAssert.Contains(Say($"ball {Uncle.BallSize} × {Uncle.BallSize}; each little uncle {Uncle.LittleSize} × {Uncle.LittleSize}."), text);

            string hill = string.Join(", ", Uncle.Hill.Select(box => $"{box.Wide} × {box.High}"));
            StringAssert.Contains($"hill {hill}; tower {Uncle.TowerWide} × {Uncle.TowerHigh}; pancake {Uncle.PancakeWide} × {Uncle.PancakeHigh};", text);
            StringAssert.Contains(Say($"**Setting takes {Uncle.Sets} s,** {Uncle.SetsHeld} s if somebody holds"), text);
            StringAssert.Contains(Say($"the others {Uncle.PipEvery} columns apart, each in {Uncle.PipFalls} s"), text);
            StringAssert.Contains(Say($"from his edge, {Uncle.ToppleHigh} high, in {Uncle.ToppleTakes} s. Then he lies there, {Uncle.ToppleLong} × {Uncle.ToppleHigh},"), text);
            StringAssert.Contains(Say($"the {Uncle.ClapLong} columns beyond his edge, on the side of the nearest player, {Uncle.ClapHigh} high, in {Uncle.ClapTakes} s."), text);
            StringAssert.Contains(Say($"{Uncle.PancakeWide + Uncle.ClapLong} × {Uncle.ClapHigh} in all; then he draws back to {Uncle.PancakeWide} × {Uncle.PancakeHigh}."), text);
            StringAssert.Contains(Say($"within {Uncle.ToppleNear} of the tower's edge, or {Uncle.ClapNear} of the pancake's."), text);
            StringAssert.Contains(Say($"they fall from {Uncle.PipsHighest} high at most."), text);
            StringAssert.Contains(Say($"the hole's width and {Uncle.HeapWider} more, at least {Uncle.HeapLeast}, and {Uncle.HeapHigh} high; as three little ones three heaps, each {Uncle.LittleSize} × {Uncle.HeapHigh}."), text);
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
                UncleFall.Topple(world, Green, at, right, false), UncleFall.Clap(world, Green, 16, at, right),
                new UnclePips(world, Green, 14, 9, at, new[] { 11 + 46 * (float)random.NextDouble() }),
                new UnclePour(world, Green, 14, at, right), new UncleRoll(world, Green, at, right, false),
                UncleFlop.Little(world, Green, at, right), new UncleBite(Green, 14, at, right)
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
            // On his way down his middle is at 39, and he is 3.75 high.
            Assert.IsFalse(Hurts(flop, 1.05f, X(42)), "He is still over them.");
            Assert.IsTrue(Hurts(flop, 1.05f, X(42), 25));
            Assert.IsFalse(Hurts(flop, 1.05f, X(48), 25), "There he comes only later.");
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
            Assert.AreEqual(48, pour.EndsAt);
            Assert.AreEqual(1 + 14 / 8f, pour.Stops, Close);
            Assert.IsTrue(EverHurts(pour, 45), "On the grass between them too.");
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
            // One put into its way after the warning began.
            world.Placed(44, 20);
            Assert.IsEmpty(pour.Shattered(world, 0, pour.Length));
        }

        [Test]
        public void TheHoleHeLeavesDoesNotCountThisTime()
        {
            Dig(33, 35, 15);
            Assert.AreEqual(UncleShape.Hill, UnclePour.Shape(world, Green, 4, 34.5f, true, 34).Shape, "There is no other.");
            Dig(45, 47, 18);
            var pour = new UnclePour(world, Green, 4, 34.5f, true, 34);
            Assert.AreEqual(new Area(45, 18, 3, 2), pour.Mould.Holes.Single().Area);
            Assert.AreEqual((34.5f, 48f), (Ends(pour.Warned).Item1, pour.EndsAt));
            Assert.AreEqual(UncleShape.Tower, UnclePour.Shape(world, Green, 14, 25, true).Shape, "Another time it does.");
        }

        // Such as a tower of rock that somebody left standing right under him.
        [Test]
        public void WhereTheGroundIsClosedUpToTheTopThereIsNoWave([Values] bool right)
        {
            for (int y = 20; y <= Green.Place.Top; y++)
                world[new Spot(right ? 34 : 33, y)] = new Block(BlockKind.Stone);
            var pour = new UnclePour(world, Green, 14, 34, right);
            Assert.IsEmpty(pour.Warned);
            Assert.IsEmpty(pour.Mould.Holes);
            Assert.AreEqual(pour.Stops + Uncle.Sets, pour.Length);
        }

        [Test]
        public void FromHighUpThePipsFallNoLonger()
        {
            float Top(int high) => new UnclePips(world, Green, 4, high, 20, new[] { 40.5f }).Warned.Max(strip => strip.TopLeft);
            Assert.AreEqual((29f, 29f, 23f), (Top(9), Top(13), Top(3)));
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

            Assert.AreEqual(right ? (36.15f, 48.85f) : (19.15f, 31.85f), Ends(topple.Warned));
            Assert.IsTrue(topple.Warned.All(strip => strip.BottomLeft == 20 && Math.Abs(strip.TopLeft - 21.85f) < Close));
            Assert.AreEqual((0.8f, 1.1f, 4.1f), (topple.Warning, (float)Math.Round(topple.Lands, 3), (float)Math.Round(topple.Length, 3)));
            Assert.AreEqual(6.1f, UncleFall.Topple(world, Green, 34, right, hasNotch: true).Length, Close);

            Assert.IsFalse(Hurts(topple, 0.95f, X(40)), "He is still over them.");
            Assert.IsFalse(Hurts(topple, 0.95f, X(40), 21), "Though they jump: he comes down from 13 high.");
            Assert.IsTrue(Hurts(topple, 1.095f, X(40)));
            Assert.IsTrue(Hurts(topple, 1.14f, X(40)));
            Assert.IsFalse(Hurts(topple, 1.16f, X(40)));
            Assert.IsFalse(EverHurts(topple, X(40), 22), "They jumped.");
            Assert.IsFalse(EverHurts(topple, X(34)));
            Assert.IsFalse(EverHurts(topple, X(28)));

            AssertIs(34, 4, 13, topple.BodyAt(1.05f));
            AssertIs(X(42.5f), 13, 2, topple.BodyAt(1.11f));
            AssertIs(X(42.5f), 13, 2, topple.BodyAt(4.0f));
            AssertIs(34, 4, 13, topple.BodyAt(topple.Length));
        }

        [Test]
        public void AtTheWallThereIsLessOfHim()
        {
            Assert.AreEqual((52.15f, 56.85f), Ends(UncleFall.Topple(world, Green, 50, true, false).Warned));
            Assert.AreEqual((11.15f, 15.85f), Ends(UncleFall.Topple(world, Green, 18, false, false).Warned));
            UncleFall clap = UncleFall.Clap(world, Green, 16, 44, true);
            Assert.AreEqual((52.15f, 56.85f), Ends(clap.Warned));
            AssertIs(46.5f, 21, 2, clap.BodyAt(1.31f));
        }

        [Test]
        public void WithoutRoomThereHeFallsToTheOtherSide()
        {
            Assert.AreEqual((53.15f, 56.85f), Ends(UncleFall.Topple(world, Green, 51, true, false).Warned));
            Assert.AreEqual((36.65f, 49.35f), Ends(UncleFall.Topple(world, Green, 51.5f, true, false).Warned));
            Assert.AreEqual((false, true, false), (UncleFall.Topple(world, Green, 51, true, false).HasTurned,
                UncleFall.Topple(world, Green, 51.5f, true, false).HasTurned, UncleFall.Topple(world, Green, 51.5f, false, false).HasTurned));
            StringAssert.Contains($"with less than {Uncle.LeastRoom} columns of room on the nearest player's side", Sheets.Read("docs/sandbox/boss-fights.md"));
            Assert.AreEqual((18.65f, 31.35f), Ends(UncleFall.Topple(world, Green, 16.5f, false, false).Warned));
            Assert.AreEqual((33.15f, 40.85f), Ends(UncleFall.Clap(world, Green, 16, 49, true).Warned));
            // With 2 columns at his left and 3 at his right he takes the 3.
            Assert.AreEqual((54.15f, 56.85f), Ends(UncleFall.Clap(world, Green, 41, 33.5f, true).Warned));
            Assert.AreEqual((54.15f, 56.85f), Ends(UncleFall.Clap(world, Green, 41, 33.5f, false).Warned));
        }

        [Test]
        public void APancakeClapsBesideHimAndDrawsBack([Values] bool right)
        {
            float X(float x) => right ? x : 68 - x;
            UncleFall clap = UncleFall.Clap(world, Green, 16, 34, right);

            Assert.AreEqual(right ? (42.15f, 49.85f) : (18.15f, 25.85f), Ends(clap.Warned));
            Assert.AreEqual((1f, 1.3f, 3.3f), (clap.Warning, (float)Math.Round(clap.Lands, 3), (float)Math.Round(clap.Length, 3)));
            Assert.IsTrue(Hurts(clap, 1.3f, X(46)));
            Assert.IsFalse(EverHurts(clap, X(46), 22));
            Assert.IsFalse(EverHurts(clap, X(41.5f), 23), "On his back.");
            Assert.IsFalse(EverHurts(clap, X(34)));
            AssertIs(34, 16, 3, clap.BodyAt(1.2f));
            AssertIs(X(38), 24, 2, clap.BodyAt(1.31f));
            AssertIs(X(38), 24, 2, clap.BodyAt(3.29f));
            AssertIs(34, 16, 3, clap.BodyAt(clap.Length));
        }

        [Test]
        public void BothBreakWhatWasPlacedThere()
        {
            world.Placed(40, 20).Placed(40, 23).Placed(30, 20).Natural(41, 20);
            CollectionAssert.AreEqual(new[] { new Spot(40, 20) }, UncleFall.Topple(world, Green, 34, true, false).Shattered(world, 0, 4));
            CollectionAssert.AreEqual(new[] { new Spot(40, 20) }, UncleFall.Clap(world, Green, 16, 30, true).Shattered(world, 0, 4));
        }

        // ---- Ball

        [Test]
        public void TheBallRollsToTheGardenWall([Values] bool right)
        {
            float X(float x) => right ? x : 68 - x;
            var roll = new UncleRoll(world, Green, 34, right, hasNotch: false);

            Assert.AreEqual((X(54.5f), false), (roll.EndsAt, roll.IsInHole));
            Assert.AreEqual(0.7f + 20.5f / 7, roll.Stops, Close);
            Assert.AreEqual(roll.Stops + 2, roll.Length, Close);
            Assert.AreEqual(right ? (31.65f, 56.85f) : (11.15f, 36.35f), Ends(roll.Warned));
            Assert.IsTrue(roll.Warned.All(strip => strip.BottomLeft == 20 && Math.Abs(strip.TopLeft - 24.85f) < Close));

            // After a second of rolling his middle is at 41.
            Assert.AreEqual(X(41), roll.XAt(1.7f), Close);
            Assert.IsTrue(Hurts(roll, 1.7f, X(43)));
            Assert.IsTrue(Hurts(roll, 1.7f, X(39)));
            Assert.IsFalse(Hurts(roll, 1.7f, X(44)));
            Assert.IsFalse(Hurts(roll, 1.7f, X(38)));
            Assert.IsFalse(Hurts(roll, 1.7f, X(41), 25), "They jumped over him.");
            Assert.IsFalse(Hurts(roll, roll.Stops + 0.1f, X(54.5f)), "He is dizzy.");
        }

        [Test]
        public void WithANotchHeLimps()
        {
            var roll = new UncleRoll(world, Green, 34, true, hasNotch: true);
            Assert.AreEqual(0.7f + 20.5f / 3.5f, roll.Stops, Close);
            Assert.AreEqual(roll.Stops + 3, roll.Length, Close);
        }

        [TestCase(4, 2, true)]
        [TestCase(5, 5, true)]
        [TestCase(3, 5, false)]
        [TestCase(5, 1, false)]
        public void HeDropsIntoAHoleThatIsLargeEnough(int wide, int deep, bool drops)
        {
            Dig(44, 43 + wide, 20 - deep);
            Assert.AreEqual((drops ? 44 : 54.5f, drops), (new UncleRoll(world, Green, 34, true, false).EndsAt, new UncleRoll(world, Green, 34, true, false).IsInHole));
            float edge = 44 + wide;
            Assert.AreEqual((drops ? edge : 13.5f, drops), (new UncleRoll(world, Green, 53, false, false).EndsAt, new UncleRoll(world, Green, 53, false, false).IsInHole));
        }

        [Test]
        public void IntoTheNearestOfThem()
        {
            Dig(48, 52, 15);
            Dig(40, 43, 17);
            Dig(20, 25, 15);
            Dig(12, 16, 15);
            Assert.AreEqual(40, new UncleRoll(world, Green, 34, true, false).EndsAt);
            Assert.AreEqual(26, new UncleRoll(world, Green, 34, false, false).EndsAt);
        }

        [Test]
        public void AHoleAtTheWallCountsToo()
        {
            Dig(53, 56, 15);
            Dig(11, 14, 15);
            Assert.AreEqual((53f, true), (new UncleRoll(world, Green, 34, true, false).EndsAt, new UncleRoll(world, Green, 34, true, false).IsInHole));
            Assert.AreEqual((15f, true), (new UncleRoll(world, Green, 34, false, false).EndsAt, new UncleRoll(world, Green, 34, false, false).IsInHole));
        }

        [Test]
        public void TheHoleHeCameOutOfDoesNotHoldHim([Values(0, 2.5f)] float beyondItsEdge)
        {
            Dig(40, 44, 15);
            Assert.AreEqual(54.5f, new UncleRoll(world, Green, 40 + beyondItsEdge, true, false).EndsAt);
            Assert.AreEqual(13.5f, new UncleRoll(world, Green, 45 - beyondItsEdge, false, false).EndsAt);
        }

        [Test]
        public void InANarrowHoleOneIsSafeIfItIsDeepEnough()
        {
            Dig(40, 42, 18);
            Dig(46, 47, 19);
            var roll = new UncleRoll(world, Green, 34, true, false);
            Assert.IsFalse(EverHurts(roll, 41.5f, 18));
            Assert.IsFalse(EverHurts(roll, 41.5f, 19), "Nor if they hop in there.");
            Assert.IsTrue(EverHurts(roll, 41.5f));
            Assert.IsTrue(EverHurts(roll, 47, 19));
        }

        [Test]
        public void WhatIsPlacedInHisWayBreaksAndDoesNotStopHim()
        {
            world.Placed(45, 20).Placed(45, 24).Placed(45, 25).Placed(30, 20);
            var roll = new UncleRoll(world, Green, 34, true, false);
            Assert.AreEqual(54.5f, roll.EndsAt);
            CollectionAssert.AreEquivalent(new[] { new Spot(45, 20), new Spot(45, 24) }, roll.Shattered(world, 0, roll.Length));
        }

        // ---- Three little ones

        [Test]
        public void ALittleOneFlopsAsTheBigOneButLess()
        {
            UncleFlop flop = UncleFlop.Little(world, Green, 34, true);
            Assert.AreEqual((37f, 0.6f, 0.9f, 1.9f), (flop.LandsAt, flop.Warning, (float)Math.Round(flop.Lands, 3), (float)Math.Round(flop.Length, 3)));
            Assert.AreEqual((35.65f, 38.35f), Ends(flop.Warned));
            Assert.AreEqual(22, flop.BodyAt(0.75f).Y - 1.5f, 0.01f);
            Assert.AreEqual((3f, 3f), (flop.BodyAt(0).Width, flop.BodyAt(0).Height));
            Assert.AreEqual(55.5f, UncleFlop.Little(world, Green, 54, true).LandsAt);
        }

        // ---- Bite

        [TestCase(34, true, 41)]
        [TestCase(34, false, 22)]
        [TestCase(34.5f, true, 42)]
        [TestCase(34.5f, false, 22)]
        [TestCase(48, true, 52)]
        [TestCase(20, false, 11)]
        public void HeBitesRightInFrontOfHim(float middle, bool right, int left) =>
            Assert.AreEqual(new Area(left, 15, 5, 5), new UncleBite(Green, 14, middle, right).Hole);

        [Test]
        public void ItHurtsForAMomentWhenTheWarningIsOver()
        {
            var bite = new UncleBite(Green, 14, 34, true);
            Assert.AreEqual(1.8f, bite.Length, Close);
            Assert.IsFalse(Hurts(bite, 0.79f, 43));
            Assert.IsTrue(Hurts(bite, 0.81f, 43));
            Assert.IsTrue(Hurts(bite, 0.81f, 43, 24));
            Assert.IsTrue(Hurts(bite, 0.81f, 43, 15), "In a hole that was there.");
            Assert.IsFalse(Hurts(bite, 0.81f, 43, 25));
            Assert.IsFalse(Hurts(bite, 0.81f, 40.5f));
            Assert.IsFalse(Hurts(bite, 0.86f, 43));
        }

        [Test]
        public void HeEatsWhatIsLeftOfTheGroundAndBreaksWhatWasPlaced()
        {
            Dig(41, 44, 16);
            world.Placed(41, 16).Placed(43, 22).Placed(43, 26);
            world[new Spot(45, 15)] = new Block(BlockKind.Frame);
            var bite = new UncleBite(Green, 14, 34, true);
            CollectionAssert.AreEquivalent(Enumerable.Range(41, 4).Select(x => new Spot(x, 15)).Concat(Enumerable.Range(16, 4).Select(y => new Spot(45, y))),
                bite.Eaten(world));
            CollectionAssert.AreEquivalent(new[] { new Spot(41, 16), new Spot(43, 22) }, bite.Shattered(world, 0, bite.Length));
        }

        private static void AssertIs(float x, float wide, float high, Body body)
        {
            Assert.AreEqual((wide, high), (body.Width, body.Height));
            Assert.AreEqual(x, body.X, Close);
            Assert.AreEqual(20 + high / 2, body.Y, Close);
        }
    }
}
