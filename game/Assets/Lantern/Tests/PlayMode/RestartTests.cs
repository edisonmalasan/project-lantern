using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Lantern.Tests
{
    /// <summary>Everyone down, and every way a player could be left stuck.</summary>
    public sealed class RestartTests : FallTestBase
    {
        private static readonly Vector2 HostAway = new Vector2(-15f, 0f);
        private static readonly Vector2 GuestAway = new Vector2(15f, 0f);

        private int restarts;

        [UnityTest]
        public IEnumerator WhenEveryoneIsDownBothStartAgainWithFullHealthAndNoLight()
        {
            yield return ConnectAndCount();
            guestOnHost.AddLight(5);
            host.AddLight(7);
            yield return StandAway();

            yield return GuestBecomesAGhost();
            Fell(host);

            yield return HostGuestRig.WaitUntil(
                () => View(host).Black >= 1f && View(guest).Black >= 1f, "both screens to go black");
            yield return EveryoneIsBack();
            yield return HostGuestRig.WaitUntil(
                () => AtStart(host, host) && AtStart(hostOnGuest, host) && AtStart(guest, guestOnHost)
                    && AtStart(guestOnHost, guestOnHost),
                "both to be at their start places on both screens");
            yield return HostGuestRig.WaitUntil(
                () => Everyone.All(spirit => spirit.Light == 0), "no Light left anywhere");
            Assert.IsTrue(Everyone.All(spirit => spirit.GetComponent<SpriteRenderer>().enabled));
            Assert.AreEqual(1, restarts);

            // And the fight goes on: a hit counts again.
            yield return new WaitForSeconds(0.2f);
            Assert.IsTrue(guestOnHost.Hurt(1));
        }

        [UnityTest]
        public IEnumerator BothFallingInTheSameMomentRestartsOnceWithNoGhost()
        {
            yield return ConnectAndCount();
            yield return StandAway();

            Fell(guestOnHost);
            Fell(host);

            bool anyGhost = false;
            yield return HostGuestRig.WaitUntil(() =>
            {
                anyGhost |= Everyone.Any(spirit => Ghost(spirit).IsGhost);
                return restarts == 1;
            }, "the restart");
            yield return EveryoneIsBack();
            yield return new WaitForSeconds(1f);
            Assert.IsFalse(anyGhost);
            Assert.AreEqual(1, restarts);
        }

        [UnityTest]
        public IEnumerator BothPlayersFallingOnTheirOwnScreensAlmostAtOnceRestartsOnce()
        {
            yield return ConnectAndCount();
            yield return SpawnDummy(FarAway, (onHost, onGuest) => { });
            TrainingDummy dummy = Dummy(rig.Host), seen = Dummy(rig.Guest);
            guestOnHost.Hurt(4);
            host.Hurt(4);
            yield return HostGuestRig.WaitUntil(() => guest.Health == 1, "one health each");
            yield return new WaitForSeconds(1.1f);
            int attack = dummy.StartAttack();
            yield return HostGuestRig.WaitUntil(() => seen.IsWarning, "the attack to reach the Guest");

            // Each PC decides for itself in the same frame; the Guest's report arrives later.
            Assert.IsTrue(guest.Touched(seen, attack, FarAway));
            Assert.IsTrue(host.Touched(dummy, attack, FarAway));

            yield return HostGuestRig.WaitUntil(() => restarts == 1, "the restart");
            yield return EveryoneIsBack();
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(1, restarts);
        }

        [UnityTest]
        public IEnumerator TheFallenAreBackInControlWithinThreeSecondsOfTheLastFall()
        {
            UseTheRealNumbers();
            yield return ConnectAndCount();
            yield return StandAway();
            yield return GuestBecomesAGhost();

            float lastFall = Time.realtimeSinceStartup;
            Fell(host);
            // Holding right: each moves as soon as it has control again, and not before.
            yield return HostGuestRig.WaitUntil(() => View(guest).IsFadingOut && View(host).IsFadingOut, "the fade");
            hostInput.Move = guestInput.Move = 1f;

            yield return HostGuestRig.WaitUntil(
                () => restarts == 1 && guest.Health == 5 && host.Health == 5
                    && guest.transform.position.x > Ghost(guestOnHost).StartPlace.x + 0.3f
                    && host.transform.position.x > Ghost(host).StartPlace.x + 0.3f
                    && guest.transform.position.x < Ghost(guestOnHost).StartPlace.x + 5f,
                "both players to move from their start places");
            Assert.Less(Time.realtimeSinceStartup - lastFall, 3f);
        }

        [UnityTest]
        public IEnumerator ASoloPlayerStartsAgainAtOnceAndIsNeverAGhost()
        {
            yield return ConnectAndCount();
            rig.Guest.ClientManager.StopConnection();
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 1, "the Host to be alone");
            Place(host, HostAway);

            Fell(host);
            yield return null;
            yield return null;
            Assert.IsTrue(Fight.IsRestarting, "No waiting.");

            bool wasGhost = false;
            float blackest = 0f;
            yield return HostGuestRig.WaitUntil(() =>
            {
                wasGhost |= Ghost(host).IsGhost || View(host).ShowsGhost;
                blackest = Mathf.Max(blackest, View(host).Black);
                return host.Health == 5 && AtStart(host, host) && View(host).Black <= 0f;
            }, "the Host to start again");
            Assert.IsFalse(wasGhost);
            Assert.Greater(blackest, 0.9f);
            Assert.AreEqual(1, restarts);
        }

        [UnityTest]
        public IEnumerator FriendsSeeTheMoveToTheStartAsAJumpNotAGlide()
        {
            yield return ConnectAndCount(badConnection: true);
            Vector2 hostStart = Ghost(host).StartPlace, guestStart = Ghost(guestOnHost).StartPlace;

            // Twice, because a single lost message used to be enough to show a glide.
            for (int time = 1; time <= 2; time++)
            {
                yield return RunApart();
                float hostFrom = hostOnGuest.transform.position.x, guestFrom = guestOnHost.transform.position.x;

                Fell(guestOnHost);
                Fell(host);

                // Watch every frame until both have arrived, and a little longer.
                var hostSeen = new List<float>();
                var guestSeen = new List<float>();
                float giveUpAt = Time.time + 10f, until = float.MaxValue;
                while (Time.time < until)
                {
                    Note(hostSeen, hostOnGuest);
                    Note(guestSeen, guestOnHost);
                    if (until == float.MaxValue && AtStart(hostOnGuest, host) && AtStart(guestOnHost, guestOnHost))
                        until = Time.time + 0.5f;
                    Assert.Less(Time.time, giveUpAt, "Both should arrive.");
                    yield return null;
                }

                AssertOnlyTheEnds(hostSeen, hostFrom, hostStart.x);
                AssertOnlyTheEnds(guestSeen, guestFrom, guestStart.x);
                yield return EveryoneIsBack();
            }
        }

        [UnityTest]
        public IEnumerator ButtonsPressedDuringTheFadeDoNothingWhenControlComesBack()
        {
            yield return ConnectAndCount(badConnection: true);
            var blade = host.GetComponent<LanternBlade>();
            var guestBlade = guest.GetComponent<LanternBlade>();

            // A restart while both still stand, so that only the fade holds their buttons back.
            Fight.RequestRestart();
            yield return HostGuestRig.WaitUntil(() => View(host).IsFadingOut && View(guest).IsFadingOut, "the fade");
            int swings = blade.SwingNumber, guestSwings = guestBlade.SwingNumber;
            var hostMashes = new Masher(View(host));
            var guestMashes = new Masher(View(guest));
            Movement(host).InputSource = hostMashes;
            Movement(guest).InputSource = guestMashes;

            yield return HostGuestRig.WaitUntil(
                () => restarts == 1 && !View(host).IsFadingOut && !View(guest).IsFadingOut, "control to come back");
            yield return Steps(20);

            Assert.Greater(hostMashes.Presses, 5, "The buttons were pressed all through the fade.");
            Assert.Greater(guestMashes.Presses, 5);
            Assert.IsTrue(Movement(host).IsGrounded && Movement(guest).IsGrounded, "No jump afterwards.");
            Assert.IsFalse(Movement(host).IsDashing || Movement(guest).IsDashing);
            Assert.AreEqual(swings, blade.SwingNumber);
            Assert.AreEqual(guestSwings, guestBlade.SwingNumber);
            Assert.IsTrue(AtStart(host, host) && AtStart(guest, guestOnHost), "Nor did they run off.");
        }

        [UnityTest]
        public IEnumerator TheGhostStartsAgainWhenTheLastStandingPlayerLeaves()
        {
            yield return ConnectAndCount(badConnection: true);
            yield return HostBecomesAGhost();
            // Part of the way through reviving, too.
            Place(guest, HostStart + new Vector2(1.1f, 0f));
            yield return HostGuestRig.WaitUntil(() => Ghost(host).ReviveProgress > 0.2f, "a revive under way");

            rig.Guest.ClientManager.StopConnection();

            yield return HostGuestRig.WaitUntil(
                () => restarts == 1 && host.Health == 5 && !Ghost(host).IsGhost && View(host).ShowsGhost == false
                    && View(host).Black <= 0f && AtStart(host, host),
                "the Ghost to start again");
            Assert.AreEqual(0f, Ghost(host).ReviveProgress);
        }

        [UnityTest]
        public IEnumerator AGuestLeavingDuringTheFadeLeavesNoScreenBlack()
        {
            settings.fadeOutSeconds = 1f;
            yield return ConnectAndCount(badConnection: true);
            Fell(guestOnHost);
            Fell(host);
            yield return HostGuestRig.WaitUntil(
                () => View(guest).Black > 0.3f && View(host).Black > 0.3f, "both screens to darken");

            rig.Guest.ClientManager.StopConnection();

            yield return HostGuestRig.WaitUntil(
                () => restarts == 1 && host.Health == 5 && View(host).Black <= 0f, "the Host to carry on");
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(Object.FindObjectsByType<GhostView>(FindObjectsInactive.Include).All(view => view.Black <= 0f),
                "Nothing of the Guest's game still covers the screen.");
        }

        [UnityTest]
        public IEnumerator TheHostLeavingDuringTheFadeLeavesNoScreenBlack()
        {
            settings.fadeOutSeconds = 2f;
            yield return ConnectAndCount();
            Fell(guestOnHost);
            Fell(host);
            yield return HostGuestRig.WaitUntil(() => View(guest).Black > 0.3f, "the Guest's screen to darken");

            rig.Host.ServerManager.StopConnection(true);

            yield return HostGuestRig.WaitUntil(
                () => Object.FindObjectsByType<GhostView>(FindObjectsInactive.Include).All(view => view.Black <= 0f),
                "no screen to stay black");
            Assert.AreEqual(0, restarts);
        }

        [UnityTest]
        public IEnumerator FallingDuringTheFadeAndAgainRightAfterItLeavesNobodyStuck()
        {
            settings.fadeInSeconds = 1f;
            yield return ConnectAndCount(badConnection: true);

            // A restart asked for while both stand, and both fall during its fade.
            Fight.RequestRestart();
            yield return new WaitForSeconds(0.2f);
            Fell(guestOnHost);
            yield return new WaitForSeconds(0.1f);
            Assert.IsFalse(Ghost(guestOnHost).IsGhost, "Nobody turns into a Ghost on the way out.");
            Fell(host);
            Fight.RequestRestart();
            yield return HostGuestRig.WaitUntil(() => restarts == 1, "one restart");

            // Fall again while the screens are still clearing.
            yield return HostGuestRig.WaitUntil(
                () => guest.Health == 5 && !View(guest).IsFadingOut, "the Guest to be back");
            Assert.Greater(View(guest).Black, 0f, "Still clearing.");
            Fell(guestOnHost);
            Fell(host);

            yield return HostGuestRig.WaitUntil(() => restarts == 2, "the second restart");
            yield return EveryoneIsBack();
            Assert.AreEqual(2, restarts);
        }

        [UnityTest]
        public IEnumerator APlayerJoiningDuringARestartIsPartOfIt()
        {
            settings.fadeOutSeconds = 2.5f;
            yield return ConnectAndCount();
            rig.Guest.ClientManager.StopConnection();
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 1
                    && !rig.Guest.ClientManager.Started, "the Host to be alone");
            Fell(host);
            yield return HostGuestRig.WaitUntil(() => Fight.IsRestarting, "the restart");

            rig.Guest.ClientManager.StartConnection("127.0.0.1", Port(rig.Guest));
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Guest).Length == 2, "the Guest to be back in");
            Assert.IsTrue(Fight.IsRestarting, "It joined while the screens were fading.");

            yield return HostGuestRig.WaitUntil(() => restarts == 1, "the restart to happen");
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Concat(HostGuestRig.SpiritsSeenBy(rig.Guest))
                    .Select(spirit => spirit.GetComponent<LanternVitals>())
                    .All(spirit => spirit.Health == 5 && !Ghost(spirit).IsGhost && View(spirit).Black <= 0f),
                "everyone to be up and able to see");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(1, restarts);
        }

        [UnityTest]
        public IEnumerator TheDummyStartsAgainAndItsOldAttackNoLongerCounts()
        {
            yield return ConnectAndCount(badConnection: true);
            yield return SpawnDummy(FarAway, (onHost, onGuest) => { });
            TrainingDummy dummy = Dummy(rig.Host), seen = Dummy(rig.Guest);
            var health = dummy.GetComponent<Damageable>();
            health.TakeHit(3, null);
            int attack = dummy.StartAttack();
            yield return HostGuestRig.WaitUntil(() => seen.IsWarning, "the attack to reach the Guest");

            Fight.RequestRestart();

            yield return HostGuestRig.WaitUntil(
                () => restarts == 1 && health.Health == CombatSettings.Current.dummyHealth
                    && !dummy.IsWarning && !seen.IsWarning && !dummy.IsStriking && !seen.IsStriking,
                "the dummy to be as new on both screens");
            yield return EveryoneIsBack();
            guest.ReportBeingHit(seen, attack);
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(5, guestOnHost.Health);
        }

        /// <summary>Presses everything on every step up to the last one in the dark, and nothing after it.</summary>
        private sealed class Masher : ILanternInput
        {
            public int Presses;
            private readonly GhostView view;

            public Masher(GhostView view) => this.view = view;

            public MovementInput Read()
            {
                if (!view.IsFadingOut)
                    return default;

                Presses++;
                return new MovementInput
                {
                    Move = 1f, JumpHeld = true, JumpPressed = true, DashPressed = true, AttackPressed = true
                };
            }
        }

        private IEnumerator ConnectAndCount(bool badConnection = false)
        {
            restarts = 0;
            yield return Connect(badConnection);
            Fight.Restarted += () => restarts++;
        }

        /// <summary>Well away from the start places, on both screens.</summary>
        private IEnumerator StandAway()
        {
            Place(host, HostAway);
            Place(guest, GuestAway);
            yield return HostGuestRig.WaitUntil(
                () => Mathf.Abs(hostOnGuest.transform.position.x - HostAway.x) < 0.1f
                    && Mathf.Abs(guestOnHost.transform.position.x - GuestAway.x) < 0.1f,
                "both screens to show them there");
        }

        /// <summary>
        /// Both run away from the start places, as in a real game. Placing them would leave the friend's copy
        /// holding old news from the network.
        /// </summary>
        private IEnumerator RunApart()
        {
            hostInput.Move = -1f;
            guestInput.Move = 1f;
            yield return new WaitForSeconds(1f);
            hostInput.Move = guestInput.Move = 0f;
            yield return new WaitForSeconds(1f);
            Assert.Greater(guestOnHost.transform.position.x - hostOnGuest.transform.position.x, 12f, "Far apart.");
        }

        private static void Note(List<float> positions, LanternVitals seen)
        {
            float x = seen.transform.position.x;
            if (positions.Count == 0 || Mathf.Abs(positions[positions.Count - 1] - x) > 0.01f)
                positions.Add(x);
        }

        private static void AssertOnlyTheEnds(List<float> positions, float from, float to) => Assert.IsTrue(
            positions.All(x => Mathf.Abs(x - from) < 0.5f || Mathf.Abs(x - to) < 0.5f),
            $"Between {from} and {to} the friend saw: {string.Join(", ", positions)}");
    }
}
