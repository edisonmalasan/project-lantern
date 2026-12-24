using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>Old Hush's numbers against the sheets and today's fight, and his place.</summary>
    public sealed class HushTests
    {
        private const string Sheet = "docs/sandbox/bosses-and-their-weapons.md";

        [Test]
        public void HisHealthIsThatOfTheBalance()
        {
            Match health = Regex.Match(Sheets.Read("tools/balance.json"), @"""name"": ""Old Hush"",[^}]*""health"": (\d+)");

            Assert.AreEqual(Number(health.Groups[1].Value), Hush.Health);
            StringAssert.Contains("a boss has 1⅓, 2 and 2⅔ times the health", Sheets.Read("docs/sandbox/balance.md"));
            CollectionAssert.AreEqual(new[] { 1050, 1400, 2100, 2800 }, Enumerable.Range(1, 4).Select(Hush.HealthFor));
        }

        [Test]
        public void TheClapperHasAQuarterOfItRoundedUpFromTheHalf()
        {
            Match row = Regex.Match(Sheets.Read(Sheet), @"\*\*The Clapper\*\* \| A quarter, halves rounded up: (\d+), (\d+), (\d+), (\d+) for one to four");

            CollectionAssert.AreEqual(row.Groups.Cast<Group>().Skip(1).Select(group => int.Parse(group.Value)),
                Enumerable.Range(1, 4).Select(Hush.ClapperFor));
        }

        [Test]
        public void NobodyAndFiveDoNotFight([Values(0, 5, -1)] int players)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Hush.HealthFor(players));
            Assert.Throws<ArgumentOutOfRangeException>(() => Hush.ClapperFor(players));
        }

        // Until the game asks these rules, the fight of today has its own file: both must say the same.
        [TestCase("hangHeight", Hush.HangHeight)]
        [TestCase("slamWarningSeconds", Hush.SlamWarning)]
        [TestCase("slamRaise", Hush.SlamRaise)]
        [TestCase("slamDropSeconds", Hush.SlamDrop)]
        [TestCase("slamStuckSeconds", Hush.SlamStuck)]
        [TestCase("slamRiseSeconds", Hush.SlamRise)]
        [TestCase("slamStuckHeight", Hush.SlamStuckHeight)]
        [TestCase("waveSpeed", Hush.WaveSpeed)]
        [TestCase("sweepWarningSeconds", Hush.SweepWarning)]
        [TestCase("sweepSpeed", Hush.SweepSpeed)]
        [TestCase("sweepHeight", Hush.SweepHeight)]
        [TestCase("sweepRiseSeconds", Hush.SweepRise)]
        [TestCase("sweepSpeedAfterClapper", Hush.SweepFasterWithoutClapper)]
        [TestCase("tollWarningSeconds", Hush.TollWarning)]
        [TestCase("ringSpacingSeconds", Hush.RingSpacing)]
        [TestCase("ringSpeed", Hush.RingSpeed)]
        [TestCase("ringThickness", Hush.RingThickness)]
        [TestCase("ringReach", Hush.RingReach)]
        [TestCase("ringGapDegrees", Hush.GapDegrees)]
        [TestCase("snareCooldownSeconds", Hush.SnareAgainAfter)]
        [TestCase("firstSnareSeconds", Hush.FirstSnare)]
        public void HisAttacksAreAsInTodaysFight(string name, float number) =>
            Assert.AreEqual(Number(Regex.Match(Settings, $@"\n  {name}: ([\d.]+)\n").Groups[1].Value), number);

        [Test]
        public void HeAndHisWavesAreAsLargeAsInTodaysFight()
        {
            StringAssert.Contains(FormattableString.Invariant($"bellSize: {{x: {Hush.Width}, y: {Hush.Height}}}"), Settings);
            StringAssert.Contains(FormattableString.Invariant($"waveSize: {{x: {Hush.WaveWidth}, y: {Hush.WaveHeight}}}"), Settings);
        }

        [Test]
        public void HisHallIsAsLargeAsTheSheetSaysAndHeHangsInItsMiddle()
        {
            HushHall hall = HushPlace.Hall;

            StringAssert.Contains($"**Inside:** {hall.Inside.Width} × {hall.Inside.Height} ·",
                Sheets.Read("docs/sandbox/boss-rooms.md").Split(new[] { "### Old Hush" }, StringSplitOptions.None)[1]);
            Assert.AreEqual((16, 11), (hall.Inside.X, hall.Inside.Y));
            Assert.AreEqual((30f, 11f), (hall.Middle, hall.Floor));
        }

        [TestCase(30, 11.4f, true, false)]
        [TestCase(16.1f, 11.4f, true, false)]
        [TestCase(15.9f, 11.4f, true, true)]
        [TestCase(14.1f, 13.9f, true, true)]
        [TestCase(13.9f, 11.4f, false, false)]
        [TestCase(43.9f, 11.4f, true, false)]
        [TestCase(44.1f, 11.4f, true, true)]
        [TestCase(45.9f, 13.9f, true, true)]
        [TestCase(46.1f, 11.4f, false, false)]
        // Inside the wall over the doorway, and under and over the place.
        [TestCase(44.1f, 14.1f, true, false)]
        [TestCase(44.1f, 10.9f, true, false)]
        [TestCase(30, 8.9f, false, false)]
        [TestCase(30, 26.1f, false, false)]
        [TestCase(30, 25.9f, true, false)]
        public void HisPlaceIsTheFrameWithItsDoorways(float x, float y, bool holds, bool isDoorway)
        {
            Assert.AreEqual(holds, HushPlace.Hall.Holds(new Body(x, y, 0.6f, 0.8f)));
            Assert.AreEqual(isDoorway, HushPlace.Hall.IsInDoorway(new Body(x, y, 0.6f, 0.8f)));
        }

        [Test]
        public void NobodyDigsTheFrameTheGroundOrTheTwoPlatformsOfAMadeWorld([Range(1, 4)] int seed)
        {
            var made = WorldMaker.Make((ulong)seed, WorldRecipe.First);
            var hall = new HushHall(made.Plan.Belfry);
            int still = 0;
            for (int x = made.Plan.Belfry.X; x <= made.Plan.Belfry.Right; x++)
                for (int y = made.Plan.Belfry.Y; y <= made.Plan.Belfry.Top; y++)
                {
                    var spot = new Spot(x, y);
                    bool isBuilt = made.World[spot].Kind != BlockKind.None;
                    Assert.AreEqual(isBuilt, hall.IsProtected(spot), spot.ToString());
                    if (!isBuilt)
                        continue;
                    still++;
                    Assert.AreEqual(Refusal.Protected, Digging.MayDig(made.World, spot, 10, new Body(x, y, 0.6f, 0.8f), hall.IsProtected));
                }
            Assert.AreEqual(32 * 17 - 28 * 13 - 12 + 8, still);
            Assert.IsFalse(hall.IsProtected(new Spot(made.Plan.Belfry.X - 1, made.Plan.Belfry.Y)));
        }

        private static string Settings => Sheets.Read("game/Assets/Lantern/Resources/BellSettings.asset");

        private static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);
    }

    /// <summary>The Belfry in a small World of stone, built as the World maker builds it.</summary>
    internal static class HushPlace
    {
        public static readonly Area Belfry = new Area(14, 9, 32, 17);
        public static readonly HushHall Hall = new HushHall(Belfry);

        public static World Built()
        {
            var world = new World(60, 40);
            for (int x = 0; x < 60; x++)
                for (int y = 0; y < 26; y++)
                {
                    bool isDoorway = y >= 11 && y < 14;
                    if (Belfry.Contains(new Spot(x, y)))
                    {
                        if (!Hall.Inside.Contains(new Spot(x, y)) && !isDoorway)
                            world[new Spot(x, y)] = new Block(BlockKind.Frame);
                        else if (y == 13 && (x >= 20 && x < 24 || x >= 36 && x < 40))
                            world[new Spot(x, y)] = new Block(BlockKind.Timber, BlockShape.Platform);
                    }
                    else if (y < 11)
                        world[new Spot(x, y)] = new Block(BlockKind.Stone);
                }
            return world;
        }

        public static World Placed(this World world, int x, int y, BlockShape shape = BlockShape.Full)
        {
            world[new Spot(x, y)] = world[new Spot(x, y)].Placed(BlockKind.Timber, shape);
            return world;
        }

        /// <summary>Ground of the World itself, which he cannot break.</summary>
        public static World Natural(this World world, int x, int y, BlockShape shape = BlockShape.Full)
        {
            world[new Spot(x, y)] = new Block(BlockKind.Stone, shape);
            return world;
        }

        /// <summary>Such a hole nobody can dig: it is here so that no other place of a boss has to think of it again.</summary>
        public static World Hole(this World world, int x, int depth)
        {
            for (int y = 11 - depth; y < 11; y++)
                world[new Spot(x, y)] = default;
            return world;
        }

        public static Body Standing(float x, float ground) => new Body(x, ground + 0.4f, 0.6f, 0.8f);
    }
}
