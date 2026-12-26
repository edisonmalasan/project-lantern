using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // Nobody Home's Cough (#93): docs/sandbox/ticket-nobody-home.md, section 4. Columns are those of the house.
    public class NobodyCoughTests
    {
        private const int Floor = 12;
        private const float Step = 0.02f;

        private static readonly NobodyHouse House = new NobodyHouse(new Area(40, Floor - 2, 20, 12));

        private static NobodyCough Cough() => (NobodyCough)NobodyOrders.Strike(
            new BossAttack(1, (int)NobodyMove.Cough, 1, 0, 45.5f, NobodyOrders.Cough()), House);

        private static Body At(float column, float up = 0) => new Body(40 + column, Floor + up + 0.4f, 0.8f, 0.8f);

        // So many times one PC's own player is hit while they stand there through a whole Cough.
        private static int Hits(Body own, World world = null, bool stands = true)
        {
            NobodyCough cough = Cough();
            var flight = new CoughFlight(cough, world ?? new World(100, 40));
            int hits = 0;
            for (float since = 0, time = Step; since < cough.Length + 0.2f; since = time, time += Step)
                hits += flight.Step(own, since, time, stands) ? 1 : 0;
            return hits;
        }

        private static World With(int column, int row, BlockShape shape = BlockShape.Full)
        {
            var world = new World(100, 40);
            world[new Spot(40 + column, Floor + row)] = new Block(BlockKind.None).Placed(BlockKind.Timber, shape);
            return world;
        }

        [Test]
        public void ItWarnsFor07SecondsAndIsOverWhenTheLastBallIsGone()
        {
            Assert.AreEqual(0.7f, Cough().Warning, 0.001f);
            Assert.AreEqual(0.7f + 5f / 9, Cough().Length, 0.001f);
        }

        [Test]
        public void ThreeBallsLeaveTheStoveAt0And30And60Degrees()
        {
            MothFan fan = Cough().Fan();
            Assert.AreEqual(3, fan.Count);
            fan.Passes(new World(100, 40), 0.2);
            for (int i = 0; i < 3; i++)
            {
                double angle = i * 30 * Math.PI / 180;
                (float x, float y) = fan.At(i);
                Assert.AreEqual(45.5 + 1.8 * Math.Cos(angle), x, 0.001, $"ball {i}");
                Assert.AreEqual(Floor + 0.5 + 1.8 * Math.Sin(angle), y, 0.001, $"ball {i}");
            }
        }

        [Test]
        public void NothingFliesInTheWarning()
        {
            var flight = new CoughFlight(Cough(), new World(100, 40));
            Assert.IsFalse(flight.Step(At(5.5f), 0, 0.69f, true));
            Assert.AreEqual((45.5f, Floor + 0.5f), flight.Balls.At(0));
        }

        [Test]
        public void TheyHitAsFarAsColumn10AndColumn11IsSafe()
        {
            Assert.AreEqual(1, Hits(At(7)), "beside the stove");
            Assert.AreEqual(1, Hits(At(10.5f)));
            Assert.AreEqual(0, Hits(At(11.5f)));
            for (int up = 1; up <= 5; up++)
                Assert.AreEqual(0, Hits(At(11.5f, up)), $"row {up}");
        }

        [Test]
        public void AllThreeAreFeltWhereTheyFly([Values(0, 1, 2)] int ball)
        {
            double angle = ball * 30 * Math.PI / 180;
            var there = new Body(45.5f + (float)(4.5 * Math.Cos(angle)), Floor + 0.5f + (float)(4.5 * Math.Sin(angle)), 0.1f, 0.1f);
            Assert.AreEqual(1, Hits(there));
        }

        [Test]
        public void TwoBallsHitNobodyTwice() => Assert.AreEqual(1, Hits(new Body(45.8f, Floor + 0.9f, 1, 2)));

        [Test]
        public void AGhostIsNotHit() => Assert.AreEqual(0, Hits(At(7), stands: false));

        [Test]
        public void ABlockStopsABallAndAPlatformDoesNot()
        {
            Assert.AreEqual(0, Hits(At(10.5f), With(8, 0)));
            Assert.AreEqual(1, Hits(At(10.5f), With(8, 0, BlockShape.Platform)));
        }

        [Test]
        public void EveryBallStaysInWhatWasWarned()
        {
            NobodyCough cough = Cough();
            MothFan fan = cough.Fan();
            var world = new World(100, 40);
            for (int step = 0; step < 100; step++)
            {
                for (int i = 0; i < fan.Count; i++)
                    if (fan.IsFlying(i))
                    {
                        (float x, float y) = fan.At(i);
                        foreach ((float right, float up) in new[] { (0f, 0f), (0.2f, 0f), (-0.2f, 0f), (0f, 0.19f), (0f, -0.19f) })
                            Assert.IsTrue(cough.Warned.Any(strip => strip.Left <= x + right && x + right <= strip.Right
                                && strip.BottomAt(x + right) <= y + up + 0.001f && strip.TopAt(x + right) >= y + up - 0.001f),
                                $"ball {i} at {x}, {y}");
                    }
                fan.Passes(world, 0.006);
            }
            Assert.IsTrue(fan.IsOver);
            Assert.AreEqual(3, cough.Warned.Count);
            Assert.Less(cough.Warned.Max(strip => strip.Right), 51, "column 10 at most");
        }

        [Test]
        public void ItBreaksNothing()
        {
            World world = With(8, 0);
            Assert.IsEmpty(Cough().Shattered(world, 0, 3));
        }
    }
}
