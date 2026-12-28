using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private Pc Spitter(int player, float x = 160)
        {
            Pc pc = JoinedHere(player, x, Armed(ItemKind.CamelSpit));
            pc.Body = new Body(x, Ground + 1.2f, 0.8f, 0.8f);
            host.See(player, pc.Body);
            return pc;
        }

        // From x 160 the shot reaches a Trundler at x 164 in 0.2 s.
        private Blow SpitAt(Pc pc, HitTarget target, double after = 0.2)
        {
            Blow blow = Swing(pc, ItemKind.CamelSpit);
            Fight(after);
            pc.Guest.Hit(new WeaponHit(pc.Player, blow.Use, target, blow.Time + after), now, pc.Body);
            return blow;
        }

        [Test]
        public void CamelSpitHurtsOnlyTheFirstBodyAndPaysOnce()
        {
            Pc reed = Spitter(9);
            int first = Dummy(164), behind = Dummy(165);
            var answers = AnswersOf(reed);
            Blow blow = SpitAt(reed, HitTarget.Mob(first));
            Assert.AreEqual(60000 - 11, Mobs[first].Health);
            Fight(0.08);
            Hit(reed, blow, HitTarget.Mob(behind));
            Assert.AreEqual(60000, Mobs[behind].Health);
            Assert.AreEqual(1, answers.Sum(one => one.Answer.Light));
        }

        [Test]
        public void CamelSpitRefreshesTheSlowAndALateGuestSeesTheSameEnd()
        {
            Pc reed = Spitter(9);
            Pc friend = Joined(2);
            int mob = Dummy(164);
            Fight(0.1);
            SpitAt(reed, HitTarget.Mob(mob));
            double first = now;
            Fight(0.45);
            Assert.AreEqual(first + 2, friend.Guest.Mobs[mob].Lasting.SlowedUntil, 0.00001);
            SpitAt(reed, HitTarget.Mob(mob));
            double until = now + 2;
            Pc late = JoinedHere(4, 163, With());
            Fight(0.4);
            foreach (Pc pc in new[] { reed, friend, late })
            {
                MobState it = pc.Guest.Mobs[mob];
                Assert.AreEqual(until, it.Lasting.SlowedUntil, 0.00001);
                Assert.AreEqual(it.Line.Speed * 2 / 3, it.TravelSpeed(first + 2), 0.00001);
                Assert.AreEqual(it.Line.Speed, it.TravelSpeed(until));
            }
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnMob(mob), reed.Body));
            Assert.AreEqual(Mobs[mob].Line.Speed / 3, host.TravelSpeed(mob), 0.00001);
            Assert.IsTrue(host.MobStops.MayStop(mob, now));
        }

        [Test]
        public void CamelSpitCannotNameASecondBodyOrShootThroughADoor()
        {
            Pc reed = Spitter(9);
            int behind = Dummy(165), first = Dummy(164);
            SpitAt(reed, HitTarget.Mob(behind), 0.27);
            Assert.AreEqual(60000, Mobs[behind].Health);
            Fight(0.3);
            objects.Put(new WorldObject(ObjectKind.Door, new Spot(162, Ground)));
            SpitAt(reed, HitTarget.Mob(first));
            Assert.AreEqual(60000, Mobs[first].Health);
            Assert.IsFalse(Mobs[first].Lasting.IsSlowed(now));
        }
    }
}
