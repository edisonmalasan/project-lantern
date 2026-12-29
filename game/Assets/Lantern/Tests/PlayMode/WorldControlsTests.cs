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
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                using var room = new DeviceInput(InputSystem.actions);
                using var walk = new DeviceInput(InputSystem.actions) { InWorld = true };
                using var thread = new TetherDeviceInput(InputSystem.actions) { InWorld = true };
                using var buttons = new WorldButtons(InputSystem.actions);
                Send(keyboard, new KeyboardState(Key.Digit8, Key.H));
                Send(keyboard, new KeyboardState());
                HandInput tap = buttons.Read();
                Assert.AreEqual(DeviceKind.Keyboard, buttons.Device);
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
                Assert.AreEqual(DeviceKind.Xbox, buttons.Device);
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
                Send(pad, new GamepadState());
                player.Disable();
                try { Send(pad, new GamepadState { rightTrigger = 1 }); }
                finally { player.Enable(); }
                Assert.IsFalse(buttons.Read().Use, "Resume before the first paused read");
                Send(pad, new GamepadState());
                Send(pad, new GamepadState { rightTrigger = 1 });
                Assert.IsTrue(buttons.Read().Use, "a fresh press after a one-frame pause");
                Send(pad, new GamepadState());
                player.Disable();
                try { Send(keyboard, new KeyboardState(Key.H)); }
                finally { player.Enable(); }
                Assert.IsFalse(buttons.Read().Use, "H held across Resume");
                Send(keyboard, new KeyboardState());
                Send(keyboard, new KeyboardState(Key.H));
                Assert.IsTrue(buttons.Read().Use);
                Send(keyboard, new KeyboardState());
                player.Disable();
                try { Send(mouse, new MouseState().WithButton(MouseButton.Left)); }
                finally { player.Enable(); }
                Assert.IsFalse(buttons.Read().Use, "left click on Resume");
                Send(mouse, new MouseState());
                Send(mouse, new MouseState().WithButton(MouseButton.Left));
                Assert.IsTrue(buttons.Read().Use);
                Assert.AreEqual(DeviceKind.Keyboard, buttons.Device);
                Send(mouse, new MouseState());
                Assert.IsFalse(thread.Read(Vector2.zero).Pressed);
                Assert.IsFalse(walk.Read().DashPressed);
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                InputSystem.RemoveDevice(pad);
                InputSystem.RemoveDevice(mouse);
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
        public void FullBagWaitsThroughPauseAndAnotherReasonAndOnlyVisibleTimeCounts()
        {
            var lines = new WorldFeedback();
            lines.Say("refuse.bag_full");
            Assert.IsNull(lines.Show(0, true));
            lines.Say("refuse.too_far");
            Assert.AreEqual("Too far away.", lines.Show(10, false));
            lines.Say("refuse.too_far");
            Assert.AreEqual("Too far away.", lines.Show(11, false));
            Assert.AreEqual("Your bag is full.", lines.Show(12, false));
            Assert.IsNull(lines.Show(14, false));
            lines.Say("refuse.too_far");
            Assert.IsNull(lines.Show(14, false));
            lines.Say("refuse.too_far");
            Assert.AreEqual("Too far away.", lines.Show(15, false));
            lines.Say("refuse.changed");
            Assert.AreEqual("A friend was faster.", lines.Show(15.1f, false));

            lines.Say("refuse.bag_full");
            Assert.AreEqual("Your bag is full.", lines.Show(18, false));
            Assert.IsNull(lines.Show(18.1f, true));
            Assert.AreEqual("Your bag is full.", lines.Show(30, false));
            Assert.IsNull(lines.Show(32, false));
        }

        [Test]
        public void AnInterruptedFullBagLineFinishesItsRemainingTimeAfterTheNewReason()
        {
            var lines = new WorldFeedback();
            lines.Say("refuse.bag_full");
            Assert.AreEqual("Your bag is full.", lines.Show(0, false));
            Assert.IsNull(lines.Show(0.01f, true));
            lines.Say("refuse.too_far");
            Assert.AreEqual("Too far away.", lines.Show(10, false));
            Assert.AreEqual("Your bag is full.", lines.Show(12, false));
            Assert.AreEqual("Your bag is full.", lines.Show(13.98f, false));
            Assert.IsNull(lines.Show(13.995f, false));
            lines.Say("refuse.bag_full");
            Assert.AreEqual("Your bag is full.", lines.Show(14, false), "resuming does not restart the gate");
        }

        [Test]
        public void ThreadAndToolReasonsNeverBlamePlacementOrGuessTheNewCursor()
        {
            Assert.IsNull(UiText.ThreadReason(ThreadRefusal.NothingThere));
            Assert.IsNull(UiText.ThreadReason(ThreadRefusal.AlreadyAnswered));
            Assert.AreEqual("refuse.thread_loose", UiText.ThreadReason(ThreadRefusal.Loose));
            Assert.AreEqual("refuse.thread_covered", UiText.ThreadReason(ThreadRefusal.Covered));
            Assert.AreEqual("refuse.thread_hold", UiText.Reason(Refusal.HoldsNoThread));
            Assert.AreEqual("refuse.tool_weak", UiText.Reason(Refusal.PickTooWeak));
            Assert.AreEqual("refuse.taken_already", UiText.Reason(Refusal.TakenAlready));
            Assert.IsNull(UiText.Reason(Refusal.ShopShut));
            Assert.IsNull(UiText.Reason(Refusal.TooFast));
            Assert.IsNull(UiText.Reason(Refusal.NotYet));
        }

        [Test]
        public void TheHostCanExplainAProtectedStallWithoutTheOldCursor()
        {
            var lines = new WorldFeedback();
            lines.Say(UiText.Reason(Refusal.StallProtected));
            Assert.AreEqual("Not while the stall is here.", lines.Show(0, false));
        }

        [Test]
        public void TheBarShowsTheReportedStackAndKeepsTheChosenEmptySlot()
        {
            var bag = Bag.ToStartWith();
            bag.Put(3, new Lantern.Rules.Stack(ItemKind.Stone, 999), favourite: true);
            var character = new SavedCharacter(System.Guid.NewGuid(), "Reed", bag);
            var hand = new WorldHand(new WorldGuest(character, _ => Assert.Fail()), character);
            using var view = new WorldBarView(hand, bag);
            view.Show(DeviceKind.Keyboard, true);
            var bar = GameObject.Find("World quick bar").transform;
            var place = bar.Find("Place 4/Backing");
            Assert.AreEqual("999", place.Find("Count").GetComponent<UnityEngine.UI.Text>().text);
            Assert.IsTrue(place.Find("Favourite").gameObject.activeSelf);
            Assert.IsTrue(bar.Find("Place 1/Corners").gameObject.activeSelf);
            Assert.AreEqual("8", bar.Find("Place 8/Backing/Count").GetComponent<UnityEngine.UI.Text>().text);
            foreach (var label in bar.GetComponentsInChildren<UnityEngine.UI.Text>())
                Assert.GreaterOrEqual(label.fontSize, 27);
        }

        [Test]
        public void FirstEveningShowsTheWorldButtonsAndMakesWayForRefusals()
        {
            var bag = Bag.ToStartWith();
            var character = new SavedCharacter(System.Guid.NewGuid(), "Wick", bag);
            var hand = new WorldHand(new WorldGuest(character, _ => Assert.Fail()), character);
            using var view = new WorldBarView(hand, bag);
            view.Show(DeviceKind.Keyboard, true);
            Assert.AreEqual("", view.Help.Says);
            bag.Put(3, new Lantern.Rules.Stack(ItemKind.Stone, 1));
            view.Show(DeviceKind.Keyboard, true);
            Assert.AreEqual("[1 to 8] Choose what is in your hand", view.Help.Says);
            view.Show(DeviceKind.Xbox, true);
            Assert.AreEqual("[D-pad left or right] Choose what is in your hand", view.Help.Says);
            view.Say("refuse.too_far");
            view.Show(DeviceKind.Keyboard, true);
            Assert.AreEqual("", view.Help.Says);
            view.Help.Show(Prompt.ForWorld(WorldHint.Dig), DeviceKind.Keyboard);
            Assert.AreEqual("[Left mouse] Hold to dig", view.Help.Says);
            view.Help.Show(Prompt.ForWorld(WorldHint.Dig), DeviceKind.PlayStation);
            Assert.AreEqual("[R2] Hold to dig", view.Help.Says);
            view.Help.Show(Prompt.ForWorld(WorldHint.Place), DeviceKind.Xbox);
            Assert.AreEqual("[RT] Hold to place", view.Help.Says);
            view.Help.Show(Prompt.ForWorld(WorldHint.Place), DeviceKind.Keyboard);
            Assert.AreEqual("[Left mouse] Hold to place", view.Help.Says);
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
