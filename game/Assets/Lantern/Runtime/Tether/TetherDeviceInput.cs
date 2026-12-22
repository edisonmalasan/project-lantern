using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lantern
{
    /// <summary>
    /// Tether controls from the Player action map, plus the mouse position for aiming. Like DeviceInput,
    /// it never enables the map: the pause menu turns it off.
    /// </summary>
    public sealed class TetherDeviceInput : ITetherInput, IDisposable
    {
        private const float StickDeadZone = 0.3f;
        private const float MouseMovePixels = 3f;

        private readonly InputAction tether, aim, move;
        private bool pressed, usingMouse;
        private Vector2? lastMouse;

        public TetherDeviceInput(InputActionAsset actions)
        {
            InputActionMap player = actions.FindActionMap("Player", true);
            tether = player.FindAction("Tether", true);
            aim = player.FindAction("Aim", true);
            move = player.FindAction("Move", true);
            tether.performed += OnTether;
        }

        public TetherInput Read(Vector2 from)
        {
            if (!tether.enabled)
            {
                pressed = false;
                return new TetherInput { Off = true };
            }

            Vector2 stick = aim.ReadValue<Vector2>();
            Vector2 steer = move.ReadValue<Vector2>();
            bool stickAims = stick.magnitude > StickDeadZone;
            bool steers = steer.magnitude > StickDeadZone;

            // Mouse aim counts from the moment the mouse is used until a stick or the Tether key is.
            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                Vector2 now = mouse.position.ReadValue();
                if (lastMouse.HasValue && (now - lastMouse.Value).magnitude > MouseMovePixels)
                    usingMouse = true;
                lastMouse = now;
            }
            if (stickAims || (steers && move.activeControl?.device is Gamepad))
                usingMouse = false;

            var input = new TetherInput
            {
                Held = tether.IsPressed(),
                Pressed = pressed,
                Steer = steers ? steer.normalized : Vector2.zero,
                Aim = stickAims ? stick.normalized : Vector2.zero,
            };

            Camera camera = Camera.main;
            if (!stickAims && usingMouse && mouse != null && camera != null)
            {
                Vector2 pointed = camera.ScreenToWorldPoint(mouse.position.ReadValue());
                input.Aim = (pointed - from).normalized;
            }

            pressed = false;
            return input;
        }

        public void Dispose() => tether.performed -= OnTether;

        private void OnTether(InputAction.CallbackContext context)
        {
            pressed = true;
            usingMouse = context.control.device is Mouse;
        }
    }
}
