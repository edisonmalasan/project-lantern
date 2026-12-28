using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Twin spawning, slots A..E, stitching marks, 5-pair cap, <2-pair 5 s rule, wandering, Glove slow, Hat hop,
    /// 30 s CrossAt countdown, save/reopen and wire bounds for the Night of Lost Things (#98, slice 2R-2).
    /// </summary>
    public sealed class WorldNightTwinsTests
    {
        private const double Tick = 0.05;
        private const int Ground = 190;
        private static readonly DateTime Evening = new DateTime(2026, 12, 28, 21, 0, 0, DateTimeKind.Utc);
        private static readonly Area DefaultPlot = new Area(100, Ground, WorldNight.PlotWidth, WorldNight.PlotHeight);

        private sealed class Pc
        {
            public int Player;
            public SavedCharacter Character;
            public WorldGuest Guest;
            public PretendLine ToHost, ToGuest;
            public Body Body;
        }

        private World world;
        private SavedWorld saved;
        private WorldHost host;
        private Area plot;
        private double now;
        private readonly List<Pc> pcs = new List<Pc>();

        private void SetupOpenNight(Guid id = default, int players = 1, Area? customPlot = null)
        {
            pcs.Clear();
            now = 0;
            plot = customPlot ?? DefaultPlot;
            world = new World(240, 240) { SkyFrom = 210 };
            for (int y = 0; y <= Ground; y++)
                for (int x = 0; x < world.Width; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            saved = new SavedWorld(id == default ? new Guid(77, 0, 0, new byte[8]) : id, "Old Harbour", world);
            host = new WorldHost(saved, stallPlot: plot);
            saved.Bosses.IsBeaten(Hush.Number);

            JoinedHere(1, plot.X + 15f);
            for (int p = 2; p <= players; p++)
                Joined(p, plot.X + 15f);

            AdvanceTo(1, WorldClock.BrightLasts);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
        }

        private Pc Connect(int player, float x, int seed = 1)
        {
            var pc = new Pc
            {
                Player = player,
                Body = new Body(x, Ground + 1.4f, 0.8f, 0.8f),
                Character = new SavedCharacter(Guid.NewGuid(), $"Player{player}", Bag.ToStartWith())
            };
            pc.ToHost = new PretendLine(seed * 100 + player, bytes => host.Hear(player, bytes));
            pc.ToGuest = new PretendLine(seed * 100 + 50 + player, bytes => pc.Guest.Hear(bytes));
            pc.Guest = new WorldGuest(pc.Character, bytes => pc.ToHost.Send(now, bytes));
            pc.Guest.Moved += (movedPlayer, body, _) =>
            {
                if (movedPlayer == pc.Player)
                    pc.Body = body;
            };
            host.Connect(player, bytes => pc.ToGuest.Send(now, bytes));
            host.See(player, pc.Body);
            pcs.Add(pc);
            return pc;
        }

        private Pc Joined(int player, float x)
        {
            Pc pc = Connect(player, x);
            pc.Guest.Join();
            Play(5);
            Assert.IsTrue(pc.Guest.IsIn);
            return pc;
        }

        private Pc JoinedHere(int player, float x)
        {
            var who = new SavedCharacter(Guid.NewGuid(), $"Host{player}", Bag.ToStartWith());
            var pc = new Pc { Player = player, Body = new Body(x, Ground + 1.4f, 0.8f, 0.8f), Character = who };
            pc.Guest = host.JoinHere(player, who, pc.Body);
            pcs.Add(pc);
            return pc;
        }

        private void MovePlayer(Pc pc, float x)
        {
            pc.Body = new Body(x, Ground + 1.4f, 0.8f, 0.8f);
            host.See(pc.Player, pc.Body);
        }

        private void Step(double dt)
        {
            now += dt;
            saved.Clock.Passes(dt);
            foreach (Pc pc in pcs)
            {
                pc.ToHost?.Deliver(now);
                pc.ToGuest?.Deliver(now);
            }
            host.Tick(now);
            foreach (Pc pc in pcs)
            {
                pc.ToHost?.Deliver(now);
                pc.ToGuest?.Deliver(now);
            }
        }

        private void Play(double seconds, double step = Tick)
        {
            for (double end = now + seconds; now + 1e-9 < end;)
                Step(Math.Min(step, end - now));
        }

        private void AdvanceTo(long day, double intoDay)
        {
            double dt = day * WorldClock.DayLasts + intoDay - saved.Clock.Time;
            if (dt > 0)
                Step(dt);
        }

        private static SavedWorld Reopen(SavedWorld worldToSave)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(worldToSave, Evening);
            return new Saves(disk).OpenWorld(worldToSave.Id).It;
        }

        [Test]
        public void MirroredAndUnmirroredPlotsFitAllFiveSlotsAndDistinctStitching()
        {
            for (int mirrored = 0; mirrored < 2; mirrored++)
            {
                var p = new Area(mirrored == 0 ? 100 : 600, Ground, WorldNight.PlotWidth, WorldNight.PlotHeight);
                var stall = WorldNight.StallOf(p);
                var footprints = new List<Area>();
                for (int slot = 0; slot < 5; slot++)
                {
                    (Area left, Area right) = WorldNight.SlotFootprints(p, slot);
                    Assert.AreEqual((2, 2, 2, 2), (left.Width, left.Height, right.Width, right.Height));
                    Assert.IsTrue(p.Contains(new Spot(left.X, left.Y)) && p.Contains(new Spot(left.Right, left.Top)));
                    Assert.IsTrue(p.Contains(new Spot(right.X, right.Y)) && p.Contains(new Spot(right.Right, right.Top)));
                    Assert.AreEqual(12 + 4 * slot, right.X - left.Right + 1);
                    Assert.IsFalse(stall.HasColumn(left.X) || stall.HasColumn(left.Right));
                    Assert.IsFalse(stall.HasColumn(right.X) || stall.HasColumn(right.Right));
                    // Columns 10..11 and 18..19 stay clear of spawn slots.
                    Assert.IsFalse(left.HasColumn(p.X + 10) || left.HasColumn(p.X + 11));
                    Assert.IsFalse(right.HasColumn(p.X + 18) || right.HasColumn(p.X + 19));
                    footprints.Add(left);
                    footprints.Add(right);
                }
                for (int i = 0; i < footprints.Count; i++)
                    for (int j = i + 1; j < footprints.Count; j++)
                        Assert.IsTrue(footprints[i].ColumnsFrom(footprints[j]) >= 0, "all 10 footprints stay disjoint");
            }

            // Fill 5 pairs, verify all 5 stitch marks 0..4 are unique and reused on removal.
            SetupOpenNight();
            Play(60);
            var twins = host.Night.Twins;
            Assert.AreEqual(10, twins.Count);
            byte[] stitches = twins.GroupBy(t => t.PairId).Select(g => g.First().Stitch).OrderBy(s => s).ToArray();
            CollectionAssert.AreEqual(new byte[] { 0, 1, 2, 3, 4 }, stitches);

            int firstPair = twins[0].PairId;
            byte freedStitch = twins[0].Stitch;
            Assert.IsTrue(host.ClearNightPair(firstPair));
            // Held or next pair spawns cleanly and uses only unused stitch marks.
            Play(20);
            Assert.AreEqual(10, host.Night.Twins.Count);
            byte[] nextStitches = host.Night.Twins.GroupBy(t => t.PairId).Select(g => g.First().Stitch).OrderBy(s => s).ToArray();
            CollectionAssert.AreEqual(new byte[] { 0, 1, 2, 3, 4 }, nextStitches);
            Assert.IsTrue(nextStitches.Contains(freedStitch));
        }

        [Test]
        public void OccupancyAdvancesCycleNeverSpawnsOneAloneAndNeverBurstsTwoHeldPairs()
        {
            // Stand on right A (plot.X + 20.5f): both twins spawn at B, advancing cycle to B -> next at C!
            pcs.Clear();
            now = 0;
            plot = DefaultPlot;
            world = new World(240, 240) { SkyFrom = 210 };
            for (int y = 0; y <= Ground; y++)
                for (int x = 0; x < world.Width; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            saved = new SavedWorld(new Guid(1, 0, 0, new byte[8]), "Harbour", world);
            host = new WorldHost(saved, stallPlot: plot);
            saved.Bosses.IsBeaten(Hush.Number);

            Pc p1 = JoinedHere(1, plot.X + 20.5f);
            AdvanceTo(1, WorldClock.BrightLasts);
            Assert.AreEqual(2, host.Night.Twins.Count);
            // Slot B: columns 6..7 (centre +7.0) and 22..23 (centre +23.0).
            Assert.AreEqual((plot.X + 7f, true), (host.Night.Twins[0].X, host.Night.Twins[0].FacesRight));
            Assert.AreEqual((plot.X + 23f, false), (host.Night.Twins[1].X, host.Night.Twins[1].FacesRight));
            Assert.AreEqual(2, host.Night.NextSlotLetter); // advanced from used B (1) to C (2)

            // Move player out of slots, fill all 5 pairs, pass 2 intervals -> 1 held arrival, no burst when 2 cleared!
            MovePlayer(p1, plot.X + 15f);
            Play(90);
            Assert.AreEqual(10, host.Night.Twins.Count);
            Assert.IsTrue(host.Night.HasHeldArrival);
            ushort spawnedBeforeClear = host.Night.PairsSpawned;

            int[] pairIds = host.Night.Twins.Select(t => t.PairId).Distinct().Take(2).ToArray();
            Assert.IsTrue(host.ClearNightPair(pairIds[0]));
            Assert.IsTrue(host.ClearNightPair(pairIds[1]));
            Step(0.05);

            // Only ONE held arrival spawns immediately, leaving 4 live pairs (8 twins)!
            Assert.AreEqual(8, host.Night.Twins.Count);
            Assert.AreEqual(spawnedBeforeClear + 1, host.Night.PairsSpawned);
            Assert.IsFalse(host.Night.HasHeldArrival);
        }

        [Test]
        public void LoneArrivalsGoalTimesAndMinFiveSecondRuleMatchTable([Values(1, 2, 3, 4)] int players)
        {
            if (players == 1)
            {
                // Alone, touch nothing: pairs arrive at 0:00, 0:05, 0:20, 0:35, 0:50, and no 6th pair!
                SetupOpenNight(players: 1);
                Assert.AreEqual(1, host.Night.PairsSpawned);
                Play(4.9);
                Assert.AreEqual(1, host.Night.PairsSpawned);
                Play(0.15);
                Assert.AreEqual(2, host.Night.PairsSpawned);
                Play(14.9);
                Assert.AreEqual(2, host.Night.PairsSpawned);
                Play(0.15);
                Assert.AreEqual(3, host.Night.PairsSpawned);
                Play(15.0);
                Assert.AreEqual(4, host.Night.PairsSpawned);
                Play(15.0);
                Assert.AreEqual(5, host.Night.PairsSpawned);
                Play(30.0);
                Assert.AreEqual(5, host.Night.PairsSpawned, "capped at 5 live pairs");
            }

            // 1. Keep 2 to 4 pairs live from 0:05 on: goal's last pair comes at 4:35 / 4:45 / 4:50 / 4:53!
            double[] twoToFourTimes = { 0, 275, 285, 290, 293 };
            SetupOpenNight(players: players);
            MovePlayer(pcs[0], plot.X + 15f);
            double openedAt = now;
            double? lastPairAt = null;
            while (now - openedAt < 320 && lastPairAt == null)
            {
                while (host.Night.Twins.Count / 2 >= 3)
                    host.ClearNightPair(host.Night.Twins[0].PairId);
                if (host.Night.PairsSpawned >= host.Night.Goal && lastPairAt == null)
                {
                    lastPairAt = now - openedAt;
                    break;
                }
                Step(Tick);
            }
            Assert.IsNotNull(lastPairAt);
            Assert.AreEqual(twoToFourTimes[players], lastPairAt.Value, 0.15, $"2-4 live for {players} players");

            // 2. Remove every pair as it comes: goal's last pair comes at 1:35 / 2:25 / 3:15 / 4:05!
            double[] clearedAtOnceTimes = { 0, 95, 145, 195, 245 };
            SetupOpenNight(players: players);
            openedAt = now;
            lastPairAt = null;
            while (now - openedAt < 300 && lastPairAt == null)
            {
                while (host.Night.Twins.Count > 0)
                    host.ClearNightPair(host.Night.Twins[0].PairId);
                if (host.Night.PairsSpawned >= host.Night.Goal)
                {
                    lastPairAt = now - openedAt;
                    break;
                }
                Step(Tick);
            }
            Assert.IsNotNull(lastPairAt);
            Assert.AreEqual(clearedAtOnceTimes[players], lastPairAt.Value, 0.15, $"cleared at once for {players} players");

            // Also check late joiner raises PeakPlayers (shorter interval) and leaving never lowers it.
            if (players == 1)
            {
                SetupOpenNight(players: 1);
                Play(5.05); // 2 live pairs, NextPairIn = 15 s
                Assert.AreEqual(20, host.Night.Goal);
                Assert.AreEqual(15.0, host.Night.NextPairIn, 0.15);
                Joined(2, plot.X + 15f);
                Assert.AreEqual(30, host.Night.Goal);
                host.Disconnect(2);
                Step(0.05);
                Assert.AreEqual(30, host.Night.Goal);
            }
            {
                // 3. With 12 s left and 3 live, clear 2 -> 5 s later; with 3 s left and 3 live, clear 2 -> 3 s later!
                SetupOpenNight(players: 1);
                Play(23.0); // pair 1 (0:00), pair 2 (0:05), pair 3 (0:20) -> 3 live, NextPairIn = 12 s!
                Assert.AreEqual(6, host.Night.Twins.Count);
                Assert.AreEqual(12.0, host.Night.NextPairIn, 0.15);
                int[] two = host.Night.Twins.Select(t => t.PairId).Distinct().Take(2).ToArray();
                host.ClearNightPair(two[0]);
                host.ClearNightPair(two[1]);
                Play(4.8);
                Assert.AreEqual(3, host.Night.PairsSpawned);
                Play(0.3);
                Assert.AreEqual(4, host.Night.PairsSpawned);

                // Clear 2 when 3 s remain -> arrives 3 s later (never resets up to 5!).
                SetupOpenNight(players: 1);
                Play(32.0); // 0:00, 0:05, 0:20 -> 3 live, NextPairIn = 3 s!
                Assert.AreEqual(6, host.Night.Twins.Count);
                Assert.AreEqual(3.0, host.Night.NextPairIn, 0.15);
                two = host.Night.Twins.Select(t => t.PairId).Distinct().Take(2).ToArray();
                host.ClearNightPair(two[0]);
                host.ClearNightPair(two[1]);
                Play(2.8);
                Assert.AreEqual(3, host.Night.PairsSpawned);
                Play(0.3);
                Assert.AreEqual(4, host.Night.PairsSpawned);
            }
        }

        [Test]
        public void KindMixCapsBootsAndUmbrellasAtTwoAndGuaranteesOneInFirstThreeAcrossThousandRuns()
        {
            for (int seed = 1; seed <= 1000; seed++)
            {
                var night = new WorldNight();
                var simulated = new List<(LostThingKind Kind, int PairId)>();
                var chance = new Chance((ulong)seed, 1, 70);
                LostThingKind? last = null;
                int run = 0;
                bool hadCrossable = false;
                for (int idx = 0; idx < 15; idx++)
                {
                    int crossLive = simulated.Count(x => x.Kind == LostThingKind.Boot || x.Kind == LostThingKind.Umbrella);
                    LostThingKind kind = night.DrawNextKindForTest(chance, idx, crossLive, hadCrossable, last, run);
                    Assert.IsTrue(crossLive < 2 || (kind != LostThingKind.Boot && kind != LostThingKind.Umbrella),
                        $"seed {seed}: third live Boot/Umbrella drawn");
                    if (idx == 2 && !hadCrossable)
                        Assert.IsTrue(kind == LostThingKind.Boot || kind == LostThingKind.Umbrella, $"seed {seed}: 3rd pair must be Boot/Umbrella");
                    if (kind == last)
                        run++;
                    else
                    {
                        last = kind;
                        run = 1;
                    }
                    Assert.LessOrEqual(run, 2, $"seed {seed}: 3 consecutive {kind}");
                    if (kind == LostThingKind.Boot || kind == LostThingKind.Umbrella)
                        hadCrossable = true;
                    simulated.Add((kind, idx + 1));
                    if (simulated.Count >= 5)
                        simulated.RemoveAt(0);
                }
            }

            // Also run real WorldHost Nights across multiple seeds and verify live pairs obey both invariants.
            for (int seed = 1; seed <= 25; seed++)
            {
                SetupOpenNight(id: new Guid(seed, 0, 0, new byte[8]));
                for (int s = 0; s < 6; s++)
                {
                    int crossablePairs = host.Night.Twins.Where(t => t.Kind == LostThingKind.Boot || t.Kind == LostThingKind.Umbrella)
                        .Select(t => t.PairId).Distinct().Count();
                    Assert.LessOrEqual(crossablePairs, 2, $"seed {seed}");
                    if (host.Night.Twins.Count >= 6)
                    {
                        var pairKinds = host.Night.Twins.GroupBy(t => t.PairId).Select(g => g.First().Kind).ToList();
                        if (pairKinds.Count >= 3)
                            Assert.IsTrue(pairKinds.Take(3).Any(k => k == LostThingKind.Boot || k == LostThingKind.Umbrella));
                    }
                    Play(15);
                }
            }
        }

        [Test]
        public void TwinsStayInsidePlotWithGloveSlowHatHopAndUmbrellaFloatHeight()
        {
            SetupOpenNight();
            Pc guest = Joined(2, plot.X + 15f);
            // Spawn pairs until we observe at least Glove, Hat, OddKey, Umbrella or test across deterministic seeds.
            bool sawGloveSlow = false, sawHatHop = false, sawUmbrella = false;
            for (int seed = 1; seed <= 20 && !(sawGloveSlow && sawHatHop && sawUmbrella); seed++)
            {
                SetupOpenNight(id: new Guid(seed, 0, 0, new byte[8]));
                guest = Joined(2, plot.X + 15f);
                for (int tick = 0; tick < 80; tick++)
                {
                    Play(0.5);
                    foreach (Pc pc in new[] { pcs[0], guest })
                        foreach (NightTwin t in pc.Guest.Night.Twins)
                        {
                            Assert.That(t.X, Is.InRange(plot.X + 0.45f - 0.01f, plot.X + 29.55f + 0.01f));
                            Assert.AreEqual(t.Kind == LostThingKind.Umbrella ? plot.Y + 2.5f : plot.Y + 1.45f, t.Y, 0.01f);
                        }

                    if (!sawGloveSlow && host.Night.Twins.FirstOrDefault(t => t.Kind == LostThingKind.Glove) is NightTwin glove && glove.Id > 0)
                    {
                        MovePlayer(guest, glove.X);
                        Play(0.15);
                        Assert.IsTrue(guest.Guest.IsGloveSlowed);
                        Assert.AreEqual(2f / 3f, guest.Guest.MoveSpeedScale, 0.001f);
                        // Ghost is NOT slowed!
                        MovePlayer(guest, plot.X + 15f);
                        Play(1.1);
                        Assert.IsFalse(guest.Guest.IsGloveSlowed);
                        host.Hurt(2, 100, HurtFrom.Boss);
                        MovePlayer(guest, glove.X);
                        Play(0.15);
                        Assert.IsFalse(guest.Guest.IsGloveSlowed, "Ghosts ignore Glove slow");
                        sawGloveSlow = true;
                    }

                    if (!sawHatHop && host.Night.Twins.FirstOrDefault(t => t.Kind == LostThingKind.Hat) is NightTwin hat && hat.Id > 0)
                    {
                        float startX = hat.X;
                        // Stand 0.5 Blocks to the left of Hat (within 3): Hat stays within 3 for 0.25 s and hops right at 6 Blocks/s!
                        if (startX > plot.X + 3f && startX < plot.X + 26f)
                        {
                            MovePlayer(pcs[0], startX - 0.5f);
                            Play(0.25);
                            NightTwin after = host.Night.Twins.Single(t => t.Id == hat.Id);
                            Assert.Greater(after.X - startX, 1.3f, "Hat hops away at 6 Blocks/s");
                            MovePlayer(pcs[0], plot.X + 15f);
                            sawHatHop = true;
                        }
                    }

                    if (!sawUmbrella && host.Night.Twins.Any(t => t.Kind == LostThingKind.Umbrella))
                        sawUmbrella = true;
                }
            }
            Assert.IsTrue(sawGloveSlow && sawHatHop && sawUmbrella);
        }

        [Test]
        public void CrossTimerRunsAtTwentyFivePausedAtTwentySixOrGhostResumesOnReturnSaveAndJoin()
        {
            // Find a seed whose opening pair (at A) has a Boot or Umbrella.
            Guid bootSeed = default;
            for (int seed = 1; seed <= 30; seed++)
            {
                SetupOpenNight(id: new Guid(seed, 0, 0, new byte[8]));
                if (host.Night.Twins.Any(t => t.Kind == LostThingKind.Boot || t.Kind == LostThingKind.Umbrella))
                {
                    bootSeed = new Guid(seed, 0, 0, new byte[8]);
                    break;
                }
            }
            Assert.AreNotEqual(default(Guid), bootSeed);

            pcs.Clear();
            now = 0;
            plot = DefaultPlot;
            world = new World(240, 240) { SkyFrom = 210 };
            for (int y = 0; y <= Ground; y++)
                for (int x = 0; x < world.Width; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            saved = new SavedWorld(bootSeed, "Old Harbour", world);
            host = new WorldHost(saved, stallPlot: plot);
            saved.Bosses.IsBeaten(Hush.Number);

            Pc p1 = JoinedHere(1, plot.X - 26f);
            Pc p2 = Joined(2, plot.X + 15f);
            host.Hurt(2, 100, HurtFrom.Boss); // p2 is now a Ghost beside the stall!
            AdvanceTo(1, WorldClock.BrightLasts);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
            int crossTwinId = host.Night.Twins.First(t => t.Kind == LostThingKind.Boot || t.Kind == LostThingKind.Umbrella).Id;

            Play(10.0);
            Assert.AreEqual(30.0, host.Night.TimerLeftOf(crossTwinId), 0.1, "stays at 30 with Ghost beside stall and standing player at 26");

            // Stand p1 at 25.0 from plot -> 30 s runs for 12 s (18 s left).
            MovePlayer(p1, plot.X - 25f);
            Play(12.0);
            double leftAt12 = host.Night.TimerLeftOf(crossTwinId);
            Assert.AreEqual(18.0, leftAt12, 0.25);
            Assert.Greater(p2.Guest.Night.Twins.Single(t => t.Id == crossTwinId).CrossAt, 0);

            // p1 leaves to 26.0 for 60 s -> paused at ~18 s, CrossAt == 0 on both PCs!
            MovePlayer(p1, plot.X - 26f);
            Play(60.0);
            Assert.AreEqual(leftAt12, host.Night.TimerLeftOf(crossTwinId), 0.1, "stays paused for 60 s while nobody standing near");
            Assert.AreEqual(0, p2.Guest.Night.Twins.Single(t => t.Id == crossTwinId).CrossAt);

            // Save while paused mid-Night and reopen -> exact same twins, TimerLeft and schedule restored!
            SavedWorld reopened = Reopen(saved);
            Assert.AreEqual(host.Night.Twins.Count, reopened.Night.Twins.Count);
            Assert.AreEqual(leftAt12, reopened.Night.TimerLeftOf(crossTwinId), 0.1);

            pcs.Clear();
            now = 0;
            saved = reopened;
            world = reopened.World;
            host = new WorldHost(saved, stallPlot: plot);
            p1 = JoinedHere(1, plot.X - 26f);
            Play(5.0);
            Assert.AreEqual(leftAt12, host.Night.TimerLeftOf(crossTwinId), 0.1, "still paused on reopen when far");

            // Player comes back within 25 Blocks -> resumes from leftAt12 (~18 s), never begins anew at 30!
            MovePlayer(p1, plot.X - 25f);
            Play(2.0);
            Assert.AreEqual(leftAt12 - 2.0, host.Night.TimerLeftOf(crossTwinId), 0.2);
            Pc late = Joined(3, plot.X + 15f);
            Assert.AreEqual(host.Night.Twins.Count, late.Guest.Night.Twins.Count);
            Assert.Greater(late.Guest.Night.Twins.Single(t => t.Id == crossTwinId).CrossAt, 0);

            // Dawn removes all twins cleanly.
            AdvanceTo(2, 0);
            Play(0.5);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.IsEmpty(host.Night.Twins);
            Assert.IsEmpty(late.Guest.Night.Twins);
        }

        /// <summary>A whole NightState as it comes over the line: so many twins, all like this one, and so many slowed.</summary>
        private byte[] State(int twins, int slowed = 0, int id = 1, int pair = 1, byte kind = (byte)LostThingKind.Boot,
            byte stitch = 0, float x = 110, float y = 191, double crossAt = 7, NightPhase phase = NightPhase.Open,
            int pairs = 0, bool isHeld = false, double waits = 0, bool crossSeen = false, byte mood = 0, int mob = 0, double calmed = 0,
            double? opened = null, int sold = 0, ItemKind what = ItemKind.OtherBoot)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write((byte)151);
            writer.Write((byte)phase);
            foreach (int side in new[] { plot.X, plot.Y, plot.Width, plot.Height })
                writer.Write(side);
            writer.Write((ushort)(phase == NightPhase.Open ? 20 : 0));
            writer.Write((ushort)pairs);
            writer.Write(crossSeen);
            writer.Write(opened.HasValue);
            if (opened is double at)
                writer.Write(at);
            writer.Write((byte)twins);
            for (int n = 0; n < twins; n++)
            {
                writer.Write(id);
                writer.Write(pair);
                writer.Write(kind);
                writer.Write(stitch);
                writer.Write(x);
                writer.Write(y);
                writer.Write(true);
                writer.Write(crossAt);
                writer.Write(isHeld);
                if (isHeld)
                    writer.Write(0);
                writer.Write(waits);
                writer.Write(mood);
                writer.Write(mob);
                writer.Write(calmed);
            }
            writer.Write((byte)slowed);
            for (int n = 0; n < slowed; n++)
                writer.Write(n + 1);
            writer.Write((byte)sold);
            for (int n = 0; n < sold; n++)
            {
                writer.Write(n + 1);
                writer.Write((ushort)what);
            }
            return bytes.ToArray();
        }

        [Test]
        public void AForgedNightStateChangesNothing()
        {
            SetupOpenNight();
            Pc reed = Joined(2, plot.X + 15f);

            // The most there can be is heard. So what is refused below is refused for the one thing that is wrong in it.
            reed.Guest.Hear(State(10, slowed: 4, stitch: 4, pairs: 20, isHeld: true, sold: 12));
            NightState before = reed.Guest.Night;
            Assert.AreEqual((10, 4, 4, 12), (before.Twins.Count, before.SlowedPlayers.Count, (int)before.Twins[9].Stitch, before.Sold.Count));
            Assert.AreNotEqual(before, new NightState(before.Phase, before.Plot, before.Goal, before.Twins, before.SlowedPlayers, before.PairsScored,
                before.CrossSeen, before.OpenedAt, before.Sold.Skip(1).ToArray()));

            var forged = new (string Why, byte[] Bytes)[]
            {
                ("eleven twins", State(11)),
                ("five slowed", State(1, slowed: 5)),
                ("a sixth stitching", State(1, stitch: 5)),
                ("no kind", State(1, kind: 0, crossAt: 0)),
                ("a sixth kind", State(1, kind: 6, crossAt: 0)),
                ("no number", State(1, id: 0)),
                ("no pair", State(1, pair: 0)),
                ("X is no number", State(1, x: float.NaN)),
                ("Y without an end", State(1, y: float.PositiveInfinity)),
                ("a time before the World", State(1, crossAt: -1)),
                ("a Glove that turns cross", State(1, kind: (byte)LostThingKind.Glove)),
                ("twins at the warning", State(1, phase: NightPhase.Warning)),
                ("slowed at the warning", State(0, slowed: 1, phase: NightPhase.Warning)),
                ("pairs at the warning", State(0, pairs: 1, phase: NightPhase.Warning)),
                ("waits before the World", State(1, waits: -1)),
                ("held and waits", State(1, isHeld: true, waits: 7)),
                ("cross at the warning", State(0, phase: NightPhase.Warning, crossSeen: true)),
                ("cross and nobody saw it", State(1, crossAt: 0, mood: 2, mob: 3)),
                ("a cross Glove", State(1, kind: (byte)LostThingKind.Glove, crossAt: 0, crossSeen: true, mood: 2, mob: 3)),
                ("cross and turns cross", State(1, crossSeen: true, mood: 2, mob: 3)),
                ("cross and held", State(1, crossAt: 0, isHeld: true, crossSeen: true, mood: 2, mob: 3)),
                ("cross and waits", State(1, crossAt: 0, waits: 7, crossSeen: true, mood: 2, mob: 3)),
                ("cross and no Mob", State(1, crossAt: 0, crossSeen: true, mood: 2)),
                ("a Mob and calm", State(1, crossSeen: true, mob: 3)),
                ("cross and at rest", State(1, crossAt: 0, crossSeen: true, mood: 2, mob: 3, calmed: 7)),
                ("a rest before the World", State(1, crossAt: 0, crossSeen: true, mood: 1, calmed: -1)),
                ("no such mood", State(1, crossAt: 0, crossSeen: true, mood: 3)),
                ("opened and not open", State(0, phase: NightPhase.Warning, opened: 7)),
                ("opened before the World", State(1, opened: -1)),
                ("opened at no time", State(1, opened: double.NaN)),
                ("thirteen sold", State(1, sold: 13)),
                ("sold at the warning", State(0, phase: NightPhase.Warning, sold: 1)),
                ("nothing was sold", State(1, sold: 1, what: ItemKind.None)),
                ("no such thing", State(1, sold: 1, what: (ItemKind)65000)),
                ("one byte too many", State(1).Append((byte)0).ToArray()),
                ("one byte too few", State(1).SkipLast(1).ToArray())
            };
            foreach ((string why, byte[] bytes) in forged)
            {
                reed.Guest.Hear(bytes);
                Assert.AreEqual(before, reed.Guest.Night, why);
            }

            reed.Guest.Hear(State(0, phase: NightPhase.Warning));
            Assert.AreEqual((NightPhase.Warning, 0), (reed.Guest.Night.Phase, reed.Guest.Night.Twins.Count));
        }

        [Test]
        public void RemoteMovementSyncRespectsHundredBlockRangeAndCadence()
        {
            SetupOpenNight();
            Pc nearRemote = Joined(2, plot.X + 50f);
            Pc farRemote = Joined(3, plot.X + WorldNight.PlotWidth + 101f);
            Play(6.0);

            float nearX0 = nearRemote.Guest.Night.Twins[0].X;
            float farX0 = farRemote.Guest.Night.Twins[0].X;
            Play(0.5);

            Assert.AreNotEqual(nearX0, nearRemote.Guest.Night.Twins[0].X, "remote guest within 100 receives periodic updates");
            Assert.AreEqual(farX0, farRemote.Guest.Night.Twins[0].X, "remote guest beyond 100 skips periodic movement");

            MovePlayer(farRemote, plot.X + WorldNight.PlotWidth + 100f);
            Play(0.5);
            Assert.AreEqual(nearRemote.Guest.Night.Twins[0].X, farRemote.Guest.Night.Twins[0].X, 0.001f);
        }
    }
}
