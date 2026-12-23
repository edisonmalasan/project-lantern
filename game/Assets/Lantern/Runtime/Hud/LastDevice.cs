using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

namespace Lantern
{
    internal enum DeviceKind { Keyboard, Xbox, PlayStation }

    /// <summary>
    /// What this player last played with, so that help shows the right buttons. It listens to the game's own
    /// controls and not to the devices, because some controllers send something all the time.
    /// </summary>
    internal sealed class LastDevice
    {
        private InputActionMap controls;
        private InputAction look;

        public DeviceKind Kind { get; private set; }

        public void Listen()
        {
            controls = InputSystem.actions != null ? InputSystem.actions.FindActionMap("Player") : null;
            if (controls == null)
                return;

            // Nothing in the game uses it, and it would count every nudge of the mouse.
            look = controls.FindAction("Look");
            controls.actionTriggered += OnUsed;
            // Until something is pressed, a controller that is plugged in is probably there to be used.
            if (Gamepad.current != null)
                Use(Gamepad.current);
        }

        public void Stop()
        {
            if (controls != null)
                controls.actionTriggered -= OnUsed;
            controls = null;
        }

        public void Use(InputDevice device) => Kind = device switch
        {
            DualShockGamepad => DeviceKind.PlayStation,
            Gamepad => DeviceKind.Xbox,
            _ => DeviceKind.Keyboard
        };

        private void OnUsed(InputAction.CallbackContext context)
        {
            if (context.action != look)
                Use(context.control.device);
        }
    }
}
