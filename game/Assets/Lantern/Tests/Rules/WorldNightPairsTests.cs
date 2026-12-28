using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Moving the calm lost things of the Night, pairs that find each other, Claim tickets and the goal's bell
    /// (#98, slice 2R-3; docs/sandbox/ticket-night-of-lost-things.md, section 3).
    /// </summary>
    public sealed class WorldNightPairsTests
    {
        private const double Tick = 0.05;
        private const int Ground = 190;
        private static readonly DateTime Evening = new DateTime(2026, 12, 28, 21, 0, 0, DateTimeKind.Utc);
        private static readonly Area Plot = new Area(100, Ground, WorldNight.PlotWidth, WorldNight.PlotHeight);

        private sealed class Pc
        {
            public int Player, Bells;
            public SavedCharacter Character;
            public WorldGuest Guest;
            public PretendLine ToHost, ToGuest;
            public Body Body;
            public readonly List<HitAnswer> Answers = new List<HitAnswer>();
            public readonly List<Refusal> Refused = new List<Refusal>();
            public readonly List<int> TicketsGot = new List<int>();
            public readonly List<NightNotice> Notices = new List<NightNotice>();

            public int Tickets => Character.Bag.CountOf(ItemKind.ClaimTicket)
                + Character.Owed.Things.Where(one => one.Kind == ItemKind.ClaimTicket).Sum(one => one.Count);

            public void Listens()
            {
                Guest.NightGoalReached += () => Bells++;
                Guest.HitAnswered += (_, answer) => Answers.Add(answer);
                Guest.HostRefused += why => Refused.Add(why);
                Guest.NightNoticed += Notices.Add;
                Guest.Got += (mob, _, things) =>
                {
                    if (mob == 0)
                        TicketsGot.Add(things.Where(one => one.Kind == ItemKind.ClaimTicket).Sum(one => one.Count));
                };
            }
        }

        private SavedWorld saved;
        private WorldHost host;
        private double now;
        private int lastUse;
        private readonly List<Pc> pcs = new List<Pc>();
        private readonly List<(int Pairs, int Goal, int[] Movers)> scored = new List<(int, int, int[])>();
        // The first pair of the Night.
        private int a, b;

        // ---- The Night

        // The Host's own player is 1. The first pair is of this kind, and nobody has touched it.
        private void Opens(LostThingKind kind, int players = 1)
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                pcs.Clear();
                scored.Clear();
                now = 0;
                var world = new World(240, 240) { SkyFrom = 210 };
                for (int y = Ground - 3; y <= Ground; y++)
                    for (int x = 0; x < world.Width; x++)
                        world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
                saved = new SavedWorld(new Guid(seed, 0, 0, new byte[8]), "Old Harbour", world);
                Hosts();
                saved.Bosses.IsBeaten(Hush.Number);
                JoinedHere(1);
                Step(WorldClock.DayLasts + WorldClock.BrightLasts - saved.Clock.Time);
                Assert.AreEqual(NightPhase.Open, host.Night.Phase);
                if (host.Night.Twins[0].Kind != kind)
                    continue;
                (a, b) = (host.Night.Twins[0].Id, host.Night.Twins[1].Id);
                for (int player = 2; player <= players; player++)
                    Joined(player);
                // Whoever joins needs time, and the pair has walked meanwhile.
                Put(a, 5, true);
                Put(b, 25, false);
                Step(0);
                return;
            }
            Assert.Fail($"No Night begins with a {kind}.");
        }

        private void Hosts()
        {
            host = new WorldHost(saved, stallPlot: Plot);
            host.PairScored += (pairs, goal, movers) => scored.Add((pairs, goal, movers.OrderBy(one => one).ToArray()));
        }

        private Pc JoinedHere(int player, float at = 15)
        {
            var pc = new Pc { Player = player, Body = BodyAt(at), Character = new SavedCharacter(Guid.NewGuid(), $"Host{player}", Pockets()) };
            pc.Guest = host.JoinHere(player, pc.Character, pc.Body);
            pc.Listens();
            pcs.Add(pc);
            return pc;
        }

        private Pc Joined(int player, float at = 15)
        {
            var pc = new Pc { Player = player, Body = BodyAt(at), Character = new SavedCharacter(Guid.NewGuid(), $"Player{player}", Pockets()) };
            pc.ToHost = new PretendLine(100 + player, bytes => host.Hear(player, bytes));
            pc.ToGuest = new PretendLine(150 + player, bytes => pc.Guest.Hear(bytes));
            pc.Guest = new WorldGuest(pc.Character, bytes => pc.ToHost.Send(now, bytes));
            pc.Listens();
            host.Connect(player, bytes => pc.ToGuest.Send(now, bytes));
            host.See(player, pc.Body);
            pcs.Add(pc);
            pc.Guest.Join();
            Play(3);
            Assert.IsTrue(pc.Guest.IsIn);
            return pc;
        }

        private static Bag Pockets()
        {
            Bag bag = Bag.ToStartWith();
            bag.Add(new Stack(ItemKind.Icicle, 1));
            return bag;
        }

        // From the plot's left edge, as every place here.
        private static Body BodyAt(float at) => new Body(Plot.X + at, Ground + 1.4f, 0.8f, 0.8f);

        private void Goes(Pc pc, float at)
        {
            pc.Body = BodyAt(at);
            host.See(pc.Player, pc.Body);
        }

        private void Step(double passed)
        {
            now += passed;
            saved.Clock.Passes(passed);
            foreach (Pc pc in pcs)
            {
                pc.ToHost?.Deliver(now);
                pc.Guest.SendHits(now, pc.Body);
            }
            host.Tick(now);
            foreach (Pc pc in pcs)
                pc.ToGuest?.Deliver(now);
        }

        private void Play(double seconds, Action before = null, double step = Tick)
        {
            for (double end = now + seconds; now + 1e-9 < end;)
            {
                before?.Invoke();
                Step(Math.Min(step, end - now));
            }
        }

        // ---- The twins

        private object StateOf(int twin)
        {
            var all = (System.Collections.IEnumerable)typeof(WorldNight).GetField("twins", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(host.Night);
            foreach (object one in all)
                if ((int)one.GetType().GetField("Id").GetValue(one) == twin)
                    return one;
            Assert.Fail($"There is no twin {twin}.");
            return null;
        }

        private void Set(int twin, string field, object value)
        {
            object state = StateOf(twin);
            state.GetType().GetField(field).SetValue(state, value);
        }

        private void Put(int twin, float at, bool facesRight)
        {
            Set(twin, "X", Plot.X + at);
            Set(twin, "FacesRight", facesRight);
        }

        private void Found(int pairs) => typeof(WorldNight).GetProperty("PairsScored").SetValue(host.Night, (ushort)pairs);

        private bool IsThere(int twin) => host.Night.Twins.Any(one => one.Id == twin);

        // As the Host has it at this moment, also between two steps.
        private NightTwin Now(int twin) => (NightTwin)StateOf(twin).GetType().GetMethod("Snapshot").Invoke(StateOf(twin), null);

        private float At(int twin) => Now(twin).X - Plot.X;

        // Far from each other, whatever they do.
        private void Apart()
        {
            Put(a, 3, true);
            Put(b, 27, false);
        }

        // ---- What players do

        private Blow Strikes(Pc pc, int twin, ItemKind weapon = ItemKind.StrayHand, bool facesLeft = false)
        {
            var blow = new Blow(pc.Player, ++lastUse, weapon, weapon, pc.Body.X, pc.Body.Y, facesLeft ? -1 : 1, 0, now, 1, 1f, facesLeft);
            pc.Guest.Use(blow, pc.Body);
            pc.Guest.Hit(new WeaponHit(pc.Player, blow.Use, HitTarget.LostThing(twin), now), now, pc.Body);
            pc.Guest.SendHits(now, pc.Body);
            return blow;
        }

        private void Holds(Pc pc, int twin) => Assert.AreEqual(Refusal.None, pc.Guest.Hold(ThreadEnd.OnLostThing(twin), pc.Body));

        private void Taps(Pc pc, int twin)
        {
            Holds(pc, twin);
            Assert.AreEqual(Refusal.None, pc.Guest.Pull(ThreadEnd.OnLostThing(twin), pc.Body));
        }

        // It lies where this player let go of it.
        private void CarriedAndLeft(Pc pc, int twin, float at)
        {
            Goes(pc, at);
            Put(twin, at, true);
            Holds(pc, twin);
            Play(0.3);
            Assert.AreEqual(pc.Player, Now(twin).HeldBy);
            pc.Guest.LetGo(pc.Body);
            Play(0.1);
        }

        // ---- Nobody touches them

        [Test]
        public void AnUntouchedPairWalksPastEachOther()
        {
            Opens(LostThingKind.Boot, players: 2);
            Play(4.5);
            Assert.Greater(At(a), At(b));
            Assert.AreEqual((0, 0, 0), (host.Night.PairsScored, pcs[0].Tickets, pcs[1].Tickets));
            Assert.IsEmpty(scored);
        }

        // ---- A blow

        [Test]
        public void IcicleShovesOnlyARealBodySeenPastCover([Values] bool seen, [Values] bool guest)
        {
            Opens(LostThingKind.Boot, players: guest ? 2 : 1);
            Pc wick = pcs.Last();
            Goes(wick, 8.5f);
            saved.World[new Spot(Plot.X + 9, Ground + 1)] = new Block(BlockKind.Stone);
            Set(a, "BowLeft", 10.0);
            Play(0.7, () =>
            {
                Put(a, 10.5f, false);
                Set(a, "Y", Ground + (seen ? 3f : 2.45f));
            });
            Put(a, 11, false);
            Set(a, "Y", Ground + 3f);
            Strikes(wick, a, ItemKind.Icicle);
            if (guest)
                Play(0.35);
            Assert.AreEqual(seen ? HitRefusal.None : HitRefusal.NothingThere, wick.Answers.Single().Refusal);
        }

        [TestCase(ItemKind.StrayHand)]
        [TestCase(ItemKind.Icicle)]
        public void ABlowShovesThreeBlocksAndDoesNothingElse(ItemKind weapon)
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            int light = 0;
            host.LightWon += (_, won) => light += won;
            Goes(wick, 9);
            Put(a, 10, false);
            Strikes(wick, a, weapon);
            Play(0.2);
            Assert.AreEqual(13, At(a), 0.01f, "away from the attacker, 15 Blocks a second");
            Assert.AreEqual(1, wick.Answers.Count);
            Assert.AreEqual((HitRefusal.None, 0, 0, false), (wick.Answers[0].Refusal, wick.Answers[0].Damage, wick.Answers[0].Light, wick.Answers[0].Opens));
            Assert.AreEqual(0, light);
            Assert.IsEmpty(host.TakingPart.Of(a, now));
            Assert.AreEqual(0, host.Weapons.Marks.CountOf(HitTarget.LostThing(a), 1, weapon));
            Assert.AreEqual(0, Now(a).WaitingUntil);
            Play(1);
            Assert.AreEqual(10, At(a), 0.3f, "it walks on as it looked");
        }

        [Test]
        public void ABlowPushesAwayFromTheAttackerAndNeverOffThePlot()
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            foreach ((float at, float from, bool facesLeft, float to) in new[]
            {
                (10f, 11f, true, 7f), (10f, 10f, true, 7f), (10f, 10f, false, 13f), (28.5f, 27.5f, false, 29.55f), (1.5f, 2.5f, true, 0.45f)
            })
            {
                Goes(wick, from);
                Put(b, 20, true);
                Put(a, at, facesLeft);
                Strikes(wick, a, facesLeft: facesLeft);
                float farthest = at;
                Play(0.2, () => farthest = to < at ? Math.Min(farthest, At(a)) : Math.Max(farthest, At(a)));
                farthest = to < at ? Math.Min(farthest, At(a)) : Math.Max(farthest, At(a));
                Assert.AreEqual(to, farthest, 0.01f, $"{at} struck from {from}");
                Play(0.5);
            }
        }

        [Test]
        public void ABlowReachesOnlyWhatTheWeaponReachesAndEachUseCountsOnce()
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            Goes(wick, 5);
            // It is also hit where it was a moment ago.
            Play(0.7, () => Put(a, 15, true));
            Strikes(wick, a);
            Strikes(wick, 9999);
            Assert.AreEqual(new[] { HitRefusal.TooFar, HitRefusal.NothingThere }, wick.Answers.Select(one => one.Refusal).ToArray());
            Play(1);
            Goes(wick, 9);
            Put(a, 10, true);
            Play(0.55, () => Put(a, 10, true));
            wick.Answers.Clear();
            Blow blow = Strikes(wick, a);
            wick.Guest.Hit(new WeaponHit(1, blow.Use, HitTarget.LostThing(a), now), now, wick.Body);
            Assert.AreEqual(new[] { HitRefusal.None, HitRefusal.AlreadyHit }, wick.Answers.Select(one => one.Refusal).ToArray());
        }

        [Test]
        public void ASwingThatShovesOneFirstStillGivesTheLightOfItsFirstMob([Values] bool withATwin)
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            int light = 0;
            host.LightWon += (_, won) => light += won;
            Goes(wick, 9);
            Put(a, 10, true);
            int mob = host.MobsThere.Add(new MobState(MobKind.Trundler, Plot.X + 10, Ground + 1.6f, true).With(1000));
            Step(Tick);
            var blow = new Blow(1, ++lastUse, ItemKind.StrayHand, ItemKind.StrayHand, wick.Body.X, wick.Body.Y, 1, 0, now, 1);
            wick.Guest.Use(blow, wick.Body);
            if (withATwin)
                wick.Guest.Hit(new WeaponHit(1, blow.Use, HitTarget.LostThing(a), now), now, wick.Body);
            wick.Guest.Hit(new WeaponHit(1, blow.Use, HitTarget.Mob(mob), now), now, wick.Body);
            Assert.IsTrue(wick.Answers.All(one => one.Refusal == HitRefusal.None));
            Assert.AreEqual((withATwin ? 2 : 1, 1, 1), (wick.Answers.Count, wick.Answers.Last().Light, light));
        }

        [TestCase(2.9, true)]
        [TestCase(3.1, false)]
        public void AShovedOneCountsForThreeSeconds(double after, bool scores)
        {
            Opens(LostThingKind.Boot, players: 2);
            Pc wick = pcs[0];
            Goes(wick, 9);
            Put(a, 10, true);
            Strikes(wick, a);
            Play(0.3, () => Put(b, 27, false));
            Play(after - 0.3 - Tick, Apart);
            Put(a, 10, true);
            Put(b, 10.5f, false);
            Step(Tick);
            Assert.AreEqual(scores ? 1 : 0, host.Night.PairsScored);
            Assert.AreEqual(!scores, IsThere(a));
            Assert.AreEqual(!scores, IsThere(b));
            Play(0.3);
            foreach (Pc pc in pcs)
            {
                Assert.AreEqual(scores ? 1 : 0, pc.Tickets, $"player {pc.Player}");
                Assert.AreEqual(scores ? 1 : 0, pc.Guest.Night.PairsScored, $"player {pc.Player}");
                Assert.AreEqual(scores ? new[] { 1 } : new int[0], pc.TicketsGot.ToArray(), $"player {pc.Player}");
            }
        }

        [Test]
        public void AShoveRightAcrossTheMateFindsItEvenInOneStep()
        {
            Opens(LostThingKind.Boot);
            Goes(pcs[0], 9);
            Put(a, 10, true);
            Put(b, 11.5f, false);
            Strikes(pcs[0], a);
            Step(0.2);
            Assert.AreEqual(1, host.Night.PairsScored);
        }

        // ---- The thread

        [Test]
        public void AHeldOneFollowsTheHandInsideThePlotAndEverybodySeesWhoHoldsIt()
        {
            Opens(LostThingKind.Boot, players: 2);
            Pc wick = pcs[0], reed = pcs[1];
            Goes(reed, 20);
            Goes(wick, 10);
            Put(a, 14, true);
            Play(0.1);
            Put(a, 14, true);
            Holds(wick, a);
            Assert.AreEqual(ThreadEnd.OnLostThing(a), host.ThreadOf(1));
            Step(0.2);
            Assert.AreEqual(11.6f, At(a), 0.01f, "12 Blocks a second");
            Play(0.4);
            Assert.AreEqual(10, At(a), 0.01f);
            Assert.AreEqual(1, reed.Guest.Night.Twins.Single(one => one.Id == a).HeldBy);
            Assert.AreEqual(ThreadEnd.OnLostThing(a), reed.Guest.Threads[1]);

            Pc late = Joined(3, 20);
            Assert.AreEqual(1, late.Guest.Night.Twins.Single(one => one.Id == a).HeldBy);
            Assert.AreEqual(ThreadEnd.OnLostThing(a), late.Guest.Threads[1]);

            Put(b, 27, false);
            Goes(wick, -8.9f);
            Play(1.2, () => Put(b, 27, false));
            Assert.AreEqual((1, 0.45f), (Now(a).HeldBy ?? 0, (float)Math.Round(At(a), 2)), "it stops at the edge");
            Goes(wick, -9.1f);
            Step(Tick);
            Assert.IsNull(Now(a).HeldBy);
            Assert.IsTrue(host.ThreadOf(1).IsNothing);
            Assert.AreEqual(now + 8, Now(a).WaitingUntil, 0.11);
        }

        // Where the others wander does not reach them there, so nothing else tells them.
        [Test]
        public void WhoeverIsFarAwayAlsoHearsOfAHoldAndOfABlow()
        {
            Opens(LostThingKind.Boot, players: 2);
            Pc wick = pcs[0], reed = pcs[1];
            Goes(wick, 10);
            Goes(reed, 135);
            Play(0.5);
            NightTwin Seen() => reed.Guest.Night.Twins.Single(one => one.Id == a);

            Put(a, 11, true);
            Holds(wick, a);
            Play(0.3);
            Assert.AreEqual(1, Seen().HeldBy);
            wick.Guest.LetGo(wick.Body);
            Play(0.3);
            Assert.IsNull(Seen().HeldBy);
            Assert.Greater(Seen().WaitingUntil, 0);

            Put(a, 11, true);
            Strikes(wick, a);
            Play(0.3);
            Assert.AreEqual(0, Seen().WaitingUntil, "a blow ends the wait");
        }

        [Test]
        public void OnlyOneHoldsItAndOnlyWhatIsNearAndThere()
        {
            Opens(LostThingKind.Boot, players: 2);
            Pc wick = pcs[0], reed = pcs[1];
            Goes(wick, 12);
            Goes(reed, 12);
            Put(a, 12, true);
            Holds(wick, a);
            Play(0.3);
            Holds(reed, a);
            Play(0.3);
            Assert.AreEqual(new[] { Refusal.NotYet }, reed.Refused.ToArray());
            Assert.AreEqual(1, Now(a).HeldBy);
            Taps(reed, a);
            Play(0.3);
            Assert.AreEqual(1, Now(a).HeldBy, "nor does a tap take it away");
            Assert.AreEqual(ThreadEnd.OnLostThing(a), host.ThreadOf(1));

            wick.Guest.LetGo(wick.Body);
            wick.Refused.Clear();
            Put(b, 25, true);
            Step(0);
            Holds(wick, b);
            Holds(wick, 9999);
            Assert.AreEqual(new[] { Refusal.TooFar, Refusal.NothingThere }, wick.Refused.ToArray());
            Put(b, 21.9f, true);
            Step(0);
            Holds(wick, b);
            Assert.AreEqual(1, Now(b).HeldBy);
        }

        [TestCase("lets go")]
        [TestCase("falls")]
        [TestCase("leaves")]
        public void HoweverACarryEndsItWaitsEightSecondsAndThenWalksOn(string how)
        {
            Opens(LostThingKind.Boot, players: 2);
            Pc reed = pcs[1];
            Goes(reed, 10);
            Put(a, 10, true);
            Put(b, 27, false);
            Holds(reed, a);
            Play(0.3, () => Put(b, 27, false));
            Assert.AreEqual(2, Now(a).HeldBy);
            if (how == "lets go")
                reed.Guest.LetGo(reed.Body);
            else if (how == "falls")
                host.Hurt(2, 1000, HurtFrom.Boss);
            else
            {
                host.Disconnect(2);
                pcs.Remove(reed);
            }
            while (Now(a).HeldBy != null)
                Step(Tick);
            double until = Now(a).WaitingUntil;
            Assert.AreEqual(now + 8, until, 0.11);
            Play(until - now - 0.1, () => Put(b, 27, false));
            Assert.AreEqual(10, At(a), 0.01f, "it stands still");
            Assert.AreEqual(until, pcs[0].Guest.Night.Twins.Single(one => one.Id == a).WaitingUntil);
            Play(0.6, () => Put(b, 27, false));
            Assert.AreEqual((0d, true), (Now(a).WaitingUntil, Math.Abs(At(a) - 10) > 1), "it walks on");
        }

        [Test]
        public void ATapPullsItCloseAndThenItWaits()
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            Goes(wick, 10);
            Put(a, 18, true);
            Step(0);
            Taps(wick, a);
            Assert.IsTrue(host.ThreadOf(1).IsNothing);
            Step(0.2);
            Assert.AreEqual(14.4f, At(a), 0.01f, "18 Blocks a second");
            Play(0.4);
            Assert.AreEqual(11.2f, At(a), 0.01f);
            Assert.AreEqual(now + 8, Now(a).WaitingUntil, 0.4);

            // It never comes for longer than half a second.
            Put(a, 20, false);
            Goes(wick, 12);
            Step(0);
            Taps(wick, a);
            Goes(wick, 1);
            Play(0.7);
            Assert.AreEqual(11, At(a), 0.01f);
            Assert.Greater(Now(a).WaitingUntil, now);

            // Nor off the plot.
            Goes(wick, -5);
            Put(a, 3, true);
            Step(0);
            Taps(wick, a);
            Play(0.7);
            Assert.AreEqual(0.45f, At(a), 0.01f);
        }

        [TestCase(7.0, false, true)]
        [TestCase(8.1, false, false)]
        [TestCase(9.0, false, false)]
        [TestCase(9.0, true, true)]
        public void AMateThatWandersInFindsOneThatWaits(double after, bool isCarriedIn, bool scores)
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            CarriedAndLeft(wick, a, 10);
            double left = Now(a).WaitingUntil - 8;
            Play(left + after - 0.4 - now, () => Put(b, 27, false));
            if (isCarriedIn)
            {
                Goes(wick, 20);
                Put(b, 20, false);
                Step(0);
                Holds(wick, b);
            }
            Play(0.4 - Tick, () => Put(b, 20, false));
            Put(a, 10, true);
            Put(b, 10.5f, false);
            Goes(wick, 10);
            Step(Tick);
            Assert.AreEqual(scores ? 1 : 0, host.Night.PairsScored);
            Assert.AreEqual(scores ? 1 : 0, wick.Tickets, "one player brought both");
        }

        [TestCase(false)]
        [TestCase(true)]
        public void APairThatHasBegunIsFinishedAfterTheWait(bool isBroken)
        {
            Opens(LostThingKind.Boot);
            CarriedAndLeft(pcs[0], a, 10);
            double until = Now(a).WaitingUntil;
            Play(until - 0.2 - now, () => Put(b, 27, false));
            void Close()
            {
                Put(a, 10, true);
                Put(b, 10.93f, true);
            }
            Play(0.3, Close, 0.01);
            Assert.AreEqual((0, 0d), (host.Night.PairsScored, Now(a).WaitingUntil));
            if (isBroken)
            {
                Put(b, 11.2f, true);
                Step(0.01);
            }
            Play(0.17, Close, 0.01);
            Assert.AreEqual(0, host.Night.PairsScored, "not half a second yet");
            Play(0.06, () =>
            {
                if (IsThere(a))
                    Close();
            }, 0.01);
            Assert.AreEqual(isBroken ? 0 : 1, host.Night.PairsScored);
        }

        // ---- Who gets what

        [Test]
        public void TwoWhoEachBringOneGiveTwoTicketsToEverybodyAlsoWithAFullBag()
        {
            Opens(LostThingKind.Boot, players: 3);
            Pc wick = pcs[0], reed = pcs[1], ash = pcs[2];
            while (wick.Character.Bag.Add(new Stack(ItemKind.Stone, 999)).IsNothing)
            {
            }
            host.Hurt(3, 1000, HurtFrom.Boss);
            Goes(wick, 8);
            Goes(reed, 16);
            Put(a, 8, true);
            Put(b, 16, false);
            Holds(wick, a);
            Holds(reed, b);
            Play(0.3);
            Assert.AreEqual((1, 2), (Now(a).HeldBy, Now(b).HeldBy));
            // Right across it, in one step.
            Goes(wick, 24);
            Step(0.8);
            Assert.AreEqual(1, scored.Count);
            Assert.AreEqual((1, 40), (scored[0].Pairs, scored[0].Goal));
            Assert.AreEqual(new[] { 1, 2 }, scored[0].Movers);
            Play(1);
            Assert.AreEqual(1, host.Night.PairsScored, "once");
            Assert.IsTrue(host.ThreadOf(1).IsNothing && host.ThreadOf(2).IsNothing);
            foreach (Pc pc in pcs)
            {
                Assert.AreEqual(2, pc.Tickets, $"player {pc.Player}");
                Assert.AreEqual(new[] { 2 }, pc.TicketsGot.ToArray(), $"player {pc.Player}");
                Assert.IsFalse(pc.Guest.Night.Twins.Any(one => one.Id == a || one.Id == b));
            }
            Assert.AreEqual(0, wick.Character.Bag.CountOf(ItemKind.ClaimTicket));
            Assert.AreEqual(2, wick.Character.Owed.Things.Single().Count);
            Assert.AreEqual(2, ash.Character.Bag.CountOf(ItemKind.ClaimTicket), "a Ghost too");
        }

        [Test]
        public void OneWhoBringsBothGivesOneTicketToEverybody()
        {
            Opens(LostThingKind.Boot, players: 2);
            Pc wick = pcs[0];
            CarriedAndLeft(wick, a, 10);
            Goes(wick, 14);
            Put(b, 14, false);
            Step(0);
            Holds(wick, b);
            Goes(wick, 10);
            Play(0.8);
            Assert.AreEqual((1, 1), (pcs[0].Tickets, pcs[1].Tickets));
            Assert.AreEqual(new[] { 1 }, scored.Single().Movers);
        }

        [Test]
        public void WhatSomebodyLeftBehindStillCountsAsTheirs()
        {
            Opens(LostThingKind.Boot, players: 2);
            Pc wick = pcs[0], reed = pcs[1];
            CarriedAndLeft(reed, a, 10);
            host.Disconnect(2);
            pcs.Remove(reed);
            Goes(wick, 14);
            Put(b, 14, false);
            Step(0);
            Holds(wick, b);
            Goes(wick, 10);
            Play(0.8);
            Assert.AreEqual(2, wick.Tickets);
            Assert.AreEqual(new[] { 1, 2 }, scored.Single().Movers);
        }

        // ---- Their 30 seconds, and a Glove

        [Test]
        public void TheTimeStandsStillInAHandAndInTheWaitButABlowEndsBoth()
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            void Away()
            {
                if (IsThere(b))
                    Put(b, 28, false);
            }
            Goes(wick, 10);
            Put(a, 10, true);
            Set(a, "TimerLeft", 1.0);
            Step(0);
            Holds(wick, a);
            Play(20, Away);
            Assert.AreEqual(1.0, host.Night.TimerLeftOf(a), 0.001);
            Assert.AreEqual(0, Now(a).CrossAt);
            wick.Guest.LetGo(wick.Body);
            Play(7.9, Away);
            Assert.AreEqual((1.0, 0d), (host.Night.TimerLeftOf(a), Now(a).CrossAt));
            Play(0.7, Away);
            Assert.AreEqual(0.45, host.Night.TimerLeftOf(a), 0.16);
            Assert.AreEqual(now + host.Night.TimerLeftOf(a), Now(a).CrossAt, 0.001);
            Play(0.7, Away);
            Assert.AreEqual((0d, TwinMood.Cross), (host.Night.TimerLeftOf(a), Now(a).Mood));

            Set(a, "Mood", TwinMood.Calm);
            Set(a, "TimerLeft", 1.0);
            CarriedAndLeft(wick, a, 10);
            Goes(wick, 9);
            Play(1, Away);
            Assert.AreEqual(1.0, host.Night.TimerLeftOf(a), 0.001);
            Strikes(wick, a);
            Play(0.5, Away);
            Assert.AreEqual(0, Now(a).WaitingUntil);
            Assert.AreEqual(0.5, host.Night.TimerLeftOf(a), 0.001);
        }

        [Test]
        public void AGloveDoesNotSlowWhoeverCarriesIt()
        {
            Opens(LostThingKind.Glove, players: 2);
            Pc wick = pcs[0], reed = pcs[1];
            Goes(wick, 10);
            Goes(reed, 20);
            Put(a, 12, false);
            Holds(wick, a);
            Play(2, () => Put(b, 27, false));
            Assert.IsFalse(wick.Guest.IsGloveSlowed);
            Goes(reed, 10);
            Play(0.3, () => Put(b, 27, false));
            Assert.AreEqual((false, true), (wick.Guest.IsGloveSlowed, reed.Guest.IsGloveSlowed));
        }

        // ---- The goal

        private void ScoresNow(Pc pc)
        {
            NightTwin[] pair = host.Night.Twins.Where(one => one.HeldBy == null && one.Mood == TwinMood.Calm).GroupBy(one => one.PairId)
                .Where(one => one.Count() == 2).First().ToArray();
            float at = pc.Body.X - Plot.X;
            Put(pair[0].Id, at + 1, true);
            Put(pair[1].Id, at + 2, false);
            Strikes(pc, pair[0].Id);
            Step(0.01);
        }

        [Test]
        public void AtTheGoalTheBellRingsOnceAndWhoeverIsFreeBows()
        {
            Opens(LostThingKind.Boot, players: 2);
            Pc wick = pcs[0], reed = pcs[1];
            while (host.Night.Twins.Count < 8)
                Step(Tick);
            Assert.AreEqual(30, host.Night.Goal);
            Goes(wick, 9);
            Found(28);
            ScoresNow(wick);
            Play(0.5);
            Assert.AreEqual((29, 0, 0), (host.Night.PairsScored, wick.Bells, reed.Bells));

            // Reed holds one meanwhile, and one slides.
            int[] pairs = host.Night.Twins.Select(one => one.PairId).Distinct().ToArray();
            NightTwin held = host.Night.Twins.First(one => one.PairId == pairs[1]), slides = host.Night.Twins.First(one => one.PairId == pairs[2]);
            int heldMate = host.Night.Twins.Single(one => one.PairId == held.PairId && one.Id != held.Id).Id;
            void Away() => Put(heldMate, 28, true);
            Goes(reed, 20);
            Put(held.Id, 20, true);
            Holds(reed, held.Id);
            Play(0.3, Away);
            Assert.AreEqual(2, Now(held.Id).HeldBy);
            Put(host.Night.Twins.Single(one => one.PairId == slides.PairId && one.Id != slides.Id).Id, 28, true);
            Put(slides.Id, 10, true);
            Strikes(wick, slides.Id);
            ScoresNow(wick);
            Assert.AreEqual((30, 1), (host.Night.PairsScored, wick.Bells));
            Play(0.25, Away);
            Assert.AreEqual(13, At(slides.Id), 0.05f, "first it slides to the end");
            Assert.AreEqual(1, reed.Bells);

            Dictionary<int, float> stood = host.Night.Twins.Where(one => one.PairId != held.PairId).ToDictionary(one => one.Id, one => one.X);
            Goes(reed, 17);
            Play(0.6, Away);
            foreach (NightTwin one in host.Night.Twins.Where(one => stood.ContainsKey(one.Id)))
            {
                Assert.AreEqual(stood[one.Id], one.X, $"twin {one.Id} bows");
                Assert.AreEqual(0, one.CrossAt);
            }
            Assert.AreEqual(17, At(held.Id), 0.01f, "it goes with the hand");
            Play(0.3, Away);
            Assert.AreEqual(stood[slides.Id], Now(slides.Id).X, "its whole second begins after the slide");
            Play(0.6, Away);
            Assert.IsTrue(host.Night.Twins.Where(one => stood.ContainsKey(one.Id)).All(one => one.X != stood[one.Id]), "they walk on");

            // Nothing more at the next, and nothing for whoever comes, until the raised goal is reached.
            host.ClearNightPair(held.PairId);
            while (host.Night.Twins.Count < 6)
                Step(Tick);
            ScoresNow(wick);
            float before = host.Night.Twins[0].X;
            Play(0.4);
            Assert.AreEqual((31, 1, 1), (host.Night.PairsScored, wick.Bells, reed.Bells));
            Assert.AreNotEqual(before, host.Night.Twins[0].X);
            Found(30);
            Pc late = Joined(3, 20);
            Assert.AreEqual((40, 30, 0), (late.Guest.Night.Goal, late.Guest.Night.PairsScored, late.Bells));
            Found(39);
            while (host.Night.Twins.Count < 4)
                Step(Tick);
            ScoresNow(wick);
            Play(0.3);
            Assert.AreEqual((2, 2, 1), (wick.Bells, reed.Bells, late.Bells));
        }

        [Test]
        public void WhoeverComesWhenTheGoalIsReachedHearsNoBell()
        {
            Opens(LostThingKind.Boot, players: 2);
            Found(30);
            Step(Tick);
            host.Disconnect(2);
            pcs.RemoveAt(1);
            Pc late = Joined(3);
            Assert.AreEqual((30, 30, 0), (late.Guest.Night.Goal, late.Guest.Night.PairsScored, late.Bells));
        }

        // ---- Files, and the morning

        [Test]
        public void TheCountIsSavedAndAHeldOneIsFreeInTheOpenedWorld()
        {
            Opens(LostThingKind.Boot);
            Goes(pcs[0], 9);
            ScoresNow(pcs[0]);
            while (host.Night.Twins.Count < 4)
                Step(Tick);
            Assert.AreEqual((1, true), (host.Night.PairsScored, host.Night.PairsSpawned >= 3));
            int held = host.Night.Twins[0].Id;
            Put(held, 9, true);
            Step(0);
            Holds(pcs[0], held);
            Step(Tick);
            Assert.AreEqual(1, Now(held).HeldBy);

            var disk = new PretendDisk();
            new Saves(disk).Save(saved, Evening);
            saved = new Saves(disk).OpenWorld(saved.Id).It;
            pcs.Clear();
            now = 0;
            Hosts();
            Pc wick = JoinedHere(1);
            Step(Tick);
            Assert.AreEqual((1, 1, 0), (host.Night.PairsScored, wick.Guest.Night.PairsScored, wick.Bells));
            Assert.AreEqual(((int?)null, 0d), (Now(held).HeldBy, Now(held).WaitingUntil));

            Step(2 * WorldClock.DayLasts - saved.Clock.Time);
            Assert.AreEqual((NightPhase.None, 0), (host.Night.Phase, host.Night.PairsScored));
            Assert.AreEqual(new NightNotice(NightNoticeKind.Dawn, pairsScored: 1), wick.Notices.Last());
        }

        [Test]
        public void AtDawnEveryThreadOnThemEnds()
        {
            Opens(LostThingKind.Boot);
            Goes(pcs[0], 9);
            Put(a, 9, true);
            Step(0);
            Holds(pcs[0], a);
            Step(Tick);
            Step(2 * WorldClock.DayLasts - saved.Clock.Time);
            Assert.IsEmpty(host.Night.Twins);
            Assert.IsTrue(host.ThreadOf(1).IsNothing);
        }
    }
}
