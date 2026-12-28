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
        /// <summary>The pairs found have just reached the goal: the stall's bell rings once, and the lost things bow.</summary>
        public event Action NightGoalReached;

        public bool IsGloveSlowed => Night.SlowedPlayers.Contains(Player);
        public float MoveSpeedScale => IsGloveSlowed ? WorldNight.GloveSlowScale : 1f;

        internal bool IsStallProtected(Spot spot) =>
            Night.Phase == NightPhase.Open && Night.Plot.Contains(spot);

        private bool HearOfNight(MessageKind kind, BinaryReader reader)
        {
            if (kind == MessageKind.NightState)
            {
                NightState before = Night;
                Night = Messages.ReadAll(reader, NightState.Read);
                // The moment itself: whoever comes in later hears of the count, and no bell.
                if (before.Phase == NightPhase.Open && before.PairsScored < Night.Goal && Night.PairsScored >= Night.Goal
                    && Night.PairsScored > before.PairsScored)
                    NightGoalReached?.Invoke();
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
