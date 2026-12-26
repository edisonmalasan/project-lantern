using System;
using System.IO;

namespace Lantern.Rules
{
    public sealed partial class WorldGuest
    {
        /// <summary>
        /// A blow reached a Mob that this player knows: from which side, and whether something it carries stopped it. For
        /// the picture and the sound only, and for anybody's blow. Burning is none.
        /// </summary>
        public event Action<int, MobSide, bool> MobHit;

        private void HearMobHit(BinaryReader reader)
        {
            (int mob, MobSide side, bool blocked) = Messages.ReadAll(reader, r =>
                (r.ReadInt32(), (MobSide)Messages.ReadUpTo(r, (int)MobSide.Below), PackedRecord.ReadYesOrNo(r)));
            if (side == 0)
                throw new InvalidDataException("A blow from nowhere.");
            if (mobs.ContainsKey(mob))
                MobHit?.Invoke(mob, side, blocked);
        }
    }
}
