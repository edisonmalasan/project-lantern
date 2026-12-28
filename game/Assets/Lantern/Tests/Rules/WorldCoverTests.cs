using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        // Neither the low body close to the Block nor the high one farther away can be seen.
        // Their joined box has a high, near corner that can. In the fair case the first body had it.
        [Test]
        public void IcicleChecksTheBodiesThatPassedTheEdgeOfCover([Values] bool seen)
        {
            Pc reed = JoinedHere(9, 160.5f, Armed(ItemKind.Icicle));
            Wall(161, Ground, Ground);
            int mob = Dummy(162.9f, up: seen ? 1.9f : 1.4f);
            Fight(0.1);
            Mobs.Set(mob, Mobs[mob].At(163.4f, Ground + 1.9f, true));
            var answers = AnswersOf(reed);
            Hit(reed, Swing(reed, ItemKind.Icicle), HitTarget.Mob(mob));
            reed.Guest.SendHits(now, reed.Body);
            Assert.AreEqual(seen ? HitRefusal.None : HitRefusal.NothingThere, answers.Single().Answer.Refusal);
            Assert.AreEqual(seen ? 59991 : 60000, Mobs[mob].Health);
        }

        [Test]
        public void LowNoteChecksCoverAtRealPlacesOfTheBoss([Values] bool seen)
        {
            Pc reed = JoinedHere(9, 160.5f, Armed(ItemKind.LowNote));
            HushFights();
            Wall(161, Ground, Ground);
            host.SeeBoss(Hush.Number, new Body(162.9f, Ground + (seen ? 1.9f : 1.4f), 1.6f, 1.2f), null);
            Fight(0.1);
            host.SeeBoss(Hush.Number, new Body(163.4f, Ground + 1.9f, 1.6f, 1.2f), null);
            int took = 0;
            host.BossStruck = (_, _, damage) => took = damage;
            Blow note = Swing(reed, ItemKind.LowNote);
            Hit(reed, note, HitTarget.Boss(Hush.Number));
            reed.Guest.SendHits(now, reed.Body);
            int full = LowNote.Strike(truth, note).Damage;
            Assert.AreEqual(seen ? full : full / 2, took);
        }

        [Test]
        public void ThighBoneChecksTheRealBodyInItsReleaseSweep([Values] bool seen)
        {
            ARoomToSwingIn();
            Pc reed = Thrower(9, 160.5f);
            Wall(161, Ground, Ground);
            // First behind the Block, then too high for the sweep. Only the joined box comes close and clear.
            int mob = Dummy(seen ? 161.7f : 162.1f, up: 1.7f);
            Fight(0.1);
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(OnLampPost, reed.Body));
            Mobs.Set(mob, Mobs[mob].At(161.7f, Ground + 2.6f, true));
            Blow cast = reed.Guest.OnThread(Plain(reed, ItemKind.ThighBone), 0, 0);
            reed.Guest.Use(cast, reed.Body);
            reed.Guest.BoneHits(new[] { new WeaponHit(9, cast.Use, HitTarget.Mob(mob), now) }, now, reed.Body);
            Assert.AreEqual(seen ? 60000 - 23 : 60000, Mobs[mob].Health);
        }

        [Test]
        public void CamelSpitChecksTheRealBodyBeforeTheWall([Values] bool seen)
        {
            Pc reed = Spitter(9);
            Wall(164);
            // It was on the near side, then behind cover. The shot passes below a high first body.
            int mob = Dummy(163, up: seen ? 1.2f : 2.5f);
            Fight(0.1);
            Mobs.Set(mob, Mobs[mob].At(165, Ground + 1.2f, true));
            SpitAt(reed, HitTarget.Mob(mob));
            Assert.AreEqual(seen ? 60000 - 11 : 60000, Mobs[mob].Health);
        }

        [Test]
        public void CamelSpitConeNeedsARealCentreInTheGap([Values] bool seen)
        {
            Pc reed = Spitter(9);
            Wall(162, Ground + 1, Ground + 1);
            Wall(162, Ground + 3, Ground + 3);
            // The centre of the combined box is in the gap, even if neither real centre was.
            int mob = Dummy(164, up: seen ? 3 : 1.2f);
            Fight(0.1);
            Mobs.Set(mob, Mobs[mob].At(164, Ground + 4.8f, true));
            Hit(reed, CastSpit(reed), HitTarget.Mob(mob));
            reed.Guest.SendHits(now, reed.Body);
            Assert.AreEqual(seen ? 60000 - 55 : 60000, Mobs[mob].Health);
        }
    }
}
