using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        [Test]
        public void LongStingIsARepeatingLineAndCallsNothing()
        {
            const ItemKind kind = ItemKind.LongSting;
            CollectionAssert.AreEqual(new[] { Source.Made(ItemKind.Workbench) }, Sources.Of(kind));
            Weapon weapon = Weapon.Find(kind);
            Assert.AreEqual((WeaponClass.Flock, HandStyle.Line), (weapon.Class, weapon.Style));
            Assert.AreEqual((0.12, 0.10, 0.28), (weapon.Start, weapon.Hit, weapon.Rest));
            Assert.AreEqual((15, 6f), (weapon.Of(1).Damage, weapon.Of(1).Reach));
            var hand = new Hand(weapon);
            hand.Press(0);
            var blows = hand.Advance(0.7).Where(e => e.Kind == HandEventKind.Blow).ToArray();
            Assert.AreEqual(2, blows.Length);
            Assert.AreEqual(0.12, blows[0].At, 0.00001);
            Assert.AreEqual(0.62, blows[1].At, 0.00001);
            Pc pc = JoinedHere(9, 160.5f, Armed(kind));
            Swing(pc, kind);
            Assert.IsEmpty(host.Weapons.Helpers.All);
        }

        private static Blow Sting(float dx = 1, float dy = 0) =>
            new Blow(1, 1, ItemKind.LongSting, ItemKind.LongSting, 160, Ground + 10, dx, dy, 10);

        [TestCase(1, 0, 3, 5.196152)]
        [TestCase(-1, 0, -3, 5.196152)]
        [TestCase(0, 1, -5.196152, 3)]
        public void LongStingCastsEveryRayOnceEvenAcrossALongStep(int dx, int dy, double x, double y)
        {
            var line = new LongSting(Sting(dx, dy));
            var first = line.EndOf(0, truth);
            Assert.AreEqual(160 + x, first.X, 0.0001);
            Assert.AreEqual(Ground + 10 + y, first.Y, 0.0001);
            var dots = Enumerable.Range(0, 121).Select(i =>
            {
                double angle = (60 - i) * Math.PI / 180 * (dx < 0 ? -1 : 1);
                float px = (float)(160 + 5 * (dx * Math.Cos(angle) - dy * Math.Sin(angle)));
                float py = (float)(Ground + 10 + 5 * (dx * Math.Sin(angle) + dy * Math.Cos(angle)));
                return (HitTarget.Mob(i + 1), i + 1, new Body(px, py, 0.01f, 0.01f));
            }).Reverse().ToArray();
            Assert.IsEmpty(line.Step(truth, objects, dots, 9.99));
            var hits = line.Step(truth, objects, dots, 10.05);
            Assert.AreEqual(61, hits.Count);
            Assert.AreEqual(10, hits[0].Time);
            Assert.AreEqual(10.05, hits[60].Time, 0.000001);
            var rest = line.Step(truth, objects, dots, 11);
            CollectionAssert.AreEqual(Enumerable.Range(1, 121), hits.Concat(rest).Select(h => h.Target.Number));
            Assert.AreEqual(10.1, rest.Last().Time, 0.000001);
            Assert.IsEmpty(line.Step(truth, objects, dots, 12));
        }

        [Test]
        public void LongStingBreaksTiesByEntryThenNumberAndSharesBossParts()
        {
            var line = new LongSting(Sting());
            Body At(float x) => new Body(160 + x, Ground + 10, 0.1f, 0.01f);
            var hits = line.Step(truth, objects, new[] {
                (HitTarget.Mob(5), 5, At(4)), (HitTarget.Mob(3), 3, At(4)),
                (HitTarget.Boss(1), -1, At(3)), (HitTarget.BossPart(1), -1, At(2)),
                (HitTarget.Mob(6), 6, At(6.1f)), (HitTarget.Mob(7), 7, At(6)) }, 11);
            CollectionAssert.AreEqual(new[] { HitTarget.BossPart(1), HitTarget.Mob(3), HitTarget.Mob(5), HitTarget.Mob(7) },
                hits.Select(h => h.Target));
        }

        [Test]
        public void LongStingChecksTheArcAndRanksEvenWhenTheRequestsAreBackwards()
        {
            Pc reed = JoinedHere(9, 160.5f, Armed(ItemKind.LongSting));
            int behind = Dummy(158), far = Dummy(169);
            int[] ids = { Dummy(162), Dummy(163), Dummy(164), Dummy(165), Dummy(166) };
            int light = 0;
            host.LightWon += (player, count) => light += count;
            Blow blow = Swing(reed, ItemKind.LongSting);
            host.Tick(now = blow.Time + 0.1);
            Hit(reed, blow, HitTarget.Mob(behind));
            Hit(reed, blow, HitTarget.Mob(far));
            foreach (int id in ids.Reverse())
                Hit(reed, blow, HitTarget.Mob(id));
            Hit(reed, blow, HitTarget.Mob(ids[0]));
            Fight(0.4);
            CollectionAssert.AreEqual(new[] { 15, 11, 8, 5, 5 }, ids.Select(id => 60000 - Mobs[id].Health));
            Assert.AreEqual((60000, 60000), (Mobs[behind].Health, Mobs[far].Health));
            Assert.AreEqual(1, light);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void LongStingClipsAtCoverOnBothSidesOfTheLine(bool door)
        {
            Pc reed = JoinedHere(9, 160.5f, Armed(ItemKind.LongSting));
            if (door)
                objects.Put(new WorldObject(ObjectKind.Door, OnGround(163)));
            else
                Wall(163);
            int mob = Dummy(165);
            Blow blow = Swing(reed, ItemKind.LongSting);
            var line = new LongSting(blow);
            Assert.AreEqual(163f - CellCast.Hair, line.EndOf(60, truth, objects).X, 0.00001);
            Assert.IsEmpty(line.Step(truth, objects, new[] { (HitTarget.Mob(mob), mob, Mobs[mob].Room) }, now + 0.1));
            host.Tick(now = blow.Time + 0.1);
            Hit(reed, blow, HitTarget.Mob(mob));
            Assert.AreEqual(60000, Mobs[mob].Health);
        }

        [Test]
        public void LongStingBothPlayersSeeTheLineAndTheHitOnce()
        {
            Pc reed = Joined(1, character: Armed(ItemKind.LongSting)), wick = Joined(2);
            int mob = Dummy(164);
            Fight(0.4);
            Blow blow = Swing(reed, ItemKind.LongSting);
            Fight(0.08);
            Hit(reed, blow, HitTarget.Mob(mob));
            Fight(1);
            foreach (Pc pc in new[] { reed, wick })
            {
                Assert.IsTrue(pc.ToGuest.Sent.Any(bytes => bytes[0] == 156));
                Assert.IsEmpty(pc.Guest.Lines);
                Assert.AreEqual(60000 - 15, pc.Guest.Mobs[mob].Health);
            }
        }

        [Test]
        public void LongStingUsesOnlyALiveMobThreadForMissingAim()
        {
            Pc pc = JoinedHere(9, 160.5f, Armed(ItemKind.LongSting));
            int mob = Moth(157);
            Fight(0.3);
            ThreadEnd end = ThreadEnd.OnMob(mob);
            Blow Use(float x) => new Blow(9, ++lastUse, ItemKind.LongSting, ItemKind.LongSting,
                pc.Body.X, pc.Body.Y, x, 0, now, thread: end);
            pc.Guest.Use(Use(0), pc.Body);
            Assert.IsEmpty(pc.Guest.Lines);
            Holds(pc, end);
            pc.Guest.Use(Use(0), pc.Body);
            Assert.Less(pc.Guest.Lines.Values.Single().DirX, 0);
            Fight(0.6);
            pc.Guest.Use(Use(1), pc.Body);
            Assert.AreEqual(1, pc.Guest.Lines.Values.Single().DirX);
        }

        [Test]
        public void LongStingNeverHitsFromAnEarlyLateOrCancelledSweep()
        {
            Pc reed = JoinedHere(9, 160.5f, Armed(ItemKind.LongSting));
            int id = Dummy(165);
            Blow use = Swing(reed, ItemKind.LongSting);
            Hit(reed, use, HitTarget.Mob(id));
            Fight(0.2);
            Hit(reed, use, HitTarget.Mob(id));
            Fight(0.4);
            use = Swing(reed, ItemKind.LongSting);
            Assert.AreEqual(use.Use, reed.Guest.Lines.Values.Single().Use);
            reed.Guest.BreakOff(use.Use, reed.Body);
            Assert.IsEmpty(reed.Guest.Lines);
            Fight(0.08);
            Hit(reed, use, HitTarget.Mob(id));
            Assert.AreEqual(60000, Mobs[id].Health);
        }
    }
}
