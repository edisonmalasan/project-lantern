using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>Bringing a Ghost back.</summary>
    public sealed class ReviveTests : FallTestBase
    {
        private static readonly Vector2 NextToHost = HostStart + new Vector2(1.1f, 0f);
        private static readonly Vector2 NextToGuest = GuestStart + new Vector2(-1.1f, 0f);

        [UnityTest]
        public IEnumerator AFriendStayingCloseForTwoAndAHalfSecondsRevivesWithTwoHealth()
        {
            UseTheRealNumbers();
            yield return Connect(badConnection: true);
            yield return HostBecomesAGhost();
            Assert.AreEqual(0f, View(host).BarFill, "No bar until a friend is close.");

            Place(guest, NextToHost);
            yield return HostGuestRig.WaitUntil(() => Ghost(host).ReviveProgress > 0f, "the revive to start");
            float started = Time.time;

            yield return new WaitForSeconds(1f);
            float onHost = View(host).BarFill, onGuest = View(hostOnGuest).BarFill;
            Assert.That(onHost, Is.InRange(0.2f, 0.7f), "The bar on the Ghost's screen.");
            Assert.That(onGuest, Is.InRange(0.2f, 0.7f), "The bar on the friend's screen.");
            Assert.Less(Drawn(host, "OwnMarker").max.y, Drawn(host, "ReviveBar").min.y,
                "The fallen player sees the bar over the arrow head, not on it.");
            yield return new WaitForSeconds(0.5f);
            Assert.Greater(View(host).BarFill, onHost + 0.1f, "The bar grows longer.");
            Assert.Greater(View(hostOnGuest).BarFill, onGuest + 0.1f);

            yield return HostGuestRig.WaitUntil(() => !Ghost(host).IsGhost, "the revive");
            Assert.That(Time.time - started, Is.InRange(2.2f, 2.8f));
            yield return HostGuestRig.WaitUntil(
                () => host.Health == 2 && hostOnGuest.Health == 2 && !View(host).ShowsGhost && !View(hostOnGuest).ShowsGhost,
                "two health and the living shape on both screens");
            Assert.IsTrue(hostOnGuest.GetComponent<SpriteRenderer>().enabled);
            Assert.AreEqual(0f, View(host).BarFill);
            Assert.AreEqual(0f, View(hostOnGuest).BarFill);
        }

        [UnityTest]
        public IEnumerator TheHostRevivesAGuestWhoCanThenPlayAgain()
        {
            yield return Connect(badConnection: true);
            yield return GuestBecomesAGhost();

            Place(host, NextToGuest);
            yield return HostGuestRig.WaitUntil(
                () => guest.Health == 2 && !Ghost(guest).IsGhost && !View(guestOnHost).ShowsGhost, "the revive");

            yield return HostGuestRig.WaitUntil(() => Movement(guest).IsGrounded, "the Guest to stand again");
            float x = guest.transform.position.x;
            guestInput.Move = 1f;
            yield return new WaitForSeconds(0.4f);
            Assert.Greater(guest.transform.position.x, x + 1.5f, "Runs as before.");
            Assert.IsTrue(guest.GetComponent<LanternBlade>().Swing(SwingDirection.Right));
        }

        [UnityTest]
        public IEnumerator NothingHurtsForTwoSecondsAfterARevive()
        {
            yield return Connect(badConnection: true);
            yield return SpawnDummy(FarAway, (onHost, onGuest) => { });
            TrainingDummy dummy = Dummy(rig.Host), seen = Dummy(rig.Guest);
            yield return GuestBecomesAGhost();
            Place(host, NextToGuest);
            yield return HostGuestRig.WaitUntil(() => guestOnHost.Health == 2, "the revive");
            float revived = Time.time;
            yield return HostGuestRig.WaitUntil(() => guest.Health == 2, "the Guest to know");

            int attack = dummy.StartAttack();
            yield return HostGuestRig.WaitUntil(() => seen.IsWarning, "the attack to reach the Guest");
            Assert.IsFalse(guest.Touched(seen, attack, FarAway), "Not on the Guest's own screen.");
            Assert.IsFalse(guestOnHost.Hurt(1), "Not by the Host.");
            yield return new WaitForSeconds(revived + 1.7f - Time.time);
            Assert.IsFalse(guestOnHost.Hurt(1), "Still safe near the end.");
            Assert.IsFalse(guest.Touched(seen, attack, FarAway));

            yield return new WaitForSeconds(revived + 2.3f - Time.time);
            attack = dummy.StartAttack();
            yield return HostGuestRig.WaitUntil(() => seen.IsWarning, "the next attack");
            Assert.IsTrue(guest.Touched(seen, attack, FarAway), "Then it can be hurt again.");
            yield return HostGuestRig.WaitUntil(() => guestOnHost.Health == 1, "the hit");
        }

        [UnityTest]
        public IEnumerator BeingHitStartsTheReviveAgain()
        {
            settings.reviveSeconds = 2f;
            // No knockback from the Host's own damage, so the friend stays close.
            yield return Connect(badConnection: true);
            yield return HostBecomesAGhost();
            Place(guest, NextToHost);
            yield return HostGuestRig.WaitUntil(() => Ghost(host).ReviveProgress > 0.6f, "most of the revive");

            Assert.IsTrue(guestOnHost.Hurt(1));
            Assert.Less(Ghost(host).ReviveProgress, 0.05f, "Back to the start at once.");
            yield return new WaitForSeconds(0.3f);
            Assert.Less(View(hostOnGuest).BarFill, 0.4f, "The friend sees it too.");

            yield return HostGuestRig.WaitUntil(() => host.Health == 2, "the revive, started again");
            Assert.AreEqual(4, guestOnHost.Health);
        }

        [UnityTest]
        public IEnumerator SteppingAwayStartsTheReviveAgain()
        {
            settings.reviveSeconds = 2f;
            yield return Connect(badConnection: true);
            yield return HostBecomesAGhost();
            Place(guest, NextToHost);
            yield return HostGuestRig.WaitUntil(() => Ghost(host).ReviveProgress > 0.5f, "half of the revive");

            Place(guest, GuestStart);
            yield return HostGuestRig.WaitUntil(
                () => Ghost(host).ReviveProgress <= 0f && View(host).BarFill <= 0f && View(hostOnGuest).BarFill <= 0f,
                "the bar to go");
            yield return new WaitForSeconds(2.2f);
            Assert.IsTrue(Ghost(host).IsGhost, "Nobody is close enough.");
        }

        [UnityTest]
        public IEnumerator AReviverWhoFallsMeansEveryoneIsDown()
        {
            settings.reviveSeconds = 2f;
            yield return Connect(badConnection: true);
            yield return HostBecomesAGhost();
            Place(guest, NextToHost);
            yield return HostGuestRig.WaitUntil(() => Ghost(host).ReviveProgress > 0.3f, "part of the revive");

            Fell(guestOnHost);

            yield return HostGuestRig.WaitUntil(() => Fight.IsRestarting, "a restart");
            Assert.AreEqual(0f, Ghost(host).ReviveProgress);
            yield return EveryoneIsBack();
        }

        [UnityTest]
        public IEnumerator AGhostThatLeavesWhileBeingRevivedChangesNothingForTheFriend()
        {
            settings.reviveSeconds = 2f;
            yield return Connect(badConnection: true);
            yield return GuestBecomesAGhost();
            Place(host, NextToGuest);
            yield return HostGuestRig.WaitUntil(() => Ghost(guestOnHost).ReviveProgress > 0.3f, "part of the revive");
            host.AddLight(4);
            int restarts = 0;
            Fight.Restarted += () => restarts++;

            rig.Guest.ClientManager.StopConnection();
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 1, "the Guest to be gone");
            yield return new WaitForSeconds(1f);

            Assert.AreEqual(0, restarts);
            Assert.AreEqual(5, host.Health);
            Assert.AreEqual(4, host.Light);
        }

        /// <summary>The space that pictures of this name take up on the screen of this Lantern Spirit.</summary>
        private static Bounds Drawn(LanternVitals spirit, string name) => spirit.GetComponentsInChildren<SpriteRenderer>()
            .Where(part => part.enabled && (part.name == name || part.transform.parent.name == name))
            .Select(part => part.bounds)
            .Aggregate((a, b) => { a.Encapsulate(b); return a; });
    }
}
