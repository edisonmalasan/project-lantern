using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class SmallTurnTests
    {
        [Test]
        public void AllSevenShapesTurnWithTheirPaintAndMarksAndTurnBack()
        {
            var world = new World(17, 9);
            var plan = new WorldPlan
            {
                Surface = Enumerable.Range(0, 17).Select(x => x / 3).ToArray(),
                LayerBorder = Enumerable.Range(0, 17).Select(x => x / 5).ToArray(),
                Start = new Spot(4, 6)
            };
            plan.Finds.Add(new Find(FindKind.Hook, new Spot(2, 5)));
            plan.Finds.Add(new Find(FindKind.EmptyPlot, new Spot(3, 1)));
            plan.Ways.Add(new Way(new Area(2, 4, 4, 3), true));
            var room = new Chamber(new Area(1, 2, 7, 4), 3, true, false);
            room.Ledges.Add(new Area(1, 3, 3, 1));
            plan.Chambers.Add(room);
            Block Painted(BlockShape shape) => new Block(BlockKind.Stone, wall: WallKind.Stone)
                .Placed(BlockKind.Timber, shape).Turned(Sickness.Hush).Switched(true).Painted(7).WallPainted(21);
            BlockShape[] before = { BlockShape.Full, BlockShape.RisesLeft, BlockShape.RisesRight, BlockShape.CeilingRisesLeft,
                BlockShape.CeilingRisesRight, BlockShape.Half, BlockShape.Platform };
            BlockShape[] after = { BlockShape.Full, BlockShape.RisesRight, BlockShape.RisesLeft, BlockShape.CeilingRisesRight,
                BlockShape.CeilingRisesLeft, BlockShape.Half, BlockShape.Platform };
            for (int x = 0; x < before.Length; x++)
                world[new Spot(x, 2)] = Painted(before[x]);
            world[new Spot(8, 3)] = Painted(BlockShape.RisesRight);

            WorldMaker.TurnRound(world, plan);
            for (int x = 0; x < after.Length; x++)
            {
                Assert.AreEqual(Painted(after[x]), world[new Spot(16 - x, 2)]);
                Assert.AreEqual(default(Block), world[new Spot(x, 2)]);
            }
            Assert.AreEqual(Painted(BlockShape.RisesLeft), world[new Spot(8, 3)]);
            Assert.AreEqual((5, 3), (plan.Surface[0], plan.LayerBorder[0]));
            Assert.AreEqual(new Spot(12, 6), plan.Start);
            Assert.AreEqual(new Spot(14, 5), plan.Finds[0].Spot);
            Assert.AreEqual(new Spot(6, 1), plan.Finds[1].Spot);
            Assert.AreEqual(new Area(11, 4, 4, 3), plan.Ways.Single().Space);
            Assert.AreEqual(new Area(9, 2, 7, 4), plan.Chambers.Single().Inside);
            Assert.AreEqual(37, plan.Chambers.Single().Slot);
            Assert.AreEqual(new Area(13, 3, 3, 1), plan.Chambers.Single().Ledges.Single());

            WorldMaker.TurnRound(world, plan);
            for (int x = 0; x < before.Length; x++)
                Assert.AreEqual(Painted(before[x]), world[new Spot(x, 2)]);
            Assert.AreEqual(Painted(BlockShape.RisesRight), world[new Spot(8, 3)]);
            Assert.AreEqual((0, 0), (plan.Surface[0], plan.LayerBorder[0]));
            Assert.AreEqual(new Spot(4, 6), plan.Start);
            Assert.AreEqual(new Spot(2, 5), plan.Finds[0].Spot);
            Assert.AreEqual(new Spot(3, 1), plan.Finds[1].Spot);
            Assert.AreEqual(new Area(2, 4, 4, 3), plan.Ways.Single().Space);
            Assert.AreEqual(room.Inside, plan.Chambers.Single().Inside);
            Assert.AreEqual(3, plan.Chambers.Single().Slot);
            Assert.AreEqual(room.Ledges.Single(), plan.Chambers.Single().Ledges.Single());
        }
    }
}
