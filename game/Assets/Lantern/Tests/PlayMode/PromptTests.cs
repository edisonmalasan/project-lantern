using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>Each line of help: when it comes, that it goes for good once done, and which buttons it names.</summary>
    public sealed class PromptTests : BellTestBase
    {
        private ScriptedTether guestThread, hostThread;
        private GameObject hook;

        [TearDown]
        public void RemoveHook() => Object.Destroy(hook);

        [UnityTest]
        public IEnumerator JumpThenDashEachGoOncePressed()
        {
            yield return Begin();
            Assert.AreEqual("[Space] Jump", Says(guest));

            guestInput.PressJump();
            yield return Steps(2);
            guestInput.JumpHeld = false;
            Assert.AreEqual("[Shift] Dash", Says(guest));

            guestInput.PressDash();
            yield return Steps(2);
            Assert.AreEqual("", Says(guest));
            Assert.AreEqual("[Space] Jump", Says(host), "Each player learns for themselves.");
        }

        [UnityTest]
        public IEnumerator SwingStaysALittleWhenTheAimSlipsAndGoesAfterARealSwing()
        {
            yield return Begin();
            hook = new GameObject("Hook");
            hook.transform.position = GuestStart + new Vector2(0f, 4f);
            hook.AddComponent<TetherTarget>().Number = 100;
            guestThread.Aim = Vector2.up;
            yield return Steps(2);
            Assert.AreEqual("[Right mouse] Hold to swing", Says(guest));

            guestThread.Aim = Vector2.down;
            yield return Steps(3);
            Assert.AreEqual("[Right mouse] Hold to swing", Says(guest), "No flicker.");
            yield return new WaitForSeconds(1.3f);
            Assert.AreEqual("[Space] Jump", Says(guest));

            guestThread.Aim = Vector2.up;
            yield return Steps(2);
            guestThread.Press();
            yield return Steps(5);
            Assert.IsTrue(guest.GetComponent<LanternTether>().IsAttached);
            guestThread.LetGo();
            yield return Steps(3);
            Assert.AreEqual("[Right mouse] Hold to swing", Says(guest), "A quick press was only a try.");

            guestThread.Press();
            yield return new WaitForSeconds(0.7f);
            Assert.AreEqual("[Space] Jump", Says(guest));
            guestThread.LetGo();
            yield return Steps(3);
            Assert.IsTrue(Prompts(guest).IsDone(Prompt.Swing));
        }

        [UnityTest]
        public IEnumerator HealComesWithEnoughLightAndGoesAfterTheFirstHeal()
        {
            yield return Begin();
            Assert.IsTrue(guestOnHost.Hurt(1));
            guestOnHost.AddLight(2);
            yield return HostGuestRig.WaitUntil(() => guest.Health == 4 && guest.Light == 2, "the hit");
            Assert.AreEqual("[Space] Jump", Says(guest), "Not enough Light yet.");
            guestOnHost.AddLight(1);
            yield return HostGuestRig.WaitUntil(() => guest.Light == 3, "the Light");
            Assert.AreEqual("[F] Hold to heal", Says(guest));

            guestInput.HealHeld = true;
            yield return HostGuestRig.WaitUntil(() => guest.Health == 5, "the heal");
            yield return null;
            Says(guest);
            guestInput.HealHeld = false;
            Assert.IsTrue(Prompts(guest).IsDone(Prompt.Heal));

            yield return new WaitForSeconds(1f);
            Assert.IsTrue(guestOnHost.Hurt(1));
            guestOnHost.AddLight(3);
            yield return HostGuestRig.WaitUntil(() => guest.Health == 4 && guest.Light == 3, "another hit");
            Assert.AreEqual("[Space] Jump", Says(guest), "Never again.");
        }

        [UnityTest]
        public IEnumerator AGhostIsToldToShoveAndTheFriendToStandClose()
        {
            yield return Begin();
            Assert.IsTrue(guestOnHost.Hurt(99));
            yield return HostGuestRig.WaitUntil(
                () => Ghost(guest).IsGhost && Ghost(guestOnHost).IsGhost, "the Ghost on both screens");
            Assert.AreEqual("[Left mouse] Attack to shove", Says(guest));
            Assert.AreEqual("Stand close to revive your friend", Says(host));

            guestInput.PressAttack();
            yield return Steps(2);
            Assert.AreEqual("", Says(guest), "A Ghost cannot jump or dash, so nothing takes its place.");

            Place(host, (Vector2)guest.transform.position + Vector2.left);
            yield return HostGuestRig.WaitUntil(() => !guestOnHost.IsFallen, "the revival", 6f);
            yield return null;
            Assert.AreEqual("[Space] Jump", Says(host));
            Assert.IsTrue(Prompts(host).IsDone(Prompt.Revive));
        }

        [UnityTest]
        public IEnumerator AFriendWhoLeavesHalfRevivedHasNotTaughtHowToRevive()
        {
            yield return Begin();
            Assert.IsTrue(guestOnHost.Hurt(99));
            yield return HostGuestRig.WaitUntil(() => Ghost(guestOnHost).IsGhost, "the Ghost");
            Place(host, (Vector2)guest.transform.position + Vector2.left);
            yield return HostGuestRig.WaitUntil(() => Ghost(guestOnHost).ReviveProgress > 0.6f, "half a revival");

            rig.Guest.ClientManager.StopConnection();
            yield return HostGuestRig.WaitUntil(
                () => HostGuestRig.SpiritsSeenBy(rig.Host).Length == 1, "the Guest to be gone");
            yield return Steps(5);
            Assert.IsFalse(Prompts(host).IsDone(Prompt.Revive));
        }

        [UnityTest]
        public IEnumerator FreeingAFriendGoesOnceTheThreadHasDoneItAndNotTheBlade([Values] bool byThread)
        {
            settings.snareWarningSeconds = 0.3f;
            settings.restSeconds = 100f;
            yield return EnterArena(badConnection: true);
            TakeOver();
            yield return StartFight();
            Place(guest, new Vector2(2f, 0f));
            Place(host, new Vector2(-2f, 0f));
            yield return new WaitForSeconds(0.5f);

            Assert.Greater(bell.ForceAttack(BellMove.Snare, guestOnHost), 0);
            yield return HostGuestRig.WaitUntil(
                () => bell.Snared != null && bellOnGuest.Snared != null, "the Snare to catch");
            yield return Steps(5);
            Assert.AreEqual("[Right mouse] Tap to free your friend", Says(host));
            StringAssert.DoesNotContain("free", Says(guest), "The one held cannot do it.");

            if (byThread)
            {
                hostThread.Aim = (guestOnHost.transform.position - host.transform.position).normalized;
                hostThread.Press();
                yield return Steps(3);
                hostThread.LetGo();
            }
            else
            {
                Assert.IsTrue(bell.Snare.TakeHit(settings.snareHits, host.GetComponent<LanternBlade>()));
            }
            yield return HostGuestRig.WaitUntil(() => bell.Snared == null, "the Snare to end", 3f);
            yield return null;

            StringAssert.DoesNotContain("free", Says(host));
            Assert.AreEqual(byThread, Prompts(host).IsDone(Prompt.FreeFriend));
        }

        [UnityTest]
        public IEnumerator SomeoneCaughtIsNotToldToDoWhatTheyCannot()
        {
            settings.snareWarningSeconds = 0.3f;
            settings.restSeconds = 100f;
            yield return EnterArena(badConnection: true);
            TakeOver();
            yield return StartFight();
            yield return Steps(2);
            Assert.AreEqual("[Space] Jump", Says(guest));
            Assert.Greater(bell.ForceAttack(BellMove.Snare, guestOnHost), 0);
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Snared != null, "the Snare to catch");
            yield return Steps(2);
            Assert.AreEqual("", Says(guest));

            Assert.IsTrue(bell.Snare.TakeHit(settings.snareHits, host.GetComponent<LanternBlade>()));
            yield return HostGuestRig.WaitUntil(() => bellOnGuest.Snared == null, "the Snare to end", 3f);
            yield return Steps(2);
            Assert.AreEqual("[Space] Jump", Says(guest));
        }

        [UnityTest]
        public IEnumerator TheOpenWeakPointIsPointedOutUntilItHasBeenHeld()
        {
            // No waves, nothing that hurts, and time to look.
            settings.waveSize = new Vector2(0f, -1f);
            settings.slamDamage = 0;
            settings.slamStuckSeconds = 6f;
            settings.restSeconds = 100f;
            yield return EnterArena();
            TakeOver();
            yield return StartFight();
            yield return BreakClapper();
            Place(host, new Vector2(-2f, 0f));
            Place(guest, new Vector2(-5f, 0f));
            yield return new WaitForSeconds(0.5f);
            yield return Attack(BellMove.Slam, guestOnHost);
            Place(guest, new Vector2(9f, 0f));

            yield return HostGuestRig.WaitUntil(() => bell.CanPullWeakPoint, "the Bell to be stuck");
            Assert.AreEqual("[Right mouse] Hold to keep it open", Says(host));

            hostThread.Aim = (bell.WeakPointPosition - (Vector2)host.transform.position).normalized;
            hostThread.Press();
            yield return new WaitForSeconds(0.7f);
            Assert.IsTrue(bell.IsWeakPointOpen);
            StringAssert.DoesNotContain("keep it open", Says(host));
            Assert.IsTrue(Prompts(host).IsDone(Prompt.HoldOpen));
        }

        [UnityTest]
        public IEnumerator UnderTheHangingBellThePlayerIsToldHowToBegin()
        {
            yield return EnterArena();
            TakeOver();
            // Looking down, so that no hook is offered.
            guestThread.Aim = Vector2.down;
            guestInput.PressJump();
            guestInput.PressDash();
            yield return Steps(3);
            guestInput.JumpHeld = false;
            Place(guest, new Vector2(12f, 0f));
            yield return new WaitForSeconds(1.2f);
            Assert.AreEqual("", Says(guest), "Too far away.");

            Place(guest, new Vector2(1f, 0f));
            yield return Steps(2);
            Assert.AreEqual("[W] [Left mouse] Jump, then swing up at the Clapper", Says(guest));

            yield return StartFight();
            yield return null;
            Assert.AreEqual("", Says(guest));
        }

        [UnityTest]
        public IEnumerator TheButtonsAreThoseOfTheDeviceUsedLast()
        {
            InputSettings.BackgroundBehavior background = InputSystem.settings.backgroundBehavior;
            InputSettings.EditorInputBehaviorInPlayMode inEditor = InputSystem.settings.editorInputBehaviorInPlayMode;
            // Tests run without a focused window, which would otherwise swallow all input.
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var gamepad = InputSystem.AddDevice<Gamepad>();
            var playStation = InputSystem.AddDevice<DualShockGamepad>();
            try
            {
                yield return Begin();
                InputSystem.QueueStateEvent(gamepad, new GamepadState(GamepadButton.North));
                yield return null;
                yield return null;
                Assert.AreEqual("[A] Jump", Says(guest));

                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.J));
                yield return null;
                yield return null;
                Assert.AreEqual("[Space] Jump", Says(guest));

                Hud(guest).Device.Use(playStation);
                Assert.AreEqual("[Cross] Jump", Says(guest));
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                InputSystem.RemoveDevice(gamepad);
                InputSystem.RemoveDevice(playStation);
                InputSystem.settings.backgroundBehavior = background;
                InputSystem.settings.editorInputBehaviorInPlayMode = inEditor;
            }
        }

        [Test]
        public void EveryButtonNamedIsReallyBoundToThat()
        {
            InputActionMap controls = InputSystem.actions.FindActionMap("Player", true);
            foreach (Prompt.Key key in Prompt.All.SelectMany(prompt => prompt.Keys))
            {
                string[] bound = controls.FindAction(key.Action, true).bindings
                    .Select(binding => binding.effectivePath).ToArray();
                CollectionAssert.Contains(bound, key.KeyboardPath);
                CollectionAssert.Contains(bound, key.ControllerPath);
            }
            foreach (Prompt prompt in Prompt.All)
                Assert.LessOrEqual(prompt.Words.Split(' ').Length, 7, prompt.Words);
        }

        /// <summary>Both on an empty floor, with no hook or boss.</summary>
        private IEnumerator Begin()
        {
            yield return Connect();
            TakeOver();
        }

        /// <summary>The test holds both threads, and help is for the keyboard whatever is plugged in here.</summary>
        private void TakeOver()
        {
            guest.GetComponent<LanternTether>().InputSource = guestThread = new ScriptedTether();
            host.GetComponent<LanternTether>().InputSource = hostThread = new ScriptedTether();
            Hud(guest).Device.Use(null);
            Hud(host).Device.Use(null);
        }

        private static CombatHud Hud(LanternVitals own) => own.GetComponent<CombatHud>();

        private static PromptChooser Prompts(LanternVitals own) => Hud(own).Prompts;

        private static LanternGhost Ghost(LanternVitals spirit) => spirit.GetComponent<LanternGhost>();

        private static string Says(LanternVitals own)
        {
            Hud(own).Refresh();
            return Hud(own).PromptLine.Says;
        }
    }
}
