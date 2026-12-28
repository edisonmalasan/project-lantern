using System;
using System.Collections.Generic;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private Pc Thrower(int player, float x = 159.5f) => JoinedHere(player, x, Armed(ItemKind.ThighBone));

        // The same three targets are in reach of a bone 0.2 s after release.
        private Blow BoneHits(Pc pc, int mob)
        {
            Blow bone = Swing(pc, ItemKind.ThighBone);
            Fight(0.2);
            pc.Guest.Hit(new WeaponHit(pc.Player, bone.Use, HitTarget.Mob(mob), bone.Time + 0.2), now, pc.Body);
            return bone;
        }

        [Test]
        public void TheThirdSmallHitOfAThighBoneRunsBackAndOpensOnlyOnDelivery()
        {
            Pc reed = Thrower(9);
            int first = Dummy(163), second = Dummy(163), third = Dummy(163);
            Fight(0.1);
            BoneHits(reed, first);
            Assert.AreEqual(60000 - 23, Mobs[first].Health);
            Assert.IsNull(host.TakerOf(first));
            Fight(0.5);
            BoneHits(reed, second);
            Assert.IsNull(host.TakerOf(second));
            Fight(0.5);
            Blow catches = BoneHits(reed, third);
            Assert.AreEqual(new Taker(TakerKind.Bone, 9, catches.Use), host.TakerOf(third));
            Assert.IsFalse(host.Weapons.Doors.IsOpen(third, now));
            Fight(0.2);
            Assert.AreEqual(161.4f, Mobs[third].X, 0.18f);
            Fight(0.2);
            Assert.IsNull(host.TakerOf(third));
            Assert.IsTrue(host.Weapons.Doors.IsOpen(third, now));
            Assert.IsFalse(host.MobStops.MayStop(third, now));
            Fight(1.55);
            Assert.IsFalse(host.Weapons.Doors.IsOpen(third, now));
        }
    }
}
