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
            Assert.AreEqual(1f, Time.timeScale, "Game time must not stop.");
            Assert.AreEqual(step, Time.fixedDeltaTime, "Physics steps must not change.");
            Assert.IsFalse(IsPaused(host), "The other player's view is untouched.");
            Assert.IsFalse(IsPaused(guestOnHost), "The Host's screen is untouched by the Guest's hit.");

            uint tick = rig.Guest.TimeManager.LocalTick;
            yield return new WaitForSeconds(0.2f);
            Assert.Greater(rig.Guest.TimeManager.LocalTick, tick);
            Assert.IsFalse(feedback.IsPaused, "The pause is short.");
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
        public IEnumerator BothPlayersSeeBothPlayersHealthAndLight()
        {
            yield return Connect(badConnection: true);
            guestOnHost.Hurt(1);
            guestOnHost.AddLight(2);
            yield return HostGuestRig.WaitUntil(
                () => guest.Health == 4 && guest.Light == 2 && hostOnGuest.Health == 5, "the Guest to know");

            CollectionAssert.AreEqual(
                new[] { "You: Health 4/5, Light 2/9", "Friend: Health 5/5, Light 0/9" },
                guest.GetComponent<CombatHud>().Lines());
            CollectionAssert.AreEqual(
                new[] { "You: Health 5/5, Light 0/9", "Friend: Health 4/5, Light 2/9" },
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
            int before = dummy.GetComponent<Damageable>().Health;
            Assert.IsTrue(host.GetComponent<LanternBlade>().Swing(SwingDirection.Right));
            yield return HostGuestRig.WaitUntil(
                () => dummy.GetComponent<Damageable>().Health == before - 1 && host.Light == 1, "the Host's hit");
            CollectionAssert.AreEqual(
                new[] { "You: Health 4/5, Light 1/9" }, host.GetComponent<CombatHud>().Lines());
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

        private static bool IsPaused(LanternVitals spirit) =>
            spirit.TryGetComponent(out HitFeedback feedback) && feedback.IsPaused;

        private void Keep(TrainingDummy onHost, TrainingDummy onGuest)
        {
            dummy = onHost;
            dummyOnGuest = onGuest;
        }
    }
}
