using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// Schedule, two looks at the plot, StallProtected and dawn for the Night of Lost Things (#98, slice 2R-1).
    /// </summary>
    public sealed class WorldNightTests
    {
        private const double Tick = 0.05;
        private const int Ground = 190;
        private static readonly DateTime Evening = new DateTime(2026, 12, 28, 20, 0, 0, DateTimeKind.Utc);
        private static readonly Area DefaultPlot = new Area(100, Ground, WorldNight.PlotWidth, WorldNight.PlotHeight);
        private static readonly Area StallRect = new Area(
            DefaultPlot.X + WorldNight.StallOffsetX, DefaultPlot.Y + WorldNight.StallOffsetY,
            WorldNight.StallWidth, WorldNight.StallHeight);

        private sealed class Pc
        {
            public int Player;
            public SavedCharacter Character;
            public WorldGuest Guest;
            public PretendLine ToHost, ToGuest;
            public Body Body;
            public readonly List<NightNotice> Notices = new List<NightNotice>();
        }

        private World world;
        private SavedWorld saved;
        private WorldHost host;
        private Area plot;
        private double now;
        private readonly List<Pc> pcs = new List<Pc>();

        private void SetupWorld(Area? plotArea = null, Guid id = default, int width = 200, int height = 240)
        {
            pcs.Clear();
            now = 0;
            plot = plotArea ?? DefaultPlot;
            world = new World(width, height) { SkyFrom = 210 };
            for (int y = 0; y <= Ground; y++)
                for (int x = 0; x < world.Width; x++)
                    world[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            saved = new SavedWorld(id == default ? Guid.NewGuid() : id, "Old Harbour", world);
            host = new WorldHost(saved, stallPlot: plotArea ?? DefaultPlot);
        }

        private Pc Connect(int player, float x = 15.5f, SavedCharacter character = null, int seed = 1)
        {
            var pc = new Pc
            {
                Player = player,
                Body = new Body(x, Ground + 1.4f, 0.8f, 0.8f),
                Character = character ?? new SavedCharacter(Guid.NewGuid(), "Reed", RichBag())
            };
            pc.ToHost = new PretendLine(seed * 100 + player, bytes => host.Hear(player, bytes));
            pc.ToGuest = new PretendLine(seed * 100 + 50 + player, bytes => pc.Guest.Hear(bytes));
            pc.Guest = new WorldGuest(pc.Character, bytes => pc.ToHost.Send(now, bytes));
            pc.Guest.Moved += (movedPlayer, body, _) =>
            {
                if (movedPlayer == pc.Player)
                    pc.Body = body;
            };
            pc.Guest.NightNoticed += notice => pc.Notices.Add(notice);
            host.Connect(player, bytes => pc.ToGuest.Send(now, bytes));
            host.See(player, pc.Body);
            pcs.Add(pc);
            return pc;
        }

        private Pc Joined(int player, float x = 15.5f, SavedCharacter character = null, int seed = 1)
        {
            Pc pc = Connect(player, x, character, seed);
            pc.Guest.Join();
            Play(5);
            Assert.IsTrue(pc.Guest.IsIn);
            return pc;
        }

        private Pc JoinedHere(int player, float x = 15.5f, SavedCharacter character = null)
        {
            SavedCharacter who = character ?? new SavedCharacter(Guid.NewGuid(), "Wick", RichBag());
            var pc = new Pc
            {
                Player = player,
                Body = new Body(x, Ground + 1.4f, 0.8f, 0.8f),
                Character = who
            };
            pc.Guest = host.JoinHere(player, who, pc.Body);
            pc.Guest.NightNoticed += notice => pc.Notices.Add(notice);
            pcs.Add(pc);
            return pc;
        }

        private static Bag RichBag()
        {
            var bag = Bag.ToStartWith();
            bag.Put(1, new Stack(ItemKind.ScrapPick, 1));
            bag.Put(2, new Stack(ItemKind.Hammer, 1));
            bag.Put(3, new Stack(ItemKind.Stone, 50));
            bag.Put(4, new Stack(ItemKind.StoneWall, 50));
            bag.Put(5, new Stack(ItemKind.Lamp, 10));
            bag.Put(6, new Stack(ItemKind.Platform, 20));
            return bag;
        }

        private void Play(double seconds)
        {
            for (double end = now + seconds; now < end;)
                Step(Tick);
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

        private void JumpTo(long day, double intoDay)
        {
            double target = day * WorldClock.DayLasts + intoDay;
            double step = target - saved.Clock.Time;
            if (step > 0)
                Step(step);
        }

        private static byte[] SaveBytes(SavedWorld worldToSave)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(worldToSave, Evening);
            return disk.Files[worldToSave.Id.ToString("N") + ".world"];
        }

        private static SavedWorld Reopen(SavedWorld worldToSave, out byte[] raw)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(worldToSave, Evening);
            string name = worldToSave.Id.ToString("N") + ".world";
            raw = disk.Files[name];
            return new Saves(disk).OpenWorld(worldToSave.Id).It;
        }

        private void AttachHostFrom(SavedWorld reopened)
        {
            host = new WorldHost(reopened, stallPlot: plot);
            saved = reopened;
            world = reopened.World;
            pcs.Clear();
            now = 0;
        }

        private static byte[] Closed(byte[] bytes)
        {
            uint number = 2166136261;
            foreach (byte one in bytes)
                number = unchecked((number ^ one) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        [Test]
        public void Step1AndFeelWorldsWithNoPlotNeverStartANight()
        {
            SavedWorld first = new SavedWorld(Guid.NewGuid(), "First", WorldMaker.Make(1, WorldRecipe.First));
            first.Bosses.IsBeaten(Hush.Number);
            var firstHost = new WorldHost(first);
            Assert.IsNull(firstHost.StallPlot);
            Pc wick = new Pc { Player = 1, Character = new SavedCharacter(Guid.NewGuid(), "Wick", RichBag()), Body = new Body(200, 80, 0.8f, 0.8f) };
            wick.Guest = firstHost.JoinHere(1, wick.Character, wick.Body);
            wick.Guest.NightNoticed += n => wick.Notices.Add(n);

            for (int day = 0; day < 10; day++)
            {
                first.Clock.Passes(WorldClock.BrightLasts - WorldNight.WarningSeconds - first.Clock.IntoDay);
                firstHost.Tick(day * 10 + 1);
                first.Clock.Passes(WorldNight.WarningSeconds);
                firstHost.Tick(day * 10 + 2);
                first.Clock.Passes(WorldClock.DimLasts);
                firstHost.Tick(day * 10 + 3);
                Assert.AreEqual(NightPhase.None, firstHost.Night.Phase);
                Assert.IsFalse(firstHost.IsEventOrBoss);
            }
            Assert.IsEmpty(wick.Notices);
            Assert.IsFalse(firstHost.Night.FirstNightDone);

            SavedWorld feel = FeelWorld.New(Guid.NewGuid(), "Feel");
            feel.Bosses.IsBeaten(Hush.Number);
            var feelHost = new WorldHost(feel);
            Assert.IsNull(feelHost.StallPlot);
            feel.Clock.Passes(WorldClock.DayLasts + WorldClock.BrightLasts);
            feelHost.Tick(1);
            Assert.AreEqual(NightPhase.None, feelHost.Night.Phase);
        }

        [Test]
        public void LargerWorldFindsItsStallPlotBothWaysRound()
        {
            SavedWorld rightBelfry = null, leftBelfry = null;
            for (ulong seed = 1; rightBelfry == null || leftBelfry == null; seed++)
            {
                MadeWorld made = WorldMaker.Make(seed, WorldRecipe.Larger);
                if (made.Plan.Belfry.X > made.Plan.Start.X && rightBelfry == null)
                    rightBelfry = new SavedWorld(Guid.NewGuid(), "Right", made);
                else if (made.Plan.Belfry.X < made.Plan.Start.X && leftBelfry == null)
                    leftBelfry = new SavedWorld(Guid.NewGuid(), "Left", made);
            }

            foreach (SavedWorld one in new[] { rightBelfry, leftBelfry })
            {
                var h = new WorldHost(one);
                Assert.IsNotNull(h.StallPlot);
                Area p = h.StallPlot.Value;
                Assert.AreEqual((WorldNight.PlotWidth, WorldNight.PlotHeight, WorldRecipe.Larger.FlatRow), (p.Width, p.Height, p.Y));
                Assert.IsTrue(one.Plan.Reserved.Any(r => r.X == p.X && r.Y == p.Y && r.Width == p.Width && r.Height == p.Height));
            }
        }

        [Test]
        public void FirstNightComesOnTheDayAfterOldHushAlsoWhenHeFellInTheDim([Values] bool beatenInDim)
        {
            SetupWorld();
            Pc reed = JoinedHere(1);

            JumpTo(0, beatenInDim ? WorldClock.BrightLasts + 100 : 100);
            Assert.IsTrue(saved.Bosses.IsBeaten(Hush.Number));
            Step(1);
            Assert.AreEqual(1, host.Night.FirstNightDay);

            // The Dim of the same day is always quiet.
            JumpTo(0, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Step(1);
            JumpTo(0, WorldClock.BrightLasts + 110);
            Step(1);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.IsEmpty(reed.Notices);

            // The next one gives Warning, Opens, and finishes at Dawn.
            const long firstDay = 1;
            JumpTo(firstDay, 100);
            Assert.IsTrue(host.Night.WillRunTonight(saved.Clock));

            JumpTo(firstDay, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Assert.AreEqual(NightPhase.Warning, host.Night.Phase);
            Assert.AreEqual(NightPhase.Warning, reed.Guest.Night.Phase);
            Assert.AreEqual(plot, reed.Guest.Night.Plot);
            Assert.AreEqual(0, reed.Guest.Night.Goal);

            JumpTo(firstDay, WorldClock.BrightLasts);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
            Assert.AreEqual(NightPhase.Open, reed.Guest.Night.Phase);
            Assert.AreEqual(20, reed.Guest.Night.Goal);
            Assert.AreEqual(firstDay, host.Night.LastNightDay);

            JumpTo(firstDay + 1, 0);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.AreEqual(NightPhase.None, reed.Guest.Night.Phase);
            Assert.IsTrue(host.Night.FirstNightDone);
            CollectionAssert.AreEqual(new[]
            {
                new NightNotice(NightNoticeKind.Warning),
                new NightNotice(NightNoticeKind.Opened),
                new NightNotice(NightNoticeKind.Dawn)
            }, reed.Notices);
        }

        [Test]
        public void ThreeDayCooldownAndOneInSixBrightRollDoNotRerollOnReload()
        {
            SetupWorld(id: new Guid(12345, 0, 0, new byte[8]));
            Pc reed = JoinedHere(1);
            saved.Bosses.IsBeaten(Hush.Number);
            JumpTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            JumpTo(1, WorldClock.BrightLasts);
            JumpTo(2, 0);
            Assert.AreEqual(1, host.Night.LastNightDay);
            Assert.IsTrue(host.Night.FirstNightDone);

            // Days 2 and 3 never roll or open (3-day cooldown after LastNightDay == 1), even on seeds whose Day 3 draw hits 1-in-6.
            foreach (Guid checkId in new[] { new Guid(12345, 0, 0, new byte[8]), new Guid(2, 0, 0, new byte[8]) })
            {
                SetupWorld(id: checkId);
                JoinedHere(1);
                saved.Bosses.IsBeaten(Hush.Number);
                JumpTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds);
                JumpTo(1, WorldClock.BrightLasts);
                JumpTo(2, 0);
                for (long d = 2; d <= 3; d++)
                {
                    JumpTo(d, 100);
                    Assert.IsFalse(host.Night.WillRunTonight(saved.Clock));
                    JumpTo(d, WorldClock.BrightLasts - WorldNight.WarningSeconds);
                    JumpTo(d, WorldClock.BrightLasts);
                    Assert.AreEqual(NightPhase.None, host.Night.Phase);
                }
            }
            SetupWorld(id: new Guid(12345, 0, 0, new byte[8]));
            reed = JoinedHere(1);
            saved.Bosses.IsBeaten(Hush.Number);
            JumpTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            JumpTo(1, WorldClock.BrightLasts);
            JumpTo(2, 0);

            // Over many eligible days (every 3 days from Day 4), 1 in 6 rolls true without opening/blocking forever.
            int nights = 0, eligible = 0;
            long? firstFalseDay = null, firstTrueDay = null;
            for (int step = 0; step < 60; step++)
            {
                long d = 4 + step * 3L;
                JumpTo(d, 100);
                eligible++;
                bool runs = host.Night.WillRunTonight(saved.Clock);
                if (runs)
                {
                    nights++;
                    firstTrueDay ??= d;
                    JumpTo(d, WorldClock.BrightLasts);
                    Assert.AreEqual(NightPhase.Open, host.Night.Phase);
                    JumpTo(d + 1, 0);
                }
                else
                {
                    firstFalseDay ??= d;
                    // On a non-Night day, warning & dim stay quiet.
                    JumpTo(d, WorldClock.BrightLasts);
                    Assert.AreEqual(NightPhase.None, host.Night.Phase);
                }
            }
            Assert.Greater(nights, 1, $"1-in-6 across {eligible} eligible Brights should hit more than once");
            Assert.Less(nights, eligible / 2, "must not roll true almost every day");
            Assert.IsNotNull(firstFalseDay);
            Assert.IsNotNull(firstTrueDay);

            // Reload mid-Bright on both a false Bright and a true Bright: never re-rolls.
            foreach (bool wantTrue in new[] { false, true })
            {
                for (int seed = 1; seed <= 40; seed++)
                {
                    SetupWorld(id: new Guid(seed, 0, 0, new byte[8]));
                    saved.Bosses.IsBeaten(Hush.Number);
                    JumpTo(1, WorldClock.BrightLasts);
                    JumpTo(2, 0);
                    JumpTo(4, 200);
                    if (host.Night.WillRunTonight(saved.Clock) != wantTrue)
                        continue;

                    SavedWorld reopened = Reopen(saved, out _);
                    Assert.AreEqual(wantTrue, reopened.Night.TonightHasNight);
                    Assert.AreEqual(4, reopened.Night.TonightRolledDay);
                    var h2 = new WorldHost(reopened, stallPlot: plot);
                    reopened.Clock.Passes(200);
                    h2.Tick(1);
                    Assert.AreEqual(wantTrue, h2.Night.WillRunTonight(reopened.Clock));
                    reopened.Clock.Passes(WorldClock.BrightLasts - reopened.Clock.IntoDay);
                    h2.Tick(2);
                    Assert.AreEqual(wantTrue ? NightPhase.Open : NightPhase.None, h2.Night.Phase);
                    break;
                }
            }
        }

        [Test]
        public void TwoLooksCheckFourReasonsInExactOrderWithWaitBossLast()
        {
            // 1. WaitFloor beats WaitAir, WaitBuilt, and WaitBoss; mending before Dim opens.
            SetupWorld();
            Pc reed = JoinedHere(1);
            saved.Bosses.IsBeaten(Hush.Number);
            world[new Spot(plot.X + 3, plot.Y)] = default; // missing floor
            world[new Spot(plot.X + 4, plot.Y + 2)] = new Block(BlockKind.Stone).Placed(BlockKind.Stone); // air blocked
            world[new Spot(StallRect.X, StallRect.Top + 10)] = new Block(BlockKind.Stone).Placed(BlockKind.Stone); // built <= 10
            host.SetBoss(new BossState(Hush.Number, new Area(1, 1, 10, 10), BossPhase.Fighting, 0, 1, 100, 0));

            JumpTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.AreEqual(new NightNotice(NightNoticeKind.BlockedAtWarning, NightWaitReason.WaitFloor), reed.Notices.Last());

            // Loose floor (Sand) and non-Full (Half/Platform) also trigger WaitFloor; fix air/built/boss first.
            world[new Spot(plot.X + 4, plot.Y + 2)] = default;
            world[new Spot(StallRect.X, StallRect.Top + 10)] = default;
            host.SetBoss(new BossState(Hush.Number, new Area(1, 1, 10, 10), BossPhase.Beaten, 0, 1, 0, 0));
            world[new Spot(plot.X + 3, plot.Y)] = new Block(BlockKind.Sand);
            JumpTo(1, WorldClock.BrightLasts);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.IsTrue(host.Night.NightPending);
            Assert.AreEqual(new NightNotice(NightNoticeKind.BlockedAtDim, NightWaitReason.WaitFloor), reed.Notices.Last());

            // Half-block floor still WaitFloor, then Full Firm floor opens on next Day!
            world[new Spot(plot.X + 3, plot.Y)] = new Block(BlockKind.MeadowSoil, BlockShape.Half);
            JumpTo(2, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Assert.AreEqual(new NightNotice(NightNoticeKind.BlockedAtWarning, NightWaitReason.WaitFloor), reed.Notices.Last());
            world[new Spot(plot.X + 3, plot.Y)] = new Block(BlockKind.MeadowSoil, BlockShape.Full);
            JumpTo(2, WorldClock.BrightLasts);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
            Assert.AreEqual(NightNoticeKind.Opened, reed.Notices.Last().Kind);

            // 2. Built back wall inside air is fine; Block / Lamp / PlantedLamp / Box in air -> WaitAir (beats WaitBuilt & WaitBoss).
            SetupWorld();
            reed = JoinedHere(1, plot.X + 10.5f);
            saved.Bosses.IsBeaten(Hush.Number);
            world[new Spot(plot.X + 5, plot.Y + 5)] = world[new Spot(plot.X + 5, plot.Y + 5)].Walled(WallKind.BuiltStone);
            world[new Spot(StallRect.X, StallRect.Top + 10)] = new Block(BlockKind.Stone).Placed(BlockKind.Stone);
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Fighting, 0, 1, 100, 0));
            Spot lampSpot = new Spot(plot.X + 10, plot.Y + 1);
            Assert.AreEqual(Refusal.None, reed.Guest.PutObject(5, lampSpot, reed.Body, Array.Empty<Body>()));
            Step(0.05);
            Assert.IsNotNull(saved.Objects[lampSpot]);
            JumpTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Assert.AreEqual(new NightNotice(NightNoticeKind.BlockedAtWarning, NightWaitReason.WaitAir), reed.Notices.Last());
            Assert.AreEqual(Refusal.None, reed.Guest.TakeObject(lampSpot, reed.Body));
            Step(0.05);
            Assert.IsNull(saved.Objects[lampSpot]);

            // 3. WaitBuilt beats WaitBoss; check exact 10 vs 11 up & down, east/west outside plot, and World-maker tree.
            JumpTo(1, WorldClock.BrightLasts);
            Assert.AreEqual(new NightNotice(NightNoticeKind.BlockedAtDim, NightWaitReason.WaitBuilt), reed.Notices.Last());

            world[new Spot(StallRect.X, StallRect.Top + 10)] = default;
            // Clear WaitBuilt at 11 up and 11 down, built right/left outside plot, and World-maker Tree inside 10!
            world[new Spot(StallRect.X, StallRect.Top + 11)] = new Block(BlockKind.Stone).Placed(BlockKind.Stone);
            world[new Spot(StallRect.X, StallRect.Y - 11)] = world[new Spot(StallRect.X, StallRect.Y - 11)].Placed(BlockKind.Stone);
            world[new Spot(plot.X - 1, plot.Y + 1)] = new Block(BlockKind.Stone).Placed(BlockKind.Stone);
            world[new Spot(plot.Right + 1, plot.Y + 1)] = new Block(BlockKind.Stone).Placed(BlockKind.Stone);
            world[new Spot(StallRect.X, StallRect.Y - 1)] = new Block(BlockKind.MeadowSoil); // floor already solid
            saved.Objects.Put(new WorldObject(ObjectKind.Tree, new Spot(StallRect.X, plot.Top + 1), height: 5)); // natural tree!

            // 4. Now WaitBoss is hit because floor, air, and built all pass!
            JumpTo(2, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Assert.AreEqual(new NightNotice(NightNoticeKind.BlockedAtWarning, NightWaitReason.WaitBoss), reed.Notices.Last());

            // Check 10 down (StallRect.Y - 10) with built wall triggers WaitBuilt even when boss is idle.
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Beaten, 0, 1, 0, 0));
            world[new Spot(StallRect.X, StallRect.Y - 10)] = world[new Spot(StallRect.X, StallRect.Y - 10)].Walled(WallKind.BuiltTimber);
            JumpTo(2, WorldClock.BrightLasts);
            Assert.AreEqual(new NightNotice(NightNoticeKind.BlockedAtDim, NightWaitReason.WaitBuilt), reed.Notices.Last());
            world[new Spot(StallRect.X, StallRect.Y - 10)] = world[new Spot(StallRect.X, StallRect.Y - 10)].Walled(WallKind.Stone);
            // Plot reason (WaitBuilt) stays at one look even if mended right away at 0:10 into the Dim!
            JumpTo(2, WorldClock.BrightLasts + 10);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);

            // Clean Warning, then break between Warning and Dim -> BlockedAtDim + NightPending; boss woken during Open doesn't stop Dawn.
            JumpTo(3, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Assert.AreEqual(NightPhase.Warning, host.Night.Phase);
            Assert.AreEqual(NightPhase.Warning, reed.Guest.Night.Phase);
            world[new Spot(plot.X + 2, plot.Y)] = default; // dig floor during Warning
            JumpTo(3, WorldClock.BrightLasts);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.AreEqual(NightPhase.None, reed.Guest.Night.Phase);
            Assert.IsTrue(host.Night.NightPending);
            Assert.AreEqual(new NightNotice(NightNoticeKind.BlockedAtDim, NightWaitReason.WaitFloor), reed.Notices.Last());

            world[new Spot(plot.X + 2, plot.Y)] = new Block(BlockKind.Stone);
            JumpTo(4, WorldClock.BrightLasts);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Fighting, now, 1, 100, 0));
            JumpTo(5, 0);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.AreEqual(NightNoticeKind.Dawn, reed.Notices.Last().Kind);
        }

        [Test]
        public void StallPlotIsProtectedOnlyWhileOpenLeavingOutsideAndDawnFree([Values] bool isTheHosts)
        {
            SetupWorld();
            Pc reed = isTheHosts ? JoinedHere(1, plot.X + 2.5f) : Joined(1, plot.X + 2.5f);
            saved.Bosses.IsBeaten(Hush.Number);

            // During Warning: digging inside plot is allowed!
            JumpTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Play(0.5);
            Assert.AreEqual(NightPhase.Warning, reed.Guest.Night.Phase);
            var repairSpot = new Spot(plot.X + 1, plot.Y);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(repairSpot, reed.Body));
            Play(0.5);
            Assert.AreEqual(BlockKind.None, world[repairSpot].Kind);
            Assert.AreEqual(Refusal.None, reed.Guest.Place(3, repairSpot, BlockShape.Full, reed.Body, Array.Empty<Body>()));
            Play(0.5);
            Assert.AreEqual(BlockKind.Stone, world[repairSpot].Kind);

            // Open the Night!
            JumpTo(1, WorldClock.BrightLasts);
            Play(0.5);
            Assert.AreEqual(NightPhase.Open, reed.Guest.Night.Phase);

            Spot floorInside = new Spot(plot.X, plot.Y);
            Spot airInside = new Spot(plot.X + 4, plot.Y + 1);
            Spot topAirInside = new Spot(plot.Right, plot.Top);
            int stonesBefore = host.WhoIs(1).Bag.CountOf(ItemKind.Stone);
            int wallsBefore = host.WhoIs(1).Bag.CountOf(ItemKind.StoneWall);
            int lampsBefore = host.WhoIs(1).Bag.CountOf(ItemKind.Lamp);

            // Dig, Place, PlaceWall, BreakWall, PutObject inside plot -> StallProtected, bag & World unchanged.
            Assert.AreEqual(Refusal.StallProtected, reed.Guest.Dig(floorInside, reed.Body));
            Assert.AreEqual(Refusal.StallProtected, reed.Guest.Place(3, airInside, BlockShape.Full, reed.Body, Array.Empty<Body>()));
            Assert.AreEqual(Refusal.StallProtected, reed.Guest.PlaceWall(airInside, WallKind.BuiltStone, reed.Body));
            Assert.AreEqual(Refusal.StallProtected, reed.Guest.BreakWall(floorInside, reed.Body));
            Assert.AreEqual(Refusal.StallProtected, reed.Guest.PutObject(5, airInside, reed.Body, Array.Empty<Body>()));

            // Also verify Host enforces StallProtected over the wire when a Guest never heard NightState(Open)!
            if (!isTheHosts)
            {
                Pc rogue = Connect(9, plot.X + 2.5f);
                rogue.ToGuest = new PretendLine(999, b =>
                {
                    if (b[0] != 151)
                        rogue.Guest.Hear(b);
                });
                rogue.Guest.Join();
                Play(5);
                Assert.AreEqual(NightPhase.None, rogue.Guest.Night.Phase);
                var refused = new List<Refusal>();
                rogue.Guest.HostRefused += r => refused.Add(r);

                Assert.AreEqual(Refusal.None, rogue.Guest.Dig(floorInside, rogue.Body));
                Assert.AreEqual(Refusal.None, rogue.Guest.Place(3, airInside, BlockShape.Full, rogue.Body, Array.Empty<Body>()));
                Assert.AreEqual(Refusal.None, rogue.Guest.PlaceWall(new Spot(plot.X + 5, plot.Y + 1), WallKind.BuiltStone, rogue.Body));
                Assert.AreEqual(Refusal.None, rogue.Guest.BreakWall(floorInside, rogue.Body));
                Assert.AreEqual(Refusal.None, rogue.Guest.PutObject(5, new Spot(plot.X + 3, plot.Y + 1), rogue.Body, Array.Empty<Body>()));
                Play(0.5);

                CollectionAssert.AreEqual(Enumerable.Repeat(Refusal.StallProtected, 5), refused);
                Assert.AreEqual((50, 50, 10),
                    (host.WhoIs(9).Bag.CountOf(ItemKind.Stone), host.WhoIs(9).Bag.CountOf(ItemKind.StoneWall), host.WhoIs(9).Bag.CountOf(ItemKind.Lamp)));
                Assert.AreEqual(BlockKind.Stone, rogue.Guest.World[floorInside].Kind);
                Assert.AreEqual(BlockKind.None, rogue.Guest.World[airInside].Kind);
                host.Disconnect(9);
                pcs.Remove(rogue);
            }

            Assert.AreEqual((stonesBefore, wallsBefore, lampsBefore),
                (host.WhoIs(1).Bag.CountOf(ItemKind.Stone), host.WhoIs(1).Bag.CountOf(ItemKind.StoneWall), host.WhoIs(1).Bag.CountOf(ItemKind.Lamp)));
            Assert.AreEqual(BlockKind.Stone, world[floorInside].Kind);
            Assert.AreEqual(BlockKind.None, world[airInside].Kind);
            Assert.AreEqual(WallKind.None, world[airInside].Wall);
            Assert.IsNull(saved.Objects[airInside]);

            // One column outside the plot (X - 1 and X + 30) works normally!
            var westOut = new Spot(plot.X - 1, plot.Y + 1);
            Assert.AreEqual(Refusal.None, reed.Guest.Place(3, westOut, BlockShape.Full, reed.Body, Array.Empty<Body>()));
            Play(0.5);
            Assert.AreEqual(BlockKind.Stone, world[westOut].Kind);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(westOut, reed.Body));
            Play(0.5);
            Assert.AreEqual(BlockKind.None, world[westOut].Kind);

            // Top row inside plot (floorRow + 14) is also protected; one row above (floorRow + 15) works once backed.
            Assert.AreEqual(Refusal.StallProtected, reed.Guest.Place(3, topAirInside, BlockShape.Full, reed.Body, Array.Empty<Body>()));

            // After Dawn: inside the plot works again!
            JumpTo(2, 0);
            Play(0.5);
            Assert.AreEqual(NightPhase.None, reed.Guest.Night.Phase);
            Assert.AreEqual(Refusal.None, reed.Guest.Dig(floorInside, reed.Body));
            Play(0.5);
            Assert.AreEqual(BlockKind.None, world[floorInside].Kind);
        }

        [Test]
        public void ClockRunsAtOneTimesFromWarningThroughDawn()
        {
            SetupWorld();
            Pc reed = JoinedHere(1);
            Pc friend = Joined(2, 20.5f);
            saved.Bosses.IsBeaten(Hush.Number);

            // Before warning on Night day -> beds run 5x.
            JumpTo(1, 500);
            Assert.IsFalse(host.IsEventOrBoss);
            Assert.AreEqual(5, WorldClock.Speed(2, 2, host.IsEventOrBoss));

            // At warning -> 1x on both Host and Guest.
            JumpTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Play(0.5);
            Assert.IsTrue(host.IsEventOrBoss);
            Assert.AreEqual(1, WorldClock.Speed(2, 2, host.IsEventOrBoss));
            Assert.AreEqual(1, WorldClock.Speed(2, 2, friend.Guest.Night.Phase != NightPhase.None));

            // Also 1x at BlockedAtWarning so players get full 60s to repair!
            SetupWorld();
            JoinedHere(1);
            saved.Bosses.IsBeaten(Hush.Number);
            world[new Spot(plot.X, plot.Y)] = default;
            JumpTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Assert.IsTrue(host.IsEventOrBoss);
            Assert.AreEqual(1, WorldClock.Speed(1, 1, host.IsEventOrBoss));
            // Mend -> opens -> still 1x -> Dawn -> back to 5x!
            world[new Spot(plot.X, plot.Y)] = new Block(BlockKind.Stone);
            JumpTo(1, WorldClock.BrightLasts);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
            Assert.AreEqual(1, WorldClock.Speed(1, 1, host.IsEventOrBoss));
            JumpTo(2, 0);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.AreEqual(5, WorldClock.Speed(1, 1, host.IsEventOrBoss));
        }

        [Test]
        public void FriendJoiningInMiddleSeesStateAndRaisesPeakGoalWithoutDropping()
        {
            SetupWorld();
            Pc hostPc = JoinedHere(1);
            saved.Bosses.IsBeaten(Hush.Number);

            // Warning: late joiner sees Warning, plot, Goal 0, and NO Warning NightNotice.
            JumpTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Pc warnJoiner = Joined(2, 20.5f);
            Assert.AreEqual((NightPhase.Warning, plot, (ushort)0), (warnJoiner.Guest.Night.Phase, warnJoiner.Guest.Night.Plot, warnJoiner.Guest.Night.Goal));
            Assert.IsEmpty(warnJoiner.Notices);

            // Open with 2 players -> Goal = 30.
            JumpTo(1, WorldClock.BrightLasts);
            Play(0.5);
            Assert.AreEqual((NightPhase.Open, (ushort)30), (hostPc.Guest.Night.Phase, hostPc.Guest.Night.Goal));
            Assert.AreEqual((NightPhase.Open, (ushort)30), (warnJoiner.Guest.Night.Phase, warnJoiner.Guest.Night.Goal));

            // 3rd, 4th, 5th friends join mid-Night: Peak climbs to 40, then 50 (capped at 50), no stale Opened notice!
            Pc p3 = Joined(3, 22.5f);
            Assert.AreEqual((NightPhase.Open, plot, (ushort)40), (p3.Guest.Night.Phase, p3.Guest.Night.Plot, p3.Guest.Night.Goal));
            Assert.AreEqual(40, hostPc.Guest.Night.Goal);
            Assert.IsEmpty(p3.Notices);

            Pc p4 = Joined(4, 24.5f);
            Assert.AreEqual(50, p4.Guest.Night.Goal);
            Assert.AreEqual(50, hostPc.Guest.Night.Goal);
            Assert.IsEmpty(p4.Notices);

            Pc p5 = Joined(5, 26.5f);
            Assert.AreEqual(50, p5.Guest.Night.Goal);

            // Friends leaving never lowers Goal.
            host.Disconnect(2);
            host.Disconnect(3);
            host.Disconnect(4);
            Play(0.5);
            Assert.AreEqual(50, hostPc.Guest.Night.Goal);
            Assert.AreEqual(50, NightStateGoalFromSave());

            ushort NightStateGoalFromSave() => WorldNight.GoalFor(saved.Night.PeakPlayers);
        }

        [Test]
        public void SaveAndReopenInWarningAndInOpenAndOldVersion15File()
        {
            // 1. Save in Warning -> reopen in Warning -> Dim opens!
            SetupWorld();
            JoinedHere(1);
            saved.Bosses.IsBeaten(Hush.Number);
            JumpTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds + 10);
            Assert.AreEqual(NightPhase.Warning, host.Night.Phase);

            SavedWorld reopenedWarn = Reopen(saved, out byte[] warnFile);
            Assert.AreEqual(22, warnFile[5]);
            Assert.AreEqual(NightPhase.Warning, reopenedWarn.Night.Phase);
            AttachHostFrom(reopenedWarn);
            Pc p1 = JoinedHere(1);
            host.Tick(0.1);
            Assert.IsEmpty(p1.Notices, "reopening in Warning must not replay Warning notice");
            Pc p2 = Joined(2, 20.5f);
            Assert.AreEqual((NightPhase.Warning, plot, (ushort)0), (p2.Guest.Night.Phase, p2.Guest.Night.Plot, p2.Guest.Night.Goal));
            Assert.IsEmpty(p2.Notices);
            Assert.IsTrue(host.IsEventOrBoss);

            JumpTo(1, WorldClock.BrightLasts);
            Play(0.5);
            Assert.AreEqual((NightPhase.Open, (ushort)30), (p1.Guest.Night.Phase, p1.Guest.Night.Goal));
            Assert.AreEqual((NightPhase.Open, (ushort)30), (p2.Guest.Night.Phase, p2.Guest.Night.Goal));

            // 2. Save in Open (PeakPlayers = 2, Goal = 30) -> reopen in Open -> protected & Goal 30, then Dawn!
            SavedWorld reopenedOpen = Reopen(saved, out _);
            Assert.AreEqual((NightPhase.Open, (byte)2), (reopenedOpen.Night.Phase, reopenedOpen.Night.PeakPlayers));
            AttachHostFrom(reopenedOpen);
            p1 = JoinedHere(1, plot.X + 2.5f);
            Assert.AreEqual((NightPhase.Open, plot, (ushort)30), (p1.Guest.Night.Phase, p1.Guest.Night.Plot, p1.Guest.Night.Goal));
            Assert.IsEmpty(p1.Notices, "reopening in Open must not replay Opened notice");
            Assert.AreEqual(Refusal.StallProtected, p1.Guest.Dig(new Spot(plot.X, plot.Y), p1.Body));
            Assert.IsTrue(host.IsEventOrBoss);

            JumpTo(2, 0);
            Play(0.5);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.IsTrue(host.Night.FirstNightDone);
            Assert.AreEqual(NightNoticeKind.Dawn, p1.Notices.Single().Kind);

            // 3. Version 15 to 18 files (before NightVersion 19) open cleanly with default empty Night.
            SavedWorld fresh = Reopen(reopenedOpen, out byte[] newFile);
            for (byte oldVersion = 15; oldVersion <= 18; oldVersion++)
            {
                byte[] stripped = newFile.SkipLast(4 + 4 + fresh.Named.Pack().Length + 4 + fresh.Beds.Pack().Length + 4 + fresh.Night.Pack().Length
                    + (oldVersion < 18 ? 4 + fresh.Been.Pack().Length : 0) + (oldVersion < 17 ? 4 + fresh.Quests.Pack().Length : 0)).ToArray();
                stripped[5] = oldVersion;
                SavedWorld fromOld = new Saves(new PretendDisk(new Dictionary<string, byte[]>
                {
                    [fresh.Id.ToString("N") + ".world"] = Closed(stripped)
                })).OpenWorld(fresh.Id).It;
                Assert.AreEqual((NightPhase.None, false, false),
                    (fromOld.Night.Phase, fromOld.Night.FirstNightDone, fromOld.Night.NightPending));
            }

            // 4. Corrupted/forged NightState (151) and NightNotice (152) packets are ignored without mutating Guest state.
            NightState beforeState = p1.Guest.Night;
            p1.Guest.Hear(new byte[] { 151, 9 });
            p1.Guest.Hear(new byte[] { 152, 99, 0, 0, 0 });
            p1.Guest.Hear(new byte[] { 152, (byte)NightNoticeKind.BlockedAtDim, (byte)NightWaitReason.None, 0, 0 });
            p1.Guest.Hear(new byte[] { 152, (byte)NightNoticeKind.Warning, (byte)NightWaitReason.None, 1, 0 });
            Assert.AreEqual(beforeState, p1.Guest.Night);
            Assert.AreEqual(1, p1.Notices.Count);
        }

        [Test]
        public void WaitBossKeepsLookingUntilThreeMinutesIntoDimAndRechecksPlot()
        {
            // 1. Boss falls at 0:10 into the Dim -> opens late and still ends at Dawn.
            SetupWorld();
            Pc reed = JoinedHere(1);
            saved.Bosses.IsBeaten(Hush.Number);
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Fighting, 0, 1, 100, 0));
            JumpTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            Assert.AreEqual(new NightNotice(NightNoticeKind.BlockedAtWarning, NightWaitReason.WaitBoss), reed.Notices.Last());
            int noticesBeforeDim = reed.Notices.Count;

            JumpTo(1, WorldClock.BrightLasts); // 0:00 Dim: WaitBoss keeps looking, no notice yet!
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.AreEqual(noticesBeforeDim, reed.Notices.Count);

            JumpTo(1, WorldClock.BrightLasts + 10); // 0:10 Dim: boss falls -> opens!
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Beaten, now, 1, 0, 0));
            Step(0.05);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
            Assert.AreEqual(NightNoticeKind.Opened, reed.Notices.Last().Kind);
            JumpTo(2, 0);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.AreEqual(NightNoticeKind.Dawn, reed.Notices.Last().Kind);

            // 2. Boss falls at 2:59.9 into the Dim -> opens and still ends at Dawn.
            SetupWorld();
            reed = JoinedHere(1);
            saved.Bosses.IsBeaten(Hush.Number);
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Fighting, 0, 1, 100, 0));
            JumpTo(1, WorldClock.BrightLasts);
            JumpTo(1, WorldClock.BrightLasts + 179.85);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Beaten, now, 1, 0, 0));
            JumpTo(1, WorldClock.BrightLasts + 179.9);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
            JumpTo(2, 0);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.AreEqual(NightNoticeKind.Dawn, reed.Notices.Last().Kind);

            // 3. Boss falls at 3:00.1 into the Dim -> BlockedAtDim(WaitBoss) after 3:00, stays closed!
            SetupWorld();
            reed = JoinedHere(1);
            saved.Bosses.IsBeaten(Hush.Number);
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Fighting, 0, 1, 100, 0));
            JumpTo(1, WorldClock.BrightLasts);
            JumpTo(1, WorldClock.BrightLasts + 180.0);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.IsEmpty(reed.Notices, "no WaitBoss Dim notice before 3:00 has passed");
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Beaten, now, 1, 0, 0));
            JumpTo(1, WorldClock.BrightLasts + 180.1);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.AreEqual(new NightNotice(NightNoticeKind.BlockedAtDim, NightWaitReason.WaitBoss), reed.Notices.Single());

            // 4. Plot spoilt in the meantime is looked at again at the moment the boss falls!
            SetupWorld();
            reed = JoinedHere(1);
            saved.Bosses.IsBeaten(Hush.Number);
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Fighting, 0, 1, 100, 0));
            JumpTo(1, WorldClock.BrightLasts);
            world[new Spot(plot.X + 1, plot.Y)] = default;
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Beaten, now, 1, 0, 0));
            JumpTo(1, WorldClock.BrightLasts + 10);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            Assert.AreEqual(new NightNotice(NightNoticeKind.BlockedAtDim, NightWaitReason.WaitFloor), reed.Notices.Single());

            // 5. Two bosses fighting: first falls at 0:10 -> stays waiting; second falls at 0:20 -> opens!
            SetupWorld();
            reed = JoinedHere(1);
            saved.Bosses.IsBeaten(Hush.Number);
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Fighting, 0, 1, 100, 0));
            host.SetBoss(new BossState(Hush.Number, new Area(20, 1, 10, 10), BossPhase.Fighting, 0, 1, 100, 0));
            JumpTo(1, WorldClock.BrightLasts);
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Beaten, now, 1, 0, 0));
            JumpTo(1, WorldClock.BrightLasts + 10);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            host.SetBoss(new BossState(Hush.Number, new Area(20, 1, 10, 10), BossPhase.Beaten, now, 1, 0, 0));
            JumpTo(1, WorldClock.BrightLasts + 20);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);

            // 6. Save & reopen inside those 3 minutes -> Host decides again from the clock and the bosses.
            SetupWorld();
            JoinedHere(1);
            saved.Bosses.IsBeaten(Hush.Number);
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Fighting, 0, 1, 100, 0));
            JumpTo(1, WorldClock.BrightLasts + 60); // 1:00 Dim while WaitBoss holds it
            Assert.AreEqual(NightPhase.None, host.Night.Phase);

            SavedWorld midWait = Reopen(saved, out byte[] waitFile);
            Assert.AreEqual(22, waitFile[5]);
            AttachHostFrom(midWait);
            // Boss still fights after reopen -> keeps waiting; falls before 3:00 -> opens!
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Fighting, 0, 1, 100, 0));
            host.Tick(0.1);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            host.SetBoss(new BossState(Uncle.Number, new Area(1, 1, 10, 10), BossPhase.Beaten, 0.2, 1, 0, 0));
            JumpTo(1, WorldClock.BrightLasts + 80);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
        }

        // The stall counts by that day.
        [Test]
        public void ANightThatIsOpenHasADayOnWhichItOpened()
        {
            SetupWorld();
            JoinedHere(1);
            saved.Bosses.IsBeaten(Hush.Number);
            JumpTo(1, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            JumpTo(1, WorldClock.BrightLasts);
            byte[] packed = saved.Night.Pack();
            Assert.DoesNotThrow(() => new WorldNight().Unpack(packed));
            // After the letter, the version, one yes or no and the day of the first Night.
            const int lastDay = 1 + 1 + 1 + 8;
            Assert.AreEqual(1, BitConverter.ToInt64(packed, lastDay));
            byte[] forged = Closed(packed.Take(lastDay).Concat(BitConverter.GetBytes(-1L)).Concat(packed.Skip(lastDay + 8)).SkipLast(4).ToArray());
            Assert.Throws<InvalidDataException>(() => new WorldNight().Unpack(forged));
        }

        [Test]
        public void MeetingOldHushBeforeDimWinKeepsHasMetAndStartsFirstNightOnTheNextDay()
        {
            SetupWorld();
            JumpTo(2, WorldClock.BrightLasts + 120);
            saved.Bosses.Met(Hush.Number);
            Assert.IsTrue(saved.Bosses.HasMet(Hush.Number));
            Assert.IsTrue(saved.Bosses.IsBeaten(Hush.Number));
            Assert.IsTrue(saved.Bosses.HasMet(Hush.Number));

            SavedWorld reopened = Reopen(saved, out _);
            Assert.IsTrue(reopened.Bosses.HasMet(Hush.Number));
            AttachHostFrom(reopened);
            host.Tick(0.1);
            Assert.AreEqual(3, host.Night.FirstNightDay);
            Assert.IsTrue(reopened.Bosses.HasMet(Hush.Number));
        }

        // Until 2026-12-29 a win in the Dim put it two days on. A World that was saved with that plan keeps it.
        [Test]
        public void AFirstNightThatIsPlannedInAnOlderWorldStaysOnItsDay()
        {
            SetupWorld();
            JumpTo(0, WorldClock.BrightLasts + 100);
            saved.Bosses.IsBeaten(Hush.Number);
            typeof(WorldNight).GetProperty(nameof(WorldNight.FirstNightDay)).SetValue(saved.Night, 2L);
            AttachHostFrom(Reopen(saved, out _));
            Step(1);
            Assert.AreEqual(2, host.Night.FirstNightDay);
            JumpTo(1, 100);
            Assert.IsFalse(host.Night.WillRunTonight(saved.Clock));
            JumpTo(1, WorldClock.BrightLasts + 10);
            Assert.AreEqual(NightPhase.None, host.Night.Phase);
            JumpTo(2, 100);
            Assert.IsTrue(host.Night.WillRunTonight(saved.Clock));
            JumpTo(2, WorldClock.BrightLasts - WorldNight.WarningSeconds);
            JumpTo(2, WorldClock.BrightLasts);
            Assert.AreEqual(NightPhase.Open, host.Night.Phase);
        }

        [Test]
        public void OldFileOpenedIntoDimOpensUpToThreeMinutesAndHoldsLaterWithWarning()
        {
            // Beat Old Hush on Day 0 Bright in a Version 15 file, then reopen on Day 3 Dim at 2:59.9 vs 3:00.1.
            foreach (bool beforeThreeMinutes in new[] { true, false })
            {
                SetupWorld();
                saved.Clock.Passes(100);
                saved.Bosses.IsBeaten(Hush.Number);
                double intoDim = beforeThreeMinutes ? 179.9 : 180.1;
                saved.Clock.Passes(3 * WorldClock.DayLasts + WorldClock.BrightLasts + intoDim - saved.Clock.Time);
                byte[] file = SaveBytes(saved);
                byte[] stripped = file.SkipLast(4 + 4 + saved.Named.Pack().Length + 4 + saved.Beds.Pack().Length + 4 + saved.Night.Pack().Length + 4 + saved.Been.Pack().Length + 4 + saved.Quests.Pack().Length).ToArray();
                stripped[5] = 15;
                SavedWorld fromV15 = new Saves(new PretendDisk(new Dictionary<string, byte[]>
                {
                    [saved.Id.ToString("N") + ".world"] = Closed(stripped)
                })).OpenWorld(saved.Id).It;

                AttachHostFrom(fromV15);
                Pc reed = JoinedHere(1);
                Step(0.05);

                if (beforeThreeMinutes)
                {
                    Assert.AreEqual(NightPhase.Open, host.Night.Phase);
                    Assert.AreEqual(NightNoticeKind.Opened, reed.Notices.Single().Kind);
                }
                else
                {
                    Assert.AreEqual(NightPhase.None, host.Night.Phase);
                    Assert.IsTrue(host.Night.NightPending);
                    Assert.IsEmpty(reed.Notices, "no notice sent when Dim first look is past 3:00");

                    // Next day: Warning goes out and Dim opens!
                    JumpTo(4, WorldClock.BrightLasts - WorldNight.WarningSeconds);
                    Assert.AreEqual(NightPhase.Warning, host.Night.Phase);
                    Assert.AreEqual(NightNoticeKind.Warning, reed.Notices.Single().Kind);
                    JumpTo(4, WorldClock.BrightLasts);
                    Assert.AreEqual(NightPhase.Open, host.Night.Phase);
                    Assert.AreEqual(NightNoticeKind.Opened, reed.Notices.Last().Kind);
                }
            }
        }
    }
}
