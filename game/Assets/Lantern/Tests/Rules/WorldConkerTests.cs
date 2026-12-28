using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [Test]
        public void TheConkerTurnsOnTheSameUseUntilRelease()
        {
            Weapon weapon = Weapon.Find(ItemKind.Conker);
            Assert.IsNotNull(weapon);
            Assert.AreEqual(WeaponClass.Steel, weapon.Class);
            var hand = new Hand(weapon);
            hand.Press(0);
            Assert.IsEmpty(hand.Advance(0.099));
            var turns = hand.Advance(1.11);
            CollectionAssert.AreEqual(new[] { 0.1, 0.6, 1.1 }, turns.Select(one => one.At));
            Assert.IsTrue(turns.All(one => one.Kind == HandEventKind.Blow && one.Use == 1));
            Assert.AreEqual(1, hand.Release(1.2).Single().Use);
            Assert.IsEmpty(hand.Advance(2.19));
            Assert.AreEqual(HandEventKind.Ready, hand.Advance(2.2).Single().Kind);
        }
    }
}
