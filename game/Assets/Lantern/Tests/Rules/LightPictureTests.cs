using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The light picture: for each cell in view how much day, how much lamp, and how deep in the ground.</summary>
    public sealed class LightPictureTests
    {
        private const int Bright = 10, Dim = 3;
        // Ground of Stone up to this row, with open sky above it.
        private const int Surface = 50;

        private World world;
        private LightPicture picture;
        private readonly HashSet<Chunk> missing = new HashSet<Chunk>();
        private readonly List<ShiningPlayer> players = new List<ShiningPlayer>();
        private readonly List<LightSource> lamps = new List<LightSource>();
        private (Spot Corner, int Width, int Height) changed;

        [SetUp]
        public void SetUp()
        {
            world = new World(200, 120) { SkyFrom = 8 };
            for (int y = 0; y <= Surface; y++)
                for (int x = 0; x < world.Width; x++)
                    Set(x, y, BlockKind.Stone, WallKind.Stone);
            missing.Clear();
            players.Clear();
            lamps.Clear();
            picture = new LightPicture(world, chunk => !missing.Contains(chunk));
        }

        private void Set(int x, int y, BlockKind kind, WallKind wall = WallKind.None) =>
            world[new Spot(x, y)] = new Block(kind, wall: wall);

        // A room deep in the ground, where no day comes.
        private void Cave(int left = 70, int bottom = 14, int right = 130, int top = 30)
        {
            for (int y = bottom; y <= top; y++)
                for (int x = left; x <= right; x++)
                    Set(x, y, BlockKind.None, WallKind.Stone);
        }

        // A view of 24 by 14 Blocks round this place.
        private static Picture View(float x, float y) => new Picture(x, y, 24, 14);

        private void Look(float x, float y, int daylight = Bright) => changed = picture.Update(View(x, y), players, lamps, daylight);

        private (int Day, int Lamp, int Deep) At(int x, int y)
        {
            var cell = picture[new Spot(x, y)];
            return (cell.Day, cell.Lamp, cell.Deep);
        }

        private static ShiningPlayer Player(int id, float x, float y, int light = 0) =>
            new ShiningPlayer(id, new Body(x, y, 0.6f, 1.4f), light, 9);

        [Test]
        public void TheOpenSkyIsFullDayAndGroundSinksIntoTheDarkPastOneBlockIn()
        {
            Look(100, 50);
            Assert.AreEqual((255, 0, 0), At(100, Surface + 1));
            Assert.AreEqual((255, 0, 0), At(100, Surface));
            Assert.AreEqual(67, At(100, Surface - 1).Deep);
            Assert.AreEqual(135, At(100, Surface - 2).Deep);
            Assert.AreEqual(189, At(100, Surface - 3).Deep);
            Assert.AreEqual(189, At(100, Surface - 7).Deep);
        }

        [Test]
        public void AHoleOnASlantIsAsFarAsItIs()
        {
            Set(100, 40, BlockKind.None, WallKind.Stone);
            Look(100, 45);
            Assert.AreEqual(0, At(101, 40).Deep);
            Assert.AreEqual(28, At(101, 41).Deep);
            Assert.AreEqual(67, At(102, 40).Deep);
        }

        [Test]
        public void TheFrameNeverSinksAndAPlatformIsAir()
        {
            Set(100, 40, BlockKind.Frame, WallKind.Stone);
            world[new Spot(90, 40)] = new Block(BlockKind.Timber, BlockShape.Platform, WallKind.Stone);
            Look(95, 45);
            Assert.AreEqual(0, At(100, 40).Deep);
            Assert.AreEqual(0, At(90, 40).Deep);
            Assert.AreEqual(0, At(91, 40).Deep);
        }

        [Test]
        public void APlayersOwnLightShinesAsFarAsTheirLight()
        {
            Cave();
            players.Add(Player(1, 100.5f, 20.5f));
            Look(100, 22);
            Assert.AreEqual((0, 213, 0), At(100, 20));
            Assert.AreEqual(0, At(105, 20).Lamp);
            players[0] = Player(1, 100.5f, 20.5f, 9);
            Look(100, 22);
            Assert.AreEqual((0, 255, 0), At(100, 20));
            Assert.AreEqual(170, At(105, 20).Lamp);
        }

        [Test]
        public void AFriendsLightOutsideTheViewReachesIntoIt()
        {
            Cave(20, 14, 180, 30);
            Look(100, 22);
            int edge = picture.Corner.X;
            Assert.AreEqual(0, At(edge, 20).Lamp);
            players.Add(Player(2, edge - 2.5f, 20.5f, 9));
            Look(100, 22);
            Assert.Greater(At(edge, 20).Lamp, 0);
            // Gone, and the dark comes back.
            players.Clear();
            Look(100, 22);
            Assert.AreEqual(0, At(edge, 20).Lamp);
        }

        [Test]
        public void ALampOutsideTheViewReachesIntoIt()
        {
            Cave(20, 14, 180, 30);
            Look(100, 22);
            int edge = picture.Corner.X + picture.Width - 1;
            lamps.Add(LightSource.Lamp(new Spot(edge + 9, 20)));
            Look(100, 22);
            Assert.AreEqual(128, At(edge - 1, 20).Lamp);
        }

        [Test]
        public void TheLampsOfAWorldAreItsLitLampsItsStuckFlamesAndItsHungLamps()
        {
            var objects = new WorldObjects(world);
            objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(100, Surface + 1)));
            objects.Put(new WorldObject(ObjectKind.Chest, new Spot(104, Surface + 1)));
            var flames = new StuckFlames();
            Assert.IsTrue(flames.Stick(world, 1, new Spot(90, Surface), CellSide.Top, 0));
            var hung = new[] { new HungLamp(1, 110.5f, 60.5f, 0) };
            CollectionAssert.AreEquivalent(
                new[] { new Spot(100, Surface + 1), new Spot(90, Surface + 1), new Spot(110, 60) },
                LightPicture.Lamps(world, objects, flames, hung).Select(source => source.At).ToArray());
            CollectionAssert.AreEquivalent(new[] { new Spot(100, Surface + 1) },
                LightPicture.Lamps(world, objects).Select(source => source.At).ToArray());
        }

        [Test]
        public void GroundThatHasNotComeIsDarkUntilItComes()
        {
            missing.Add(new Chunk(2, 1));
            lamps.Add(LightSource.Lamp(new Spot(90, Surface + 2)));
            Look(100, 50);
            Assert.AreEqual((0, 0, 255), At(90, Surface + 2));
            Assert.AreEqual((0, 0, 255), At(95, Surface - 5));
            Assert.AreEqual(255, At(97, Surface + 1).Day);
            // Nothing of the World changes by it: only that it is here.
            missing.Clear();
            Look(100, 50);
            Assert.AreEqual(255, At(90, Surface + 2).Lamp);
            Assert.AreEqual(255, At(90, Surface + 2).Day);
            Assert.AreEqual(189, At(95, Surface - 5).Deep);
            missing.Add(new Chunk(2, 1));
            Look(100, 50);
            Assert.AreEqual((0, 0, 255), At(90, Surface + 2));
        }

        [Test]
        public void DarknessIsOneBytePerCellWithTheStrongerLightWinning()
        {
            Cave();
            players.Add(Player(1, 100.5f, 20.5f));
            Look(100, 22);
            int at = (20 - picture.Corner.Y) * picture.Width + 100 - picture.Corner.X;
            Assert.AreEqual(42, picture.Darkness[at]);
            Assert.AreEqual(255, picture.Darkness[at + 5]);
            lamps.Add(LightSource.Lamp(new Spot(100, 20)));
            Look(100, 22);
            Assert.AreEqual(0, picture.Darkness[at]);
            Look(100, 50, Dim);
            Assert.AreEqual(0, picture.Darkness[(51 - picture.Corner.Y) * picture.Width + 100 - picture.Corner.X]);
        }

        [Test]
        public void EvenSolidUnlitGroundChangesWhenItsChunkComesAndGoes()
        {
            missing.Add(new Chunk(2, 0));
            Look(95, 20);
            Assert.AreEqual((0, 0, 255), At(95, 20));
            missing.Clear();
            Look(95, 20);
            Assert.AreEqual((0, 0, 189), At(95, 20));
            Assert.AreEqual(0, picture.WorkedOut);
            missing.Add(new Chunk(2, 0));
            Look(95, 20);
            Assert.AreEqual((0, 0, 255), At(95, 20));
        }

        [Test]
        public void AHiddenLampCannotLightTheChunkNextDoor()
        {
            Cave();
            missing.Add(new Chunk(2, 0));
            lamps.Add(LightSource.Lamp(new Spot(95, 20)));
            Look(100, 20);
            Assert.AreEqual(0, At(96, 20).Lamp);
            missing.Clear();
            Look(100, 20);
            Assert.AreEqual(255, At(96, 20).Lamp);
        }

        [Test]
        public void AFrameReplacesSolidGroundWithoutChangingTheLight()
        {
            Look(100, 20);
            Set(100, 20, BlockKind.Frame, WallKind.Stone);
            Look(100, 20);
            Assert.AreEqual((0, 0, 0), At(100, 20));
            Assert.AreEqual((new Spot(100, 20), 1, 1), changed);
            Assert.AreEqual(0, picture.WorkedOut);
        }

        [Test]
        public void NoDayComesOutOfGroundThatHasNotCome()
        {
            // All has a back wall but the Chunk at (2, 1), which reads as open air while it has not come.
            for (int y = 0; y < world.Height; y++)
                for (int x = 0; x < world.Width; x++)
                    Set(x, y, BlockKind.None, WallKind.Stone);
            for (int y = 32; y < 64; y++)
                for (int x = 64; x < 96; x++)
                    Set(x, y, BlockKind.None);
            missing.Add(new Chunk(2, 1));
            Look(100, 50);
            Assert.AreEqual(0, At(96, 50).Day);
            missing.Clear();
            Look(100, 50);
            Assert.Greater(At(96, 50).Day, 0);
        }

        [Test]
        public void TheGroundBesideWhatHasNotComeDoesNotShowAnEdge()
        {
            missing.Add(new Chunk(2, 1));
            // The World reads air there, as a Guest's does.
            for (int y = 32; y < 64; y++)
                for (int x = 64; x < 96; x++)
                    Set(x, y, BlockKind.None);
            Look(100, 45);
            Assert.AreEqual(189, At(96, 40).Deep);
        }

        [Test]
        public void TheDaysLightIsOneNumberAndTheOpenSkyIsFullInTheDimToo()
        {
            // A shed with a back wall under a thick roof, open at its ends.
            for (int x = 100; x < 130; x++)
                for (int y = Surface + 1; y <= Surface + 5; y++)
                    if (y > Surface + 3)
                        Set(x, y, BlockKind.Stone);
                    else
                        Set(x, y, BlockKind.None, WallKind.BuiltTimber);
            Look(110, 52, Bright);
            Assert.AreEqual(255, At(90, Surface + 1).Day);
            int far = At(106, Surface + 1).Day;
            Assert.Greater(far, 0);
            Look(110, 52, Dim);
            Assert.AreEqual(255, At(90, Surface + 1).Day);
            Assert.Less(At(106, Surface + 1).Day, far);
            Look(110, 52, 0);
            Assert.AreEqual(0, At(90, Surface + 1).Day);
        }

        [Test]
        public void WithNothingNewNothingIsDone()
        {
            Cave();
            players.Add(Player(1, 100.5f, 20.5f, 5));
            lamps.Add(LightSource.Lamp(new Spot(90, 20)));
            Look(100, 22);
            Assert.AreEqual((picture.Corner, picture.Width, picture.Height), changed);
            Assert.Greater(picture.WorkedOut, 0);
            Look(100, 22);
            Assert.AreEqual(0, picture.WorkedOut);
            Assert.AreEqual(default((Spot, int, int)), changed);
        }

        [Test]
        public void APlayerOnTheLineBetweenTwoCellsDoesNotMakeTheLightJump()
        {
            Cave();
            players.Add(Player(1, 100.9f, 20.5f));
            Look(100, 22);
            foreach (float x in new[] { 101.1f, 100.9f, 101.2f, 100.8f })
            {
                players[0] = Player(1, x, 20.5f);
                Look(100, 22);
                Assert.AreEqual(0, picture.WorkedOut, $"at {x}");
            }
            // A quarter of a Block beyond its cell it goes over, and stays there on the way back.
            players[0] = Player(1, 101.3f, 20.5f);
            Look(100, 22);
            Assert.Greater(picture.WorkedOut, 0);
            Assert.AreEqual(213, At(101, 20).Lamp);
            foreach (float x in new[] { 101.1f, 100.9f, 100.8f })
            {
                players[0] = Player(1, x, 20.5f);
                Look(100, 22);
                Assert.AreEqual(0, picture.WorkedOut, $"at {x}");
            }
        }

        [Test]
        public void APlayerGoesOverOnALineUpAndDownToo()
        {
            Cave();
            players.Add(Player(1, 100.5f, 20.9f));
            Look(100, 22);
            players[0] = Player(1, 100.5f, 21.2f);
            Look(100, 22);
            Assert.AreEqual(0, picture.WorkedOut);
            players[0] = Player(1, 100.5f, 21.3f);
            Look(100, 22);
            Assert.Greater(picture.WorkedOut, 0);
        }

        [Test]
        public void RunningAlongACellBoundaryDoesNotMoveTheLightFromSideToSide()
        {
            Cave();
            players.Add(Player(1, 100.5f, 20.9f));
            Look(100, 22);
            for (int x = 101; x <= 108; x++)
            {
                players[0] = Player(1, x + 0.5f, x % 2 == 0 ? 20.9f : 21.1f);
                Look(100, 22);
                Assert.AreEqual(213, At(x, 20).Lamp);
                Assert.AreEqual(170, At(x, 21).Lamp);
            }
        }

        [Test]
        public void AChangeJustOutsideThePictureReachesIntoItsDepth()
        {
            Look(100, 20);
            int x = picture.Corner.X;
            Assert.AreEqual(189, At(x, 20).Deep);
            var beside = new Spot(x - 1, 20);
            world[beside] = world[beside].Switched(true);
            Look(100, 20);
            Assert.AreEqual(0, At(x, 20).Deep);
            Assert.AreEqual(135, At(x + 2, 20).Deep);
            Assert.AreEqual(0, picture.WorkedOut);
            Assert.AreEqual((new Spot(x, 17), 3, 7), changed);
        }

        [Test]
        public void AViewThatMovesALittleChangesNothingAndOneThatGoesFurtherShowsTheSame()
        {
            Cave();
            lamps.Add(LightSource.Lamp(new Spot(105, 20)));
            Look(100, 22);
            Spot corner = picture.Corner;
            foreach (float x in new[] { 104f, 107f, 94f, 100f })
            {
                Look(x, 23);
                Assert.AreEqual(corner, picture.Corner);
                Assert.AreEqual(0, picture.WorkedOut);
                Assert.AreEqual(default((Spot, int, int)), changed);
            }
            var before = new Dictionary<Spot, (int, int, int)>();
            for (int x = 100; x < 110; x++)
                for (int y = 14; y < 32; y++)
                    before[new Spot(x, y)] = At(x, y);
            Look(112, 22);
            Assert.AreNotEqual(corner, picture.Corner);
            Assert.AreEqual((picture.Corner, picture.Width, picture.Height), changed);
            foreach (var one in before)
                Assert.AreEqual(one.Value, At(one.Key.X, one.Key.Y), one.Key.ToString());
        }

        [Test]
        public void TheViewAndACellRoundItAreAlwaysThere()
        {
            var random = new Random(3);
            float x = 100, y = 60;
            for (int step = 0; step < 300; step++)
            {
                x = Math.Max(20, Math.Min(180, x + (float)(random.NextDouble() - 0.5) * 6));
                y = Math.Max(20, Math.Min(90, y + (float)(random.NextDouble() - 0.5) * 6));
                Look(x, y);
                Assert.LessOrEqual(picture.Corner.X, (int)Math.Floor(x - 12) - 1);
                Assert.LessOrEqual(picture.Corner.Y, (int)Math.Floor(y - 7) - 1);
                Assert.GreaterOrEqual(picture.Corner.X + picture.Width, (int)Math.Ceiling(x + 12) + 1);
                Assert.GreaterOrEqual(picture.Corner.Y + picture.Height, (int)Math.Ceiling(y + 7) + 1);
            }
        }

        [Test]
        public void OutsideTheWorldIsDark()
        {
            Look(2, 4);
            Assert.AreEqual((0, 0, 255), At(-1, 4));
            Assert.AreEqual((0, 0, 255), At(4, -1));
            // The World's edge is no hole for the ground beside it.
            Assert.AreEqual(189, At(0, 20).Deep);
        }

        [Test]
        public void TheCellsAreThreeBytesEachRowByRowFromTheLowest()
        {
            Cave();
            players.Add(Player(1, 100.5f, 20.5f));
            Look(100, 22);
            int at = ((20 - picture.Corner.Y) * picture.Width + 100 - picture.Corner.X) * 3;
            Assert.AreEqual(0, picture.Cells[at]);
            Assert.AreEqual(213, picture.Cells[at + 1]);
            Assert.AreEqual(0, picture.Cells[at + 2]);
            Assert.GreaterOrEqual(picture.Cells.Length, picture.Width * picture.Height * 3);
        }

        [Test]
        public void AfterAnyChangeItIsAsIfWorkedOutAnewAndAllThatChangedIsNamed()
        {
            Cave();
            var random = new Random(7);
            int day = Bright;
            players.Add(Player(1, 100.5f, 20.5f, 4));
            float viewX = 100, viewY = 34;
            Look(viewX, viewY);
            for (int step = 0; step < 400; step++)
            {
                switch (random.Next(8))
                {
                    case 0:
                        Set(85 + random.Next(30), 14 + random.Next(40), BlockKind.None, random.Next(3) == 0 ? WallKind.None : WallKind.Stone);
                        break;
                    case 1:
                        Set(85 + random.Next(30), 14 + random.Next(45), BlockKind.Stone, WallKind.Stone);
                        break;
                    case 2:
                        if (lamps.Count < 4)
                            lamps.Add(LightSource.Lamp(new Spot(80 + random.Next(40), 16 + random.Next(40))));
                        else
                            lamps.RemoveAt(random.Next(lamps.Count));
                        break;
                    case 3:
                        players[0] = Player(1, 85.5f + random.Next(30), 16.5f + random.Next(14), random.Next(10));
                        break;
                    case 4:
                        viewX = 85 + random.Next(30);
                        viewY = 30 + random.Next(20);
                        break;
                    case 5:
                        var chunk = new Chunk(2 + random.Next(2), random.Next(2));
                        if (!missing.Remove(chunk))
                            missing.Add(chunk);
                        break;
                    case 6:
                        day = random.Next(4) == 0 ? Dim : Bright;
                        break;
                    default:
                        Set(96 + random.Next(8), Surface - random.Next(4), BlockKind.None, WallKind.Stone);
                        break;
                }
                Spot corner = picture.Corner;
                var old = (byte[])picture.Cells.Clone();
                Look(viewX, viewY, day);
                if (picture.Corner == corner)
                {
                    int left = picture.Width, bottom = picture.Height, right = -1, top = -1;
                    for (int y = 0; y < picture.Height; y++)
                        for (int x = 0; x < picture.Width; x++)
                        {
                            int at = (y * picture.Width + x) * 3;
                            if (old[at] == picture.Cells[at] && old[at + 1] == picture.Cells[at + 1] && old[at + 2] == picture.Cells[at + 2])
                                continue;
                            left = Math.Min(left, x);
                            bottom = Math.Min(bottom, y);
                            right = Math.Max(right, x);
                            top = Math.Max(top, y);
                        }
                    (Spot, int, int) bounds = right < 0 ? default :
                        (new Spot(corner.X + left, corner.Y + bottom), right - left + 1, top - bottom + 1);
                    Assert.AreEqual(bounds, changed, $"smallest rectangle at step {step}");
                }
                var fresh = new LightPicture(world, one => !missing.Contains(one));
                fresh.Update(View(viewX, viewY), players, lamps, day);
                for (int y = fresh.Corner.Y; y < fresh.Corner.Y + fresh.Height; y++)
                    for (int x = fresh.Corner.X; x < fresh.Corner.X + fresh.Width; x++)
                    {
                        var spot = new Spot(x, y);
                        if (x < picture.Corner.X || x >= picture.Corner.X + picture.Width
                            || y < picture.Corner.Y || y >= picture.Corner.Y + picture.Height)
                            continue;
                        Assert.AreEqual(fresh[spot], picture[spot], $"step {step}: {spot}");
                    }
            }
        }

        // How much a dig costs, for the report: Spots worked out, of both kinds together, and cells that changed.
        private (int Worked, int Sent) Dig(int x, int y)
        {
            Set(x, y, BlockKind.None, WallKind.Stone);
            Look(100, y < 40 ? 22 : 50);
            return (picture.WorkedOut, changed.Width * changed.Height);
        }

        [Test]
        public void ADigByDayIsSmall()
        {
            Look(100, 50);
            int all = picture.WorkedOut;
            var dig = Dig(100, Surface);
            WorldMessagesTests.Measured($"Light by day, 24 x 14 view. First picture {all}, dig (worked, sent) {dig}");
            Assert.AreEqual(8142, all);
            Assert.AreEqual((441, 15), dig);
        }

        [Test]
        public void ADigInTheCaveIsSmall()
        {
            Cave();
            players.Add(Player(1, 100.5f, 14.5f, 9));
            Look(100, 22);
            var first = Dig(101, 13);
            lamps.Add(LightSource.Lamp(new Spot(104, 14)));
            Look(100, 22);
            var second = Dig(102, 13);
            WorldMessagesTests.Measured($"Light in cave, dig (worked, sent) by player {first}, with lamp {second}");
            Assert.AreEqual((289, 15), first);
            Assert.AreEqual((529, 15), second);
        }

        [Test]
        public void ARunningPlayerCostsLittle()
        {
            players.Add(Player(1, 40.5f, Surface + 1.7f, 9));
            Look(40.5f, 55);
            int frames = 0, worked = 0, most = 0, anew = 0;
            // Nine Blocks in a second, at 60 pictures in a second, for 100 Blocks.
            for (float x = 40.5f; x <= 140.5f; x += 0.15f)
            {
                players[0] = Player(1, x, Surface + 1.7f, 9);
                Spot corner = picture.Corner;
                Look(x, 55);
                if (picture.Corner != corner)
                    anew++;
                else if (picture.WorkedOut > 0)
                {
                    frames++;
                    worked += picture.WorkedOut;
                    most = Math.Max(most, picture.WorkedOut);
                }
            }
            // How often the whole is redone, in how many pictures a part, and how much at most.
            WorldMessagesTests.Measured($"Light over 100 Blocks, 9 per second. {anew} full, {frames} partial, {worked} cells in partial updates, peak {most}");
            Assert.AreEqual((11, 100, 380), (anew, frames, most));
            Assert.AreEqual(38000, worked);
        }

        // The example of look.md, "How bright a picture is shown": a pixel of 75, 90, 97 in the file.
        [TestCase(0f, 1f, 0f, 92, 99, 93)]
        [TestCase(0f, 0.5f, 0f, 48, 56, 56)]
        [TestCase(1f, 0f, 0f, 75, 93, 104)]
        [TestCase(1f, 0f, 1f, 45, 61, 74)]
        [TestCase(0f, 0f, 0f, 15, 28, 35)]
        [TestCase(1f, 1f, 0f, 86, 97, 97)]
        [TestCase(1f, 0.5f, 1f, 46, 60, 69)]
        public void APixelIsAsBrightAsTheExampleSays(float day, float lamp, float dimness, int red, int green, int blue)
        {
            var by = Brightness.Of(day, lamp, Brightness.ForBlocks, false, dimness);
            Assert.AreEqual(red, Shown(75, by.Red), 1.01);
            Assert.AreEqual(green, Shown(90, by.Green), 1.01);
            Assert.AreEqual(blue, Shown(97, by.Blue), 1.01);
        }

        [Test]
        public void ABackWallIsDimmerAndBrownThingsAreLessBlueInTheDark()
        {
            Assert.AreEqual(0.9f * 0.92f, Brightness.Of(1, 0, Brightness.ForBackWalls, false, 0).Blue, 0.001f);
            Assert.AreEqual(1.25f * 0.92f, Brightness.Of(1, 0, Brightness.ForBlocks, false, 0).Blue, 0.001f);
            Assert.AreEqual((0.066f, 0.116f, 0.143f), Brightness.Of(0, 0, Brightness.ForBlocks, false, 0));
            Assert.AreEqual((0.096f, 0.102f, 0.102f), Brightness.Of(0, 0, Brightness.ForBlocks, true, 0));
        }

        // A file's pixel shown so many times as bright, in amounts of light.
        private static int Shown(int file, float times)
        {
            double one = file / 255.0;
            double light = (one <= 0.04045 ? one / 12.92 : Math.Pow((one + 0.055) / 1.055, 2.4)) * times;
            light = Math.Min(light, 1);
            double shown = light <= 0.0031308 ? light * 12.92 : 1.055 * Math.Pow(light, 1 / 2.4) - 0.055;
            return (int)Math.Round(shown * 255);
        }
    }
}
