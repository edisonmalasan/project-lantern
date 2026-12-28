using System;
using System.IO;

namespace Lantern.Rules
{
    // Night of Lost Things state & notices on a Guest's PC (#98, slice 2R-1).
    public sealed partial class WorldGuest
    {
        public NightState Night { get; private set; }
        public event Action<NightNotice> NightNoticed;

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
