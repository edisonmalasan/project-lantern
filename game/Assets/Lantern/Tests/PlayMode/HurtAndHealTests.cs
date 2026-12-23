using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    public sealed class HurtAndHealTests : CombatTestBase
    {
        private TrainingDummy dummy, dummyOnGuest;

        [UnityTest]
        public IEnumerator TheDummysAttackWarnsThenCostsOneHealthAndKnocksThePlayerAway()
        {
            yield return Connect();
            yield return SpawnDummy(BesideGuest, Keep);
            Vector2 knockback = Vector2.zero;
            guest.KnockedBack += velocity => knockback = velocity;

            dummy.StartAttack();

            yield return HostGuestRig.WaitUntil(() => dummyOnGuest.IsWarning, "the warning on the Guest's screen");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(5, guestOnHost.Health, "Nothing hurts during the warning.");

            yield return HostGuestRig.WaitUntil(
                () => guestOnHost.Health == 4 && guest.Health == 4, "one health lost on both screens");
            Assert.Less(knockback.x, 0f, "Knocked away from the dummy, which is to the right.");
            Assert.Greater(knockback.y, 0f);
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(4, guestOnHost.Health, "One attack hurts once, however long it touches.");
            Assert.AreEqual(5, host.Health, "The Host was out of the way.");
        }

        [UnityTest]
        public IEnumerator ARepeatedReportOfAnAttackHurtsOnce()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(FarAway, Keep);
            dummy.StartAttack();
            yield return HostGuestRig.WaitUntil(() => dummyOnGuest.IsWarning, "the attack to reach the Guest");

            guest.ReportBeingHit(dummyOnGuest, 1);
            yield return HostGuestRig.WaitUntil(() => guest.Health == 4, "the first report");
            // Past the protected time, so only remembering the attack can refuse the repeats.
            yield return new WaitForSeconds(1.1f);
            for (int i = 0; i < 3; i++)
                guest.ReportBeingHit(dummyOnGuest, 1);
            yield return new WaitForSeconds(0.5f);

            Assert.AreEqual(4, guestOnHost.Health);
        }

        [UnityTest]
        public IEnumerator NothingHurtsForOneSecondAfterBeingHit()
        {
            yield return Connect();
            yield return SpawnDummy(FarAway, Keep);
            int first = dummy.StartAttack();
            yield return HostGuestRig.WaitUntil(() => dummyOnGuest.IsWarning, "the attack to reach the Guest");
            int second = dummy.StartAttack();

            Assert.IsTrue(guest.Touched(dummyOnGuest, first, FarAway));
            Assert.IsFalse(guest.Touched(dummyOnGuest, second, FarAway), "The Guest's own PC ignores it.");
            guest.ReportBeingHit(dummyOnGuest, second);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(4, guestOnHost.Health, "The Host refuses it too.");

            yield return new WaitForSeconds(0.8f);
            int third = dummy.StartAttack();
            yield return new WaitForSeconds(0.1f);
            Assert.IsTrue(guest.Touched(dummyOnGuest, third, FarAway));
            yield return HostGuestRig.WaitUntil(() => guestOnHost.Health == 3, "the hit after the protected time");
        }

        [UnityTest]
        public IEnumerator TheHostIgnoresAnAttackThatNeverHappened()
        {
            yield return Connect();
            yield return SpawnDummy(FarAway, Keep);

            guest.ReportBeingHit(dummyOnGuest, 7);
            yield return new WaitForSeconds(0.3f);

            Assert.AreEqual(5, guestOnHost.Health);
        }

        [UnityTest]
        public IEnumerator HealingTakesAMomentThenCostsThreeLightAndRestoresOneHealth()
        {
            yield return Connect(badConnection: true);
            yield return HurtGuestAndGiveLight(3);

            Assert.IsTrue(guest.SetHealing(true));
            Assert.IsTrue(guest.ShouldStandStill, "Movement should be nearly still at once.");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(4, guestOnHost.Health, "The heal should not be finished yet.");
            Assert.AreEqual(3, guestOnHost.Light);

            yield return HostGuestRig.WaitUntil(
                () => guest.Health == 5 && guest.Light == 0 && hostOnGuest != null && guestOnHost.Health == 5,
                "the heal to finish");
            Assert.AreEqual(0, guestOnHost.Light);
            Assert.IsFalse(guest.ShouldStandStill);
        }

        [UnityTest]
        public IEnumerator BeingHitCancelsAHealAndTheLightIsKept()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(FarAway, Keep);
            yield return HurtGuestAndGiveLight(3);
            dummy.StartAttack();
            guest.SetHealing(true);
            yield return new WaitForSeconds(0.4f);

            Assert.IsTrue(guest.Touched(dummyOnGuest, 1, FarAway));
            Assert.IsFalse(guest.ShouldStandStill, "The heal stops on the Guest's screen at once.");
            yield return new WaitForSeconds(1.2f);

            Assert.AreEqual(3, guestOnHost.Health);
            Assert.AreEqual(3, guestOnHost.Light);
            Assert.AreEqual(3, guest.Light);
        }

        [UnityTest]
        public IEnumerator AHealAskedForJustBeforeTheHostHurtsThemNeverStartsAndTheNextOneWorks()
        {
            yield return Connect(badConnection: true);
            yield return HurtGuestAndGiveLight(3);

            // The request is still on its way when the Host's own damage lands, as at the end of a Snare.
            Assert.IsTrue(guest.SetHealing(true));
            Assert.IsTrue(guestOnHost.Hurt(1));
            float until = Time.time + 1.5f;
            while (Time.time < until)
            {
                Assert.IsFalse(guestOnHost.ShowsHealing, "The Host shows a heal that was cancelled.");
                yield return null;
            }
            Assert.IsFalse(guest.ShouldStandStill);
            Assert.AreEqual(3, guestOnHost.Health);
            Assert.AreEqual(3, guestOnHost.Light);

            Assert.IsTrue(guest.SetHealing(true));
            yield return HostGuestRig.WaitUntil(() => guestOnHost.Health == 4 && guestOnHost.Light == 0, "the next heal");
        }

        [UnityTest]
        public IEnumerator AHitThatNoLongerCountsStillCancelsTheHealOnBothSides()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(FarAway, Keep);
            yield return HurtGuestAndGiveLight(3);
            guest.SetHealing(true);
            yield return HostGuestRig.WaitUntil(() => guestOnHost.ShowsHealing, "the Host to know of the heal");

            // The Host refuses it, as it does a wave that touches a Guest just after the Bell's attack was called off.
            Assert.IsTrue(guest.Touched(dummyOnGuest, 7, FarAway));
            Assert.IsFalse(guest.ShouldStandStill);
            yield return new WaitForSeconds(1.3f);

            Assert.IsFalse(guestOnHost.ShowsHealing);
            Assert.AreEqual(4, guestOnHost.Health, "Neither hurt nor healed.");
            Assert.AreEqual(3, guestOnHost.Light);
        }

        [UnityTest]
        public IEnumerator DamageTheHostDealsAlsoCancelsAHeal()
        {
            yield return Connect(badConnection: true);
            yield return HurtGuestAndGiveLight(3);
            guest.SetHealing(true);
            yield return new WaitForSeconds(0.3f);

            Assert.IsTrue(guestOnHost.Hurt(2), "For example the boss's snare.");
            yield return HostGuestRig.WaitUntil(() => !guest.ShouldStandStill, "the Guest's heal to stop");
            yield return new WaitForSeconds(1.2f);

            Assert.AreEqual(2, guestOnHost.Health);
            Assert.AreEqual(3, guestOnHost.Light);
        }

        [UnityTest]
        public IEnumerator LettingGoStopsTheHealAndKeepsTheLight()
        {
            yield return Connect(badConnection: true);
            yield return HurtGuestAndGiveLight(3);
            guest.SetHealing(true);
            yield return new WaitForSeconds(0.4f);

            guest.SetHealing(false);
            Assert.IsFalse(guest.ShouldStandStill);
            yield return new WaitForSeconds(1.2f);

            Assert.AreEqual(4, guestOnHost.Health);
            Assert.AreEqual(3, guestOnHost.Light);
        }

        [UnityTest]
        public IEnumerator OneHealCanFollowAnotherAtOnce()
        {
            yield return Connect(badConnection: true);
            guestOnHost.Hurt(2);
            guestOnHost.AddLight(6);
            yield return HostGuestRig.WaitUntil(() => guest.Health == 3 && guest.Light == 6, "two health to heal");

            Assert.IsTrue(guest.SetHealing(true));
            yield return HostGuestRig.WaitUntil(() => !guest.ShouldStandStill, "the first heal to end");
            Assert.IsTrue(guest.SetHealing(true));

            yield return HostGuestRig.WaitUntil(
                () => guestOnHost.Health == 5 && guestOnHost.Light == 0, "both heals");
        }

        [UnityTest]
        public IEnumerator ADummyAttacksByItselfOnlyWhenAllowed()
        {
            yield return Connect();
            yield return SpawnDummy(FarAway, Keep);

            Assert.IsFalse(dummy.Attacks, "Off unless someone turns it on.");
            yield return new WaitForSeconds(2.8f);
            Assert.IsFalse(dummyOnGuest.IsWarning);

            dummy.Attacks = true;
            yield return HostGuestRig.WaitUntil(() => dummyOnGuest.IsWarning, "the dummy's own attack");
        }

        [UnityTest]
        public IEnumerator HealingNeedsEnoughLightAndSomethingToHeal()
        {
            yield return Connect();
            guestOnHost.AddLight(20);
            yield return HostGuestRig.WaitUntil(() => guest.Light == 9, "Light to fill to its limit of nine");
            Assert.IsFalse(guest.SetHealing(true), "Full health");

            guestOnHost.AddLight(-7);
            guestOnHost.Hurt(1);
            yield return HostGuestRig.WaitUntil(() => guest.Light == 2 && guest.Health == 4, "two Light");
            Assert.IsFalse(guest.SetHealing(true), "Too little Light");

            // Even if a PC asks anyway, the Host decides.
            guest.RequestHeal();
            yield return new WaitForSeconds(1.2f);
            Assert.AreEqual(4, guestOnHost.Health);
            Assert.AreEqual(2, guestOnHost.Light);
        }

        [UnityTest]
        public IEnumerator WithNoHealthLeftNothingCanBeDone()
        {
            yield return Connect();
            yield return SpawnDummy(FarAway, Keep);

            guestOnHost.Hurt(9);
            yield return HostGuestRig.WaitUntil(() => guest.IsFallen, "the Guest to fall");

            Assert.AreEqual(0, guest.Health);
            Assert.IsFalse(guest.GetComponent<LanternBlade>().Swing(SwingDirection.Right));
            Assert.IsFalse(guest.SetHealing(true));
        }

        [UnityTest]
        public IEnumerator TheHostAsAPlayerIsHitOnceAndKnockedAway()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(BesideHost, Keep);
            int knocks = 0;
            host.KnockedBack += _ => knocks++;

            dummy.StartAttack();

            yield return HostGuestRig.WaitUntil(
                () => host.Health == 4 && hostOnGuest.Health == 4, "one health lost on both screens");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(4, host.Health);
            Assert.AreEqual(1, knocks);
            Assert.Less(Movement(host).Position.x, HostStart.x - 0.5f, "pushed away from the dummy");
            Assert.AreEqual(1, host.GetComponent<HitFlash>().Shown, "flashed once on the Host's screen");
            Assert.AreEqual(1, hostOnGuest.GetComponent<HitFlash>().Shown, "and once on the Guest's");
            Assert.AreEqual(5, guestOnHost.Health);
        }

        [UnityTest]
        public IEnumerator TheHostAsAPlayerHealsOnceForOnePress()
        {
            yield return Connect(badConnection: true);
            host.Hurt(2);
            host.AddLight(6);
            yield return new WaitForSeconds(0.3f);

            hostInput.HealHeld = true;
            yield return Steps(2);
            Assert.IsTrue(host.ShouldStandStill);
            Assert.AreEqual(3, host.Health, "A heal takes a moment.");
            yield return new WaitForSeconds(2.2f);

            Assert.AreEqual(4, host.Health);
            Assert.AreEqual(3, host.Light);
            Assert.AreEqual(4, hostOnGuest.Health);
            Assert.AreEqual(3, hostOnGuest.Light);
        }

        [UnityTest]
        public IEnumerator BeingHitCancelsTheHostsHealAndTheLightIsKept()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(FarAway, Keep);
            host.Hurt(1);
            host.AddLight(3);
            yield return new WaitForSeconds(1.1f);
            hostInput.HealHeld = true;
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(host.ShouldStandStill);

            Assert.IsTrue(host.Touched(dummy, dummy.StartAttack(), FarAway));
            Assert.IsFalse(host.ShouldStandStill);
            yield return new WaitForSeconds(1.2f);

            Assert.AreEqual(3, host.Health);
            Assert.AreEqual(3, host.Light);
            Assert.AreEqual(3, hostOnGuest.Light);
        }

        /// <summary>Takes one health from the Guest and waits until a heal is possible again.</summary>
        private IEnumerator HurtGuestAndGiveLight(int light)
        {
            guestOnHost.Hurt(1);
            guestOnHost.AddLight(light);
            yield return HostGuestRig.WaitUntil(
                () => guest.Health == 4 && guest.Light == light, "the Guest to see four health and its Light");
            yield return new WaitForSeconds(1f);
        }

        private void Keep(TrainingDummy onHost, TrainingDummy onGuest)
        {
            dummy = onHost;
            dummyOnGuest = onGuest;
        }
    }
}
