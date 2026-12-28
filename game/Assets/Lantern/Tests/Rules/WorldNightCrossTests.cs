using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Boots and umbrellas that turn cross, what they do then, and calming them
    /// (#98, slice 2R-4; docs/sandbox/ticket-night-of-lost-things.md, section 4).
    /// </summary>
    public sealed partial class WorldNightCrossTests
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
        private AttackTurns turns;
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
            // No chance comes up unless a test says so.
            host = new WorldHost(saved, stallPlot: Plot) { Rolls = Never };
            turns = new AttackTurns();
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

        private Pc Joined(int player, float at = 15, SavedCharacter character = null)
        {
            var pc = new Pc { Player = player, Body = BodyAt(at), Character = character ?? new SavedCharacter(Guid.NewGuid(), $"Player{player}", Pockets()) };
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
            host.StepCross(turns);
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

        // ---- Cross ones

        // It turns cross in the next step. Its mate stays calm, unless a test says so too.
        private int Turns(int twin)
        {
            Set(twin, "TimerLeft", 0.01);
            Step(Tick);
            Assert.AreEqual(TwinMood.Cross, Now(twin).Mood);
            return MobOf(twin);
        }

        private int MobOf(int twin) => Now(twin).MobId;

        private MobState Its(int twin) => host.MobsThere[MobOf(twin)];

        private void PutMob(int twin, float at, float over = 1.45f) =>
            host.MobsThere.Set(MobOf(twin), Its(twin).At(Plot.X + at, Ground + over, true));

        private void Until(Func<bool> isSo, string what, double most = 6)
        {
            for (double end = now + most; !isSo();)
            {
                Assert.Less(now, end, what);
                Step(Tick);
            }
        }

        // A blow on its Mob that takes the last of it.
        private Blow Beats(Pc pc, int twin)
        {
            int mob = MobOf(twin);
            Goes(pc, Its(twin).X - Plot.X - 1);
            host.MobsThere.Set(mob, Its(twin).With(1));
            Step(Tick);
            if (Its(twin).Act == MobAct.Hops)
                Goes(pc, Its(twin).X - Plot.X - 1);
            var blow = new Blow(pc.Player, ++lastUse, ItemKind.StrayHand, ItemKind.StrayHand, pc.Body.X, pc.Body.Y, 1, 0, now, 1);
            pc.Guest.Use(blow, pc.Body);
            pc.Guest.Hit(new WeaponHit(pc.Player, blow.Use, HitTarget.Mob(mob), now), now, pc.Body);
            pc.Guest.SendHits(now, pc.Body);
            if (pc.ToHost != null)
                Play(0.4);
            Assert.IsFalse(host.MobsThere.Has(mob), "beaten");
            return blow;
        }

        [Test]
        public void AGloveAHatAndAKeyNeverTurnCross([Values(LostThingKind.Glove, LostThingKind.Hat, LostThingKind.OddKey)] LostThingKind kind)
        {
            Opens(kind);
            Play(62, step: 0.1);
            Assert.AreEqual((TwinMood.Calm, TwinMood.Calm), (Now(a).Mood, Now(b).Mood));
        }

        [Test]
        public void AfterThirtySecondsItIsAMobAndWarnsNobodyForTwoMore([Values(LostThingKind.Boot, LostThingKind.Umbrella)] LostThingKind kind)
        {
            Opens(kind, players: 2);
            Pc wick = pcs[0], reed = pcs[1];
            byte stitch = Now(a).Stitch;
            Set(a, "TimerLeft", 30.0);
            Set(b, "TimerLeft", 30.0);
            double from = now;
            Play(29.9, Apart);
            Assert.AreEqual((TwinMood.Calm, false), (Now(a).Mood, host.Night.CrossSeen));
            Until(() => Now(a).Mood == TwinMood.Cross, "it turns cross");
            double turned = now;
            Assert.AreEqual(30, turned - from, 0.06);
            Assert.AreEqual(TwinMood.Cross, Now(b).Mood);
            Assert.AreEqual((stitch, 0d), (Now(a).Stitch, Now(a).CrossAt));
            Assert.AreEqual(kind == LostThingKind.Boot ? MobKind.CrossBoot : MobKind.CrossUmbrella, Its(a).Kind);

            double? warned = null;
            Play(3.5, () =>
            {
                Goes(wick, Its(a).X - Plot.X + 1.5f);
                if (warned == null && Its(a).Act == MobAct.Warns)
                    warned = Its(a).Since;
            });
            Assert.IsNotNull(warned);
            Assert.GreaterOrEqual(warned.Value, turned + 2 - 0.001);
            Assert.Less(warned.Value, turned + 3);
            foreach (Pc pc in pcs)
            {
                NightTwin seen = pc.Guest.Night.Twins.Single(one => one.Id == a);
                Assert.AreEqual((TwinMood.Cross, MobOf(a), stitch), (seen.Mood, seen.MobId, seen.Stitch), $"player {pc.Player}");
                Assert.AreEqual(Its(a).Kind, pc.Guest.Mobs[seen.MobId].Kind);
                Assert.IsTrue(pc.Guest.Night.CrossSeen);
                Assert.AreEqual(1, pc.Notices.Count(one => one.Kind == NightNoticeKind.FirstCross), "once in a Night");
            }

            Pc late = Joined(3, 20);
            Assert.AreEqual(MobOf(a), late.Guest.Night.Twins.Single(one => one.Id == a).MobId);
            Assert.IsTrue(late.Guest.Mobs.ContainsKey(MobOf(a)));
            Assert.IsEmpty(late.Notices.Where(one => one.Kind == NightNoticeKind.FirstCross));
        }

        [Test]
        public void OfFourCrossOnesThreeAttackOnePlayer()
        {
            Opens(LostThingKind.Boot);
            while (host.Night.Twins.Count < 4)
                Step(Tick);
            int[] four = host.Night.Twins.Take(4).Select(one => one.Id).ToArray();
            foreach (int twin in four)
            {
                Set(twin, "Kind", LostThingKind.Boot);
                Set(twin, "Y", Ground + 1.45f);
                Set(twin, "TimerLeft", 0.01);
            }
            Step(Tick);
            for (int i = 0; i < 4; i++)
                PutMob(four[i], new[] { 13.5f, 14.5f, 15.5f, 16.5f }[i]);
            int most = 0;
            Play(8, () => most = Math.Max(most, four.Count(twin => Its(twin).Act == MobAct.Warns || Its(twin).Act == MobAct.Strikes)));
            Assert.AreEqual(3, most);
        }

        [Test]
        public void WhenAllHaveLeftACrossOneStaysCrossAndACalmOneCalm()
        {
            Opens(LostThingKind.Boot);
            int mob = Turns(a);
            Set(b, "TimerLeft", 1.0);
            Goes(pcs[0], -60);
            Play(40, step: 0.1);
            host.MobTakenAway(mob);
            Assert.AreEqual((TwinMood.Cross, mob, TwinMood.Calm), (Now(a).Mood, MobOf(a), Now(b).Mood));
            Assert.IsTrue(host.MobsThere.Has(mob));
        }

        [Test]
        public void ACrossOneTakesNobodysPlace()
        {
            Opens(LostThingKind.Boot);
            Turns(a);
            Assert.IsEmpty(host.ForSpawn(pcs[0].Body));
            host.MobsThere.Add(new MobState(MobKind.Trundler, Plot.X + 10, Ground + 1.6f, true));
            Assert.AreEqual(1, host.ForSpawn(pcs[0].Body).Count());
        }

        // ---- The boot

        [Test]
        public void TheBootKicksTwoBlocksAheadAndPushesFour()
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            var hurts = new List<int>();
            wick.Guest.WasHurt += (_, damage) => hurts.Add(damage);
            Turns(a);
            Goes(wick, 12);
            PutMob(a, 10.5f);
            Until(() => Its(a).Act == MobAct.Warns, "it warns");
            double warned = Its(a).Since;
            Assert.IsTrue(Its(a).FacesRight);
            Assert.IsFalse(CrossBoot.Hits(Its(a), wick.Body, now), "it only warns");
            Until(() => Its(a).Act == MobAct.Strikes, "it kicks");
            MobState kicks = Its(a);
            Assert.AreEqual(0.6, kicks.Since - warned, Tick);
            Body kick = CrossBoot.Kick(kicks);
            Assert.AreEqual((2f, 1f), (kick.Width, kick.Height));
            Assert.AreEqual((10.5f, 1f), (kick.X - 1 - Plot.X, kick.Y - 0.5f - Ground));
            Assert.IsTrue(CrossBoot.Hits(kicks, wick.Body, now));
            Assert.IsFalse(CrossBoot.Hits(kicks, new Body(wick.Body.X, wick.Body.Y + 1.1f, 0.8f, 0.8f), now), "they jumped");
            Assert.IsFalse(CrossBoot.Hits(kicks, BodyAt(9), now), "behind it");
            Assert.IsFalse(CrossBoot.Hits(kicks, BodyAt(13), now), "too far");
            Assert.AreEqual(4, CrossBoot.Push(saved.World, kicks, wick.Body), 0.01);
            Assert.AreEqual(-4, CrossBoot.Push(saved.World, kicks.At(kicks.X, kicks.Y, false), wick.Body), 0.01);
            saved.World[new Spot(Plot.X + 14, Ground + 1)] = new Block(BlockKind.Stone);
            Assert.AreEqual(1.5, CrossBoot.Push(saved.World, kicks, wick.Body), 0.11, "a wall stops them");
            saved.World[new Spot(Plot.X + 14, Ground + 1)] = default;

            HurtBy by = HurtBy.Mob(MobOf(a), kicks);
            wick.Guest.BeHit(by, now, wick.Body);
            wick.Guest.BeHit(by, now, wick.Body);
            Assert.AreEqual(new[] { 34, 0 }, hurts.ToArray());

            Until(() => Its(a).Act == MobAct.Rests, "it rests");
            double rests = Its(a).Since;
            Assert.IsFalse(turns.Has(MobOf(a)));
            Until(() => Its(a).Act != MobAct.Rests, "it goes on");
            Assert.AreEqual(1.4, now - rests, Tick + 0.001);
        }

        [Test]
        public void ItHopsToThePlayerInThePlotAndToNobodyElse()
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            Goes(wick, 2);
            Turns(a);
            PutMob(a, 15.5f);
            Play(1);
            Assert.AreEqual(15.5f, Its(a).X - Plot.X, 0.01f, "13 Blocks off");
            Goes(wick, 4);
            var hops = new List<double>();
            Play(1.9, () =>
            {
                if (Its(a).Act == MobAct.Hops && !hops.Contains(Its(a).Since))
                    hops.Add(Its(a).Since);
            });
            Assert.AreEqual(7.5f, Its(a).X - Plot.X, 2.1f);
            Assert.AreEqual(0.4, hops[2] - hops[1], Tick + 0.001, "5 Blocks a second");
            Goes(wick, -1);
            Play(1);
            float stands = Its(a).X;
            Play(1);
            Assert.AreEqual(stands, Its(a).X);
            Assert.AreEqual(MobAct.Goes, Its(a).Act);
        }

        [Test]
        public void ItsLaceCaughtInTheWarningTripsIt()
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            int mob = Turns(a);
            Goes(wick, 12);
            PutMob(a, 10.5f);
            Until(() => Its(a).Act == MobAct.Warns, "it warns");
            Play(0.3);
            Assert.AreEqual(Refusal.None, wick.Guest.Hold(ThreadEnd.OnMob(mob), wick.Body));
            Assert.AreEqual(MobAct.Warns, Its(a).Act, "a tap does it");
            Assert.AreEqual(Refusal.None, wick.Guest.Pull(ThreadEnd.OnMob(mob), wick.Body));
            Assert.AreEqual((MobAct.Rests, now, false), (Its(a).Act, Its(a).Since, turns.Has(mob)));
            Play(1.3, () => Assert.AreEqual(MobAct.Rests, Its(a).Act));
            Play(0.15);
            Assert.AreNotEqual(MobAct.Rests, Its(a).Act);
        }

        [Test]
        public void NothingCarriesItOffThePlot()
        {
            Opens(LostThingKind.Boot);
            int mob = Turns(a);
            Goes(pcs[0], 4);
            PutMob(a, 2.5f);
            Step(Tick);
            var by = new Taker(TakerKind.Bone, 1, 1);
            Assert.IsTrue(host.TakeAlong(mob, by, now + 1));
            Assert.IsTrue(host.CarriesTo(mob, by, Plot.X - 3, Ground + 4));
            Step(Tick);
            Assert.AreEqual((MobAct.Along, Plot.X - 3f), (Its(a).Act, Its(a).X));
            host.LetGoOfTaken(mob);
            Step(Tick);
            Assert.AreEqual(0.45f, Its(a).X - Plot.X, 0.01f);
            Play(0.5);
            Assert.AreEqual(Ground + 1.45f, Its(a).Y, 0.01f, "it falls");
        }

        // ---- The umbrella

        [Test]
        public void TheUmbrellaDivesStraightAtWhereTheyWereAtTheEndOfItsWarning()
        {
            Opens(LostThingKind.Umbrella);
            Pc wick = pcs[0];
            int mob = Turns(a);
            Goes(wick, 9);
            PutMob(a, 5, WorldNight.UmbrellaYOffset);
            Until(() => Its(a).Act == MobAct.Warns, "it warns");
            double warned = Its(a).Since;
            Assert.AreEqual(5, Its(a).X - Plot.X, 0.01f, "9 Blocks are near enough");
            Goes(wick, 7);
            Until(() => Its(a).Act == MobAct.Strikes, "it dives");
            MobState dive = Its(a);
            Assert.AreEqual(0.7, dive.Since - warned, Tick);
            double far = Math.Sqrt(Math.Pow(dive.AimX - dive.FromX, 2) + Math.Pow(dive.AimY - dive.FromY, 2));
            Assert.AreEqual(far / 12, CrossUmbrella.Lasts(dive), 0.001);
            Assert.AreEqual(Ground + 1.45f, dive.AimY, 0.01f, "down to the floor");
            Assert.IsTrue(CrossUmbrella.Hits(dive, wick.Body, dive.Since, dive.Since + 1));
            Assert.IsFalse(CrossUmbrella.Hits(dive, BodyAt(9), dive.Since, dive.Since + 1), "they stepped aside");
            Assert.IsFalse(CrossUmbrella.Hits(dive, wick.Body, dive.Since, dive.Since + 0.01), "not there yet");
            Until(() => Its(a).Act == MobAct.Rests, "it sticks");
            Assert.AreEqual((dive.AimX, dive.AimY, false), (Its(a).X, Its(a).Y, turns.Has(mob)));
            double rests = Its(a).Since;
            Until(() => Its(a).Act != MobAct.Rests, "it comes out");
            Assert.AreEqual(1.2, now - rests, Tick + 0.001);
            Goes(wick, -5);
            Play(0.5);
            Assert.AreEqual(Ground + 2.5f, Its(a).Y, 0.01f, "it floats again");
        }

        [Test]
        public void ItsDiveEndsAfterNineBlocksAndAtTheEdges()
        {
            Body from = new Body(110, Ground + 10, 0.9f, 0.9f);
            (float X, float Y) End(float x, float y) => CrossUmbrellaEnd(from, new Body(x, y, 0.8f, 0.8f));
            Assert.AreEqual((119f, Ground + 10f), End(112, Ground + 10));
            Assert.AreEqual((110f, Ground + 1.45f), (End(110, Ground + 3).X, (float)Math.Round(End(110, Ground + 3).Y, 2)));
            from = new Body(105, Ground + 10, 0.9f, 0.9f);
            Assert.AreEqual(100.45f, End(102, Ground + 10).X, 0.01f);
            Assert.AreEqual(Ground + 14.55f, End(105, Ground + 12).Y, 0.01f);
        }

        private static (float X, float Y) CrossUmbrellaEnd(Body from, Body player) => ((float, float))typeof(CrossUmbrella)
            .GetMethod("End", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { from, player, 9f, Plot });

        // ---- Calming

        [Test]
        public void BeatenItLiesStillAndIsTheSameLostThingAgain([Values(LostThingKind.Boot, LostThingKind.Umbrella)] LostThingKind kind)
        {
            Opens(kind, players: 2);
            Pc wick = pcs[0], reed = pcs[1];
            byte stitch = Now(a).Stitch;
            Goes(reed, 28);
            Turns(a);
            PutMob(a, 10.5f);
            Set(b, "X", Plot.X + 25f);
            int coins = wick.Character.Coins;
            var got = new List<int>();
            wick.Guest.Got += (mob, _, _) => got.Add(mob);
            Blow blow = Beats(wick, a);
            float lies = At(a);
            Assert.AreEqual((TwinMood.Calmed, 0, stitch), (Now(a).Mood, Now(a).MobId, Now(a).Stitch));
            Assert.AreEqual(Ground + 1.45f, Now(a).Y, 0.01f);
            Assert.AreEqual(now + 2, Now(a).CalmedUntil, 0.001);

            // The same blow meets it as a lost thing too.
            wick.Answers.Clear();
            wick.Guest.Hit(new WeaponHit(1, blow.Use, HitTarget.LostThing(a), now), now, wick.Body);
            wick.Guest.SendHits(now, wick.Body);
            Assert.AreEqual(HitRefusal.NothingThere, wick.Answers.Single().Refusal);
            Assert.AreEqual(Refusal.NothingThere, wick.Guest.Hold(ThreadEnd.OnLostThing(a), wick.Body) is Refusal said && said != Refusal.None
                ? said : wick.Refused.Last());
            double until = Now(a).CalmedUntil;
            Play(1.9);
            Assert.AreEqual((lies, TwinMood.Calmed), (At(a), Now(a).Mood));
            NightTwin seen = reed.Guest.Night.Twins.Single(one => one.Id == a);
            Assert.AreEqual((TwinMood.Calmed, until), (seen.Mood, seen.CalmedUntil));
            Until(() => Now(a).Mood == TwinMood.Calm, "it gets up");
            Assert.AreEqual(until, now, Tick);
            Assert.AreEqual(kind == LostThingKind.Boot ? Ground + 1.45f : Ground + 2.5f, Now(a).Y, 0.01f);
            Play(1);
            Assert.AreEqual(29, host.Night.TimerLeftOf(a), 0.11);
            Assert.AreNotEqual(lies, At(a));
            Assert.AreEqual(coins, wick.Character.Coins);
            Assert.IsEmpty(got);
            Assert.IsEmpty(scored);
        }

        [Test]
        public void OnlyTheFirstTimeHasAChanceAndEachOfThePairHasItsOwn()
        {
            Opens(LostThingKind.Boot, players: 3);
            Pc wick = pcs[0], reed = pcs[1];
            Goes(reed, 20);
            Goes(pcs[2], 28);
            var calmed = new List<int[]>();
            host.CrossBootCalmed += players => calmed.Add(players.ToArray());
            Turns(a);
            PutMob(a, 10.5f);
            Goes(reed, 9.5f);
            Step(Tick);
            // Reed struck it too, and is a Ghost by now.
            host.TakingPart.Hit(MobOf(a), 2);
            Assert.IsTrue(host.Hurt(2, 9999, HurtFrom.NoArmourHelps));
            Beats(wick, a);
            Assert.AreEqual(1, calmed.Count);
            Assert.AreEqual(new[] { 1, 2 }, calmed[0]);

            Play(2.2, () => Put(b, 27, false));
            Turns(a);
            Beats(wick, a);
            Assert.AreEqual(1, calmed.Count, "the same one again");
            Turns(b);
            Beats(wick, b);
            Assert.AreEqual(2, calmed.Count);
            Assert.AreEqual(new[] { 1 }, calmed[1]);
        }

        [Test]
        public void BeatenByAHelperWhileAllStandStillItGivesNoChanceAndHasNoneLeft()
        {
            Opens(LostThingKind.Boot);
            int calmed = 0;
            host.CrossBootCalmed += _ => calmed++;
            Play(StillWatch.StillAfter + 1, Apart, 0.1);
            if (Now(a).Mood != TwinMood.Cross)
                Turns(a);
            host.MobBeaten(MobOf(a), new[] { 1 }, new Rolls(new Random(1).Next), _ => 0, byHelper: true);
            Assert.AreEqual((TwinMood.Calmed, 0), (Now(a).Mood, calmed));
            Play(2.2, () => Put(b, 27, false));
            Turns(a);
            Beats(pcs[0], a);
            Assert.AreEqual(0, calmed);
        }

        [Test]
        public void WithAThreadOnItItHopsHalfAsFast()
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            Goes(wick, 4);
            int mob = Turns(a);
            PutMob(a, 12.5f);
            Assert.AreEqual(Refusal.None, wick.Guest.Hold(ThreadEnd.OnMob(mob), wick.Body));
            Play(1.6);
            Assert.AreEqual(ThreadEnd.OnMob(mob), host.ThreadOf(1));
            Assert.AreEqual(8.5f, Its(a).X - Plot.X, 0.6f, "two hops, and not four");
        }

        [Test]
        public void AnUmbrellaHasNoSuchChance()
        {
            Opens(LostThingKind.Umbrella);
            int calmed = 0;
            host.CrossBootCalmed += _ => calmed++;
            Turns(a);
            Beats(pcs[0], a);
            Assert.AreEqual(0, calmed);
        }

        [Test]
        public void ACrossOneFindsNobodyAndABeatenOneDoes()
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            Turns(a);
            PutMob(a, 10.5f);
            Step(0);
            Goes(wick, 9);
            Put(b, 10, false);
            Strikes(wick, b);
            Play(0.6);
            Assert.AreEqual(0, host.Night.PairsScored);
            Put(b, 27, false);
            Beats(wick, a);
            Put(b, At(a) + 0.5f, false);
            Strikes(wick, b);
            Step(Tick);
            Assert.AreEqual(1, host.Night.PairsScored);
        }

        // ---- The morning, and files

        [Test]
        public void TheMorningTakesThemAwayAndGivesNothing()
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            int mob = Turns(a), calmed = 0, coins = wick.Character.Coins;
            var got = new List<int>();
            wick.Guest.Got += (one, _, _) => got.Add(one);
            host.CrossBootCalmed += _ => calmed++;
            host.TakingPart.Hit(mob, 1);
            Step(2 * WorldClock.DayLasts - saved.Clock.Time);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.IsFalse(host.MobsThere.Has(mob));
            Assert.IsFalse(wick.Guest.Mobs.ContainsKey(mob));
            Assert.AreEqual((0, coins, false), (calmed, wick.Character.Coins, host.Night.CrossSeen));
            Assert.IsEmpty(got);
        }

        private void Reopens()
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(saved, Evening);
            saved = new Saves(disk).OpenWorld(saved.Id).It;
            pcs.Clear();
            now = 0;
            Hosts();
        }

        [Test]
        public void AnOpenedWorldHasThemCrossAndIdleAndRemembersWhoWasBeaten()
        {
            Opens(LostThingKind.Boot);
            Pc wick = pcs[0];
            Turns(a);
            PutMob(a, 10.5f);
            Beats(wick, a);
            Play(2.2, () => Put(b, 27, false));
            Turns(a);
            Turns(b);
            Beats(wick, b);
            Play(0.8);
            Goes(wick, 12);
            PutMob(a, 10.5f);
            Until(() => Its(a).Act == MobAct.Warns, "it warns", most: 1.2);
            Set(b, "CalmedUntil", now + 1.5);
            Step(0);
            byte stitch = Now(a).Stitch;

            Reopens();
            int calmed = 0;
            host.CrossBootCalmed += _ => calmed++;
            wick = JoinedHere(1, 12);
            NightTwin seen = wick.Guest.Night.Twins.Single(one => one.Id == a);
            Assert.AreEqual((TwinMood.Cross, MobOf(a), stitch), (seen.Mood, seen.MobId, seen.Stitch));
            Step(Tick);
            Assert.AreEqual((MobKind.CrossBoot, 35), (Its(a).Kind, Its(a).Health));
            Assert.AreEqual(10.5f, Its(a).X - Plot.X, 0.01f);
            Assert.AreNotEqual(MobAct.Warns, Its(a).Act);
            Assert.AreEqual(now + 1.5, Now(b).CalmedUntil, 0.06);
            Play(1.4, () => Assert.AreNotEqual(MobAct.Warns, Its(a).Act));
            Assert.AreEqual(TwinMood.Calmed, Now(b).Mood);
            Play(0.3);
            Assert.AreEqual(TwinMood.Calm, Now(b).Mood);
            Assert.IsEmpty(wick.Notices);
            Put(b, 27, false);
            Beats(wick, a);
            Play(0.1);
            Turns(b);
            Beats(wick, b);
            Assert.AreEqual(0, calmed, "both were beaten before");
        }

        [Test]
        public void ItsNumbersAreInTheSheetOfTheNight()
        {
            Mob boot = Mob.Of(MobKind.CrossBoot), umbrella = Mob.Of(MobKind.CrossUmbrella);
            foreach (Mob mob in new[] { boot, umbrella })
            {
                Assert.AreEqual((3, 35, 34, 0.9f, 0.9f, true, 0), (mob.Stage, mob.Health, mob.Hit, mob.Width, mob.Height, mob.IsSmall, mob.Coins));
                Assert.IsEmpty(MobDrops.LinesOf(mob.Kind));
            }
            Assert.AreEqual((5f, 0.6f, 1.4f, 12f), (boot.Speed, boot.Warning, boot.Rest, boot.Sight));
            Assert.AreEqual((4f, 0.7f, 1.2f, 9f, 12f), (umbrella.Speed, umbrella.Warning, umbrella.Rest, umbrella.AttackFar, umbrella.AttackSpeed));
            Assert.AreEqual(new Odds(2, 25, 25), Odds.OfSpecial(Rarity.Chiming, rareNight: true));
        }

        // Springy on the Pond on a Stick (#74): who may be thrown up is tested there.
        [Test]
        public void ASpringThrowsACrossOneUpAndItGoesOnFromThere([Values(LostThingKind.Boot, LostThingKind.Umbrella)] LostThingKind kind)
        {
            Opens(kind);
            Goes(pcs[0], -20);
            int mob = Turns(a);
            Play(1);
            float from = Its(a).Y;
            typeof(WorldHost).GetMethod("Spring", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(host, new object[] { mob });
            Assert.IsTrue(host.IsSprung(mob));
            float most = from;
            Until(() =>
            {
                most = Math.Max(most, Its(a).Y);
                return !host.IsSprung(mob);
            }, "it comes down", most: 1);
            Assert.AreEqual(from + 5, most, 0.05f);
            Until(() => Its(a).Act == MobAct.Goes && Math.Abs(Its(a).Y - from) < 0.01f, "it is as before");
        }
    }
}
