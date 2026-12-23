using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class DiggingTests
    {
        // docs/sandbox/first-world-maker.md, the table of cells: what the first pick digs and what the thread holds.
        [TestCase(BlockKind.None, false, false)]
        [TestCase(BlockKind.Frame, false, true)]
        [TestCase(BlockKind.Stone, true, true)]
        [TestCase(BlockKind.Rubble, true, false)]
        [TestCase(BlockKind.Silt, true, false)]
        [TestCase(BlockKind.Timber, true, true)]
        [TestCase(BlockKind.BrassOre, true, true)]
        [TestCase(BlockKind.HardStone, false, true)]
        [TestCase(BlockKind.ColdIronOre, false, true)]
        public void TheFirstPickAndTheThreadKnowWhatABlockIsMadeOf(BlockKind kind, bool firstPickDigs, bool threadHolds)
        {
            Assert.AreEqual(firstPickDigs, Digging.SecondsFor(kind, pick: 1) != null);
            Assert.AreEqual(threadHolds, new Block(kind).HoldsThread);
        }

        // docs/sandbox/weapons-and-rarity.md, section 5: a tunnel 2 high grows by this many Blocks a second.
        [TestCase(BlockKind.Silt, new[] { 3.0, 4, 5, 6 })]
        [TestCase(BlockKind.Stone, new[] { 1.5, 2, 3, 4 })]
        public void ABetterPickDigsFaster(BlockKind kind, double[] tunnel)
        {
            double[] measured = new[] { 1, 3, 5, 7 }.Select(pick => 1 / (double)Digging.SecondsFor(kind, pick)).ToArray();

            Assert.That(measured, Is.EqualTo(tunnel).Within(0.001));
        }

        [Test]
        public void HardGroundOpensToThePickOfStageThree()
        {
            Assert.IsNull(Digging.SecondsFor(BlockKind.HardStone, 2));
            Assert.IsNotNull(Digging.SecondsFor(BlockKind.HardStone, 3));
        }

        [Test]
        public void APickBetweenTwoStagesDigsLikeTheLowerOneAndNoPickDigsNothing()
        {
            Assert.AreEqual(Digging.SecondsFor(BlockKind.Stone, 3), Digging.SecondsFor(BlockKind.Stone, 4));
            Assert.AreEqual(Digging.SecondsFor(BlockKind.Stone, 7), Digging.SecondsFor(BlockKind.Stone, 200));
            Assert.IsNull(Digging.SecondsFor(BlockKind.Silt, 0));
            Assert.IsNull(Digging.SecondsFor(BlockKind.Silt, -1));
        }

        [Test]
        public void ABlockThatIsSwitchedOffHoldsNoThread()
        {
            Assert.IsFalse(new Block(BlockKind.Stone).Switched(true).HoldsThread);
        }

        [Test]
        public void OnlyLooseGroundIsLoose()
        {
            BlockKind[] loose = Enum.GetValues(typeof(BlockKind)).Cast<BlockKind>()
                .Where(kind => Digging.GroundOf(kind) == Ground.Loose).ToArray();

            Assert.AreEqual(new[] { BlockKind.Rubble, BlockKind.Silt }, loose);
        }

        [Test]
        public void EveryKindOfBlockHasAPlaceInTheTable()
        {
            foreach (BlockKind kind in Enum.GetValues(typeof(BlockKind)))
                Assert.DoesNotThrow(() => Digging.GroundOf(kind), kind.ToString());
        }
    }
}
