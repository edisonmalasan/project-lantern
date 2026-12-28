using System;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    // Night of Lost Things state & notices on a Guest's PC (#98, slices 2R-1 & 2R-2).
    public sealed partial class WorldGuest
    {
        public NightState Night { get; private set; }
        public event Action<NightNotice> NightNoticed;

        public bool IsGloveSlowed => Night.SlowedPlayers.Contains(Player);
        public float MoveSpeedScale => IsGloveSlowed ? WorldNight.GloveSlowScale : 1f;

        internal bool IsStallProtected(Spot spot) =>
            Night.Phase == NightPhase.Open && Night.Plot.Contains(spot);

        private bool HearOfNight(MessageKind kind, BinaryReader reader)
        {
            if (kind == MessageKind.NightState)
            {
                Night = Messages.ReadAll(reader, NightState.Read);
                return true;
            }
            if (kind == MessageKind.NightNotice)
            {
                NightNotice notice = Messages.ReadAll(reader, NightNotice.Read);
                NightNoticed?.Invoke(notice);
                return true;
            }
            return false;
        }
    }
}
