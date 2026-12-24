using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>The line one strike of the Low Note runs along, and what it does there.</summary>
    public sealed class NoteLine
    {
        /// <summary>Where the dust jumps: from the start to the end, along the floor or straight.</summary>
        public IReadOnlyList<(float X, float Y)> Path => throw new NotImplementedException();
        /// <summary>Whether it runs in the floor you stand on.</summary>
        public bool InFloor => throw new NotImplementedException();
        public int Damage => throw new NotImplementedException();

        public bool Strikes(Body target) => throw new NotImplementedException();

        /// <summary>A boss takes half where no clear line leads from your middle to any part of it.</summary>
        public int DamageOn(World world, Body target, bool boss) => throw new NotImplementedException();
    }

    /// <summary>
    /// The Low Note (docs/sandbox/first-weapons.md, section 8). Every PC works out the line and the answer of a hollow
    /// from its own Blocks and the blow alone.
    /// </summary>
    public static class LowNote
    {
        /// <summary>A Block this near means full strength, and the note goes on this far from its face.</summary>
        public const float Finds = 1.5f, Through = 5.5f;
        /// <summary>How far it runs where there is no Block to go through, and what it does there.</summary>
        public const float Air = 3f;
        public const int InAir = 13;
        public const float Wide = 1f;
        /// <summary>How far along its line it listens for a hollow, and how far from you it ever reads.</summary>
        public const int Listens = 10, Hears = 20;

        public static NoteLine Strike(World world, Blow blow) => throw new NotImplementedException();

        /// <summary>The Spots of the hollow that answers; none if none does. How many they are sets how low it sounds.</summary>
        public static IReadOnlyList<Spot> Listen(World world, Blow blow) => throw new NotImplementedException();
    }
}
