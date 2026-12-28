using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// A whole Night of Lost Things, played by one to four over a bad connection, and what later tickets ask of it
    /// (#98, slice 2R-6; docs/sandbox/ticket-night-of-lost-things.md, sections 6 and 7). Nobody touches the Night's own
    /// numbers here: players beat and carry, and all that is checked comes of that.
    /// </summary>
    public sealed class WorldNightWholeTests
    {
        // Working is for carrying and beating, Resting for when all only wait.
        private const double Working = 0.1, Resting = 0.5;
        private const int Ground = 190;
        private static readonly DateTime Evening = new DateTime(2026, 12, 28, 21, 0, 0, DateTimeKind.Utc);
        private static readonly Area Plot = new Area(100, Ground, WorldNight.PlotWidth, WorldNight.PlotHeight);

        private sealed class Pc
        {
            public int Player, Bells, Pair;
            public double ActsAt;
            public SavedCharacter Character;
            public WorldGuest Guest;
            public PretendLine ToHost, ToGuest;
            public Body Body;
            public readonly List<NightNotice> Notices = new List<NightNotice>();

            public int Heard(NightNoticeKind kind) => Notices.Count(one => one.Kind == kind);
        }

        private SavedWorld saved;
        private WorldHost host;
        private AttackTurns turns;
        private double now;
        private int lastUse;
        private readonly List<Pc> pcs = new List<Pc>();
        // What the Host's game heard, over the whole Night.
        private int pairs, tickets, boots;

        // ---- The World

        // The first pair of its Night is one of boots.
        private void Begins(int players)
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                MakesWorld(seed);
                JoinedHere();
                Until(NightPhase.Open);
                if (host.Night.Twins[0].Kind != LostThingKind.Boot)
                    continue;
                MakesWorld(seed);
                JoinedHere();
                for (int player = 2; player <= players; player++)
                    Joined(player);
                return;
            }
            Assert.Fail("No Night begins with boots.");
        }

        private void MakesWorld(int seed)
        {
            pcs.Clear();
            now = lastUse = pairs = tickets = boots = 0;
            var world = new World(240, 240) { SkyFrom = 210 };
            for (int y = Ground - 3; y <= Ground; y++)
                for (int x = 0; x < world.Width; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            saved = new SavedWorld(new Guid(seed, 0, 0, new byte[8]), "Old Harbour", world);
            Hosts();
            saved.Bosses.IsBeaten(Hush.Number);
        }

        private void Hosts()
        {
            host = new WorldHost(saved, stallPlot: Plot);
            turns = new AttackTurns();
            host.PairScored += (count, goal, movers) =>
            {
                Assert.AreEqual((++pairs, (int)host.Night.Goal), (count, goal));
                tickets += movers.Count > 1 ? 2 : 1;
            };
            host.CrossBootCalmed += _ => boots++;
        }

        // The bytes on the disk are given as they are, or as an older game wrote them.
        private void Reopens(Func<byte[], byte[]> file = null)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(saved, Evening);
            string name = saved.Id.ToString("N") + ".world";
            if (file != null)
                disk = new PretendDisk(new Dictionary<string, byte[]> { [name] = file(disk.Files[name]) });
            saved = new Saves(disk).OpenWorld(saved.Id).It;
            pcs.Clear();
            now = 0;
            Hosts();
        }

        // A file from before the Night (#98): without its part and the beds after it, closed as every file is.
        private byte[] FromBeforeTheNight(byte[] file)
        {
            byte[] old = file.SkipLast(4 + 4 + saved.Beds.Pack().Length + 4 + saved.Named.Pack().Length + 4 + saved.Night.Pack().Length).ToArray();
            old[5] = 18;
            uint number = 2166136261;
            foreach (byte one in old)
                number = unchecked((number ^ one) * 16777619);
            return old.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        // Whoever comes again brings an empty bag. What they have is what the World kept.
        private Pc JoinedHere(SavedCharacter again = null)
        {
            var pc = new Pc { Player = 1, Body = BodyAt(-6), Character = Again(again, "Wick") };
            pc.Guest = host.JoinHere(1, pc.Character, pc.Body);
            Listens(pc);
            return pc;
        }

        private Pc Joined(int player, SavedCharacter again = null)
        {
            var pc = new Pc { Player = player, Body = BodyAt(-6), Character = Again(again, $"Player{player}") };
            pc.ToHost = new PretendLine(100 + player, bytes => host.Hear(player, bytes));
            pc.ToGuest = new PretendLine(150 + player, bytes => pc.Guest.Hear(bytes));
            pc.Guest = new WorldGuest(pc.Character, bytes => pc.ToHost.Send(now, bytes));
            Listens(pc);
            host.Connect(player, bytes => pc.ToGuest.Send(now, bytes));
            host.See(player, pc.Body);
            pc.Guest.Join();
            Play(3, Working);
            Assert.IsTrue(pc.Guest.IsIn);
            return pc;
        }

        private static SavedCharacter Again(SavedCharacter who, string name) =>
            new SavedCharacter(who?.Id ?? Guid.NewGuid(), name, Bag.ToStartWith());

        private void Listens(Pc pc)
        {
            pc.Guest.NightNoticed += pc.Notices.Add;
            pc.Guest.NightGoalReached += () => pc.Bells++;
            pcs.Add(pc);
        }

        private void Leaves(Pc pc)
        {
            pcs.Remove(pc);
            host.Disconnect(pc.Player);
        }

        private static Body BodyAt(float at) => new Body(Plot.X + at, Ground + 1.4f, 0.8f, 0.8f);

        private void Goes(Pc pc, float x)
        {
            pc.Body = BodyAt(x - Plot.X);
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

        private void Play(double seconds, double step)
        {
            for (double end = now + seconds; now + 1e-9 < end;)
                Step(Math.Min(step, end - now));
        }

        // The next moment at which this begins. In two large steps, for nothing happens before.
        private void Until(NightPhase phase)
        {
            double at = phase == NightPhase.Warning ? WorldClock.BrightLasts - WorldNight.WarningSeconds
                : phase == NightPhase.Open ? WorldClock.BrightLasts : 0;
            double day = saved.Clock.Day + (saved.Clock.Day == 0 || phase == NightPhase.None ? 1 : 0);
            Step(day * WorldClock.DayLasts + at - saved.Clock.Time);
            Assert.AreEqual(phase, host.Night.Phase);
        }

        // ---- What players do. Two and two bring a pair together, and whoever is left over brings both.

        private void PlayTogether(double seconds, Func<bool> until = null)
        {
            for (double end = now + seconds; now + 1e-9 < end && until?.Invoke() != true;)
            {
                for (int i = 0; i < pcs.Count; i++)
                    Acts(pcs[i], i / 2, i % 2 == 0, pcs.Count > (i ^ 1));
                Step(Working);
            }
        }

        private void Acts(Pc pc, int team, bool isFirst, bool hasPartner)
        {
            List<IGrouping<int, NightTwin>> live = host.Night.Twins.GroupBy(one => one.PairId).OrderBy(pair => pair.Key).ToList();
            IGrouping<int, NightTwin> pair = live.FirstOrDefault(one => one.Key == pc.Pair) ?? live.ElementAtOrDefault(team);
            if (pair == null)
                return;
            pc.Pair = pair.Key;
            NightTwin mine = isFirst ? pair.First() : pair.Last(), other = isFirst ? pair.Last() : pair.First();
            NightTwin? cross = mine.Mood == TwinMood.Cross ? mine : other.Mood == TwinMood.Cross ? other : (NightTwin?)null;
            if (cross is NightTwin it)
            {
                Beats(pc, it.MobId);
                return;
            }
            if (mine.HeldBy == pc.Player)
            {
                Goes(pc, other.X);
                return;
            }
            // Its hand comes a moment after the request, and one that lies there beaten takes nobody's.
            if (now < pc.ActsAt || mine.Mood != TwinMood.Calm || mine.HeldBy.HasValue || !hasPartner && other.HeldBy.HasValue)
                return;
            pc.ActsAt = now + 0.4;
            Goes(pc, mine.X);
            pc.Guest.Hold(ThreadEnd.OnLostThing(mine.Id), pc.Body);
        }

        private void Beats(Pc pc, int mob)
        {
            if (now < pc.ActsAt || !host.MobsThere.Has(mob))
                return;
            pc.ActsAt = now + 0.6;
            Goes(pc, host.MobsThere[mob].X - 1);
            var blow = new Blow(pc.Player, ++lastUse, ItemKind.StrayHand, ItemKind.StrayHand, pc.Body.X, pc.Body.Y, 1, 0, now, 1);
            pc.Guest.Use(blow, pc.Body);
            pc.Guest.Hit(new WeaponHit(pc.Player, blow.Use, HitTarget.Mob(mob), now), now, pc.Body);
        }

        // They stand far from the plot, so that nothing there turns cross or runs from them.
        private void AllRest()
        {
            foreach (Pc pc in pcs)
                Goes(pc, Plot.X - 30);
        }

        // ---- What everybody sees

        // All that is on its way arrives. Nothing else happens meanwhile.
        private void AllArrives()
        {
            foreach (Pc pc in pcs)
                pc.ToGuest?.Deliver(now + 1);
        }

        private void AllSeeTheSame()
        {
            AllArrives();
            NightState its = pcs[0].Guest.Night;
            Assert.AreEqual((host.Night.Phase, (int)host.Night.Goal, (int)host.Night.PairsScored, host.Night.CrossSeen, host.Night.OpenedAt),
                (its.Phase, (int)its.Goal, (int)its.PairsScored, its.CrossSeen, its.OpenedAt));
            foreach (Pc pc in pcs)
            {
                NightState sees = pc.Guest.Night;
                string who = $"player {pc.Player}";
                Assert.AreEqual((its.Phase, its.Goal, its.PairsScored, its.CrossSeen, its.OpenedAt),
                    (sees.Phase, sees.Goal, sees.PairsScored, sees.CrossSeen, sees.OpenedAt), who);
                Assert.AreEqual((Plot.X, Plot.Y, Plot.Width, Plot.Height), (sees.Plot.X, sees.Plot.Y, sees.Plot.Width, sees.Plot.Height), who);
                CollectionAssert.AreEqual(host.Night.Twins.Select(What).ToList(), sees.Twins.Select(What).ToList(), who);
                foreach (NightTwin cross in sees.Twins.Where(one => one.Mood == TwinMood.Cross))
                    Assert.AreEqual(cross.Kind == LostThingKind.Boot ? MobKind.CrossBoot : MobKind.CrossUmbrella, pc.Guest.Mobs[cross.MobId].Kind, who);
                Assert.AreEqual(tickets, pc.Character.Bag.CountOf(ItemKind.ClaimTicket), who);
                Assert.AreEqual(tickets, host.WhoIs(pc.Player).Bag.CountOf(ItemKind.ClaimTicket), who);
            }
        }

        private static (int, int, LostThingKind, byte, TwinMood, int, int?) What(NightTwin one) =>
            (one.Id, one.PairId, one.Kind, one.Stitch, one.Mood, one.MobId, one.HeldBy);

        // ---- The whole Night

        [Test]
        public void FromTheWarningToTheMorning([Values(1, 2, 3, 4)] int players)
        {
            Begins(players);
            Until(NightPhase.Warning);
            Play(1, Working);
            AllSeeTheSame();
            Until(NightPhase.Open);
            double opened = now;
            Assert.AreEqual(10 + 10 * players, host.Night.Goal);

            // They wait at the counter until the boots are cross, and then play until the goal.
            foreach (Pc pc in pcs)
                Goes(pc, Plot.X + 15);
            Play(35, Working);
            Assert.IsTrue(host.Night.CrossSeen);
            Assert.AreEqual(0, pairs);
            AllSeeTheSame();
            PlayTogether(400, () => pairs >= host.Night.Goal);
            Assert.GreaterOrEqual(pairs, host.Night.Goal, "the goal can be reached");
            Assert.GreaterOrEqual(boots, 1);
            // Alone everybody brings both, and two who each bring one get two.
            if (players == 1)
                Assert.AreEqual(pairs, tickets);
            else
                Assert.Greater(tickets, pairs);
            AllSeeTheSame();
            Assert.AreEqual(opened, host.Night.OpenedAt);

            // It goes on after the goal, and the stall is open to the last.
            AllRest();
            Play(5, Resting);
            Step(2 * WorldClock.DayLasts - 5 - saved.Clock.Time);
            Play(4, Resting);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
            Assert.IsNotEmpty(host.Night.Twins);
            AllSeeTheSame();
            Until(NightPhase.None);
            AllSeeTheSame();
            Assert.IsTrue(pcs.All(pc => pc.Guest.Mobs.Count == 0));
            Assert.IsTrue(host.Night.FirstNightDone);
            foreach (Pc pc in pcs)
            {
                CollectionAssert.AreEqual(new[] { NightNoticeKind.Warning, NightNoticeKind.Opened, NightNoticeKind.FirstCross, NightNoticeKind.Dawn },
                    pc.Notices.Select(one => one.Kind).ToArray(), $"player {pc.Player}");
                Assert.AreEqual(pairs, pc.Notices.Last().PairsScored);
                Assert.AreEqual(1, pc.Bells, $"player {pc.Player}");
            }
        }

        [Test]
        public void SomebodyComesOneIsLostAndTheWorldIsClosedInTheMiddle()
        {
            Begins(players: 2);
            Until(NightPhase.Open);
            foreach (Pc pc in pcs)
                Goes(pc, Plot.X + 15);
            Play(32, Working);
            PlayTogether(120, () => pairs >= 7 && boots >= 1);
            Assert.GreaterOrEqual(pairs, 7);

            // Somebody comes: all of it is there, and no line of what was before.
            Pc late = Joined(3);
            Assert.IsEmpty(late.Notices);
            Assert.AreEqual((40, 0), ((int)host.Night.Goal, late.Character.Bag.CountOf(ItemKind.ClaimTicket)));
            // The Host puts the others' tickets into this bag too, so that from here on all have the same.
            host.WhoIs(3).Bag.Add(new Stack(ItemKind.ClaimTicket, tickets));
            int pairsThen = pairs;
            PlayTogether(60, () => pairs > pairsThen);
            Assert.Greater(pairs, pairsThen);
            AllSeeTheSame();

            // One is lost with a lost thing in the hand, and is back at once. It waits there for eight seconds.
            Pc reed = pcs[1];
            PlayTogether(60, () => host.Night.Twins.Any(one => one.HeldBy == reed.Player));
            int inHand = host.Night.Twins.First(one => one.HeldBy == reed.Player).Id;
            AllRest();
            Leaves(reed);
            Step(Working);
            NightTwin waits = host.Night.Twins.Single(one => one.Id == inHand);
            Assert.AreEqual(((int?)null, true), (waits.HeldBy, waits.WaitingUntil > now + 7));
            reed = Joined(2, reed.Character);
            Assert.IsEmpty(reed.Notices);
            Assert.AreEqual(40, host.Night.Goal);
            AllSeeTheSame();

            // The World is closed, with one there that was beaten before.
            foreach (Pc pc in pcs)
                Goes(pc, Plot.X + 15);
            for (double end = now + 120; now < end && Spent().Count == 0; Step(Working))
                if (host.Night.Twins.FirstOrDefault(one => one.Mood == TwinMood.Cross) is { MobId: > 0 } cross)
                    foreach (Pc pc in pcs)
                        Beats(pc, cross.MobId);
            HashSet<int> spent = Spent();
            Assert.IsNotEmpty(spent);
            var were = (pairs, tickets, host.Night.Twins.Select(What).Select(one => (one.Item1, one.Item2, one.Item3, one.Item4)).ToList());
            SavedCharacter[] who = pcs.OrderBy(pc => pc.Player).Select(pc => pc.Character).ToArray();
            Reopens();
            JoinedHere(who[0]);
            Assert.AreEqual((were.pairs, 40), ((int)host.Night.PairsScored, (int)host.Night.Goal));
            CollectionAssert.AreEqual(were.Item3, host.Night.Twins.Select(What).Select(one => (one.Item1, one.Item2, one.Item3, one.Item4)).ToList());
            CollectionAssert.AreEquivalent(spent, Spent());
            Joined(2, who[1]);
            Joined(3, who[2]);
            Assert.AreEqual(were.tickets, tickets);
            AllSeeTheSame();
            Assert.IsNull(host.Night.OpenedAt);
            Assert.IsTrue(pcs.All(pc => pc.Notices.Count == 0));

            // And it goes on to the morning.
            pairsThen = pairs;
            PlayTogether(60, () => pairs >= pairsThen + 3);
            Assert.GreaterOrEqual(pairs, pairsThen + 3);
            AllSeeTheSame();
            AllRest();
            Until(NightPhase.None);
            AllSeeTheSame();
            foreach (Pc pc in pcs)
                Assert.AreEqual(new NightNotice(NightNoticeKind.Dawn, pairsScored: (ushort)pairs), pc.Notices.Single(), $"player {pc.Player}");
        }

        // Which of those that are there were beaten once.
        private HashSet<int> Spent()
        {
            var all = (System.Collections.IEnumerable)typeof(WorldNight).GetField("twins", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(host.Night);
            return all.Cast<object>().Where(one => (bool)one.GetType().GetField("ChanceSpent").GetValue(one))
                .Select(one => (int)one.GetType().GetField("Id").GetValue(one)).ToHashSet();
        }

        // ---- What the others ask

        [Test]
        public void WhetherItComesRunsAndWasThere()
        {
            Begins(players: 1);
            Assert.AreEqual((Plot.X, Plot.Y), (host.StallPlot.Value.X, host.StallPlot.Value.Y));
            Step(1);
            Says(runs: false, comes: false, was: false, opened: null);
            // At the first moment of the Bright before it, for the boards.
            Step(WorldClock.DayLasts - saved.Clock.Time);
            Says(runs: false, comes: true, was: false, opened: null);
            Until(NightPhase.Warning);
            Says(runs: false, comes: true, was: false, opened: null);
            Until(NightPhase.Open);
            Says(runs: true, comes: false, was: false, opened: now);
            Until(NightPhase.None);
            Says(runs: false, comes: false, was: true, opened: null);
            Reopens();
            Says(runs: false, comes: false, was: true, opened: null);
        }

        private void Says(bool runs, bool comes, bool was, double? opened) =>
            Assert.AreEqual((runs, comes, was, opened),
                (host.IsNightRunning, host.Night.WillRunTonight(saved.Clock), host.Night.FirstNightDone, host.Night.OpenedAt));

        [Test]
        public void AWorldFromBeforeTheNightHasAWholeOne()
        {
            Begins(players: 1);
            Step(100);
            Reopens(FromBeforeTheNight);
            Assert.AreEqual((NightPhase.None, false), (host.Night.Phase, host.Night.FirstNightDone));
            JoinedHere();
            Joined(2);
            Until(NightPhase.Warning);
            Until(NightPhase.Open);
            AllSeeTheSame();
            PlayTogether(30, () => pairs >= 1);
            Assert.AreEqual(1, pairs);
            Until(NightPhase.None);
            AllSeeTheSame();
            Assert.IsTrue(host.Night.FirstNightDone);
        }

        // Its place was found from the World's plan, and a later game may find none.
        [Test]
        public void ANightWhoseStallIsGoneIsOver([Values(NightPhase.Warning, NightPhase.Open)] NightPhase phase)
        {
            Begins(players: 1);
            Until(phase);
            Reopens();
            host = new WorldHost(saved);
            Assert.IsNull(host.StallPlot);
            Assert.AreEqual((NightPhase.None, false, false), (host.Night.Phase, host.IsNightRunning, host.IsEventOrBoss));
            Assert.IsEmpty(host.Night.Twins);
            JoinedHere();
            Pc reed = Joined(2);
            Play(1, Working);
            Assert.AreEqual(NightPhase.None, reed.Guest.Night.Phase);
            Assert.AreEqual(phase == NightPhase.Open, host.Night.FirstNightDone);
            Assert.AreEqual(NightPhase.None, saved.Night.Phase, "and so it is saved");
        }
    }
}
