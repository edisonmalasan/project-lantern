using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    /// <summary>The baton in the hand: a swing at the press, and held, the order.</summary>
    public sealed class BatonHandTests
    {
        private Hand hand;

        [SetUp]
        public void ABaton() => hand = new Hand(Weapon.GrumpyBox);

        private static HandEventKind[] Kinds(IEnumerable<HandEvent> heard) => heard.Select(one => one.Kind).ToArray();

        [Test]
        public void HeldItSwingsOnceAndGivesTheOrder()
        {
            var heard = hand.Press(100).Concat(hand.Advance(103)).ToArray();

            CollectionAssert.AreEqual(new[] { HandEventKind.Started, HandEventKind.Blow, HandEventKind.Over,
                HandEventKind.Order, HandEventKind.Ready }, Kinds(heard));
            CollectionAssert.AreEqual(new[] { 100.0, 100, 100.1, 100.3, 100.33 }, heard.Select(one => Math.Round(one.At, 6)));
            Assert.AreEqual(1, heard[3].Use);
        }

        [Test]
        public void LetGoBefore03SecondsThereIsNoOrder()
        {
            var heard = hand.Press(100).Concat(hand.Release(100.29)).Concat(hand.Advance(103)).ToArray();

            CollectionAssert.DoesNotContain(Kinds(heard), HandEventKind.Order);
        }

        [TestCase("dash")]
        [TestCase("knockback")]
        [TestCase("break")]
        public void ADashOrAKnockbackBeforeItStopsTheOrder(string what)
        {
            var heard = hand.Press(100).ToList();
            heard.AddRange(what == "dash" ? hand.Dash(100.2) : what == "knockback" ? hand.Knockback(100.2) : hand.Break(100.2));
            heard.AddRange(hand.Advance(103));

            CollectionAssert.DoesNotContain(Kinds(heard), HandEventKind.Order);
        }

        [Test]
        public void ATapAfterAHeldPressGivesNoOrder()
        {
            hand.Press(100);
            hand.Advance(101);
            hand.Release(101);

            var heard = hand.Press(102).Concat(hand.Release(102.1)).Concat(hand.Advance(104)).ToArray();

            CollectionAssert.DoesNotContain(Kinds(heard), HandEventKind.Order);
        }
    }
}
