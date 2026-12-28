using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Lantern.Rules;
using NUnit.Framework;
using Stack = Lantern.Rules.Stack;

namespace Lantern.Tests.Rules
{
    /// <summary>Objects as bytes: for one Chunk, as a Guest gets them, and in a World's file with the Plan.</summary>
    public sealed class SavedObjectsTests
    {
        private static readonly Guid Id = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e");
        private static readonly Guid Wren = new Guid("7c9e6679-7425-40de-944b-e07fc1f90ae7");
        private static readonly DateTime Evening = new DateTime(2026, 12, 24, 20, 30, 0, DateTimeKind.Utc);
        private static readonly string Name = Id.ToString("N") + ".world";

        /// <summary>Four Chunks, two across and two up. Those on the right and above are smaller.</summary>
        private static WorldObjects Empty() => new WorldObjects(new World(60, 50));

        private static readonly Chunk First = new Chunk(0, 0), Right = new Chunk(1, 0), Above = new Chunk(0, 1);

        private static byte[] Closed(IEnumerable<byte> bytes)
        {
            uint number = 2166136261;
            foreach (byte one in bytes)
                number = unchecked((number ^ one) * 16777619);
            return bytes.Concat(BitConverter.GetBytes(number)).ToArray();
        }

        /// <summary>Some objects as this game would write them, with a check number that is right.</summary>
        private static byte[] Written(int count, params int[] rest) =>
            Closed(new[] { 'O', 1, count & 255, count >> 8 }.Concat(rest).Select(one => (byte)one).ToArray());

        /// <summary>How a World's file ends in which nobody has found or touched anything and nothing lies loose, before the check number.</summary>
        private static readonly byte[] NoFinds = new[] { new WorldFinds().Pack(), new LooseItems().Pack(), new LastLamps().Pack() }
            .SelectMany(part => BitConverter.GetBytes(part.Length).Concat(part)).Concat(new byte[3]).Concat(SavedBossesTests.NoneYet).ToArray();

        /// <summary>Where the Plan ends in such a file. Each fixed place behind it has 9 bytes.</summary>
        private static int EndOfPlan(byte[] file, int places = 0) => file.Length - 4 - NoFinds.Length - 9 * places;

        private static byte[] Changed(byte[] file, Action<byte[]> change)
        {
            byte[] bytes = file.Take(file.Length - 4).ToArray();
            change(bytes);
            return Closed(bytes);
        }

        /// <summary>Everything about one object, but not who placed it.</summary>
        private static string Text(WorldObject it) => $"{it}, {it.Height} high, {(it.IsOfTheWorld ? "found" : it.Thing.ToString())}, "
            + $"{(it.IsOpen ? "open" : "shut")}, {(it.Chest == null ? "" : Convert.ToBase64String(it.Chest.Pack()))}";

        private static string[] Text(WorldObjects objects) =>
            objects.All.OrderBy(it => it.Spot.Y).ThenBy(it => it.Spot.X).Select(Text).ToArray();

        /// <summary>Every public field, and every field of those.</summary>
        private static string Fields(object it) => it switch
        {
            null => "nothing",
            IEnumerable many => "[" + string.Join(" ", many.Cast<object>().Select(Fields)) + "]",
            _ when it.GetType().IsPrimitive || it.GetType().IsEnum => it.ToString(),
            _ => "(" + string.Join(" ", it.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance).Select(field => $"{field.Name}={Fields(field.GetValue(it))}")) + ")"
        };

        private static WorldObjects Furnished()
        {
            WorldObjects objects = Empty();
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(3, 1), 7));
            objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(4, 1)));
            objects.Put(new WorldObject(new Thing(ItemKind.Lamp, colour: 9), new Spot(5, 1)));
            objects.Put(new WorldObject(ItemKind.Workbench, new Spot(31, 1)));
            objects.Put(new WorldObject(ItemKind.Chair, new Spot(40, 1)));
            objects.Put(new WorldObject(ItemKind.Popper, new Spot(3, 40)));
            var chest = new WorldObject(ItemKind.Chest, new Spot(7, 1), Wren);
            chest.Chest.Put(0, new Stack(ItemKind.Stone, 999));
            chest.Chest.Put(39, new Stack(new Thing(ItemKind.StrayHand, 2, Tuning.Snappy, 3), 1));
            chest.Chest.SetNotForCrafting(true);
            objects.Put(chest);
            objects.Put(new WorldObject(ObjectKind.Chest, new Spot(8, 1)));
            objects.Put(new WorldObject(ItemKind.Door, new Spot(10, 1)));
            objects.Put(new WorldObject(ItemKind.Door, new Spot(12, 1)));
            return objects;
        }

        /// <summary>The door at (12, 1) is opened, as a player does it.</summary>
        private static WorldObjects WithAnOpenDoor(WorldObjects objects)
        {
            var player = new Body(14.5f, 1.9f, 0.8f, 1.8f);
            var host = new ObjectHost(objects, new LooseItems());
            Assert.AreEqual(Refusal.None, host.Decide(1, ObjectRequest.UseDoor(1, new Spot(12, 1), player.X, player.Y, true), player, new Body[0], new Bag(), Wren).Refusal);
            return objects;
        }

        // One Chunk

        [Test]
        public void TheObjectsOfAChunkComeBackTheSame()
        {
            WorldObjects hosts = WithAnOpenDoor(Furnished()), guests = Empty();

            foreach (Chunk chunk in new[] { First, Right, Above, new Chunk(1, 1) })
                guests.Unpack(chunk, hosts.Pack(chunk));

            Assert.AreEqual(Text(hosts), Text(guests));
            Assert.IsTrue(guests[new Spot(12, 2)].IsOpen);
            Assert.IsFalse(guests[new Spot(10, 2)].IsOpen);
        }

        [Test]
        public void AGuestIsNotToldWhoPlacedAChest()
        {
            WorldObjects hosts = Furnished(), guests = Empty();
            byte[] packed = hosts.Pack(First);
            guests.Unpack(First, packed);

            Assert.AreEqual(Wren, hosts[new Spot(7, 1)].PlacedBy);
            Assert.AreEqual(Guid.Empty, guests[new Spot(7, 1)].PlacedBy);
            StringAssert.DoesNotContain(BitConverter.ToString(Wren.ToByteArray()), BitConverter.ToString(packed));
        }

        [Test]
        public void AnObjectOverTheEdgeBelongsToTheChunkOfItsLowestLeftSpot()
        {
            WorldObjects hosts = Empty(), guests = Empty();
            hosts.Put(new WorldObject(ItemKind.Forge2, new Spot(31, 31)));
            foreach (Chunk other in new[] { Right, Above, new Chunk(1, 1) })
                guests.Unpack(other, hosts.Pack(other));
            Assert.IsEmpty(guests.All);

            guests.Unpack(First, hosts.Pack(First));
            Assert.IsNotNull(guests[new Spot(32, 32)]);

            guests.Unpack(Right, Written(0));
            Assert.IsNotNull(guests[new Spot(32, 32)], "It is not one of theirs.");
            guests.Unpack(First, Written(0));
            Assert.IsNull(guests[new Spot(32, 32)]);
        }

        [Test]
        public void WhatStoodInThatChunkBeforeIsGoneAndAllElseStays()
        {
            WorldObjects guests = Furnished();
            guests.Unpack(First, Written(1, (int)ObjectKind.Pot, 31, 1, 1, 0));

            Assert.AreEqual(new[] { new Spot(31, 1), new Spot(40, 1), new Spot(3, 40) }, guests.All.Select(it => it.Spot).OrderBy(spot => spot.Y).ThenBy(spot => spot.X).ToArray());
            Assert.AreEqual(ObjectKind.Pot, guests[new Spot(31, 1)].Kind);
            Assert.IsNull(guests[new Spot(32, 1)], "The Workbench had this Spot too.");
        }

        [Test]
        public void WhatTheHostSaysNowTakesThePlaceOfOldNewsFromTheNextChunk()
        {
            WorldObjects guests = Empty();
            guests.Put(new WorldObject(ItemKind.Workbench, new Spot(31, 1)));
            guests.Put(new WorldObject(ItemKind.Chair, new Spot(30, 1)));

            guests.Unpack(Right, Written(1, Pot, 0, 1, 1, 0));

            Assert.AreEqual(new[] { ObjectKind.Chair, ObjectKind.Pot }, guests.All.Select(it => it.Kind).OrderBy(kind => kind.ToString()).ToArray());
            Assert.IsNull(guests[new Spot(31, 1)]);
        }

        [Test]
        public void AChestThatIsStillThereStaysTheSameForWhoHasItOpen()
        {
            WorldObjects hosts = Furnished(), guests = Empty();
            guests.Unpack(First, hosts.Pack(First));
            Chest open = guests[new Spot(7, 1)].Chest, other = guests[new Spot(8, 1)].Chest;
            hosts[new Spot(7, 1)].Chest.Put(1, new Stack(ItemKind.Silt, 4));
            hosts[new Spot(7, 1)].Chest.SetNotForCrafting(false);

            guests.Unpack(First, hosts.Pack(First));

            Assert.AreSame(open, guests[new Spot(7, 1)].Chest);
            Assert.AreSame(other, guests[new Spot(8, 1)].Chest);
            Assert.AreEqual(new Stack(ItemKind.Silt, 4), open[1]);
            Assert.AreEqual(Text(hosts[new Spot(7, 1)]), Text(guests[new Spot(7, 1)]));
        }

        [Test]
        public void EveryDamagedByteIsNoticedAndNothingChanges()
        {
            WorldObjects objects = WithAnOpenDoor(Furnished());
            string[] before = Text(objects);
            byte[] packed = objects.Pack(First);
            for (int i = 0; i < packed.Length; i++)
            {
                var broken = (byte[])packed.Clone();
                broken[i] ^= 4;
                Assert.Throws<InvalidDataException>(() => objects.Unpack(First, broken), i.ToString());
                Assert.Throws<InvalidDataException>(() => objects.Unpack(First, packed.Take(i).ToArray()), $"cut off at {i}");
            }
            Assert.AreEqual(before, Text(objects));
            Assert.Throws<ArgumentNullException>(() => objects.Unpack(First, null));
        }

        private const int Tree = (int)ObjectKind.Tree, Pot = (int)ObjectKind.Pot, Chest = (int)ObjectKind.Chest, Door = (int)ObjectKind.Door;

        // Kind, column, row, height, marks. The marks: 1 a player's, 2 open, 4 with who placed it.
        private static readonly object[] Impossible =
        {
            new TestCaseData(2, new[] { Pot, 1, 1, 1, 0 }).SetName("LessThanItSays"),
            new TestCaseData(0, new[] { Pot, 1, 1, 1, 0 }).SetName("MoreThanItSays"),
            new TestCaseData(1, new[] { 0, 1, 1, 1, 0 }).SetName("NoKind"),
            new TestCaseData(1, new[] { 200, 1, 1, 1, 0 }).SetName("AKindOfANewerGame"),
            new TestCaseData(1, new[] { Pot, 32, 1, 1, 0 }).SetName("AColumnOfTheNextChunk"),
            new TestCaseData(1, new[] { Pot, 1, 32, 1, 0 }).SetName("ARowOfTheNextChunk"),
            new TestCaseData(1, new[] { Pot, 1, 1, 1, 8 }).SetName("AMarkOfANewerGame"),
            new TestCaseData(1, new[] { Pot, 1, 1, 1, 2 }).SetName("APotThatIsOpen"),
            new TestCaseData(1, new[] { Chest, 1, 1, 1, 4 }.Concat(new int[16]).Concat(ChestPart()).ToArray()).SetName("AFoundChestThatSomebodyPlaced"),
            new TestCaseData(1, new[] { Chest, 1, 1, 1, 0 }).SetName("AChestWithoutItsPart"),
            new TestCaseData(1, new[] { Pot, 1, 1, 2, 0 }).SetName("APotTwoHigh"),
            new TestCaseData(1, new[] { Tree, 1, 1, 0, 0 }).SetName("ATreeOfNoHeight"),
            new TestCaseData(1, new[] { Tree, 1, 1, 33, 0 }).SetName("ATreeTooHigh"),
            new TestCaseData(1, new[] { (int)ObjectKind.Cactus, 1, 1, 0, 0 }).SetName("ACactusOfNoHeight"),
            new TestCaseData(1, new[] { (int)ObjectKind.FrostMint, 1, 1, 2, 0 }).SetName("AHerbTwoHigh"),
            new TestCaseData(1, new[] { Door, 1, 1, 1, 0 }).SetName("ADoorOneHigh"),
            new TestCaseData(2, new[] { Pot, 1, 1, 1, 0, Pot, 1, 1, 1, 0 }).SetName("TwoInOneSpot"),
            new TestCaseData(2, new[] { Pot, 2, 1, 1, 0, Pot, 1, 1, 1, 0 }).SetName("NotInOrder"),
            new TestCaseData(2, new[] { Tree, 1, 1, 3, 0, Pot, 1, 3, 1, 0 }).SetName("OneInsideAnother"),
        };

        private static IEnumerable<int> ChestPart()
        {
            byte[] chest = new Chest().Pack();
            return BitConverter.GetBytes(chest.Length).Concat(chest).Select(one => (int)one);
        }

        [TestCaseSource(nameof(Impossible))]
        public void WhatCannotBeIsRefusedAndNothingChanges(int count, int[] rest)
        {
            WorldObjects objects = Empty();
            objects.Put(new WorldObject(ObjectKind.Glowbud, new Spot(20, 20)));

            Assert.Throws<InvalidDataException>(() => objects.Unpack(First, Written(count, rest)));

            Assert.AreEqual(ObjectKind.Glowbud, objects.All.Single().Kind);
        }

        [Test]
        public void TheWayTheyAreWrittenIsWhatTheseTestsForge()
        {
            WorldObjects objects = Empty();
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(33, 2)));
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(40, 1), 5));
            objects.Put(new WorldObject(ObjectKind.Chest, new Spot(34, 2)));

            byte[] expected = Written(3, new[] { Tree, 8, 1, 5, 0, Pot, 1, 2, 1, 0, Chest, 2, 2, 1, 0 }.Concat(ChestPart()).ToArray());
            Assert.AreEqual(expected, objects.Pack(Right));
            Assert.Throws<InvalidDataException>(() => objects.Unpack(Right, Changed(expected, bytes => bytes[0] = (byte)'C')), "another letter");
            Assert.Throws<InvalidDataException>(() => objects.Unpack(Right, Changed(expected, bytes => bytes[1] = 2)), "another version");
            objects.Unpack(Right, expected);
        }

        [Test]
        public void AThingThatIsAnotherObjectIsRefused()
        {
            WorldObjects objects = Empty();
            objects.Put(new WorldObject(ItemKind.Chair, new Spot(1, 1)));
            byte[] chair = objects.Pack(First);
            Assert.AreEqual((byte)ObjectKind.Chair, chair[4]);
            Assert.Throws<InvalidDataException>(() => objects.Unpack(First, Changed(chair, bytes => bytes[4] = (byte)ObjectKind.Lamp)));
            Assert.Throws<InvalidDataException>(() => objects.Unpack(First, Changed(chair, bytes => bytes[8] = 1 | 4)), "a chair with a name");
            byte[] named = Closed(chair.Take(chair.Length - 4).Concat(Wren.ToByteArray()));
            Assert.Throws<InvalidDataException>(() => objects.Unpack(First, Changed(named, bytes => bytes[8] = 1 | 4)), "a chair with a name, and the name is there");
        }

        [Test]
        public void NothingIsPutOutsideTheWorld()
        {
            WorldObjects objects = Empty();
            Assert.Throws<InvalidDataException>(() => objects.Unpack(Right, Written(1, Pot, 28, 1, 1, 0)));
            objects.Unpack(Right, Written(1, Pot, 27, 1, 1, 0));
            Assert.IsNotNull(objects[new Spot(59, 1)]);
        }

        // The file

        private static SavedWorld Reopened(SavedWorld world)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            return new Saves(disk).OpenWorld(Id).It;
        }

        private static SavedWorld Small()
        {
            var world = new SavedWorld(Id, "Old Harbour", new World(60, 50));
            foreach (WorldObject it in Furnished().All.ToArray())
                world.Objects.Put(it);
            WithAnOpenDoor(world.Objects);
            return world;
        }

        [Test]
        public void WhatStandsInAWorldIsInItsFile()
        {
            SavedWorld saved = Small();
            SavedWorld opened = Reopened(saved);

            Assert.AreEqual(Text(saved.Objects), Text(opened.Objects));
            Assert.AreEqual(Wren, opened.Objects[new Spot(7, 1)].PlacedBy);
            Assert.AreEqual(Guid.Empty, opened.Objects[new Spot(8, 1)].PlacedBy, "found");
            Assert.IsNull(opened.Plan, "Nobody made it.");
        }

        [Test]
        public void APipeMouthWithABlockInItIsSavedWithBoth()
        {
            var saved = new SavedWorld(Id, "Old Harbour", new World(60, 50));
            var mouth = new Spot(21, 5);
            saved.World[new Spot(20, 5)] = new Block(BlockKind.Stone);
            saved.Objects.Put(new WorldObject(ObjectKind.PipeMouth, mouth));
            saved.World[mouth] = default(Block).Placed(BlockKind.Stone);

            SavedWorld opened = Reopened(saved);

            Assert.AreEqual(saved.World[mouth], opened.World[mouth]);
            Assert.AreEqual(ObjectKind.PipeMouth, opened.Objects[mouth].Kind);
        }

        private static MadeWorld made;

        // Its seed is easy to find in a file.
        private const ulong Seed = 0xA1B2C3D4E5F60718;

        private static SavedWorld Made() => new SavedWorld(Id, "Old Harbour", made ??= WorldMaker.Make(Seed, WorldRecipe.First));

        [Test]
        public void AMadeWorldComesBackWithItsObjectsAndItsPlan()
        {
            SavedWorld saved = Made();
            Assert.AreEqual(made.Plan.Finds.Count, saved.Objects.All.Count());
            Assert.AreSame(made.World, saved.World);

            SavedWorld opened = Reopened(saved);

            Assert.AreEqual(Text(saved.Objects), Text(opened.Objects));
            StringAssert.Contains($"Seed={Seed}", Fields(made.Plan));
            Assert.AreEqual(Fields(made.Plan), Fields(opened.Plan));
            Assert.IsNull(made.Plan.Small, "only a Small World has that");
            Assert.AreEqual(made.Plan.SkyFrom, opened.World.SkyFrom);
            Assert.Throws<ArgumentNullException>(() => new SavedWorld(Id, "Old Harbour", (MadeWorld)null));
        }

        [Test]
        public void APlanThatCannotBeIsDamage()
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(Made(), Evening);
            byte[] file = disk.Files[Name], seed = BitConverter.GetBytes(Seed);
            int at = Enumerable.Range(0, file.Length - 8).Last(i => file[i] == seed[0] && file.Skip(i).Take(8).SequenceEqual(seed));
            // Behind the last find are two Spots. It is a kind, a Spot and a size.
            int lastFind = EndOfPlan(file, places: 1) - 16 - 13;
            Assert.AreEqual((byte)made.Plan.Finds.Last().Kind, file[lastFind]);

            void IsDamaged(string what, Action<byte[]> change)
            {
                disk.Files[Name] = Changed(file, change);
                Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => new Saves(disk).OpenWorld(Id), what).Why, what);
            }
            IsDamaged("another way of writing a Plan", bytes => bytes[at - 1] = 3);
            IsDamaged("a Plan where it says none", bytes => bytes[at - 1] = 0);
            IsDamaged("one column less", bytes => BitConverter.GetBytes(made.World.Width - 1).CopyTo(bytes, at + 12));
            IsDamaged("more columns than fit in the memory", bytes => BitConverter.GetBytes(int.MaxValue).CopyTo(bytes, at + 12));
            IsDamaged("a find of a newer game", bytes => bytes[lastFind] = 99);
            disk.Files[Name] = Changed(file, bytes => { });
            Assert.IsNotNull(new Saves(disk).OpenWorld(Id).It.Plan);
        }

        // Written by a GitHub run on 2026-12-24. Never make it again: it stands for what players already have.
        private const string ThirdWorld = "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";

        /// <summary>What is in that file: something of every kind of thing that version 3 can hold.</summary>
        private static SavedWorld Third()
        {
            var world = new SavedWorld(Id, "Old Harbour", new World(60, 50) { SkyFrom = 17 }, 3661);
            for (int x = 0; x < 60; x++)
                world.World[new Spot(x, 0)] = new Block(BlockKind.Stone);
            foreach (WorldObject it in Furnished().All.ToArray())
                world.Objects.Put(it);
            WithAnOpenDoor(world.Objects);
            world.Visits.Enter(new SavedCharacter(Wren, "Wren", new Bag()), Id);

            var chamber = new Chamber(new Area(1, 2, 3, 4), 5, true, false);
            chamber.Ledges.Add(new Area(6, 7, 8, 9));
            var plan = new WorldPlan
            {
                Seed = Seed, Attempt = 2, Surface = Enumerable.Range(100, 60).ToArray(), LayerBorder = Enumerable.Range(200, 60).ToArray(),
                Start = new Spot(1, 2), Belfry = new Area(3, 4, 5, 6), BelfryFloor = new Spot(7, 8),
                GrumpyBoxChest = new Spot(9, 10), LowNoteChest = new Spot(11, 12)
            };
            plan.Houses.Add(new Area(1, 1, 1, 1));
            plan.Reserved.Add(new Area(2, 2, 2, 2));
            plan.Entrances.Add(new Area(3, 3, 3, 3));
            plan.MobStretches.Add(new Area(4, 4, 4, 1));
            plan.SiltBeds.Add(new Area(5, 5, 5, 5));
            plan.StreamBeds.Add(new Area(6, 6, 6, 6));
            plan.Chambers.Add(chamber);
            plan.Ways.Add(new Way(new Area(7, 7, 7, 7), true));
            plan.Finds.Add(new Find(FindKind.Tree, new Spot(3, 1), 7));
            typeof(SavedWorld).GetProperty(nameof(SavedWorld.Plan)).SetValue(world, plan);
            return world;
        }

        [Test]
        public void AWorldOfTheThirdVersionStillOpens()
        {
            SavedWorld expected = Third();
            SavedWorld opened = new Saves(new PretendDisk(new Dictionary<string, byte[]> { [Name] = Convert.FromBase64String(ThirdWorld) })).OpenWorld(Id).It;

            Assert.AreEqual(("Old Harbour", 3661L), (opened.Name, opened.SecondsPlayed));
            Assert.AreEqual(Text(expected.Objects), Text(opened.Objects));
            Assert.AreEqual(Wren, opened.Objects[new Spot(7, 1)].PlacedBy);
            Assert.AreEqual(Fields(expected.Plan), Fields(opened.Plan));
            Assert.AreEqual(BlockKind.Stone, opened.World[new Spot(59, 0)].Kind);
            Assert.AreEqual(17, opened.World.SkyFrom);
            LandFactsTests.AssertIsAllSunkCity(opened.World);
        }

        private static void IsDamaged(byte[] file, string what)
        {
            var disk = new PretendDisk(new Dictionary<string, byte[]> { [Name] = file });
            Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => new Saves(disk).OpenWorld(Id), what).Why, what);
        }

        private static byte[] FileOf(SavedWorld world)
        {
            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            return disk.Files[Name];
        }

        [Test]
        public void APlanWithFewerThanNoneOfSomethingIsDamage()
        {
            SavedWorld world = Third();
            foreach (IList list in new IList[] { world.Plan.Houses, world.Plan.Reserved, world.Plan.Entrances, world.Plan.MobStretches,
                world.Plan.SiltBeds, world.Plan.StreamBeds, world.Plan.Chambers, world.Plan.Ways, world.Plan.Finds })
                list.Clear();
            byte[] file = FileOf(world);

            // Nine empty lists and two Spots are the end of the Plan.
            for (int list = 1; list <= 9; list++)
            {
                int at = EndOfPlan(file) - 16 - 4 * list;
                Assert.AreEqual(0, BitConverter.ToInt32(file, at));
                IsDamaged(Changed(file, bytes => BitConverter.GetBytes(-1).CopyTo(bytes, at)), $"list {list} from the end");
            }
        }

        [Test]
        public void YesAndNoInAPlanAreOneAndNothingAndAllElseIsDamage()
        {
            byte[] file = FileOf(Third());
            // Before the end of the Plan: the find with its count, the way, their count, the ledge with its count, the chamber's two.
            int shaft = EndOfPlan(file) - 16 - 17 - 1, small = shaft - 16 - 4 - 20 - 1, upper = small - 1;
            Assert.AreEqual((1, 0, 1), ((int)file[shaft], (int)file[small], (int)file[upper]));

            foreach (int at in new[] { shaft, small, upper })
                foreach (byte wrong in new byte[] { 2, 255 })
                    IsDamaged(Changed(file, bytes => bytes[at] = wrong), $"{wrong} at {at}");
        }

        [Test]
        public void ObjectsOfOneChunkTwiceOrNotInOrderAreDamage()
        {
            var world = new SavedWorld(Id, "Old Harbour", new World(60, 50));
            world.Objects.Put(new WorldObject(ObjectKind.Pot, new Spot(1, 1)));
            world.Objects.Put(new WorldObject(ObjectKind.Pot, new Spot(33, 1)));
            world.Objects.Put(new WorldObject(ObjectKind.Pot, new Spot(1, 33)));
            var disk = new PretendDisk();
            new Saves(disk).Save(world, Evening);
            byte[] file = disk.Files[Name];

            byte[] Part(Chunk chunk)
            {
                byte[] packed = world.Objects.Pack(chunk);
                return new[] { (byte)chunk.X, (byte)0, (byte)chunk.Y, (byte)0 }.Concat(BitConverter.GetBytes(packed.Length)).Concat(packed).ToArray();
            }
            byte[] End(int count, params Chunk[] chunks) => BitConverter.GetBytes(count).Concat(chunks.SelectMany(Part)).Append((byte)0).Concat(NoFinds).ToArray();
            byte[] start = file.Take(file.Length - 4 - End(3, First, Right, Above).Length).ToArray();
            Assert.AreEqual(file, Closed(start.Concat(End(3, First, Right, Above))), "This is how they are written.");

            foreach (byte[] end in new[] { End(3, Right, First, Above), End(3, First, Above, Right), End(3, First, First, Right), End(4, First, Right, Above), End(2, First, Right, Above) })
            {
                disk.Files[Name] = Closed(start.Concat(end));
                Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => new Saves(disk).OpenWorld(Id)).Why);
            }
            // A tree of the first Chunk where the pot of the one above it is.
            IEnumerable<byte> FirstPart(byte[] packed) => new byte[4].Concat(BitConverter.GetBytes(packed.Length)).Concat(packed);
            disk.Files[Name] = Closed(start.Concat(BitConverter.GetBytes(2)).Concat(FirstPart(Written(1, Tree, 1, 31, 3, 0))).Concat(Part(Above)).Append((byte)0).Concat(NoFinds));
            Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => new Saves(disk).OpenWorld(Id)).Why, "in each other's way");
            // The first Chunk twice, though there is room for both pots.
            disk.Files[Name] = Closed(start.Concat(BitConverter.GetBytes(2)).Concat(Part(First)).Concat(FirstPart(Written(1, Pot, 5, 1, 1, 0))).Append((byte)0).Concat(NoFinds));
            Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => new Saves(disk).OpenWorld(Id)).Why, "twice");
            IsDamaged(Closed(start.Concat(End(-1))), "fewer than none");
            // Though nothing stands there.
            foreach (Chunk outside in new[] { new Chunk(2, 0), new Chunk(0, 2) })
                IsDamaged(Closed(start.Concat(End(1, outside))), $"{outside} is not in this World");
            // What follows this number is as it should be, so nothing else can be wrong.
            disk.Files[Name] = Closed(start.Concat(End(1, Above).SkipLast(1 + NoFinds.Length)).Append((byte)3).Concat(NoFinds));
            Assert.AreEqual(SaveRefusal.Damaged, Assert.Throws<SaveRefusedException>(() => new Saves(disk).OpenWorld(Id)).Why, "a Plan of another kind");

            disk.Files[Name] = Closed(start.Concat(End(1, Above)));
            Assert.AreEqual(new Spot(1, 33), new Saves(disk).OpenWorld(Id).It.Objects.All.Single().Spot);
        }
    }
}
