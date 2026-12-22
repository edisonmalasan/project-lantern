using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    public sealed class BladeTests : CombatTestBase
    {
        private TrainingDummy dummy, dummyOnGuest;

        [UnityTest]
        public IEnumerator GuestsHitDamagesTheDummyAndGivesLightOnBothScreens()
        {
            yield return Connect();
            yield return SpawnDummy(BesideGuest, Keep);

            Assert.IsTrue(Blade(guest).Swing(SwingDirection.Right));

            yield return HostGuestRig.WaitUntil(
                () => Health(dummy) == 9 && Health(dummyOnGuest) == 9 && guest.Light == 1 && guestOnHost.Light == 1,
                "one damage and one Light on both screens");
            Assert.AreEqual(0, host.Light, "Only the attacker gains Light.");
        }

        [UnityTest]
        public IEnumerator AttackerSeesTheFlashBeforeTheHostHasCountedTheHit()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(BesideGuest, Keep);
            Damageable landedOn = null;
            Blade(guest).Landed += target => landedOn = target;

            Blade(guest).Swing(SwingDirection.Right);

            Assert.IsTrue(IsFlashing(dummyOnGuest), "The Guest's dummy should flash at once.");
            Assert.AreSame(dummyOnGuest.GetComponent<Damageable>(), landedOn);
            Assert.AreEqual(10, Health(dummy), "The Host cannot know yet.");
            yield return HostGuestRig.WaitUntil(() => IsFlashing(dummy), "the Host to see the hit flash too");
        }

        [UnityTest]
        public IEnumerator EachHitCountsOnceOnABadConnection()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(BesideGuest, Keep);

            for (int i = 0; i < 8; i++)
                yield return HostGuestRig.WaitUntil(() => Blade(guest).Swing(SwingDirection.Right), "the next swing");
            yield return HostGuestRig.WaitUntil(() => guest.Light >= 8, "eight hits to be counted");
            yield return new WaitForSeconds(0.5f);

            Assert.AreEqual(2, Health(dummy));
            Assert.AreEqual(2, Health(dummyOnGuest));
            Assert.AreEqual(8, guestOnHost.Light);
        }

        [UnityTest]
        public IEnumerator RepeatedAndLateReportsOfASwingDoNotCountAgain()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(BesideGuest, Keep);
            LanternBlade blade = Blade(guest);
            var target = dummyOnGuest.GetComponent<Damageable>();

            blade.Swing(SwingDirection.Right);
            int first = blade.SwingNumber;
            for (int i = 0; i < 3; i++)
                blade.ReportHit(first, target);
            yield return HostGuestRig.WaitUntil(() => blade.Swing(SwingDirection.Right), "the second swing");
            // Messages arrive in order, so once the second swing counts the repeats have all arrived.
            yield return HostGuestRig.WaitUntil(() => guest.Light >= 2, "the second swing to count");
            Assert.AreEqual(8, Health(dummy), "Repeated reports");

            blade.ReportHit(first, target);
            yield return HostGuestRig.WaitUntil(() => blade.Swing(SwingDirection.Right), "the third swing");
            yield return HostGuestRig.WaitUntil(() => guest.Light >= 3, "the third swing to count");
            Assert.AreEqual(7, Health(dummy), "A report that arrives after a newer swing");
            Assert.AreEqual(3, guestOnHost.Light);
        }

        [UnityTest]
        public IEnumerator TheHostRefusesAHitFromTooFarAway()
        {
            yield return Connect();
            TrainingDummy far = null;
            yield return SpawnDummy(GuestStart + new Vector2(8f, 0f), (onHost, _) => far = onHost);
            yield return SpawnDummy(BesideGuest, Keep);

            Blade(guest).ReportHit(1, On(rig.Guest, far).GetComponent<Damageable>());
            Blade(guest).ReportHit(2, dummyOnGuest.GetComponent<Damageable>());

            yield return HostGuestRig.WaitUntil(() => Health(dummy) == 9, "the near hit");
            Assert.AreEqual(10, Health(far), "The far hit should have been refused.");
            Assert.AreEqual(1, guestOnHost.Light);
        }

        [UnityTest]
        public IEnumerator ASwitchedOffColliderDoesNotBringATargetWithinReach()
        {
            yield return Connect();
            yield return SpawnDummy(GuestStart + new Vector2(8f, 0f), Keep);
            dummy.gameObject.AddComponent<BoxCollider2D>().enabled = false;

            Assert.Greater(dummy.GetComponent<Damageable>().DistanceFrom(GuestStart), 7f);
            Blade(guest).ReportHit(1, dummyOnGuest.GetComponent<Damageable>());
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(10, Health(dummy));
        }

        [UnityTest]
        public IEnumerator TwoPlayersHittingAtTheSameTimeBothCount()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(Vector2.zero, Keep);
            Place(host, new Vector2(-1.3f, 0f));
            Place(guest, new Vector2(1.3f, 0f));
            yield return new WaitForFixedUpdate();

            Blade(host).Swing(SwingDirection.Right);
            Blade(guest).Swing(SwingDirection.Left);

            yield return HostGuestRig.WaitUntil(
                () => Health(dummyOnGuest) == 8 && guest.Light == 1 && hostOnGuest.Light == 1, "both hits");
            Assert.AreEqual(8, Health(dummy));
            Assert.AreEqual(1, host.Light);
        }

        [UnityTest]
        public IEnumerator TheFriendSeesTheSwing()
        {
            yield return Connect();
            SwingDirection? seenByHost = null;
            Blade(guestOnHost).Swung += direction => seenByHost = direction;

            Blade(guest).Swing(SwingDirection.Up);

            yield return HostGuestRig.WaitUntil(() => seenByHost != null, "the Host to see the Guest swing");
            Assert.AreEqual(SwingDirection.Up, seenByHost);
        }

        [UnityTest]
        public IEnumerator SwingsAreLimitedToAboutThreeASecond()
        {
            yield return Connect();

            int swings = 0;
            float end = Time.time + 1.9f;
            while (Time.time < end)
            {
                if (Blade(guest).Swing(SwingDirection.Right))
                    swings++;
                yield return null;
            }

            Assert.That(swings, Is.InRange(5, 6), "Swings in 1.9 seconds at 3 a second");
        }

        [UnityTest]
        public IEnumerator OnlyADownHitAsksForABounce()
        {
            yield return Connect();
            var up = new Vector2(GuestStart.x, 1.7f);
            yield return SpawnDummy(up, Keep);
            float bounce = 0f;
            Blade(guest).Bounced += speed => bounce = speed;

            Place(guest, up + new Vector2(0f, 1.3f));
            Blade(guest).Swing(SwingDirection.Down);
            Assert.AreEqual(CombatSettings.Current.downHitBounceSpeed, bounce, "A down hit should bounce at once.");

            bounce = 0f;
            yield return new WaitForSeconds(0.4f);
            Place(guest, up + new Vector2(-1.3f, 0f));
            Assert.IsTrue(Blade(guest).Swing(SwingDirection.Right));
            yield return HostGuestRig.WaitUntil(() => Health(dummy) == 8, "the sideways hit");
            Assert.AreEqual(0f, bounce);
        }

        [Test]
        public void AimPicksTheSwingAndDownNeedsToBeInTheAir()
        {
            Assert.AreEqual(SwingDirection.Up, LanternBlade.DirectionFor(new Vector2(0f, 1f), true, true));
            Assert.AreEqual(SwingDirection.Down, LanternBlade.DirectionFor(new Vector2(0f, -1f), true, false));
            Assert.AreEqual(SwingDirection.Left, LanternBlade.DirectionFor(new Vector2(0f, -1f), false, true));
            Assert.AreEqual(SwingDirection.Right, LanternBlade.DirectionFor(new Vector2(1f, 0.3f), false, true));
            // W and D together on a keyboard reads about 0.7 each way.
            Assert.AreEqual(SwingDirection.Up, LanternBlade.DirectionFor(new Vector2(0.7f, 0.7f), true, true));
            Assert.AreEqual(SwingDirection.Left, LanternBlade.DirectionFor(Vector2.zero, false, false));
        }

        [UnityTest]
        public IEnumerator ABrokenDummyCannotBeHurtAndThenRefills()
        {
            yield return Connect();
            yield return SpawnDummy(BesideGuest, Keep);
            dummy.GetComponent<Damageable>().ResetHealth(1);
            yield return HostGuestRig.WaitUntil(() => Health(dummyOnGuest) == 1, "the Guest to see one health");

            Blade(guest).Swing(SwingDirection.Right);
            yield return HostGuestRig.WaitUntil(() => Health(dummyOnGuest) == 0, "the dummy to break");
            Assert.IsFalse(dummy.GetComponent<Damageable>().CanBeHurt);
            Blade(guest).ReportHit(Blade(guest).SwingNumber + 1, dummyOnGuest.GetComponent<Damageable>());

            yield return HostGuestRig.WaitUntil(() => Health(dummyOnGuest) == 10, "the dummy to refill");
            Assert.AreEqual(1, guestOnHost.Light, "A broken dummy gives no Light.");
        }

        private void Keep(TrainingDummy onHost, TrainingDummy onGuest)
        {
            dummy = onHost;
            dummyOnGuest = onGuest;
        }

        private static LanternBlade Blade(LanternVitals spirit) => spirit.GetComponent<LanternBlade>();

        private static int Health(TrainingDummy target) => target.GetComponent<Damageable>().Health;

        private static bool IsFlashing(TrainingDummy target) =>
            target.TryGetComponent(out HitFlash flash) && flash.IsFlashing;
    }
}
