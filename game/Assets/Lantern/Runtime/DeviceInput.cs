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
        private readonly InputAction attack, heal;
        private bool jumpPressed, dashPressed;
        private bool attackPressed;

        public DeviceInput(InputActionAsset actions)
        {
            InputActionMap player = actions.FindActionMap("Player", true);
            move = player.FindAction("Move", true);
            jump = player.FindAction("Jump", true);
            dash = player.FindAction("Dash", true);
            jump.performed += OnJump;
            dash.performed += OnDash;
            attack = player.FindAction("Attack", true);
            heal = player.FindAction("Heal", true);
            attack.performed += OnAttack;
            // Never enable the map here: the pause menu turns it off, also for a Lantern Spirit that appears meanwhile.
        }

        public MovementInput Read()
        {
            UnityEngine.Vector2 direction = move.ReadValue<UnityEngine.Vector2>();
            var input = new MovementInput
            {
                Move = direction.x,
                Vertical = direction.y,
                AttackPressed = attackPressed,
                HealHeld = heal.IsPressed(),
                JumpHeld = jump.IsPressed(),
                JumpPressed = jumpPressed,
                DashPressed = dashPressed,
            };
            jumpPressed = dashPressed = false;
            attackPressed = false;
            return input;
        }

        public void Dispose()
        {
            jump.performed -= OnJump;
            dash.performed -= OnDash;
            attack.performed -= OnAttack;
        }

        private void OnJump(InputAction.CallbackContext context) => jumpPressed = true;

        private void OnDash(InputAction.CallbackContext context) => dashPressed = true;

        private void OnAttack(InputAction.CallbackContext context) => attackPressed = true;
    }
}
