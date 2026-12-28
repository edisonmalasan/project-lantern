using System;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        // A level way to the first lamp. A bank beyond the cellar can cut the way in two.
        private const ResidentKind Carpenter = ResidentKind.Peg;
        private static Spot Cellar(int side, int across = 0, int up = 0) => OnGround(160 + side * (across - 50), up);

        private void PegWorld(int side = 1, bool bank = false, bool closed = false, bool crumb = false)
        {
            Spot feet = Cellar(side), lamp = Cellar(side, 100);
            var plan = new WorldPlan
            {
                Surface = new int[truth.Width], LayerBorder = new int[truth.Width],
                Start = Cellar(side, 104), Belfry = new Area(1, 1, 3, 3)
            };
            plan.Reserved.Add(new Area(feet.X - 2, Ground - 1, 5, 5));
            plan.Finds.Add(new Find(FindKind.Peg, feet));
            plan.Finds.Add(new Find(FindKind.Lamp, lamp));
            objects.Put(new WorldObject(ObjectKind.Peg, feet));
            objects.Put(new WorldObject(ObjectKind.Lamp, lamp));
            if (crumb)
            {
                plan.Finds.Add(new Find(FindKind.Crumb, Cellar(side, 105)));
                objects.Put(new WorldObject(ObjectKind.Crumb, Cellar(side, 105)));
            }
            if (bank)
                Plug(Cellar(side, 6).X);
            if (closed)
            {
                foreach (int dx in new[] { -2, 2 })
                    for (int up = 0; up < 3; up++)
                        truth[Cellar(side, dx, up)] = new Block(dx == 2 && up < 2 ? BlockKind.Timber : BlockKind.Stone);
                for (int dx = -2; dx <= 2; dx++)
                    truth[Cellar(side, dx, 3)] = new Block(BlockKind.Stone);
            }
            typeof(SavedWorld).GetProperty(nameof(SavedWorld.Plan)).SetValue(harbour, plan);
            var from = typeof(WorldResidents).GetMethod("From", BindingFlags.NonPublic | BindingFlags.Static);
            typeof(SavedWorld).GetProperty(nameof(SavedWorld.Residents)).SetValue(harbour,
                from.Invoke(null, new object[] { plan, truth, objects, harbour.Rooms }));
            host = new WorldHost(harbour);
        }

        private Pc FreePeg(int side = 1)
        {
            Spot feet = Cellar(side);
            Pc pc = JoinedHere(1, feet.X + 0.5f, With());
            Assert.AreEqual(feet, pc.Guest.WakeAim(pc.Body));
            Assert.AreEqual(Refusal.None, pc.Guest.Hold(ThreadEnd.OnObject(feet), pc.Body));
            host.Tick(0.49);
            Assert.AreEqual(ResidentAct.Stopped, Peg.Act);
            host.Tick(0.5);
            Assert.AreEqual(2, Life(1).Light);
            Assert.AreEqual(ResidentAct.ToLamp, Peg.Act);
            Assert.IsNull(objects[feet]);
            return pc;
        }

        [Test]
        public void PegWalksOutOfAMadeCellarOnTheHost([Values(1, 64)] int seed)
        {
            var saved = new SavedWorld(Guid.NewGuid(), "Cellar", WorldMaker.Make((ulong)seed, WorldRecipe.Larger));
            var keeper = new WorldHost(saved);
            Spot feet = saved.Residents.All[Carpenter].Feet;
            Spot lamp = saved.Plan.Finds.Single(f => f.Kind == FindKind.Lamp && f.Spot.Y == saved.Plan.Start.Y
                && Math.Abs(f.Spot.X - saved.Plan.Start.X) <= 6).Spot;
            var body = new Body(feet.X + 0.5f, feet.Y + 1, 1, 2);
            WorldGuest pc = keeper.JoinHere(1, With(), body);
            Assert.AreEqual((feet.X > lamp.X, 50), (pc.Quests.PegRight.Value, pc.Quests.Depth));
            Area cellar = saved.Plan.Reserved.Find(area => area.Contains(feet));
            int door = saved.World[new Spot(cellar.X, feet.Y)].Kind == BlockKind.Timber ? cellar.X : cellar.Right;
            for (int up = 0; up < 2; up++)
            {
                var at = new Spot(door, feet.Y + up);
                saved.World[at] = saved.World[at].Dug();
                keeper.Changed(at);
            }
            Assert.AreEqual(Refusal.None, pc.Hold(ThreadEnd.OnObject(feet), body));
            keeper.Tick(0.5);
            Assert.IsNull(pc.Quests.PegRight);
            keeper.See(1, new Body(lamp.X + 0.5f, lamp.Y + 1, 1, 2));
            keeper.Tick(300);
            ResidentState stopped = pc.Residents[Carpenter];
            int dx = stopped.Feet.X - lamp.X, dy = stopped.Feet.Y - lamp.Y;
            Measured($"Seed {seed}: Peg at {stopped.Feet}, lamp at {lamp}, after 300 s.");
            keeper.Tick(311);
            if (stopped.Act == ResidentAct.ToLamp && dx * dx + dy * dy <= 40 * 40)
            {
                // At this lamp the player can still see the last reachable footing.
                Assert.AreEqual(stopped.Feet, pc.Residents[Carpenter].Feet);
                keeper.See(1, new Body(lamp.X + 100.5f, lamp.Y + 1, 1, 2));
                keeper.Tick(312);
                keeper.Tick(323);
            }
            ResidentState it = pc.Residents[Carpenter];
            Assert.AreEqual(ResidentAct.Waiting, it.Act, $"Stopped at {stopped.Feet}, now {it.Feet}, next {it.Next}, lamp {lamp}");
            Assert.AreEqual(1, Math.Abs(it.Feet.X - lamp.X));
            Assert.AreEqual(lamp.Y, it.Feet.Y);
            Assert.AreEqual(ResidentAct.Stopped, pc.Residents[BakerKind].Act);
        }

        [Test]
        public void PegAndCrumbKnockForDifferentListenersAndIceUnderPegCannotMelt()
        {
            PegWorld(crumb: true);
            var reed = JoinedHere(1, 110.5f, With());
            var both = reed.Guest.Residents.Values;
            ResidentKnock? Knock(float x, double time) => new ResidentListener().Listen(both, new Body(x, Ground + 1, 1, 2), time);
            Assert.IsNull(Knock(120.5f, 239.9));
            Assert.AreEqual(Carpenter, Knock(120.5f, 240)?.Kind);
            Assert.AreEqual(Carpenter, Knock(150.5f, 240)?.Kind);
            Assert.IsNull(Knock(150.6f, 240));
            Assert.AreEqual(ResidentKind.Crumb, Knock(214, 240)?.Kind);
            Spot ice = OnGround(110, -1);
            truth[ice] = new Block(BlockKind.ClearIce);
            host.Melt(new[] { ice });
            Assert.AreEqual(BlockKind.ClearIce, truth[ice].Kind);
            Assert.AreEqual(Refusal.Protected, reed.Guest.Dig(ice, reed.Body));
            for (int dy = -1; dy <= 1; dy++)
                Assert.IsTrue(objects.IsProtected(OnGround(110, dy)));
            Pile(110, Ground + 4, 1);
            truth[OnGround(110, 3)] = new Block(BlockKind.Stone);
            Undercut(110, Ground + 3);
            Play(3);
            Assert.AreEqual($"{Ground + 2}", RubbleIn(truth, 110));
        }

        [Test]
        public void TwoThreadsPayOnlyOnceForPegAndLeaveTheBakersThreadAlone()
        {
            PegWorld(crumb: true);
            Pc a = JoinedHere(1, 214, With()), b = JoinedHere(2, 111, With()), c = JoinedHere(3, 110, With());
            int woke = 0, follows = 0, baker = 0;
            a.Guest.PegWoke += who => woke = who;
            b.Guest.PegFollows += () => follows++;
            c.Guest.PegFollows += () => Assert.Fail("Only the rescuer hears resident.follows.");
            a.Guest.BakerWoke += who => baker = who;
            b.Guest.Hold(ThreadEnd.OnObject(OnGround(110, 1)), b.Body);
            c.Guest.Hold(ThreadEnd.OnObject(OnGround(110)), c.Body);
            host.Tick(0.2);
            a.Guest.Hold(ThreadEnd.OnObject(OnGround(215)), a.Body);
            host.Tick(0.5);
            Assert.AreEqual((2, 1, 0), (woke, follows, baker));
            Assert.AreEqual((2, 3), (Life(2).Light, Life(3).Light));
            Assert.IsTrue(a.Guest.Held.IsWake && b.Guest.Held.IsNothing && c.Guest.Held.IsNothing);
            host.Tick(0.71);
            Assert.AreEqual(1, baker);
            Assert.AreEqual(BunStage.NotYet, c.Guest.Quests.Bun, "Crumb has no room yet");
            host.Tick(30);
            Assert.AreEqual(OnGround(211), Walker.Feet);
            Assert.AreEqual(OnGround(209), Peg.Feet);
            Assert.AreEqual(ResidentAct.Waiting, Peg.Act);
        }

        [Test]
        public void PegMustLeaveTheCellarButAnyExitWillDo([Values] bool timber)
        {
            PegWorld(bank: true, closed: true);
            FreePeg();
            host.See(1, new Body(210, Ground + 1, 1, 2));
            host.Tick(1);
            host.Tick(20);
            Assert.AreEqual(Cellar(1), Peg.Feet);
            Assert.IsNull(Peg.Next);
            int wall = timber ? 2 : -2;
            Becomes(Cellar(1, wall), default);
            Becomes(Cellar(1, wall, 1), default);
            host.Tick(21);
            Assert.AreEqual(Cellar(1, wall / 2), Peg.Next);
            host.Tick(30);
            Assert.IsNull(Peg.Next);
            host.Tick(41);
            Assert.AreEqual(OnGround(211), Peg.Feet);
        }

        private Pc PegAtTheBank(int side, float away = 95)
        {
            PegWorld(side, bank: true);
            Pc watcher = FreePeg(side);
            host.See(1, new Body(Cellar(side, 5).X + 0.5f + side * away, Ground + 1, 1, 2));
            host.Tick(1.75);
            Assert.AreEqual((Cellar(side, 5), (Spot?)null), (Peg.Feet, Peg.Next));
            return watcher;
        }

        [Test]
        public void PegOnlyMovesUnseenAndArrivesOnceWithoutAStepOrALine([Values(-1, 1)] int side)
        {
            Pc watcher = PegAtTheBank(side, 40.1f);
            int lines = 0, searches = host.Searches;
            watcher.Guest.PegWaits += () => lines++;
            host.Tick(11.65);
            Assert.AreEqual(Cellar(side, 5), Peg.Feet);
            Assert.AreEqual(searches, host.Searches);
            host.See(1, new Body(Cellar(side, 100).X + 0.5f, Ground + 1, 1, 2));
            host.Tick(11.85);
            var it = watcher.Guest.Residents[Carpenter];
            Assert.AreEqual((Cellar(side, 101), ResidentAct.Waiting, (Spot?)null), (it.Feet, it.Act, it.Next));
            Assert.AreEqual(0, lines);
            Assert.AreEqual(1, watcher.Guest.Residents.Count);
            now = 11.85;
            Pc friend = Joined(2, it.Feet.X);
            Assert.AreEqual(it.Feet, friend.Guest.Residents[Carpenter].Feet);
            Assert.IsNull(friend.Guest.Residents[Carpenter].Next);
        }

        [Test]
        public void EvenAGhostAtFortyStartsPegsWaitAgain([Values] bool ghost)
        {
            PegAtTheBank(1);
            JoinedHere(2, 210, With());
            host.Tick(9.75);
            if (ghost)
                host.Hurt(2, 100, HurtFrom.NoArmourHelps);
            host.See(2, new Body(155.5f, Ground + 1, 1, 2));
            host.Tick(9.8);
            host.See(2, new Body(155.6f, Ground + 1, 1, 2));
            host.Tick(10);
            host.Tick(19.9);
            Assert.AreEqual(OnGround(115), Peg.Feet);
            host.Tick(20.1);
            Assert.AreEqual(OnGround(211), Peg.Feet);
        }

        [Test]
        public void AnEmptyWorldAndAReopenedWorldGivePegNoTime()
        {
            PegAtTheBank(1);
            host.Tick(9);
            host.Disconnect(1);
            host.Tick(30);
            Assert.AreEqual(OnGround(115), Peg.Feet);
            JoinedHere(2, 210, With());
            host.Tick(31);
            host.Tick(39);
            Assert.AreEqual(OnGround(115), Peg.Feet);
            Reopen();
            JoinedHere(3, 210, With());
            host.Tick(40);
            host.Tick(49.9);
            Assert.AreEqual(OnGround(115), Peg.Feet);
            host.Tick(50.1);
            Assert.AreEqual(OnGround(211), Peg.Feet);
        }

        [Test]
        public void PegUsesANewWayOrWaitsForAFreePlace([Values] bool opens)
        {
            PegAtTheBank(1);
            host.Tick(8);
            if (opens)
            {
                Plug(116, gone: true);
                host.Tick(9);
                Assert.AreEqual(OnGround(116), Peg.Next);
                host.Tick(20);
                Assert.AreEqual(OnGround(159), Peg.Feet);
            }
            else
            {
                Becomes(OnGround(209), new Block(BlockKind.Stone));
                Becomes(OnGround(211), new Block(BlockKind.Stone));
                host.Tick(9);
                host.Tick(20);
                Assert.AreEqual(OnGround(115), Peg.Feet);
                Becomes(OnGround(209), default);
                host.Tick(21);
                Assert.AreEqual(OnGround(209), Peg.Feet);
            }
        }

        [Test]
        public void PegWakesThroughTheRoofAndWaitsForTheDoor()
        {
            PegWorld(closed: true);
            Becomes(OnGround(110, 3), default);
            var above = new Body(110.5f, Ground + 4, 1, 2);
            WorldGuest pc = host.JoinHere(1, With(), above);
            Assert.AreEqual(OnGround(110, 1), pc.WakeAim(above));
            Assert.AreEqual(Refusal.None, pc.Hold(ThreadEnd.OnObject(OnGround(110, 1)), above));
            host.Tick(0.5);
            Assert.AreEqual(2, Life(1).Light);
            Assert.IsNull(Peg.Next);
            Becomes(OnGround(112), default);
            Becomes(OnGround(112, 1), default);
            host.Tick(1);
            Assert.AreEqual(OnGround(111), Peg.Next);
        }

        [Test]
        public void PegTakesTheFirstPlaceWhenCrumbHasARoom()
        {
            PegWorld(crumb: true);
            House(220);
            FreePeg();
            Pc wick = JoinedHere(2, 215, With());
            wick.Guest.Hold(ThreadEnd.OnObject(OnGround(215)), wick.Body);
            host.Tick(1);
            host.Tick(8);
            Assert.AreEqual(ResidentAct.Housed, Walker.Act);
            host.Tick(30);
            Assert.AreEqual((ResidentAct.Waiting, OnGround(211)), (Peg.Act, Peg.Feet));
            Assert.IsNull(harbour.Quests.Mark);
        }

        [Test]
        public void CrumbComesSecondAndTheBossCannotPutThemOnTopOfPeg()
        {
            PegWorld(crumb: true);
            Pc reed = FreePeg();
            int lines = 0;
            reed.Guest.PegWaits += () => lines++;
            host.Tick(30);
            Assert.AreEqual(1, lines);
            Pc wick = JoinedHere(2, 215, With());
            wick.Guest.Hold(ThreadEnd.OnObject(OnGround(215)), wick.Body);
            host.Tick(30.5);
            host.Tick(34);
            Assert.AreEqual(OnGround(211), Peg.Feet);
            Assert.AreEqual(OnGround(209), Walker.Feet);
            host.SetBoss(NearBaker(209));
            Assert.AreEqual(OnGround(209), Walker.Feet);
        }

        [Test]
        public void PegCannotTakeTheUnseenWayBackFromALostRoom()
        {
            PegWorld();
            House(240);
            FreePeg();
            host.Tick(30);
            Assert.AreEqual(ResidentAct.ToRoom, Peg.Act);
            Plug(218);
            TakeAway(240);
            host.Tick(31);
            Assert.AreEqual(ResidentAct.ToLamp, Peg.Act);
            Spot at = Peg.Feet;
            Assert.Greater(at.X, 218);
            Reopen();
            JoinedHere(2, 110, With());
            host.Tick(32);
            host.Tick(45);
            host.Tick(60);
            Assert.AreEqual((at, ResidentAct.ToLamp), (Peg.Feet, Peg.Act));
        }

        [Test]
        public void PegCannotGoWhileTalking()
        {
            PegAtTheBank(1);
            host.ResidentBusy = who => who == Carpenter;
            host.Tick(12);
            Assert.AreEqual(OnGround(115), Peg.Feet);
            host.ResidentBusy = null;
            host.Tick(13);
            host.Tick(24);
            Assert.AreEqual(OnGround(211), Peg.Feet);
        }

        [Test]
        public void AGuestSeesPegsStepButOnlyTheWholeOneIsSaved()
        {
            PegWorld(crumb: true);
            FreePeg();
            now = 0.5;
            Pc friend = Connect(2, 210);
            int lines = 0;
            friend.Guest.PegWoke += _ => lines++;
            friend.Guest.Join();
            Play(5);
            ResidentState seen = friend.Guest.Residents[Carpenter];
            Assert.IsTrue(seen.Next.HasValue);
            Assert.Greater(seen.Feet.X, 110);
            Assert.AreEqual(0, lines);
            Spot feet = Peg.Feet;
            Reopen();
            Assert.AreEqual((feet, (Spot?)null), (Peg.Feet, Peg.Next));
            host.Tick(10);
            Assert.AreEqual(OnGround(feet.X + 1), Peg.Next);
            host.Tick(40);
            Assert.AreEqual(ResidentAct.Stopped, Walker.Act);
            Assert.AreEqual((ResidentAct.Waiting, OnGround(211)), (Peg.Act, Peg.Feet));
        }
    }
}
