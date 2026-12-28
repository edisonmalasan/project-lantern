using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private Pc Spitter(int player, float x = 160) => JoinedHere(player, x, Armed(ItemKind.CamelSpit));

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
    }
}
