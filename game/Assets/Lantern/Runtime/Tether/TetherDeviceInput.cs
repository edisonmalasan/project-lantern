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
        private InputAction worldTether, worldMove;
        internal bool InWorld
        {
            get => worldTether != null;
            set
            {
                if (value == InWorld)
                    return;
                pressed = false;
                if (value)
                {
                    worldTether = WorldButtons.Without(tether, "<Gamepad>/leftShoulder");
                    worldTether.performed += OnTether;
                    worldMove = WorldButtons.Without(move, "<Gamepad>/dpad");
                }
                else
                {
                    worldTether.Dispose();
                    worldMove.Dispose();
                    worldTether = worldMove = null;
                }
            }
        }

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
            InputAction steering = worldMove ?? move;
            Vector2 steer = steering.ReadValue<Vector2>();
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
            if (stickAims || (steers && steering.activeControl?.device is Gamepad))
                usingMouse = false;

            var input = new TetherInput
            {
                Held = (worldTether ?? tether).IsPressed(),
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

        public void Dispose()
        {
            InWorld = false;
            tether.performed -= OnTether;
        }

        private void OnTether(InputAction.CallbackContext context)
        {
            if (!tether.enabled || context.action != (worldTether ?? tether))
                return;
            pressed = true;
            usingMouse = context.control.device is Mouse;
        }
    }
}
