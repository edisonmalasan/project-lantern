using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>What the player does with their hand in one step, as the game reads it from the buttons.</summary>
    public struct HandInput
    {
        /// <summary>The button that uses what is in the hand is down: left mouse, or RT.</summary>
        public bool Use;

        /// <summary>Where the mouse points, in Blocks. Null on a controller.</summary>
        public (float X, float Y)? Pointer;

        /// <summary>Where the right stick points, or (0, 0) at rest. While it points somewhere the mouse does not count.</summary>
        public (float X, float Y) Stick;

        /// <summary>A place of the quick bar chosen by its number, 0 to 7, or null.</summary>
        public int? Choose;

        /// <summary>Steps along the quick bar by the wheel or the D-pad: to the right, or below 0 to the left.</summary>
        public int Turn;
    }

    /// <summary>The hand on Blocks, on the player's own PC.</summary>
    public sealed class WorldHand
    {
        public WorldHand(WorldGuest guest, SavedCharacter character) { }

        public int Held { get; private set; }
        public Spot? Target { get; private set; }
        public Spot? Second { get; private set; }
        public Refusal Why { get; private set; }
        public double Progress { get; private set; }

        public Refusal Step(double seconds, HandInput input, Body player, IEnumerable<Body> others) => Refusal.None;
    }
}
