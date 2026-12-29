using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>How a lost thing is minded (#98, slice 2R-4). The numbers are sent and saved: never change one.</summary>
    public enum TwinMood : byte
    {
        Calm = 0,
        /// <summary>Just beaten: it lies still, and nothing touches it.</summary>
        Calmed = 1,
        /// <summary>It is a Mob now.</summary>
        Cross = 2
    }

    // Boots and umbrellas that turned cross, and calming them. What they do as Mobs is in WorldHost.CrossTwins.cs.
    public sealed partial class WorldNight
    {
        public const double CalmSeconds = 2;

        private sealed partial class TwinState
        {
            public TwinMood Mood;
            /// <summary>Its Mob while it is cross.</summary>
            public int MobId;
            public double CalmedUntil;
            /// <summary>Beaten once in this Night: it gives nothing more.</summary>
            public bool ChanceSpent;
        }

        /// <summary>Some lost thing has turned cross in this Night.</summary>
        public bool CrossSeen { get; private set; }

        internal static float LeftOf(Area plot) => plot.X + TwinSize / 2;
        internal static float RightOf(Area plot) => plot.X + PlotWidth - TwinSize / 2;
        internal static float FloorOf(Area plot) => plot.Y + FloorTwinYOffset;
        internal static float TopOf(Area plot) => plot.Y + PlotHeight - TwinSize / 2;

        internal static bool CanCross(LostThingKind kind) => kind == LostThingKind.Boot || kind == LostThingKind.Umbrella;

        internal bool IsCross(int twin) => Find(twin)?.Mood == TwinMood.Cross;

        /// <summary>Those that are cross and no Mob yet: just turned, or from an opened World.</summary>
        internal IReadOnlyList<(int Twin, LostThingKind Kind, float X, float Y, bool FacesRight)> CrossWithoutMob()
        {
            var all = new List<(int, LostThingKind, float, float, bool)>();
            foreach (TwinState it in twins)
                if (it.Mood == TwinMood.Cross && it.MobId == 0)
                    all.Add((it.Id, it.Kind, it.X, it.Y, it.FacesRight));
            return all;
        }

        internal void IsMob(int twin, int mob)
        {
            Find(twin).MobId = mob;
            RefreshTwinViews();
        }

        // Its Mob is there now.
        internal void CrossIsAt(int twin, float x, float y, bool facesRight)
        {
            TwinState it = Find(twin);
            (it.X, it.Y, it.FacesRight) = (x, y, facesRight);
        }

        private void TurnsCross(TwinState it)
        {
            it.Mood = TwinMood.Cross;
            it.MobId = 0;
            it.CrossAt = it.TimerLeft = 0;
            it.ShoveTo = null;
            it.LastMovedBy = null;
        }

        /// <summary>The Mob of this one has no health left. True if this is its first time in this Night.</summary>
        internal bool Calms(int twin, float x, Area plot, double hostClock)
        {
            TwinState it = Find(twin);
            bool isFirst = !it.ChanceSpent;
            it.ChanceSpent = true;
            it.Mood = TwinMood.Calmed;
            it.MobId = 0;
            it.TimerLeft = CalmSeconds;
            it.CalmedUntil = hostClock + CalmSeconds;
            (it.X, it.Y) = (Inside(plot, x), FloorOf(plot));
            RefreshTwinViews();
            return isFirst;
        }

        // Whether it got up.
        private static bool LiesStill(TwinState it, Area plot, double hostClock)
        {
            // In an opened World only what is left is known.
            if (it.CalmedUntil == 0)
                it.CalmedUntil = hostClock + it.TimerLeft;
            it.TimerLeft = Math.Max(0, it.CalmedUntil - hostClock);
            if (hostClock < it.CalmedUntil - Rounding)
                return false;
            it.Mood = TwinMood.Calm;
            it.CalmedUntil = 0;
            it.TimerLeft = CrossSeconds;
            if (it.Kind == LostThingKind.Umbrella)
                it.Y = plot.Y + UmbrellaYOffset;
            return true;
        }
    }
}
