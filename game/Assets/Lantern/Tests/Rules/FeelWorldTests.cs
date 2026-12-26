using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The fixed World of the first evening: docs/sandbox/first-playtest-world.md, section 1.</summary>
    public sealed class FeelWorldTests
    {
        private SavedWorld feel;
        private World world;
        private WorldObjects objects;

        [SetUp]
        public void TheWorld()
        {
            feel = FeelWorld.New(Guid.NewGuid(), "Feel");
            world = feel.World;
            objects = feel.Objects;
        }

        [Test]
        public void TheGamesTextIsTheSheets()
        {
            string[] sheet = SheetRows();
            string[] game = FeelWorld.Text.Split('\n').Select(line => line.TrimEnd('\r')).ToArray();

            Assert.AreEqual(100, sheet.Length, "rows in the sheet");
            for (int i = 0; i < sheet.Length; i++)
                Assert.AreEqual(sheet[i], i < game.Length ? game[i] : null, $"row {i + 1} from the top: paste the sheet's block into FeelWorld.Text.cs");
            Assert.AreEqual(sheet.Length, game.Length);
        }

        [Test]
        public void EveryMarkOfTheSheetIsInTheWorldAndNothingElse()
        {
            Assert.AreEqual(200, world.Width);
            Assert.AreEqual(100, world.Height);
            string[] sheet = SheetRows();
            for (int y = 0; y < 100; y++)
            {
                var drawn = new char[200];
                for (int x = 0; x < 200; x++)
                    drawn[x] = MarkAt(new Spot(x, y));
                Assert.AreEqual(sheet[99 - y], $"{y:00}  {new string(drawn)}", $"row {y}");
            }
        }

        [Test]
        public void WhatStandsThereIsWholeAndEachThingOnce()
        {
            var expected = new Dictionary<ObjectKind, int>
            {
                { ObjectKind.Start, 1 }, { ObjectKind.Tree, 4 }, { ObjectKind.Lamp, 7 }, { ObjectKind.Hook, 20 },
                { ObjectKind.Door, 4 }, { ObjectKind.Table, 2 }, { ObjectKind.Chair, 2 }, { ObjectKind.Chest, 1 },
                { ObjectKind.Workbench, 1 }, { ObjectKind.Bed, 1 }
            };

            CollectionAssert.AreEquivalent(expected, objects.All.GroupBy(it => it.Kind).ToDictionary(kind => kind.Key, kind => kind.Count()));
            Assert.IsTrue(objects.All.Where(it => it.Kind == ObjectKind.Tree).All(tree => tree.Height == 5), "five high");
        }

        [Test]
        public void WhatOnlyPlayersPutDownCanBeTakenBackAndTheRestIsTheWorlds()
        {
            var theWorlds = new[] { ObjectKind.Start, ObjectKind.Lamp, ObjectKind.Hook, ObjectKind.Tree };
            foreach (WorldObject it in objects.All)
                Assert.AreEqual(theWorlds.Contains(it.Kind), it.IsOfTheWorld, $"{it}");
        }

        [Test]
        public void TheBackWallsAreAsTheSheetSays()
        {
            for (int x = 0; x < 200; x++)
                for (int y = 0; y < 100; y++)
                {
                    bool isPit = x >= 78 && x <= 91 && y >= 41 && y <= 50;
                    bool isRoom = (x >= 151 && x <= 160 || x >= 165 && x <= 174) && y >= 51 && y <= 55;
                    WallKind wall = isRoom ? WallKind.BuiltTimber : y <= 50 && !isPit ? WallKind.Stone : WallKind.None;
                    Assert.AreEqual(wall, world[new Spot(x, y)].Wall, $"at ({x}, {y})");
                }
            Assert.AreEqual(41, world.SkyFrom, "the pit's floor sees the sky");
            Assert.AreEqual(41, world.LowestGround);
        }

        [Test]
        public void WhoeverStartsStandsBesideTheFirstLamp()
        {
            Body body = Waking.Place(world, objects, new Spot[0], 0.8f, 0.8f);

            Assert.AreEqual(ObjectKind.Start, objects[new Spot(6, 51)]?.Kind);
            Assert.AreEqual(11.5f, body.X, 0.01f, "at the lamp's right");
            Assert.AreEqual(51.4f, body.Y, 0.01f, "on the ground");
            Assert.AreEqual(BlockKind.None, world[new Spot(11, 51)].Kind);
            Assert.AreNotEqual(BlockKind.None, world[new Spot(11, 50)].Kind);
        }

        [Test]
        public void TheFirstRoomIsARoom()
        {
            RoomReport report = RoomCheck.FromDoor(world, objects, new Spot(150, 51), 155f).Report;

            Assert.IsTrue(report.IsRoom, $"{report.PassedCount} of 8, gap {report.NearestGap}, wall {report.NearestMissingBack}");
            Assert.AreEqual(50, report.Size);
            Assert.AreEqual(5, report.Height);
        }

        [Test]
        public void TheSecondRoomLacksOneBlockAndNothingElse()
        {
            var gap = new Spot(169, 56);
            // Asked at its right door. At its left one the way between the two rooms, open above, is the smaller side and is
            // told instead (ticket-rooms.md, which side of a door), until the gap here is closed.
            RoomReport report = RoomCheck.FromDoor(world, objects, new Spot(175, 51), 170f).Report;

            Assert.IsFalse(report.WallsClosed);
            Assert.AreEqual(gap, report.NearestGap);

            world[gap] = new Block(BlockKind.HouseTimber, wall: world[gap].Wall);
            foreach (int door in new[] { 164, 175 })
            {
                report = RoomCheck.FromDoor(world, objects, new Spot(door, 51), 170f).Report;
                Assert.IsTrue(report.IsRoom, $"door {door}: {report.PassedCount} of 8, gap {report.NearestGap}, wall {report.NearestMissingBack}");
                Assert.AreEqual(50, report.Size);
            }
        }

        [Test]
        public void TheCaveIsDarkUntilALampStandsAtTheFootOfTheShaft()
        {
            var light = new Light(world, world.SkyFrom);
            var lamps = objects.All.Where(it => it.Type.Shines > 0).Select(it => LightSource.Lamp(it.Spot)).ToList();
            var corner = new Spot(120, 30);
            light.Update(corner, 40, 30, lamps, Light.DaylightInTheBright);
            var chamber = new List<Spot>();
            for (int x = 135; x <= 148; x++)
                for (int y = 35; y <= 43; y++)
                    if (world[new Spot(x, y)].Kind == BlockKind.None)
                        chamber.Add(new Spot(x, y));

            Assert.AreEqual(14 * 9, chamber.Count, "the chamber is open");
            foreach (Spot spot in chamber)
                Assert.AreEqual(0, light[spot], $"dark at {spot}");

            objects.Put(new WorldObject(ItemKind.Lamp, new Spot(130, 35)));
            lamps.Add(LightSource.Lamp(new Spot(130, 35)));
            light.Update(corner, 40, 30, lamps, Light.DaylightInTheBright);

            Assert.AreEqual(Light.Full, light[new Spot(130, 35)]);
            Assert.Greater(light[new Spot(135, 36)], 0, "the mouth of the chamber");
            // One lamp there does not light the whole chamber: it shines 12 Blocks and the far side is farther.
            Assert.AreEqual(0, light[new Spot(148, 35)], "the far side");

            // One in the middle of it does.
            lamps[lamps.Count - 1] = LightSource.Lamp(new Spot(141, 35));
            light.Update(corner, 40, 30, lamps, Light.DaylightInTheBright);
            Assert.Greater(light[new Spot(135, 35)], 0, "the near end");
            Assert.Greater(light[new Spot(148, 35)], 0, "the far end");
        }

        [Test]
        public void NoLooseGroundHangsInTheAir()
        {
            for (int x = 0; x < 200; x++)
                for (int y = 0; y < 100; y++)
                    Assert.IsEmpty(LooseGround.Above(world, new Spot(x, y), objects), $"over ({x}, {y})");
        }

        [Test]
        public void TheOrganIsTiedToTheThreadAndBothStandOnGround()
        {
            Trap thread = feel.Traps.All.Single(trap => trap.Kind == TrapKind.TripThread);
            Trap organ = feel.Traps.All.Single(trap => trap.Kind == TrapKind.PinOrgan);

            Assert.AreEqual(2, feel.Traps.All.Count);
            Assert.AreEqual((new Spot(179, 35), new Spot(179, 38)), (thread.At, thread.End));
            Assert.AreEqual(new Spot(172, 35), organ.At);
            Assert.IsTrue(organ.FacesRight);
            Assert.AreEqual(thread.Number, organ.TiedTo);
            Assert.AreNotEqual(BlockKind.None, world[new Spot(172, 34)].Kind);
            Assert.AreNotEqual(BlockKind.None, world[new Spot(179, 34)].Kind);
        }

        private bool CarriesFeet(int x, int y)
        {
            Block block = world[new Spot(x, y)];
            return block.Kind != BlockKind.None && !block.IsOff;
        }

        private bool IsSolid(int x, int y)
        {
            Block block = world[new Spot(x, y)];
            return block.Kind != BlockKind.None && !block.IsOff && block.Shape != BlockShape.Platform;
        }

        [Test]
        public void TheLedgeAtStationTwoIsOutOfReachOfAJump()
        {
            const int ledgeTop = 58;
            for (int x = 37; x <= 42; x++)
                Assert.IsTrue(CarriesFeet(x, 57), $"ledge at ({x}, 57)");
            Assert.AreEqual(ObjectKind.Lamp, objects[new Spot(39, 58)]?.Kind);
            Assert.AreEqual(ObjectKind.Hook, objects[new Spot(39, 62)]?.Kind);

            // Nowhere below on Station 2 or on Station 3's lowest platform can jump 3.5 up to feet 58.
            for (int x = 26; x <= 46; x++)
                for (int y = 51; y <= 55; y++)
                    if (CarriesFeet(x, y - 1) && !IsSolid(x, y) && !IsSolid(x, y + 1))
                        Assert.Greater(ledgeTop - y, 3.5f, $"reachable by jump from ({x}, {y})");

            // A friend standing on (46, 54) is within Tether reach (6) from the ledge edge (42, 58), while (48, 59)'s
            // top platform (feet 60 >= 58) lets the first player drop across onto (42, 58).
            Assert.AreEqual(BlockShape.Platform, world[new Spot(46, 53)].Shape);
            Assert.AreEqual(BlockShape.Platform, world[new Spot(48, 59)].Shape);
            double dx = 46.5 - 42.5, dy = 58.4 - 54.4;
            Assert.LessOrEqual(dx * dx + dy * dy, 6.0 * 6.0);
        }

        [Test]
        public void TheDeepPocketUnderTheCellarHasAWayOut()
        {
            Assert.AreEqual(BlockKind.ColdIronOre, world[new Spot(174, 23)].Kind);
            Assert.AreEqual(BlockKind.HardStone, world[new Spot(172, 22)].Kind);
            Assert.AreEqual(BlockKind.BrassOre, world[new Spot(178, 25)].Kind);
            Assert.AreEqual(ObjectKind.Lamp, objects[new Spot(173, 28)]?.Kind);
            Assert.AreEqual(ObjectKind.Hook, objects[new Spot(175, 29)]?.Kind);
            Assert.AreEqual(ObjectKind.Lamp, objects[new Spot(189, 35)]?.Kind);

            var light = new Light(world, world.SkyFrom);
            var lamps = objects.All.Where(it => it.Type.Shines > 0).Select(it => LightSource.Lamp(it.Spot)).ToList();
            light.Update(new Spot(165, 20), 32, 26, lamps, Light.DaylightInTheBright);
            Assert.GreaterOrEqual(light[new Spot(174, 24)], Light.Full, "the pocket floor is lit");
            Assert.Greater(light[new Spot(170, 35)], 0, "the pocket's light spills into the cellar");

            // Jump-3 BFS from the deep floor (174, 24) reaches Cellar 10 (170, 35) and the surface (193, 51) without tools.
            bool Standable(int x, int y) => x >= 2 && x < 198 && y >= 2 && y < 99
                && CarriesFeet(x, y - 1) && !IsSolid(x, y) && !IsSolid(x, y + 1);
            var start = new Spot(174, 24);
            Assert.IsTrue(Standable(start.X, start.Y));
            var seen = new HashSet<Spot> { start };
            var queue = new Queue<Spot>(seen);
            while (queue.Count > 0)
            {
                Spot at = queue.Dequeue();
                if (world[new Spot(at.X, at.Y - 1)].Shape == BlockShape.Platform)
                    for (int ry = at.Y - 1; ry >= 1; ry--)
                    {
                        var below = new Spot(at.X, ry);
                        if (Standable(at.X, ry) && seen.Add(below))
                            queue.Enqueue(below);
                        if (IsSolid(at.X, ry - 1))
                            break;
                    }
                for (int up = 0; up <= 3; up++)
                {
                    if (IsSolid(at.X, at.Y + up) || IsSolid(at.X, at.Y + up + 1))
                        break;
                    for (int side = -1; side <= 1; side++)
                    {
                        int nx = at.X + side;
                        if (IsSolid(nx, at.Y + up) || IsSolid(nx, at.Y + up + 1))
                            continue;
                        for (int ry = at.Y + up; ry >= 1; ry--)
                        {
                            var land = new Spot(nx, ry);
                            if (Standable(nx, ry) && seen.Add(land))
                                queue.Enqueue(land);
                            if (IsSolid(nx, ry - 1))
                                break;
                        }
                    }
                }
            }

            Assert.IsTrue(seen.Contains(new Spot(170, 35)), "climbs out of the pocket to Cellar 10");
            Assert.IsTrue(seen.Contains(new Spot(193, 51)), "climbs out of Cellar 10 to the surface");
        }

        [TestCase("a mark nobody knows", "EE....S.....", "EE....Q.....")]
        [TestCase("half a table", "D.L.AA.C...D..D", "D.L.A..C...D..D")]
        [TestCase("a thread with no upper end", "#...........t................##EE", "#............................##EE")]
        [TestCase("a row cut short", "EE\n98", "E\n98")]
        public void AWrongTextIsRefused(string what, string from, string to)
        {
            string text = FeelWorld.Text.Replace("\r\n", "\n");
            string changed = text.Replace(from, to);

            Assert.AreNotEqual(text, changed, "the change is in the text");
            Assert.Throws<FormatException>(() => FeelWorld.Read(Guid.NewGuid(), "Feel", changed), what);
        }

        [Test]
        public void ItIsSavedAndOpenedAsItWas()
        {
            var id = Guid.NewGuid();
            SavedWorld made = FeelWorld.New(id, "Feel");
            var disk = new PretendDisk();
            new Saves(disk).Save(made, new DateTime(2026, 12, 26, 12, 0, 0, DateTimeKind.Utc));
            SavedWorld opened = new Saves(disk).OpenWorld(id).It;

            Assert.AreEqual(made.World.SkyFrom, opened.World.SkyFrom);
            Assert.AreEqual(made.World.LowestGround, opened.World.LowestGround);
            foreach (Chunk chunk in made.World.Chunks)
            {
                CollectionAssert.AreEqual(made.World.Pack(chunk), opened.World.Pack(chunk), $"Blocks of {chunk}");
                CollectionAssert.AreEqual(made.Objects.Pack(chunk), opened.Objects.Pack(chunk), $"objects of {chunk}");
            }
            CollectionAssert.AreEqual(made.Traps.All.Select(trap => (trap.Number, trap.Kind, trap.At, trap.End, trap.TiedTo)),
                opened.Traps.All.Select(trap => (trap.Number, trap.Kind, trap.At, trap.End, trap.TiedTo)));
        }

        // The sheet's own key. K is a workbench here, not the cactus of WorldText.
        private char MarkAt(Spot spot)
        {
            foreach (Trap trap in feel.Traps.All)
            {
                if (trap.Kind == TrapKind.PinOrgan && trap.At.Equals(spot))
                    return 'P';
                if (trap.Kind == TrapKind.TripThread && spot.X == trap.At.X && spot.Y >= trap.At.Y && spot.Y <= trap.End.Y)
                    return spot.Y == trap.At.Y || spot.Y == trap.End.Y ? 't' : ':';
            }
            switch (objects[spot]?.Kind)
            {
                case ObjectKind.Start: return 'S';
                case ObjectKind.Lamp: return 'L';
                case ObjectKind.Hook: return 'o';
                case ObjectKind.Tree: return 'T';
                case ObjectKind.Door: return 'D';
                case ObjectKind.Table: return 'A';
                case ObjectKind.Chair: return 'C';
                case ObjectKind.Chest: return 'c';
                case ObjectKind.Workbench: return 'K';
                case ObjectKind.Bed: return 'B';
                case null: break;
                default: return '?';
            }
            Block block = world[spot];
            if (block.Shape == BlockShape.Platform)
                return block.Kind == BlockKind.Timber ? '-' : '?';
            if (block.Shape != BlockShape.Full)
                return '?';
            switch (block.Kind)
            {
                case BlockKind.None: return '.';
                case BlockKind.Frame: return 'E';
                case BlockKind.Stone: return '#';
                case BlockKind.MeadowSoil: return 'd';
                case BlockKind.Rubble: return 'r';
                case BlockKind.Silt: return 's';
                case BlockKind.HardStone: return 'h';
                case BlockKind.BrassOre: return 'v';
                case BlockKind.ColdIronOre: return 'i';
                case BlockKind.HouseTimber: return 'w';
                default: return '?';
            }
        }

        // The block marked feel_world, as it stands in the sheet.
        private static string[] SheetRows([CallerFilePath] string here = "")
        {
            for (var folder = new FileInfo(Path.GetFullPath(here)).Directory; folder != null; folder = folder.Parent)
            {
                string file = Path.Combine(folder.FullName, "docs", "sandbox", "first-playtest-world.md");
                if (File.Exists(file))
                    return File.ReadAllLines(file).SkipWhile(line => !line.StartsWith("```text feel_world")).Skip(1)
                        .TakeWhile(line => !line.StartsWith("```")).ToArray();
                if (Directory.Exists(Path.Combine(folder.FullName, "game", "Assets")))
                    Assert.Fail($"{file} is missing.");
            }
            Assert.Ignore("The sources are not here, so there is no sheet to compare with.");
            return null;
        }
    }
}
