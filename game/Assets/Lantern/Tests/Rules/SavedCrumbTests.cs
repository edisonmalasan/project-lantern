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

        private static byte[] Closed(byte[] bytes)
        {
            uint number = 2166136261;
            foreach (byte one in bytes)
                number = unchecked((number ^ one) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        // Before the new section. Only the Plan knows where the pocket was.
        private static SavedWorld Older(bool figure = false, bool ground = true, bool find = true)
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
            if (figure)
                saved.Objects.Put(new WorldObject(ObjectKind.Crumb, Pocket));
            else
                saved.Objects.Put(new WorldObject(ItemKind.Chair, Pocket));
            byte[] old = FileOf(saved).SkipLast(4 + 4 + saved.Residents.Pack().Length).ToArray();
            old[5] = 10;
            return Open(Closed(old));
        }

        [Test]
        public void AnOldWorldWithNoFindStaysQuiet()
        {
            Assert.IsNull(Open(FileOf(Older(find: false))).Residents.Crumb);
        }

        [Test]
        public void AStoppedBakerSurvivesAnOldAndANewFile([Values] bool figure)
        {
            SavedWorld saved = Older(figure);
            Spot feet = figure ? Pocket : new Spot(4, 2);
            SavedWorld again = Open(FileOf(saved));
            Assert.AreEqual((ResidentAct.Stopped, feet), (again.Residents.Crumb.Value.Act, again.Residents.Crumb.Value.Feet));
            Assert.AreEqual(feet, again.Objects.All.Single(it => it.Kind == ObjectKind.Crumb).Spot);
            if (!figure)
                Assert.AreEqual(ObjectKind.Chair, again.Objects[Pocket].Kind);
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
        public void ASecondBakerOrARecordInTheWrongPlaceIsDamage()
        {
            SavedWorld saved = Older(true);
            byte[] file = FileOf(saved).SkipLast(4).ToArray();
            int start = file.Length - saved.Residents.Pack().Length;
            byte[] twice = file.Concat(file.Skip(start + 1)).ToArray();
            twice[start] = 2;
            BitConverter.GetBytes(twice.Length - start).CopyTo(twice, start - 4);
            Assert.Throws<SaveRefusedException>(() => Open(Closed(twice)));
            foreach (var change in new[] { (0, 2), (1, 99), (2, 0), (2, 99), (2, (int)ResidentAct.ToLamp), (3, 12), (5, 15) })
            {
                byte[] bad = (byte[])file.Clone();
                bad[start + change.Item1] = (byte)change.Item2;
                Assert.Throws<SaveRefusedException>(() => Open(Closed(bad)), change.ToString());
            }
            saved.Objects.Put(new WorldObject(ObjectKind.Crumb, new Spot(9, 2)));
            Assert.Throws<SaveRefusedException>(() => Open(FileOf(saved)));
        }

        // First file with the Resident section, from GitHub run 51795277107.
        private const string FirstBaker = "TE5UTgEMBQCSysVx8agsS4MQaZzP2SigAgAAAAAAAAAAYA+afmLfCAVDcnVtYgAAAAAAAAAADAAQAGIAAAABDAAQAAAAAABiQAKMWAATEsAizYiknWFUHjMEBnv4YLp4VGQkhQBy+hxlj4bAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIjIbAaAiMhsBoCIyGwGgIADa8QgAA0SYjNQAAAAABAAAAAAAAAA0AAABPAQEAGwUCAgD0V0jwAQAAAAAAAAAAAAAAAAwAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAMAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAABQAAAAsAAAABAAAAAQAAAAIAAAACAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAEAAAAOBQAAAAIAAAABAAAAAAAAAAAAAAAAAAAAAAAAAA4AAABGAQAAAAAAAAAAKMQDTAoAAABMAQAAAAB+IaoUCgAAAFcBAAAAAMVo/oAAAAAAAAAAAAAAAAgAAABWAQAAePAKZAAAAAAHAAAAUgEA1EU61wcAAAABAQEFAAIAp/QoGw==";

        [Test]
        public void TheFirstFileWithTheBakerStillOpens()
        {
            SavedWorld saved = Open(Convert.FromBase64String(FirstBaker));
            Assert.AreEqual(Pocket, saved.Residents.Crumb.Value.Feet);
            Assert.AreEqual(FileOf(Older(true)).Skip(40).SkipLast(4), FileOf(saved).Skip(40).SkipLast(4));
        }
    }
}
