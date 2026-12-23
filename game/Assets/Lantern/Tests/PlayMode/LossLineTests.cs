using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>The words after a lost attempt, and how long they stay.</summary>
    public sealed class LossLineTests : BellTestBase
    {
        [TestCase(1, 1f / 60f, "The Bell was 1 hit from falling.")]
        [TestCase(9, 9f / 60f, "The Bell was 9 hits from falling.")]
        [TestCase(10, 10f / 60f, "The Bell was 10 hits from falling.")]
        [TestCase(11, 11f / 60f, "The Bell was three quarters beaten.")]
        [TestCase(30, 30f / 60f, "The Bell was half beaten.")]
        [TestCase(45, 45f / 60f, "The Bell was a quarter beaten.")]
        [TestCase(46, 46f / 60f, "")]
        [TestCase(60, 1f, "")]
        public void HowCloseItWas(int hitsLeft, float share, string says) =>
            Assert.AreEqual(says, HudText.AfterLoss(new FightLoss(hitsLeft, share, TeamDeed.None, 0, null, null)));

        [TestCase(TeamDeed.Revived, 1, "A Ghost was revived.")]
        [TestCase(TeamDeed.Revived, 2, "A Ghost was revived twice.")]
        [TestCase(TeamDeed.Revived, 3, "A Ghost was revived 3 times.")]
        [TestCase(TeamDeed.LightPassed, 6, "You shared 6 Light.")]
        // Whoever did it has left.
        [TestCase(TeamDeed.SnareFreed, 2, "The Snare was broken twice.")]
        public void WhatThePlayersDidForEachOther(TeamDeed deed, int count, string says)
        {
            Assert.AreEqual(says, HudText.AfterLoss(new FightLoss(80, 1f, deed, count, null, null)),
                "By itself after a poor attempt.");
            Assert.AreEqual("The Bell was half beaten.\n" + says,
                HudText.AfterLoss(new FightLoss(40, 0.5f, deed, count, null, null)));
        }

        [UnityTest]
        public IEnumerator BothReadTheSameAndAHitOnTheClapperClearsIt()
        {
            settings.snareWarningSeconds = 0.1f;
            settings.restSeconds = 100f;
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            yield return null;
            for (int i = 0; i < 2; i++)
            {
                Assert.Greater(bell.ForceAttack(BellMove.Snare, host), 0);
                yield return HostGuestRig.WaitUntil(() => bell.Snared != null, "the Snare to catch");
                Assert.IsTrue(bell.Snare.TakeHit(settings.snareHits, guestOnHost.GetComponent<LanternBlade>()));
                yield return HostGuestRig.WaitUntil(
                    () => bell.Snared == null && bellOnGuest.Snared == null, "the Snare to end");
            }
            bell.GetComponent<Damageable>().TakeHit(71, null);
            Assert.AreEqual("", Line(host).Says);

            Assert.IsTrue(host.Hurt(99));
            Assert.IsTrue(guestOnHost.Hurt(99));
            const string words = "The Bell was 9 hits from falling.\nReed freed Wick twice.";
            yield return HostGuestRig.WaitUntil(
                () => Line(host).Says == words && Line(guest).Says == words, "both to read it");
            Assert.IsTrue(bell.Clapper.TakeHit(1, null), "A late hit of the lost attempt.");

            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.Health == 80 && bellOnGuest.Phase == BellPhase.Fighting
                    && guest.Health == 5 && guest.GetComponent<GhostView>().Black <= 0f, "the fight to start again");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(words, Line(guest).Says, "It stays over the restarted room.");

            Assert.IsTrue(bell.Clapper.TakeHit(1, guestOnHost.GetComponent<LanternBlade>()));
            yield return HostGuestRig.WaitUntil(
                () => Line(host).Says == "" && Line(guest).Says == "", "the words to make way", 1.5f);
        }

        // Written, not run.
        [UnityTest]
        public IEnumerator ARestartWithLessHealthBecauseAFriendLeftIsNoHit()
        {
            FallSettings real = FallSettings.Current;
            FallSettings slow = Object.Instantiate(real);
            // Time for the Guest to be gone before the fight starts again.
            slow.fadeOutSeconds = 2f;
            FallSettings.Current = slow;
            try
            {
                settings.restSeconds = 100f;
                yield return EnterArena();
                yield return StartFight();
                yield return null;
                FightDirector.For(rig.Host).Tally.AddLight(3);
                Assert.IsTrue(host.Hurt(99));
                Assert.IsTrue(guestOnHost.Hurt(99));
                yield return HostGuestRig.WaitUntil(
                    () => Line(host).Says == "You shared 3 Light.", "the words", 1f);

                rig.Guest.ClientManager.StopConnection();
                yield return HostGuestRig.WaitUntil(
                    () => bell.Health == 60 && bell.FullHealth == 60 && !host.IsFallen, "the restart alone", 4f);
                yield return new WaitForSeconds(1f);
                Assert.AreEqual("You shared 3 Light.", Line(host).Says, "Less health, but nobody hit it.");

                Assert.IsTrue(bell.Clapper.TakeHit(1, host.GetComponent<LanternBlade>()));
                yield return HostGuestRig.WaitUntil(() => Line(host).Says == "", "the words to make way", 1f);
            }
            finally
            {
                FallSettings.Current = real;
                Object.Destroy(slow);
            }
        }

        [UnityTest]
        public IEnumerator AloneItSaysOnlyHowCloseAndGoesByItself()
        {
            settings.restSeconds = 100f;
            yield return EnterArena();
            rig.Guest.ClientManager.StopConnection();
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 1, "the Guest to be gone");
            bell.StartFight();
            yield return null;
            Assert.AreEqual(60, bell.Health);
            bell.GetComponent<Damageable>().TakeHit(30, null);

            Assert.IsTrue(host.Hurt(99));
            yield return HostGuestRig.WaitUntil(() => Line(host).Says != "", "the words", 1f);
            Assert.AreEqual("The Bell was half beaten.", Line(host).Says);
            float since = Time.realtimeSinceStartup;

            yield return HostGuestRig.WaitUntil(() => Line(host).Says == "", "the words to go", 8f);
            FallSettings fall = FallSettings.Current;
            Assert.AreEqual(fall.fadeOutSeconds + fall.blackSeconds + 4f, Time.realtimeSinceStartup - since, 0.5f);
            Assert.AreEqual(5, host.Health, "Play went on meanwhile.");
        }

        private static LossLine Line(LanternVitals own) => own.GetComponent<LossLine>();
    }
}
