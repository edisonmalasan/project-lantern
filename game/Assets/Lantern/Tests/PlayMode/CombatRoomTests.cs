using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Lantern.Tests
{
    /// <summary>The real game scene and pretend devices: the attack and heal buttons and the boss's room.</summary>
    public sealed class CombatRoomTests
    {
        private static int emptyScenes;

        private readonly List<GameSession> sessions = new();
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode inEditor;
        private Keyboard keyboard;
        private Mouse mouse;
        private Gamepad gamepad;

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
            mouse = InputSystem.AddDevice<Mouse>();
            gamepad = InputSystem.AddDevice<Gamepad>();
        }

        [UnityTearDown]
        public IEnumerator EndSessionsAndUnplug()
        {
            if (sessions.Count > 0)
                yield return EndSessions();
            // FishNet may keep despawned objects for reuse.
            foreach (BellBoss leftover in Object.FindObjectsByType<BellBoss>(FindObjectsInactive.Include))
                Object.Destroy(leftover.gameObject);
            InputSystem.RemoveDevice(keyboard);
            InputSystem.RemoveDevice(mouse);
            InputSystem.RemoveDevice(gamepad);
            InputSystem.settings.backgroundBehavior = background;
            InputSystem.settings.editorInputBehaviorInPlayMode = inEditor;
        }

        [Test]
        public void KeyboardMouseAndControllerCanAttackAndHeal()
        {
            using var devices = new DeviceInput(InputSystem.actions);

            Send(keyboard, new KeyboardState(Key.J));
            Assert.IsTrue(devices.Read().AttackPressed, "J attacks");
            Assert.IsFalse(devices.Read().AttackPressed, "a press is only reported once");
            Send(keyboard, new KeyboardState(Key.F));
            Assert.IsTrue(devices.Read().HealHeld, "F heals");
            Assert.IsTrue(devices.Read().HealHeld, "for as long as it is held");
            Send(keyboard, new KeyboardState(Key.Enter));
            MovementInput enter = devices.Read();
            Assert.IsFalse(enter.AttackPressed, "Enter works the menus, not the blade");
            Assert.IsFalse(enter.HealHeld);
            Send(keyboard, new KeyboardState(Key.W));
            Assert.AreEqual(1f, devices.Read().Vertical, 0.01f, "up");
            Send(keyboard, new KeyboardState(Key.S));
            Assert.AreEqual(-1f, devices.Read().Vertical, 0.01f, "down");
            Send(keyboard, new KeyboardState());

            Send(mouse, new MouseState().WithButton(MouseButton.Left));
            Assert.IsTrue(devices.Read().AttackPressed, "left mouse attacks");
            Send(mouse, new MouseState());

            Send(gamepad, new GamepadState().WithButton(GamepadButton.West));
            Assert.IsTrue(devices.Read().AttackPressed, "the west button attacks");
            Send(gamepad, new GamepadState().WithButton(GamepadButton.North));
            MovementInput north = devices.Read();
            Assert.IsTrue(north.HealHeld, "the north button heals");
            Assert.IsFalse(north.AttackPressed);
            Assert.IsFalse(InputSystem.actions.FindActionMap("Player").FindAction("Interact").IsPressed(),
                "and does nothing else");
            Send(gamepad, new GamepadState());
        }

        [UnityTest]
        public IEnumerator TheRoomIsTheArenaWithOneBellForBothPlayersAndPausedButtonsDoNothing()
        {
            using var socket = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
            var port = (ushort)((IPEndPoint)socket.Client.LocalEndPoint).Port;
            socket.Close();

            GameSession host = NewSession(changesScenes: true, port);
            yield return SceneManager.LoadSceneAsync(GameSession.GameScene);
            yield return Until(() => Own(host) != null && Object.FindAnyObjectByType<BellBoss>() != null,
                "the Host's Lantern Spirit and the Bell");
            CombatSettings settings = CombatSettings.Current;
            var arena = Object.FindAnyObjectByType<BossArena>();
            Assert.AreEqual(new Vector3(0f, -1f), arena.transform.position);
            Assert.IsTrue(arena.TryGetComponent(out RoomBounds room), "The camera has a room to stay in.");
            Assert.AreEqual(Rect.MinMaxRect(-15f, -2f, 15f, 12f), room.Area);
            CollectionAssert.AreEquivalent(new[] { 1, 2, 3 },
                arena.GetComponentsInChildren<TetherTarget>().Select(hook => hook.Number).ToArray(), "three hooks");
            Assert.IsNull(Object.FindAnyObjectByType<TrainingDummy>(), "The practice room is gone.");
            yield return Until(() => Own(host).GetComponent<LanternMovement>().IsGrounded, "the Host to stand");
            Assert.AreEqual(-0.6f, Own(host).transform.position.y, 0.1f, "on the arena's floor");

            GameSession guest = NewSession(changesScenes: false, port);
            guest.Join("127.0.0.1");
            yield return Until(() => guest.State == SessionState.Playing && Sees(guest) == 1, "the Guest to see it");
            BellBoss[] bells = Object.FindObjectsByType<BellBoss>();
            Assert.AreEqual(1, bells.Count(found => found.NetworkManager == host.Network), "one Bell on the Host");
            Assert.AreEqual(BellPhase.Waiting, bells[0].Phase);

            LanternBlade blade = Own(host).GetComponent<LanternBlade>();
            // Hurt and with Light, so that holding Heal would heal if it were let through.
            LanternVitals vitals = Own(host).GetComponent<LanternVitals>();
            vitals.Hurt(1);
            vitals.AddLight(settings.healCost);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(settings.maxHealth - 1, vitals.Health);
            yield return Until(() => Object.FindAnyObjectByType<PauseMenu>() != null, "the pause menu");
            var menu = Object.FindAnyObjectByType<PauseMenu>();
            yield return Press(Key.Escape);
            yield return Until(() => menu.IsOpen, "the menu to open");
            yield return Press(Key.J);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.F));
            yield return new WaitForSeconds(settings.healSeconds + 0.4f);
            Assert.AreEqual(0, blade.SwingNumber, "no swing while paused");
            Assert.IsFalse(vitals.ShouldStandStill, "no heal while paused");
            Assert.AreEqual(settings.maxHealth - 1, vitals.Health);
            Assert.AreEqual(settings.healCost, vitals.Light);
            yield return Press(Key.None);

            yield return Press(Key.Escape);
            yield return Until(() => !menu.IsOpen, "the menu to close");
            yield return Press(Key.J);
            yield return Until(() => blade.SwingNumber == 1, "a swing after resuming");
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.F));
            yield return Until(() => vitals.Health == settings.maxHealth && vitals.Light == 0, "a heal after resuming");
        }

        private static void Send<T>(InputDevice device, T state) where T : struct, IInputStateTypeInfo
        {
            InputSystem.QueueStateEvent(device, state);
            InputSystem.Update();
        }

        /// <summary>Presses a key and lets go. Key.None only lets go.</summary>
        private IEnumerator Press(Key key)
        {
            InputSystem.QueueStateEvent(keyboard, key == Key.None ? new KeyboardState() : new KeyboardState(key));
            for (int i = 0; i < 2; i++)
                yield return new WaitForFixedUpdate();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            for (int i = 0; i < 2; i++)
                yield return new WaitForFixedUpdate();
        }

        private GameSession NewSession(bool changesScenes, ushort port)
        {
            GameSession session = GameSession.Create(changesScenes, port);
            sessions.Add(session);
            return session;
        }

        private IEnumerator EndSessions()
        {
            for (int i = sessions.Count - 1; i >= 0; i--)
            {
                GameSession session = sessions[i];
                session.Leave();
                yield return Until(() => session.State == SessionState.Idle, "the session to end");
                Object.Destroy(session.gameObject);
            }
            sessions.Clear();

            Scene empty = SceneManager.CreateScene($"Empty after combat {emptyScenes++}");
            SceneManager.SetActiveScene(empty);
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene != empty && (scene.name == GameSession.StartScene || scene.name == GameSession.GameScene))
                    yield return SceneManager.UnloadSceneAsync(scene);
            }
        }

        private static LanternSpirit Own(GameSession session) => session.State == SessionState.Playing
            ? HostGuestRig.SpiritsSeenBy(session.Network).SingleOrDefault(spirit => spirit.IsOwner)
            : null;

        private static int Sees(GameSession session) => session.Network.ClientManager.Objects.Spawned.Values
            .Count(spawned => spawned.GetComponent<BellBoss>() != null);

        private static IEnumerator Until(System.Func<bool> condition, string what) =>
            HostGuestRig.WaitUntil(condition, what);
    }
}
