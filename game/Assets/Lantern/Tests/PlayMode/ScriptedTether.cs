using UnityEngine;

namespace Lantern.Tests
{
    /// <summary>Stands in for the Tether controls: the test presses, holds and aims.</summary>
    public sealed class ScriptedTether : ITetherInput
    {
        public bool Held, Off;
        public Vector2 Aim, Steer;
        private bool pressed;

        public void Press() => Held = pressed = true;

        public void LetGo() => Held = false;

        public TetherInput Read(Vector2 from)
        {
            var input = new TetherInput { Held = Held, Pressed = pressed, Aim = Aim, Steer = Steer, Off = Off };
            pressed = false;
            return input;
        }
    }
}
