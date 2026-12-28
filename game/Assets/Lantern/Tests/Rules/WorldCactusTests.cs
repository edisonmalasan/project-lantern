using System;
using System.Collections.Generic;
using System.Linq;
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

            Assert.IsNull(Cactus.Touched(objects, new Body(162.5f, Ground + 2.7f + 0.4f, 0.8f, 0.8f)), "within its top half Block, over the prick box");
            Assert.AreEqual(cactus, Cactus.Touched(objects, new Body(162.5f, Ground + 2.3f + 0.4f, 0.8f, 0.8f)), "just under the top of the prick box");

            Spot shortCactus = Stands(ObjectKind.Cactus, 165, 1);
            Assert.IsNull(Cactus.Touched(objects, new Body(165.5f, Ground + 2.0f + 0.4f, 0.8f, 0.8f)), "cut shorter, 2 high clears it");
            Assert.AreEqual(shortCactus, Cactus.Touched(objects, new Body(165.5f, Ground + 0.4f, 0.8f, 0.8f)), "short cactus still pricks at its foot");
            // The Host is told which cactus and asks only this.
            var above = new Body(165.5f, Ground + 1.2f + 0.4f, 0.8f, 0.8f);
            Assert.IsFalse(Cactus.Overlaps(above, shortCactus, 1), "nothing is left of it up there");
            Assert.IsTrue(Cactus.Overlaps(above, shortCactus, 3), "a whole one reaches there");
        }

        [Test]
        public void TheHostAlsoChecksThatYouTouchThePrickBox([Values] bool isTheHosts)
        {
            Spot cactus = Stands(ObjectKind.Cactus, 162, 3);
            Pc reed = isTheHosts ? JoinedHere(1, 161.75f, With()) : Joined(1, 161.75f);
            List<(HurtOf, int)> hurts = HurtsOf(reed);
            Play(1);
            // In the cactus's own Block, a hair beside the prick box, where the Host sees them too.
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, reed.Body);
            Play(0.5);
            Assert.AreEqual(100, Life(1).Health);
            CollectionAssert.AreEqual(new[] { (HurtOf.Cactus, 0) }, hurts);
        }

        [Test]
        public void ALampYouStandInIsNoCactus([Values] bool isTheHosts)
        {
            Spot lamp = Stands(ObjectKind.Lamp, 162);
            Pc reed = isTheHosts ? JoinedHere(1, 162.5f, With()) : Joined(1, 162.5f);
            List<(HurtOf, int)> hurts = HurtsOf(reed);
            Play(1);
            Assert.IsTrue(Cactus.Overlaps(reed.Body, lamp, 1));
            Assert.IsNull(Cactus.Touched(reed.Guest.Objects, reed.Body));
            reed.Guest.BeHit(HurtBy.Cactus(lamp), now, reed.Body);
            Play(0.5);
            Assert.AreEqual(100, Life(1).Health);
            CollectionAssert.AreEqual(new[] { (HurtOf.Cactus, 0) }, hurts);
        }

        [Test]
        public void ACactusPricksHostAndGuestOverTheSlowLineAndLeavesAtLeastOneHealth([Values] bool isTheHosts)
        {
            Spot cactus = Stands(ObjectKind.Cactus, 162, 3);
            Pc reed = isTheHosts ? JoinedHere(1, 160.5f, With()) : Joined(1);
            Pc friend = Joined(2, 165.5f);
            List<(HurtOf, int)> hurts = HurtsOf(reed);
            Play(1);

            Assert.AreEqual(57, BitConverter.ToUInt16(friend.ToHost.Sent.First(), 1));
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

            // Forged Spot out of bounds, and forged wire fields (Part != 0, negative or fractional Which, unknown HurtOf).
            reed.Guest.BeHit(HurtBy.Cactus(new Spot(-1, Ground)), now, new Body(162.5f, Ground + 0.4f, 0.8f, 0.8f));
            Play(0.5);
            if (!isTheHosts)
            {
                Pc forger = Joined(3, 162.5f);
                List<(HurtOf, int)> forgedHurts = HurtsOf(forger);
                Play(0.5);
                forger.Guest.BeHit(HurtBy.Cactus(new Spot(-1, Ground)), now, forger.Body);
                byte[] sample = forger.ToHost.Sent.Last();
                int req = BitConverter.ToInt32(sample, 3);
                void SendForged(Action<byte[]> mutate)
                {
                    byte[] copy = (byte[])sample.Clone();
                    Buffer.BlockCopy(BitConverter.GetBytes(++req), 0, copy, 3, 4);
                    mutate(copy);
                    host.Hear(forger.Player, copy);
                }
                SendForged(b => { Buffer.BlockCopy(BitConverter.GetBytes(cactus.X), 0, b, 16, 4); b[28] = 1; });
                SendForged(b => { Buffer.BlockCopy(BitConverter.GetBytes(cactus.X), 0, b, 16, 4); Buffer.BlockCopy(BitConverter.GetBytes(-1.0), 0, b, 20, 8); });
                SendForged(b => { Buffer.BlockCopy(BitConverter.GetBytes(cactus.X), 0, b, 16, 4); Buffer.BlockCopy(BitConverter.GetBytes(cactus.Y + 0.5), 0, b, 20, 8); });
                SendForged(b => { Buffer.BlockCopy(BitConverter.GetBytes(cactus.X), 0, b, 16, 4); b[15] = (byte)(HurtOf.Cactus + 1); });
                Play(0.5);
                Assert.AreEqual(100, Life(forger.Player).Health, "forged wire BeHit leaves full health");
                Assert.IsTrue(forgedHurts.All(one => one.Item2 == 0));
            }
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

            // 4. Dead player (Waits when alone, Ghost when a friend stands by): no damage, does not trigger again.
            Play(1);
            host.Hurt(1, 100, HurtFrom.Boss);
            Assert.AreEqual((isTheHosts ? LifeState.Waits : LifeState.Ghost, 0), (Life(1).State, Life(1).Health));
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

        // Send a BeHit on a cactus and confirm Host and Guest agree on it over the line.
        [Test]
        public void BeHitWithCactusTravelsOverTheLineAndSavesNothingOutOfBounds()
        {
            Spot cactus = Stands(ObjectKind.Cactus, 162, 3);
            Pc reed = Joined(1, 162.5f);
            List<(HurtOf, int)> hurts = HurtsOf(reed);
            Play(1);
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, reed.Body);
            Play(0.5);
            CollectionAssert.AreEqual(new[] { (HurtOf.Cactus, Cactus.Damage) }, hurts);
            Assert.AreEqual(95, Life(1).Health);
        }

        [Test]
        public void ACactusRefusesClaimsTooOldOrTooFarAhead([Values] bool isTheHosts)
        {
            Spot cactus = Stands(ObjectKind.Cactus, 162, 3);
            Pc reed = isTheHosts ? JoinedHere(1, 162.5f, With()) : Joined(1, 162.5f);
            List<(HurtOf, int)> hurts = HurtsOf(reed);
            Play(4.0);

            // Older than HurtsBehind (3 s) or further ahead than HurtsAhead (0.1 s): no damage.
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now - 3.5, reed.Body);
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now + 1.5, reed.Body);
            Play(0.5);

            Assert.AreEqual(100, Life(1).Health);
            CollectionAssert.AreEqual(new[] { (HurtOf.Cactus, 0), (HurtOf.Cactus, 0) }, hurts);

            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, reed.Body);
            Play(0.5);
            Assert.AreEqual(100 - Cactus.Damage, Life(1).Health);
        }

        [Test]
        public void APlayerInsideGreatUncleGulpIsNotPricked([Values] bool isTheHosts)
        {
            Spot cactus = Stands(ObjectKind.Cactus, 162, 3);
            Pc reed = isTheHosts ? JoinedHere(1, 162.5f, With()) : Joined(1, 162.5f);
            List<(HurtOf, int)> hurts = HurtsOf(reed);
            HeFights();
            Play(0.5);

            Assert.IsTrue(host.Snare(Uncle.Number, 1));
            double since = now;
            Play(0.3);
            reed.Guest.BeHit(HurtBy.Cactus(cactus), since, reed.Body);
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, reed.Body);
            Play(0.3);

            Assert.AreEqual(100, Life(1).Health);
            CollectionAssert.AreEqual(new[] { (HurtOf.Cactus, 0), (HurtOf.Cactus, 0) }, hurts);

            host.EndSnare(Uncle.Number, SnareEnd.TimeUp);
            Play(0.1);
            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, reed.Body);
            Play(0.5);
            Assert.AreEqual(100 - Cactus.Damage, Life(1).Health);
        }

        [Test]
        public void OnePrickWithArmourOnTakesWhatArmourLeaves([Values] bool isTheHosts)
        {
            Spot cactus = Stands(ObjectKind.Cactus, 162, 3);
            SavedCharacter who = Dressed(8);
            Assert.AreEqual(100, who.Bag.ArmourPoints);
            Pc reed = isTheHosts ? JoinedHere(1, 162.5f, who) : Joined(1, 162.5f, who);
            List<(HurtOf, int)> hurts = HurtsOf(reed);
            Play(1);

            reed.Guest.BeHit(HurtBy.Cactus(cactus), now, reed.Body);
            Play(0.5);

            int expected = Armour.Leaves(Cactus.Damage, who.Bag.ArmourPoints, who.Finds.Health, isBoss: false);
            CollectionAssert.AreEqual(new[] { (HurtOf.Cactus, expected) }, hurts);
            Assert.AreEqual(who.Finds.Health - expected, Life(1).Health);
        }
    }
}
