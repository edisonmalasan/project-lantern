using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class SavedCrumbTests
    {
        private static readonly Guid Id = new Guid("71c5ca92-a8f1-4b2c-8310-699ccfd928a0");
        private static readonly string Name = Id.ToString("N") + ".world";
        private static readonly Spot Pocket = new Spot(5, 2);

        private static byte[] FileOf(SavedWorld saved)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(saved, new DateTime(2026, 12, 25, 12, 0, 0, DateTimeKind.Utc));
            return disk.Files[Name];
        }

        private static SavedWorld Open(byte[] bytes) =>
            new Saves(new PretendDisk(new Dictionary<string, byte[]> { [Name] = bytes })).OpenWorld(Id).It;

        // How a World's file ends behind the Residents: no personal chests, nothing was bought, no trap, nowhere visited, no Night, no chest named and no bed.
        private static byte[] NothingBought
        {
            get
            {
                byte[] shop = new WorldShop().Pack(), traps = new WorldTraps().Pack(), quests = new WorldQuests().Pack(), been = new WorldBeen().Pack(), night = new WorldNight().Pack(), named = new NamedChests().Pack(), beds = new OwnBeds().Pack();
                return new byte[4].Concat(BitConverter.GetBytes(shop.Length)).Concat(shop)
                    .Concat(BitConverter.GetBytes(traps.Length)).Concat(traps)
                    .Concat(BitConverter.GetBytes(quests.Length)).Concat(quests)
                    .Concat(BitConverter.GetBytes(been.Length)).Concat(been)
                    .Concat(BitConverter.GetBytes(night.Length)).Concat(night)
                    .Concat(BitConverter.GetBytes(named.Length)).Concat(named)
                    .Concat(BitConverter.GetBytes(beds.Length)).Concat(beds).ToArray();
            }
        }

        private static byte[] Closed(byte[] bytes)
        {
            uint number = 2166136261;
            foreach (byte one in bytes)
                number = unchecked((number ^ one) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        // Before the new section. Only the Plan knows where the pocket was.
        private static SavedWorld Older(bool figure = false, bool ground = true, bool find = true, Spot? home = null, bool twice = false, bool peg = false)
        {
            var saved = new SavedWorld(Id, "Crumb", new World(12, 16));
            var plan = new WorldPlan { Surface = new int[12], LayerBorder = new int[12],
                Start = new Spot(5, 11), Belfry = new Area(1, 1, 2, 2) };
            if (find)
                plan.Finds.Add(new Find(FindKind.Crumb, Pocket));
            typeof(SavedWorld).GetProperty(nameof(SavedWorld.Plan)).SetValue(saved, plan);
            if (ground)
                for (int x = 0; x < 12; x++)
                    saved.World[new Spot(x, 1)] = new Block(BlockKind.Stone);
            if (peg)
            {
                plan.Finds.Add(new Find(FindKind.Peg, new Spot(8, 2)));
                saved.Objects.Put(new WorldObject(ObjectKind.Peg, new Spot(8, 2)));
            }
            if (figure)
                saved.Objects.Put(new WorldObject(ObjectKind.Crumb, Pocket));
            else
                saved.Objects.Put(new WorldObject(ItemKind.Chair, Pocket));
            if (twice)
                saved.Objects.Put(new WorldObject(ObjectKind.Crumb, new Spot(8, 2)));
            if (home is Spot at)
                saved.Rooms.Unpack(Closed(new byte[] { (byte)'R', 1, 1, (byte)ResidentKind.Crumb }
                    .Concat(BitConverter.GetBytes(at.X)).Concat(BitConverter.GetBytes(at.Y))
                    .Concat(BitConverter.GetBytes(0L)).ToArray()));
            byte[] old = FileOf(saved).SkipLast(4 + 4 + saved.Residents.Pack().Length + NothingBought.Length).ToArray();
            old[5] = 10;
            return Open(Closed(old));
        }

        [Test]
        public void AnOldHomeWinsOverTheStoppedBakerAndStaysWhenReopened()
        {
            var home = new Spot(8, 2);
            SavedWorld saved = Older(figure: true, home: home);
            foreach (SavedWorld it in new[] { saved, Open(FileOf(saved)) })
            {
                Assert.AreEqual(home, it.Rooms.HomeOf(ResidentKind.Crumb));
                Assert.AreEqual(1, it.Residents.All.Count);
                Assert.AreEqual(ResidentAct.ReturnPending, it.Residents.Crumb.Value.Act);
                Assert.AreEqual(home, it.Residents.Crumb.Value.Feet);
                Assert.IsFalse(it.Objects.All.Any(one => one.Kind == ObjectKind.Crumb));
            }
        }

        [Test]
        public void ReopeningRetriesThePocketAndTheLowerRowWinsBeforeTheLowerColumn()
        {
            SavedWorld saved = Older(ground: false);
            Assert.AreEqual(ResidentAct.RestorePending, saved.Residents.Crumb.Value.Act);
            saved.World[new Spot(4, 2)] = new Block(BlockKind.Stone);
            saved.World[new Spot(7, 1)] = new Block(BlockKind.Stone);
            SavedWorld again = Open(FileOf(saved));
            Assert.AreEqual(ResidentAct.Stopped, again.Residents.Crumb.Value.Act);
            Assert.AreEqual(new Spot(7, 2), again.Residents.Crumb.Value.Feet, "before (4, 3)");
        }

        [Test]
        public void AnOldWorldWithNoFindStaysQuiet([Values] bool figure)
        {
            SavedWorld saved = Older(figure: figure, find: false);
            Assert.IsNull(saved.Residents.Crumb);
            Assert.IsFalse(saved.Objects.All.Any(one => one.Kind == ObjectKind.Crumb));
            Assert.IsNull(Open(FileOf(saved)).Residents.Crumb);
        }

        [Test]
        public void EvenWithoutAFindTwoOldBakersMeanDamage()
        {
            Assert.Throws<SaveRefusedException>(() => Older(figure: true, find: false, twice: true));
        }

        [Test]
        public void TheEightSavedResidentActsKeepTheirNumbers()
        {
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }, new[]
            {
                ResidentAct.Stopped, ResidentAct.ToLamp, ResidentAct.Waiting, ResidentAct.ToRoom,
                ResidentAct.Housed, ResidentAct.Fallen, ResidentAct.ReturnPending, ResidentAct.RestorePending
            }.Select(act => (byte)act));
        }

        [Test]
        public void TheBakersOnlyClearIceStaysUntilTheWake()
        {
            SavedWorld saved = Older(ground: false);
            var floor = new Spot(4, 1);
            saved.World[floor] = new Block(BlockKind.ClearIce);
            saved = Open(FileOf(saved));
            var host = new WorldHost(saved);
            var feet = new Spot(4, 2);
            Assert.AreEqual(feet, host.Crumb.Value.Feet);
            host.Melt(new[] { floor });
            Assert.AreEqual(BlockKind.ClearIce, saved.World[floor].Kind);
            var body = new Body(4.5f, 3, 1, 2);
            host.JoinHere(1, new SavedCharacter(Guid.NewGuid(), "Wick", Bag.ToStartWith()), body)
                .Hold(ThreadEnd.OnObject(feet), body);
            host.Tick(0.5);
            Assert.AreEqual(ResidentAct.ToLamp, host.Crumb.Value.Act);
            host.Melt(new[] { floor });
            Assert.AreEqual(BlockKind.None, saved.World[floor].Kind);
        }

        [Test]
        public void AStoppedBakerSurvivesAnOldAndANewFile([Values] bool figure)
        {
            SavedWorld saved = Older(figure);
            Spot feet = figure ? Pocket : new Spot(4, 2);
            foreach (SavedWorld it in new[] { saved, Open(FileOf(saved)) })
            {
                Assert.AreEqual((ResidentAct.Stopped, feet), (it.Residents.Crumb.Value.Act, it.Residents.Crumb.Value.Feet));
                Assert.AreEqual(feet, it.Objects.All.Single(one => one.Kind == ObjectKind.Crumb).Spot);
                if (!figure)
                    Assert.AreEqual(ObjectKind.Chair, it.Objects[Pocket].Kind);
            }
        }

        [Test]
        public void NoSafePlaceYetSurvivesClosingAndOneNewFloorRestoresOnlyOneFigure()
        {
            SavedWorld saved = Open(FileOf(Older(ground: false)));
            Assert.AreEqual(ResidentAct.RestorePending, saved.Residents.Crumb.Value.Act);
            var host = new WorldHost(saved);
            WorldGuest pc = host.JoinHere(1, new SavedCharacter(Guid.NewGuid(), "Wick", Bag.ToStartWith()), new Body(5, 3, 1, 2));
            int saves = 0;
            host.ResidentChanged += () => saves++;
            var floor = new Spot(7, 1);
            saved.World[floor] = new Block(BlockKind.Stone);
            host.Changed(floor);
            host.Tick(1);
            host.Changed(floor);
            host.Tick(2);
            Assert.AreEqual((1, ResidentAct.Stopped, new Spot(7, 2)),
                (saves, pc.Residents[ResidentKind.Crumb].Act, saved.Objects.All.Single(it => it.Kind == ObjectKind.Crumb).Spot));
        }

        [Test]
        public void ReopeningKeepsTheWakeButNeverTheTimeOnAThread()
        {
            SavedWorld saved = Older(true);
            var body = new Body(3.5f, 3, 1, 2);
            var end = ThreadEnd.OnObject(Pocket);
            WorldGuest Join(WorldHost host) => host.JoinHere(1,
                new SavedCharacter(Guid.NewGuid(), "Wick", Bag.ToStartWith()), body);
            var first = new WorldHost(saved);
            Join(first).Hold(end, body);
            first.Tick(0.49);
            saved = Open(FileOf(saved));
            var second = new WorldHost(saved);
            WorldGuest wick = Join(second);
            Assert.IsTrue(wick.Held.IsNothing);
            second.Tick(10);
            Assert.AreEqual(ResidentAct.Stopped, second.Crumb.Value.Act);
            byte[] atWake = null;
            second.ResidentChanged += () => atWake = FileOf(saved);
            wick.Hold(end, body);
            second.Tick(10.49);
            Assert.IsNull(atWake);
            second.Tick(10.5);
            SavedWorld again = Open(atWake);
            Assert.AreEqual(1, again.Residents.All.Count);
            Assert.AreEqual(ResidentAct.ToLamp, again.Residents.Crumb.Value.Act);
            Assert.AreEqual(Pocket, again.Residents.Crumb.Value.Feet);
            Assert.IsNull(again.Objects[Pocket]);
            Assert.IsNull(Join(new WorldHost(again)).WakeAim(body));
        }

        [Test]
        public void SevenDigsInALargerWorldBringTheBakerToItsFirstLamp([Values(1, 2, 3, 4)] int seed)
        {
            var saved = new SavedWorld(Id, "Crumb", WorldMaker.Make((ulong)seed, WorldRecipe.Larger));
            var host = new WorldHost(saved);
            Spot lamp = saved.Plan.Finds.Single(one => one.Kind == FindKind.Lamp && one.Spot.Y == 191).Spot;
            for (int y = 184; y <= 190; y++)
            {
                var cut = new Spot(400, y);
                saved.World[cut] = default;
                host.Changed(cut);
            }
            var body = new Body(400.5f, 183, 1, 2);
            host.JoinHere(1, new SavedCharacter(Guid.NewGuid(), "Wick", Bag.ToStartWith()), body)
                .Hold(ThreadEnd.OnObject(new Spot(400, 182)), body);
            host.Tick(0.5);
            host.Tick(2.75);
            Assert.AreEqual(saved.Plan.Start, host.Crumb.Value.Feet);
            host.Tick(5);
            Assert.AreEqual(ResidentAct.Waiting, host.Crumb.Value.Act);
            Assert.AreEqual(new Spot(lamp.X + Math.Sign(400 - lamp.X), 191), host.Crumb.Value.Feet);
        }

        private static WorldHost WakeInPocket(SavedWorld saved)
        {
            var host = new WorldHost(saved);
            var body = new Body(5.5f, 3, 1, 2);
            host.JoinHere(1, new SavedCharacter(Guid.NewGuid(), "Wick", Bag.ToStartWith()), body)
                .Hold(ThreadEnd.OnObject(Pocket), body);
            host.Tick(0.5);
            return host;
        }

        [Test]
        public void TheBakersFallKeepsTheWorldDayEvenAfterClosing()
        {
            SavedWorld saved = Older(true);
            saved.Clock.Passes(2 * WorldClock.DayLasts);
            WorldHost host = WakeInPocket(saved);
            for (int x = 4; x <= 6; x++)
                saved.World[new Spot(x, 3)] = new Block(BlockKind.Stone);
            host.Changed(new Spot(5, 3));
            host.Tick(1);
            ResidentState it = Open(FileOf(saved)).Residents.Crumb.Value;
            Assert.AreEqual(ResidentAct.Fallen, it.Act);
            Assert.AreEqual(2, it.FellOn);
        }

        private static SavedWorld ShaftToLamp()
        {
            SavedWorld saved = Older(true);
            for (int x = 0; x < 12; x++)
                if (x != 5)
                    for (int y = 2; y <= 10; y++)
                        saved.World[new Spot(x, y)] = new Block(BlockKind.Stone);
            var lamp = new Spot(1, 11);
            saved.Plan.Finds.Add(new Find(FindKind.Lamp, lamp));
            saved.Objects.Put(new WorldObject(ObjectKind.Lamp, lamp));
            return saved;
        }

        [Test]
        public void TheBakerReopensAtTheLipAndTakesTheBankBeforeATunnelToTheLamp()
        {
            SavedWorld saved = ShaftToLamp();
            WorldHost host = WakeInPocket(saved);
            host.Tick(2.75);
            Assert.AreEqual(saved.Plan.Start, host.Crumb.Value.Feet);
            saved.World[new Spot(4, 12)] = new Block(BlockKind.Stone);
            for (int y = 8; y <= 9; y++)
                saved.World[new Spot(4, y)] = default;
            for (int y = 8; y <= 10; y++)
                saved.World[new Spot(3, y)] = default;
            host = new WorldHost(Open(FileOf(saved)));
            host.Tick(1);
            var bank = new Spot(6, 11);
            Assert.AreEqual(bank, host.Crumb.Value.Next);
            host.Tick(1.25);
            Assert.AreEqual(bank, host.Crumb.Value.Feet);
            host.Tick(10);
            Assert.AreEqual(bank, host.Crumb.Value.Feet);
            Assert.IsNull(host.Crumb.Value.Next);
            Assert.AreEqual(ResidentAct.Waiting, host.Crumb.Value.Act);
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        public void ReopeningBesideTheSameWallDistinguishesADropFromABrokenClimb(bool dropping, bool grip)
        {
            SavedWorld saved = ShaftToLamp();
            WorldHost host = WakeInPocket(saved);
            host.Tick(dropping ? 1.5 : 0.75);
            foreach (int x in new[] { 4, 6 })
                for (int y = grip ? 4 : 2; y <= 6; y++)
                {
                    var at = new Spot(x, y);
                    saved.World[at] = y == 4 ? new Block(BlockKind.Silt) : default;
                    host.Changed(at);
                }
            host.Tick(1.625);
            host.Tick(2.375);
            var beside = new Spot(5, 3);
            Spot? next = dropping ? Pocket : (Spot?)null;
            Assert.AreEqual(beside, host.Crumb.Value.Feet);
            Assert.AreEqual(next, host.Crumb.Value.Next);
            host.Tick(2.5);
            Assert.AreEqual(dropping ? 0x82 : 2, saved.Residents.Pack()[2]);
            saved = Open(FileOf(saved));
            Assert.IsNull(saved.Residents.Crumb.Value.Next);
            Assert.AreEqual(0, saved.Residents.Crumb.Value.Since);
            Assert.AreEqual(ResidentAct.ToLamp, saved.Residents.Crumb.Value.Act);
            host = new WorldHost(saved);
            host.Tick(10);
            Assert.AreEqual(beside, host.Crumb.Value.Feet);
            Assert.AreEqual(next, host.Crumb.Value.Next);
            host.Tick(10.249);
            Assert.AreEqual(beside, host.Crumb.Value.Feet);
            host.Tick(10.25);
            Assert.AreEqual(dropping ? Pocket : beside, host.Crumb.Value.Feet);
            Assert.IsNull(host.Crumb.Value.Next);
            Assert.AreEqual(2, saved.Residents.Pack()[2]);
        }

        [Test]
        public void OnlyTheTwoWalksCanCarryADropInAFile()
        {
            SavedWorld saved = Older(true);
            byte[] stopped = FileOf(saved);
            WakeInPocket(saved);
            byte[] awake = FileOf(saved);
            byte[] WithAct(int act)
            {
                byte[] file = (act == 0x81 ? stopped : awake).SkipLast(4 + NothingBought.Length).ToArray();
                int start = file.Length - saved.Residents.Pack().Length;
                file[start + 2] = (byte)act;
                if (act == 0x84)
                    file = file.Concat(new byte[] { 4, 0, 2, 0, 1 }).ToArray();
                if (act == 0x86)
                    file = file.Concat(new byte[8]).ToArray();
                BitConverter.GetBytes(file.Length - start).CopyTo(file, start - 4);
                return Closed(file.Concat(NothingBought).ToArray());
            }

            foreach (int act in new[] { 0, 9, 127, 0x80, 0x81, 0x83, 0x85, 0x86, 0x87, 0x88, 0x89, 0xff })
                Assert.Throws<SaveRefusedException>(() => Open(WithAct(act)), act.ToString());
            SavedWorld room = Open(WithAct(0x84));
            ResidentState it = room.Residents.Crumb.Value;
            Assert.AreEqual(ResidentAct.ToRoom, it.Act);
            Assert.AreEqual(new Spot(4, 2), it.Door);
            Assert.IsTrue(it.Right);
            Assert.IsNull(it.Next);
            Assert.AreEqual(0x84, room.Residents.Pack()[2]);
        }

        [Test]
        public void TheBakerReopensAtTheLipThenAtTheStartOfEachDiagonal()
        {
            SavedWorld saved = ShaftToLamp();
            saved.World[new Spot(3, 11)] = new Block(BlockKind.Stone);
            WorldHost host = WakeInPocket(saved);
            host.Tick(2.875);
            void Reopen(Spot at, Spot next)
            {
                Assert.AreEqual(at, host.Crumb.Value.Feet);
                Assert.AreEqual(next, host.Crumb.Value.Next);
                saved = Open(FileOf(saved));
                Assert.AreEqual(at, saved.Residents.Crumb.Value.Feet);
                Assert.IsNull(saved.Residents.Crumb.Value.Next);
                host = new WorldHost(saved);
                host.Tick(10);
                Assert.AreEqual(10, host.Crumb.Value.Since);
                Assert.AreEqual(next, host.Crumb.Value.Next);
                host.Tick(10.249);
                Assert.AreEqual(at, host.Crumb.Value.Feet);
                host.Tick(10.375);
                Assert.AreEqual(next, host.Crumb.Value.Feet);
            }
            Reopen(new Spot(5, 11), new Spot(4, 11));
            Reopen(new Spot(4, 11), new Spot(3, 12));
            Reopen(new Spot(3, 12), new Spot(2, 11));
            Assert.AreEqual(ResidentAct.Waiting, Open(FileOf(saved)).Residents.Crumb.Value.Act);
        }

        [Test]
        public void ASecondBakerOrARecordInTheWrongPlaceIsDamage()
        {
            SavedWorld saved = Older(true);
            byte[] file = FileOf(saved).SkipLast(4 + NothingBought.Length).ToArray();
            int start = file.Length - saved.Residents.Pack().Length;
            byte[] twice = file.Concat(file.Skip(start + 1)).ToArray();
            twice[start] = 2;
            BitConverter.GetBytes(twice.Length - start).CopyTo(twice, start - 4);
            Assert.Throws<SaveRefusedException>(() => Open(Closed(twice.Concat(NothingBought).ToArray())));
            foreach (var change in new[] { (0, 2), (1, 99), (2, 0), (2, 99), (2, (int)ResidentAct.ToLamp), (3, 12), (5, 15) })
            {
                byte[] bad = (byte[])file.Clone();
                bad[start + change.Item1] = (byte)change.Item2;
                Assert.Throws<SaveRefusedException>(() => Open(Closed(bad.Concat(NothingBought).ToArray())), change.ToString());
            }
            saved.Objects.Put(new WorldObject(ObjectKind.Crumb, new Spot(9, 2)));
            Assert.Throws<SaveRefusedException>(() => Open(FileOf(saved)));
        }

        [Test]
        public void PegIsAddedToOlderListsWithoutLosingCrumbOrAChest([Values(10, 11, 12, 15, 16)] int version)
        {
            var home = new Spot(3, 2);
            SavedWorld saved = Older(figure: true, peg: true, home: version >= 15 ? home : (Spot?)null);
            var peg = new Spot(8, 2);
            void Stopped(SavedWorld it)
            {
                ResidentState state = it.Residents.All[ResidentKind.Peg];
                Assert.AreEqual((ResidentAct.Stopped, peg), (state.Act, state.Feet));
                Assert.AreEqual((false, false, (Spot?)null), (it.Quests.BunDone, it.Quests.DoorDone, it.Quests.Mark));
            }
            Stopped(saved);
            if (version == 10)
                return;
            var host = new WorldHost(saved);
            if (version < 15)
            {
                var body = new Body(5, 3, 1, 2);
                WorldGuest pc = host.JoinHere(1, new SavedCharacter(Guid.NewGuid(), "Reed", Bag.ToStartWith()), body);
                pc.Hold(ThreadEnd.OnObject(Pocket), body);
                host.Tick(0.5);
                host.Disconnect(1);
            }
            byte[] file = FileOf(saved).SkipLast(4 + NothingBought.Length + saved.Residents.Pack().Length + 4).ToArray();
            file[5] = (byte)version;
            byte[] baker = saved.Residents.Pack().Take(7).ToArray();
            baker[0] = 1;
            baker[2] = version >= 15 ? (byte)ResidentAct.Housed : (byte)(0x80 | (int)ResidentAct.ToLamp);
            var list = file.Concat(BitConverter.GetBytes(baker.Length)).Concat(baker);
            var owner = Guid.NewGuid();
            var key = Guid.NewGuid();
            if (version == 12)
            {
                byte[] chest = new Chest().Pack();
                list = list.Concat(BitConverter.GetBytes(1)).Concat(key.ToByteArray()).Concat(owner.ToByteArray())
                    .Concat(BitConverter.GetBytes(4)).Concat(BitConverter.GetBytes(2)).Concat(BitConverter.GetBytes(2.5))
                    .Concat(BitConverter.GetBytes(18)).Concat(BitConverter.GetBytes(chest.Length)).Concat(chest);
            }
            if (version >= 15)
                list = list.Concat(NothingBought.SkipLast(4 + saved.Quests.Pack().Length + 4 + saved.Been.Pack().Length + 4 + saved.Night.Pack().Length + 4 + saved.Named.Pack().Length + 4 + saved.Beds.Pack().Length));
            SavedWorld read = Open(Closed(list.ToArray()));
            Stopped(read);
            CollectionAssert.AreEqual(baker.Skip(1), read.Residents.Pack().Skip(1).Take(6));
            if (version >= 15)
                Assert.AreEqual(home, read.Rooms.HomeOf(ResidentKind.Crumb));
            if (version == 12)
            {
                WorldGuest pc = new WorldHost(read).JoinHere(2, new SavedCharacter(owner, "Wick", Bag.ToStartWith()),
                    new Body(4.5f, 3, 1, 2));
                Assert.AreEqual(new Spot(4, 2), pc.PersonalChests[key]);
            }
        }

        [Test]
        public void PegsQuestEndingsSurviveTogetherOrSeparately([Values] bool bun, [Values] bool door)
        {
            SavedWorld saved = Older(true, peg: true);
            var quests = saved.Quests;
            typeof(WorldQuests).GetProperty(nameof(WorldQuests.BunDone)).SetValue(quests, bun);
            typeof(WorldQuests).GetProperty(nameof(WorldQuests.DoorDone)).SetValue(quests, door);
            SavedWorld read = Open(FileOf(saved));
            Assert.AreEqual((bun, door), (read.Quests.BunDone, read.Quests.DoorDone));
            typeof(WorldQuests).GetProperty(nameof(WorldQuests.Mark)).SetValue(quests, new Spot(12, 3));
            Assert.Throws<SaveRefusedException>(() => Open(FileOf(saved)));
            if (door)
            {
                typeof(WorldQuests).GetProperty(nameof(WorldQuests.Mark)).SetValue(quests, Pocket);
                Assert.Throws<SaveRefusedException>(() => Open(FileOf(saved)));
            }
        }

        [Test]
        public void ANewListMustHaveExactlyOnePegAtTheRightPlace()
        {
            SavedWorld saved = Older(true, peg: true);
            byte[] file = FileOf(saved).SkipLast(4 + NothingBought.Length + saved.Residents.Pack().Length + 4).ToArray();
            byte[] both = saved.Residents.Pack();
            byte[] With(byte[] records) => Closed(file.Concat(BitConverter.GetBytes(records.Length)).Concat(records)
                .Concat(NothingBought).ToArray());
            Assert.AreEqual(2, Open(With(both)).Residents.All.Count);
            byte[] twice = both.Concat(both.Skip(7)).ToArray();
            twice[0] = 3;
            byte[] missing = both.Take(7).ToArray();
            missing[0] = 1;
            Assert.Throws<SaveRefusedException>(() => Open(With(twice)));
            Assert.Throws<SaveRefusedException>(() => Open(With(missing)));
            foreach (int x in new[] { 9, 12 })
            {
                both[9] = (byte)x;
                Assert.Throws<SaveRefusedException>(() => Open(With(both)));
            }
        }

        // GitHub run 51795277107, with the final version byte (11) and its check number.
        private const string FirstBaker = "TE5UTgELBQCSysVx8agsS4MQaZzP2SigAgAAAAAAAAAAYA+afmLfCAVDcnVtYgAAAAAAAAAADAAQAGIAAAABDAAQAAAAAABiQAKMWAATEsAizYiknWFUHjMEBnv4YLp4VGQkhQBy+hxlj4bAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIADa8QgAA0SYjNQAAAAABAAAAAAAAAA0AAABPAQEAGwUCAgD0V0jwAQAAAAAAAAAAAAAAAAwAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAMAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAABQAAAAsAAAABAAAAAQAAAAIAAAACAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAEAAAAOBQAAAAIAAAABAAAAAAAAAAAAAAAAAAAAAAAAAA4AAABGAQAAAAAAAAAAKMQDTAoAAABMAQAAAAB+IaoUCgAAAFcBAAAAAMVo/oAAAAAAAAAAAAAAAAgAAABWAQAAePAKZAAAAAAHAAAAUgEA1EU61wcAAAABAQEFAAIAUsI09g==";

        [Test]
        public void AnUnopenedChestOfAnOlderWorldIsKeptAndImpossibleRecordsAreRefused([Values(12, 13)] int version)
        {
            // A fixed version 11 World followed by the count of version 12 and one private chest. Version 13 changed nothing here.
            var key = new Guid("4f4ad701-7208-4029-831f-c49019fdf221");
            var owner = new Guid("d479631b-1641-481c-93a4-c04d54416ab8");
            var chest = new Chest();
            chest.Put(1, new Stack(ItemKind.Brick, 3));
            byte[] packed = chest.Pack();
            byte[] entry = key.ToByteArray().Concat(owner.ToByteArray()).Concat(BitConverter.GetBytes(4))
                .Concat(BitConverter.GetBytes(2)).Concat(BitConverter.GetBytes(2.5)).Concat(BitConverter.GetBytes(18))
                .Concat(BitConverter.GetBytes(packed.Length)).Concat(packed).ToArray();
            byte[] file = Convert.FromBase64String(FirstBaker).SkipLast(4).ToArray();
            file[5] = (byte)version;
            byte[] With(params byte[][] records) => Closed(file.Concat(BitConverter.GetBytes(records.Length))
                .Concat(records.SelectMany(one => one)).ToArray());

            SavedWorld saved = Open(With(entry));
            Assert.AreEqual(0, saved.Shop.Bought(owner, ItemKind.RestPotion, 0), "There was no shop yet.");
            Assert.AreEqual(22, FileOf(saved)[5]);
            var host = new WorldHost(Open(FileOf(saved)));
            var body = new Body(4.5f, 3, 1, 2);
            var wick = new SavedCharacter(owner, "Wick", Bag.ToStartWith());
            WorldGuest guest = host.JoinHere(1, wick, body);
            Assert.AreEqual(new Spot(4, 2), guest.PersonalChests[key]);
            guest.OpenPersonal(key, body);
            Assert.AreEqual(18, wick.Coins);
            CollectionAssert.AreEqual(packed, guest.PersonalChest(key).Pack());
            host.Tick(2.5);
            Assert.IsEmpty(guest.PersonalChests);

            Assert.Throws<SaveRefusedException>(() => Open(With(entry, entry)));
            foreach (var (offset, change) in new[]
            {
                (0, new byte[16]), (16, new byte[16]), (32, BitConverter.GetBytes(12)),
                (40, BitConverter.GetBytes(double.NaN)), (40, BitConverter.GetBytes(301.0)),
                (40, BitConverter.GetBytes(0.0)), (48, BitConverter.GetBytes(-1))
            })
            {
                byte[] bad = entry.ToArray();
                change.CopyTo(bad, offset);
                Assert.Throws<SaveRefusedException>(() => Open(With(bad)), offset.ToString());
            }
        }

        [Test]
        public void TheFirstFileWithTheBakerStillOpens()
        {
            byte[] first = Convert.FromBase64String(FirstBaker);
            Assert.AreEqual(11, first[5]);
            SavedWorld saved = Open(first);
            Assert.AreEqual(Pocket, saved.Residents.Crumb.Value.Feet);
            byte[] rewritten = FileOf(saved);
            Assert.AreEqual(22, rewritten[5]);
            Assert.AreEqual(NothingBought, rewritten.SkipLast(4).TakeLast(NothingBought.Length), "No personal chests and an empty shop before the check number");
            Assert.AreEqual(FileOf(Older(true)).Skip(40).SkipLast(4), FileOf(saved).Skip(40).SkipLast(4));
        }
    }
}
