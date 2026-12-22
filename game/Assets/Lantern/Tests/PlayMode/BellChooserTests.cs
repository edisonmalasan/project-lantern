using System.Linq;
using NUnit.Framework;

namespace Lantern.Tests
{
    /// <summary>The rules for choosing attacks and targets, over many choices.</summary>
    public sealed class BellChooserTests
    {
        [Test]
        public void TheSameAttackNeverComesThreeTimesInARow()
        {
            var random = new System.Random(1);
            foreach (BellMove[] allowed in new[]
            {
                new[] { BellMove.Slam, BellMove.Sweep, BellMove.Toll },
                new[] { BellMove.Slam, BellMove.Sweep }
            })
            {
                var chooser = new BellChooser();
                var moves = Enumerable.Range(0, 3000).Select(_ => chooser.NextMove(allowed, random.Next)).ToList();

                for (int i = 2; i < moves.Count; i++)
                    Assert.IsFalse(moves[i] == moves[i - 1] && moves[i] == moves[i - 2], $"At choice {i}.");
                foreach (BellMove move in allowed)
                    Assert.Greater(moves.Count(made => made == move), 500, $"{move} still happens often.");
                Assert.IsTrue(Enumerable.Range(1, moves.Count - 1).Any(i => moves[i] == moves[i - 1]),
                    "Twice in a row is allowed.");
            }
        }

        [Test]
        public void TargetsTakeTurnsAmongTheLiving()
        {
            var chooser = new BellChooser();
            int[] both = { 7, 3 }, one = { 7 }, three = { 3, 7, 9 };

            Assert.AreEqual(new[] { 3, 7, 3, 7 }, Enumerable.Range(0, 4).Select(_ => chooser.NextTarget(both)));
            Assert.AreEqual(new[] { 7, 7 }, Enumerable.Range(0, 2).Select(_ => chooser.NextTarget(one)));
            Assert.AreEqual(new[] { 9, 3, 7, 9 }, Enumerable.Range(0, 4).Select(_ => chooser.NextTarget(three)));
        }
    }
}
