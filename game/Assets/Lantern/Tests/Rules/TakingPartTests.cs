using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed class TakingPartTests
    {
        private const int Cart = 10, Shears = 11, Ann = 1, Ben = 2, Cas = 3;

        [Test]
        public void WhoHitItTakesPart()
        {
            var part = new TakingPart();
            part.Hit(Cart, Ben);
            part.Hit(Cart, Ann);
            part.Hit(Cart, Ann);
            part.Hit(Shears, Cas);

            CollectionAssert.AreEqual(new[] { Ann, Ben }, part.Of(Cart, now: 100));
            CollectionAssert.AreEqual(new[] { Cas }, part.Of(Shears, 100));
        }

        [Test]
        public void AndWhoHealedFreedPulledOrPassedLightToOneWhoDidInTheLastTenSeconds()
        {
            var part = new TakingPart();
            part.Helped(helper: Ben, helped: Ann, now: 50);
            part.Hit(Cart, Ann);

            CollectionAssert.AreEqual(new[] { Ann, Ben }, part.Of(Cart, 60));
            CollectionAssert.AreEqual(new[] { Ann }, part.Of(Cart, 60.5));
        }

        [Test]
        public void HelpForSomebodyWhoDidNotHitItDoesNotCount()
        {
            var part = new TakingPart();
            part.Hit(Cart, Ann);
            part.Helped(Cas, Ben, 100);
            // Nor help for a helper.
            part.Helped(Ben, Ann, 100);

            CollectionAssert.AreEqual(new[] { Ann, Ben }, part.Of(Cart, 100));
        }

        [Test]
        public void ALaterHelpCountsAgain()
        {
            var part = new TakingPart();
            part.Hit(Cart, Ann);
            part.Helped(Ben, Ann, 10);
            part.Helped(Ben, Ann, 40);

            CollectionAssert.AreEqual(new[] { Ann, Ben }, part.Of(Cart, 45));
        }

        [Test]
        public void WhoLeftNoLongerTakesPartInAnyMobsFall()
        {
            var part = new TakingPart();
            part.Hit(Cart, Ann);
            part.Hit(Cart, Ben);
            part.Hit(Shears, Ann);

            part.Forget(Ann);

            CollectionAssert.AreEqual(new[] { Ben }, part.Of(Cart, 0));
            CollectionAssert.IsEmpty(part.Of(Shears, 0));
        }

        [Test]
        public void NorDoesAHelperWhoLeft()
        {
            var part = new TakingPart();
            part.Hit(Cart, Ann);
            part.Helped(Ben, Ann, 0);

            part.Forget(Ben);

            CollectionAssert.AreEqual(new[] { Ann }, part.Of(Cart, 0));
        }

        // A number may be given out again: whoever gets it starts with nothing.
        [Test]
        public void HelpForWhoLeftDoesNotPassToTheNextWithTheirNumber()
        {
            var part = new TakingPart();
            part.Helped(Cas, Ben, 0);

            part.Forget(Ben);
            part.Hit(Cart, Ben);

            CollectionAssert.AreEqual(new[] { Ben }, part.Of(Cart, 0));
        }

        [Test]
        public void OnceTheMobIsGoneItsHitsAreForgotten()
        {
            var part = new TakingPart();
            part.Hit(Cart, Ann);
            part.Hit(Shears, Ann);

            part.Gone(Cart);

            CollectionAssert.IsEmpty(part.Of(Cart, 0));
            CollectionAssert.AreEqual(new[] { Ann }, part.Of(Shears, 0));
        }
    }
}
