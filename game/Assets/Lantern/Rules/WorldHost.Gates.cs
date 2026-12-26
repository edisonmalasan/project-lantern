using System;

namespace Lantern.Rules
{
    public sealed partial class WorldHost
    {
        /// <summary>Whether this Mob is cross.</summary>
        public Func<int, bool> IsCross { get; set; }
    }
}
