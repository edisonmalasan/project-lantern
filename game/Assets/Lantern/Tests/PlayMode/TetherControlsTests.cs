using System.Collections;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Lantern.Tests
{
    /// <summary>The Tether worked with pretend devices, and in the real game scene with its pause menu.</summary>
    public sealed class TetherControlsTests
    {
        private static int emptyScenes;

        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode inEditor;
        private Keyboard keyboard;
        private Mouse mouse;
        private Gamepad gamepad;
        private GameSession session;
        private GameObject cameraHolder;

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
        public IEnumerator Unplug()
        {
            if (session != null)
            {
                session.Leave();
                yield return HostGuestRig.WaitUntil(() => session.State == SessionState.Idle, "the session to end");
                Object.Destroy(session.gameObject);
                session = null;

                Scene empty = SceneManager.CreateScene($"Empty after Tether {emptyScenes++}");
                SceneManager.SetActiveScene(empty);
                for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
                {
                    Scene scene = SceneManager.GetSceneAt(i);
                    if (scene != empty && (scene.name == GameSession.StartScene || scene.name == GameSession.GameScene))
                        yield return SceneManager.UnloadSceneAsync(scene);
                }
            }
            if (cameraHolder != null)
                Object.Destroy(cameraHolder);

            InputSystem.RemoveDevice(keyboard);
            InputSystem.RemoveDevice(mouse);
            InputSystem.RemoveDevice(gamepad);
            InputSystem.settings.backgroundBehavior = background;
            InputSystem.settings.editorInputBehaviorInPlayMode = inEditor;
        }

        [Test]
        public void EveryTetherButtonAndAimWorks()
        {
            cameraHolder = new GameObject("Test camera", typeof(Camera)) { tag = "MainCamera" };
            cameraHolder.transform.position = new Vector3(0f, 0f, -10f);
            cameraHolder.GetComponent<Camera>().orthographic = true;
            var devices = new TetherDeviceInput(InputSystem.actions);
            InputActionMap player = InputSystem.actions.FindActionMap("Player");
            try
            {
                var buttons = new (string name, System.Action down, System.Action up)[]
                {
                    ("right mouse", () => Send(mouse, new MouseState().WithButton(MouseButton.Right)),
                        () => Send(mouse, new MouseState())),
                    ("L", () => Send(keyboard, new KeyboardState(Key.L)),
                        () => Send(keyboard, new KeyboardState())),
                    ("left trigger", () => Send(gamepad, new GamepadState { leftTrigger = 1f }),
                        () => Send(gamepad, new GamepadState())),
                    ("left shoulder", () => Send(gamepad, new GamepadState().WithButton(GamepadButton.LeftShoulder)),
                        () => Send(gamepad, new GamepadState())),
                };
                foreach ((string name, System.Action down, System.Action up) in buttons)
                {
                    down();
                    TetherInput input = devices.Read(Vector2.zero);
                    Assert.IsTrue(input.Held && input.Pressed, $"{name} pressed");
                    input = devices.Read(Vector2.zero);
                    Assert.IsTrue(input.Held && !input.Pressed, $"{name} is only pressed once");
                    up();
                    Assert.IsFalse(devices.Read(Vector2.zero).Held, $"{name} let go");
                }

                Send(gamepad, new GamepadState { rightStick = new Vector2(-1f, 1f) });
                AssertDirection(new Vector2(-1f, 1f), devices.Read(Vector2.zero).Aim, "right stick");
                Send(gamepad, new GamepadState { leftStick = new Vector2(1f, 0f) });
                TetherInput steering = devices.Read(Vector2.zero);
                Assert.AreEqual(Vector2.zero, steering.Aim, "no aim from the left stick alone");
                AssertDirection(Vector2.right, steering.Steer, "left stick");
                Send(gamepad, new GamepadState());

                Send(keyboard, new KeyboardState(Key.W, Key.A));
                AssertDirection(new Vector2(-1f, 1f), devices.Read(Vector2.zero).Steer, "movement keys");
                Send(keyboard, new KeyboardState());

                // Aim from the player towards the mouse pointer, once the mouse has moved.
                Camera camera = cameraHolder.GetComponent<Camera>();
                var from = new Vector2(1f, 1f);
                Send(mouse, new MouseState { position = new Vector2(10f, 10f) });
                devices.Read(from);
                Vector2 pointer = camera.WorldToScreenPoint(new Vector3(1f, 5f, 0f));
                Send(mouse, new MouseState { position = pointer });
                AssertDirection(Vector2.up, devices.Read(from).Aim, "mouse");
                Send(gamepad, new GamepadState { leftStick = new Vector2(1f, 0f) });
                Assert.AreEqual(Vector2.zero, devices.Read(from).Aim, "picking up the controller drops mouse aim");
                Send(gamepad, new GamepadState());

                player.Disable();
                Send(keyboard, new KeyboardState(Key.L));
                TetherInput off = devices.Read(Vector2.zero);
                Assert.IsTrue(off.Off && !off.Held && !off.Pressed, "nothing while the controls are off");
            }
            finally
            {
                player.Enable();
                devices.Dispose();
            }
        }

        [UnityTest]
        public IEnumerator OpeningThePauseMenuLetsGoAndAHeldButtonDoesNothing()
        {
            using (var socket = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)))
                session = GameSession.Create(changesScenes: true, (ushort)((IPEndPoint)socket.Client.LocalEndPoint).Port);
            session.Play();
            yield return HostGuestRig.WaitUntil(
                () => session.State == SessionState.Playing && HostGuestRig.SpiritsSeenBy(session.Network).Length == 1
                      && Object.FindAnyObjectByType<PauseMenu>() != null,
                "a solo game");
            LanternSpirit own = HostGuestRig.SpiritsSeenBy(session.Network).Single();
            var tether = own.GetComponent<LanternTether>();
            // Under the practice hook of the test room.
            own.Movement.Teleport(new Vector2(1f, -0.6f));
            yield return Steps(10);
            Assert.IsNotNull(tether.Aimed, "the practice hook is offered");

            Send(gamepad, new GamepadState { leftTrigger = 1f });
            yield return Steps(5);
            Assert.IsTrue(tether.IsAttached, "attached with the controller, alone");

            yield return PressStart();
            Assert.IsTrue(Object.FindAnyObjectByType<PauseMenu>().IsOpen);
            Assert.IsFalse(tether.IsAttached, "the menu lets go");
            Assert.IsNull(tether.Aimed, "and offers nothing");
            yield return null;
            Assert.IsFalse(tether.Line.enabled);

            yield return PressStart();
            Assert.IsFalse(Object.FindAnyObjectByType<PauseMenu>().IsOpen);
            yield return Steps(10);
            Assert.IsFalse(tether.IsAttached, "a button held since before does not attach again");

            Send(gamepad, new GamepadState());
            yield return Steps(3);
            Send(gamepad, new GamepadState { leftTrigger = 1f });
            yield return Steps(5);
            Assert.IsTrue(tether.IsAttached, "a new press does");

            session.Leave();
            yield return HostGuestRig.WaitUntil(() => session.State == SessionState.Idle, "leaving while attached");
            Assert.AreEqual(0, Object.FindObjectsByType<LineRenderer>().Count(line => line.enabled));
        }

        /// <summary>Taps Start while the left trigger stays held.</summary>
        private IEnumerator PressStart()
        {
            Send(gamepad, new GamepadState { leftTrigger = 1f }.WithButton(GamepadButton.Start));
            yield return Steps(3);
            Send(gamepad, new GamepadState { leftTrigger = 1f });
            yield return Steps(3);
        }

        private static void Send<T>(InputDevice device, T state) where T : struct, IInputStateTypeInfo
        {
            InputSystem.QueueStateEvent(device, state);
            InputSystem.Update();
        }

        private static void AssertDirection(Vector2 expected, Vector2 actual, string from)
        {
            Assert.Less(Vector2.Angle(expected, actual), 3f, $"{from}: {actual}");
            Assert.AreEqual(1f, actual.magnitude, 0.01f, from);
        }

        private static IEnumerator Steps(int count)
        {
            for (int i = 0; i < count; i++)
                yield return new WaitForFixedUpdate();
        }
    }
}
