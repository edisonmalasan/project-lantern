using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [Test]
        public void ColdNoseCallsOneBodyAndUsesTheButtonMiceBaton()
        {
            const ItemKind nose = ItemKind.ColdNose;
            Weapon baton = Weapon.Find(nose);
            Assert.IsNotNull(baton);
            Assert.AreEqual(WeaponClass.Flock, baton.Class);
            Assert.AreEqual((0d, 0.10, 0.23), (baton.Start, baton.Hit, baton.Rest));
            Assert.AreEqual((10, 1.4f), (baton.Of(1).Damage, baton.Of(1).Reach));
            Pc reed = JoinedHere(9, 160.5f, Armed(nose));
            Blow use = Swing(reed, nose);
            Helper dog = host.Weapons.Helpers.AllOf(9).Single();
            Assert.AreEqual(nose, dog.Kind.Weapon);
            int id = Dummy(161.5f);
            Hit(reed, use, HitTarget.Mob(id));
            Assert.AreEqual(60000 - 10, Mobs[id].Health);
            Fight(0.4);
            Swing(reed, nose);
            Assert.AreSame(dog, host.Weapons.Helpers.AllOf(9).Single());
        }
    }
}
