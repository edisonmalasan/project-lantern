using System;
using UnityEngine.InputSystem;

namespace Lantern
{
    /// <summary>
    /// Controller and keyboard input, from the Player action map. Presses are remembered until the next
    /// physics step reads them, so a quick tap between two steps is not lost.
    /// </summary>
    public sealed class DeviceInput : ILanternInput, IDisposable
    {
        private readonly InputAction move, jump, dash;
        private bool jumpPressed, dashPressed;

        public DeviceInput(InputActionAsset actions)
        {
            InputActionMap player = actions.FindActionMap("Player", true);
            move = player.FindAction("Move", true);
            jump = player.FindAction("Jump", true);
            dash = player.FindAction("Dash", true);
            jump.performed += OnJump;
            dash.performed += OnDash;
            // Never enable the map here: the pause menu turns it off, also for a Lantern Spirit that appears meanwhile.
        }

        public MovementInput Read()
        {
            var input = new MovementInput
            {
                Move = move.ReadValue<UnityEngine.Vector2>().x,
                JumpHeld = jump.IsPressed(),
                JumpPressed = jumpPressed,
                DashPressed = dashPressed,
            };
            jumpPressed = dashPressed = false;
            return input;
        }

        public void Dispose()
        {
            jump.performed -= OnJump;
            dash.performed -= OnDash;
        }

        private void OnJump(InputAction.CallbackContext context) => jumpPressed = true;

        private void OnDash(InputAction.CallbackContext context) => dashPressed = true;
    }
}
