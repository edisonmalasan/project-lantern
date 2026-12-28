using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using FishNet.Connection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Lantern.Tests
{
    /// <summary>The real scenes and menus, worked with a pretend keyboard or controller and no mouse.</summary>
    [MenuTests.CleansUpAfterAFailure]
    public sealed class MenuTests
    {
        private static int emptyScenes;
        private string worldFolder;

        private readonly List<GameSession> sessions = new();
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode inEditor;
        private Keyboard keyboard;
        private Gamepad gamepad;
        private ushort port;
        private SteamStandIn steamStandIn;
        private static MenuTests unfinished;

        [SetUp]
        public void PlugInDevices()
        {
            unfinished = this;
            GameOptions.ReadAgain("Test ");
            GameOptions.Erase();
            // Tests run without a focused window, which would otherwise swallow all input.
            background = InputSystem.settings.backgroundBehavior;
            inEditor = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>();
            gamepad = InputSystem.AddDevice<Gamepad>();

            using var socket = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
            port = (ushort)((IPEndPoint)socket.Client.LocalEndPoint).Port;
        }

        [UnityTearDown]
        public IEnumerator EndSessionsAndUnloadScenes()
        {
            for (int i = sessions.Count - 1; i >= 0; i--)
            {
                GameSession session = sessions[i];
                session.Leave();
                yield return Until(() => session.State == SessionState.Idle, "the session to end");
                Object.Destroy(session.gameObject);
            }

            sessions.Clear();
            if (worldFolder != null && System.IO.Directory.Exists(worldFolder))
                System.IO.Directory.Delete(worldFolder, true);
            worldFolder = null;
            if (steamStandIn != null)
                Object.Destroy(steamStandIn.Service.gameObject);
            steamStandIn = null;
            yield return UnloadScenes();
            PutBack();
            unfinished = null;
        }

        /// <summary>Leaves an empty scene, so that nothing of a menu or of the arena stays for the next test.</summary>
        private static IEnumerator UnloadScenes()
        {
            Scene empty = SceneManager.CreateScene($"Empty {emptyScenes++}");
            SceneManager.SetActiveScene(empty);
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene != empty && (scene.name == GameSession.StartScene || scene.name == GameSession.GameScene
                    || scene.name == GameSession.WorldScene))
                    yield return SceneManager.UnloadSceneAsync(scene);
            }
        }

        /// <summary>
        /// Unity stops the clean-up above when an error comes during it. What then stays would go on making errors, and
        /// those fail the next test before its SetUp has even begun. So this comes straight after the test that failed.
        /// </summary>
        [System.AttributeUsage(System.AttributeTargets.Class)]
        private sealed class CleansUpAfterAFailureAttribute : NUnitAttribute, IOuterUnityTestAction
        {
            public IEnumerator BeforeTest(ITest test)
            {
                yield break;
            }

            public IEnumerator AfterTest(ITest test)
            {
                if (unfinished == null)
                    yield break;
                unfinished.RemoveWhatAFailedTestLeft();
                unfinished = null;
                IEnumerator unloading = UnloadScenes();
                while (unloading.MoveNext())
                    yield return unloading.Current;
            }
        }

        private void RemoveWhatAFailedTestLeft()
        {
            foreach (GameSession session in Object.FindObjectsByType<GameSession>())
            {
                if (session.Network != null)
                {
                    session.Network.ClientManager.StopConnection();
                    session.Network.ServerManager.StopConnection(true);
                }
                Object.DestroyImmediate(session.gameObject);
            }
            foreach (LanternSpirit spirit in Object.FindObjectsByType<LanternSpirit>())
                Object.DestroyImmediate(spirit.gameObject);
            if (steamStandIn != null && steamStandIn.Service != null)
                Object.DestroyImmediate(steamStandIn.Service.gameObject);
            sessions.Clear();
            steamStandIn = null;
            PutBack();
        }

        private void PutBack()
        {
            GameOptions.Erase();
            GameOptions.ReadAgain("");
            StartScreen.CloseGame = Application.Quit;
            InputSystem.RemoveDevice(keyboard);
            InputSystem.RemoveDevice(gamepad);
            InputSystem.settings.backgroundBehavior = background;
            InputSystem.settings.editorInputBehaviorInPlayMode = inEditor;
        }

        [UnityTest]
        public IEnumerator CancellingBeforeTheOwnerBindsCannotTimeOutPastAFailedSave()
        {
            var host = NewSession(changesScenes: true);
            host.WorldFolder = worldFolder = System.IO.Path.Combine(Application.temporaryCachePath,
                "LanternTests", System.Guid.NewGuid().ToString("N"));
            yield return OpenStartScreen();
            host.PlayWorld();
            // FishNet and the startup deadline keep running. Hold the Update that binds the owner.
            host.enabled = false;
            string obstacle = null;
            try
            {
                yield return Until(() => host.World?.Session?.Host != null, "the Host to open the files");
                // Finish the initial background write before blocking its temporary path.
                yield return Until(() =>
                {
                    var time = host.Network.TimeManager;
                    host.World.Session.Step(time.TicksToTime(time.Tick), System.DateTime.UtcNow);
                    return !host.World.Session.IsSaving;
                }, "the first World save");
                Assert.AreEqual(SessionState.Starting, host.State);
                yield return Focused(UiText.Cancel);
                var cancel = EventSystem.current.currentSelectedGameObject.GetComponent<RectTransform>();
                Vector3 position = cancel.position;
                obstacle = System.IO.Path.Combine(worldFolder, host.World.Session.Saved.Id.ToString("N") + ".world.new");
                System.IO.Directory.CreateDirectory(obstacle);
                yield return Press(Key.Enter);
                yield return Focused(UiText.SaveAndLeave);
                Assert.IsTrue(OnScreen(UiText.RetrySave));
                Assert.Less(Vector3.Distance(position, EventSystem.current.currentSelectedGameObject.transform.position), 0.1f);
                yield return new WaitForSecondsRealtime(GameSession.GiveUpSeconds + 0.1f);
                Assert.AreEqual(SessionState.Starting, host.State);
                Assert.IsTrue(host.RetrySave);
                Assert.IsTrue(OnScreen(UiText.RetrySave));
                yield return Press(Key.DownArrow);
                yield return Focused(UiText.LeaveAnyway);
                var discard = EventSystem.current.currentSelectedGameObject.GetComponent<RectTransform>();
                Assert.IsFalse(RectTransformUtility.RectangleContainsScreenPoint(discard, position));
                Assert.IsFalse(host.OnWantsToQuit());
                yield return Focused(UiText.SaveAndLeave);
                System.IO.Directory.Delete(obstacle);
                yield return Press(Key.Enter);
            }
            finally
            {
                if (obstacle != null && System.IO.Directory.Exists(obstacle))
                    System.IO.Directory.Delete(obstacle);
                host.enabled = true;
            }
            yield return OnTheStartScreen(host);
            Assert.AreEqual(SessionEnd.Left, host.LastEnd);
        }

        [UnityTest]
        public IEnumerator FailedSavesKeepRetryUnderThePointerEvenWhenClosingFromSettings()
        {
            var host = NewSession(changesScenes: true);
            host.WorldFolder = worldFolder = System.IO.Path.Combine(Application.temporaryCachePath,
                "LanternTests", System.Guid.NewGuid().ToString("N"));
            yield return OpenStartScreen();
            host.PlayWorld();
            yield return Until(() => host.State == SessionState.Playing && !host.World.Session.IsSaving, "World to open");
            yield return Press(Key.Escape);
            yield return Press(Key.UpArrow);
            yield return Focused(UiText.SaveAndLeave);
            var retry = EventSystem.current.currentSelectedGameObject.GetComponent<Button>();
            var corners = retry.transform.Find("Corners");
            Assert.IsTrue(corners.gameObject.activeInHierarchy);
            Assert.AreEqual(8, corners.childCount);
            yield return Press(Key.UpArrow);
            Assert.IsFalse(corners.gameObject.activeInHierarchy);
            yield return Press(Key.UpArrow);
            yield return Press(Key.Enter);
            yield return Focused("Back");
            Assert.IsTrue(OnScreen("Left stick"));
            Assert.IsTrue(OnScreen("Right trigger (RT)"));
            Assert.IsFalse(OnScreen("Left stick or D-pad"));
            yield return Press(Key.Escape);
            yield return Press(Key.DownArrow);
            yield return Press(Key.DownArrow);
            yield return Focused(UiText.SaveAndLeave);
            var row = (RectTransform)retry.transform;
            var position = row.anchoredPosition;
            string obstacle = System.IO.Path.Combine(worldFolder, host.World.Session.Saved.Id.ToString("N") + ".world.new");
            System.IO.Directory.CreateDirectory(obstacle);
            try
            {
                yield return Press(Key.Enter);
                yield return Focused(UiText.SaveAndLeave);
                Assert.AreEqual(position, row.anchoredPosition);
                var unsafeChoice = retry.navigation.selectOnDown;
                Assert.AreEqual(UiText.LeaveAnyway, unsafeChoice.name);
                Assert.GreaterOrEqual(row.position.y - unsafeChoice.transform.position.y,
                    row.rect.height * row.lossyScale.y);
                yield return Press(Key.UpArrow);
                yield return Press(Key.Enter);
                yield return Focused("Music");
                Assert.IsFalse(host.OnWantsToQuit());
                yield return Focused(UiText.SaveAndLeave);
                Assert.IsTrue(OnScreen(UiText.RetrySave));
                Assert.AreEqual(SessionState.Playing, host.State);
            }
            finally { System.IO.Directory.Delete(obstacle); }
            host.World.Session.Save();
            yield return Until(() => !host.RetrySave, "successful save to remove unsafe choice");
            Assert.AreEqual("", host.Notice);
            Assert.IsNull(GameObject.Find(UiText.LeaveAnyway));
            Assert.AreEqual(UiText.Resume, retry.navigation.selectOnDown.name);
            yield return Press(Key.Enter);
            yield return OnTheStartScreen(host);
        }

        [UnityTest]
        public IEnumerator KeyboardAloneCanPlayPauseResumeAndLeave()
        {
            GameSession session = NewSession(changesScenes: true);
            yield return SceneManager.LoadSceneAsync(GameSession.StartScene);
            yield return Focused("Play");

            yield return Press(Key.Enter);
            yield return InTheGame(session, spirits: 1);

            var hud = Object.FindAnyObjectByType<CombatHud>();
            var bar = Object.FindAnyObjectByType<BellLook>();
            Assert.IsTrue(hud.IsShown && bar.IsTextShown);
            yield return Press(Key.Escape);
            yield return Focused("Resume");
            Assert.IsFalse(hud.IsShown || bar.IsTextShown, "Nothing is drawn over the pause menu.");
            Assert.AreEqual(1f, Time.timeScale, "The pause menu must not stop the game.");
            Assert.IsFalse(InputSystem.actions.FindActionMap("Player").enabled, "Own controls should stop.");

            yield return Press(Key.Enter);
            Assert.IsFalse(Object.FindAnyObjectByType<PauseMenu>().IsOpen);
            Assert.IsTrue(InputSystem.actions.FindActionMap("Player").enabled);
            Assert.IsTrue(hud.IsShown && bar.IsTextShown);

            // This session cannot use Steam, so there is no Invite.
            yield return Press(Key.Escape);
            yield return Focused("Resume");
            Assert.IsNull(GameObject.Find(UiText.Invite));
            yield return Press(Key.UpArrow);
            yield return Focused("Leave");
            yield return Press(Key.Enter);
            yield return OnTheStartScreen(session);
            Assert.AreEqual(SessionEnd.Left, session.LastEnd);

            // And again, without restarting.
            yield return Focused("Play");
            yield return Press(Key.Enter);
            yield return InTheGame(session, spirits: 1);
        }

        [UnityTest]
        public IEnumerator KeyboardAndControllerCanQuitFromTheStartScreen()
        {
            int quits = 0;
            StartScreen.CloseGame = () => quits++;
            NewSession(changesScenes: true);
            yield return SceneManager.LoadSceneAsync(GameSession.StartScene);
            yield return Focused("Play");

            yield return Press(Key.UpArrow);
            yield return Focused("Quit");
            yield return Press(Key.Enter);
            Assert.AreEqual(1, quits);

            yield return Press(GamepadButton.DpadDown);
            yield return Focused("Play");
            yield return Press(GamepadButton.DpadUp);
            yield return Focused("Quit");
            yield return Press(GamepadButton.South);
            Assert.AreEqual(2, quits);
        }

        [UnityTest]
        public IEnumerator ARejectedAddressIsKeptAndSelectedForRepair()
        {
            var session = NewSession(changesScenes: true);
            yield return OpenStartScreen();
            var field = Object.FindAnyObjectByType<InputField>();
            field.text = "bad address!";
            GameObject.Find(UiText.Join).GetComponent<Button>().onClick.Invoke();
            yield return Until(() => session.LastEnd == SessionEnd.BadAddress, "input to be rejected");
            yield return Focused("Address field");
            Assert.AreEqual("bad address!", field.text);
            Assert.IsTrue(OnScreen("This address does not work.\nCheck how it is written."));
        }

        [UnityTest]
        public IEnumerator ControllerAloneCanPlayPauseAndLeaveAndJoin()
        {
            GameSession session = NewSession(changesScenes: true);
            yield return SceneManager.LoadSceneAsync(GameSession.StartScene);
            yield return Focused("Play");

            yield return Press(GamepadButton.South);
            yield return InTheGame(session, spirits: 1);

            yield return Press(GamepadButton.Start);
            yield return Focused("Resume");
            yield return Press(GamepadButton.East);
            Assert.IsFalse(Object.FindAnyObjectByType<PauseMenu>().IsOpen);

            yield return Press(GamepadButton.Start);
            yield return Press(GamepadButton.DpadUp);
            yield return Focused("Leave");
            yield return Press(GamepadButton.South);
            yield return OnTheStartScreen(session);

            // Join with nobody there, then give up with B.
            yield return Focused("Play");
            yield return Press(GamepadButton.DpadDown);
            yield return Focused("Address field");
            yield return Press(GamepadButton.DpadDown);
            yield return Focused("Join a friend");
            yield return Press(GamepadButton.South);
            Assert.AreEqual(SessionState.Joining, session.State);
            yield return Focused("Cancel");
            Assert.IsTrue(OnScreen(UiText.Joining));

            yield return Press(GamepadButton.East);
            yield return Until(() => session.State == SessionState.Idle, "joining to be cancelled");
            yield return Focused("Play");
        }

        [UnityTest]
        public IEnumerator AGuestGoesToTheGameAndIsSentBackWithAMessageWhenTheHostLeaves()
        {
            GameSession host = NewSession(changesScenes: false);
            yield return HostWhoseSpiritOutlastsSceneChanges(host);
            GameSession guest = NewSession(changesScenes: true);
            yield return SceneManager.LoadSceneAsync(GameSession.StartScene);
            yield return Focused("Play");

            yield return Press(Key.DownArrow);
            yield return Press(Key.DownArrow);
            yield return Focused("Join a friend");
            yield return Press(Key.Enter);
            yield return InTheGame(guest, spirits: 2);

            // A Guest has no Invite button.
            yield return Press(Key.Escape);
            yield return Focused("Resume");
            Assert.IsNull(GameObject.Find(UiText.Invite));
            yield return Press(Key.UpArrow);
            yield return Focused("Leave");

            host.Leave();
            yield return OnTheStartScreen(guest);
            Assert.IsTrue(OnScreen("The Host left the game."));
            yield return Focused("Play");
        }

        [UnityTest]
        public IEnumerator ControllerAloneCanReadTheControlsAndChangeSettingsWhilePaused()
        {
            GameSession session = NewSession(changesScenes: true);
            yield return SceneManager.LoadSceneAsync(GameSession.GameScene);
            yield return InTheGame(session, spirits: 1);
            var pause = Object.FindAnyObjectByType<PauseMenu>();
            yield return Press(GamepadButton.Start);
            yield return Press(GamepadButton.DpadDown);
            yield return Focused("Controls");

            yield return Press(GamepadButton.South);
            yield return Focused("Back");
            foreach (string cell in ControlsList.Rows().SelectMany(row => row))
                Assert.IsTrue(OnScreen(cell), cell);
            Assert.IsFalse(OnScreen(UiText.PauseHint), "The page takes the menu's place.");
            Assert.IsTrue(pause.IsOpen && PauseMenu.IsCovering);
            yield return Press(GamepadButton.East);
            yield return Focused("Controls");
            Assert.IsTrue(pause.IsOpen, "B goes back one step only.");

            yield return Press(GamepadButton.DpadDown);
            yield return Focused("Settings");
            yield return Press(GamepadButton.South);
            yield return Focused("Music");
            yield return Press(GamepadButton.DpadLeft);
            Assert.AreEqual(7, GameOptions.MusicLevel);
            Assert.IsTrue(OnScreen("Music    <  7  >"));
            yield return Press(GamepadButton.DpadDown);
            yield return Focused("Effects");
            for (int i = 0; i < 3; i++)
                yield return Press(GamepadButton.DpadRight);
            Assert.AreEqual(10, GameOptions.EffectsLevel, "no louder than the loudest");
            yield return Press(GamepadButton.DpadDown);
            yield return Focused("Camera shake");
            yield return Press(GamepadButton.DpadRight);
            Assert.IsFalse(GameOptions.CameraShake);
            Assert.IsTrue(OnScreen("Camera shake    <  Off  >"));
            yield return Press(GamepadButton.South);
            Assert.IsTrue(GameOptions.CameraShake, "A flips it too.");

            yield return Press(GamepadButton.DpadDown);
            yield return Focused("Back");
            yield return Press(GamepadButton.South);
            yield return Focused("Settings");
            Assert.IsFalse(InputSystem.actions.FindActionMap("Player").enabled, "Still paused.");
            yield return Press(GamepadButton.East);
            Assert.IsFalse(pause.IsOpen || PauseMenu.IsCovering);
            Assert.IsTrue(InputSystem.actions.FindActionMap("Player").enabled);
        }

        // Written, not run.
        [UnityTest]
        public IEnumerator ThePauseMenuIsInFrontOfTheFadeAfterALossAndTheRoomStaysBlackBehindIt()
        {
            GameSession session = NewSession(changesScenes: true);
            yield return SceneManager.LoadSceneAsync(GameSession.GameScene);
            yield return InTheGame(session, spirits: 1);
            LanternSpirit own = HostGuestRig.SpiritsSeenBy(session.Network).Single();
            var vitals = own.GetComponent<LanternVitals>();
            var fade = own.GetComponent<GhostView>();
            yield return Until(() => vitals.Health > 0, "the Lantern Spirit to be ready");
            yield return Press(Key.Escape);
            yield return Focused("Resume");

            Assert.IsTrue(vitals.Hurt(99));
            yield return Until(() => fade.Black >= 1f, "the screen to be black");
            Canvas[] layers = Object.FindObjectsByType<Canvas>();
            Canvas black = layers.Single(layer => layer.name == "Fade to black");
            Canvas menu = layers.Single(layer => layer.name == "Pause menu");
            var curtain = black.GetComponent<Image>();
            Assert.IsTrue(curtain.enabled, "Opening the menu does not show the room early.");
            Assert.AreEqual(Color.black, curtain.color);
            Assert.Greater(menu.sortingOrder, black.sortingOrder, "The menu can be read.");
            foreach (Canvas layer in layers.Where(layer => layer.isRootCanvas && layer != black && layer != menu))
                Assert.Less(layer.sortingOrder, black.sortingOrder, $"{layer.name} is under the black.");

            yield return Until(() => fade.Black <= 0f && !vitals.IsFallen, "the fight to start again");
            Assert.IsFalse(curtain.enabled);
        }

        [UnityTest]
        public IEnumerator EveryMenuFitsInAWindowOfAnyShape()
        {
            GameSession session = NewSession(changesScenes: true);
            yield return OpenStartScreen();
            AssertMenusFit(count: 2);
            session.Play();
            yield return InTheGame(session, spirits: 1);
            Assert.IsNull(GameObject.Find("Joining menu"), "Cancel disappears when play begins");
            AssertMenusFit(count: 4); // The persistent, inactive joining menu plus the three game menus.
        }

        /// <summary>Each fits the size it was made for, and the whole of that size is always in the window.</summary>
        private static void AssertMenusFit(int count)
        {
            CanvasScaler[] menus = Object.FindObjectsByType<CanvasScaler>(FindObjectsInactive.Include)
                .Where(scaler => scaler.transform.Find("Column") != null).ToArray();
            Assert.AreEqual(count, menus.Length);
            foreach (CanvasScaler menu in menus)
            {
                Assert.AreEqual(CanvasScaler.ScaleMode.ScaleWithScreenSize, menu.uiScaleMode, menu.name);
                Assert.AreEqual(CanvasScaler.ScreenMatchMode.Expand, menu.screenMatchMode, menu.name);
                var column = menu.transform.Find("Column").GetComponent<VerticalLayoutGroup>();
                float height = column.spacing * (column.transform.childCount - 1);
                foreach (RectTransform part in column.transform)
                {
                    height += part.sizeDelta.y;
                    Assert.LessOrEqual(part.sizeDelta.x, menu.referenceResolution.x, $"{menu.name}: {part.name}");
                }
                Assert.LessOrEqual(height, menu.referenceResolution.y, menu.name);
            }
        }

        [UnityTest]
        public IEnumerator ClickingTheLeftOrRightHalfOfASettingChangesIt()
        {
            NewSession(changesScenes: true);
            yield return OpenStartScreen();
            yield return Press(Key.UpArrow);
            yield return Press(Key.UpArrow);
            yield return Focused("Settings");
            yield return Press(Key.Enter);
            yield return Focused("Music");

            Click("Music", 0.25f);
            Assert.AreEqual(7, GameOptions.MusicLevel, "the left half turns it down");
            Assert.IsTrue(OnScreen("Music    <  7  >"));
            Click("Music", 0.75f);
            Click("Music", 0.75f);
            Assert.AreEqual(9, GameOptions.MusicLevel, "the right half turns it up");
            Assert.IsTrue(OnScreen("Music    <  9  >"));
            Click("Music", 0.25f, PointerEventData.InputButton.Right);
            Assert.AreEqual(9, GameOptions.MusicLevel, "only the left mouse button counts");
            Assert.AreEqual(8, GameOptions.EffectsLevel, "a click changes only its own setting");

            Click("Camera shake", 0.25f);
            Assert.IsFalse(GameOptions.CameraShake);
            Click("Camera shake", 0.75f);
            Assert.IsTrue(GameOptions.CameraShake);
        }

        /// <summary>A click on a control. across is how far along it, from 0 at its left end to 1 at its right.</summary>
        private static void Click(string control, float across,
            PointerEventData.InputButton button = PointerEventData.InputButton.Left)
        {
            GameObject target = Object.FindObjectsByType<MenuOption>().Single(option => option.name == control).gameObject;
            var rect = (RectTransform)target.transform;
            var place = new Vector2(Mathf.Lerp(rect.rect.xMin, rect.rect.xMax, across), rect.rect.center.y);
            // The menus lie flat on the screen, so a place in the world is also a place on the screen.
            var click = new PointerEventData(EventSystem.current) { button = button, position = rect.TransformPoint(place) };
            Assert.IsTrue(ExecuteEvents.Execute(target, click, ExecuteEvents.pointerClickHandler), $"{control} takes clicks");
        }

        [UnityTest]
        public IEnumerator SettingsOpenFromTheStartScreenAndAnInvitationClosesThem()
        {
            SteamStandIn steam = steamStandIn = new SteamStandIn(myId: 222);
            GameSession session = NewSession(changesScenes: true, steam.Setup);
            yield return OpenStartScreen();
            yield return Press(Key.UpArrow);
            yield return Press(Key.UpArrow);
            yield return Focused("Settings");
            yield return Press(Key.Enter);
            yield return Focused("Music");
            yield return Press(Key.RightArrow);
            Assert.AreEqual(9, GameOptions.MusicLevel);
            yield return Press(Key.Escape);
            yield return Focused("Settings");

            yield return Press(Key.Enter);
            yield return Focused("Music");
            steam.Lobbies.AddFriendsLobby(2, Lantern.Steam.SteamLobby.MarkerValue, 111);
            steam.Lobbies.Accept(2);
            steam.Lobbies.FinishJoin(true);
            Assert.AreEqual(SessionState.Joining, session.State);
            yield return Focused("Cancel");
            Assert.IsTrue(OnScreen(UiText.Joining));
        }

        [UnityTest]
        public IEnumerator AHostWithSteamCanInviteFromThePauseMenu()
        {
            SteamStandIn steam = steamStandIn = new SteamStandIn();
            GameSession session = NewSession(changesScenes: true, steam.Setup);
            yield return SceneManager.LoadSceneAsync(GameSession.GameScene);
            yield return InTheGame(session, spirits: 1);

            yield return Press(Key.Escape);
            yield return Press(Key.DownArrow);
            yield return Focused("Invite a friend");
            yield return Press(Key.Enter);
            Assert.IsTrue(OnScreen(UiText.StillOpeningRoom));
            steam.Lobbies.FinishCreate(5);
            yield return Press(Key.Enter);
            Assert.AreEqual(5ul, steam.Lobbies.InvitedInto);
        }

        [UnityTest]
        public IEnumerator AFriendsInvitationCanBeAcceptedAtTheStartScreen()
        {
            SteamStandIn steam = steamStandIn = new SteamStandIn(myId: 222);
            GameSession session = NewSession(changesScenes: true, steam.Setup);
            yield return SceneManager.LoadSceneAsync(GameSession.StartScene);
            yield return Focused("Play");
            steam.Lobbies.AddFriendsLobby(2, Lantern.Steam.SteamLobby.MarkerValue, 111);

            steam.Lobbies.Accept(2);
            steam.Lobbies.FinishJoin(false);
            Assert.IsTrue(OnScreen(Lantern.Steam.SteamLobby.JoinFailedMessage));

            steam.Lobbies.Accept(2);
            steam.Lobbies.FinishJoin(true);
            Assert.AreEqual(SessionState.Joining, session.State);
            Assert.IsTrue(OnScreen(UiText.Joining));

            yield return Press(Key.Escape);
            yield return Until(() => session.State == SessionState.Idle, "joining to be cancelled");
            CollectionAssert.AreEqual(new ulong[] { 2 }, steam.Lobbies.Left);
        }

        [UnityTest]
        public IEnumerator CancellingWhileTheGameSceneLoadsStaysOnTheStartScreen()
        {
            GameSession session = NewSession(changesScenes: true);
            yield return OpenStartScreen();

            session.Play();
            Assert.IsTrue(Loading(GameSession.GameScene), "The game scene should still be loading.");
            var cancel = GameObject.Find(UiText.Cancel).GetComponent<Button>();
            Assert.AreSame(session.transform, cancel.transform.root);
            Assert.AreSame(cancel, cancel.navigation.selectOnDown);
            cancel.onClick.Invoke();

            yield return StaysOnTheStartScreen(session, SessionEnd.Left);
        }

        [UnityTest]
        public IEnumerator CancellingAJoinWhileTheGameSceneLoadsStaysOnTheStartScreen()
        {
            GameSession host = NewSession(changesScenes: false);
            yield return HostWhoseSpiritOutlastsSceneChanges(host);
            GameSession guest = NewSession(changesScenes: true);
            yield return OpenStartScreen();

            guest.Join(GameSession.DefaultAddress);
            yield return Until(() => Loading(GameSession.GameScene), "the Guest to start loading the game");
            guest.Leave();

            yield return StaysOnTheStartScreen(guest, SessionEnd.Left);
            Assert.AreEqual(SessionState.Playing, host.State);
        }

        [UnityTest]
        public IEnumerator AnInvitationAcceptedWhileTheGameSceneLoadsJoinsThatHost()
        {
            GameSession host = NewSession(changesScenes: false);
            yield return HostWhoseSpiritOutlastsSceneChanges(host);
            SteamStandIn steam = steamStandIn = new SteamStandIn(myId: 222);
            GameSession session = NewSession(changesScenes: true, steam.Setup);
            yield return OpenStartScreen();

            session.Play();
            Assert.IsTrue(Loading(GameSession.GameScene), "The game scene should still be loading.");
            steam.Lobbies.AddFriendsLobby(2, Lantern.Steam.SteamLobby.MarkerValue, 111);
            steam.Lobbies.Accept(2);
            steam.Lobbies.FinishJoin(true);

            yield return InTheGame(session, spirits: 2);
            Assert.IsFalse(session.IsHost);
            Assert.AreEqual(111ul, session.HostSteamId);
            CollectionAssert.AreEqual(new ulong[] { 111 }, steam.ConnectedTo);
        }

        [UnityTest]
        public IEnumerator OpeningTheGameSceneDirectlyStartsASoloGame()
        {
            GameSession session = NewSession(changesScenes: true);

            yield return SceneManager.LoadSceneAsync(GameSession.GameScene);

            yield return InTheGame(session, spirits: 1);
        }

        [UnityTest]
        public IEnumerator PausingStopsOwnControlsAndTheyWorkAgainInEveryGame()
        {
            GameSession session = NewSession(changesScenes: true);
            yield return SceneManager.LoadSceneAsync(GameSession.GameScene);
            yield return InTheGame(session, spirits: 1);
            AssertTheGameSceneIsWhole();
            LanternSpirit own = null;
            yield return Standing(session, spirit => own = spirit);
            yield return Hold(own, moves: true, Key.D);

            yield return Press(Key.Escape);
            yield return Focused("Resume");
            yield return Steps(20);
            yield return Hold(own, moves: false, Key.D, Key.LeftShift);

            // A Lantern Spirit that appears while the menu is open stays still too.
            NetworkConnection owner = own.Owner;
            session.Network.ServerManager.Despawn(own.gameObject);
            yield return Until(() => HostGuestRig.SpiritsSeenBy(session.Network).Length == 0, "the despawn");
            GameObject again = Object.Instantiate(Resources.Load<GameObject>("LanternSpirit"));
            session.Network.ServerManager.Spawn(again, owner);
            yield return Standing(session, spirit => own = spirit);
            yield return Hold(own, moves: false, Key.D);
            Assert.IsFalse(InputSystem.actions.FindActionMap("Player").enabled);

            // B closes the menu and is also a dash button; A picks Resume and is also jump.
            Vector2 before = own.Movement.Position;
            yield return Press(GamepadButton.East);
            yield return Steps(10);
            Assert.Less(Vector2.Distance(before, own.Movement.Position), 0.01f, "closing with B must not dash");
            yield return Press(GamepadButton.Start);
            yield return Focused("Resume");
            yield return Press(GamepadButton.South);
            yield return Steps(10);
            Assert.Less(Vector2.Distance(before, own.Movement.Position), 0.01f, "resuming with A must not jump");
            yield return Hold(own, moves: true, Key.A);

            yield return Press(Key.Escape);
            yield return Press(Key.UpArrow);
            yield return Focused("Leave");
            yield return Press(Key.Enter);
            yield return OnTheStartScreen(session);
            yield return Focused("Play");
            yield return Press(Key.Enter);
            yield return InTheGame(session, spirits: 1);
            yield return Standing(session, spirit => own = spirit);
            yield return Hold(own, moves: true, Key.D);
            Assert.AreSame(own, Object.FindAnyObjectByType<FollowCamera>().Target, "the camera in the second game");
        }

        private static void AssertTheGameSceneIsWhole()
        {
            GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
            foreach (Transform thing in roots.SelectMany(root => root.GetComponentsInChildren<Transform>(true)))
                Assert.IsTrue(thing.GetComponents<Component>().All(part => part != null), $"{thing.name}: missing script");
            Assert.IsTrue(roots.Any(root => root.name == "BossArena" && root.GetComponentsInChildren<BoxCollider2D>().Length > 0),
                "the boss's room");
            Assert.IsNotNull(Object.FindAnyObjectByType<FollowCamera>(), "the following camera");
            Assert.IsNotNull(Object.FindAnyObjectByType<GameSceneStart>(), "the scene starter");
        }

        private static IEnumerator Standing(GameSession session, System.Action<LanternSpirit> found)
        {
            yield return Until(
                () => HostGuestRig.SpiritsSeenBy(session.Network).Any(spirit => spirit.IsOwner && spirit.Movement.IsGrounded),
                "the own Lantern Spirit to stand");
            found(HostGuestRig.SpiritsSeenBy(session.Network).Single(spirit => spirit.IsOwner));
        }

        /// <summary>Holds keys for a moment, lets go, and checks whether the Lantern Spirit went anywhere.</summary>
        private IEnumerator Hold(LanternSpirit own, bool moves, params Key[] keys)
        {
            Vector2 before = own.Movement.Position;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            yield return Steps(15);
            float travelled = Vector2.Distance(before, own.Movement.Position);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return Steps(20);

            if (moves)
                Assert.Greater(travelled, 1f, $"holding {keys[0]} should move");
            else
                Assert.Less(travelled, 0.01f, $"holding {keys[0]} with the menu open");
        }

        private static IEnumerator Steps(int count)
        {
            for (int i = 0; i < count; i++)
                yield return new WaitForFixedUpdate();
        }

        private GameSession NewSession(bool changesScenes, SteamSetup steam = null)
        {
            GameSession session = GameSession.Create(changesScenes, port, steam);
            sessions.Add(session);
            return session;
        }

        private static IEnumerator OpenStartScreen()
        {
            yield return SceneManager.LoadSceneAsync(GameSession.StartScene);
            yield return Focused("Play");
        }

        /// <summary>
        /// In two real copies each game has its own scenes. Here another session's scene change must not take
        /// this Host's Lantern Spirit with it.
        /// </summary>
        private static IEnumerator HostWhoseSpiritOutlastsSceneChanges(GameSession host)
        {
            host.Play();
            yield return Until(() => host.State == SessionState.Playing, "the Host to be playing");
            yield return Until(() => HostGuestRig.SpiritsSeenBy(host.Network).Length == 1, "the Host's Lantern Spirit");
            foreach (LanternSpirit spirit in HostGuestRig.SpiritsSeenBy(host.Network))
                Object.DontDestroyOnLoad(spirit.gameObject);
        }

        private static bool Loading(string name)
        {
            Scene scene = SceneManager.GetSceneByName(name);
            return scene.IsValid() && !scene.isLoaded;
        }

        /// <summary>A load left running would finish after the game had ended, and bring a game back.</summary>
        private static IEnumerator StaysOnTheStartScreen(GameSession session, SessionEnd why)
        {
            yield return Until(() => session.State == SessionState.Idle, "the session to end");
            yield return new WaitForSecondsRealtime(1f);

            Assert.AreEqual(SessionState.Idle, session.State);
            Assert.AreEqual(why, session.LastEnd);
            Assert.IsTrue(session.Network == null, "No network should be left.");
            Assert.AreEqual(GameSession.StartScene, SceneManager.GetActiveScene().name);
            Assert.IsNull(Object.FindAnyObjectByType<PauseMenu>(), "The game scene should be gone.");
        }

        private IEnumerator Press(Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;
            yield return null;
        }

        private IEnumerator Press(GamepadButton button)
        {
            InputSystem.QueueStateEvent(gamepad, new GamepadState().WithButton(button));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(gamepad, new GamepadState());
            yield return null;
            yield return null;
        }

        private static IEnumerator Until(System.Func<bool> condition, string what) =>
            HostGuestRig.WaitUntil(condition, what);

        private static IEnumerator Focused(string control) =>
            Until(() => EventSystem.current != null
                        && EventSystem.current.currentSelectedGameObject != null
                        && EventSystem.current.currentSelectedGameObject.name == control,
                $"'{control}' to have the focus");

        private static IEnumerator InTheGame(GameSession session, int spirits)
        {
            yield return Until(() => session.State == SessionState.Playing, "the session to be playing");
            Assert.AreEqual(GameSession.GameScene, SceneManager.GetActiveScene().name);
            yield return Until(() => HostGuestRig.SpiritsSeenBy(session.Network).Length == spirits,
                $"{spirits} Lantern Spirits");
            yield return Until(() => Object.FindAnyObjectByType<PauseMenu>() != null, "the pause menu to be ready");
        }

        private static IEnumerator OnTheStartScreen(GameSession session)
        {
            yield return Until(() => session.State == SessionState.Idle, "the session to end");
            Assert.AreEqual(GameSession.StartScene, SceneManager.GetActiveScene().name);
            // Its menu is built on its first frame.
            yield return null;
        }

        private static bool OnScreen(string words) =>
            Object.FindObjectsByType<Text>().Any(text => text.text == words);
    }
}
