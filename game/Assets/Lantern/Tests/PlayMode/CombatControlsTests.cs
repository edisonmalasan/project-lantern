using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>Combat worked with a player's buttons, and what it does to the way the Lantern Spirit moves.</summary>
    public sealed class CombatControlsTests : CombatTestBase
    {
        private TrainingDummy dummy, dummyOnGuest;

        [UnityTest]
        public IEnumerator PressingAttackHitsAndTheHostCountsItOnce()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(BesideGuest, Keep);

            guestInput.PressAttack();

            yield return HostGuestRig.WaitUntil(
                () => Health(dummy) == 9 && guestOnHost.Light == 1, "the Host to count the hit");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(9, Health(dummy));
            Assert.AreEqual(9, Health(dummyOnGuest));
            Assert.AreEqual(1, guestOnHost.Light);
            Assert.AreEqual(1, guest.GetComponent<LanternBlade>().SwingNumber);
        }

        [UnityTest]
        public IEnumerator APressDuringTheHitPauseSwingsAsSoonAsTheBladeIsReady()
        {
            yield return Connect();
            yield return SpawnDummy(BesideGuest, Keep);
            var blade = guest.GetComponent<LanternBlade>();

            guestInput.PressAttack();
            yield return Steps(1);
            Assert.IsTrue(guest.GetComponent<HitFeedback>().IsPaused);
            guestInput.PressAttack();
            yield return Steps(1);
            Assert.AreEqual(1, blade.SwingNumber, "too soon to swing again yet");

            yield return new WaitForSeconds(0.6f);
            Assert.AreEqual(2, blade.SwingNumber);
            yield return HostGuestRig.WaitUntil(() => Health(dummy) == 8, "the Host to count both hits");
        }

        [UnityTest]
        public IEnumerator ASecondEarlyPressDoesNotLoseTheOneMadeDuringTheHitPause()
        {
            yield return Connect();
            yield return SpawnDummy(BesideGuest, Keep);
            var blade = guest.GetComponent<LanternBlade>();
            var feedback = guest.GetComponent<HitFeedback>();

            guestInput.PressAttack();
            yield return Steps(1);
            feedback = feedback != null ? feedback : guest.GetComponent<HitFeedback>();
            Assert.IsTrue(feedback.IsPaused);
            guestInput.PressAttack();
            yield return Steps(1);
            yield return HostGuestRig.WaitUntil(() => !feedback.IsPaused, "the pause to end");
            // By itself this press would be forgotten before the blade is ready.
            guestInput.PressAttack();
            yield return Steps(1);
            Assert.AreEqual(1, blade.SwingNumber, "too soon to swing again yet");

            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(2, blade.SwingNumber, "one swing for both presses");
        }

        [UnityTest]
        public IEnumerator APressJustBeforeTheBladeIsReadySwingsAndAMuchEarlierOneDoesNot()
        {
            yield return Connect();
            var blade = guest.GetComponent<LanternBlade>();
            float between = 1f / CombatSettings.Current.swingsPerSecond;

            // Nothing is hit, so there is no hit pause to keep the press.
            guestInput.PressAttack();
            yield return Steps(1);
            Assert.AreEqual(1, blade.SwingNumber);
            yield return Steps(2);
            guestInput.PressAttack();
            yield return new WaitForSeconds(between + 0.2f);
            Assert.AreEqual(1, blade.SwingNumber, "far too early");

            guestInput.PressAttack();
            yield return Steps(1);
            Assert.AreEqual(2, blade.SwingNumber);
            yield return Steps(Mathf.RoundToInt((between - 0.08f) / Time.fixedDeltaTime));
            guestInput.PressAttack();
            yield return Steps(1);
            Assert.AreEqual(2, blade.SwingNumber, "the blade is not ready yet");
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(3, blade.SwingNumber, "swung once it was");
            yield return new WaitForSeconds(between + 0.2f);
            Assert.AreEqual(3, blade.SwingNumber, "and only once");
        }

        [UnityTest]
        public IEnumerator TheNewestOfTwoEarlyPressesChoosesTheDirection()
        {
            yield return Connect();
            var swings = new List<SwingDirection>();
            guest.GetComponent<LanternBlade>().Swung += swings.Add;

            guestInput.PressAttack();
            yield return Steps(11);
            guestInput.Vertical = 1f;
            guestInput.PressAttack();
            yield return Steps(1);
            guestInput.Vertical = 0f;
            guestInput.Move = -1f;
            guestInput.PressAttack();
            yield return Steps(1);
            guestInput.Move = 0f;
            Assert.AreEqual(1, swings.Count, "the blade is not ready yet");

            yield return new WaitForSeconds(0.5f);
            CollectionAssert.AreEqual(new[] { SwingDirection.Right, SwingDirection.Left }, swings,
                "one swing for both presses, the way of the last");
        }

        [UnityTest]
        public IEnumerator AnEarlyDownSwingSwingsForwardIfThePlayerHasLandedMeanwhile()
        {
            yield return Connect();
            var swings = new List<SwingDirection>();
            guest.GetComponent<LanternBlade>().Swung += swings.Add;
            Place(guest, new Vector2(4f, 8f));

            guestInput.PressAttack();
            yield return Steps(11);
            Assert.IsFalse(Movement(guest).IsGrounded);
            guestInput.Vertical = -1f;
            guestInput.PressAttack();
            yield return Steps(1);
            Place(guest, GuestStart);
            yield return Steps(2);
            Assert.IsTrue(Movement(guest).IsGrounded);
            Assert.AreEqual(1, swings.Count, "the blade is not ready yet");

            yield return new WaitForSeconds(0.5f);
            CollectionAssert.AreEqual(new[] { SwingDirection.Right, SwingDirection.Right }, swings);
        }

        [UnityTest]
        public IEnumerator AnEarlyJumpIsForgottenWhenAHealStarts([Values] bool heals)
        {
            yield return Connect();
            yield return HurtGuest(damage: 1, light: 3);
            LanternMovement movement = Movement(guest);
            // Low enough to land while the press still counts.
            Place(guest, GuestStart + Vector2.up * 0.25f);
            guestInput.PressJump();
            yield return Steps(1);
            Assert.IsFalse(movement.IsGrounded);
            Assert.LessOrEqual(movement.Velocity.y, 0f, "too early to jump");

            guestInput.HealHeld = heals;
            float fastest = 0f;
            for (int i = 0; i < 15; i++)
            {
                yield return Steps(1);
                fastest = Mathf.Max(fastest, movement.Velocity.y);
            }

            Assert.AreEqual(heals, guest.ShouldStandStill);
            if (heals)
                Assert.LessOrEqual(fastest, 0f, "The early press should be forgotten.");
            else
                Assert.Greater(fastest, 5f, "Without the heal it jumps on landing.");
        }

        [UnityTest]
        public IEnumerator AnEarlyDashIsForgottenWhenAHealStarts()
        {
            yield return Connect();
            yield return HurtGuest(damage: 1, light: 3);
            LanternMovement movement = Movement(guest);
            yield return DashAndPressAgainTooEarly(movement);

            guestInput.HealHeld = true;
            yield return Steps(1);
            Assert.IsTrue(guest.ShouldStandStill);
            yield return NoDashFollows(movement);
        }

        [UnityTest]
        public IEnumerator AnEarlyDashIsForgottenWhenOtherCodeTakesControl()
        {
            yield return Connect();
            LanternMovement movement = Movement(guest);
            yield return DashAndPressAgainTooEarly(movement);

            // As short as a knockback can be, so the press would still be fresh enough afterwards.
            var other = new DriftRight();
            movement.TakeControl(other);
            yield return Steps(1);
            Assert.AreEqual(1, other.Steps);
            movement.ReleaseControl(other);
            yield return NoDashFollows(movement);
        }

        // Written, not run.
        [UnityTest]
        public IEnumerator AWaitingPressIsForgottenWhenThePauseMenuOpens(
            [Values("jump", "dash", "swing")] string press, [Values] bool pauses)
        {
            yield return Connect();
            LanternMovement movement = Movement(guest);
            var blade = guest.GetComponent<LanternBlade>();
            int swings = 0;
            if (press == "jump")
            {
                // Low enough to land while the press still counts.
                Place(guest, GuestStart + Vector2.up * 0.25f);
                guestInput.PressJump();
                yield return Steps(1);
                Assert.IsFalse(movement.IsGrounded, "too early to jump");
            }
            else if (press == "dash")
            {
                yield return DashAndPressAgainTooEarly(movement);
            }
            else
            {
                guestInput.PressAttack();
                yield return Steps(1);
                swings = blade.SwingNumber;
                float wait = 1f / CombatSettings.Current.swingsPerSecond;
                yield return Steps(Mathf.RoundToInt(wait / Time.fixedDeltaTime) - 4);
                guestInput.PressAttack();
                yield return Steps(1);
                Assert.AreEqual(swings, blade.SwingNumber, "too early to swing");
            }

            // Closed again while the press would still count: it must be forgotten, not only held back.
            HudTests.Pause(pauses);
            yield return Steps(1);
            HudTests.Pause(false);
            bool acted = false;
            for (int i = 0; i < 15; i++)
            {
                yield return Steps(1);
                acted |= press == "jump" ? movement.Velocity.y > 5f
                    : press == "dash" ? movement.IsDashing
                    : blade.SwingNumber > swings;
            }

            Assert.AreEqual(!pauses, acted, pauses ? "The early press should be forgotten." : "Without the menu it acts.");
        }

        [TearDown]
        public void CloseThePauseMenu() => HudTests.Pause(false);

        /// <summary>Dashes, then presses dash again three steps before another is allowed.</summary>
        private IEnumerator DashAndPressAgainTooEarly(LanternMovement movement)
        {
            guestInput.PressDash();
            yield return Steps(1);
            Assert.IsTrue(movement.IsDashing);
            yield return Steps(Mathf.RoundToInt(movement.Settings.dashCooldown / Time.fixedDeltaTime) - 4);
            guestInput.PressDash();
            yield return Steps(1);
            Assert.IsFalse(movement.IsDashing, "too early");
        }

        private static IEnumerator NoDashFollows(LanternMovement movement)
        {
            for (int i = 0; i < 15; i++)
            {
                yield return Steps(1);
                Assert.IsFalse(movement.IsDashing, "The early press should be forgotten.");
            }
        }

        [UnityTest]
        public IEnumerator UpAndDownOfTheMoveControlChooseTheSwing()
        {
            yield return Connect();
            var swings = new List<SwingDirection>();
            guest.GetComponent<LanternBlade>().Swung += swings.Add;

            yield return Attack(vertical: 1f);
            yield return Attack(vertical: -1f);
            guestInput.Vertical = 0f;
            guestInput.Move = -1f;
            yield return Steps(5);
            guestInput.Move = 0f;
            yield return Attack(vertical: 0f);
            Place(guest, new Vector2(4f, 8f));
            yield return Attack(vertical: -1f);

            CollectionAssert.AreEqual(
                new[] { SwingDirection.Up, SwingDirection.Right, SwingDirection.Left, SwingDirection.Down }, swings,
                "up; down on the ground swings forward; the way last walked; down in the air");
        }

        [UnityTest]
        public IEnumerator ADownHitSendsAFastFallingPlayerBackUp()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(new Vector2(4f, 1f), Keep);
            LanternMovement movement = Movement(guest);
            Place(guest, new Vector2(4f, 6f));
            yield return HostGuestRig.WaitUntil(() => movement.Position.y < 3f, "the fall towards the dummy");
            Assert.Less(movement.Velocity.y, -10f, "falling fast");

            guestInput.Vertical = -1f;
            guestInput.PressAttack();
            yield return Steps(1);

            float speed = CombatSettings.Current.downHitBounceSpeed;
            Assert.That(movement.Velocity.y, Is.InRange(speed - 2.5f, speed), "the bounce speed, less a step of gravity");
            float low = movement.Position.y;
            yield return Steps(8);
            Assert.Greater(movement.Position.y, low + 0.8f);
            yield return HostGuestRig.WaitUntil(() => Health(dummy) == 9, "the Host to count the hit");
        }

        [UnityTest]
        public IEnumerator BeingHitKnocksThePlayerAwayEvenWhileTheySteerBack()
        {
            yield return Connect();
            yield return SpawnDummy(BesideGuest, Keep);
            float hitAt = float.NaN;
            guest.KnockedBack += _ =>
            {
                hitAt = Movement(guest).Position.x;
                guestInput.Move = 1f;
            };

            dummy.StartAttack();
            yield return HostGuestRig.WaitUntil(() => !float.IsNaN(hitAt), "the attack to land");
            yield return Steps(6);

            Assert.Less(Movement(guest).Position.x, hitAt - 0.7f, "pushed away from the dummy");
            Assert.Greater(Movement(guest).Position.y, 0.25f, "and up");
            yield return Steps(40);
            Assert.Greater(Movement(guest).Position.x, hitAt - 0.7f, "steering works again afterwards");
        }

        [UnityTest]
        public IEnumerator AKnockbackTakesOverFromOtherMovementCodeAndTellsIt()
        {
            yield return Connect();
            yield return SpawnDummy(FarAway, Keep);
            var other = new DriftRight();
            Movement(guest).TakeControl(other);
            yield return Steps(5);
            float x = Movement(guest).Position.x;
            Assert.Greater(x, GuestStart.x, "the other code is in control");
            int attack = dummy.StartAttack();
            yield return HostGuestRig.WaitUntil(() => dummyOnGuest.IsWarning, "the attack to reach the Guest");
            x = Movement(guest).Position.x;

            Assert.IsTrue(guest.Touched(dummyOnGuest, attack, FarAway));

            Assert.IsTrue(other.Cancelled, "The code that was in control should be told at once.");
            yield return Steps(6);
            Assert.Less(Movement(guest).Position.x, x - 0.7f, "The knockback wins.");
            yield return Steps(20);
            int steps = other.Steps;
            yield return Steps(5);
            Assert.AreEqual(steps, other.Steps, "Control does not return to the old code.");
        }

        [UnityTest]
        public IEnumerator HealingHoldsThePlayerStillAndLettingGoFreesThem()
        {
            yield return Connect(badConnection: true);
            yield return HurtGuest(damage: 1, light: 3);
            Vector2 start = Movement(guest).Position;

            guestInput.HealHeld = true;
            yield return Steps(2);
            guestInput.Move = 1f;
            guestInput.PressJump();
            guestInput.PressDash();
            yield return new WaitForSeconds(0.4f);

            Assert.IsTrue(guest.ShouldStandStill);
            Assert.Less(Vector2.Distance(start, Movement(guest).Position), 0.05f, "no running, jumping or dashing");

            guestInput.HealHeld = guestInput.JumpHeld = false;
            yield return Steps(10);
            Assert.Greater(Movement(guest).Position.x, start.x + 0.5f, "free again after letting go");
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(4, guestOnHost.Health);
            Assert.AreEqual(3, guestOnHost.Light);
        }

        [UnityTest]
        public IEnumerator HoldingHealHealsOnceAndBeingHitCancelsIt()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(FarAway, Keep);
            yield return HurtGuest(damage: 2, light: 6);

            guestInput.HealHeld = true;
            yield return new WaitForSeconds(2.2f);
            Assert.AreEqual(4, guestOnHost.Health, "one heal for one press");
            Assert.AreEqual(3, guestOnHost.Light);

            guestInput.HealHeld = false;
            yield return Steps(2);
            guestInput.HealHeld = true;
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(guest.ShouldStandStill);
            int attack = dummy.StartAttack();
            yield return HostGuestRig.WaitUntil(() => dummyOnGuest.IsWarning, "the attack to reach the Guest");
            Assert.IsTrue(guest.Touched(dummyOnGuest, attack, FarAway));
            yield return new WaitForSeconds(1.2f);

            Assert.IsFalse(guest.ShouldStandStill);
            Assert.AreEqual(3, guestOnHost.Health);
            Assert.AreEqual(3, guestOnHost.Light, "The Light is kept.");
        }

        [UnityTest]
        public IEnumerator AFallenPlayerCannotJumpDashOrSwing()
        {
            yield return Connect();
            guestOnHost.Hurt(9);
            yield return HostGuestRig.WaitUntil(() => guest.IsFallen, "the Guest to fall");
            Vector2 start = Movement(guest).Position;

            // As a Ghost they can float, which the Ghost tests cover.
            guestInput.PressJump();
            guestInput.PressDash();
            guestInput.PressAttack();
            yield return Steps(20);

            Assert.Less(Vector2.Distance(start, Movement(guest).Position), 0.05f);
            Assert.AreEqual(0, guest.GetComponent<LanternBlade>().SwingNumber);
        }

        /// <summary>Takes health from the Guest, gives Light and waits until they can heal and be hit again.</summary>
        private IEnumerator HurtGuest(int damage, int light)
        {
            guestOnHost.Hurt(damage);
            guestOnHost.AddLight(light);
            yield return HostGuestRig.WaitUntil(
                () => guest.Health == 5 - damage && guest.Light == light, "the Guest to see its health and Light");
            yield return new WaitForSeconds(1f);
        }

        private IEnumerator Attack(float vertical)
        {
            yield return new WaitForSeconds(0.4f);
            guestInput.Vertical = vertical;
            guestInput.PressAttack();
            yield return Steps(2);
        }

        private void Keep(TrainingDummy onHost, TrainingDummy onGuest)
        {
            dummy = onHost;
            dummyOnGuest = onGuest;
        }

        private static int Health(TrainingDummy target) => target.GetComponent<Damageable>().Health;

        /// <summary>Stands for other code that drives a Lantern Spirit, such as a Tether swing.</summary>
        private sealed class DriftRight : IMovementControl
        {
            public int Steps;
            public bool Cancelled;

            public bool Step(ref Vector2 velocity, in MovementInput input, float deltaTime)
            {
                Steps++;
                velocity = Vector2.right * 3f;
                return true;
            }

            void IMovementControl.Cancelled() => Cancelled = true;
        }
    }
}
