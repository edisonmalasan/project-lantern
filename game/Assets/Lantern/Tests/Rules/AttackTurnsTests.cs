using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class AttackTurnsTests
    {
        private const int Ann = 1, Ben = 2;

        [Test]
        public void ThreeMayAttackOnePlayerAndTheOthersWait()
        {
            var turns = new AttackTurns();

            Assert.IsTrue(turns.TryTake(mob: 10, player: Ann));
            Assert.IsTrue(turns.TryTake(11, Ann));
            Assert.IsTrue(turns.TryTake(12, Ann));
            Assert.IsFalse(turns.TryTake(13, Ann));
            Assert.IsFalse(turns.Has(13));
        }

        [Test]
        public void EveryPlayerHasThreeOfTheirOwn()
        {
            var turns = Full(Ann);

            Assert.IsTrue(turns.TryTake(20, Ben));
            Assert.IsTrue(turns.TryTake(21, Ben));
            Assert.IsTrue(turns.TryTake(22, Ben));
            Assert.IsFalse(turns.TryTake(23, Ben));
        }

        [Test]
        public void ATurnGivenBackGoesToTheNextWhoAsks()
        {
            var turns = Full(Ann);

            turns.Give(11);

            Assert.IsFalse(turns.Has(11));
            Assert.IsTrue(turns.TryTake(13, Ann));
            Assert.IsFalse(turns.TryTake(11, Ann));
        }

        [Test]
        public void GivingBackWhatOneDoesNotHaveFreesNothing()
        {
            var turns = Full(Ann);

            turns.Give(13);
            turns.Give(13);

            Assert.IsFalse(turns.TryTake(14, Ann));
        }

        [Test]
        public void AskingAgainDoesNotUseASecondTurn()
        {
            var turns = new AttackTurns();

            Assert.IsTrue(turns.TryTake(10, Ann));
            Assert.IsTrue(turns.TryTake(10, Ann));
            Assert.IsTrue(turns.TryTake(11, Ann));
            Assert.IsTrue(turns.TryTake(12, Ann));

            // And one who has a turn may ask again when all three are taken.
            Assert.IsTrue(turns.TryTake(10, Ann));
        }

        [Test]
        public void AMobThatGoesForAnotherPlayerLeavesItsTurnBehind()
        {
            var turns = Full(Ann);

            Assert.IsTrue(turns.TryTake(10, Ben));

            Assert.IsTrue(turns.TryTake(13, Ann));
        }

        // The attack on the first is over either way: an attack has one target.
        [Test]
        public void AlsoWhenTheOtherPlayerHasNoTurnFree()
        {
            var turns = Full(Ann);
            Assert.IsTrue(turns.TryTake(20, Ben) && turns.TryTake(21, Ben) && turns.TryTake(22, Ben));

            Assert.IsFalse(turns.TryTake(10, Ben));

            Assert.IsFalse(turns.Has(10));
            Assert.IsTrue(turns.TryTake(13, Ann));
        }

        [Test]
        public void WhenAPlayerIsGoneTheirTurnsAreNobodys()
        {
            var turns = Full(Ann);
            Assert.IsTrue(turns.TryTake(20, Ben));

            turns.Forget(Ann);

            Assert.IsFalse(turns.Has(10));
            Assert.IsFalse(turns.Has(11));
            Assert.IsFalse(turns.Has(12));
            Assert.IsTrue(turns.Has(20));
        }

        private static AttackTurns Full(int player)
        {
            var turns = new AttackTurns();
            for (int mob = 10; mob < 13; mob++)
                Assert.IsTrue(turns.TryTake(mob, player));
            return turns;
        }
    }
}
