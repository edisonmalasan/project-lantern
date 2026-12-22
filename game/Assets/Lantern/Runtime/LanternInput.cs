namespace Lantern
{
    /// <summary>What a player is asking their Lantern Spirit to do during one physics step.</summary>
    public struct MovementInput
    {
        /// <summary>Left is -1, right is +1, nothing is 0.</summary>
        public float Move;
        /// <summary>Down is -1, up is +1: chooses an up or down swing.</summary>
        public float Vertical;
        /// <summary>True for the one step after the attack button went down.</summary>
        public bool AttackPressed;
        public bool HealHeld;
        public bool JumpHeld;
        /// <summary>True for the one step after the jump button went down.</summary>
        public bool JumpPressed;
        /// <summary>True for the one step after the dash button went down.</summary>
        public bool DashPressed;
    }

    /// <summary>Where movement gets its input from: the devices when playing, a script in tests.</summary>
    public interface ILanternInput
    {
        /// <summary>Called once per physics step. Reading uses up the "pressed" flags.</summary>
        MovementInput Read();
    }
}
