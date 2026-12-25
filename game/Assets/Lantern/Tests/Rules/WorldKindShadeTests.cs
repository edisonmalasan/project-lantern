using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    public sealed partial class WorldMessagesTests
    {
        private void ShadeSteps(AttackTurns turns, int ticks)
        {
            for (int i = 0; i < ticks; i++)
            {
                PlayATick();
                host.StepShades(turns);
            }
        }

        private int Bird(float x = 142) => Mobs.Add(new MobState(MobKind.KindShade, x, Ground + 2, true));

        [Test]
        public void KindShadeOnlyFliesToSomeoneBelowHalfInTheOpen()
        {
            var character = NewCharacter("Reed");
            character.Finds.TakeFlame(harbour.Id, new Spot(1, 1));
            Pc reed = Joined(1, 160, character);
            var turns = new AttackTurns();
            int bird = Bird();
            host.Hurt(1, 60, HurtFrom.NoArmourHelps);
            ShadeSteps(turns, 55);
            Assert.AreEqual((60, 120, MobAct.Goes), (Life(1).Health, Life(1).Most, Mobs[bird].Act));
            truth[new Spot(160, Ground + 10)] = new Block(BlockKind.Stone);
            host.Hurt(1, 1, HurtFrom.NoArmourHelps);
            ShadeSteps(turns, 5);
            Assert.AreEqual((59, MobAct.Goes), (Life(1).Health, Mobs[bird].Act));
            truth[new Spot(160, Ground + 10)] = default;
            ShadeSteps(turns, 51);
            Assert.AreEqual((18, 149f, 158f), ((int)Mobs[bird].Act, Mobs[bird].X, Mobs[bird].AimX));
            Assert.AreEqual(18, (int)reed.Guest.Mobs[bird].Act);
            ShadeSteps(turns, 70);
            Assert.AreEqual((MobAct.Goes, 158f, Ground + 2f), (Mobs[bird].Act, Mobs[bird].X, Mobs[bird].Y));
        }

        [Test]
        public void KindShadePaysBothEdgesSixTimesAndWarnsInTheMiddle()
        {
            Pc one = Joined(1, 160), two = Joined(2, 157);
            host.Hurt(1, 70, HurtFrom.NoArmourHelps);
            host.Hurt(2, 40, HurtFrom.NoArmourHelps);
            var turns = new AttackTurns();
            int bird = Bird(158);
            host.StepShades(turns);
            ShadeSteps(turns, 25);
            host.See(1, new Body(163, one.Body.Y, 0.8f, 0.8f));
            ShadeSteps(turns, 24);
            Assert.AreEqual((30, 60), (Life(1).Health, Life(2).Health));
            ShadeSteps(turns, 101);
            Assert.AreEqual((36, 66, MobAct.Warns, true), (Life(1).Health, Life(2).Health, Mobs[bird].Act, turns.Has(bird)));
            ShadeSteps(turns, 46);
            Assert.AreEqual((MobAct.Rests, false), (Mobs[bird].Act, turns.Has(bird)));
            ShadeSteps(turns, 181);
            Assert.AreEqual((42, 72), (Life(1).Health, Life(2).Health));
            Assert.AreEqual((42, 72), (two.Guest.Lives[1].Health, one.Guest.Lives[2].Health));
        }

        [Test]
        public void KindShadeWaitsForATurnThenStrikesOnlyWhoStayedInTheMiddle()
        {
            Pc one = Joined(1, 160), two = Joined(2, 160);
            host.Hurt(1, 70, HurtFrom.NoArmourHelps);
            var turns = new AttackTurns();
            int bird = Bird(158);
            host.StepShades(turns);
            for (int i = 0; i < AttackTurns.AtOnce; i++)
                turns.TryTake(100 + i, 2);
            ShadeSteps(turns, 25);
            var edge = new Body(162, one.Body.Y, 1, 1);
            host.See(1, edge);
            ShadeSteps(turns, 135);
            Assert.AreEqual(MobAct.Goes, Mobs[bird].Act);
            turns.Give(100);
            ShadeSteps(turns, 1);
            Assert.AreEqual(MobAct.Warns, Mobs[bird].Act);
            host.See(1, two.Body);
            ShadeSteps(turns, 44);
            Assert.AreEqual(100, Life(2).Health);
            host.See(1, edge);
            ShadeSteps(turns, 1);
            Assert.AreEqual((38, 48, false), (Life(1).Health, Life(2).Health, turns.Has(bird)));
            ShadeSteps(turns, 99);
            Assert.AreEqual((MobAct.Rests, 52), (Mobs[bird].Act, Life(2).Health));
            ShadeSteps(turns, 1);
            Assert.AreEqual(MobAct.Goes, Mobs[bird].Act);
        }

        [Test]
        public void KindShadeOnlyItsHeadAndLegsStopABlow()
        {
            int bird = Bird(160);
            MobState up = Mobs[bird], low = up.Doing(MobAct.Rests, now);
            HitTarget? At(MobState it, float x, float y, float width = 0.02f) =>
                KindShade.Touches(bird, it, new Body(160 + x, Ground + y, width, 0.02f));
            Assert.IsNull(KindShade.Part(up, 3));
            Assert.IsNull(At(up, 0, 2.5f));
            Assert.IsNull(At(up, 0, 0.5f));
            Assert.IsNull(At(up, 0.65f, 2.05f));
            Assert.IsNull(At(up, 0.45f, 1));
            Assert.IsNull(At(up, -0.82f, 1));
            Assert.IsNull(At(low, 0, 3.5f));
            Assert.AreEqual(HitTarget.Mob(bird, 1), At(up, -0.65f, 1));
            Assert.AreEqual(HitTarget.Mob(bird, 2), At(low, 0.65f, 1));
            Assert.AreEqual(HitTarget.Mob(bird), At(up, 0, 3.5f));
            Assert.AreEqual(HitTarget.Mob(bird), At(low, 0, 0.5f, 2));
        }

        [Test]
        public void KindShadeOneSwingTakesTwentyFromTheLowHeadEvenAcrossALeg()
        {
            Pc reed = Joined(1, 159, Armed());
            int bird = Bird(160);
            Mobs.Set(bird, Mobs[bird].Doing(MobAct.Rests, now));
            Blow blow = Swing(reed);
            Hit(reed, blow, KindShade.Touches(bird, Mobs[bird], new Body(160, Ground + 0.5f, 2, 1)).Value);
            Hit(reed, blow, HitTarget.Mob(bird, 1));
            Fight(0.6);
            Assert.AreEqual(60, Mobs[bird].Health);
            Hit(reed, Swing(reed), HitTarget.Mob(bird, 2));
            Fight(0.6);
            Assert.AreEqual(50, Mobs[bird].Health);
        }

        [Test]
        public void KindShadeTheHostChecksThePartItselfAndRefusesInventedOnes()
        {
            Pc reed = Joined(1, 156, Armed());
            int bird = Bird(160), other = Dummy(157, 40);
            Mobs.Set(bird, Mobs[bird].Doing(MobAct.Flies, now));
            Blow blow = Swing(reed);
            Hit(reed, blow, HitTarget.Mob(other, 1));
            int near = Bird(157);
            Mobs.Set(near, Mobs[near].Doing(MobAct.Flies, now));
            Hit(reed, blow, HitTarget.Mob(near, 3));
            Hit(reed, blow, HitTarget.Mob(bird, 2));
            Fight(0.6);
            Assert.AreEqual((80, 40, 80), (Mobs[bird].Health, Mobs[other].Health, Mobs[near].Health));
            Hit(reed, Swing(reed), HitTarget.Mob(bird, 1));
            Fight(0.6);
            Assert.AreEqual(70, Mobs[bird].Health);
        }

        [Test]
        public void KindShadeFollowsAtFourButEightEmptySecondsEndTheVisit()
        {
            Pc one = Joined(1, 160);
            host.Hurt(1, 80, HurtFrom.NoArmourHelps);
            var turns = new AttackTurns();
            int bird = Bird(158);
            host.StepShades(turns);
            host.See(1, new Body(179, one.Body.Y, 1, 1));
            ShadeSteps(turns, 50);
            Assert.AreEqual(162, Mobs[bird].X);
            host.See(1, new Body(260, one.Body.Y, 1, 1));
            ShadeSteps(turns, 349);
            Assert.IsTrue(Mobs.Has(bird));
            ShadeSteps(turns, 1);
            Assert.IsFalse(Mobs.Has(bird));
            Assert.AreEqual(0, one.Character.Bag.CountOf(ItemKind.StripedSkin));
        }

        [Test]
        public void KindShadeHitWhileWaitingGoesWithoutLoot()
        {
            Pc reed = Striker(159);
            int bird = Bird(160);
            host.StepShades(new AttackTurns());
            Hit(reed, Swing(reed), HitTarget.Mob(bird, 1));
            Assert.IsFalse(Mobs.Has(bird));
            Assert.AreEqual(0, reed.Character.Bag.CountOf(ItemKind.StripedSkin));
        }

        [Test]
        public void KindShadeAfterThreeRestsAReplacementWaitsThirtySeconds()
        {
            Joined(1, 160);
            host.Hurt(1, 80, HurtFrom.NoArmourHelps);
            var turns = new AttackTurns();
            int bird = Bird(158);
            host.StepShades(turns);
            ShadeSteps(turns, 25);
            host.See(1, new Body(162, Ground + 0.4f, 1, 1));
            ShadeSteps(turns, 859);
            Assert.AreEqual(MobAct.Rests, Mobs[bird].Act);
            ShadeSteps(turns, 1);
            Assert.IsFalse(Mobs.Has(bird));
            int next = Bird();
            ShadeSteps(turns, 1499);
            Assert.AreEqual((32, MobAct.Goes), (Life(1).Health, Mobs[next].Act));
            ShadeSteps(turns, 1);
            Assert.AreEqual(MobAct.Flies, Mobs[next].Act);
        }

        [Test]
        public void KindShadeCountsOneCharacterAcrossAChangeOfSidesAndConnection()
        {
            Pc reed = Joined(1, 160);
            Joined(2, 157);
            host.Hurt(1, 80, HurtFrom.NoArmourHelps);
            var turns = new AttackTurns();
            int bird = Bird(158);
            host.StepShades(turns);
            ShadeSteps(turns, 25);
            Leave(reed);
            ShadeSteps(turns, 51);
            var back = new SavedCharacter(reed.Character.Id, "Reed", Bag.ToStartWith());
            JoinedHere(3, 157, back);
            ShadeSteps(turns, 24);
            Assert.AreEqual(20, Life(3).Health);
            ShadeSteps(turns, 1);
            Assert.AreEqual(22, Life(3).Health);
            ShadeSteps(turns, 300);
            Assert.AreEqual(32, Life(3).Health);
            Assert.IsTrue(Mobs.Has(bird));
            host.Disconnect(3);
            pcs.RemoveAll(pc => pc.Player == 3);
            ShadeSteps(turns, 5);
            JoinedHere(4, 163, new SavedCharacter(back.Id, "Reed", Bag.ToStartWith()));
            ShadeSteps(turns, 60);
            Assert.AreEqual(32, Life(4).Health);
        }

        [Test]
        public void KindShadeWalksOverTheCallerThenKeepsTheColumnWhereItWarned()
        {
            Pc reed = Joined(1, 160);
            host.Hurt(1, 60, HurtFrom.NoArmourHelps);
            var turns = new AttackTurns();
            int bird = Bird(158);
            host.StepShades(turns);
            ShadeSteps(turns, 25);
            Assert.AreEqual(160, Mobs[bird].X);
            host.GiveHealth(1, 100);
            ShadeSteps(turns, 125);
            Assert.AreEqual(MobAct.Warns, Mobs[bird].Act);
            host.See(1, new Body(162, reed.Body.Y, 1, 1));
            ShadeSteps(turns, 45);
            Assert.AreEqual((160f, MobAct.Rests, 100), (Mobs[bird].X, Mobs[bird].Act, Life(1).Health));
        }

        [Test]
        public void KindShadeATieGoesByPlayerNumberAndABlockCanHideTheNearerOne()
        {
            Joined(2, 170);
            Joined(1, 150);
            host.Hurt(2, 70, HurtFrom.NoArmourHelps);
            host.Hurt(1, 70, HurtFrom.NoArmourHelps);
            int bird = Bird(160);
            var turns = new AttackTurns();
            host.StepShades(turns);
            Assert.AreEqual(148, Mobs[bird].AimX);
            host.See(2, new Body(168, Ground + 0.4f, 0.8f, 0.8f));
            ShadeSteps(turns, 1);
            Assert.AreEqual(166, Mobs[bird].AimX);
            Wall(164);
            ShadeSteps(turns, 1);
            Assert.AreEqual(148, Mobs[bird].AimX);
        }

        [Test]
        public void KindShadeGivesUpWithoutFindingRoomAndIgnoresThoseBeyondSight()
        {
            Pc reed = Joined(1, 166);
            host.Hurt(1, 70, HurtFrom.NoArmourHelps);
            var turns = new AttackTurns();
            int bird = Bird(142);
            ShadeSteps(turns, 10);
            Assert.AreEqual(MobAct.Goes, Mobs[bird].Act, "More than 24 straight.");
            host.See(1, new Body(160, reed.Body.Y, 1, 1));
            for (int x = 156; x <= 163; x++)
                for (int y = Ground - 25; y < Ground; y++)
                    truth[new Spot(x, y)] = default;
            host.StepShades(turns);
            ShadeSteps(turns, 399);
            Assert.IsTrue(Mobs.Has(bird));
            ShadeSteps(turns, 1);
            Assert.IsFalse(Mobs.Has(bird));
        }

        [Test]
        public void KindShadeABlockStopsTheBeakAndAMovedWarningGivesBackTheTurn()
        {
            Joined(1, 160);
            host.Hurt(1, 70, HurtFrom.NoArmourHelps);
            var turns = new AttackTurns();
            int bird = Bird(158);
            host.StepShades(turns);
            ShadeSteps(turns, 150);
            Assert.IsTrue(turns.Has(bird));
            Mobs.Set(bird, Mobs[bird].At(159, Ground + 2, false));
            ShadeSteps(turns, 1);
            Assert.AreEqual((false, MobAct.Goes), (turns.Has(bird), Mobs[bird].Act));
            ShadeSteps(turns, 150);
            Assert.IsTrue(turns.Has(bird));
            float x = Mobs[bird].X;
            host.See(1, new Body(x, Ground + 0.4f, 1, 1));
            truth[new Spot((int)x, Ground + 2)] = new Block(BlockKind.Stone);
            Body warning = KindShade.Beak(Mobs[bird]);
            Assert.AreEqual((x, Ground + 2f, 1f, 4f), (warning.X, warning.Y, warning.Width, warning.Height));
            Assert.AreEqual(1, KindShade.Beak(Mobs[bird], truth).Height);
            ShadeSteps(turns, 45);
            Assert.AreEqual((false, MobAct.Rests, 42), (turns.Has(bird), Mobs[bird].Act, Life(1).Health));
            host.MobTakenAway(bird);
        }

        [Test]
        public void KindShadeCountsASwapButStartsOverAfterAnEmptyTick()
        {
            Pc reed = Joined(1, 160), wick = Joined(2, 170);
            host.Hurt(1, 70, HurtFrom.NoArmourHelps);
            var turns = new AttackTurns();
            int bird = Bird(158);
            host.StepShades(turns);
            ShadeSteps(turns, 100);
            host.See(1, new Body(164, reed.Body.Y, 1, 1));
            ShadeSteps(turns, 1);
            host.See(1, reed.Body);
            ShadeSteps(turns, 100);
            host.See(1, wick.Body);
            host.See(2, reed.Body);
            ShadeSteps(turns, 49);
            Assert.AreEqual((false, MobAct.Goes), (turns.Has(bird), Mobs[bird].Act));
            ShadeSteps(turns, 1);
            Assert.AreEqual((true, MobAct.Warns), (turns.Has(bird), Mobs[bird].Act));
            host.MobTakenAway(bird);
            Assert.IsFalse(turns.Has(bird));
        }

        [Test]
        public void KindShadeAStandingPlayerNeedsAClearLineAndTheRightHeight()
        {
            MobState bird = Mobs[Bird(160)];
            bool Covered(float x, float y) => KindShade.Covers(truth, bird, new Body(x, Ground + y, 1, 1));
            Assert.IsTrue(Covered(157, 4));
            Assert.IsFalse(Covered(156.9f, 1));
            Assert.IsFalse(Covered(158, 4.1f));
            Assert.IsTrue(Covered(163, 1));
            Wall(161);
            Assert.IsFalse(Covered(163, 1));
        }

        [Test]
        public void KindShadeNeverVisitsAGhost()
        {
            Joined(1, 160);
            Joined(2, 162);
            host.Hurt(1, 100, HurtFrom.NoArmourHelps);
            Assert.AreEqual(LifeState.Ghost, Life(1).State);
            int bird = Bird();
            ShadeSteps(new AttackTurns(), 60);
            Assert.AreEqual((MobAct.Goes, 142f), (Mobs[bird].Act, Mobs[bird].X));
        }

        [Test]
        public void TheKettleCanButtAStandingKindShadeOnTheLeg()
        {
            Pc reed = Owner();
            CallKettle(reed);
            int bird = Bird(163);
            Mobs.Set(bird, Mobs[bird].Doing(MobAct.Warns, now));
            for (double end = now + 4; now < end && Mobs[bird].Health == 80;)
                PlayATick();
            Assert.Less(Mobs[bird].Health, 80);
        }
    }
}
