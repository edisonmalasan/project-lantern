using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>What each player sees and hears, and what happens when someone leaves.</summary>
    public sealed class CombatViewTests : CombatTestBase
    {
        private TrainingDummy dummy, dummyOnGuest;

        [UnityTest]
        public IEnumerator AHitPausesOnlyTheAttackersViewAndStopsNeitherTimeNorTheNetwork()
        {
            yield return Connect();
            yield return SpawnDummy(BesideGuest, Keep);
            float step = Time.fixedDeltaTime;

            guest.GetComponent<LanternBlade>().Swing(SwingDirection.Right);

            var feedback = guest.GetComponent<HitFeedback>();
            Assert.IsTrue(feedback.IsPaused, "The attacker's view holds at once.");
            Assert.AreEqual(1, feedback.SoundsPlayed);
            Assert.IsTrue(IsHidden(guest) && IsHidden(dummyOnGuest), "Still copies stand in for attacker and target.");
            Assert.IsFalse(IsHidden(host) || IsHidden(hostOnGuest), "The other player is not held.");
            Assert.IsFalse(IsHidden(guestOnHost) || IsHidden(dummy), "Nothing on the Host's screen is held.");
            Assert.AreEqual(1f, Time.timeScale, "Game time must not stop.");
            Assert.AreEqual(step, Time.fixedDeltaTime, "Physics steps must not change.");

            // The Lantern Spirit itself can move on under the held picture.
            Place(guest, GuestStart + new Vector2(-2f, 0f));
            Assert.IsTrue(HeldPictures().Any(picture => Vector2.Distance(picture.position, GuestStart) < 0.05f),
                "The held picture stays where the hit happened.");

            uint tick = rig.Guest.TimeManager.LocalTick;
            yield return new WaitForSeconds(0.2f);
            Assert.Greater(rig.Guest.TimeManager.LocalTick, tick);
            Assert.IsFalse(feedback.IsPaused, "The pause is short.");
            Assert.IsFalse(IsHidden(guest) || IsHidden(dummyOnGuest));
            Assert.IsEmpty(HeldPictures());
        }

        [UnityTest]
        public IEnumerator HitsInQuickSuccessionOnOneThingFlashSoftly()
        {
            var thing = new GameObject("Thing");
            thing.AddComponent<SpriteRenderer>();

            HitFlash.Show(thing);
            var flash = thing.GetComponent<HitFlash>();
            Assert.AreEqual(1f, flash.Strength, "The first flash is bright.");

            yield return new WaitForSeconds(0.15f);
            HitFlash.Show(thing);
            Assert.That(flash.Strength, Is.GreaterThan(0f).And.LessThan(0.5f), "A second one right after is soft.");

            yield return new WaitForSeconds(0.25f);
            HitFlash.Show(thing);
            Assert.AreEqual(1f, flash.Strength, "Bright again a third of a second later.");
            Object.Destroy(thing);
        }

        [Test]
        public void TheHitSoundIsMadeInCode()
        {
            AudioClip clip = HitFeedback.Sound;
            var samples = new float[clip.samples * clip.channels];
            Assert.IsTrue(clip.GetData(samples, 0));

            Assert.AreEqual(0.09f, clip.length, 0.01f);
            Assert.Greater(samples.Max(sample => Mathf.Abs(sample)), 0.2f);
            Assert.LessOrEqual(samples.Max(sample => Mathf.Abs(sample)), 1f);
        }

        [UnityTest]
        public IEnumerator TheHostsSwingAndHitAreEachShownOnce()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(BesideHost, Keep);
            int onHost = 0, onGuest = 0;
            host.GetComponent<LanternBlade>().Swung += _ => onHost++;
            hostOnGuest.GetComponent<LanternBlade>().Swung += _ => onGuest++;

            hostInput.PressAttack();

            yield return HostGuestRig.WaitUntil(
                () => onGuest > 0 && dummyOnGuest.GetComponent<HitFlash>() != null, "the Guest to see the swing and hit");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(1, onHost, "one swing on the Host's screen");
            Assert.AreEqual(1, onGuest, "one swing on the Guest's screen");
            Assert.AreEqual(1, dummy.GetComponent<HitFlash>().Shown, "one flash on the Host's screen");
            Assert.AreEqual(1, dummyOnGuest.GetComponent<HitFlash>().Shown, "one flash on the Guest's screen");
            Assert.AreEqual(1, host.GetComponent<HitFeedback>().SoundsPlayed);
            Assert.AreEqual(9, dummy.GetComponent<Damageable>().Health);
            Assert.AreEqual(1, host.Light);
        }

        [UnityTest]
        public IEnumerator BothPlayersSeeBothPlayersHealthAndLight()
        {
            yield return Connect(badConnection: true);
            guestOnHost.Hurt(1);
            guestOnHost.AddLight(2);
            yield return HostGuestRig.WaitUntil(
                () => guest.Health == 4 && guest.Light == 2 && hostOnGuest.Health == 5, "the Guest to know");

            CollectionAssert.AreEqual(
                new[] { "Reed (you): Health 4/5, Light 2/9", "Wick: Health 5/5, Light 0/9" },
                guest.GetComponent<CombatHud>().Lines());
            CollectionAssert.AreEqual(
                new[] { "Wick (you): Health 5/5, Light 0/9", "Reed: Health 4/5, Light 2/9" },
                host.GetComponent<CombatHud>().Lines());
        }

        [UnityTest]
        public IEnumerator AGuestLeavingMidFightLeavesTheFightWorking()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(Vector2.zero, Keep);
            Place(host, new Vector2(-1.3f, 0f));
            Place(guest, new Vector2(1.3f, 0f));
            guestOnHost.Hurt(1);
            guestOnHost.AddLight(3);
            yield return HostGuestRig.WaitUntil(() => guest.Light == 3, "the Guest's Light");
            yield return new WaitForSeconds(1f);

            dummy.StartAttack();
            guest.GetComponent<LanternBlade>().Swing(SwingDirection.Left);
            guest.SetHealing(true);
            rig.Guest.ClientManager.StopConnection();
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 1, "the Guest to be gone");

            // The attack still in the air hurts the Host, who can still hit back.
            yield return HostGuestRig.WaitUntil(() => host.Health == 4, "the Host to be hit");
            yield return new WaitForSeconds(0.3f);
            Place(host, new Vector2(-1.3f, 0f));
            int before = dummy.GetComponent<Damageable>().Health;
            Assert.IsTrue(host.GetComponent<LanternBlade>().Swing(SwingDirection.Right));
            yield return HostGuestRig.WaitUntil(
                () => dummy.GetComponent<Damageable>().Health == before - 1 && host.Light == 1, "the Host's hit");
            CollectionAssert.AreEqual(
                new[] { "Wick (you): Health 4/5, Light 1/9" }, host.GetComponent<CombatHud>().Lines());
        }

        [UnityTest]
        public IEnumerator AReportAboutSomethingThatIsGoneIsIgnored()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(BesideGuest, Keep);
            dummy.StartAttack();
            yield return HostGuestRig.WaitUntil(() => dummyOnGuest.IsWarning, "the attack to reach the Guest");

            // Both reports are on their way when the dummy is taken away.
            Assert.IsTrue(guest.GetComponent<LanternBlade>().Swing(SwingDirection.Right));
            guest.ReportBeingHit(dummyOnGuest, 1);
            rig.Host.ServerManager.Despawn(dummy.gameObject);
            yield return new WaitForSeconds(0.6f);

            Assert.AreEqual(0, guestOnHost.Light);
            Assert.AreEqual(5, guestOnHost.Health);
        }

        private static bool IsHidden(Component thing) => thing.GetComponent<SpriteRenderer>().forceRenderingOff;

        private static Transform[] HeldPictures() => Object.FindObjectsByType<SpriteRenderer>()
            .Where(picture => picture.name == "Held picture")
            .Select(picture => picture.transform)
            .ToArray();

        private void Keep(TrainingDummy onHost, TrainingDummy onGuest)
        {
            dummy = onHost;
            dummyOnGuest = onGuest;
        }
    }
}
