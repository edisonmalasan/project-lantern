using UnityEngine;

namespace Lantern
{
    /// <summary>What a player is asking their Tether to do during one physics step.</summary>
    public struct TetherInput
    {
        public bool Held;
        /// <summary>True for the one step after the Tether button went down.</summary>
        public bool Pressed;
        /// <summary>Direction pointed with the mouse or right stick. Zero when neither is used.</summary>
        public Vector2 Aim;
        /// <summary>Direction held on the movement stick or keys. A rougher aim, used without Aim.</summary>
        public Vector2 Steer;
        /// <summary>The player's controls are switched off, for example by the pause menu.</summary>
        public bool Off;
    }

    /// <summary>Where the Tether gets its input from: the devices when playing, a script in tests.</summary>
    public interface ITetherInput
    {
        /// <summary>Called once per physics step with where the Lantern Spirit is, for mouse aim.</summary>
        TetherInput Read(Vector2 from);
    }
}
