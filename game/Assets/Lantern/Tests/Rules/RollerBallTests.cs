using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>How a ball of the Snow Roller goes: docs/sandbox/ticket-land-weapons.md, section 3. Between the PCs: WorldRollerTests.</summary>
    public sealed class RollerBallTests
    {
        private World world;
        private WorldObjects objects;

        // Flat ground: its top is at height 1. The ball starts at 10.5 across.
        [SetUp]
        public void FlatGround()
        {
            world = new World(80, 40);
            Row(0, 0, 79);
            objects = new WorldObjects(world);
        }

        private void Put(int x, int y, BlockShape shape = BlockShape.Full, BlockKind kind = BlockKind.Stone) =>
            world[new Spot(x, y)] = kind == BlockKind.None ? default : new Block(kind, shape);

        private void Row(int y, int from, int to, BlockKind kind = BlockKind.Stone)
        {
            for (int x = from; x <= to; x++)
                Put(x, y, kind: kind);
        }

        private void Dig(int x, int y) => Put(x, y, kind: BlockKind.None);

        private RollerBall Throw(float x = 10.5f, float feet = 1, float dirX = 1, float dirY = 0, bool facesLeft = false, float moves = 0) =>
            RollerBall.Thrown(world, objects, new Blow(1, 7, ItemKind.SnowRoller, ItemKind.SnowRoller, x, feet + 0.4f, dirX, dirY, 100,
                facesLeft: facesLeft, movesX: moves));

        private static void IsAt(RollerBall ball, double at, float x, float feet, float wide, int damage, bool falls = false)
        {
            (float X, float Feet, bool Falls) there = ball.PlaceAt(at);
            Assert.AreEqual(x, there.X, 0.001f, $"across at {at}");
            Assert.AreEqual(feet, there.Feet, 0.001f, $"feet at {at}");
            Assert.AreEqual(falls, there.Falls, $"falls at {at}");
            Assert.AreEqual((wide, damage), (ball.WideAt(at), ball.DamageAt(at)), $"at {at}");
        }

        [Test]
        public void TheNumbersAreTheSheets()
        {
            string row = Sheets.Read("docs/sandbox/weapons-by-step.md").Split('\n').Single(line => line.Contains("| **Snow Roller** | Shot 2 |"));
            float[] says = Regex.Matches(row.Replace("0.5 high", "0.5"), "[0-9]+(\\.[0-9]+)?").Cast<Match>()
                .Select(one => float.Parse(one.Value, CultureInfo.InvariantCulture)).ToArray();
            Weapon weapon = Weapon.SnowRoller;
            Power power = weapon.Of(1);
            // Shot 2, start, rest, a second, damage, trick, on stone, on snow, high, speed, more damage, for each, at most, high, steps, seconds.
            CollectionAssert.AreEqual(new[] { 2, (float)weapon.Start, (float)weapon.Rest, 1, power.Damage, 80, RollerBall.FarAcross, RollerBall.FarOnSnow,
                RollerBall.SmallestWide, power.Speed, RollerBall.DamageMore, RollerBall.GrowsEvery,
                power.Damage + RollerBall.Steps * RollerBall.DamageMore, RollerBall.SmallestWide + RollerBall.Steps * RollerBall.GrowsBy, 1, (float)RollerBall.LiesFor },
                says);
            Assert.AreEqual((WeaponClass.Shot, HandStyle.Roll, AttackKind.Flies, false, 1.0), (weapon.Class, weapon.Style, weapon.Piece(0, 1).Kind, weapon.Shoots, weapon.Start + weapon.Hit + weapon.Rest));
            Assert.AreEqual((3, 2.0, 30f, 8f), (RollerBall.MostOfOne, RollerBall.TakesFor, RollerBall.Fastest, RollerBall.FallSpeed));
        }

        [Test]
        public void HoldingRepeatsIt()
        {
            var hand = new Hand(Weapon.SnowRoller);
            var heard = hand.Press(10).Concat(hand.Advance(12)).Where(one => one.Kind == HandEventKind.Blow).Select(one => System.Math.Round(one.At - 10, 2));
            CollectionAssert.AreEqual(new[] { 0.12, 1.12 }, heard);
        }

        [Test]
        public void ItGrowsWithEveryTwoAcrossAndLiesAfterSixteen()
        {
            RollerBall ball = Throw();
            Assert.AreEqual((100.0, 102.0, 107.0), (ball.Rolls, ball.Lies, ball.Until));
            IsAt(ball, 99, 10.5f, 1, 0.5f, 14, falls: true);
            IsAt(ball, 100, 10.5f, 1, 0.5f, 14);
            IsAt(ball, 100.249, 12.492f, 1, 0.5f, 14);
            IsAt(ball, 100.25, 12.5f, 1, 0.625f, 16);
            IsAt(ball, 100 + 15.99 / 8, 26.49f, 1, 1.375f, 28);
            Assert.IsFalse(ball.IsFullAt(100 + 15.99 / 8));
            IsAt(ball, 102, 26.5f, 1, 1.5f, 30);
            Assert.IsTrue(ball.IsFullAt(102));
            IsAt(ball, 106, 26.5f, 1, 1.5f, 30);
        }

        [TestCase(BlockKind.Snow, 24)]
        [TestCase(BlockKind.Ice, 16)]
        [TestCase(BlockKind.ClearIce, 16)]
        public void ItGoesFurtherIfItBeginsOnSnowAlone(BlockKind kind, int far)
        {
            Put(10, 0, kind: kind);
            RollerBall ball = Throw();
            Assert.AreEqual(far, ball.Far);
            IsAt(ball, ball.Lies, 10.5f + far, 1, 1.5f, 30);
            Put(10, 0);
            Put(11, 0, kind: BlockKind.Snow);
            Assert.AreEqual(16, Throw().Far, "Snow beside its middle is none");
        }

        [TestCase(1, 0, false, 8)]
        [TestCase(-1, 0, false, -8)]
        [TestCase(-0.1f, 1, false, -8)]
        [TestCase(0, 1, false, 8)]
        [TestCase(0, -1, true, -8)]
        public void ItGoesWhereItIsAimedAndStraightUpWhereItsPlayerFaces(float dirX, float dirY, bool facesLeft, float speed)
        {
            RollerBall ball = Throw(40.5f, dirX: dirX, dirY: dirY, facesLeft: facesLeft);
            Assert.AreEqual(speed, ball.Speed);
            IsAt(ball, 101, 40.5f + speed, 1, 1, 22);
        }

        [TestCase(1, 5, 13)]
        [TestCase(1, 22, 30)]
        [TestCase(-1, -22, -30)]
        [TestCase(1, -22, -14)]
        [TestCase(1, 40, 30)]
        public void AThreadAddsItsSpeedAcross(int dir, float moves, float speed)
        {
            RollerBall ball = Throw(40.5f, dirX: dir, moves: moves);
            Assert.AreEqual((speed, 16.0), (ball.Speed, ball.Far));
            Assert.AreEqual(100 + 16.0 / System.Math.Abs(speed), ball.Lies, 1e-6);
        }

        [Test]
        public void WithNoSpeedAtAllItLiesAtOnceAndHurtsNobody()
        {
            RollerBall ball = Throw(moves: -8);
            Assert.AreEqual((100.0, 105.0), (ball.Lies, ball.Until));
            IsAt(ball, 103, 10.5f, 1, 0.5f, 14);
            Assert.IsNull(ball.Meets(new Body(10.5f, 1.5f, 1, 1), 99, 104));
        }

        // ---- Down

        [Test]
        public void InTheAirItFallsToTheGroundWithinOneAndHurtsNobodyOnTheWay()
        {
            RollerBall ball = Throw(feet: 1.8f);
            Assert.AreEqual(100.1, ball.Rolls, 1e-5);
            IsAt(ball, 100.05, 10.5f, 1.4f, 0.5f, 14, falls: true);
            IsAt(ball, 100.35, 12.5f, 1, 0.625f, 16);
            Assert.AreEqual(100.1, ball.Meets(new Body(10.5f, 1.5f, 1, 1), 100, 101).Value, 1e-5);
            Assert.IsNotNull(Throw(feet: 2));
            Assert.IsNull(Throw(feet: 2.1f));
            Assert.IsNull(Throw(feet: 5));
        }

        [Test]
        public void OnAHalfBlockItLiesOnTop()
        {
            Put(10, 1, BlockShape.Half);
            RollerBall ball = Throw(feet: 1.5f);
            Assert.AreEqual((2, 100.0), (ball.Row, ball.Rolls));
        }

        [Test]
        public void DownAStepOfOneItGoesOn([Values] bool left)
        {
            // The step ends 4.5 from where it starts.
            Row(1, left ? 36 : 0, left ? 79 : 44);
            RollerBall ball = Throw(40.5f, feet: 2, dirX: left ? -1 : 1);
            int way = left ? -1 : 1;
            // 0.75 wide by then: all of it must be over the edge.
            double falls = 100 + 4.875 / 8;
            IsAt(ball, falls - 0.01, 40.5f + way * 4.795f, 2, 0.75f, 18);
            IsAt(ball, falls + 0.0625, 40.5f + way * 4.8752f, 1.5f, 0.75f, 18, falls: true);
            IsAt(ball, 102.125, 40.5f + way * 16, 1, 1.5f, 30);
            Assert.AreEqual(102.125, ball.Lies, 1e-6);
            var under = new Body(40.5f + way * 4.875f, 1.6f, 1, 1);
            Assert.AreEqual(falls + 0.125, ball.Meets(under, falls + 0.01, 103).Value, 0.02, "falling it hurts nobody");
        }

        [Test]
        public void AtADeeperGapItLiesOnTheLastOfItsGround([Values] bool left)
        {
            Row(1, left ? 36 : 0, left ? 79 : 44);
            Row(2, left ? 36 : 0, left ? 79 : 44);
            RollerBall ball = Throw(40.5f, feet: 3, dirX: left ? -1 : 1);
            Assert.AreEqual(4.835, ball.Far, 0.001);
            IsAt(ball, 103, 40.5f + (left ? -4.835f : 4.835f), 3, 0.75f, 18);
            Assert.IsNotNull(ball.Now(world, objects, 103), "it is still carried");
        }

        [Test]
        public void ASmallOneFallsIntoAHoleThatALargeOneRollsOver()
        {
            foreach (int y in new[] { 1, 2 })
            {
                Row(y, 0, 79);
                Dig(12, y);
                Dig(22, y);
            }
            Assert.AreEqual(1.71, Throw(feet: 3).Far, 0.001);
            Put(12, 2);
            Assert.AreEqual(16, Throw(feet: 3).Far);
        }

        [Test]
        public void APlatformCarriesItAndDoesNotStopIt()
        {
            Dig(14, 0);
            Put(14, 0, BlockShape.Platform);
            Put(18, 1, BlockShape.Platform);
            RollerBall ball = Throw();
            Assert.AreEqual((16.0, 1f), (ball.Far, ball.PlaceAt(103).Feet));
        }

        // ---- What stops it

        // 1 wide after 8, its front is at 20 after 9.
        [TestCase(BlockShape.Full)]
        [TestCase(BlockShape.Half)]
        [TestCase(BlockShape.RisesRight)]
        public void ItGoesUpNoStep(BlockShape shape)
        {
            Put(20, 1, shape);
            RollerBall ball = Throw();
            Assert.AreEqual(9, ball.Far, 0.001);
            IsAt(ball, 103, 19.5f, 1, 1, 22);
            Assert.AreEqual(100 + 9 / 8.0, ball.Lies, 1e-6);
        }

        [Test]
        public void AShutDoorStopsItAndNothingElseThatStandsThere([Values] bool isADoor)
        {
            objects.Put(new WorldObject(isADoor ? ObjectKind.Door : ObjectKind.Lamp, new Spot(20, 1)));
            Assert.AreEqual(isADoor ? 9 : 16, Throw().Far, 0.001);
        }

        [Test]
        public void WhereItCannotGrowItLiesAsLargeAsItFits()
        {
            // One Block of room: 1.125 does not fit.
            Row(2, 0, 79);
            RollerBall ball = Throw();
            Assert.AreEqual(10, ball.Far);
            IsAt(ball, ball.Lies - 0.001, 20.492f, 1, 1, 22);
            IsAt(ball, 103, 20.5f, 1, 1, 22);
        }

        // ---- The Blocks change

        [Test]
        public void ABlockInItsWayChangesOnlyWhatIsStillToCome()
        {
            RollerBall ball = Throw();
            Assert.AreSame(ball, ball.Now(world, objects, 100.5));
            Put(12, 1);
            Assert.AreSame(ball, ball.Now(world, objects, 100.5), "behind it");
            Put(20, 1);
            RollerBall other = ball.Now(world, objects, 100.5);
            Assert.AreEqual(9, other.Far, 0.001);
            Assert.AreEqual(ball.PlaceAt(100.5), other.PlaceAt(100.5));
            Dig(20, 1);
            Assert.AreEqual(16, other.Now(world, objects, 100.6).Far);
        }

        [Test]
        public void AfterAFallItsWayStaysAsItWas()
        {
            Row(1, 0, 14);
            RollerBall ball = Throw(feet: 2);
            for (double at = 100; at < 102.1; at += 0.013)
                Assert.AreSame(ball, ball.Now(world, objects, at), $"at {at}");
            // The step goes once it is down.
            Row(1, 0, 14, BlockKind.None);
            Assert.AreSame(ball, ball.Now(world, objects, 101));
        }

        [Test]
        public void OnSnowThatIsDugAwayBehindItItGoesAsFar()
        {
            Put(10, 0, kind: BlockKind.Snow);
            RollerBall ball = Throw();
            Put(10, 0);
            Assert.AreSame(ball, ball.Now(world, objects, 101));
            Put(40, 1);
            Assert.AreEqual(24, ball.With(new[] { 5 }).Now(world, objects, 101).Far);
        }

        [Test]
        public void ItIsGoneAfterFiveSecondsOrWithItsGround()
        {
            RollerBall ball = Throw();
            Assert.AreSame(ball, ball.Now(world, objects, 106.99));
            Assert.IsNull(ball.Now(world, objects, 107));
            // 1.5 wide it lies on three.
            Dig(25, 0);
            Dig(26, 0);
            Assert.AreSame(ball, ball.Now(world, objects, 103));
            Dig(27, 0);
            Assert.IsNull(ball.Now(world, objects, 103));
        }

        // ---- Whom it meets, and as a step

        [Test]
        public void ItMeetsWhoeverItTouchesWhileItRolls()
        {
            RollerBall ball = Throw();
            // Its side is 5 from the start; the ball is 0.75 wide after 4, and low.
            var body = new Body(16, 1.5f, 1, 1);
            double? met = ball.Meets(body, 100, 103);
            Assert.AreEqual(100 + (5 - 0.375) / 8, met.Value, 0.02);
            Assert.AreEqual(18, ball.DamageAt(met.Value));
            Assert.IsNull(ball.Meets(body, 100, 100.5));
            Assert.IsNull(ball.Meets(new Body(16, 2.4f, 1, 1), 100, 103), "over it");
            Assert.IsNull(ball.Meets(new Body(28, 1.5f, 1, 1), 100, 103), "it stops before");
            Assert.AreEqual(102, ball.Meets(new Body(27.7f, 1.8f, 1, 1), 101, 103).Value, 1e-6, "at its last moment, as it has grown");
            Assert.IsNull(ball.Meets(new Body(26.5f, 1.5f, 1, 1), 102.1, 104), "it lies");
        }

        [Test]
        public void ItCarriesFeetFromAboveOnlyWhileItLies()
        {
            RollerBall ball = Throw();
            var stands = new Body(27.6f, 2.9f, 0.8f, 0.8f);
            Assert.AreEqual((false, true, true, false), (ball.Carries(stands, 101.99), ball.Carries(stands, 102), ball.Carries(stands, 106.99), ball.Carries(stands, 107)));
            Assert.IsFalse(ball.Carries(new Body(27.7f, 2.9f, 0.8f, 0.8f), 103), "beside it");
            Assert.IsFalse(ball.Carries(new Body(26.5f, 2.6f, 0.8f, 0.8f), 103), "in it");

            Put(10, 0, kind: BlockKind.Snow);
            ball = Throw();
            Assert.IsTrue(ball.IsFullAt(102.5));
            Assert.IsFalse(ball.Carries(new Body(30.5f, 2.9f, 0.8f, 0.8f), 102.5), "as large as it gets, and still rolling");
            Assert.IsTrue(ball.Carries(new Body(34.5f, 2.9f, 0.8f, 0.8f), 103));
        }

        [Test]
        public void SentOnItKeepsItsSizeAndCountsAnew()
        {
            Put(20, 1);
            RollerBall ball = Throw();
            RollerBall next = ball.SentOn(world, objects, right: false, now: 103);
            Assert.AreEqual((1, 1, 7, 103.0, -8f), (next.Run, next.Maker, next.Use, next.At, next.Speed));
            Assert.AreEqual(16, next.Far);
            IsAt(next, 103, 19.5f, 1, 1, 22);
            IsAt(next, 103.249, 17.508f, 1, 1, 22);
            IsAt(next, 103.25, 17.5f, 1, 1.125f, 24);
            IsAt(next, 105, 3.5f, 1, 1.5f, 30);
            Assert.AreEqual(110, next.Until);
            Assert.AreSame(next, next.Now(world, objects, 104.9));
            Put(19, 0, kind: BlockKind.Snow);
            Assert.AreEqual(18.7, ball.SentOn(world, objects, false, 103).Far, 0.1, "24, but the World ends");
        }

        [Test]
        public void WhomItTakesAlongIsBeforeItOnTheSameGround()
        {
            RollerBall ball = Throw(40.5f, dirX: -1);
            Mob line = Mob.Of(MobKind.Trundler);
            (float x, float y) = ball.RiderAt(line, 102);
            Assert.AreEqual(24.5f - 0.75f - line.Width / 2, x, 0.001f);
            Assert.AreEqual(1 + line.Height / 2, y, 0.001f);
        }
    }
}
