using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>
    /// What a Chunk looks like (docs/sandbox/unity-side.md, U4; docs/design-system/plain-blocks.md). The geometry is
    /// held to a small sheet of the tests' own, with colours that say what they are, so that the Art Director may change
    /// the real one without breaking a test.
    /// </summary>
    public class ChunkPainterTests
    {
        private const string Small = @"{
 'ink': '#010101',
 'lines': { 'ink': 0.1, 'top': 0.2, 'bottom': 0.15, 'crack': 0.05, 'outline': 0.25, 'outlineTriangle': 2, 'slopeScale': 1.5 },
 'crack': { 'color': '#020202', 'alpha': 0.5 },
 'broken': [[0.1, 0.3], [0.6, 0.9]],
 'standIn': { 'block': 'Stone', 'wall': 'Stone' },
 'blocks': {
  'None': { 'fill': null, 'top': null, 'bottom': null, 'edgeLine': false },
  'Stone': { 'fill': '#100000', 'top': '#100001', 'topStyle': 'solid', 'bottom': '#100002', 'edgeLine': true },
  'MeadowSoil': { 'fill': '#200000', 'top': '#200001', 'topStyle': 'grass', 'bottom': '#200002', 'edgeLine': true,
   'surfaceBand': { 'color': '#200003', 'height': 0.3 }, 'bareTop': '#200004', 'bareTopStyle': 'broken' },
  'Rubble': { 'fill': '#300000', 'top': '#300001', 'topStyle': 'broken', 'bottom': '#300002', 'edgeLine': true,
   'marks': [ { 'kind': 'rect', 'x': 0.1, 'y': 0.2, 'w': 0.3, 'h': 0.1, 'color': '#300004' },
     { 'kind': 'line', 'x1': 0.2, 'y1': 0.5, 'x2': 0.8, 'y2': 0.5, 'w': 0.1, 'color': '#300005' },
     { 'kind': 'tri', 'points': [[0.4, 0.6], [0.8, 0.6], [0.6, 0.9]], 'color': '#300006' } ] }
 },
 'shapes': {
  'Half': {'height':0.5,'marks':false,'fill':{'kind':'rect','x':0,'y':0,'w':1,'h':0.5},'topFace':{'kind':'line','x1':0,'y1':0.5,'x2':1,'y2':0.5},'covers':{'bottom':[0,1],'left':[0,0.5],'right':[0,0.5]}},
  'RisesRight': {'marks':false,'fill':{'kind':'tri','points':[[0,0],[1,1],[1,0]]},'topFace':{'kind':'line','x1':0,'y1':0,'x2':1,'y2':1},'covers':{'bottom':[0,1],'right':[0,1]}},
  'RisesLeft': {'marks':false,'fill':{'kind':'tri','points':[[0,0],[0,1],[1,0]]},'topFace':{'kind':'line','x1':0,'y1':1,'x2':1,'y2':0},'covers':{'bottom':[0,1],'left':[0,1]}},
  'CeilingRisesRight': {'marks':false,'fill':{'kind':'tri','points':[[0,0],[0,1],[1,1]]},'bottomFace':{'kind':'line','x1':0,'y1':0,'x2':1,'y2':1},'covers':{'top':[0,1],'left':[0,1]}},
  'CeilingRisesLeft': {'marks':false,'fill':{'kind':'tri','points':[[0,1],[1,1],[1,0]]},'bottomFace':{'kind':'line','x1':0,'y1':1,'x2':1,'y2':0},'covers':{'top':[0,1],'right':[0,1]}},
  'Platform': { 'height': 0.25, 'edgeLine': true,
   'shapes': [ { 'kind': 'rect', 'x': 0, 'y': 0.75, 'w': 1, 'h': 0.25, 'color': '#400000' } ],
   'leftBracket': { 'kind': 'tri', 'points': [[0, 0.75], [0.2, 0.75], [0, 0.55]], 'color': '#400001' },
   'rightBracket': { 'kind': 'tri', 'points': [[1, 0.75], [0.8, 0.75], [1, 0.55]], 'color': '#400002' } } },
 'walls': { 'None': { 'fill': null }, 'Stone': { 'fill': '#500000' },
   'BuiltTimber': { 'fill': '#500001', 'seam': '#500002', 'seams': [[0, 0.5, 1, 0.1]] } },
 'objects': {
  'Start': { 'width': 1, 'height': 2, 'visibleInPlay': false,
    'shapes': [ { 'kind': 'rect', 'x': 0, 'y': 0, 'w': 1, 'h': 1, 'color': '#600000' } ] },
  'Lamp': { 'width': 1, 'height': 1, 'visibleInPlay': true, 'edgeLine': true,
    'shapes': [ { 'kind': 'rect', 'x': 0.25, 'y': 0, 'w': 0.5, 'h': 0.5, 'color': '#600001' },
      { 'kind': 'tri', 'points': [[0.3, 0.5], [0.7, 0.5], [0.5, 0.8]], 'color': '#600002', 'selfLit': true } ] },
  'Tree': { 'width': 1, 'height': 4, 'variableHeight': true, 'behind': true, 'visibleInPlay': true, 'edgeLine': false,
    'shapes': [ { 'kind': 'rect', 'x': -1, 'y': 3, 'w': 3, 'h': 1, 'color': '#600003' } ] },
  'Door': { 'width': 1, 'height': 2, 'visibleInPlay': true, 'edgeLine': false,
    'shapes': [ { 'kind': 'rect', 'x': 0.1, 'y': 0, 'w': 0.8, 'h': 2, 'color': '#600004' } ] },
  'PinOrgan': { 'width': 1, 'height': 1, 'visibleInPlay': true, 'shapes': [] }
 }
}";

        private const uint Ink = 0x010101FF, Crack = 0x0202027F;
        private World world;
        private WorldObjects objects;
        private Func<Chunk, bool> has;

        [SetUp]
        public void AnEmptyWorld()
        {
            world = new World(96, 96);
            objects = new WorldObjects(world);
            has = null;
        }

        private static PlainLook Look() => PlainLook.Read(Small.Replace('\'', '"'));

        [TestCase(BlockKind.Silt, true)]
        [TestCase(BlockKind.BrassOre, true)]
        [TestCase(BlockKind.Timber, true)]
        [TestCase(BlockKind.HouseTimber, true)]
        [TestCase(BlockKind.Stone, false)]
        [TestCase(BlockKind.MeadowSoil, false)]
        public void TheFillAndEveryEdgeTakeTheSameLight(BlockKind kind, bool brown)
        {
            Set(4, 4, kind);
            var blocks = Paint().Blocks;
            Assert.Greater(blocks.Count, 1);
            Assert.IsTrue(blocks.All(shape => shape.IsBrown == brown));
        }

        [Test]
        public void BoardsAndThingsTakeBrownLightAndStoneKeepsItsOwn()
        {
            Set(4, 4, BlockKind.Stone, BlockShape.Platform, WallKind.BuiltTimber);
            Set(6, 4, BlockKind.None, wall: WallKind.Stone);
            objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(3, 4)));
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(8, 4), 4));
            ChunkShapes shapes = Paint();
            CollectionAssert.AreEqual(new[] { true, true, false }, shapes.Walls.Select(shape => shape.IsBrown));
            Assert.IsTrue(shapes.Blocks.Concat(shapes.Behind).Concat(shapes.Objects).All(shape => shape.IsBrown));
            Assert.AreEqual(0x080c14ffu, PlainLook.Read(Sheets.Read(OfTheGame)).DeepInk);
            Assert.AreEqual(Ink, Look().DeepInk);
        }

        private ChunkShapes Paint(int x = 0, int y = 0, PlainLook look = null)
        {
            var into = new ChunkShapes();
            new ChunkPainter(look ?? Look(), world, objects, has).Paint(new Chunk(x, y), into);
            return into;
        }

        private void Set(int x, int y, BlockKind kind, BlockShape shape = BlockShape.Full, WallKind wall = WallKind.None) =>
            world[new Spot(x, y)] = new Block(kind, shape, wall);

        // Colour and the box round it, rounded, so that lists can be compared.
        private static string Say(LookShape shape)
        {
            var corners = Enumerable.Range(0, shape.Corners).Select(shape.Corner).ToList();
            return Say(shape.Colour, corners.Min(c => c.X), corners.Min(c => c.Y), corners.Max(c => c.X), corners.Max(c => c.Y));
        }

        private static string Say(uint colour, double left, double bottom, double right, double top) => string.Format(
            CultureInfo.InvariantCulture, "{0:x8} {1:0.###},{2:0.###} {3:0.###},{4:0.###}", colour, left, bottom, right, top);

        private static string[] Said(IEnumerable<LookShape> shapes) => shapes.Select(Say).ToArray();

        private static void Same(IEnumerable<LookShape> shapes, params string[] expected) =>
            CollectionAssert.AreEqual(expected, Said(shapes), string.Join("\n", Said(shapes)));

        [Test]
        public void ABlockInTheOpenHasItsEdgesAllRound()
        {
            Set(3, 4, BlockKind.Stone);
            Same(Paint().Blocks,
                Say(0x100000FF, 3, 4, 4, 5),
                Say(0x100001FF, 3, 4.8, 4, 5),
                Say(0x100002FF, 3, 4, 4, 4.15),
                Say(Ink, 3, 4.9, 4, 5),
                Say(Ink, 3, 4, 4, 4.1),
                Say(Ink, 3, 4, 3.1, 5),
                Say(Ink, 3.9, 4, 4, 5));
        }

        [Test]
        public void TwoOfOneKindMergeAndTwoKindsMeetAtACrack()
        {
            Set(3, 4, BlockKind.Stone);
            Set(4, 4, BlockKind.Stone);
            var merged = Said(Paint().Blocks);
            Assert.IsFalse(merged.Contains(Say(Ink, 3.9, 4, 4, 5)), "no line between them");
            Assert.IsFalse(merged.Contains(Say(Ink, 4, 4, 4.1, 5)));
            Assert.IsFalse(merged.Any(one => one.StartsWith($"{Crack:x8}")));

            Set(4, 4, BlockKind.MeadowSoil);
            Set(3, 5, BlockKind.MeadowSoil);
            var two = Said(Paint().Blocks);
            // Each pair is marked once: by the one below and by the one on the right.
            CollectionAssert.AreEquivalent(
                new[] { Say(Crack, 3, 4.95, 4, 5), Say(Crack, 4, 4, 4.05, 5) },
                two.Where(one => one.StartsWith($"{Crack:x8}")).ToArray());
        }

        [Test]
        public void TheGrassIsOnlyWhereTheAirIsAbove()
        {
            Set(3, 4, BlockKind.MeadowSoil);
            string band = Say(0x200003FF, 3, 4.7, 4, 5);
            string blade = Say(0x200001FF, 3, 4.8, 4, 5);
            CollectionAssert.IsSubsetOf(new[] { band, blade }, Said(Paint().Blocks));
            // Under a Block of any shape, and in front of a back wall as in a dug hole, the soil is bare.
            foreach (var above in new[]
            {
                new Block(BlockKind.Stone), new Block(BlockKind.Timber, BlockShape.Platform),
                new Block(BlockKind.None, wall: WallKind.Stone)
            })
            {
                world[new Spot(3, 5)] = above;
                var bare = Said(Paint().Blocks);
                CollectionAssert.DoesNotContain(bare, band, above.ToString());
                CollectionAssert.DoesNotContain(bare, blade, above.ToString());
            }
            // The hole still has its ink line.
            CollectionAssert.Contains(Said(Paint().Blocks), Say(Ink, 3, 4.9, 4, 5));
        }

        [Test]
        public void TheTopEdgeOfOtherGroundIsThereInAHoleToo()
        {
            Set(3, 4, BlockKind.Stone);
            Set(3, 5, BlockKind.None, wall: WallKind.Stone);
            CollectionAssert.Contains(Said(Paint().Blocks), Say(0x100001FF, 3, 4.8, 4, 5));
        }

        [Test]
        public void LooseGroundHasABrokenTopAndItsMarks()
        {
            Set(3, 4, BlockKind.Rubble);
            var shapes = Said(Paint().Blocks);
            CollectionAssert.IsSubsetOf(new[]
            {
                Say(0x300001FF, 3.1, 4.8, 3.3, 5), Say(0x300001FF, 3.6, 4.8, 3.9, 5),
                Say(0x300004FF, 3.1, 4.2, 3.4, 4.3), Say(0x300005FF, 3.2, 4.45, 3.8, 4.55),
                Say(0x300006FF, 3.4, 4.6, 3.8, 4.9)
            }, shapes, string.Join("\n", shapes));
            CollectionAssert.DoesNotContain(shapes, Say(0x300001FF, 3, 4.8, 4, 5));
        }

        [Test]
        public void APlatformHasItsBracketsOnlyAtItsEnds()
        {
            for (int x = 30; x <= 33; x++)
                Set(x, 4, BlockKind.Timber, BlockShape.Platform);
            var left = Paint(0).Blocks;
            var right = Paint(1).Blocks;
            // Over the border of two Chunks it is one board.
            Same(left,
                Say(0x400000FF, 30, 4.75, 31, 5), Say(0x400001FF, 30, 4.55, 30.2, 4.75),
                Say(Ink, 30, 4.9, 31, 5), Say(Ink, 30, 4.75, 31, 4.85), Say(Ink, 30, 4.75, 30.1, 5),
                Say(0x400000FF, 31, 4.75, 32, 5),
                Say(Ink, 31, 4.9, 32, 5), Say(Ink, 31, 4.75, 32, 4.85));
            Same(right,
                Say(0x400000FF, 0, 4.75, 1, 5),
                Say(Ink, 0, 4.9, 1, 5), Say(Ink, 0, 4.75, 1, 4.85),
                Say(0x400000FF, 1, 4.75, 2, 5), Say(0x400002FF, 1.8, 4.55, 2, 4.75),
                Say(Ink, 1, 4.9, 2, 5), Say(Ink, 1, 4.75, 2, 4.85), Say(Ink, 1.9, 4.75, 2, 5));
        }

        [Test]
        public void ABlockOnAPlatformOrBesideOneIsInTheOpenThere()
        {
            Set(3, 4, BlockKind.Stone);
            Set(3, 5, BlockKind.Timber, BlockShape.Platform);
            CollectionAssert.Contains(Said(Paint().Blocks), Say(Ink, 3, 4.9, 4, 5));
        }

        [Test]
        public void ABackWallShowsWhereNoWholeBlockHidesIt()
        {
            Set(1, 1, BlockKind.None, wall: WallKind.BuiltTimber);
            Set(2, 1, BlockKind.Timber, BlockShape.Platform, WallKind.Stone);
            Set(3, 1, BlockKind.Stone, wall: WallKind.Stone);
            Same(Paint().Walls,
                Say(0x500001FF, 1, 1, 2, 2), Say(0x500002FF, 1, 1.5, 2, 1.6),
                Say(0x500000FF, 2, 1, 3, 2));
        }

        [Test]
        public void AHalfBlockAndASlopeKeepTheirFill()
        {
            Set(3, 4, BlockKind.Stone, BlockShape.Half);
            Set(5, 4, BlockKind.Stone, BlockShape.RisesRight);
            Set(7, 4, BlockKind.Stone, BlockShape.CeilingRisesLeft);
            var shapes = Paint().Blocks.Where(one => one.Colour == 0x100000FF).ToList();
            Same(shapes, Say(0x100000FF, 3, 4, 4, 4.5), Say(0x100000FF, 5, 4, 6, 5), Say(0x100000FF, 7, 4, 8, 5));
            Assert.AreEqual(new[] { 4, 3, 3 }, shapes.Select(one => one.Corners).ToArray());
            // The slope that rises to the right is full at its right.
            var slope = Enumerable.Range(0, 3).Select(shapes[1].Corner).ToList();
            CollectionAssert.DoesNotContain(slope, (5f, 5f));
            // The ceiling that rises to the left is full above, and at its right down to the floor of the Spot.
            var ceiling = Enumerable.Range(0, 3).Select(shapes[2].Corner).ToList();
            CollectionAssert.DoesNotContain(ceiling, (7f, 4f));
        }

        [Test]
        public void AnOpenDoorUsesItsOwnShapesWithTheSameOutlineOrFallsBackIfAbsent()
        {
            Set(3, 3, BlockKind.Stone);
            var door = new WorldObject(ItemKind.Door, new Spot(3, 4));
            objects.Put(door);
            var look = PlainLook.Read(Sheets.Read(OfTheGame));
            var shut = Paint(look: look).Objects;
            Assert.AreEqual(8, shut.Count);
            Assert.AreEqual(3.97f, shut[4].Corner(2).X, 0.001);
            Assert.AreEqual(4f, shut[4].Corner(0).Y, 0.001, "a shut door reaches the floor");
            var body = new Body(1.5f, 5, 0.8f, 0.8f);
            var host = new ObjectHost(objects, new LooseItems());
            Assert.AreEqual(Refusal.None, host.Decide(1, ObjectRequest.UseDoor(1, door.Spot, body.X, body.Y, open: true),
                body, Array.Empty<Body>(), Bag.ToStartWith(), Guid.NewGuid()).Refusal);
            var open = Paint(look: look).Objects;
            Assert.AreEqual(8, open.Count);
            Assert.AreEqual(4, open.Take(4).Count(part => part.Colour == shut[0].Colour));
            Assert.AreEqual(3.37f, open[1].Corner(2).X, 0.001, "outline around the narrow post");
            Assert.AreEqual(3.34f, open[5].Corner(2).X, 0.001);
            Assert.AreEqual(5.86f, open[4].Corner(0).Y, 0.001, "lintel");
            Same(Paint().Objects, Say(0x600004FF, 3.1, 4, 3.9, 6));
        }

        [Test]
        public void BareSoilHasADashedLineInAHoleOrUnderABoardButNoneUnderStone()
        {
            Set(3, 4, BlockKind.MeadowSoil);
            string[] Bare() => Said(Paint().Blocks.Where(part => part.Colour == 0x200004FF));
            Assert.IsEmpty(Bare());
            foreach (Block above in new[] { new Block(BlockKind.None, wall: WallKind.Stone), new Block(BlockKind.Timber, BlockShape.Platform) })
            {
                world[new Spot(3, 5)] = above;
                CollectionAssert.AreEqual(new[] { Say(0x200004FF, 3.1, 4.8, 3.3, 5), Say(0x200004FF, 3.6, 4.8, 3.9, 5) }, Bare());
            }
            Set(3, 5, BlockKind.Stone);
            Assert.IsEmpty(Bare());
        }

        [Test]
        public void HalfABlockHidesOnlyHalfTheOtherSideEvenAcrossChunks()
        {
            Set(31, 4, BlockKind.Stone, BlockShape.Half, WallKind.Stone);
            Set(32, 4, BlockKind.Rubble);
            var half = Paint();
            Assert.AreEqual(1, half.Walls.Count);
            Same(half.Blocks, Say(0x100000FF, 31, 4, 32, 4.5), Say(0x100001FF, 31, 4.3, 32, 4.5),
                Say(0x100002FF, 31, 4, 32, 4.15), Say(Ink, 31, 4.4, 32, 4.5), Say(Ink, 31, 4, 32, 4.1),
                Say(Ink, 31, 4, 31.1, 4.5));
            var full = Paint(1).Blocks;
            Same(full.Where(one => one.Colour == Crack), Say(Crack, 0, 4, 0.05, 4.5));
            CollectionAssert.Contains(Said(full), Say(Ink, 0, 4.5, 0.1, 5));
            CollectionAssert.DoesNotContain(Said(full), Say(Ink, 0, 4, 0.1, 5));
            Set(31, 4, BlockKind.Rubble, BlockShape.Half);
            Assert.IsFalse(Paint(1).Blocks.Any(part => part.Colour == Crack));
        }

        [Test]
        public void TheSheetSetsTheHeightTheCoveredIntervalAndTheStyleOfBareSoil()
        {
            int first = Small.IndexOf("'Half':", StringComparison.Ordinal);
            int last = Small.IndexOf("'RisesRight':", StringComparison.Ordinal);
            string sheet = Small.Substring(0, first) + Small.Substring(first, last - first).Replace("0.5", "0.4") + Small.Substring(last);
            var look = PlainLook.Read(sheet.Replace("'bareTopStyle': 'broken'", "'bareTopStyle': 'solid'").Replace('\'', '"'));
            Set(3, 4, BlockKind.MeadowSoil, BlockShape.Half);
            Set(3, 5, BlockKind.None, wall: WallKind.Stone);
            Set(4, 4, BlockKind.Stone);
            CollectionAssert.IsSubsetOf(new[]
            {
                Say(0x200000FF, 3, 4, 4, 4.4), Say(0x200004FF, 3, 4.2, 4, 4.4),
                Say(Crack, 4, 4, 4.05, 4.4), Say(Ink, 4, 4.4, 4.1, 5)
            }, Said(Paint(look: look).Blocks));
        }

        [Test]
        public void CoveredFacesHaveNoShiningSeam()
        {
            Set(4, 4, BlockKind.Stone);
            Set(4, 5, BlockKind.Stone, BlockShape.RisesRight);
            Set(4, 3, BlockKind.Stone, BlockShape.CeilingRisesLeft);
            Set(3, 4, BlockKind.Stone, BlockShape.RisesRight);
            Set(5, 4, BlockKind.Stone, BlockShape.RisesLeft);
            // Only the fill of the middle Block lies wholly in this Spot.
            Same(Paint().Blocks.Where(part => Enumerable.Range(0, part.Corners).Select(part.Corner)
                .All(p => p.X >= 4 && p.X <= 5 && p.Y >= 4 && p.Y <= 5)), Say(0x100000FF, 4, 4, 5, 5));
            Set(4, 5, BlockKind.Rubble, BlockShape.Half);
            Same(Paint().Blocks.Where(part => part.Colour == Crack), Say(Crack, 4, 4.95, 5, 5));
            Set(4, 5, BlockKind.Stone, BlockShape.CeilingRisesLeft);
            CollectionAssert.Contains(Said(Paint().Blocks), Say(0x100001FF, 4, 4.8, 5, 5));
        }

        [TestCase(BlockShape.RisesRight, true, true)]
        [TestCase(BlockShape.RisesLeft, true, false)]
        [TestCase(BlockShape.CeilingRisesRight, false, true)]
        [TestCase(BlockShape.CeilingRisesLeft, false, false)]
        public void SlopeEdgesAreScaledAndStayInsideTheTriangle(BlockShape shape, bool floor, bool rises)
        {
            Set(3, 4, BlockKind.Stone, shape);
            var parts = Paint().Blocks;
            Assert.AreEqual(3, parts[0].Corners);
            float Depth((float X, float Y) p) => ((rises ? p.X - 3 : 4 - p.X) - (p.Y - 4)) * (floor ? 1 : -1);
            foreach (var part in parts)
                for (int i = 0; i < part.Corners; i++)
                {
                    var p = part.Corner(i);
                    Assert.That(p.X, Is.InRange(3f, 4f));
                    Assert.That(p.Y, Is.InRange(4f, 5f));
                    Assert.GreaterOrEqual(Depth(p), -0.00001f, Say(part));
                }
            float Thickness(uint colour) => parts.Where(one => one.Colour == colour)
                .Select(one => Enumerable.Range(0, one.Corners).Select(one.Corner).Max(Depth)).Min();
            Assert.AreEqual(0.15, Thickness(Ink), 0.0001);
            Assert.AreEqual(floor ? 0.3 : 0.225, Thickness(floor ? 0x100001FFu : 0x100002FFu), 0.0001);
        }

        [Test]
        public void SlopingGrassHasTheSameHeightAndTheBareLineFollowsTheSlope()
        {
            Set(3, 4, BlockKind.MeadowSoil, BlockShape.RisesRight);
            var band = Paint().Blocks.Single(one => one.Colour == 0x200003FF);
            // Diagonal drop scales by slopeScale (1.5 * 0.3 = 0.45) so thickness matches flat ground at x = 4.
            Assert.AreEqual(4.55f, Enumerable.Range(0, band.Corners).Select(band.Corner).Where(p => p.X == 4).Min(p => p.Y), 0.0001);
            Set(4, 4, BlockKind.MeadowSoil, BlockShape.Half);
            var halfBand = Paint().Blocks.Single(one => one.Colour == 0x200003FF && Enumerable.Range(0, one.Corners).Any(i => one.Corner(i).X > 4.5f));
            Assert.AreEqual(4.2f, Enumerable.Range(0, halfBand.Corners).Select(halfBand.Corner).Min(p => p.Y), 0.0001);
            Set(4, 4, BlockKind.None);
            Set(3, 5, BlockKind.None, wall: WallKind.Stone);
            var bare = Paint().Blocks;
            Assert.IsFalse(bare.Any(one => one.Colour == 0x200003FF || one.Colour == 0x200001FF));
            Same(bare.Where(one => one.Colour == 0x200004FF), Say(0x200004FF, 3.1, 4, 3.3, 4.3),
                Say(0x200004FF, 3.6, 4.3, 3.9, 4.9));
            Set(3, 4, BlockKind.Rubble, BlockShape.RisesRight);
            Assert.IsFalse(Paint().Blocks.Any(one => one.Colour >= 0x300004FF && one.Colour <= 0x300006FF));
        }

        [Test]
        public void AClippedDashAtTheTipKeepsAllOfItsArea()
        {
            // First dash from 0.1 to 0.3 on a right-going ramp. Its width of 0.2 reaches the
            // bottom over the first 0.1. The strip loses a triangle of area 0.005 at that end.
            var look = PlainLook.Read(Small.Replace("'slopeScale': 1.5", "'slopeScale': 1").Replace('\'', '"'));
            Set(3, 4, BlockKind.Rubble, BlockShape.RisesRight);
            var pieces = Paint(look: look).Blocks.Where(one => one.Colour == 0x300001FF && one.Corner(0).X < 3.5f);
            double area = 0;
            foreach (LookShape part in pieces)
                for (int i = 0; i < part.Corners; i++)
                {
                    var p = part.Corner(i);
                    var q = part.Corner((i + 1) % part.Corners);
                    area += ((double)p.Y * q.X - (double)p.X * q.Y) / 2;
                }
            Assert.AreEqual(0.035, area, 0.00001);
        }

        [Test]
        public void ASwitchedOffBlockIsNotDrawnAndTheWallBehindItIs()
        {
            world[new Spot(3, 4)] = new Block(BlockKind.Stone, wall: WallKind.Stone).Switched(true);
            var shapes = Paint();
            Assert.IsEmpty(shapes.Blocks);
            Assert.AreEqual(1, shapes.Walls.Count);
        }

        [Test]
        public void WhatTheSheetDoesNotKnowIsDrawnAsItsStandIn()
        {
            Set(3, 4, BlockKind.Snow);
            Set(5, 4, BlockKind.None, wall: WallKind.FrozenSoil);
            var shapes = Paint();
            Assert.AreEqual(0x100000FFu, shapes.Blocks[0].Colour);
            Assert.AreEqual(0x500000FFu, shapes.Walls[0].Colour);
        }

        [Test]
        public void EveryShapeGoesRoundTheSameWay()
        {
            Set(3, 4, BlockKind.Rubble);
            Set(3, 8, BlockKind.Stone, BlockShape.RisesLeft);
            Set(5, 8, BlockKind.Stone, BlockShape.CeilingRisesRight);
            Set(7, 8, BlockKind.Timber, BlockShape.Platform, WallKind.BuiltTimber);
            objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(9, 4)));
            var shapes = Paint();
            foreach (LookShape shape in shapes.All)
            {
                double twice = 0;
                for (int i = 0; i < shape.Corners; i++)
                {
                    (float x, float y) = shape.Corner(i);
                    (float nextX, float nextY) = shape.Corner((i + 1) % shape.Corners);
                    twice += (double)x * nextY - (double)nextX * y;
                }
                // Clockwise, with y up.
                Assert.Less(twice, 0, Say(shape));
            }
        }

        [Test]
        public void ALampIsDrawnOnceWithItsOutlineFirstAndItsFlameGlows()
        {
            objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(3, 4)));
            var front = Paint().Objects;
            Assert.AreEqual(4, front.Count);
            Assert.AreEqual(Say(Ink, 3, 3.75, 4, 4.75), Say(front[0]));
            // A triangle's outline: each corner twice as far as the outline is wide, away from the middle.
            Assert.AreEqual(Ink, front[1].Colour);
            Assert.AreEqual(3, front[1].Corners);
            Assert.Less(Enumerable.Range(0, 3).Min(i => front[1].Corner(i).X), 3.3f - 0.3f);
            Assert.Greater(Enumerable.Range(0, 3).Max(i => front[1].Corner(i).Y), 4.8f + 0.49f);
            Assert.AreEqual(Say(0x600001FF, 3.25, 4, 3.75, 4.5), Say(front[2]));
            Assert.AreEqual(Say(0x600002FF, 3.3, 4.5, 3.7, 4.8), Say(front[3]));
            CollectionAssert.AreEqual(new[] { false, false, false, true }, front.Select(one => one.Glows).ToArray());
        }

        [Test]
        public void ALineHasAnOutlineWiderThanItself()
        {
            PlainLook look = PlainLook.Read(Small.Replace('\'', '"').Replace(
                "{ \"kind\": \"rect\", \"x\": 0.25, \"y\": 0, \"w\": 0.5, \"h\": 0.5, \"color\": \"#600001\" }",
                "{ \"kind\": \"line\", \"x1\": 0.5, \"y1\": 0, \"x2\": 0.5, \"y2\": 1, \"w\": 0.2, \"color\": \"#600001\" }"));
            objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(3, 4)));
            var into = new ChunkShapes();
            new ChunkPainter(look, world, objects).Paint(new Chunk(0, 0), into);
            Assert.AreEqual(Say(Ink, 3.15, 4, 3.85, 5), Say(into.Objects[0]));
            Assert.AreEqual(Say(0x600001FF, 3.4, 4, 3.6, 5), Say(into.Objects[2]));
        }

        [Test]
        public void ATreeStandsBehindAndIsAsHighAsItIs()
        {
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(3, 4), 8));
            var shapes = Paint();
            // Twice as high as drawn, and it may reach over the edge of its Spot.
            Same(shapes.Behind, Say(0x600003FF, 2, 10, 5, 12));
            Assert.IsEmpty(shapes.Objects);
        }

        [Test]
        public void TheGroundLiesOverWhatStandsOnItAndTreesLieUnderTheOtherThings()
        {
            Set(3, 3, BlockKind.Stone);
            Set(5, 4, BlockKind.None, wall: WallKind.BuiltTimber);
            objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(3, 4)));
            objects.Put(new WorldObject(ObjectKind.Tree, new Spot(7, 4), 4));
            var shapes = Paint();
            var backToFront = new[] { shapes.Walls, shapes.Behind, shapes.Objects, shapes.Blocks };
            CollectionAssert.DoesNotContain(backToFront.Select(one => one.Count).ToArray(), 0);
            CollectionAssert.AreEqual(backToFront.SelectMany(one => one).Select(Say).ToArray(), shapes.All.Select(Say).ToArray());
        }

        [Test]
        public void AnObjectBelongsToTheChunkOfItsLowestLeftSpot()
        {
            objects.Put(new WorldObject(ObjectKind.Door, new Spot(3, 31), 1));
            Same(Paint(0, 0).Objects, Say(0x600004FF, 3.1, 31, 3.9, 33));
            Assert.IsEmpty(Paint(0, 1).Objects);
        }

        [Test]
        public void WhatNobodySeesAndWhatTheSheetDoesNotKnowAreNotDrawn()
        {
            objects.Put(new WorldObject(ObjectKind.Start, new Spot(3, 4)));
            objects.Put(new WorldObject(ObjectKind.Pot, new Spot(5, 4)));
            Assert.IsEmpty(Paint().All);
        }

        [Test]
        public void AChunkIsPaintedFromItsOwnCorner()
        {
            Set(35, 68, BlockKind.Stone);
            Assert.AreEqual(Say(0x100000FF, 3, 4, 4, 5), Say(Paint(1, 2).Blocks[0]));
        }

        [Test]
        public void NoEdgeIsDrawnTowardsGroundThatHasNotCome()
        {
            Set(31, 4, BlockKind.Stone);
            Set(31, 8, BlockKind.Timber, BlockShape.Platform);
            // A Guest reads air in the Chunk that has not come.
            has = chunk => chunk != new Chunk(1, 0);
            var shapes = Said(Paint().Blocks);
            CollectionAssert.DoesNotContain(shapes, Say(Ink, 31.9, 4, 32, 5));
            CollectionAssert.Contains(shapes, Say(Ink, 31, 4, 31.1, 5));
            // Nor does the board end there, for all that this PC knows.
            CollectionAssert.DoesNotContain(shapes, Say(0x400002FF, 31.8, 8.55, 32, 8.75));
            CollectionAssert.Contains(shapes, Say(0x400001FF, 31, 8.55, 31.2, 8.75));
        }

        [Test]
        public void TheEdgeOfTheWorldIsNoEdgeOfABlock()
        {
            Set(0, 0, BlockKind.Stone);
            var shapes = Said(Paint().Blocks);
            CollectionAssert.DoesNotContain(shapes, Say(Ink, 0, 0, 0.1, 1));
            CollectionAssert.DoesNotContain(shapes, Say(Ink, 0, 0, 1, 0.1));
            Assert.IsFalse(shapes.Any(one => one.StartsWith($"{Crack:x8}")), "and no crack");
        }

        [Test]
        public void ASheetThatIsWrongIsRefused()
        {
            foreach (string wrong in new[]
            {
                "", "{", "[]", "{}", Small.Replace('\'', '"') + "}",
                Small.Replace("'right':[0,0.5]", "'right':[0,1.2]").Replace('\'', '"'),
                Small.Replace("'x2':1,'y2':0.5", "'x2':0.75,'y2':0.5").Replace('\'', '"'),
                Small.Replace('\'', '"').Replace("#100000", "#1000"),
                Small.Replace('\'', '"').Replace("\"kind\": \"rect\"", "\"kind\": \"circle\""),
                Small.Replace('\'', '"').Replace("'Stone', 'wall'", "'Stone', 'wall'").Replace("\"block\": \"Stone\"", "\"block\": \"Brick\"")
            })
                Assert.Throws<FormatException>(() => PlainLook.Read(wrong), wrong.Length > 60 ? wrong.Substring(0, 60) : wrong);
        }

        // ---- The real sheet, and the World of the first evening

        private const string OfTheArt = "docs/design-system/plain-blocks.json";
        private const string OfTheGame = "game/Assets/Lantern/Resources/PlainBlocks.json";

        [Test]
        public void TheGamesCopyIsTheSheet() => Assert.AreEqual(Sheets.Read(OfTheArt), Sheets.Read(OfTheGame));

        [Test]
        public void TheSheetKnowsAllThatTheFirstWorldIsMadeOf()
        {
            PlainLook look = PlainLook.Read(Sheets.Read(OfTheGame));
            SavedWorld saved = FeelWorld.New(Guid.NewGuid(), "Feel");
            var missing = new SortedSet<string>();
            for (int y = 0; y < saved.World.Height; y++)
                for (int x = 0; x < saved.World.Width; x++)
                {
                    Block block = saved.World[new Spot(x, y)];
                    if (block.Kind != BlockKind.None && !look.Knows(block.Kind))
                        missing.Add(block.Kind.ToString());
                    if (block.Wall != WallKind.None && !look.Knows(block.Wall))
                        missing.Add(block.Wall.ToString());
                }
            foreach (WorldObject it in saved.Objects.All)
                if (!look.Knows(it.Kind))
                    missing.Add(it.Kind.ToString());
            CollectionAssert.IsEmpty(missing);
        }

        // Unity's mesh takes 65535 corners unless it is told to take more, so the shell must know these.
        [Test]
        public void TheFullestChunkOfTheFirstWorldIsKnown()
        {
            SavedWorld saved = FeelWorld.New(Guid.NewGuid(), "Feel");
            var painter = new ChunkPainter(PlainLook.Read(Sheets.Read(OfTheGame)), saved.World, saved.Objects);
            var into = new ChunkShapes();
            int shapes = 0, corners = 0;
            foreach (Chunk chunk in saved.World.Chunks)
            {
                painter.Paint(chunk, into);
                shapes = Math.Max(shapes, into.All.Count());
                foreach (List<LookShape> layer in new[] { into.Walls, into.Behind, into.Objects, into.Blocks })
                    corners = Math.Max(corners, layer.Sum(one => one.Corners));
            }
            Assert.AreEqual((1839, 6311), (shapes, corners));
        }

        [Test]
        public void NoLayerOfAChunkNeedsMoreCornersThanASmallMeshHas()
        {
            var painter = new ChunkPainter(PlainLook.Read(Sheets.Read(OfTheGame)), world, objects);
            // The dearest Block is loose rubble with air all round it, and the dearest wall one of timber.
            for (int y = 32; y < 64; y++)
                for (int x = 32; x < 64; x++)
                    Set(x, y, (x + y) % 2 == 0 ? BlockKind.Rubble : BlockKind.None, wall: WallKind.BuiltTimber);
            var into = new ChunkShapes();
            painter.Paint(new Chunk(1, 1), into);
            // 512 Blocks of 12 shapes, and 512 walls of 3.
            Assert.AreEqual((512 * 12 * 4, 512 * 3 * 4), (into.Blocks.Sum(one => one.Corners), into.Walls.Sum(one => one.Corners)));

            // The dearest object for its room is a lamp.
            for (int y = 32; y < 64; y++)
                for (int x = 32; x < 64; x++)
                {
                    Set(x, y, BlockKind.None);
                    objects.Put(new WorldObject(ObjectKind.Lamp, new Spot(x, y)));
                }
            painter.Paint(new Chunk(1, 1), into);
            Assert.AreEqual(1024 * 60, into.Objects.Sum(one => one.Corners));
        }
    }
}
