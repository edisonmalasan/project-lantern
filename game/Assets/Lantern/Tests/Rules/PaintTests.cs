using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class PaintTests
    {
        [Test]
        public void EachSurfaceSaysWhetherItTakesPaint()
        {
            foreach (BlockKind kind in Enum.GetValues(typeof(BlockKind)))
            foreach (BlockShape shape in Enum.GetValues(typeof(BlockShape)))
            foreach (WallKind wall in Enum.GetValues(typeof(WallKind)))
            {
                var block = new Block(kind, shape, wall);
                bool front = kind != BlockKind.None && kind != BlockKind.Frame && kind != BlockKind.ClearIce;
                bool through = kind == BlockKind.None || kind == BlockKind.Glass || kind == BlockKind.ClearIce || shape != BlockShape.Full;
                Assert.AreEqual(front, Painting.Takes(block, PaintSide.Block), block.ToString());
                Assert.AreEqual(wall != WallKind.None && through, Painting.Takes(block, PaintSide.Wall), block.ToString());
                Assert.AreEqual(wall != WallKind.None, Painting.Takes(block.Switched(true), PaintSide.Wall), block.ToString());
            }
            var glass = new Block(BlockKind.Glass, wall: WallKind.BuiltBrick);
            foreach (Sickness sickness in new[] { Sickness.Hush, Sickness.Crumble, Sickness.Hurry })
            {
                Assert.IsFalse(Painting.Takes(glass.Turned(sickness), PaintSide.Block));
                Assert.IsTrue(Painting.Takes(glass.Turned(sickness), PaintSide.Wall));
            }
        }

        [Test]
        public void TheFirstSpotChoosesOneSideForTheStroke()
        {
            Assert.AreEqual(PaintSide.Wall, Painting.SideAt(default(Block).Walled(WallKind.Stone)));
            Assert.AreEqual(PaintSide.Block, Painting.SideAt(new Block(BlockKind.Glass, wall: WallKind.Stone)));
            var centre = new Spot(10, 10);
            CollectionAssert.AreEqual(new[] { centre }, Painting.At(ItemKind.Brush, centre));
            CollectionAssert.AreEqual(new[] { centre }, Painting.At(ItemKind.Scraper, centre));
            CollectionAssert.AreEqual(from y in Enumerable.Range(9, 3) from x in Enumerable.Range(9, 3) select new Spot(x, y),
                Painting.At(ItemKind.PaintRoller, centre));
            Assert.Throws<ArgumentOutOfRangeException>(() => Painting.At(ItemKind.SnowRoller, centre).ToArray());
        }
    }
}
