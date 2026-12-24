using System;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The candle's stuck flames: docs/sandbox/first-weapons.md, section 5.</summary>
    public sealed class StuckFlameTests
    {
        private const int Anna = 1, Ben = 2;

        private World world;
        private StuckFlames flames;

        [SetUp]
        public void AWallAndAFloor()
        {
            world = new World(20, 20);
            for (int i = 1; i < 19; i++)
            {
                world[new Spot(10, i)] = new Block(BlockKind.Stone);
                world[new Spot(i, 0)] = new Block(BlockKind.Stone);
            }
            flames = new StuckFlames();
        }

        private bool Stick(int height, int player = Anna, double now = 0, CellSide side = CellSide.Left) =>
            flames.Stick(world, player, new Spot(10, height), side, now);

        private int[] Heights() => flames.All.Select(one => one.Spot.Y).ToArray();

        [Test]
        public void TheSheetsNumbers()
        {
            string sheet = Sheets.Read("docs/sandbox/first-weapons.md");
            StringAssert.Contains($"A light {StuckFlames.LightBlocks} Blocks round", sheet);
            StringAssert.Contains($"Goes out after {StuckFlames.Burns} s", sheet);
            StringAssert.Contains("Three for each player", sheet);
            Assert.AreEqual(3, StuckFlames.EachPlayer);
        }

        [Test]
        public void ItSticksToOneSideOfABlockAndLightsFromInFrontOfIt()
        {
            Assert.IsTrue(Stick(5, now: 7));

            StuckFlame flame = flames.All.Single();
            Assert.AreEqual((new Spot(10, 5), CellSide.Left, Anna, 127.0), (flame.Spot, flame.Side, flame.Player, flame.Until));
            Assert.AreEqual(LightSource.Round(new Spot(9, 5), 5), flame.LightIn(world));
        }

        [TestCase(CellSide.Right, 11, 5)]
        [TestCase(CellSide.Top, 10, 6)]
        [TestCase(CellSide.Bottom, 10, 4)]
        public void EachSideLightsItsOwnSpot(CellSide side, int x, int y)
        {
            Stick(5, side: side);

            Assert.AreEqual(LightSource.Round(new Spot(x, y), 5), flames.All.Single().LightIn(world));
        }

        [TestCase(BlockShape.Half, CellSide.Top, true)]
        [TestCase(BlockShape.RisesRight, CellSide.Slope, true)]
        [TestCase(BlockShape.RisesRight, CellSide.Right, true)]
        [TestCase(BlockShape.RisesRight, CellSide.Left, false)]
        [TestCase(BlockShape.RisesLeft, CellSide.Right, false)]
        [TestCase(BlockShape.CeilingRisesRight, CellSide.Bottom, false)]
        [TestCase(BlockShape.Full, CellSide.Slope, false)]
        [TestCase(BlockShape.Platform, CellSide.Top, false)]
        public void OnlyToASideThatTheShapeHas(BlockShape shape, CellSide side, bool sticks)
        {
            world[new Spot(5, 5)] = new Block(BlockKind.Stone, shape);

            Assert.AreEqual(sticks, flames.Stick(world, Anna, new Spot(5, 5), side, 0));
            Assert.AreEqual(sticks ? 1 : 0, flames.All.Count);
        }

        // The slanted face of the slope at (15, 15) looks this way across and this way up.
        private static readonly object[] Slopes =
        {
            new object[] { BlockShape.RisesRight, -1, 1 },
            new object[] { BlockShape.RisesLeft, 1, 1 },
            new object[] { BlockShape.CeilingRisesRight, 1, -1 },
            new object[] { BlockShape.CeilingRisesLeft, -1, -1 }
        };

        private LightSource OnTheSlope(BlockShape shape, params Spot[] stones)
        {
            world = new World(30, 30);
            var slope = new Spot(15, 15);
            world[slope] = new Block(BlockKind.Stone, shape);
            foreach (Spot stone in stones)
                world[stone] = new Block(BlockKind.Stone);
            Assert.IsTrue(flames.Stick(world, Anna, slope, CellSide.Slope, 0));
            return flames.All.Single().LightIn(world);
        }

        [TestCaseSource(nameof(Slopes))]
        public void ASlopesFlameShines5BlocksRoundInFrontOfItsFace(BlockShape shape, int across, int up)
        {
            LightSource source = OnTheSlope(shape);
            var light = new Light(world);

            light.Update(new Spot(0, 0), 30, 30, new[] { source }, 0);

            Assert.AreEqual(LightSource.Round(new Spot(15, 15 + up), 5), source);
            // Straight out from the face either way, and between the two.
            Assert.Greater(light[new Spot(15, 15 + up * 5)], 0);
            Assert.Greater(light[new Spot(15 + across * 4, 15 + up)], 0);
            Assert.Greater(light[new Spot(15 + across * 3, 15 + up * 4)], 0);
        }

        [TestCaseSource(nameof(Slopes))]
        public void UnderABlockASlopesFlameShinesFromBesideItsFace(BlockShape shape, int across, int up)
        {
            LightSource source = OnTheSlope(shape, new Spot(15, 15 + up));

            Assert.AreEqual(LightSource.Round(new Spot(15 + across, 15), 5), source);
        }

        [TestCase(-1, 5, CellSide.Right)]
        [TestCase(20, 5, CellSide.Left)]
        [TestCase(5, -1, CellSide.Top)]
        [TestCase(5, 20, CellSide.Bottom)]
        public void NothingSticksOutsideTheWorld(int x, int y, CellSide side) =>
            Assert.IsFalse(flames.Stick(world, Anna, new Spot(x, y), side, 0));

        [Test]
        public void NothingSticksToAirOrToWhatIsNoSide()
        {
            Assert.IsFalse(flames.Stick(world, Anna, new Spot(5, 5), CellSide.Left, 0));
            Assert.IsFalse(Stick(5, side: (CellSide)9));
            CollectionAssert.IsEmpty(flames.All);
        }

        [TestCase(BlockShape.Full)]
        [TestCase(BlockShape.Half)]
        [TestCase(BlockShape.RisesRight)]
        [TestCase(BlockShape.RisesLeft)]
        [TestCase(BlockShape.CeilingRisesRight)]
        [TestCase(BlockShape.CeilingRisesLeft)]
        public void WhereverAFlameMeetsABlockItCanStick(BlockShape shape)
        {
            var spot = new Spot(5, 5);
            world[spot] = new Block(BlockKind.Stone, shape);
            int met = 0;
            for (int i = 0; i < 72; i++)
            {
                double angle = i * Math.PI / 36;
                var blow = new Blow(Anna, i, ItemKind.PocketCandle, ItemKind.PocketCandle, 5.5f + 3 * (float)Math.Cos(angle),
                    5.5f + 3 * (float)Math.Sin(angle), -(float)Math.Cos(angle), -(float)Math.Sin(angle), 0, 2);
                var shot = new Shot(blow);
                shot.FlyTo(world, 1);
                if (!(shot.Stuck is CellHit hit) || hit.Spot != spot)
                    continue;
                met++;
                Assert.IsTrue(new StuckFlames().Stick(world, Anna, hit.Spot, hit.Side, 0), $"Angle {i}: {hit.Side}");
            }
            Assert.Greater(met, 50);
        }

        [Test]
        public void TheFourthPutsOutTheOldest()
        {
            Stick(1, Ben);
            for (int height = 2; height <= 5; height++)
                Assert.IsTrue(Stick(height, now: height));

            CollectionAssert.AreEqual(new[] { 1, 3, 4, 5 }, Heights());
        }

        [Test]
        public void AFlameOnASideThatHasOneRenewsItAndUsesUpNone()
        {
            Stick(1, Ben);
            Stick(2);
            Stick(3, now: 1);
            Stick(4, now: 2);

            // Anna's flame meets Ben's: it stays Ben's. Then one of her own, which makes it the newest.
            Assert.IsTrue(Stick(1, Anna, 50));
            Assert.IsTrue(Stick(2, now: 60));

            CollectionAssert.AreEqual(new[] { 3, 4, 1, 2 }, Heights());
            Assert.AreEqual((Ben, 170.0), (flames.All[2].Player, flames.All[2].Until));
            Assert.AreEqual(180.0, flames.All[3].Until);
            Stick(5, now: 61);
            CollectionAssert.AreEqual(new[] { 4, 1, 2, 5 }, Heights(), "The one with the least time left goes.");
        }

        [Test]
        public void TwoSidesOfABlockHoldAFlameEach()
        {
            Stick(5);
            Stick(5, side: CellSide.Right);

            Assert.AreEqual(2, flames.All.Count);
        }

        [Test]
        public void ItGoesOutAfter120Seconds()
        {
            Stick(5, now: 10);

            Assert.IsFalse(flames.Prune(world, 129.9));
            Assert.AreEqual(1, flames.All.Count);
            Assert.IsTrue(flames.Prune(world, 130));
            CollectionAssert.IsEmpty(flames.All);
        }

        [Test]
        public void ItGoesOutWhenItsBlockIsDug()
        {
            Stick(5);
            Stick(6);

            world[new Spot(10, 5)] = default;

            Assert.IsTrue(flames.Prune(world, 1));
            CollectionAssert.AreEqual(new[] { 6 }, Heights());
        }

        [Test]
        public void SomebodyWhoJoinsLateSeesThemWithTheTimeTheyHaveLeft()
        {
            Stick(5, Ben, 10);
            Stick(6, now: 20, side: CellSide.Right);

            // Their clock is another, and one has burned out on the way.
            StuckFlames theirs = StuckFlames.Unpack(flames.Pack(50), 1000);

            CollectionAssert.AreEqual(flames.All.Select(one => (one.Spot, one.Side, one.Player, one.Until + 950)),
                theirs.All.Select(one => (one.Spot, one.Side, one.Player, one.Until)));
            Assert.AreEqual(1, StuckFlames.Unpack(flames.Pack(130), 0).All.Count);
        }

        [Test]
        public void ADamagedListIsRefused()
        {
            Stick(5);
            byte[] bytes = flames.Pack(0);

            Assert.Throws<InvalidDataException>(() => StuckFlames.Unpack(bytes.Take(bytes.Length - 1).ToArray(), 0));
            Assert.Throws<InvalidDataException>(() => StuckFlames.Unpack(bytes.Concat(new byte[1]).ToArray(), 0));
            Assert.Throws<InvalidDataException>(() => StuckFlames.Unpack(new byte[2], 0));

            byte[] forged = (byte[])bytes.Clone();
            BitConverter.GetBytes(int.MaxValue).CopyTo(forged, 0);
            long before = GC.GetAllocatedBytesForCurrentThread();
            Assert.Throws<InvalidDataException>(() => StuckFlames.Unpack(forged, 0));
            Assert.Less(GC.GetAllocatedBytesForCurrentThread() - before, 1000000);

            byte[] twice = bytes.Concat(bytes.Skip(4)).ToArray();
            BitConverter.GetBytes(2).CopyTo(twice, 0);
            Assert.Throws<InvalidDataException>(() => StuckFlames.Unpack(twice, 0));

            // The side is the thirteenth byte: after the count and the Spot.
            byte[] side = (byte[])bytes.Clone();
            side[12] = 5;
            Assert.Throws<InvalidDataException>(() => StuckFlames.Unpack(side, 0));

            byte[] time = (byte[])bytes.Clone();
            BitConverter.GetBytes(float.NaN).CopyTo(time, time.Length - 4);
            Assert.Throws<InvalidDataException>(() => StuckFlames.Unpack(time, 0));
        }
    }
}
