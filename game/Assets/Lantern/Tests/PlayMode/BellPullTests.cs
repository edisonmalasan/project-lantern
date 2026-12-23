using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>
    /// Pulling the weak point open with the Tether, on a slow connection. The Bell slams at x = -5 and the
    /// holder takes hold from x = -2, with the friend out of the way.
    /// </summary>
    public sealed class BellPullTests : BellTestBase
    {
        private const float SlamX = -5f;

        private ScriptedTether thread;
        private LanternTether tether;
        /// <summary>The holder on its own screen, and the Host's copy of the holder and of the friend.</summary>
        private LanternVitals holder, holderOnHost, friendOnHost, friend;
        private SlamPattern slam;

        [UnityTest]
        public IEnumerator HoldingTheWeakPointKeepsTheBellOpenAndDownAndDoublesTheFriendsHits([Values] bool hostHolds)
        {
            yield return SecondPhase(hostHolds);
            yield return SlamBeside();
            Assert.IsFalse(bell.IsWeakPointOpen, "With two standing it does not open by itself.");
            Assert.IsFalse(bellOnGuest.IsWeakPointOpen);

            TakeHold();
            yield return HostGuestRig.WaitUntil(
                () => bell.IsWeakPointOpen && bellOnGuest.IsWeakPointOpen, "the weak point to be pulled open");
            float openedAt = Time.time;
            Assert.IsTrue(tether.IsAttached);
            var body = bell.GetComponent<Damageable>();
            int health = bell.Health;
            Assert.IsTrue(body.TakeHit(1, friendOnHost.GetComponent<LanternBlade>()));
            Assert.AreEqual(health - 2, bell.Health, "The friend's hit counts double.");
            Assert.IsTrue(body.TakeHit(1, holderOnHost.GetComponent<LanternBlade>()));
            Assert.AreEqual(health - 3, bell.Health, "The holder's own does not.");

            yield return new WaitForSeconds(1.5f);
            Assert.IsTrue(bell.IsWeakPointOpen && bellOnGuest.IsWeakPointOpen);
            Assert.IsTrue(((SlamPattern)bell.Pattern).IsStuck(bell.PatternTime), "Still down on the Host.");
            Assert.IsTrue(((SlamPattern)bellOnGuest.Pattern).IsStuck(bellOnGuest.PatternTime), "And the Guest.");

            yield return HostGuestRig.WaitUntil(() => !bell.IsWeakPointOpen, "the hold to end");
            Assert.AreEqual(2f, Time.time - openedAt, 0.3f);
            yield return HostGuestRig.WaitUntil(() => !tether.IsAttached, "the thread to drop");
            yield return new WaitForSeconds(0.4f);
            Assert.Less(holder.transform.position.y, 1f, "The rising Bell did not yank the holder up.");
            health = bell.Health;
            Assert.IsTrue(body.TakeHit(1, friendOnHost.GetComponent<LanternBlade>()));
            Assert.AreEqual(health - 1, bell.Health, "Shut again, it is worth a normal hit.");
        }

        [UnityTest]
        public IEnumerator LettingGoShutsItAndUsesUpThatSlam([Values] bool hostHolds)
        {
            settings.slamStuckSeconds = 6f;
            yield return SecondPhase(hostHolds);
            yield return SlamBeside();
            TakeHold();
            yield return HostGuestRig.WaitUntil(
                () => bell.IsWeakPointOpen && bellOnGuest.IsWeakPointOpen, "the weak point to be pulled open");

            thread.LetGo();
            float letGoAt = Time.time;
            yield return HostGuestRig.WaitUntil(
                () => !bell.IsWeakPointOpen && !bellOnGuest.IsWeakPointOpen, "it to shut on both screens");
            Assert.Less(Time.time - letGoAt, 0.6f);
            yield return HostGuestRig.WaitUntil(
                () => !bell.CanPullWeakPoint && !bellOnGuest.CanPullWeakPoint, "this Slam's pull to be used up");
            Assert.IsTrue(((SlamPattern)bell.Pattern).IsStuck(bell.PatternTime), "The Bell is still down.");

            TakeHold();
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(tether.IsAttached, "Once for each Slam.");
            Assert.IsFalse(bell.IsWeakPointOpen);
            thread.LetGo();

            yield return HostGuestRig.WaitUntil(
                () => bell.Pattern == null && bellOnGuest.Pattern == null, "the Slam to end", 10f);
            Place(holder, new Vector2(-2f, 0f));
            yield return SlamBeside();
            TakeHold();
            yield return HostGuestRig.WaitUntil(() => bell.IsWeakPointOpen, "the next Slam to be pullable");
        }

        [UnityTest]
        public IEnumerator WithTheFriendAGhostItOpensByItself()
        {
            yield return SecondPhase(hostHolds: true);
            Assert.IsTrue(guestOnHost.Hurt(99));

            yield return Attack(BellMove.Slam, host);

            yield return HostGuestRig.WaitUntil(
                () => bell.IsWeakPointOpen && bellOnGuest.IsWeakPointOpen, "the weak point to open");
        }

        [UnityTest]
        public IEnumerator AHoldThatRunsOutDoesNotOpenTheSameSlamAgain()
        {
            yield return SecondPhase(hostHolds: true);
            yield return SlamBeside();
            // Several frames to each physics step, as on a fast screen: the Host looks again before its own
            // Tether has let go.
            Time.captureDeltaTime = Time.fixedDeltaTime / 4f;
            TakeHold();
            yield return HostGuestRig.WaitUntil(() => bell.IsWeakPointOpen, "the weak point to be pulled open", 30f);
            yield return HostGuestRig.WaitUntil(() => !bell.IsWeakPointOpen, "the hold to end", 30f);

            float until = Time.time + 0.5f;
            while (Time.time < until)
            {
                yield return null;
                Assert.IsFalse(bell.IsWeakPointOpen, "It opened again.");
            }
        }

        [TearDown]
        public void LetFramesRunFreely() => Time.captureDeltaTime = 0f;

        private IEnumerator SecondPhase(bool hostHolds)
        {
            // No waves to knock the holder about, and nothing that hurts.
            settings.waveSize = new Vector2(0f, -1f);
            settings.slamDamage = 0;
            // Only the attacks a test asks for: the fight going on after the Clapper would choose its own.
            settings.restSeconds = 100f;
            yield return EnterArena(badConnection: true);
            yield return StartFight();
            bell.Clapper.TakeHit(99, null);
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.IsClapperBroken && bellOnGuest.Phase == BellPhase.Fighting, "the second phase");

            holder = hostHolds ? host : guest;
            friend = hostHolds ? guest : host;
            holderOnHost = hostHolds ? host : guestOnHost;
            friendOnHost = hostHolds ? guestOnHost : host;
            tether = holder.GetComponent<LanternTether>();
            tether.InputSource = thread = new ScriptedTether();
            friend.GetComponent<LanternTether>().InputSource = new ScriptedTether();
            Place(holder, new Vector2(-2f, 0f));
            Place(friend, new Vector2(SlamX, 0f));
            yield return new WaitForSeconds(0.5f);
        }

        /// <summary>A Slam at SlamX, stuck in the floor on both screens, with the friend moved away again.</summary>
        private IEnumerator SlamBeside()
        {
            Place(friend, new Vector2(SlamX, 0f));
            yield return HostGuestRig.WaitUntil(
                () => Mathf.Abs(friendOnHost.transform.position.x - SlamX) < 0.1f, "the Host to see the friend there");
            yield return Attack(BellMove.Slam, friendOnHost);
            Place(friend, new Vector2(9f, 0f));
            slam = (SlamPattern)bell.Pattern;
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.PatternTime >= slam.Lands + 0.15f && bell.PatternTime >= slam.Lands + 0.15f,
                "the Bell to be stuck");
        }

        private void TakeHold()
        {
            var weakPoint = (holder == host ? bell : bellOnGuest).WeakPointPosition;
            thread.Aim = (weakPoint - Movement(holder).Position).normalized;
            thread.Press();
        }
    }
}
