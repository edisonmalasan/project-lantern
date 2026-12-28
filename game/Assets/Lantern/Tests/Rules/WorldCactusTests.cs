using System;
using System.Collections.Generic;
using System.IO;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // A Singing Dunes cactus pricks standing players (#81, docs/sandbox/lands-table.md).
    public sealed partial class WorldMessagesTests
    {
        private void StepTo(Pc pc, float x, float feetY = Ground)
        {
            pc.Body = new Body(x, feetY + 0.4f, 0.8f, 0.8f);
            host.See(pc.Player, pc.Body);
        }

        [Test]
        public void OnlyTheInnerPrickBoxHurtsSoAFullJumpClearsIt()
        {
            Spot cactus = Stands(ObjectKind.Cactus, 162, 3);
            Assert.IsNull(Cactus.Touched(objects, new Body(161.75f, Ground + 0.4f, 0.8f, 0.8f)), "outside the 0.6 prick box");
            Assert.AreEqual(cactus, Cactus.Touched(objects, new Body(161.9f, Ground + 0.4f, 0.8f, 0.8f)), "inside the 0.6 prick box");
            Assert.IsNull(Cactus.Touched(objects, new Body(162.5f, Ground + 3.5f + 0.4f, 0.8f, 0.8f)), "a full jump clears 2.5");
            Assert.AreEqual(cactus, Cactus.Touched(objects, new Body(162.5f, Ground + 2.0f + 0.4f, 0.8f, 0.8f)), "a jump of 2 high is pricked");

            objects.Put(new WorldObject(ObjectKind.Cactus, cactus, height: 1));
            Assert.IsNull(Cactus.Touched(objects, new Body(162.5f, Ground + 2.0f + 0.4f, 0.8f, 0.8f)), "cut shorter, 2 high clears it");
        }

        [Test]
        public void ACactusPricksHostAndGuestOverTheSlowLineAndLeavesAtLeastOneHealth([Values] bool isTheHosts)
        {
            Spot cactus = Stands(ObjectKind.Cactus, 162, 3);
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, With()) : Joined(1);
            Pc friend = Joined(2, 165.5f);
            List<(HurtOf, int)> hurts = HurtsOf(reed);
            Play(1);

            Assert.AreEqual(57, Messages.Version);
            Assert.AreEqual(7, (int)HurtOf.Cactus);

            // Touching continuously over 3 seconds gives 3 pricks -> 15 damage.
            StepTo(reed, 162.5f);
            for (int tick = 0; tick < 3; tick++)
            {
                Spot? hit = Cactus.Touched(reed.Guest.Objects, reed.Body);
                Assert.AreEqual(cactus, hit);
                reed.Guest.BeHit(HurtBy.Cactus(hit.Value), now, reed.Body);
                Play(1.0);
            }

            Assert.AreEqual(100 - 3 * Cactus.Damage, Life(1).Health);
            CollectionAssert.AreEqual(new[] { (HurtOf.Cactus, 5), (HurtOf.Cactus, 5), (HurtOf.Cactus, 5) }, hurts);
            AssertTheSameLives(friend);
            AssertTheSameLives(reed);

            // With 5 health left: 1 stays, and it never takes the last of your health.
            host.Hurt(1, 80, HurtFrom.NoArmourHelps);
            Assert.AreEqual(5, Life(1).Health);
            Play(1.1);
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, reed.Body);
            Play(1.1);
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, reed.Body);
            Play(0.5);

            Assert.AreEqual((LifeState.Stands, 1), (Life(1).State, Life(1).Health));
        }

        [Test]
        public void ACactusRefusesNoCactusTooFarTooSoonAndDeadPlayer([Values] bool isTheHosts)
        {
            Spot cactus = Stands(ObjectKind.Cactus, 162, 3);
            Spot lamp = Stands(ObjectKind.Lamp, 166);
            Pc reed = isTheHosts ? JoinedHere(1, 158.0f, With()) : Joined(1, 158.0f);
            List<(HurtOf, int)> hurts = HurtsOf(reed);
            Play(1);

            // 1. No cactus there (air and a non-cactus object).
            reed.Guest.BeHit(HurtBy.Cactus(new Spot(164, Ground)), now, reed.Body);
            reed.Guest.BeHit(HurtBy.Cactus(lamp), now, reed.Body);

            // 2. Too far away: forged spot outside the 0.6 x 2.5 box, and forged position far from where Host saw them.
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, new Body(162.5f, Ground + 3.9f, 0.8f, 0.8f));
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, new Body(162.5f, Ground + 0.4f, 0.8f, 0.8f));

            // Forged wire fields.
            reed.Guest.BeHit(new HurtBy(HurtOf.Cactus, cactus.X, cactus.Y, 1), now, new Body(162.5f, Ground + 0.4f, 0.8f, 0.8f));
            reed.Guest.BeHit(new HurtBy(HurtOf.Cactus, cactus.X, -1, 0), now, new Body(162.5f, Ground + 0.4f, 0.8f, 0.8f));
            reed.Guest.BeHit(new HurtBy(HurtOf.Cactus, cactus.X, cactus.Y + 0.5, 0), now, new Body(162.5f, Ground + 0.4f, 0.8f, 0.8f));
            reed.Guest.BeHit(HurtBy.Cactus(new Spot(-1, Ground)), now, new Body(162.5f, Ground + 0.4f, 0.8f, 0.8f));

            Play(0.5);
            Assert.AreEqual(100, Life(1).Health, "forged and non-existent hits do no damage");

            // 3. Too soon: two pricks inside the 1 s pause.
            StepTo(reed, 162.5f);
            Play(0.3);
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, reed.Body);
            Play(0.4);
            Assert.AreEqual(95, Life(1).Health);
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, reed.Body);
            Play(0.3);
            Assert.AreEqual(95, Life(1).Health, "too soon after the first prick");

            // 4. Dead player (Ghost / waiting): no damage, does not trigger again.
            Play(1);
            host.Hurt(1, 100, HurtFrom.Boss);
            Assert.AreEqual((LifeState.Waits, 0), (Life(1).State, Life(1).Health));
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, reed.Body);
            Play(0.5);
            Assert.AreEqual(0, Life(1).Health);
            Assert.AreEqual(0, hurts[hurts.Count - 1].Item2);
        }

        [Test]
        public void CuttingACactusStopsItsPricksEvenWhileHitIsOnTheWay([Values] bool isTheHosts)
        {
            Spot cactus = Stands(ObjectKind.Cactus, 162, 3);
            Pc reed = isTheHosts ? JoinedHere(1, 162.5f, With()) : Joined(1, 162.5f);
            Pc cutter = JoinedHere(2, 163.5f, With());
            Play(1);

            // Host cuts the cactus at its foot right before or as the report reaches the Host.
            Assert.AreEqual(Refusal.None, cutter.Guest.Gather(cactus, cutter.Body));
            Assert.IsNull(objects[cactus]);
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, reed.Body);
            Play(0.5);

            Assert.AreEqual(100, Life(1).Health);
            Assert.IsNull(Cactus.Touched(reed.Guest.Objects, reed.Body));
        }

        [Test]
        public void TetherAndMobAreNotPrickedByACactus()
        {
            Stands(ObjectKind.Cactus, 162, 3);
            truth[new Spot(164, Ground + 1)] = new Block(BlockKind.Stone);
            Pc reed = Joined(1, 159.5f);
            int mob = Dummy(162);
            int mobHealth = Mobs[mob].Health;
            Play(1);

            // Holding a Tether across the cactus does not hurt the holder, and Mobs take nothing from cacti.
            Assert.AreEqual(Refusal.None, reed.Guest.Hold(ThreadEnd.OnBlock(new Spot(164, Ground + 1), CellSide.Left), reed.Body));
            Play(0.5);
            Assert.AreEqual(ThreadEnd.OnBlock(new Spot(164, Ground + 1), CellSide.Left), host.ThreadOf(1));
            Assert.AreEqual(100, Life(1).Health);
            Assert.AreEqual(mobHealth, Mobs[mob].Health);
        }

        [Test]
        public void ReadHurtByAcceptsCactusAndRejectsBeyondIt()
        {
            using var bytes = new MemoryStream();
            using (var writer = new BinaryWriter(bytes))
                Messages.Write(writer, HurtBy.Cactus(new Spot(162, Ground)));
            bytes.Position = 0;
            using (var reader = new BinaryReader(bytes))
                Assert.AreEqual(HurtBy.Cactus(new Spot(162, Ground)), Messages.ReadHurtBy(reader));

            using var bad = new MemoryStream(new byte[] { (byte)(HurtOf.Cactus + 1), 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 });
            using var badReader = new BinaryReader(bad);
            Assert.Throws<InvalidDataException>(() => Messages.ReadHurtBy(badReader));
        }
    }
}
