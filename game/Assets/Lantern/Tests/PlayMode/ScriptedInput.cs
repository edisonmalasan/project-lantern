namespace Lantern.Tests
{
    /// <summary>Stands in for a controller: the test sets what is held, and Press methods tap a button.</summary>
    public sealed class ScriptedInput : ILanternInput
    {
        public float Move;
        public bool JumpHeld;
        private bool jumpPressed, dashPressed;

        public void PressJump() => JumpHeld = jumpPressed = true;

        public void PressDash() => dashPressed = true;

        public MovementInput Read()
        {
            var input = new MovementInput
            {
                Move = Move, JumpHeld = JumpHeld, JumpPressed = jumpPressed, DashPressed = dashPressed,
            };
            jumpPressed = dashPressed = false;
            return input;
        }
    }
}
