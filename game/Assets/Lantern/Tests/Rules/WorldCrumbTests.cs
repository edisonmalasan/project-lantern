using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private static readonly Spot Baker = new Spot(163, Ground);

        private void StoppedBaker(int lamp = 0)
        {
            var plan = new WorldPlan { Start = new Spot(163, Ground + 9), Belfry = new Area(1, 1, 3, 3) };
            plan.Finds.Add(new Find(FindKind.Crumb, Baker));
            if (lamp != 0)
            {
                Spot light = ByBaker(lamp, 9);
                plan.Finds.Add(new Find(FindKind.Lamp, light));
                objects.Put(new WorldObject(ObjectKind.Lamp, light));
            }
            objects.Put(new WorldObject(ObjectKind.Crumb, Baker));
            host = new WorldHost(truth, objects, loose, visits, plan: plan);
        }

        private static Spot ByBaker(int across, int up) => new Spot(Baker.X + across, Ground + up);

        private Pc BakersShaft(int lamp = -4)
        {
            for (int x = -9; x <= 9; x++)
                if (x != 0)
                    for (int y = 0; y < 9; y++)
                        truth[ByBaker(x, y)] = new Block(BlockKind.Stone);
            StoppedBaker(lamp);
            Pc wick = JoinedHere(1, 163.5f, With());
            Assert.AreEqual(Refusal.None, wick.Guest.Hold(ThreadEnd.OnObject(Baker), wick.Body));
            return wick;
        }

        [TestCase(-1)]
        [TestCase(1)]
        public void TheBakerClimbsNineTimesThenStepsOntoTheBankWithoutTheRescuer(int side)
        {
            BakersShaft(4 * side);
            int saves = 0;
            host.ResidentChanged += () => saves++;
            host.Tick(0.5);
            host.Disconnect(1);
            for (int step = 0; step < 12; step++)
            {
                double since = 0.5 + step * 0.25;
                host.Tick(since + 0.249);
                ResidentState it = host.Crumb.Value;
                Assert.AreEqual(ResidentAct.ToLamp, it.Act);
                Assert.AreEqual(ByBaker(side * Math.Max(0, step - 9), Math.Min(9, step)), it.Feet);
                Assert.AreEqual(ByBaker(side * Math.Max(0, step - 8), Math.Min(9, step + 1)), it.Next);
                Assert.AreEqual(since, it.Since);
                Assert.AreEqual(1, saves);
                host.Tick(since + 0.25);
            }
            Assert.AreEqual(ByBaker(3 * side, 9), host.Crumb.Value.Feet);
            Assert.AreEqual(ResidentAct.Waiting, host.Crumb.Value.Act);
            Assert.IsNull(host.Crumb.Value.Next);
            Assert.AreEqual(2, saves);
        }

        [Test]
        public void APlugStopsTheBakerUntilTheWayIsOpenAgain([Values] bool during)
        {
            Pc wick = BakersShaft();
            if (during)
            {
                host.Tick(0.5);
                host.Tick(1.1);
            }
            Spot plug = ByBaker(0, 5);
            truth[plug] = new Block(BlockKind.Stone);
            host.Changed(plug);
            host.Tick(1.2);
            host.Tick(10);
            Assert.AreEqual(ByBaker(0, during ? 2 : 0), host.Crumb.Value.Feet);
            Assert.IsNull(host.Crumb.Value.Next);
            Assert.AreEqual(ResidentAct.ToLamp, host.Crumb.Value.Act);
            truth[plug] = default;
            host.Changed(plug);
            host.Tick(11);
            Assert.AreEqual(11, wick.Guest.Residents[ResidentKind.Crumb].Since);
            host.Tick(14);
            Assert.AreEqual(ByBaker(-3, 9), wick.Guest.Residents[ResidentKind.Crumb].Feet);
            Assert.AreEqual(ResidentAct.Waiting, host.Crumb.Value.Act);
        }

        [Test]
        public void TheBakerTakesANewDetourEvenThoughThePlugStays()
        {
            BakersShaft();
            Spot plug = ByBaker(0, 5);
            truth[plug] = new Block(BlockKind.Stone);
            host.Tick(0.5);
            Assert.IsNull(host.Crumb.Value.Next);
            for (int x = -7; x < 0; x++)
                for (int y = 0; y <= 1; y++)
                {
                    truth[ByBaker(x, y)] = default;
                    host.Changed(ByBaker(x, y));
                }
            host.Tick(1);
            Assert.IsNull(host.Crumb.Value.Next);
            for (int y = 2; y <= 8; y++)
            {
                truth[ByBaker(-7, y)] = default;
                host.Changed(ByBaker(-7, y));
            }
            host.Tick(2);
            Assert.AreEqual(ByBaker(-1, 0), host.Crumb.Value.Next);
            host.Tick(7);
            Assert.AreEqual(ResidentAct.Waiting, host.Crumb.Value.Act);
            Assert.AreEqual(ByBaker(-3, 9), host.Crumb.Value.Feet);
            Assert.AreEqual(BlockKind.Stone, truth[plug].Kind);
        }

        [Test]
        public void AGripAboveTheBakerDoesNotAllowAFirstRiseInAir()
        {
            BakersShaft();
            truth[ByBaker(-1, 0)] = default;
            truth[ByBaker(1, 0)] = default;
            host.Tick(0.5);
            Assert.IsNull(host.Crumb.Value.Next);
            host.Tick(5);
            Assert.AreEqual(Baker, host.Crumb.Value.Feet);
        }

        [Test]
        public void AGapInBothWallsNeedsAPlatformAtTheLowerFeet([Values] bool loose)
        {
            BakersShaft();
            foreach (int side in new[] { -1, 1 })
                truth[ByBaker(side, 4)] = loose ? new Block(BlockKind.Silt) : default;
            host.Tick(0.5);
            host.Tick(5);
            Assert.AreEqual(Baker, host.Crumb.Value.Feet);
            Spot board = ByBaker(0, 4);
            truth[board] = new Block(BlockKind.Stone, BlockShape.Platform);
            host.Changed(board);
            host.Tick(6);
            host.Tick(9);
            Assert.AreEqual(ResidentAct.Waiting, host.Crumb.Value.Act);
        }

        [Test]
        public void TheBakerTakesEitherBankOfAWideShaft([Values(-1, 1)] int side)
        {
            BakersShaft(4 * side);
            for (int y = 0; y < 9; y++)
                truth[ByBaker(-side, y)] = default;
            host.Tick(0.5);
            host.Tick(3.5);
            Assert.AreEqual(ByBaker(3 * side, 9), host.Crumb.Value.Feet);
        }

        [Test]
        public void TheBakerTriesBeyondTheLampBeforeNearerGround()
        {
            BakersShaft();
            truth[ByBaker(-3, 9)] = new Block(BlockKind.Stone);
            host.Tick(0.5);
            host.Tick(5);
            Assert.AreEqual(ByBaker(-5, 9), host.Crumb.Value.Feet);
        }

        [Test]
        public void TakingTheLampSendsTheBakerToTheStartOrTheLowerBank([Values] bool floor)
        {
            BakersShaft(4);
            host.Tick(0.5);
            host.Tick(3.5);
            Assert.AreEqual(ByBaker(3, 9), host.Crumb.Value.Feet);
            if (floor)
            {
                truth[ByBaker(0, 8)] = new Block(BlockKind.Stone, BlockShape.Platform);
                host.Changed(ByBaker(0, 8));
            }
            Chunk chunk = Chunk.Of(ByBaker(4, 9));
            objects.Unpack(chunk, new WorldObjects(truth).Pack(chunk));
            host.Tick(4);
            host.Tick(6);
            Assert.AreEqual(ByBaker(floor ? 0 : -1, 9), host.Crumb.Value.Feet);
            Assert.AreEqual(ResidentAct.Waiting, host.Crumb.Value.Act);
        }

        [Test]
        public void TheBakerNeverArrivesOnALedgeTwoBelowTheLamp()
        {
            BakersShaft();
            for (int x = -9; x <= 9; x++)
                for (int y = 7; y <= 8; y++)
                    truth[ByBaker(x, y)] = default;
            host.Tick(0.5);
            host.Tick(10);
            Assert.AreEqual(ResidentAct.ToLamp, host.Crumb.Value.Act);
            Assert.AreEqual(Baker, host.Crumb.Value.Feet);
            Assert.IsNull(host.Crumb.Value.Next);
        }

        [Test]
        public void TheBakerKeepsToTheHighestGripWhenBothExitsClose([Values] bool wall)
        {
            BakersShaft();
            host.Tick(0.5);
            host.Tick(2.75);
            if (wall)
                truth[ByBaker(0, 12)] = new Block(BlockKind.Stone);
            CloseTheExits(wall);
            host.Tick(2.8);
            Assert.AreEqual(wall ? (Spot?)null : ByBaker(0, 8), host.Crumb.Value.Next);
            host.Tick(4);
            Assert.AreEqual(ByBaker(0, wall ? 9 : 8), host.Crumb.Value.Feet);
            Assert.IsNull(host.Crumb.Value.Next);
        }

        private void CloseTheExits(bool wall)
        {
            foreach (int side in new[] { -1, 1 })
                for (int y = wall ? 9 : 10; y <= 10; y++)
                {
                    truth[ByBaker(side, y)] = new Block(BlockKind.Stone);
                    host.Changed(ByBaker(side, y));
                }
        }

        [Test]
        public void TheBakerClimbsOverNewWallsAtTheLipAndDownTheirOuterSide()
        {
            BakersShaft();
            host.Tick(0.5);
            host.Tick(2.75);
            CloseTheExits(true);
            host.Tick(2.8);
            Assert.AreEqual(ByBaker(0, 10), host.Crumb.Value.Next);
            host.Tick(3.8);
            Assert.AreEqual(ByBaker(-2, 11), host.Crumb.Value.Feet);
            host.Tick(4.6);
            Assert.AreEqual(ByBaker(-3, 9), host.Crumb.Value.Feet);
            Assert.AreEqual(ResidentAct.Waiting, host.Crumb.Value.Act);
        }

        [Test]
        public void TheBakerClimbsOutOnAHillAboveTheStartAndWalksDownToTheLamp()
        {
            BakersShaft();
            truth[ByBaker(0, 5)] = new Block(BlockKind.Stone);
            for (int x = -7; x < 0; x++)
                for (int y = 0; y <= 1; y++)
                    truth[ByBaker(x, y)] = default;
            for (int y = 2; y <= 8; y++)
                truth[ByBaker(-7, y)] = default;
            foreach (int x in new[] { -8, -6 })
                for (int y = 9; y <= 10; y++)
                    truth[ByBaker(x, y)] = new Block(BlockKind.Stone);
            truth[ByBaker(-5, 9)] = new Block(BlockKind.Stone);
            host.Tick(0.5);
            host.Tick(5);
            Assert.AreEqual(ByBaker(-7, 11), host.Crumb.Value.Feet);
            host.Tick(6);
            Assert.AreEqual(ByBaker(-3, 9), host.Crumb.Value.Feet);
            Assert.AreEqual(ResidentAct.Waiting, host.Crumb.Value.Act);
        }

        [Test]
        public void ALedgeBesideTheClimbDoesNotLureTheBakerOffTheWall()
        {
            BakersShaft();
            host.Tick(0.5);
            host.Tick(1.5);
            for (int y = 4; y <= 5; y++)
            {
                truth[ByBaker(1, y)] = default;
                host.Changed(ByBaker(1, y));
            }
            host.Tick(1.6);
            Assert.AreEqual(ByBaker(0, 5), host.Crumb.Value.Next);
            host.Tick(4);
            Assert.AreEqual(ByBaker(-3, 9), host.Crumb.Value.Feet);
        }

        [Test]
        public void TheBakerWalksOverABumpOnEitherSide([Values(-1, 1)] int side)
        {
            BakersShaft(4 * side);
            truth[ByBaker(2 * side, 9)] = new Block(BlockKind.Stone);
            host.Tick(0.5);
            host.Tick(3.25);
            Assert.AreEqual(ByBaker(2 * side, 10), host.Crumb.Value.Feet);
            host.Tick(3.5);
            Assert.AreEqual(ByBaker(3 * side, 9), host.Crumb.Value.Feet);
        }

        [Test]
        public void TheBakerWalksOnLooseGround()
        {
            BakersShaft();
            for (int x = -3; x < 0; x++)
                truth[ByBaker(x, 8)] = new Block(BlockKind.Sand);
            host.Tick(0.5);
            host.Tick(3.5);
            Assert.AreEqual(ByBaker(-3, 9), host.Crumb.Value.Feet);
            Assert.AreEqual(ResidentAct.Waiting, host.Crumb.Value.Act);
        }

        [Test]
        public void TheBakerLandsOnLooseGroundAndClimbsAgain()
        {
            BakersShaft();
            host.Tick(0.5);
            host.Tick(1.5);
            truth[Baker] = new Block(BlockKind.Silt);
            host.Changed(Baker);
            void Walls(Block block)
            {
                foreach (int side in new[] { -1, 1 })
                    for (int y = 1; y <= 4; y++)
                    {
                        truth[ByBaker(side, y)] = block;
                        host.Changed(ByBaker(side, y));
                    }
            }
            Walls(default);
            host.Tick(1.6);
            host.Tick(3);
            Assert.AreEqual(ByBaker(0, 1), host.Crumb.Value.Feet);
            Assert.IsNull(host.Crumb.Value.Next);
            Walls(new Block(BlockKind.Stone));
            host.Tick(4);
            host.Tick(7);
            Assert.AreEqual(ByBaker(-3, 9), host.Crumb.Value.Feet);
            Assert.AreEqual(ResidentAct.Waiting, host.Crumb.Value.Act);
        }

        [Test]
        public void TheBakerDropsToTheFirstLandingWhenTheGripGoes()
        {
            BakersShaft();
            host.Tick(0.5);
            host.Tick(1.5);
            Assert.AreEqual(ByBaker(0, 4), host.Crumb.Value.Feet);
            for (int y = 1; y <= 4; y++)
                foreach (int side in new[] { -1, 1 })
                {
                    truth[ByBaker(side, y)] = default;
                    host.Changed(ByBaker(side, y));
                }
            truth[ByBaker(0, 1)] = new Block(BlockKind.Stone, BlockShape.Platform);
            host.Changed(ByBaker(0, 1));
            host.Tick(1.6);
            host.Tick(2.1);
            Assert.AreEqual(ByBaker(0, 2), host.Crumb.Value.Feet);
            Assert.IsNull(host.Crumb.Value.Next);
        }

        [Test]
        public void TheBakerDropsPastALowerGripUntilStanding([Values] bool shortTicks)
        {
            Pc wick = BakersShaft();
            host.Tick(0.5);
            host.Tick(1.5);
            Assert.AreEqual(ByBaker(0, 4), host.Crumb.Value.Feet);
            foreach (int side in new[] { -1, 1 })
                for (int y = 2; y <= 4; y++)
                {
                    Spot at = ByBaker(side, y);
                    truth[at] = y == 2 ? new Block(BlockKind.Silt) : default;
                    host.Changed(at);
                }
            host.Tick(1.625);
            Assert.AreEqual(ByBaker(0, 3), host.Crumb.Value.Next);
            Assert.AreEqual(ByBaker(0, 3), wick.Guest.Residents[ResidentKind.Crumb].Next);
            if (shortTicks)
                for (int i = 1; i < 8; i++)
                    host.Tick(1.625 + i * 0.125);
            host.Tick(2.625);
            Assert.AreEqual(Baker, host.Crumb.Value.Feet);
            Assert.IsNull(host.Crumb.Value.Next);
            Assert.AreEqual(ResidentAct.ToLamp, host.Crumb.Value.Act);
        }

        [Test]
        public void TheBakerFallsOnlyWhenBuriedOrLostBelowTheWorld([Values] bool buried)
        {
            Pc wick = BakersShaft();
            host.Tick(0.5);
            int saves = 0;
            host.ResidentChanged += () => saves++;
            if (buried)
            {
                truth[Baker] = new Block(BlockKind.Stone);
                truth[ByBaker(0, 2)] = new Block(BlockKind.Stone);
                host.Changed(Baker);
                host.Changed(ByBaker(0, 2));
            }
            else
            {
                for (int y = -Ground; y <= 1; y++)
                    for (int x = -1; x <= 1; x++)
                        truth[ByBaker(x, y)] = default;
                host.Changed(ByBaker(0, -1));
            }
            host.Tick(1);
            host.Tick(50);
            Assert.AreEqual(ResidentAct.Fallen, wick.Guest.Residents[ResidentKind.Crumb].Act);
            Assert.AreEqual(1, saves);
        }

        [Test]
        public void ANewCeilingBlocksTheBakersDiagonalEvenWhenTheDestinationFits([Values] bool goingUp)
        {
            BakersShaft();
            truth[ByBaker(-2, 9)] = new Block(BlockKind.Stone);
            host.Tick(0.5);
            double since = goingUp ? 3 : 3.25;
            host.Tick(since);
            Spot from = goingUp ? ByBaker(-1, 9) : ByBaker(-2, 10);
            Spot to = goingUp ? ByBaker(-2, 10) : ByBaker(-3, 9);
            Assert.AreEqual(from, host.Crumb.Value.Feet);
            Assert.AreEqual(to, host.Crumb.Value.Next);
            Spot ceiling = ByBaker(goingUp ? -1 : -3, 11);
            truth[ceiling] = new Block(BlockKind.Stone);
            host.Changed(ceiling);
            host.Tick(since + 0.25);
            Assert.AreEqual(from, host.Crumb.Value.Feet);
            Assert.AreNotEqual(to, host.Crumb.Value.Next);
        }

        [Test]
        public void TheBakersLastChoiceIsAtMostSixColumnsFromTheAim([Values(6, 7)] int distance)
        {
            BakersShaft();
            int first = -3 + distance;
            for (int x = -9; x < first; x++)
                truth[ByBaker(x, 8)] = default;
            host.Tick(0.5);
            host.Tick(5);
            Assert.AreEqual(distance == 6 ? ByBaker(first, 9) : Baker, host.Crumb.Value.Feet);
        }

        [Test]
        public void TheBakerWalksThroughFurnitureWithoutChangingItOrLosingTime()
        {
            BakersShaft();
            host.Tick(0.5);
            var door = new WorldObject(ItemKind.Door, ByBaker(-1, 9));
            objects.Put(door);
            objects.Put(new WorldObject(ItemKind.Chair, ByBaker(-2, 9)));
            host.Tick(0.7);
            host.Tick(0.75);
            Assert.AreEqual(ByBaker(0, 1), host.Crumb.Value.Feet);
            host.Tick(3.5);
            Assert.AreEqual(ByBaker(-3, 9), host.Crumb.Value.Feet);
            Assert.AreSame(door, objects[door.Spot]);
            Assert.AreEqual(ObjectKind.Chair, objects[ByBaker(-2, 9)].Kind);
        }

        [Test]
        public void ReplacingTheFirstLampWithAPlayersLampStillSendsTheBakerToTheStart()
        {
            BakersShaft();
            host.Tick(0.5);
            Spot lamp = ByBaker(-4, 9);
            Chunk chunk = Chunk.Of(lamp);
            objects.Unpack(chunk, new WorldObjects(truth).Pack(chunk));
            objects.Put(new WorldObject(ItemKind.Lamp, lamp));
            host.Tick(0.75);
            host.Tick(4);
            Assert.AreEqual(ByBaker(-1, 9), host.Crumb.Value.Feet);
        }

        [Test]
        public void TheBakerCanStillStepOutOfANewBlock()
        {
            BakersShaft();
            host.Tick(0.5);
            truth[Baker] = new Block(BlockKind.Stone);
            host.Changed(Baker);
            host.Tick(0.6);
            host.Tick(0.75);
            Assert.AreEqual(ByBaker(0, 1), host.Crumb.Value.Feet);
            host.Tick(4);
            Assert.AreEqual(ResidentAct.Waiting, host.Crumb.Value.Act);
        }

        [Test]
        public void TheBakerWaitsOnceForEveryoneThereAndNeverForALaterJoin()
        {
            Pc wick = BakersShaft();
            int here = 0, visiting = 0, late = 0;
            wick.Guest.BakerWaits += () => here++;
            Play(1);
            Pc reed = Connect(2);
            reed.Guest.BakerWaits += () => visiting++;
            reed.Guest.Join();
            Play(1);
            ResidentState climbing = reed.Guest.Residents[ResidentKind.Crumb];
            Assert.AreEqual(ResidentAct.ToLamp, climbing.Act);
            Assert.AreEqual(new Spot(climbing.Feet.X, climbing.Feet.Y + 1), climbing.Next);
            Assert.AreEqual(0, here + visiting);
            Play(3);
            Assert.AreEqual(ByBaker(-3, 9), reed.Guest.Residents[ResidentKind.Crumb].Feet);
            int sent = reed.ToGuest.Sent.Count(message => message[0] == 136);
            Pc third = Connect(3);
            third.Guest.BakerWaits += () => late++;
            third.Guest.Join();
            Play(3);
            Assert.AreEqual(ResidentAct.Waiting, third.Guest.Residents[ResidentKind.Crumb].Act);
            Assert.AreEqual((1, 1, 0), (here, visiting, late));
            Assert.AreEqual(sent, reed.ToGuest.Sent.Count(message => message[0] == 136));
        }

        [Test]
        public void TheBakersFeetTakeTheHighCornerOfEachDiagonal()
        {
            var bank = ByBaker(-1, 1);
            var up = new ResidentState(ResidentKind.Crumb, ResidentAct.ToLamp, Baker, next: bank, since: 10);
            var down = new ResidentState(ResidentKind.Crumb, ResidentAct.ToLamp, bank, next: Baker, since: 12);
            Assert.AreEqual((163.5f, (float)Ground), up.FeetAt(9));
            Assert.AreEqual((163.5f, Ground + 0.5f), up.FeetAt(10.0625));
            Assert.AreEqual((163f, Ground + 1f), up.FeetAt(10.1875));
            Assert.AreEqual((163f, Ground + 1f), down.FeetAt(12.0625));
            Assert.AreEqual((163.5f, Ground + 0.5f), down.FeetAt(12.1875));
            Assert.AreEqual((163.5f, (float)Ground), down.FeetAt(15));
            var rise = new ResidentState(ResidentKind.Crumb, ResidentAct.ToLamp, Baker, next: ByBaker(0, 1), since: 2);
            Assert.AreEqual((163.5f, Ground + 0.5f), rise.FeetAt(2.125));
            Assert.AreEqual((163.5f, (float)Ground), new ResidentState(ResidentKind.Crumb, ResidentAct.Waiting, Baker).FeetAt(2));
        }

        [Test]
        public void AGuestHearsOfCrumbBeforeTheGroundArrives()
        {
            StoppedBaker();
            Pc reed = Joined(1, 124);
            Assert.AreEqual(1, reed.ToGuest.Sent.Count(message => message[0] == 136));
            Assert.Less(reed.ToGuest.Sent.FindIndex(message => message[0] == 136),
                reed.ToGuest.Sent.FindIndex(message => message[0] == 66));
            Assert.AreEqual((byte)1, reed.ToGuest.Sent.Single(message => message[0] == 136)[1]);
            Assert.AreEqual(Baker, reed.Guest.Residents[ResidentKind.Crumb].Feet);
            Pc wick = JoinedHere(2, 164, With());
            Assert.AreEqual(ResidentAct.Stopped, wick.Guest.Residents[ResidentKind.Crumb].Act);
            Assert.AreEqual(1, reed.ToGuest.Sent.Count(message => message[0] == 136));
        }

        [Test]
        public void TheGuestRefusesTheSavedDropBitOnTheWire()
        {
            StoppedBaker();
            Pc reed = Joined(1);
            byte[] message = (byte[])reed.ToGuest.Sent.Single(m => m[0] == 136).Clone();
            message[2] = 0x82;
            reed.Guest.Hear(message);
            Assert.AreEqual(ResidentAct.Stopped, reed.Guest.Residents[ResidentKind.Crumb].Act);
            message[2] = 2;
            reed.Guest.Hear(message);
            Assert.AreEqual(ResidentAct.ToLamp, reed.Guest.Residents[ResidentKind.Crumb].Act);
        }

        [Test]
        public void TheFirstThreeKnocksRepeatAndLeanTheFlameEvenWhenMuted()
        {
            StoppedBaker();
            Pc reed = Joined(1, 163.5f);
            var ear = new ResidentListener();
            var start = new Body(163.5f, Ground + 10, 1, 2);
            ResidentKnock? Hear(double time) => ear.Listen(reed.Guest.Residents.Values, start, time);
            Assert.IsNull(Hear(236));
            Assert.IsNull(Hear(239.99));
            ResidentKnock first = Hear(240).Value;
            Assert.AreEqual((ResidentKind.Crumb, 0f, -1f, true), (first.Kind, first.X, first.Y, first.First));
            Assert.AreEqual(0.7975, first.Gain, 1e-5);
            Assert.IsNull(Hear(240));
            Assert.IsNull(Hear(240.29));
            Assert.IsFalse(Hear(240.3).Value.First);
            Assert.IsNull(Hear(240.59));
            Assert.IsFalse(Hear(240.61).Value.First);
            Assert.IsNull(Hear(243.99));
            Assert.IsFalse(Hear(244).Value.First);
        }

        [Test]
        public void OnlyTheNearestStoppedOneKnocksUpToFortyBlocksThroughStone()
        {
            var crumb = new ResidentState(ResidentKind.Crumb, ResidentAct.Stopped, Baker);
            var peg = new ResidentState(ResidentKind.Peg, ResidentAct.Stopped, new Spot(167, Ground));
            ResidentKnock? At(float x, params ResidentState[] all) =>
                new ResidentListener().Listen(all, new Body(x, Ground + 1, 1, 2), 240);
            Assert.IsNull(At(123.49f, crumb));
            Assert.AreEqual(0.1, At(123.5f, crumb).Value.Gain, 1e-5);
            Assert.AreEqual(1, At(163.5f, crumb).Value.Gain);
            Assert.AreEqual(1, At(123.5f, crumb).Value.X);
            Assert.AreEqual(-1, At(203.5f, crumb).Value.X);
            Assert.AreEqual(ResidentKind.Crumb, At(165.5f, peg, crumb).Value.Kind);
            Assert.AreEqual(ResidentKind.Peg, At(166, crumb, peg).Value.Kind);
            Assert.AreEqual(ResidentKind.Peg, At(166, peg, crumb).Value.Kind);
            Assert.IsNull(At(163.5f, new ResidentState(ResidentKind.Crumb, ResidentAct.ToLamp, Baker)));
        }

        [Test]
        public void TheStoppedBakerAndTheBlockBelowStayUntilWaking()
        {
            StoppedBaker();
            Pc reed = Joined(1, 163.5f);
            foreach (Spot spot in new[] { Baker, new Spot(163, Ground + 1), new Spot(163, Ground - 1) })
                Assert.AreEqual(Refusal.Protected, reed.Guest.Dig(spot, reed.Body));
            Assert.AreNotEqual(Refusal.None, reed.Guest.Gather(Baker, reed.Body));
            Assert.AreEqual(ObjectKind.Crumb, objects[Baker].Kind);
            Assert.IsFalse(objects.IsProtected(new Spot(162, Ground - 1)));
        }

        [Test]
        public void BadNewsOfTheBakerChangesNothing()
        {
            StoppedBaker();
            Pc reed = Joined(1, 163);
            byte[] first = reed.ToGuest.Sent.Single(message => message[0] == 136);
            Assert.AreEqual(8, first.Length);
            foreach (var change in new[] { (1, 3), (2, 0), (2, 9), (4, 2), (6, 2), (7, 2) })
            {
                byte[] bad = (byte[])first.Clone();
                bad[3] = 42;
                bad[change.Item1] = (byte)change.Item2;
                reed.Guest.Hear(bad);
                Assert.AreEqual(1, reed.Guest.Residents.Count);
                Assert.AreEqual(Baker, reed.Guest.Residents[ResidentKind.Crumb].Feet);
            }
            // In the top row there is no room for the head.
            byte[] top = (byte[])first.Clone();
            top[3] = 42;
            System.BitConverter.GetBytes((ushort)(truth.Height - 1)).CopyTo(top, 5);
            reed.Guest.Hear(top);
            Assert.AreEqual(Baker, reed.Guest.Residents[ResidentKind.Crumb].Feet);
        }

        [Test]
        public void FallingRubbleStopsAboveTheBaker()
        {
            StoppedBaker();
            Pile(163, Ground + 4, 1);
            truth[new Spot(163, Ground + 3)] = new Block(BlockKind.Stone);
            Pc reed = Joined(1, 163);
            Undercut(163, Ground + 3);
            Play(3);
            Assert.AreEqual($"{Ground + 2}", RubbleIn(truth, 163));
            Assert.AreEqual(ObjectKind.Crumb, reed.Guest.Objects[Baker].Kind);
        }

        [Test]
        public void ASteadyThreadGivesOneLightAndWakesOneBaker()
        {
            StoppedBaker();
            Pc reed = Joined(1);
            Holds(reed, ThreadEnd.OnObject(Baker));
            Assert.AreEqual(3, Life(1).Light);
            Play(0.6);
            Assert.AreEqual(2, reed.Guest.Lives[1].Light);
            Assert.AreEqual(ResidentAct.ToLamp, reed.Guest.Residents[ResidentKind.Crumb].Act);
            Assert.AreEqual(Baker, host.Crumb.Value.Feet);
            Assert.IsTrue(reed.Guest.Held.IsNothing);
            Assert.IsNull(objects[Baker]);
            Assert.IsNull(reed.Guest.Objects[Baker]);
            Assert.IsFalse(objects.IsProtected(new Spot(163, Ground - 1)));
            Assert.IsEmpty(loose.Ids);
        }

        [Test]
        public void TheLowerOpeningWorksForHalfASecondButTwoShortHoldsNeverAddUp()
        {
            StoppedBaker();
            truth[new Spot(162, Ground + 1)] = new Block(BlockKind.Stone);
            Pc wick = JoinedHere(1, 160.5f, With());
            ThreadEnd end = ThreadEnd.OnObject(Baker);
            wick.Guest.Hold(end, wick.Body);
            host.Tick(0.49);
            wick.Guest.LetGo(wick.Body);
            Assert.AreEqual(3, Life(1).Light);
            host.Tick(1);
            wick.Guest.Hold(end, wick.Body);
            host.Tick(1.49);
            Assert.AreEqual(ResidentAct.Stopped, host.Crumb.Value.Act);
            host.Tick(1.50);
            wick.Guest.LetGo(wick.Body);
            Assert.AreEqual(2, Life(1).Light);
            Assert.AreEqual(ResidentAct.ToLamp, host.Crumb.Value.Act);
        }

        [TestCase("hit")]
        [TestCase("heal")]
        [TestCase("wall")]
        [TestCase("far")]
        [TestCase("dark")]
        [TestCase("ghost")]
        [TestCase("cut")]
        public void AnInterruptedWakeNeedsANewHold(string why)
        {
            StoppedBaker();
            Pc wick = JoinedHere(1, 160.5f, With());
            JoinedHere(2, 161, With());
            if (why == "heal")
                host.Hurt(1, 30, HurtFrom.Boss);
            wick.Guest.Hold(ThreadEnd.OnObject(Baker), wick.Body);
            host.Tick(0.4);
            Assert.IsFalse(wick.Guest.Held.IsNothing);
            switch (why)
            {
                case "hit": host.Hurt(1, 5, HurtFrom.Boss); break;
                case "heal": wick.Guest.Heal(wick.Body); wick.Guest.StopHeal(wick.Body); break;
                case "wall":
                    for (int y = Ground; y <= Ground + 1; y++)
                        truth[new Spot(162, y)] = new Block(BlockKind.Stone);
                    break;
                case "far": StandsAt(wick, 156, Ground + 1); break;
                case "dark": host.GiveLight(1, -3); break;
                case "ghost": host.Hurt(1, 100, HurtFrom.NoArmourHelps); break;
                case "cut": host.CutThread(1); break;
            }
            host.Tick(0.45);
            Assert.IsTrue(wick.Guest.Held.IsNothing);
            if (why == "dark")
                host.GiveLight(1, 3);
            if (why == "ghost")
            {
                Assert.AreEqual(LifeState.Ghost, Life(1).State);
                wick.Guest.Hold(ThreadEnd.OnObject(Baker), wick.Body);
            }
            int light = Life(1).Light;
            host.Tick(1);
            Assert.AreEqual(light, Life(1).Light);
            Assert.AreEqual(ResidentAct.Stopped, host.Crumb.Value.Act);
        }

        [Test]
        public void NeitherPcRingsSleepyBellsOnAWakeThread()
        {
            StoppedBaker();
            Pc reed = Ringer(), friend = Joined(2, 162.5f);
            SleepyBells bells = CallBells(reed);
            StandsAt(friend, 162.5f, BesideThem);
            Holds(friend, ThreadEnd.OnObject(Baker));
            Assert.IsTrue(host.ThreadOf(friend.Player).IsWake);
            Assert.IsTrue(friend.Guest.Bells[reed.Player][2].IsUp);
            Assert.IsFalse(friend.Guest.RingBells(friend.Body, now));

            // Ask anyway, at the same place, with the next request number.
            byte[] hold = friend.ToHost.Sent.Last(message => message[0] == 19);
            byte[] ring = hold.Take(15).Concat(BitConverter.GetBytes(reed.Player)).ToArray();
            ring[0] = RingRequest;
            BitConverter.GetBytes(BitConverter.ToInt32(hold, 3) + 1).CopyTo(ring, 3);
            host.Hear(friend.Player, ring);
            Assert.AreEqual(Refusal.NothingThere, LastAnswer(friend));
            Assert.IsTrue(bells.Bells.All(bell => bell.IsUp));
        }

        [Test]
        public void AHitReportedByTheRescuersPcEndsTheWakeHold()
        {
            StoppedBaker();
            Pc reed = Joined(1);
            int mob = Dummy(162);
            Play(1);
            HurtBy by = Strike(reed, mob);
            Holds(reed, ThreadEnd.OnObject(Baker));
            reed.Guest.BeHit(by, now, reed.Body);
            Play(1);
            Assert.AreEqual(100 - TrundlerHit, Life(1).Health);
            Assert.IsTrue(reed.Guest.Held.IsNothing);
            Assert.AreEqual(ResidentAct.Stopped, host.Crumb.Value.Act);
        }

        [Test]
        public void OnlyTheHeadShowsButTheThreadStillNamesTheFeetAndNeverFlies()
        {
            StoppedBaker();
            truth[new Spot(162, Ground)] = new Block(BlockKind.Stone);
            Pc reed = Joined(1);
            StandsAt(reed, 160.5f, Ground + 1.5f);
            var head = new Spot(163, Ground + 1);
            Assert.AreEqual(head, reed.Guest.WakeAim(reed.Body));
            reed.Guest.Hold(ThreadEnd.OnObject(head), reed.Body);
            Assert.AreEqual(Baker, reed.Guest.Held.Spot);
            Assert.IsTrue(reed.Guest.Held.IsWake);
            Play(0.3);
            Assert.IsTrue(host.ThreadOf(1).IsWake);
            Assert.IsTrue(reed.Guest.Held.IsWake);
            Assert.IsFalse(new ReelTurns().MayFly(reed.Guest.Held));
            Assert.IsNull(Reel.To(truth, reed.Guest.Held, 163.5f, Ground + 1.5f, reed.Body, now));
            Play(0.6);
            Assert.AreEqual(2, Life(1).Light);
        }

        [Test]
        public void TheNearestVisibleCellWinsWithLowerFirstOnATie()
        {
            StoppedBaker();
            Pc wick = JoinedHere(1, 160.5f, With());
            Spot? Aim(float x, float y) => wick.Guest.WakeAim(new Body(x, Ground + y, 1, 2));
            Assert.AreEqual(Baker, Aim(160, 1));
            Assert.AreEqual(new Spot(163, Ground + 1), Aim(160, 1.01f));
            Assert.AreEqual(Baker, Aim(157.5f, 0.5f));
            Assert.IsNull(Aim(157.49f, 0.5f));
            truth[new Spot(162, Ground)] = new Block(BlockKind.Stone);
            Assert.AreEqual(new Spot(163, Ground + 1), Aim(160, 1), "only the farther cell shows");
            truth[new Spot(162, Ground + 1)] = new Block(BlockKind.Stone);
            Assert.IsNull(Aim(160, 1));
            Assert.AreEqual(Refusal.HoldsNoThread, wick.Guest.Hold(ThreadEnd.OnObject(Baker), wick.Body));
            Assert.IsTrue(wick.Guest.Held.IsNothing);
        }

        [Test]
        public void OnlyTheFirstToHoldPaysAndOnlyThoseThereHearWhoWokeTheBaker()
        {
            StoppedBaker();
            Pc wick = JoinedHere(1, 160, With()), reed = JoinedHere(2, 161, With());
            int saves = 0, follows = 0;
            host.ResidentChanged += () => saves++;
            var heard = new System.Collections.Generic.List<int>();
            wick.Guest.BakerWoke += heard.Add;
            reed.Guest.BakerWoke += heard.Add;
            wick.Guest.BakerFollows += () => Assert.Fail("only the rescuer");
            reed.Guest.BakerFollows += () => follows++;
            ThreadEnd end = ThreadEnd.OnObject(Baker);
            reed.Guest.Hold(end, reed.Body);
            wick.Guest.Hold(end, wick.Body);
            Pc third = JoinedHere(3, 160, With());
            Assert.IsTrue(third.Guest.Threads[1].IsWake);
            Assert.AreEqual(ResidentAct.Stopped, third.Guest.Residents[ResidentKind.Crumb].Act);
            host.Tick(0.5);
            Assert.IsEmpty(third.Guest.Threads, "every hold ends with the wake, not at the next tick");
            wick.Guest.Hold(end, wick.Body);
            host.Tick(1);
            Assert.AreEqual((3, 2, 1, 1), (Life(1).Light, Life(2).Light, saves, follows));
            Assert.AreEqual(new[] { 2, 2 }, heard);
            Assert.IsEmpty(third.Guest.Threads);
            Pc late = Connect(4);
            late.Guest.BakerWoke += _ => Assert.Fail("late join");
            late.Guest.Join();
            Play(3);
            Assert.AreEqual(ResidentAct.ToLamp, late.Guest.Residents[ResidentKind.Crumb].Act);
            Assert.IsNull(late.Guest.Objects[Baker]);
        }

        [Test]
        public void ARefusalForAnotherReasonNeverAsksForLight([Values] bool ghost)
        {
            StoppedBaker();
            ARoomToSwingIn();
            Pc reed = Joined(1);
            host.GiveLight(1, -3);
            if (ghost)
            {
                JoinedHere(2, 161, With());
                host.Hurt(1, 100, HurtFrom.NoArmourHelps);
                Assert.AreEqual(LifeState.Ghost, Life(1).State);
            }
            else
            {
                Holds(reed, OnCeiling);
                host.CutThread(1);
            }
            Play(0.3);
            Assert.AreEqual(0, reed.Guest.LightLeft);
            int tips = 0;
            reed.Guest.WakeNeedsLight += () => tips++;
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnObject(Baker), reed.Body));
            Play(0.4);
            Assert.AreEqual(ghost ? Refusal.TooFast : Refusal.NotYet, LastAnswer(reed));
            Assert.IsTrue(reed.Guest.Held.IsNothing);
            Assert.AreEqual(0, tips);
        }

        [Test]
        public void HealingTakesPrecedenceEvenAfterLosingTheLastLight()
        {
            StoppedBaker();
            Pc reed = Joined(1);
            host.Hurt(1, 25, HurtFrom.Boss);
            Play(0.3);
            reed.Guest.Heal(reed.Body);
            Play(0.2);
            host.GiveLight(1, -3);
            int tips = 0;
            reed.Guest.WakeNeedsLight += () => tips++;
            HoldsNot(reed, ThreadEnd.OnObject(Baker), Refusal.NotYet);
            Assert.IsNotNull(Life(1).HealsAt);
            Assert.AreEqual(0, Life(1).Light);
            Assert.AreEqual(0, tips);
        }

        [Test]
        public void TooFarTakesPrecedenceOverMissingLight()
        {
            StoppedBaker();
            Pc reed = Joined(1, 155);
            host.GiveLight(1, -3);
            Play(0.3);
            int tips = 0;
            reed.Guest.WakeNeedsLight += () => tips++;
            HoldsNot(reed, ThreadEnd.OnObject(Baker), Refusal.TooFar, new Body(160, Ground + 1, 1, 2));
            Assert.AreEqual(0, tips);
        }

        [Test]
        public void AHiddenBakerDoesNotAskForLight()
        {
            StoppedBaker();
            Pc reed = Joined(1);
            host.GiveLight(1, -3);
            Play(0.3);
            // A wall the Guest has yet to hear about.
            truth[new Spot(162, Ground)] = truth[new Spot(162, Ground + 1)] = new Block(BlockKind.Stone);
            int tips = 0;
            reed.Guest.WakeNeedsLight += () => tips++;
            HoldsNot(reed, ThreadEnd.OnObject(Baker), Refusal.HoldsNoThread);
            Assert.AreEqual(0, tips);
        }

        [Test]
        public void DoneReadsReasonTwentyTwoButNoneBeyondTheLastEvenWithLightOnThisPc()
        {
            StoppedBaker();
            Pc reed = Joined(1);
            int tips = 0;
            reed.Guest.WakeNeedsLight += () => tips++;
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnObject(Baker), reed.Body));
            Assert.AreEqual(3, reed.Guest.LightLeft);
            byte[] answer = { 71, 1, 0, 0, 0, 29 };
            reed.Guest.Hear(answer);
            Assert.IsTrue(reed.Guest.Held.IsWake);
            Assert.AreEqual(0, tips);
            answer[5] = 22;
            reed.Guest.Hear(answer);
            Assert.IsTrue(reed.Guest.Held.IsNothing);
            Assert.AreEqual(1, tips);
            reed.Guest.Hear(answer);
            Assert.AreEqual(1, tips);
        }

        [TestCase("held")]
        [TestCase("released")]
        [TestCase("replaced")]
        public void LosingTheLastLightDuringAWakeEndsOnlyThatThreadWithOneHint(string when)
        {
            StoppedBaker();
            ARoomToSwingIn();
            Pc reed = Joined(1);
            int tips = 0;
            reed.Guest.WakeNeedsLight += () => tips++;
            Holds(reed, ThreadEnd.OnObject(Baker));
            byte[] yes = reed.ToGuest.Sent.Last(m => m[0] == 71);
            Assert.AreEqual(0, yes[5]);
            host.GiveLight(1, -3);
            PlayATick();
            byte[] no = reed.ToGuest.Sent.Last(m => m[0] == 71);
            Assert.AreEqual((byte)Refusal.NoLight, no[5]);
            Assert.AreEqual(BitConverter.ToInt32(yes, 1), BitConverter.ToInt32(no, 1));
            Assert.AreEqual(0, tips);
            if (when != "held")
                reed.Guest.LetGo(reed.Body);
            if (when == "replaced")
                Assert.AreEqual(Refusal.None, reed.Guest.Hold(OnCeiling, reed.Body));
            reed.Guest.Hear(no);
            Assert.AreEqual(1, tips);
            Assert.AreEqual(when == "replaced" ? OnCeiling : default, reed.Guest.Held);
            Play(1);
            Assert.AreEqual(when == "replaced" ? OnCeiling : default, reed.Guest.Held);
            AssertTheSameThreads(reed);
            Assert.AreEqual(ResidentAct.Stopped, host.Crumb.Value.Act);
            Assert.AreEqual(1, tips);
        }

        [Test]
        public void ANewThreadFromTheHostsOwnHintSurvivesTheOldEnding()
        {
            StoppedBaker();
            ARoomToSwingIn();
            Pc wick = JoinedHere(1, 160, With());
            wick.Guest.WakeNeedsLight += () => wick.Guest.Hold(OnCeiling, wick.Body);
            Holds(wick, ThreadEnd.OnObject(Baker));
            host.GiveLight(1, -3);
            PlayATick();
            Assert.AreEqual(OnCeiling, wick.Guest.Held);
            AssertTheSameThreads(wick);
        }

        [Test]
        public void OnlyAnEndingFromTheHolderRetiresTheWakeNumber()
        {
            StoppedBaker();
            ARoomToSwingIn();
            Pc reed = Joined(1), wick = JoinedHere(2, 161, With());
            int tips = 0;
            reed.Guest.WakeNeedsLight += () => tips++;
            wick.Guest.Hold(OnCeiling, wick.Body);
            Holds(reed, ThreadEnd.OnObject(Baker));
            wick.Guest.LetGo(wick.Body);
            host.GiveLight(1, -3);
            Play(0.3);
            Assert.AreEqual(1, tips);

            host.GiveLight(1, 3);
            Holds(reed, ThreadEnd.OnObject(Baker));
            byte[] answer = (byte[])reed.ToGuest.Sent.Last(m => m[0] == 71).Clone();
            host.CutThread(1);
            Play(0.3);
            answer[5] = 22;
            reed.Guest.Hear(answer);
            Assert.AreEqual(1, tips, "a cut thread is over");
        }

        [Test]
        public void AQuickReleaseStillExplainsTheMissingLightOnceAndLeavesANewerHoldAlone([Values] bool again)
        {
            StoppedBaker();
            ARoomToSwingIn();
            Pc reed = Joined(1);
            host.GiveLight(1, -3);
            Play(0.4);
            int tips = 0;
            reed.Guest.WakeNeedsLight += () => tips++;
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnObject(Baker), reed.Body));
            reed.Guest.LetGo(reed.Body);
            if (again)
                Assert.AreEqual(Refusal.None, reed.Guest.Hold(OnCeiling, reed.Body));
            Assert.AreEqual(0, tips);
            Play(1);
            Assert.AreEqual(1, tips);
            byte[] refusal = reed.ToGuest.Sent.Last(m => m[0] == 71 && m[5] == 22);
            reed.Guest.Hear(refusal);
            Assert.AreEqual(1, tips);
            Assert.AreEqual(again ? OnCeiling : default, reed.Guest.Held);
            Assert.AreEqual(reed.Guest.Held, host.ThreadOf(1));
        }

        [Test]
        public void NoLightMeansOneRefusalAndNoAutomaticRetry()
        {
            StoppedBaker();
            Pc reed = Joined(1);
            host.GiveLight(1, -3);
            int tips = 0;
            reed.Guest.WakeNeedsLight += () => tips++;
            reed.Guest.Hold(ThreadEnd.OnObject(Baker), reed.Body);
            Play(0.4);
            Assert.AreEqual(22, (byte)LastAnswer(reed));
            Assert.IsTrue(reed.Guest.Held.IsNothing);
            Assert.AreEqual(1, tips);
            host.GiveLight(1, 1);
            Play(1);
            Assert.AreEqual(ResidentAct.Stopped, host.Crumb.Value.Act);
            reed.Guest.Hold(ThreadEnd.OnObject(Baker), reed.Body);
            Play(1);
            Assert.AreEqual((1, 0), (tips, Life(1).Light));
            Assert.AreEqual(ResidentAct.ToLamp, host.Crumb.Value.Act);
        }

        [Test]
        public void NoWakeThroughUnknownGroundEvenWithTheRightSpot()
        {
            StoppedBaker();
            Pc reed = Joined(1, 10);
            StandsAt(reed, 160, Ground + 1);
            Assert.IsTrue(reed.Guest.Ground.IsUnknown(Baker));
            Assert.IsNull(reed.Guest.WakeAim(reed.Body));
            Assert.AreEqual(Refusal.HoldsNoThread, reed.Guest.Hold(ThreadEnd.OnObject(Baker), reed.Body));
            Assert.IsFalse(reed.ToHost.Sent.Any(message => message[0] == 19));
            // A Guest guessing from the knock, before the Host even sent this Chunk.
            reed.Guest.Hold(ThreadEnd.OnObject(new Spot(162, Ground)), reed.Body);
            byte[] guess = (byte[])reed.ToHost.Sent.Last().Clone();
            guess[guess.Length - 4] = 163;
            host.Hear(1, guess);
            Assert.IsTrue(host.ThreadOf(1).IsNothing);
            Assert.AreEqual(Refusal.NothingThere, LastAnswer(reed));
        }

        [Test]
        public void ASecondPressOnTheSameBakerBeginsAgain()
        {
            StoppedBaker();
            Pc wick = JoinedHere(1, 161, With());
            var end = ThreadEnd.OnObject(Baker);
            wick.Guest.Hold(end, wick.Body);
            host.Tick(0.3);
            wick.Guest.Hold(end, wick.Body);
            host.Tick(0.5);
            Assert.AreEqual(3, Life(1).Light);
            host.Tick(0.8);
            Assert.AreEqual(2, Life(1).Light);
        }

        [Test]
        public void AHealInProgressDoesNotLetTheThreadSpendItsLight()
        {
            StoppedBaker();
            Pc wick = JoinedHere(1, 160, With());
            host.Hurt(1, 25, HurtFrom.Boss);
            wick.Guest.Heal(wick.Body);
            wick.Guest.Hold(ThreadEnd.OnObject(Baker), wick.Body);
            Assert.IsTrue(wick.Guest.Held.IsNothing);
            Assert.IsNotNull(Life(1).HealsAt);
            Assert.AreEqual(3, Life(1).Light);
        }

        [Test]
        public void OnlyAStoppedBakerInThePlanCanWake()
        {
            objects.Put(new WorldObject(ObjectKind.Crumb, Baker));
            Pc reed = Joined(1);
            HoldsNot(reed, ThreadEnd.OnObject(Baker), Refusal.NothingThere);
            Assert.AreEqual(3, Life(1).Light);
        }

        [Test]
        public void TheHostRechecksBothCellsWhenTheGuestStillSeesAir()
        {
            StoppedBaker();
            Pc reed = Joined(1);
            var end = ThreadEnd.OnObject(Baker);
            truth[new Spot(162, Ground)] = new Block(BlockKind.Stone);
            truth[new Spot(162, Ground + 1)] = new Block(BlockKind.Stone);
            HoldsNot(reed, end, Refusal.HoldsNoThread);
            truth[new Spot(162, Ground)] = default;
            StandsAt(reed, 156, Ground + 0.5f);
            Play(2);
            HoldsNot(reed, end, Refusal.TooFar, new Body(162, Ground + 0.5f, 1, 2));
            Assert.AreEqual(3, Life(1).Light);
        }

        [Test]
        public void LeavingCancelsTheWakeAndOldRequestsDoNotStartOrStopAnother()
        {
            StoppedBaker();
            Pc reed = Joined(1);
            ThreadEnd end = ThreadEnd.OnObject(Baker);
            Holds(reed, end);
            byte[] before = reed.ToHost.Sent.Last(message => message[0] == 19);
            var character = new SavedCharacter(reed.Character.Id, "Reed", Bag.ToStartWith());
            Leave(reed);
            Play(1);
            reed = Joined(1, 160, character);
            host.Hear(1, before);
            Play(1);
            Assert.AreEqual(3, Life(1).Light);
            Holds(reed, end);
            reed.Guest.LetGo(reed.Body);
            byte[] release = reed.ToHost.Sent.Last(message => message[0] == 20);
            Holds(reed, end);
            host.Hear(1, release);
            Play(0.6);
            host.Hear(1, reed.ToHost.Sent.Last(message => message[0] == 19));
            Play(1);
            Assert.AreEqual(2, Life(1).Light);
            Assert.IsTrue(host.ThreadOf(1).IsNothing);
        }

        [Test]
        public void AThreadToWakeTheBakerCarriesNoSparkOrWeaponBonus()
        {
            StoppedBaker();
            Pc reed = Joined(1, character: Armed(ItemKind.PocketCandle, ItemKind.Springbow));
            Pc wick = JoinedHere(2, 160, With());
            var seen = new System.Collections.Generic.List<Blow>();
            wick.Guest.WeaponUsed += seen.Add;
            var end = ThreadEnd.OnObject(Baker);
            Holds(reed, end);
            Blow candle = Plain(reed, ItemKind.PocketCandle);
            Assert.IsFalse(ThreadSpark.Runs(reed.Guest.AlongThread(candle, 163.5f, Ground + 0.5f)));
            Assert.IsTrue(reed.Guest.OnThread(Plain(reed, ItemKind.StrayHand), 20, 0).Thread.IsNothing);
            reed.Guest.Use(Forged(candle, end, 0), reed.Body);
            Play(0.15);
            Assert.IsTrue(seen.Single().Thread.IsNothing);
            reed.Guest.LetGo(reed.Body);
            Assert.IsTrue(reed.Guest.OnThread(Plain(reed, ItemKind.Springbow), 9, 0, 0.1).Thread.IsNothing);
            reed.Guest.Use(Forged(Plain(reed, ItemKind.Springbow), end, 9), reed.Body);
            Play(0.4);
            Assert.AreEqual(2, seen.Count);
            Assert.IsTrue(seen.Last().Thread.IsNothing);
        }

        [Test]
        public void AWorldWithNoFindHasNoBakerOrKnock()
        {
            Pc reed = Joined(1);
            Assert.IsEmpty(reed.Guest.Residents);
            Assert.IsNull(new ResidentListener().Listen(reed.Guest.Residents.Values, reed.Body, 240));
        }
    }
}
