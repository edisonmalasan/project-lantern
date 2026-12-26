using System;

namespace Lantern.Rules
{
    public sealed partial class WorldGuest
    {
        /// <summary>
        /// A blow reached a Mob that this player knows: from which side, and whether something it carries stopped it. For
        /// the picture and the sound only, and for anybody's blow. Burning is none.
        /// </summary>
        public event Action<int, MobSide, bool> MobHit;
    }
}
