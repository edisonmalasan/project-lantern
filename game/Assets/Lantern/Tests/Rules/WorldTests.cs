using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class WorldTests
    {
        [Test]
        public void ANewWorldIsAllAir()
        {
            var world = new World(400, 120);

            foreach (Spot spot in new[] { new Spot(0, 0), new Spot(399, 119), new Spot(200, 60) })
                Assert.AreEqual(BlockKind.None, world[spot].Kind);
        }

        [Test]
        public void AChangedBlockReadsBackAndItsNeighboursStay()
        {
            var world = new World(400, 120);

            world[new Spot(7, 3)] = new Block(BlockKind.Stone);

            Assert.AreEqual(BlockKind.Stone, world[new Spot(7, 3)].Kind);
            foreach (Spot beside in new[] { new Spot(6, 3), new Spot(8, 3), new Spot(7, 2), new Spot(7, 4), new Spot(3, 7) })
                Assert.AreEqual(BlockKind.None, world[beside].Kind, beside.ToString());
        }

        // Just outside each edge. (400, 5) would be (0, 6) if nobody looked.
        private static readonly Spot[] Outside = { new Spot(-1, 5), new Spot(400, 5), new Spot(5, -1), new Spot(5, 120) };

        [Test]
        public void OutsideTheWorldIsFrameOnEverySideSoNobodyLeavesOrDigsOut([ValueSource(nameof(Outside))] Spot spot)
        {
            var world = new World(400, 120);

            Assert.IsFalse(world.Contains(spot));
            Assert.AreEqual(BlockKind.Frame, world[spot].Kind);
        }

        [Test]
        public void NothingCanBePutOutsideTheWorld([ValueSource(nameof(Outside))] Spot spot)
        {
            var world = new World(400, 120);

            Assert.Throws<ArgumentOutOfRangeException>(() => world[spot] = new Block(BlockKind.Stone));
        }

        [Test]
        public void AWorldHasASize([Values(0, -1, 65536)] int wrong)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new World(wrong, 120));
            Assert.Throws<ArgumentOutOfRangeException>(() => new World(400, wrong));
            Assert.IsTrue(new World(400, 120).Contains(new Spot(399, 119)));
        }

        [Test]
        public void AWorldTooBigForMemoryIsRefusedWithAReason()
        {
            // The first is just too big; the others would count past what an int can hold.
            foreach ((int width, int height) in new[] { (40000, 1001), (65535, 65535), (65535, 65534) })
            {
                var refused = Assert.Throws<ArgumentOutOfRangeException>(() => new World(width, height));
                StringAssert.Contains("40000000 Blocks", refused.Message);
            }
        }

        [Test]
        public void TheSkyBeginsInARowOfTheWorld()
        {
            var world = new World(400, 120);
            Assert.AreEqual(0, world.SkyFrom, "A World of air sees the sky everywhere.");
            foreach (int row in new[] { 77, 0, 120 })
            {
                world.SkyFrom = row;
                Assert.AreEqual(row, world.SkyFrom);
            }
            Assert.Throws<ArgumentOutOfRangeException>(() => world.SkyFrom = -1);
            Assert.Throws<ArgumentOutOfRangeException>(() => world.SkyFrom = 121);
            Assert.AreEqual(120, world.SkyFrom);
        }

        [Test]
        public void AGuestLearnsTheSizeAndTheSkyBeforeTheFirstChunk()
        {
            byte[] facts = new World(400, 120) { SkyFrom = 77 }.PackFacts();
            World guests = World.FromFacts(facts);
            Assert.AreEqual((400, 120, 77), (guests.Width, guests.Height, guests.SkyFrom));

            Assert.Throws<ArgumentNullException>(() => World.FromFacts(null));
            foreach (byte[] wrong in new[] { new byte[0], facts.Take(5).ToArray(), facts.Append((byte)0).ToArray() })
                Assert.Throws<InvalidDataException>(() => World.FromFacts(wrong), wrong.Length + " bytes");
            foreach ((int width, int height, int sky) in new[] { (0, 120, 0), (400, 0, 0), (65535, 65535, 0), (400, 120, 121) })
            {
                byte[] wrong = new[] { width, height, sky }.SelectMany(number => BitConverter.GetBytes((ushort)number)).Concat(new byte[3]).ToArray();
                Assert.Throws<InvalidDataException>(() => World.FromFacts(wrong), $"{width} x {height}, sky from {sky}");
            }
        }

        [Test]
        public void SpotsLeftOfAndBelowTheWorldAreInChunksOfTheirOwn()
        {
            Assert.AreEqual(new Chunk(-1, -1), Chunk.Of(new Spot(-1, -1)));
            Assert.AreEqual(new Chunk(-1, 0), Chunk.Of(new Spot(-32, 31)));
            Assert.AreEqual(new Chunk(0, -2), Chunk.Of(new Spot(0, -33)));
        }

        [Test]
        public void AChunkOutsideTheWorldCannotBePacked()
        {
            var world = new World(400, 120);

            // 65536 would be written down as 0: a Chunk full of Frame for the place of the real one.
            foreach (Chunk chunk in new[] { new Chunk(65536, 0), new Chunk(0, 65536), new Chunk(-1, 0), new Chunk(0, -1), new Chunk(13, 0), new Chunk(0, 4) })
                Assert.Throws<ArgumentOutOfRangeException>(() => world.Pack(chunk), chunk.ToString());
        }

        [Test]
        public void DiggingABlockLeavesTheWallBehindIt()
        {
            var world = new World(400, 120);
            var spot = new Spot(7, 3);
            world[spot] = new Block(BlockKind.Stone, BlockShape.RisesRight, WallKind.Stone);
            Assert.AreEqual(BlockShape.RisesRight, world[spot].Shape);

            world[spot] = world[spot].Dug();

            Assert.AreEqual(BlockKind.None, world[spot].Kind);
            Assert.AreEqual(WallKind.Stone, world[spot].Wall);
        }

        [Test]
        public void AirHasNoShapeSoTwoEmptySpotsAreAlwaysTheSame()
        {
            Block dug = new Block(BlockKind.Stone, BlockShape.RisesRight).Dug();

            Assert.AreEqual(default(Block), dug);
            Assert.AreEqual(default(Block), new Block(BlockKind.None, BlockShape.RisesLeft));
            Assert.AreNotEqual(default(Block), new Block(BlockKind.None, wall: WallKind.Stone));
        }

        [Test]
        public void EachMarkOnABlockLeavesTheRestAlone([Values] Sickness sickness, [Values] bool off, [Values] bool placed)
        {
            Block block = placed
                ? new Block(BlockKind.None, wall: WallKind.Stone).Placed(BlockKind.Silt, BlockShape.RisesLeft)
                : new Block(BlockKind.Silt, BlockShape.RisesLeft, WallKind.Stone);

            foreach (Block marked in new[] { block.Turned(sickness).Switched(off), block.Switched(off).Turned(sickness) })
            {
                Assert.AreEqual(sickness, marked.Sickness);
                Assert.AreEqual(off, marked.IsOff);
                Assert.AreEqual(placed, marked.IsPlaced);
                Assert.AreEqual(BlockKind.Silt, marked.Kind);
                Assert.AreEqual(BlockShape.RisesLeft, marked.Shape);
                Assert.AreEqual(WallKind.Stone, marked.Wall);
                Assert.AreEqual(block, marked.Turned(Sickness.None).Switched(false), "Healed and switched on again.");
            }
        }

        [Test]
        public void PaintBelongsToEachSurfaceAndOnlyThatSurface()
        {
            Block bare = new Block(BlockKind.Glass, wall: WallKind.BuiltStone);
            Block both = bare.Painted(27).WallPainted(13);
            void Colours(Block block, int front, int back) =>
                Assert.AreEqual((front, back), ((int)block.Paint, (int)block.WallPaint));
            Colours(both, 27, 13);
            Colours(both.Dug(), 0, 13);
            Colours(both.Dug().Placed(BlockKind.Ice), 0, 13);
            Colours(both.Walled(WallKind.None), 27, 0);
            Colours(both.Walled(WallKind.BuiltGlass), 27, 0);
            Colours(both.Turned(Sickness.Hush), 0, 13);
            Colours(both.Turned(Sickness.Hush).Turned(Sickness.None), 0, 13);
            Colours(both.Switched(true), 27, 13);
            Colours(both.Switched(true).Switched(false), 27, 13);
            Colours(both.Shaped(BlockShape.Platform), 27, 13);
            Colours(default(Block).Painted(27).WallPainted(13), 0, 0);
            Assert.Throws<ArgumentOutOfRangeException>(() => bare.Painted(28));
            Assert.Throws<ArgumentOutOfRangeException>(() => bare.WallPainted(28));
            Assert.AreEqual(bare, both.WallPainted(0).Painted(0));
            var world = new World(1, 1);
            var at = new Spot(0, 0);
            foreach (Block block in new[] { bare, bare.Painted(27), both, both.Painted(3), both.Painted(3).WallPainted(4) })
            {
                int before = world.VersionOf(Chunk.Of(at));
                world[at] = block;
                Assert.AreNotEqual(before, world.VersionOf(Chunk.Of(at)));
                Colours(world[at], block.Paint, block.WallPaint);
            }
        }

        [Test]
        public void ReadersHearOfEachMark()
        {
            var world = new World(400, 120);
            var spot = new Spot(7, 3);
            world[spot] = new Block(BlockKind.Silt);

            foreach (Block next in new[]
            {
                world[spot].Turned(Sickness.Hush), world[spot].Switched(true), world[spot].Placed(BlockKind.Silt)
            })
            {
                int before = world.VersionOf(Chunk.Of(spot));
                world[spot] = next;
                Assert.AreNotEqual(before, world.VersionOf(Chunk.Of(spot)), next.ToString());
            }
        }

        [Test]
        public void AnotherShapeOrWallLeavesTheRestAlone([Values] Sickness sickness, [Values] bool off, [Values] bool placed)
        {
            Block Make(BlockShape shape, WallKind wall) =>
                (placed ? new Block(BlockKind.None, wall: wall).Placed(BlockKind.Silt, shape) : new Block(BlockKind.Silt, shape, wall))
                .Turned(sickness).Switched(off);
            Block block = Make(BlockShape.RisesLeft, WallKind.Stone);

            Assert.AreEqual(Make(BlockShape.Half, WallKind.Stone), block.Shaped(BlockShape.Half));
            Assert.AreEqual(Make(BlockShape.RisesLeft, WallKind.None), block.Walled(WallKind.None));
        }

        [Test]
        public void AirGetsAWallButNoShape()
        {
            Assert.AreEqual(new Block(BlockKind.None, wall: WallKind.Stone), default(Block).Walled(WallKind.Stone));
            Assert.AreEqual(default(Block), default(Block).Shaped(BlockShape.Half));
        }

        [Test]
        public void ADugOutOrNewBlockKeepsNoMarkOfTheOldOne()
        {
            Block old = default(Block).Placed(BlockKind.Stone).Turned(Sickness.Hurry).Switched(true);

            Assert.AreEqual(default(Block), old.Dug());
            Assert.AreEqual(default(Block).Placed(BlockKind.Timber), old.Placed(BlockKind.Timber));
            Assert.AreEqual(default(Block), default(Block).Turned(Sickness.Hurry).Switched(true), "Air has no marks.");
        }

        [Test]
        public void ASicknessThatDoesNotExistIsRefusedAndNeverBecomesAnotherMark([Values(4, 8, 16, 255)] int number)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Block(BlockKind.Stone).Turned((Sickness)number));
        }

        [Test]
        public void EachReaderCanTellWhichChunksChangedSinceItLastLooked()
        {
            var world = new World(400, 120);
            Chunk changed = Chunk.Of(new Spot(33, 3)), other = Chunk.Of(new Spot(31, 3));
            Assert.AreNotEqual(changed, other);
            int before = world.VersionOf(changed), otherBefore = world.VersionOf(other);

            world[new Spot(33, 3)] = new Block(BlockKind.Stone);

            int after = world.VersionOf(changed);
            Assert.AreNotEqual(before, after);
            Assert.AreEqual(otherBefore, world.VersionOf(other));
            // Putting there what is there already changes nothing, so nobody has to work for it.
            world[new Spot(33, 3)] = new Block(BlockKind.Stone);
            Assert.AreEqual(after, world.VersionOf(changed));
        }

        [Test]
        public void TheChunksCoverTheWholeWorldOnce()
        {
            var world = new World(400, 120);

            Chunk[] all = world.Chunks.ToArray();

            Assert.AreEqual(52, all.Length, "13 wide and 4 high.");
            Assert.AreEqual(52, all.Distinct().Count());
            Assert.Contains(Chunk.Of(new Spot(0, 0)), all);
            Assert.Contains(Chunk.Of(new Spot(399, 119)), all);
        }

        [Test]
        public void AWorldSentChunkByChunkIsTheSameOnTheOtherSide()
        {
            World sent = Cave(400, 120), received = new World(400, 120);

            foreach (Chunk chunk in sent.Chunks)
                Assert.AreEqual(chunk, received.Unpack(sent.Pack(chunk)));

            AssertSame(sent, received);
        }

        [Test]
        public void UnpackingChangesOnlyItsOwnChunk()
        {
            World full = Cave(100, 100), world = new World(100, 100);
            var chunk = new Chunk(3, 1);

            world.Unpack(full.Pack(chunk));

            for (int y = 0; y < 100; y++)
                for (int x = 0; x < 100; x++)
                {
                    var spot = new Spot(x, y);
                    Assert.AreEqual(Chunk.Of(spot) == chunk ? full[spot] : default, world[spot], spot.ToString());
                }
            Assert.AreNotEqual(1, world.VersionOf(chunk), "Whoever draws it hears of it.");
            Assert.AreEqual(1, world.VersionOf(new Chunk(2, 1)));
        }

        /// <summary>Stone with caves, every kind of Block and wall, slopes and every mark. The same every time.</summary>
        private static World Cave(int width, int height)
        {
            var world = new World(width, height);
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    bool open = Math.Sin(x * 0.21) + Math.Sin(y * 0.33) + Math.Sin((x + y) * 0.11) > 0.6;
                    BlockKind kind = open ? BlockKind.None : (BlockKind)(2 + (x / 23 + y / 17) % 5);
                    BlockShape shape = (x * 7 + y * 3) % 31 == 0 ? (BlockShape)(1 + x % 4) : BlockShape.Full;
                    var block = new Block(kind, shape, y < height / 2 ? WallKind.Stone : WallKind.None);
                    if (x % 37 > 30)
                        block = block.Placed(kind, shape);
                    world[new Spot(x, y)] = block.Turned((Sickness)((x + y / 2) / 40 % 4)).Switched(x % 50 == 0);
                }
            return world;
        }

        private static void AssertSame(World expected, World actual)
        {
            for (int y = 0; y < expected.Height; y++)
                for (int x = 0; x < expected.Width; x++)
                    if (expected[new Spot(x, y)] != actual[new Spot(x, y)])
                        Assert.Fail($"({x}, {y}) is {actual[new Spot(x, y)]} and not {expected[new Spot(x, y)]}.");
        }

        [Test]
        public void ADamagedChunkIsRefusedAndChangesNothing()
        {
            byte[] good = Cave(100, 100).Pack(new Chunk(1, 1));
            var world = new World(100, 100);

            for (int i = 0; i < good.Length; i++)
            {
                AssertRefused(world, good.Take(i).ToArray(), $"cut off after {i} bytes");
                foreach (int wrong in new[] { 0x01, 0x80, 0xFF })
                {
                    var bad = (byte[])good.Clone();
                    bad[i] ^= (byte)wrong;
                    AssertRefused(world, bad, $"byte {i} changed by {wrong}");
                }
            }
            AssertRefused(world, good.Concat(new byte[] { 0 }).ToArray(), "one byte too many");
            AssertRefused(world, new byte[good.Length], "filled with zeros, as after a crash");
            AssertSame(new World(100, 100), world);
        }

        [Test]
        public void AChunkOfAWorldOfAnotherSizeIsRefused()
        {
            byte[] packed = Cave(100, 100).Pack(new Chunk(1, 1));

            AssertRefused(new World(100, 101), packed, "another height");
            AssertRefused(new World(101, 100), packed, "another width");
        }

        [Test]
        public void AChunkWithABlockThisGameDoesNotKnowIsRefused()
        {
            byte[] good = Cave(100, 100).Pack(new Chunk(1, 1));
            var world = new World(100, 100);

            // The first number past what this game knows, and one far past it, in the very last Block: everything
            // before it is good, and must not be put in the World either.
            void Refused(int plane, int number, string what) =>
                AssertRefused(world, Forged(good, blocks: all => all[Spots * (plane + 1) - 1] = (byte)number), what);
            Refused(0, (int)Last<BlockKind>() + 1, "the next kind");
            Refused(1, 200, "a far kind");
            Refused(2, (int)Last<WallKind>() + 1, "the next wall");
            Refused(3, 200, "a far wall");
            Refused(4, (int)Last<BlockShape>() + 1, "the next shape");
            Refused(5, 16, "the next mark");
            foreach (int colour in new[] { 28, 32, 64, 128, 255 })
            {
                Refused(6, colour, "Block paint");
                Refused(7, colour, "wall paint");
            }

            AssertSame(new World(100, 100), world);
            Assert.IsTrue(world.Chunks.All(chunk => world.VersionOf(chunk) == 1));
        }

        [Test]
        public void AChunkInAnotherFormatOrPlaceIsRefusedEvenIfUndamaged()
        {
            byte[] good = Cave(100, 100).Pack(new Chunk(1, 1));
            var world = new World(100, 100);

            AssertRefused(world, Forged(good, head: head => head[0] = 0), "format 0");
            AssertRefused(world, Forged(good, head: head => head[0] = 3), "format 3");
            AssertRefused(world, Forged(good, head: head => head[5] = 4), "right of the World");
            AssertRefused(world, Forged(good, head: head => head[7] = 4), "above the World");
            AssertSame(new World(100, 100), world);
        }

        [Test]
        public void AChunkWithTooFewOrTooManyBlocksIsRefused()
        {
            byte[] good = Cave(100, 100).Pack(new Chunk(1, 1));
            var world = new World(100, 100);

            foreach (byte version in new byte[] { 1, 2 })
                foreach (int difference in new[] { -1, 1 })
                    AssertRefused(world, Forged(good, head: h => h[0] = version,
                        length: Spots * (version == 1 ? 6 : 8) + difference), "one byte off");
            AssertRefused(world, Forged(good, length: 0), "none");
            AssertSame(new World(100, 100), world);
        }

        [Test]
        public void NothingIsNotAChunk()
        {
            Assert.Throws<ArgumentNullException>(() => new World(100, 100).Unpack(null));
        }

        [Test]
        public void AForgedChunkWithNothingChangedIsAccepted()
        {
            World sent = Cave(100, 100), received = new World(100, 100);
            foreach (Chunk chunk in sent.Chunks)
                received.Unpack(Forged(sent.Pack(chunk)));
            AssertSame(sent, received);
        }

        private const int Spots = Chunk.Size * Chunk.Size, HeadBytes = 9;

        /// <summary>
        /// A packed Chunk opened, changed and closed again with a right check number, as another game could make it.
        /// </summary>
        private static byte[] Forged(byte[] packed, Action<byte[]> head = null, Action<byte[]> blocks = null, int length = Spots * 8)
        {
            byte[] first = packed.Take(HeadBytes).ToArray();
            head?.Invoke(first);

            var plain = new MemoryStream();
            using (var opener = new DeflateStream(new MemoryStream(packed, HeadBytes, packed.Length - HeadBytes - 4), CompressionMode.Decompress))
                opener.CopyTo(plain);
            byte[] all = plain.ToArray();
            blocks?.Invoke(all);
            Array.Resize(ref all, length);

            var forged = new MemoryStream();
            forged.Write(first, 0, first.Length);
            using (var squeezer = new DeflateStream(forged, CompressionLevel.Fastest, leaveOpen: true))
                squeezer.Write(all, 0, all.Length);
            uint check = 2166136261;
            foreach (byte one in forged.ToArray())
                check = unchecked((check ^ one) * 16777619);
            return forged.ToArray().Concat(BitConverter.GetBytes(check)).ToArray();
        }

        private static void AssertRefused(World world, byte[] packed, string what) =>
            Assert.Throws<InvalidDataException>(() => world.Unpack(packed), what);

        [Test]
        public void TheNumbersInSavedWorldsNeverChange()
        {
            Assert.AreEqual(new[] { "None=0", "Frame=1", "Stone=2", "Rubble=3", "Silt=4", "Timber=5", "BrassOre=6", "HardStone=7", "ColdIronOre=8", "HouseTimber=9", "Brick=10", "Glass=11", "MeadowSoil=12",
                "Snow=13", "FrozenSoil=14", "Ice=15", "Sand=16", "Sandstone=17", "PackedSand=18", "CutSandstone=19", "ClearIce=20" }, Numbers<BlockKind>());
            Assert.AreEqual(new[] { "None=0", "Stone=1", "FrozenSoil=2", "Sandstone=3", "BuiltStone=4", "BuiltTimber=5", "BuiltBrick=6", "BuiltGlass=7" }, Numbers<WallKind>());
            Assert.AreEqual(new[] { "Full=0", "RisesRight=1", "RisesLeft=2", "CeilingRisesRight=3", "CeilingRisesLeft=4", "Half=5", "Platform=6" }, Numbers<BlockShape>());
            Assert.AreEqual(new[] { "None=0", "Hush=1", "Crumble=2", "Hurry=3" }, Numbers<Sickness>());
        }

        private static string[] Numbers<T>() where T : Enum =>
            Enum.GetValues(typeof(T)).Cast<T>().Select(value => $"{value}={Convert.ToInt32(value)}").ToArray();

        [Test]
        public void TheNewestOfEachKindCanBePackedAndUnpacked()
        {
            World sent = new World(8, 1), received = new World(8, 1);
            sent[new Spot(2, 0)] = new Block(BlockKind.None, wall: Last<WallKind>())
                .Placed(Last<BlockKind>(), Last<BlockShape>()).Turned(Last<Sickness>()).Switched(true);

            received.Unpack(sent.Pack(new Chunk(0, 0)));

            AssertSame(sent, received);
        }

        [Test]
        public void EveryShapeFitsInThreeBitsBesideTheMarks()
        {
            // docs/sandbox/living-world.md: shape and marks may one day share a byte in memory. Platforms still have to come.
            Assert.Less((int)Last<BlockShape>(), 7);
        }

        private static T Last<T>() where T : Enum => Enum.GetValues(typeof(T)).Cast<T>().Last();

        [Test]
        public void PaintIsTwoMoreRowsInAChunkEvenWhenNothingIsPainted()
        {
            var world = new World(32, 32);
            var spot = new Spot(3, 5);
            world[spot] = new Block(BlockKind.Stone, wall: WallKind.Stone);
            byte[] bare = world.Pack(new Chunk(0, 0));
            Assert.AreEqual(2, bare[0]);
            int i = 5 * 32 + 3;
            byte[] painted = Forged(bare, blocks: rows =>
            {
                Assert.AreEqual(8 * Spots, rows.Length);
                rows[i + 6 * Spots] = 27;
                rows[i + 7 * Spots] = 13;
            }, length: 8 * Spots);
            world.Unpack(painted);
            Assert.AreEqual((27, 13), ((int)world[spot].Paint, (int)world[spot].WallPaint));
            Assert.AreEqual(painted, world.Pack(new Chunk(0, 0)));
        }

        [Test]
        public void BarePaintAddsLessThanFortyBytesPerChunk()
        {
            World world = WorldMaker.Make(1, WorldRecipe.Larger).World;
            int before = 0, bare = 0, count = world.Chunks.Count();
            foreach (Chunk chunk in world.Chunks)
            {
                byte[] packed = world.Pack(chunk);
                byte[] old = Forged(packed, head: h => h[0] = 1, length: Spots * 6);
                before += old.Length;
                bare += packed.Length;
            }
            WorldMessagesTests.Measured($"Paint on {count} Chunks, bare: {before} to {bare} bytes, {(bare - before) / (double)count:0.00} more per Chunk.");
            Assert.Less(bare - before, 40 * count);

            // The same ground each time. Only surfaces that are there can take colour.
            var random = new Random(1);
            byte Colour(int colours) => (byte)random.Next(1, colours + 1);
            void Measure(string pattern, Func<int, int, (byte front, byte back)> colours)
            {
                for (int y = 0; y < world.Height; y++)
                    for (int x = 0; x < world.Width; x++)
                    {
                        var at = new Spot(x, y);
                        var pair = colours(x % Chunk.Size, y % Chunk.Size);
                        world[at] = world[at].Painted(pair.front).WallPainted(pair.back);
                    }
                int bytes = world.Chunks.Sum(chunk => world.Pack(chunk).Length);
                WorldMessagesTests.Measured($"Paint, {pattern}: {bytes} bytes, {(bytes - before) / (double)count:0.00} more per Chunk.");
            }
            Measure("14 by 8", (x, y) => x < 14 && y < 8 ? ((byte)1, (byte)2) : default);
            Measure("one colour on each side", (x, y) => (1, 2));
            Measure("chequered", (x, y) => (x + y) % 2 == 0 ? ((byte)1, (byte)2) : ((byte)2, (byte)1));
            Measure("four colours in front", (x, y) => (Colour(4), 0));
            Measure("15 colours on both sides", (x, y) => (Colour(15), Colour(15)));
        }

        [Test]
        public void AChunkSavedByTheFirstVersionStillOpens()
        {
            // Written down on 2026-12-24. Never make it again: it stands for the Worlds players already have.
            const string saved = "ASgAAwABAAAAYmJgYmJiZWBgxAEYoACHNCNUmgWX/Kj4aAiMhsDgDQFo/h2lRkNgNARGYAjAKvAR6PVRL4+GwGgIjIbAaAiMhsBoCFAWAkyUaR/VPRoCoyEwMCHAyMTCMTA2j9o6GgKjIQDYwIYAAEtLXE8=";
            var world = new World(40, 3);

            Assert.AreEqual(new Chunk(1, 0), world.Unpack(Convert.FromBase64String(saved)));

            Assert.AreEqual(new Block(BlockKind.Stone, wall: WallKind.Stone), world[new Spot(32, 0)]);
            Assert.AreEqual(new Block(BlockKind.Silt, BlockShape.RisesLeft), world[new Spot(39, 2)]);
            Assert.AreEqual(new Block(BlockKind.Stone).Turned(Sickness.Hush), world[new Spot(34, 0)]);
            Assert.AreEqual(new Block(BlockKind.Stone).Turned(Sickness.Crumble), world[new Spot(35, 0)]);
            Assert.AreEqual(new Block(BlockKind.Stone).Switched(true), world[new Spot(36, 0)]);
            Assert.AreEqual(default(Block).Placed(BlockKind.Timber), world[new Spot(37, 0)]);
            Assert.AreEqual(default(Block), world[new Spot(33, 1)]);
        }

        [Test]
        public void TheBiggestWorldTakesEightBytesForEachSpot()
        {
            // Not the memory in use: what earlier tests leave behind can be cleared away in between.
            long before = GC.GetAllocatedBytesForCurrentThread();
            var world = new World(5000, 1200);
            double megabytes = (GC.GetAllocatedBytesForCurrentThread() - before) / 1e6;
            GC.KeepAlive(world);

            Assert.AreEqual(48.0, megabytes, 1.0, "6 million Spots.");
        }

        [Test]
        public void TheFirstWorldIsSmallEnoughToSendInThreeSeconds()
        {
            World world = Cave(400, 120);

            int[] sizes = world.Chunks.Select(chunk => world.Pack(chunk).Length).ToArray();

            TestContext.Out.WriteLine($"{sizes.Length} Chunks, {sizes.Sum()} bytes, the largest {sizes.Max()}.");
            // The Host sends at most 32 KB a second (docs/sandbox/technical-plan.md, section 4).
            Assert.Less(sizes.Sum(), 3 * 32000);
            Assert.Less(sizes.Max(), 1500);
        }
    }
}
