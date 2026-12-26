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
        private InputAction worldDash, worldMove;
        internal bool InWorld
        {
            get => worldDash != null;
            set
            {
                if (value == InWorld)
                    return;
                dashPressed = false;
                if (value)
                {
                    worldDash = WorldButtons.Without(dash, "<Gamepad>/rightTrigger");
                    worldDash.performed += OnDash;
                    worldMove = WorldButtons.Without(move, "<Gamepad>/dpad");
                }
                else
                {
                    worldDash.Dispose();
                    worldMove.Dispose();
                    worldDash = worldMove = null;
                }
            }
        }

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
            UnityEngine.Vector2 direction = move.enabled ? (worldMove ?? move).ReadValue<UnityEngine.Vector2>() : default;
            var input = new MovementInput
            {
                Move = direction.x,
                Vertical = direction.y,
                AttackPressed = attackPressed,
                HealHeld = heal.IsPressed(),
                JumpHeld = jump.IsPressed(),
                JumpPressed = jumpPressed,
                DashPressed = dash.enabled && dashPressed,
            };
            jumpPressed = dashPressed = false;
            attackPressed = false;
            return input;
        }

        public void Dispose()
        {
            InWorld = false;
            jump.performed -= OnJump;
            dash.performed -= OnDash;
            attack.performed -= OnAttack;
        }

        private void OnJump(InputAction.CallbackContext context) => jumpPressed = true;

        private void OnDash(InputAction.CallbackContext context)
        {
            if (dash.enabled && context.action == (worldDash ?? dash))
                dashPressed = true;
        }

        private void OnAttack(InputAction.CallbackContext context) => attackPressed = true;
    }
}
