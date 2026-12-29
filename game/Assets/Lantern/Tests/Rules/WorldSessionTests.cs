using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // A whole game as a program plays it: it only steps its WorldSession and carries bytes. Every PC has its own disk, and
    // the lines between them are slow and lose things.
    public sealed class WorldSessionTests
    {
        private const double Tick = 0.05;
        private const int Ground = 40;
        private const int Own = 1;
        private static readonly DateTime Evening = new DateTime(2027, 1, 2, 19, 0, 0, DateTimeKind.Utc);

        private sealed class Post : IPost
        {
            public Action<int, byte[]> Takes;
            public void Send(int to, byte[] message) => Takes(to, message);
        }

        private sealed class Pc
        {
            public PretendDisk Disk;
            public WorldSession Session;
            public Guid Character;
            public int Number;
            public PretendLine ToHost, ToGuest;
            /// <summary>What the line does to the bytes on their way to the Host.</summary>
            public Func<byte[], byte[]> Spoils = bytes => bytes;
            /// <summary>Which kinds of message from the Host are still on the way, and those that were kept so.</summary>
            public Func<byte, bool> KeepsBack;
            public readonly List<byte[]> KeptBack = new List<byte[]>();
        }

        private readonly List<Pc> guests = new List<Pc>();
        private Pc host;
        private Guid world;
        private double now;

        // The World maker's lamp, at which whoever never touched one comes in.
        private const int FirstLampAt = 60;

        // The numbers of two messages, as they are sent.
        private const byte ChunkMessage = 66, VisitSavedMessage = 73;

        [SetUp]
        public void AHostWithAWorldAndACharacterOnItsDisk()
        {
            guests.Clear();
            now = 100;
            host = NewPc("Wick", Own);
            var saves = new Saves(host.Disk);
            SavedWorld made = Harbour();
            saves.Save(made, Utc);
            saves.Close(made);
            world = made.Id;
            host.Session = Session(host);
        }

        private DateTime Utc => Evening.AddSeconds(now);

        private static SavedWorld Harbour()
        {
            var ground = new World(160, 96) { SkyFrom = 60 };
            for (int y = 0; y < Ground; y++)
                for (int x = 0; x < ground.Width; x++)
                    ground[new Spot(x, y)] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            var made = new SavedWorld(Guid.NewGuid(), "Old Harbour", ground);
            made.Objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(FirstLampAt, Ground)));
            return made;
        }

        private Pc NewPc(string name, int number)
        {
            var pc = new Pc { Disk = new PretendDisk(), Number = number, Character = Guid.NewGuid() };
            var saves = new Saves(pc.Disk);
            var character = new SavedCharacter(pc.Character, name, Bag.ToStartWith());
            saves.Save(character, Utc);
            saves.Close(character);
            return pc;
        }

        private WorldSession Session(Pc pc)
        {
            var post = new Post
            {
                Takes = (to, bytes) =>
                {
                    if (pc == host)
                        guests.FirstOrDefault(guest => guest.Number == to)?.ToGuest?.Send(now, bytes);
                    else
                    {
                        Assert.AreEqual(WorldSession.TheHost, to);
                        pc.ToHost?.Send(now, pc.Spoils(bytes));
                    }
                }
            };
            return new WorldSession(new Saves(pc.Disk), post, 0.8f, 0.8f);
        }

        private Pc NewGuest(string name = "Reed", int number = 2)
        {
            Pc pc = NewPc(name, number);
            pc.Session = Session(pc);
            return pc;
        }

        private void PlayATick(double seconds = Tick)
        {
            now += seconds;
            foreach (Pc pc in guests.ToArray())
            {
                pc.ToHost?.Deliver(now);
                pc.ToGuest?.Deliver(now);
            }
            host.Session.Step(now, Utc);
            foreach (Pc pc in guests.ToArray())
                pc.Session.Step(now, Utc);
            // Another thread writes the files: give it time.
            if (host.Session.IsSaving || guests.Any(pc => pc.Session.IsSaving))
                Thread.Sleep(1);
        }

        private void Play(double seconds)
        {
            for (double end = now + seconds; now < end - 1e-9;)
                PlayATick();
        }

        private void PlayUntil(Func<bool> done, double atMost, string what)
        {
            for (double end = now + atMost; !done() && now < end;)
                PlayATick();
            Assert.IsTrue(done(), what);
        }

        private void OpensTheWorld()
        {
            host.Session.Open(world, host.Character, Own);
            PlayUntil(() => host.Session.State == WorldSessionState.Playing && !host.Session.IsSaving, 5, "the Host plays");
        }

        // What the game program does: the line comes up, and each side hears of it.
        private void OpensALine(Pc pc)
        {
            if (!guests.Contains(pc))
                guests.Add(pc);
            pc.ToHost = new PretendLine(pc.Number * 10, bytes => host.Session.Heard(pc.Number, bytes));
            pc.ToGuest = new PretendLine(pc.Number * 10 + 5, bytes =>
            {
                if (pc.KeepsBack != null && pc.KeepsBack(bytes[0]))
                    pc.KeptBack.Add(bytes);
                else
                    pc.Session.Heard(WorldSession.TheHost, bytes);
            });
            Assert.IsTrue(host.Session.Connected(pc.Number));
            pc.Session.LineIsUp();
        }

        private void Joins(Pc pc)
        {
            Guid before = OnDisk(pc).Visit;
            pc.Session.Join(pc.Character);
            Assert.AreEqual(WorldSessionState.Connecting, pc.Session.State);
            OpensALine(pc);
            PlayUntil(() => pc.Session.State == WorldSessionState.Playing, 5, "they stand in the World within 5 seconds");
            host.Session.Host.See(pc.Number, pc.Session.StartsAt.Value);
            // Their own file may be written from now on.
            PlayUntil(() => !pc.Session.IsSaving && !host.Session.IsSaving && OnDisk(pc).Visit != before, 5,
                "their character is saved");
        }

        private void Leaves(Pc pc)
        {
            Assert.IsTrue(pc.Session.Leave());
            pc.ToHost.Cut();
            pc.ToGuest.Cut();
            guests.Remove(pc);
            host.Session.Disconnected(pc.Number);
            Play(0.5);
        }

        private void HostCloses()
        {
            foreach (Pc pc in guests.ToArray())
            {
                pc.Session.Lost(hostSaidGoodbye: true);
                pc.ToHost.Cut();
                pc.ToGuest.Cut();
                guests.Remove(pc);
            }
            Assert.IsTrue(host.Session.Leave(), host.Session.SaveWrong?.ToString());
        }

        private static List<(ItemKind, int)> Holds(Bag bag) =>
            Enumerable.Range(0, Bag.Places).Where(place => bag[place].Count > 0).Select(place => (bag[place].Kind, bag[place].Count)).ToList();

        // Digs the ground at their feet and takes what comes of it.
        private Spot DigsAndTakes(Pc pc, int along)
        {
            Body body = pc.Session.StartsAt.Value;
            var spot = new Spot((int)Math.Floor(body.X) + along, Ground - 1);
            int before = Holds(pc.Session.Character.Bag).Sum(one => one.Item2);
            Assert.AreEqual(Refusal.None, pc.Session.Me.Dig(spot, body));
            PlayUntil(() => pc.Session.Me.Loose.Count > 0, 3, "something drops");
            foreach (int id in pc.Session.Me.Loose.Keys.ToArray())
                pc.Session.Me.PickUp(id, body);
            PlayUntil(() => Holds(pc.Session.Character.Bag).Sum(one => one.Item2) > before, 3, "it is in the bag");
            return spot;
        }

        private SavedCharacter OnDisk(Pc pc) => new Saves(new PretendDisk(pc.Disk.Files)).OpenCharacter(pc.Character).It;

        private SavedWorld WorldOnDisk() => new Saves(new PretendDisk(host.Disk.Files)).OpenWorld(world).It;

        [Test]
        public void NobodyWonTheSessionSavesTheConversionWithoutWaitingFiveMinutes()
        {
            var saves = new Saves(host.Disk);
            SavedWorld saved = saves.OpenWorld(world).It;
            var plan = new WorldPlan
            {
                Start = new Spot(FirstLampAt + 4, Ground), Surface = new int[160], LayerBorder = new int[160],
                Belfry = new Area(1, 1, 3, 3)
            };
            var whole = new Area(96, Ground - 2, 20, 12);
            plan.Reserved.Add(whole);
            plan.Finds.Add(new Find(FindKind.Lamp, new Spot(FirstLampAt, Ground)));
            foreach (int column in new[] { 6, 13 })
                plan.Finds.Add(new Find(FindKind.Hook, new Spot(whole.X + column, Ground + 5)));
            var room = new NobodyHouse(whole);
            for (int x = whole.X; x <= whole.Right; x++)
                for (int y = whole.Y; y <= whole.Top; y++)
                {
                    var at = new Spot(x, y);
                    if (!room.Inside.Contains(at) && !room.Gaps.Any(gap => gap.Contains(at)))
                        saved.World[at] = new Block(BlockKind.Frame);
                }
            typeof(SavedWorld).GetProperty(nameof(SavedWorld.Plan)).SetValue(saved, plan);
            saves.Save(saved, Utc);
            saves.Close(saved);
            OpensTheWorld();
            // Only now: whatever opening it changes is in its first save anyway.
            Assert.IsFalse(WorldOnDisk().Bosses.WasBeaten(NobodyHome.Number));
            host.Session.Saved.Bosses.IsBeaten(NobodyHome.Number);
            Play(1);
            PlayUntil(() => !host.Session.IsSaving, 5, "the finished house is saved");
            SavedWorld disk = WorldOnDisk();
            Assert.IsTrue(disk.Bosses.WasBeaten(NobodyHome.Number));
            Assert.IsFalse(disk.Bosses.IsStillToLeave(NobodyHome.Number));
            Assert.AreEqual(ObjectKind.Door, disk.Objects[new Spot(97, Ground)].Kind);
        }

        private void OpensWithCrumb()
        {
            var saves = new Saves(host.Disk);
            SavedWorld saved = saves.OpenWorld(world).It;
            var start = new Spot(FirstLampAt + 4, Ground);
            var plan = new WorldPlan
            {
                Start = start, Surface = new int[160], LayerBorder = new int[160], Belfry = new Area(1, 1, 3, 3)
            };
            plan.Finds.Add(new Find(FindKind.Crumb, start));
            plan.Finds.Add(new Find(FindKind.Lamp, new Spot(FirstLampAt, Ground)));
            typeof(SavedWorld).GetProperty(nameof(SavedWorld.Plan)).SetValue(saved, plan);
            typeof(WorldResidents).GetMethod("Set", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(saved.Residents, new object[] { new ResidentState(ResidentKind.Crumb, ResidentAct.Waiting,
                    new Spot(FirstLampAt + 1, Ground)) });
            saves.Save(saved, Utc);
            saves.Close(saved);
            OpensTheWorld();
        }

        [Test]
        public void CrumbReturnTheSessionSavesTheFallAndTheNextBrightWithoutWaitingFiveMinutes()
        {
            OpensWithCrumb();
            Assert.IsTrue(host.Session.Host.ResidentFalls(ResidentKind.Crumb));
            PlayATick();
            PlayUntil(() => !host.Session.IsSaving, 5, "the fall is saved");
            Assert.AreEqual(ResidentAct.Fallen, WorldOnDisk().Residents.Crumb.Value.Act);
            host.Session.Saved.Clock.Passes(WorldClock.DayLasts);
            PlayATick();
            PlayUntil(() => !host.Session.IsSaving, 5, "the return is saved");
            ResidentState baker = WorldOnDisk().Residents.Crumb.Value;
            Assert.AreEqual((ResidentAct.Waiting, new Spot(FirstLampAt + 1, Ground)), (baker.Act, baker.Feet));
        }

        private (Spot Bed, Body Body) OpensAtABed()
        {
            var bed = new Spot(FirstLampAt + 1, Ground);
            var saves = new Saves(host.Disk);
            SavedWorld saved = saves.OpenWorld(world).It;
            saved.Objects.Put(new WorldObject(ObjectKind.Bed, bed));
            saves.Save(saved, Utc);
            saves.Close(saved);
            OpensTheWorld();
            var body = new Body(bed.X + 1, Ground + 0.4f, 0.8f, 0.8f);
            host.Session.Host.See(Own, body);
            return (bed, body);
        }

        [Test]
        public void OwnBedOfAGameThatIsOverSavesNothingInTheNext()
        {
            (_, Body body) = OpensAtABed();
            WorldGuest old = host.Session.Me;
            HostCloses();
            OpensTheWorld();
            int before = host.Disk.Steps.Count;
            Assert.IsTrue(old.Rest(body));
            Play(0.5);
            Assert.AreEqual(before, host.Disk.Steps.Count);
            Assert.IsNull(WorldOnDisk().Beds.Of(host.Character));
        }

        [Test]
        public void OwnBedIsOnTheDiskSoonButNotInTheMiddleOfAFight([Values] bool inAFight)
        {
            (Spot bed, Body body) = OpensAtABed();
            WorldHost here = host.Session.Host;
            if (inAFight)
                here.SetBoss(WakesBesideCrumb());
            Assert.IsTrue(host.Session.Me.Rest(body));
            Play(0.5);
            if (inAFight)
            {
                Assert.IsNull(WorldOnDisk().Beds.Of(host.Character));
                here.SetBoss(WakesBesideCrumb().In(BossPhase.Lost, now));
                PlayATick();
            }
            PlayUntil(() => !host.Session.IsSaving, 5, "it is saved");
            Assert.AreEqual(bed, WorldOnDisk().Beds.Of(host.Character));
            HostCloses();
            OpensTheWorld();
            Assert.AreEqual(bed, host.Session.Saved.Beds.Of(host.Character));
        }

        [Test]
        public void LatchkeyChangesNothingForWhoeverComesIn([Values] bool isTheHost)
        {
            Pc who = isTheHost ? host : NewGuest();
            var saves = new Saves(who.Disk);
            SavedCharacter character = saves.OpenCharacter(who.Character).It;
            character.Bag.Put(20, new Stack(ItemKind.Latchkey, 1));
            Assert.IsTrue(character.Bag.Wear(20, ItemKind.Latchkey));
            saves.Save(character, Utc);
            saves.Close(character);
            (Spot bed, Body body) = OpensAtABed();
            if (!isTheHost)
                Joins(who);
            host.Session.Host.See(who.Number, body);
            Assert.IsTrue(who.Session.Me.Rest(body));
            Play(0.5);
            host.Session.Host.See(who.Number, new Body(FirstLampAt + 0.5f, Ground + 0.4f, 0.8f, 0.8f));
            Play(0.5);
            Assert.AreEqual(bed, host.Session.Saved.Beds.Of(who.Character));
            if (isTheHost)
            {
                HostCloses();
                OpensTheWorld();
            }
            else
            {
                Leaves(who);
                Joins(who);
            }
            Assert.IsTrue(host.Session.Host.WhoIs(who.Number).Bag.IsWearing(ItemKind.Latchkey));
            Assert.AreEqual(FirstLampAt + 1.5f, who.Session.StartsAt.Value.X);
        }

        private BossState WakesBesideCrumb() =>
            new BossState(7, new Area(FirstLampAt, Ground, 6, 3), BossPhase.Fighting, now, 1, 500, 0);

        [Test]
        public void CrumbReturnSavesOnceAfterTheLastFight([Values] bool fallsBeforeWake)
        {
            OpensWithCrumb();
            WorldHost here = host.Session.Host;
            int before = host.Disk.Steps.Count;
            if (fallsBeforeWake)
                Assert.IsTrue(here.ResidentFalls(ResidentKind.Crumb));
            BossState first = WakesBesideCrumb();
            here.SetBoss(first);
            Play(0.5);
            Assert.IsFalse(host.Session.IsSaving);
            Assert.AreEqual(before, host.Disk.Steps.Count, "even a trip to the same Spot waits");
            var second = new BossState(8, new Area(10, 60, 20, 10), BossPhase.Fighting, now, 1, 500, 0);
            here.SetBoss(second);
            if (!fallsBeforeWake)
                Assert.IsTrue(here.ResidentFalls(ResidentKind.Crumb));
            here.SetBoss(first.In(BossPhase.Lost, now));
            Play(0.5);
            Assert.AreEqual(before, host.Disk.Steps.Count, "one fight is still going");
            Assert.AreEqual(ResidentAct.Waiting, WorldOnDisk().Residents.Crumb.Value.Act);
            here.SetBoss(second.In(BossPhase.Beaten, now));
            PlayATick();
            Assert.IsTrue(host.Session.IsSaving, "first safe step");
            PlayUntil(() => !host.Session.IsSaving, 5, "the changes are saved together");
            Play(0.5);
            Assert.AreEqual(ResidentAct.Fallen, WorldOnDisk().Residents.Crumb.Value.Act);
            Assert.AreEqual(1, host.Disk.Steps.Skip(before).Count(s => s.StartsWith("write ") && s.EndsWith(".world.new")));
        }

        [Test]
        public void CrumbReturnDoesNotQueueBehindASaveThatEndsDuringAFight([Values] bool timerAlsoDue)
        {
            OpensWithCrumb();
            host.Session.Save();
            PlayATick();
            Assert.IsTrue(host.Session.IsSaving);
            WorldHost here = host.Session.Host;
            Assert.IsTrue(here.ResidentFalls(ResidentKind.Crumb));
            PlayATick(timerAlsoDue ? WorldSession.SavesEvery : Tick);
            BossState fight = WakesBesideCrumb();
            here.SetBoss(fight);
            PlayUntil(() => !host.Session.IsSaving, 5, "the earlier snapshot finishes");
            Play(0.5);
            Assert.AreEqual(ResidentAct.Waiting, WorldOnDisk().Residents.Crumb.Value.Act);
            here.SetBoss(fight.In(BossPhase.Lost, now));
            PlayATick();
            PlayUntil(() => !host.Session.IsSaving, 5, "the deferred fall is saved");
            Assert.AreEqual(ResidentAct.Fallen, WorldOnDisk().Residents.Crumb.Value.Act);
        }

        [Test]
        public void CrumbReturnAnOldHostCannotSaveTheNextGame([Values] bool afterReopening)
        {
            OpensWithCrumb();
            WorldHost old = host.Session.Host;
            old.SetBoss(WakesBesideCrumb());
            HostCloses();
            if (!afterReopening)
                Assert.IsTrue(old.ResidentFalls(ResidentKind.Crumb));
            OpensTheWorld();
            int before = host.Disk.Steps.Count;
            if (afterReopening)
                Assert.IsTrue(old.ResidentFalls(ResidentKind.Crumb));
            Play(0.5);
            Assert.IsFalse(host.Session.IsSaving);
            Assert.AreEqual(before, host.Disk.Steps.Count, "no old requests or subscriptions");
            Assert.AreEqual(ResidentAct.Waiting, WorldOnDisk().Residents.Crumb.Value.Act);
        }

        [Test]
        public void AWholeEveningOfTwo()
        {
            OpensTheWorld();
            Assert.IsTrue(host.Session.IsHost);
            Assert.AreEqual(Ground, host.Session.StartsAt.Value.Y - 0.4f, 0.01f, "they stand on the ground");
            // Nobody joins under the Host's own number, no line of a Guest's can end their game, and one game is one game.
            Assert.IsFalse(host.Session.Connected(Own));
            host.Session.Lost(hostSaidGoodbye: false);
            Assert.AreEqual(WorldSessionState.Playing, host.Session.State);
            Assert.Throws<InvalidOperationException>(() => host.Session.Join(host.Character));
            Pc reed = NewGuest();
            Joins(reed);
            Assert.IsFalse(reed.Session.IsHost);
            CollectionAssert.AreEquivalent(new[] { Own, 2 }, host.Session.Here);
            CollectionAssert.AreEquivalent(new[] { Own, 2 }, reed.Session.Here);
            Assert.AreEqual("Reed", host.Session.NameOf(2));
            Assert.AreEqual(Ground, reed.Session.StartsAt.Value.Y - 0.4f, 0.01f);

            Spot theirs = DigsAndTakes(reed, 1), mine = DigsAndTakes(host, 2);
            var reedsBag = Holds(reed.Session.Character.Bag);
            var wicksBag = Holds(host.Session.Character.Bag);
            CollectionAssert.AreNotEqual(Holds(Bag.ToStartWith()), reedsBag);
            Leaves(reed);
            CollectionAssert.AreEqual(new[] { Own }, host.Session.Here);
            Assert.AreEqual(WorldSessionState.Over, reed.Session.State);
            Assert.AreEqual(WorldSessionEnd.Left, reed.Session.End);
            CollectionAssert.AreEqual(reedsBag, Holds(OnDisk(reed).Bag), "their file has it");

            Joins(reed);
            CollectionAssert.AreEqual(reedsBag, Holds(reed.Session.Character.Bag));
            Assert.AreEqual(BlockKind.None, reed.Session.Me.World[theirs].Kind);
            Assert.AreEqual(BlockKind.None, reed.Session.Me.World[mine].Kind);

            HostCloses();
            Assert.AreEqual(WorldSessionState.Over, host.Session.State);
            Assert.AreEqual(WorldSessionEnd.HostLeft, reed.Session.End);

            OpensTheWorld();
            CollectionAssert.AreEqual(wicksBag, Holds(host.Session.Character.Bag));
            Assert.AreEqual(BlockKind.None, host.Session.Saved.World[theirs].Kind);
            Assert.AreEqual(BlockKind.None, host.Session.Saved.World[mine].Kind);
            Joins(reed);
            CollectionAssert.AreEqual(reedsBag, Holds(reed.Session.Character.Bag));
            CollectionAssert.AreEqual(reedsBag, Holds(host.Session.Host.WhoIs(2).Bag));
            Assert.AreEqual(BlockKind.None, reed.Session.Me.World[theirs].Kind);
        }

        [Test]
        public void TheyStandByTheirLastLampElseByTheWorldsFirst([Values("stands", "dug away", "filled")] string last,
            [Values] bool isTheHost)
        {
            Pc reed = NewGuest();
            Guid whose = isTheHost ? host.Character : reed.Character;
            var saves = new Saves(host.Disk);
            SavedWorld saved = saves.OpenWorld(world).It;
            var spot = new Spot(120, Ground);
            var lamp = new WorldObject(ItemKind.Lamp, spot);
            // One that has been dug away is only remembered.
            if (last != "dug away")
                saved.Objects.Put(lamp);
            Assert.IsTrue(saved.Lamps.Touch(whose, saved.World, lamp));
            if (last == "filled")
                for (int x = spot.X - 4; x <= spot.X + 4; x++)
                    for (int y = Ground; y < Ground + 4; y++)
                        saved.World[new Spot(x, y)] = new Block(BlockKind.Stone);
            saves.Save(saved, Utc);
            saves.Close(saved);

            OpensTheWorld();
            Pc pc = host;
            if (!isTheHost)
            {
                Joins(reed);
                pc = reed;
            }
            Assert.AreEqual(last == "stands" ? 120 : FirstLampAt, pc.Session.StartsAt.Value.X, 2);
            Assert.AreEqual(Ground, pc.Session.StartsAt.Value.Y - 0.4f, 0.01f);
        }

        [Test]
        public void AGuestIsHeldUntilTheGroundUnderThemIsThere()
        {
            OpensTheWorld();
            Pc reed = NewGuest();
            reed.KeepsBack = kind => kind == ChunkMessage;
            reed.Session.Join(reed.Character);
            OpensALine(reed);
            Assert.AreEqual(WorldSessionState.Joining, reed.Session.State);
            Play(2);
            Assert.AreEqual(WorldSessionState.Loading, reed.Session.State);
            Assert.IsNotNull(reed.Session.StartsAt, "they know already where they will stand");

            foreach (byte[] chunk in reed.KeptBack)
                reed.Session.Heard(WorldSession.TheHost, chunk);
            Assert.AreEqual(WorldSessionState.Playing, reed.Session.State);
            Assert.IsTrue(reed.Session.Me.Ground.Has(reed.Session.StartsAt.Value));
        }

        [Test]
        public void AGuestWhoLeavesWhileTheGroundStillComesHarmsNothing()
        {
            OpensTheWorld();
            Pc reed = NewGuest();
            // Neither the ground nor the word that the visit is on the Host's disk has come.
            reed.KeepsBack = kind => kind == ChunkMessage || kind == VisitSavedMessage;
            reed.Session.Join(reed.Character);
            OpensALine(reed);
            PlayUntil(() => reed.Session.State == WorldSessionState.Loading, 5, "let in");
            byte[] before = reed.Disk.Files.Single(file => file.Key.EndsWith(".character")).Value;
            Leaves(reed);
            Play(2);
            Assert.AreEqual(WorldSessionState.Playing, host.Session.State);
            CollectionAssert.AreEqual(new[] { Own }, host.Session.Here);
            CollectionAssert.AreEqual(before, reed.Disk.Files.Single(file => file.Key.EndsWith(".character")).Value,
                "the Host may not have saved the visit, so their file stays");
            var kept = reed.KeepsBack;
            reed.KeepsBack = null;
            Joins(reed);
            CollectionAssert.AreEqual(Holds(Bag.ToStartWith()), Holds(reed.Session.Character.Bag));

            // The next game begins over: what the Host had of the last visit says nothing about this one.
            Leaves(reed);
            byte[] after = reed.Disk.Files.Single(file => file.Key.EndsWith(".character")).Value;
            reed.KeepsBack = kept;
            reed.Session.Join(reed.Character);
            OpensALine(reed);
            PlayUntil(() => reed.Session.State == WorldSessionState.Loading, 5, "let in again");
            Leaves(reed);
            Assert.IsNull(reed.Session.SaveWrong, "nothing was even tried");
            CollectionAssert.AreEqual(after, reed.Disk.Files.Single(file => file.Key.EndsWith(".character")).Value);
        }

        [Test]
        public void TheHostVanishesInTheMiddleOfSaving()
        {
            OpensTheWorld();
            Pc reed = NewGuest();
            Joins(reed);
            Spot dug = DigsAndTakes(reed, 1);
            var bag = Holds(reed.Session.Character.Bag);
            int from = host.Disk.AfterPowerCut.Count;
            host.Session.Save();
            PlayUntil(() => !host.Session.IsSaving, 5, "saved");
            List<Dictionary<string, byte[]>> moments = host.Disk.AfterPowerCut.Skip(from).ToList();
            Assert.Greater(moments.Count, 3);

            reed.Session.Lost(hostSaidGoodbye: false);
            Assert.AreEqual(WorldSessionEnd.LineLost, reed.Session.End);
            guests.Remove(reed);
            var kept = new Dictionary<string, byte[]>(reed.Disk.Files);
            foreach (Dictionary<string, byte[]> moment in moments.Where((one, at) => at % 3 == 0 || at == moments.Count - 1))
            {
                // The PC starts again with what was on its disk then, and the two meet again.
                host.Disk = new PretendDisk(moment);
                host.Session = Session(host);
                reed.Disk = new PretendDisk(kept);
                reed.Session = Session(reed);
                OpensTheWorld();
                Joins(reed);
                bool hasTheDig = host.Session.Saved.World[dug].Kind == BlockKind.None;
                // Bags and Blocks are of one moment: what the Guest saved later does not count here.
                CollectionAssert.AreEqual(hasTheDig ? bag : Holds(Bag.ToStartWith()), Holds(reed.Session.Character.Bag));
                HostCloses();
            }
        }

        [Test]
        public void TheSameCharacterDoesNotComeInTwice()
        {
            OpensTheWorld();
            Pc reed = NewGuest();
            Joins(reed);
            Pc copy = NewGuest("Reed", 3);
            copy.Disk = new PretendDisk(reed.Disk.Files);
            copy.Character = reed.Character;
            copy.Session = Session(copy);
            copy.Session.Join(copy.Character);
            OpensALine(copy);
            PlayUntil(() => copy.Session.State == WorldSessionState.Over, 5, "turned away");
            Assert.AreEqual((WorldSessionEnd.Refused, JoinRefusal.AlreadyHere), (copy.Session.End, copy.Session.Refused));
            CollectionAssert.AreEquivalent(new[] { Own, 2 }, host.Session.Here);
            Assert.AreEqual(WorldSessionState.Playing, reed.Session.State);
        }

        [Test]
        public void AnotherVersionIsTurnedAwayWithTheReason()
        {
            OpensTheWorld();
            Pc reed = NewGuest();
            // Their Hello says that they are older.
            reed.Spoils = bytes =>
            {
                var older = (byte[])bytes.Clone();
                older[1]--;
                return older;
            };
            reed.Session.Join(reed.Character);
            OpensALine(reed);
            PlayUntil(() => reed.Session.State == WorldSessionState.Over, 5, "turned away");
            Assert.AreEqual((WorldSessionEnd.Refused, JoinRefusal.OtherVersion), (reed.Session.End, reed.Session.Refused));
            // Their character is theirs again.
            Assert.DoesNotThrow(() => new Saves(reed.Disk.OtherProgram()).OpenCharacter(reed.Character));
        }

        [Test]
        public void ADamagedWorldIsNotOpenedAndSaysWhy()
        {
            foreach (string name in host.Disk.Files.Keys.Where(name => name.Contains(".world") && !name.EndsWith(".lock")).ToArray())
                host.Disk.Files[name] = new byte[] { 1, 2, 3 };
            host.Session.Open(world, host.Character, Own);
            Assert.AreEqual((WorldSessionState.Over, WorldSessionEnd.CannotOpen), (host.Session.State, host.Session.End));
            Assert.AreEqual(SaveRefusal.Damaged, host.Session.SaveRefused);
            // Nothing stays locked.
            Assert.DoesNotThrow(() => new Saves(host.Disk.OtherProgram()).OpenCharacter(host.Character));
        }

        [Test]
        public void ADamagedLastSaveIsToldAndTheOneBeforeItIsPlayed()
        {
            OpensTheWorld();
            host.Session.Save();
            PlayUntil(() => !host.Session.IsSaving, 5, "saved");
            HostCloses();
            string main = host.Disk.Files.Keys.Single(name => name.EndsWith(".world"));
            host.Disk.Files[main] = new byte[] { 1, 2, 3 };
            OpensTheWorld();
            Assert.AreEqual(OpenedAs.OlderCopy, host.Session.WorldOpenedAs);
            Assert.AreEqual(OpenedAs.Fine, host.Session.CharacterOpenedAs);
        }

        [Test]
        public void ADamagedCharacterDoesNotJoinAndSaysWhy()
        {
            Pc reed = NewGuest();
            foreach (string name in reed.Disk.Files.Keys.Where(name => !name.EndsWith(".lock")).ToArray())
                reed.Disk.Files[name] = new byte[] { 1, 2, 3 };
            reed.Session.Join(reed.Character);
            Assert.AreEqual((WorldSessionState.Over, WorldSessionEnd.CannotOpen), (reed.Session.State, reed.Session.End));
            Assert.AreEqual(SaveRefusal.Damaged, reed.Session.SaveRefused);
        }

        [Test]
        public void WhatAnotherCopyOfTheGameHasOpenIsNotOpenedUntilItIsLetGo()
        {
            OpensTheWorld();
            var second = new WorldSession(new Saves(host.Disk.OtherProgram()), new Post(), 0.8f, 0.8f);
            second.Open(world, host.Character, Own);
            Assert.AreEqual((WorldSessionEnd.CannotOpen, (SaveRefusal?)SaveRefusal.OpenElsewhere), (second.End, second.SaveRefused));
            HostCloses();
            second.Open(world, host.Character, Own);
            second.Step(now, Utc);
            Assert.AreEqual(WorldSessionState.Playing, second.State);
            Assert.IsNull(second.SaveRefused);
        }

        [Test]
        public void ShelfTakeSurvivesALostAnswerAndANewSession()
        {
            OpensTheWorld();
            var at = new Spot(FirstLampAt + 2, Ground);
            host.Session.Saved.Objects.Put(new WorldObject(ItemKind.BrewingShelf, at));
            Bag bag = host.Session.Character.Bag;
            bag.Add(new Stack(ItemKind.Glass, 2));
            bag.Add(new Stack(ItemKind.Lampcap, 2));
            bag.Add(new Stack(ItemKind.Glowbud, 1));
            Assert.AreEqual(Refusal.None, host.Session.Host.StartsBatch(Own, at, Recipe.All.Single(recipe => recipe.IsBatch).Number));
            Play(61);
            Pc reed = NewGuest();
            Joins(reed);
            WorldGuest before = reed.Session.Me;
            int original = reed.Session.Character.Bag.CountOf(ItemKind.RestPotion);
            Assert.AreEqual(2, before.Objects[at].Shelf.Waiting.Count);
            reed.ToGuest.StandStillUntil(now + 10);
            before.TakeBottles(at, reed.Session.StartsAt.Value);
            Play(0.5);
            Assert.IsTrue(before.ShelfPending);
            Assert.IsTrue(host.Session.Saved.Objects[at].Shelf.IsEmpty);
            reed.ToGuest.Cut();
            reed.ToHost.Cut();
            reed.Session.Lost(hostSaidGoodbye: false);
            Assert.IsFalse(before.ShelfPending);
            host.Session.Disconnected(reed.Number);
            guests.Remove(reed);
            HostCloses();
            OpensTheWorld();
            Joins(reed);
            Assert.IsFalse(reed.Session.Me.ShelfPending);
            Assert.IsTrue(reed.Session.Me.Objects[at].Shelf.IsEmpty);
            Assert.AreEqual(original + 2, reed.Session.Character.Bag.CountOf(ItemKind.RestPotion));
            Assert.IsFalse(reed.ToHost.Sent.Any(b => b[0] == 208));
        }

        [Test]
        public void TheLineIsLostAndTheyComeBack()
        {
            OpensTheWorld();
            Pc reed = NewGuest();
            Joins(reed);
            Spot dug = DigsAndTakes(reed, 1);
            var bag = Holds(reed.Session.Character.Bag);
            reed.ToHost.Cut();
            reed.ToGuest.Cut();
            reed.Session.Lost(hostSaidGoodbye: false);
            host.Session.Disconnected(2);
            Assert.AreEqual((WorldSessionState.Over, WorldSessionEnd.LineLost), (reed.Session.State, reed.Session.End));
            Play(1);
            Joins(reed);
            Assert.AreEqual(WorldSessionEnd.None, reed.Session.End);
            CollectionAssert.AreEqual(bag, Holds(reed.Session.Character.Bag));
            Assert.AreEqual(BlockKind.None, reed.Session.Me.World[dug].Kind);
        }

        [Test]
        public void ANewWorldIsOnTheDiskAtOnce()
        {
            SavedWorld made = Harbour();
            host.Session.OpenNew(made, host.Character, Own);
            world = made.Id;
            PlayUntil(() => host.Session.State == WorldSessionState.Playing, 1, "playing");
            Assert.AreEqual("Old Harbour", WorldOnDisk().Name);
            Assert.AreSame(made, host.Session.Saved);
        }

        [Test]
        public void ItSavesEveryFiveMinutesAndSaysSo()
        {
            OpensTheWorld();
            int Writes() => host.Disk.Steps.Count(step => step.StartsWith("write") && step.Contains(".world"));
            int before = Writes();
            for (int second = 0; second < 295; second++)
                PlayATick(1);
            Assert.AreEqual(before, Writes());
            bool wasSaving = false;
            PlayUntil(() => (wasSaving |= host.Session.IsSaving) && !host.Session.IsSaving, 10, "it saves");
            Assert.Greater(Writes(), before);
        }

        [Test]
        public void AGuestsCharacterIsSavedEveryFiveMinutesToo()
        {
            OpensTheWorld();
            Pc reed = NewGuest();
            Joins(reed);
            long played = OnDisk(reed).SecondsPlayed;
            for (int second = 0; second < 320; second++)
                PlayATick(1);
            PlayUntil(() => !reed.Session.IsSaving, 5, "saved");
            Assert.GreaterOrEqual(OnDisk(reed).SecondsPlayed, played + 250);
        }

        [Test]
        public void TheWorldIsSavedWhenAGuestGoes()
        {
            OpensTheWorld();
            Pc reed = NewGuest();
            Joins(reed);
            Spot dug = DigsAndTakes(reed, 1);
            Leaves(reed);
            PlayUntil(() => !host.Session.IsSaving, 5, "saved");
            Assert.AreEqual(BlockKind.None, WorldOnDisk().World[dug].Kind);
        }

        [Test]
        public void WhatIsInTheAirIsInTheFile([Values] bool isLeaving)
        {
            OpensTheWorld();
            World blocks = host.Session.Saved.World;
            Spot held = new Spot(70, Ground + 39), loose = new Spot(70, Ground + 40);
            blocks[loose] = new Block(BlockKind.Rubble);
            host.Session.Host.Changed(held);
            // The dust is over and it has left, but it is not down yet.
            Play(0.7);
            Assert.AreNotEqual(BlockKind.Rubble, blocks[loose].Kind);
            if (isLeaving)
                HostCloses();
            else
            {
                host.Session.Save();
                PlayUntil(() => !host.Session.IsSaving, 5, "saved");
            }
            Assert.AreEqual(BlockKind.Rubble, WorldOnDisk().World[new Spot(70, Ground)].Kind);
        }

        [Test]
        public void ANewWorldThatCannotBeWrittenSaysSo()
        {
            host.Session.OpenNew(Harbour(), host.Character, Own);
            host.Disk.Before = step =>
            {
                if (step.StartsWith("write"))
                    throw new IOException("The disk is full.");
            };
            Play(0.5);
            Assert.AreEqual((WorldSessionState.Over, WorldSessionEnd.CannotOpen), (host.Session.State, host.Session.End));
            Assert.IsInstanceOf<IOException>(host.Session.SaveWrong);
        }

        [Test]
        public void NothingIsSavedByTheClockInTheMiddleOfAFight()
        {
            OpensTheWorld();
            host.Session.Host.SetBoss(new BossState(7, new Area(10, 60, 20, 10), BossPhase.Fighting, 0, 1, 500, 0));
            PlayUntil(() => !host.Session.IsSaving, 5, "settled");
            int before = host.Disk.Steps.Count;
            for (int second = 0; second < 700; second++)
                PlayATick(1);
            Assert.AreEqual(before, host.Disk.Steps.Count);
            host.Session.Host.SetBoss(new BossState(7, new Area(10, 60, 20, 10), BossPhase.Waiting, 0, 1, 500, 0));
            PlayUntil(() => host.Disk.Steps.Count > before, 5, "saved after it");
        }

        [Test]
        public void LeavingThatCannotSaveKeepsTheWorld()
        {
            OpensTheWorld();
            DigsAndTakes(host, 2);
            host.Disk.Before = step =>
            {
                if (step.StartsWith("write"))
                    throw new IOException("The disk is full.");
            };
            Assert.IsFalse(host.Session.Leave());
            Assert.AreEqual(WorldSessionState.Playing, host.Session.State);
            Assert.IsInstanceOf<IOException>(host.Session.SaveWrong);
            host.Disk.Before = step => { };
            Assert.IsTrue(host.Session.Leave());
            Assert.IsNull(host.Session.SaveWrong);
            Assert.AreEqual(WorldSessionState.Over, host.Session.State);
        }

        [Test]
        public void WhoeverWillNotKeepItCanStillLeave()
        {
            OpensTheWorld();
            host.Disk.Before = step =>
            {
                if (step.StartsWith("write"))
                    throw new IOException("The disk is full.");
            };
            Assert.IsTrue(host.Session.Leave(anyway: true));
            Assert.AreEqual(WorldSessionState.Over, host.Session.State);
            Assert.IsInstanceOf<IOException>(host.Session.SaveWrong);
            Assert.DoesNotThrow(() => new Saves(host.Disk.OtherProgram()).OpenWorld(world));
        }

        [Test]
        public void PlayTimeAndTheHourOfTheWorldPass()
        {
            OpensTheWorld();
            double hour = host.Session.Saved.Clock.Time;
            long mine = host.Session.Character.SecondsPlayed, theirs = host.Session.Saved.SecondsPlayed;
            Play(20);
            Assert.AreEqual(hour + 20, host.Session.Saved.Clock.Time, 0.2);
            Assert.AreEqual(mine + 20, host.Session.Character.SecondsPlayed, 1);
            Assert.AreEqual(theirs + 20, host.Session.Saved.SecondsPlayed, 1);
        }

        [Test]
        public void NobodyConnectsToAWorldThatIsNotOpen()
        {
            Assert.IsFalse(host.Session.Connected(2));
            host.Session.Heard(2, new byte[] { 1 });
            host.Session.Disconnected(2);
            host.Session.Lost(hostSaidGoodbye: false);
            host.Session.LineIsUp();
            Assert.IsTrue(host.Session.Leave());
            Assert.AreEqual(WorldSessionState.Idle, host.Session.State);
        }
    }
}
