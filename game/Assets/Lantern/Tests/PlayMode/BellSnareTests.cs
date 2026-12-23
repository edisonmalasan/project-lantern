using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>The Snare, on a slow connection, with the held player and the friend on either PC.</summary>
    public sealed class BellSnareTests : BellTestBase
    {
        /// <summary>Each on its own screen, and the Host's copy of each.</summary>
        private LanternVitals caught, friend, caughtOnHost, friendOnHost;
        private ScriptedInput caughtInput, friendInput;
        private ScriptedTether friendThread;

        [UnityTest]
        public IEnumerator AnUnansweredSnareHoldsThemFastThenCostsTwoHealthOnce([Values] bool hostCaught)
        {
            yield return Arena(hostCaught);
            Assert.Greater(bell.ForceAttack(BellMove.Snare, caughtOnHost), 0);
            Transform marked = On(rig.Guest, caughtOnHost).transform;
            yield return HostGuestRig.WaitUntil(
                () => bellOnGuest.MarkedForSnare == marked && bell.MarkedForSnare == caughtOnHost.transform,
                "the mark over them on both screens");
            yield return Caught();

            Vector2 held = caught.transform.position;
            caughtInput.Move = 1f;
            caughtInput.PressJump();
            yield return new WaitForSeconds(0.3f);
            caughtInput.JumpHeld = false;
            caughtInput.PressDash();
            yield return new WaitForSeconds(0.5f);
            Assert.Less(Vector2.Distance(held, caught.transform.position), 0.15f, "No running, jumping or dashing.");
            Assert.AreEqual(5, caughtOnHost.Health, "Nothing yet.");
            caughtInput.Move = 0f;

            yield return Freed();
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(3, caughtOnHost.Health);
            Assert.AreEqual(3, caught.Health);
            Assert.AreEqual(5, friendOnHost.Health);

            caughtInput.Move = 1f;
            yield return new WaitForSeconds(0.3f);
            Assert.Greater(caught.transform.position.x, held.x + 1f, "Free to move again.");
        }

        [UnityTest]
        public IEnumerator SomeoneCaughtInTheAirDropsToTheFloor()
        {
            yield return Arena(hostCaught: false);
            Assert.Greater(bell.ForceAttack(BellMove.Snare, caughtOnHost), 0);
            // Lifted just before it catches, so that they are still high up when it does.
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Pattern != null
                && bellOnGuest.PatternTime >= bellOnGuest.Pattern.Warning - 0.15f, "the end of the warning");
            Place(caught, new Vector2(4f, 8f));

            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Snared != null, "the Snare to catch");
            yield return Steps(5);
            Assert.Greater(caught.transform.position.y, 0.5f, "Caught in the air.");
            yield return new WaitForSeconds(1f);

            Assert.AreEqual(0f, caught.transform.position.y, 0.1f);
        }

        [UnityTest]
        public IEnumerator TheFriendsTapFreesThemWhileTheyMashJump([Values] bool hostCaught)
        {
            yield return Arena(hostCaught);
            yield return Snare();

            friendThread.Aim = ((Vector2)On(friend == host ? rig.Host : rig.Guest, caughtOnHost).transform.position
                - Movement(friend).Position).normalized;
            // Jump pressed on every physics step, from before the thread is thrown until well after the pull.
            yield return Mash(4);
            friendThread.Press();
            // Held for as long as still counts as a tap, so that the held player's PC sees the thread on them.
            yield return Mash(7);
            Assert.IsTrue(friend.GetComponent<LanternTether>().IsAttached, "Mashing shook the thread off.");
            friendThread.LetGo();
            yield return Mash(60);
            caughtInput.JumpHeld = false;

            yield return Freed();
            Assert.AreEqual(1, caught.GetComponent<LanternTether>().PullsStarted, "Pulled, not shaken off.");
            yield return new WaitForSeconds(4f);
            Assert.AreEqual(5, caughtOnHost.Health);
        }

        [UnityTest]
        public IEnumerator ATapOnTheHeldPlayerFreesThemAtOnce([Values] bool hostCaught)
        {
            yield return Arena(hostCaught);
            yield return Snare();

            friendThread.Aim = ((Vector2)On(friend == host ? rig.Host : rig.Guest, caughtOnHost).transform.position
                - Movement(friend).Position).normalized;
            friendThread.Press();
            yield return Steps(3);
            friendThread.LetGo();
            float tappedAt = Time.time;

            yield return Freed();
            Assert.Less(Time.time - tappedAt, 1.5f, "Freed by the pull, not by waiting it out.");
            Assert.AreEqual((TeamDeed.SnareFreed, 1, friendOnHost.NetworkObject, caughtOnHost.NetworkObject),
                FightDirector.For(rig.Host).Tally.Best(), "Counted, with who freed whom.");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(5, caughtOnHost.Health);
        }

        [UnityTest]
        public IEnumerator ThreeHitsByTheFriendBreakItAndTheirOwnDoNothing([Values] bool hostCaught)
        {
            yield return Arena(hostCaught);
            yield return Snare();

            for (int i = 0; i < 2; i++)
            {
                SwingTowards(caughtInput, 1f);
                yield return new WaitForSeconds(0.4f);
            }
            caughtInput.Move = 0f;
            Assert.AreEqual(3, bell.Snare.Health, "Not by the held player's own blade.");
            Assert.IsFalse(bell.Snare.TakeHit(1, caughtOnHost.GetComponent<LanternBlade>()));
            Assert.AreEqual(0, caught.TryGetComponent(out HitFeedback felt) ? felt.SoundsPlayed : 0,
                "Nor does it seem to them that it does.");

            // Beside them, on the left.
            Place(friend, (Vector2)caught.transform.position + Vector2.left * 1.2f);
            yield return new WaitForSeconds(0.4f);
            for (int left = 2; left >= 0; left--)
            {
                SwingTowards(friendInput, 1f);
                yield return new WaitForSeconds(0.4f);
                if (left > 0)
                    Assert.AreEqual(left, bell.Snare.Health);
            }
            friendInput.Move = 0f;

            yield return Freed();
            yield return new WaitForSeconds(3f);
            Assert.AreEqual(5, caughtOnHost.Health);
        }

        [UnityTest]
        public IEnumerator HoweverItEndsNobodyStaysHeld(
            [Values("the friend leaves", "the Clapper breaks", "a restart", "a reset", "the friend falls")] string how)
        {
            yield return Arena(hostCaught: true);
            yield return Snare();
            Vector2 held = caught.transform.position;

            switch (how)
            {
                case "the friend leaves":
                    rig.Guest.ClientManager.StopConnection();
                    break;
                case "the Clapper breaks":
                    bell.Clapper.TakeHit(99, null);
                    break;
                case "a restart":
                    FightDirector.For(rig.Host).RequestRestart();
                    break;
                case "a reset":
                    bell.ResetFight();
                    break;
                default:
                    Assert.IsTrue(friendOnHost.Hurt(99));
                    break;
            }

            yield return HostGuestRig.WaitUntil(() => bell.Snared == null, "the Snare to end", 4f);
            yield return new WaitForSeconds(1.5f);
            Assert.AreEqual(5, caughtOnHost.Health, "No damage.");
            Assert.IsFalse(bell.Snare.CanBeHurt);
            held = caught.transform.position;
            caughtInput.Move = 1f;
            yield return new WaitForSeconds(0.3f);
            Assert.Greater(caught.transform.position.x, held.x + 1f, "Free to move again.");
        }

        [UnityTest]
        public IEnumerator ItNeverComesEarlyOrTwiceSoonOrWhileAnyoneIsAGhost()
        {
            HurryUp();
            settings.snareWarningSeconds = settings.snareHoldSeconds = 0.1f;
            settings.snareDamage = 0;
            settings.firstSnareSeconds = 2f;
            settings.snareCooldownSeconds = 1.5f;
            yield return EnterArena();
            var snares = new List<float>();
            float startedAt = 0f;
            bell.AttackEnded += attack =>
            {
                if (attack is SnarePattern)
                    snares.Add(Time.time - startedAt);
            };
            yield return StartFight();
            startedAt = Time.time;
            // Which attack comes is luck, so wait for it to come a few times.
            yield return HostGuestRig.WaitUntil(() => snares.Count >= 3, "the Snare to come three times", 45f);
            Assert.Greater(snares[0], 2f, "Not before its time.");
            for (int i = 1; i < snares.Count; i++)
                Assert.Greater(snares[i] - snares[i - 1], 1.4f, "Not twice within the wait.");

            Assert.IsTrue(guestOnHost.Hurt(99));
            yield return new WaitForSeconds(0.3f);
            int before = snares.Count;
            yield return new WaitForSeconds(5f);
            Assert.AreEqual(before, snares.Count, "Never with a Ghost about.");
        }

        [UnityTest]
        public IEnumerator ALonePlayerIsNeverSnared()
        {
            HurryUp();
            settings.firstSnareSeconds = settings.snareCooldownSeconds = 0f;
            yield return EnterArena();
            rig.Guest.ClientManager.StopConnection();
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 1, "the Guest to be gone");
            var seen = new List<BellPattern>();
            bell.AttackEnded += seen.Add;
            bell.StartFight();

            yield return HostGuestRig.WaitUntil(() => seen.Count >= 12, "twelve attacks", 30f);

            Assert.IsFalse(seen.Any(attack => attack is SnarePattern));
        }

        private IEnumerator Mash(int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                caughtInput.PressJump();
                yield return new WaitForFixedUpdate();
            }
        }

        /// <summary>A fight with the player to be caught at x = 4 or -4, and the friend across the middle.</summary>
        private IEnumerator Arena(bool hostCaught)
        {
            // Only the Snare: no other attack of the Bell's own choosing after it.
            settings.restSeconds = 100f;
            yield return EnterArena(badConnection: true);
            caught = hostCaught ? host : guest;
            friend = hostCaught ? guest : host;
            caughtOnHost = hostCaught ? host : guestOnHost;
            friendOnHost = hostCaught ? guestOnHost : host;
            caughtInput = hostCaught ? hostInput : guestInput;
            friendInput = hostCaught ? guestInput : hostInput;
            friend.GetComponent<LanternTether>().InputSource = friendThread = new ScriptedTether();
            caught.GetComponent<LanternTether>().InputSource = new ScriptedTether();
            yield return StartFight();
            // Within reach of the Tether, the caught player on the right.
            Place(caught, new Vector2(2f, 0f));
            Place(friend, new Vector2(-2f, 0f));
            yield return new WaitForSeconds(0.5f);
        }

        /// <summary>The Snare catches, and the held player's own PC knows it.</summary>
        private IEnumerator Snare()
        {
            Assert.Greater(bell.ForceAttack(BellMove.Snare, caughtOnHost), 0);
            yield return Caught();
        }

        private IEnumerator Caught()
        {
            BellBoss theirs = caught == host ? bell : bellOnGuest;
            yield return HostGuestRig.WaitUntil(
                () => bell.Snared != null && theirs.Snared != null && bellOnGuest.Snared != null,
                "the Snare to catch");
            yield return Steps(5);
        }

        private IEnumerator Freed() => HostGuestRig.WaitUntil(
            () => bell.Snared == null && bellOnGuest.Snared == null, "the Snare to end", 8f);
    }
}
