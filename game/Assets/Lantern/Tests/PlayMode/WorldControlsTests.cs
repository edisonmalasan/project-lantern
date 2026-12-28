using Lantern.Rules;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Lantern.Tests
{
    public sealed class WorldControlsTests
    {
        [Test]
        public void TheWorldHasTheTriggerShoulderAndPadWithoutChangingTheRoom()
        {
            var settings = InputSystem.settings;
            var focus = settings.backgroundBehavior;
            var editor = settings.editorInputBehaviorInPlayMode;
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var pad = InputSystem.AddDevice<Gamepad>();
            try
            {
                using var room = new DeviceInput(InputSystem.actions);
                using var walk = new DeviceInput(InputSystem.actions) { InWorld = true };
                using var thread = new TetherDeviceInput(InputSystem.actions) { InWorld = true };
                using var buttons = new WorldButtons(InputSystem.actions);
                Send(keyboard, new KeyboardState(Key.Digit8, Key.H));
                Send(keyboard, new KeyboardState());
                HandInput tap = buttons.Read();
                Assert.AreEqual(7, tap.Choose);
                Assert.IsTrue(tap.Use);
                Assert.IsFalse(buttons.Read().Use);
                Send(keyboard, new KeyboardState(Key.Q));
                Assert.IsTrue(buttons.Read().Swap);
                Send(keyboard, new KeyboardState());
                buttons.Read();
                Send(pad, new GamepadState { rightTrigger = 1, rightStick = Vector2.right }
                    .WithButton(GamepadButton.LeftShoulder).WithButton(GamepadButton.DpadRight));
                HandInput use = buttons.Read();
                Assert.IsTrue(use.Use);
                Assert.AreEqual(1, use.Turn);
                Assert.Greater(use.Stick.X, 0.9f);
                Assert.IsNull(use.Pointer);
                Assert.IsTrue(room.Read().DashPressed);
                Assert.AreEqual(1f, room.Read().Move);
                Assert.IsFalse(walk.Read().DashPressed);
                Assert.AreEqual(0f, walk.Read().Move);
                TetherInput swap = thread.Read(Vector2.zero);
                Assert.IsFalse(swap.Held);
                Assert.IsFalse(swap.Pressed);
                Send(pad, new GamepadState { rightTrigger = 1, leftTrigger = 1 }
                    .WithButton(GamepadButton.LeftShoulder).WithButton(GamepadButton.RightShoulder));
                Assert.IsTrue(walk.Read().DashPressed);
                TetherInput pulling = thread.Read(Vector2.zero);
                Assert.IsTrue(pulling.Pressed);
                Assert.IsTrue(pulling.Held);
                Send(pad, new GamepadState { rightTrigger = 1 }.WithButton(GamepadButton.LeftShoulder));
                Assert.IsFalse(thread.Read(Vector2.zero).Held);
                Send(pad, new GamepadState { rightTrigger = 1 }.WithButton(GamepadButton.East));
                Assert.IsTrue(walk.Read().DashPressed);
                Send(pad, new GamepadState());
                Assert.IsTrue(buttons.Read().Swap);
                var player = InputSystem.actions.FindActionMap("Player", true);
                player.Disable();
                try
                {
                    Send(pad, new GamepadState { leftTrigger = 1, rightTrigger = 1 }.WithButton(GamepadButton.RightShoulder));
                    Assert.IsTrue(thread.Read(Vector2.zero).Off);
                    Assert.IsFalse(walk.Read().DashPressed);
                    Assert.IsFalse(buttons.Read().Use);
                }
                finally { player.Enable(); }
                Assert.IsFalse(buttons.Read().Use, "held across Resume");
                Send(pad, new GamepadState());
                Assert.IsFalse(buttons.Read().Use);
                Send(pad, new GamepadState { rightTrigger = 1 });
                Assert.IsTrue(buttons.Read().Use, "a fresh press");
                Assert.IsFalse(thread.Read(Vector2.zero).Pressed);
                Assert.IsFalse(walk.Read().DashPressed);
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                InputSystem.RemoveDevice(pad);
                settings.backgroundBehavior = focus;
                settings.editorInputBehaviorInPlayMode = editor;
            }
        }

        private static void Send<T>(InputDevice device, T state) where T : struct, IInputStateTypeInfo
        {
            InputSystem.QueueStateEvent(device, state);
            InputSystem.Update();
        }

        [Test]
        public void BothSpotsOfTheFrameCanBeHiddenAgain()
        {
            var aim = new WorldAimView();
            try
            {
                aim.Show(new Spot(2, 3), new Spot(2, 4), Refusal.None);
                Assert.AreEqual(2, aim.Shown);
                aim.Show(new Spot(2, 3), null, Refusal.PickTooWeak);
                Assert.AreEqual(1, aim.Shown);
                aim.Show(null, null, Refusal.None);
                Assert.AreEqual(0, aim.Shown);
            }
            finally { aim.Dispose(); }
        }
    }
}
