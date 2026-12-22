namespace Lantern.Tests
{
    /// <summary>Stands in for a controller: the test sets what is held, and Press methods tap a button.</summary>
    public sealed class ScriptedInput : ILanternInput
    {
        public float Move, Vertical;
        public bool JumpHeld, HealHeld;
        private bool jumpPressed, dashPressed, attackPressed;

        public void PressJump() => JumpHeld = jumpPressed = true;

        public void PressDash() => dashPressed = true;

        public void PressAttack() => attackPressed = true;

        public MovementInput Read()
        {
            var input = new MovementInput
            {
                Move = Move, JumpHeld = JumpHeld, JumpPressed = jumpPressed, DashPressed = dashPressed,
                Vertical = Vertical, AttackPressed = attackPressed, HealHeld = HealHeld,
            };
            jumpPressed = dashPressed = attackPressed = false;
            return input;
        }
    }
}
