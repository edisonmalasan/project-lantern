using System;
using System.Linq;
using Lantern.Rules;
using NUnit.Framework;

namespace Lantern.Tests.Rules
{
    // The gate in a Gulp as the Host runs it: docs/sandbox/meadow-mobs.md, "What it ate". What GardenGate itself does is
    // GulpTests' matter.
    public sealed partial class WorldMessagesTests
    {
        private const int GateGulpHealth = 30;

        // It faces right when it comes unless said, and guards the side that it faces.
        private int GateGulp(float x = 163, bool facesRight = true) =>
            Mobs.Add(new MobState(MobKind.Gulp, x, Ground + 0.5f, facesRight, Swallowed.GardenGate));

        private void GatePut(Pc pc, float x)
        {
            pc.Body = new Body(x, pc.Body.Y, pc.Body.Width, pc.Body.Height);
            host.See(pc.Player, pc.Body);
        }

        private (bool, double) GateOf(int gulp) => (Mobs[gulp].GateGuardsRight, Mobs[gulp].GateTurnsSince);

        // One swing with the hand, and what the Host said to it.
        private HitRefusal GateSwing(Pc pc, int gulp)
        {
            var answers = AnswersOf(pc);
            Blow blow = Swing(pc, dirX: Math.Sign(Mobs[gulp].X - pc.Body.X));
            Fight(0.1);
            Hit(pc, blow, HitTarget.Mob(gulp));
            Fight(0.5);
            return answers.Single().Answer.Refusal;
        }

        [Test]
        public void GateGuardsTheSideThatTheGulpFacedWhenItCame([Values] bool facesRight)
        {
            Pc reed = Joined(1, 161.8f, Armed()), wick = Joined(2, 164.2f, Armed());
            int gulp = GateGulp(facesRight: facesRight);
            Fight(1);
            Assert.AreEqual((facesRight, 0.0), GateOf(gulp));
            Assert.AreEqual(HitRefusal.Guarded, GateSwing(facesRight ? wick : reed, gulp));
            Assert.AreEqual(GateGulpHealth, Mobs[gulp].Health);
            Assert.AreEqual(HitRefusal.None, GateSwing(facesRight ? reed : wick, gulp));
            Assert.Less(Mobs[gulp].Health, GateGulpHealth);
        }

        [Test]
        public void GateOnlyAGulpThatAteOneHasAny()
        {
            Pc reed = Joined(1, 164.2f, Armed());
            int gulp = Mobs.Add(new MobState(MobKind.Gulp, 163, Ground + 0.5f, true, Swallowed.FlowerBed));
            Fight(1);
            Assert.AreEqual(HitRefusal.None, GateSwing(reed, gulp));
            Assert.AreEqual((false, 0.0), GateOf(gulp));
        }

        [Test]
        public void GateStaysToTheNearerWhileTheOtherHitsItsBack()
        {
            Pc reed = Joined(1, 164.2f, Armed()), wick = Joined(2, 161.6f, Armed());
            int gulp = GateGulp();
            Fight(1);
            Assert.AreEqual(HitRefusal.None, GateSwing(wick, gulp));
            Assert.AreEqual(HitRefusal.Guarded, GateSwing(reed, gulp));
            Fight(1);
            Assert.AreEqual((true, 0.0), GateOf(gulp));
            Assert.AreEqual(HitRefusal.None, GateSwing(wick, gulp));
        }

        [Test]
        public void GateDoesNotTurnWhileTheGulpIsCalm()
        {
            Joined(1, 161.8f);
            int gulp = GateGulp();
            Play(3);
            Assert.AreEqual((true, 0.0), GateOf(gulp));
        }

        [Test]
        public void GateOfAHurtGulpTurnsByItself()
        {
            Pc reed = Joined(1, 161.8f, Armed());
            int gulp = GateGulp();
            Fight(1);
            Assert.AreEqual(HitRefusal.None, GateSwing(reed, gulp));
            Fight(1);
            Assert.AreEqual((false, 0.0), GateOf(gulp));
            Assert.AreEqual(HitRefusal.Guarded, GateSwing(reed, gulp));
        }

        [Test]
        public void GateWaitsForWhoMovesTheMobsToSayThatItIsCross()
        {
            Pc reed = Joined(1, 161.8f, Armed());
            host.IsCross = mob => false;
            int gulp = GateGulp();
            Fight(1);
            Assert.AreEqual(HitRefusal.None, GateSwing(reed, gulp));
            Fight(2);
            Assert.AreEqual((true, 0.0), GateOf(gulp));
        }

        [Test]
        public void GateGuardsTheOldSideUntilItHasTurned()
        {
            Pc reed = Joined(1, 161.8f);
            int gulp = GateGulp();
            host.IsCross = mob => true;
            double began = now;
            Play(0.7);
            Assert.IsTrue(Mobs[gulp].GateGuardsRight);
            Assert.AreEqual(began, Mobs[gulp].GateTurnsSince, 2 * Tick);
            Assert.IsFalse(host.IsGuarded(gulp, reed.Body), "The new side is still open.");
            Play(0.2);
            Assert.AreEqual((false, 0.0), GateOf(gulp));
            Assert.IsTrue(host.IsGuarded(gulp, reed.Body));
        }

        [Test]
        public void GateTurnIsCancelledWhenTheNearestJumpsBack()
        {
            Pc reed = Joined(1, 164.8f);
            int gulp = GateGulp();
            host.IsCross = mob => true;
            Play(1);
            GatePut(reed, 161.8f);
            Play(0.5);
            Assert.Greater(Mobs[gulp].GateTurnsSince, 0);
            GatePut(reed, 164.8f);
            Play(0.1);
            Assert.AreEqual((true, 0.0), GateOf(gulp));
            // And it starts from the beginning.
            GatePut(reed, 161.8f);
            Play(0.5);
            Assert.IsTrue(Mobs[gulp].GateGuardsRight);
            Play(0.5);
            Assert.IsFalse(Mobs[gulp].GateGuardsRight);
        }

        [Test]
        public void GateGoesByTheNearestWhoStands()
        {
            Joined(1, 165.5f);
            Joined(2, 161.8f);
            host.IsCross = mob => true;
            int gulp = GateGulp();
            Play(1);
            Assert.IsFalse(Mobs[gulp].GateGuardsRight);
            host.Hurt(2, 100, HurtFrom.Boss);
            Play(1);
            Assert.IsTrue(Mobs[gulp].GateGuardsRight, "A Ghost is nobody to be cross with.");
        }

        [Test]
        public void GateTurnIsToldAsItBeginsAndAsItEndsAndNotInBetween()
        {
            Pc reed = Joined(1, 161.8f);
            int gulp = GateGulp();
            Play(1);
            int told = reed.ToGuest.Sent.Count(message => message[0] == 75);
            host.IsCross = mob => true;
            Play(0.5);
            Assert.AreEqual(told + 1, reed.ToGuest.Sent.Count(message => message[0] == 75));
            Assert.Greater(reed.Guest.Mobs[gulp].GateTurnsSince, 0);
            Assert.AreEqual(GateOf(gulp), (reed.Guest.Mobs[gulp].GateGuardsRight, reed.Guest.Mobs[gulp].GateTurnsSince));
            Play(0.6);
            Assert.AreEqual(told + 2, reed.ToGuest.Sent.Count(message => message[0] == 75));
            Assert.AreEqual((false, 0.0), (reed.Guest.Mobs[gulp].GateGuardsRight, reed.Guest.Mobs[gulp].GateTurnsSince));
        }

        [Test]
        public void GateTurnIsToldOnlyTwiceEvenWithUnevenStepsEarlyInTheGame()
        {
            // At a small clock value subtracting the elapsed turn can round its start to a different number.
            // Joined would already have advanced the clock five seconds.
            Pc reed = Connect(1, 161.8f), wick = Connect(2, 161);
            reed.Guest.Join();
            wick.Guest.Join();
            int gulp = GateGulp();
            for (int step = 0; step < 12; step++)
                PlayATick();
            int Told(Pc pc) => pc.ToGuest.Sent.Count(message => message[0] == 75);
            Assert.AreEqual((1, 1), (Told(reed), Told(wick)), "both know the Gulp");

            host.IsCross = mob => true;
            double began = now;
            for (int step = 0; step < 12; step++)
            {
                host.Tick(now += step % 2 == 0 ? 0.1 : 1.0 / 60);
                Assert.AreEqual((2, 2), (Told(reed), Told(wick)), $"step {step}");
                Assert.AreEqual((true, began), GateOf(gulp));
            }
            Play(0.5);
            Assert.AreEqual((3, 3), (Told(reed), Told(wick)));
            foreach (Pc pc in pcs)
                Assert.AreEqual((false, 0.0), (pc.Guest.Mobs[gulp].GateGuardsRight, pc.Guest.Mobs[gulp].GateTurnsSince));
        }

        [Test]
        public void GateTurnFinishedInOneLongStepIsToldEvenThoughBothTimesAreZero()
        {
            Pc reed = Joined(1, 161.8f);
            int gulp = GateGulp();
            Play(1);
            Assert.AreEqual((true, 0.0), (reed.Guest.Mobs[gulp].GateGuardsRight, reed.Guest.Mobs[gulp].GateTurnsSince));

            // A long step can take the whole turn. Only the guarded side changes.
            host.IsCross = mob => true;
            host.Tick(now += 1);
            Assert.AreEqual((false, 0.0), GateOf(gulp));
            Play(0.5);
            Assert.AreEqual((false, 0.0), (reed.Guest.Mobs[gulp].GateGuardsRight, reed.Guest.Mobs[gulp].GateTurnsSince));
        }

        [Test]
        public void GateIsSeenTurningByWhoJoinsInTheMiddleOfIt()
        {
            Joined(1, 161.8f);
            int gulp = GateGulp();
            Play(1);
            host.IsCross = mob => true;
            Play(0.1);
            Pc wick = Connect(2, 159);
            wick.Guest.Join();
            Play(0.4);
            Assert.Greater(Mobs[gulp].GateTurnsSince, 0, "It is still turning.");
            Assert.AreEqual(GateOf(gulp), (wick.Guest.Mobs[gulp].GateGuardsRight, wick.Guest.Mobs[gulp].GateTurnsSince));
        }

        [Test]
        public void GateStaysAsItIsWhenTheMoverSaysWhereTheGulpIsFromAnOlderPicture([Values] bool isStillTurning)
        {
            Pc reed = Joined(1, 161.8f);
            int gulp = GateGulp();
            // What whoever moves the Mobs took before anything happened to the gate.
            MobState older = Mobs[gulp];
            host.IsCross = mob => true;
            Play(isStillTurning ? 0.5 : 1.2);
            var gate = GateOf(gulp);
            Assert.AreNotEqual((true, 0.0), gate);

            Mobs.Set(gulp, older.At(163.2f, older.Y, true));
            // At once, before the Host's next step: a hit may come in between.
            Assert.AreEqual(gate, GateOf(gulp));
            Assert.AreEqual(!isStillTurning, host.IsGuarded(gulp, reed.Body));
            Play(0.15);
            Assert.AreEqual(GateOf(gulp), (reed.Guest.Mobs[gulp].GateGuardsRight, reed.Guest.Mobs[gulp].GateTurnsSince));
        }

        [Test]
        public void GateIsAsTheHostHasItHoweverLateAPcHearsOfTheTurn()
        {
            Pc reed = Joined(1, 161.8f, Armed());
            int gulp = GateGulp();
            Fight(1);
            var answers = AnswersOf(reed);
            reed.ToGuest.StandStillUntil(now + 2);
            host.IsCross = mob => true;
            Fight(1);
            Assert.IsTrue(reed.Guest.Mobs[gulp].GateGuardsRight, "Their PC has not heard.");
            Blow blow = Swing(reed);
            Hit(reed, blow, HitTarget.Mob(gulp));
            Fight(2);
            Assert.AreEqual(HitRefusal.Guarded, answers.Single().Answer.Refusal);
            Assert.IsFalse(reed.Guest.Mobs[gulp].GateGuardsRight);
        }

        [Test]
        public void GateStopsPinsThatComeFromItsSide([Values] bool facesRight)
        {
            // The organ is left of the Gulp.
            (int thread, _) = TrapCellar();
            var seen = MobHitsOf(Joined(1, 170.5f));
            int gulp = GateGulp(155, facesRight);
            Assert.IsTrue(harbour.Traps.Cross(thread, now, null));
            Play(3);
            Assert.AreEqual(facesRight ? GateGulpHealth - PinOrgan.ToMobs : GateGulpHealth, Mobs[gulp].Health);
            Assert.AreEqual((gulp, MobSide.Left, !facesRight), seen.Single());
        }

        // What the gate stopped is spent: it does not hit once it has got past the middle of the Gulp.
        [Test]
        public void GateStopsARolledBallThatThenRollsOn()
        {
            Pc wick = RollerPc(9, 160.5f, true);
            Fight(0.5);
            Swing(wick, ItemKind.SnowRoller);
            Fight(2.1);
            int number = host.Rollers.Single().Number;
            // It lies at 176.5.
            wick.Body = new Body(175.4f, Ground + 0.4f, 0.8f, 0.8f);
            host.See(9, wick.Body);
            int gulp = GateGulp(181.5f, facesRight: false);
            Fight(0.3);
            var seen = MobHitsOf(wick);
            Knocks(wick, number);
            Fight(1.2);
            Assert.AreEqual(GateGulpHealth, Mobs[gulp].Health);
            Assert.AreEqual((gulp, MobSide.Left, true), seen.Single());
        }

        [Test]
        public void GateStopsADraggedJarThatThenRunsOn()
        {
            Pc reed = Glazier(), wick = Glazier(161, 2);
            var seen = MobHitsOf(wick);
            int gulp = GateGulp(160), jar = Dummy(163);
            Fight(0.5);
            ThrowsAt(reed, jar);
            StandsAt(wick, 156, Ground + 0.4f);
            Assert.AreEqual(Refusal.None, wick.Guest.Hold(ThreadEnd.OnMob(jar), wick.Body));
            Ticks(60);
            Assert.AreEqual(158, Mobs[jar].X, 0.01f);
            Assert.AreEqual(GateGulpHealth, Mobs[gulp].Health);
            Assert.AreEqual(1, seen.Count(one => one.Mob == gulp && one.Blocked), string.Join(" ", seen));
        }

        [Test]
        public void GateMobMessageThatIsDamagedChangesNothing()
        {
            Pc reed = Joined(1, 161.8f);
            int gulp = GateGulp();
            Play(1);
            byte[] told = reed.ToGuest.Sent.Last(message => message[0] == 75);
            byte[] wrong = told.ToArray();
            BitConverter.GetBytes(double.NaN).CopyTo(wrong, wrong.Length - 8);
            reed.Guest.Hear(wrong);
            wrong = told.ToArray();
            wrong[wrong.Length - 9] = 2;
            reed.Guest.Hear(wrong);
            reed.Guest.Hear(told.Take(told.Length - 1).ToArray());
            Assert.AreEqual((true, 0.0), (reed.Guest.Mobs[gulp].GateGuardsRight, reed.Guest.Mobs[gulp].GateTurnsSince));
        }
    }
}
