using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using FishNet.Connection;
using NUnit.Framework;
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
    public sealed class MenuTests
    {
        private static int emptyScenes;

        private readonly List<GameSession> sessions = new();
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode inEditor;
        private Keyboard keyboard;
        private Gamepad gamepad;
        private ushort port;

        [SetUp]
        public void PlugInDevices()
        {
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
            Scene empty = SceneManager.CreateScene($"Empty {emptyScenes++}");
            SceneManager.SetActiveScene(empty);
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene != empty && (scene.name == GameSession.StartScene || scene.name == GameSession.GameScene))
                    yield return SceneManager.UnloadSceneAsync(scene);
            }

            InputSystem.RemoveDevice(keyboard);
            InputSystem.RemoveDevice(gamepad);
            InputSystem.settings.backgroundBehavior = background;
            InputSystem.settings.editorInputBehaviorInPlayMode = inEditor;
        }

        [UnityTest]
        public IEnumerator KeyboardAloneCanPlayPauseResumeAndLeave()
        {
            GameSession session = NewSession(changesScenes: true);
            yield return SceneManager.LoadSceneAsync(GameSession.StartScene);
            yield return Focused("Play");

            yield return Press(Key.Enter);
            yield return InTheGame(session, spirits: 1);

            yield return Press(Key.Escape);
            yield return Focused("Resume");
            Assert.AreEqual(1f, Time.timeScale, "The pause menu must not stop the game.");
            Assert.IsFalse(InputSystem.actions.FindActionMap("Player").enabled, "Own controls should stop.");

            yield return Press(Key.Enter);
            Assert.IsFalse(Object.FindAnyObjectByType<PauseMenu>().IsOpen);
            Assert.IsTrue(InputSystem.actions.FindActionMap("Player").enabled);

            yield return Press(Key.Escape);
            yield return Press(Key.DownArrow);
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
            yield return Press(GamepadButton.DpadDown);
            yield return Press(GamepadButton.South);
            yield return OnTheStartScreen(session);

            // Join with nobody there, then give up with B.
            yield return Focused("Play");
            yield return Press(GamepadButton.DpadDown);
            yield return Focused("Address field");
            yield return Press(GamepadButton.DpadDown);
            yield return Focused("Join");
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
            host.Play();
            yield return Until(() => host.State == SessionState.Playing, "the Host to be playing");
            yield return Until(() => HostGuestRig.SpiritsSeenBy(host.Network).Length == 1, "the Host's Lantern Spirit");
            // In two real copies each game has its own scenes. Here the Guest's scene change must not take
            // the Host's Lantern Spirit with it.
            foreach (LanternSpirit spirit in HostGuestRig.SpiritsSeenBy(host.Network))
                Object.DontDestroyOnLoad(spirit.gameObject);
            GameSession guest = NewSession(changesScenes: true);
            yield return SceneManager.LoadSceneAsync(GameSession.StartScene);
            yield return Focused("Play");

            yield return Press(Key.DownArrow);
            yield return Press(Key.DownArrow);
            yield return Focused("Join");
            yield return Press(Key.Enter);
            yield return InTheGame(guest, spirits: 2);

            host.Leave();
            yield return OnTheStartScreen(guest);
            Assert.IsTrue(OnScreen("The Host left the game."));
            yield return Focused("Play");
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
            yield return Press(Key.DownArrow);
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
            Assert.IsTrue(roots.Any(root => root.name == "TestRoom" && root.GetComponentsInChildren<BoxCollider2D>().Length > 0),
                "the test room");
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

        private GameSession NewSession(bool changesScenes)
        {
            GameSession session = GameSession.Create(changesScenes, port);
            sessions.Add(session);
            return session;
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
