using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    // What players do to the calm lost things, and when two mates have found each other (#98, slice 2R-3). They move along
    // the ground only: each keeps its height.
    public sealed partial class WorldNight
    {
        public const float ShoveFar = 3f, ShoveSpeed = 15f, CarrySpeed = 12f, PullSpeed = 18f, PullStopsAt = 1.2f, PairsWithin = 1f;
        public const double ShoveCounts = 3, WaitSeconds = 8, PullSeconds = 0.5, PairSeconds = 0.5, BowSeconds = 1;
        // Room for the rounding of clock times.
        private const double Rounding = 1e-6;

        private sealed partial class TwinState
        {
            public float XBefore;
            public int? HeldBy, PulledBy, LastMovedBy;
            public float? ShoveTo;
            /// <summary>CountsUntil: so long is it one that LastMovedBy brought.</summary>
            public double PullUntil, WaitingUntil, CountsUntil, BowLeft;
            /// <summary>Of the first of a pair: since when the two are close, one of them brought.</summary>
            public double? CloseSince;

            public bool StandsStill => Mood != TwinMood.Calm || HeldBy != null || PulledBy != null || WaitingUntil > 0 || BowLeft > 0;

            public int? Mover(double at) => HeldBy ?? PulledBy ?? (LastMovedBy != null && at <= CountsUntil + Rounding ? LastMovedBy : null);
        }

        // Those that have found each other in this step: how many by then, and who brought them.
        private readonly List<(ushort Pairs, IReadOnlyList<int> Movers)> found = new List<(ushort, IReadOnlyList<int>)>();

        private TwinState Find(int twin) => twins.Find(one => one.Id == twin);

        internal IReadOnlyList<int> TwinIds => twins.Select(one => one.Id).ToList();

        /// <summary>Null also for one that is cross or lies there beaten: nothing touches it as a lost thing.</summary>
        internal Body? BodyOf(int twin) => Find(twin) is TwinState it && it.Mood == TwinMood.Calm ? new Body(it.X, it.Y, TwinSize, TwinSize) : (Body?)null;

        internal int? HolderOf(int twin) => Find(twin)?.HeldBy;

        internal static bool IsWithinThread(Area plot, Body holder, float most) => IsWithinDistance(plot, holder.X, holder.Y, most);

        /// <summary>A blow of this player. One that somebody holds stays in their hand.</summary>
        internal void Shove(int twin, int player, float fromX, bool facesRight, Area plot, double hostClock)
        {
            TwinState it = Find(twin);
            if (it == null || it.HeldBy != null || it.Mood != TwinMood.Calm)
                return;
            bool right = it.X == fromX ? facesRight : it.X > fromX;
            it.ShoveTo = Inside(plot, it.X + (right ? ShoveFar : -ShoveFar));
            it.PulledBy = null;
            it.WaitingUntil = it.BowLeft = 0;
            it.LastMovedBy = player;
            it.CountsUntil = hostClock + ShoveCounts;
        }

        internal void Hold(int twin, int player)
        {
            TwinState it = Find(twin);
            Take(it);
            it.HeldBy = player;
        }

        internal void Pull(int twin, int player, double hostClock)
        {
            TwinState it = Find(twin);
            Take(it);
            it.PulledBy = player;
            it.PullUntil = hostClock + PullSeconds;
        }

        private static void Take(TwinState it)
        {
            it.HeldBy = it.PulledBy = null;
            it.ShoveTo = null;
            it.WaitingUntil = it.BowLeft = 0;
        }

        /// <summary>The thread of this player on it is over, however it ended. False if it was not theirs.</summary>
        internal bool LetGo(int twin, int player, double hostClock)
        {
            TwinState it = Find(twin);
            if (it?.HeldBy != player)
                return false;
            Waits(it, player, hostClock);
            return true;
        }

        // It counts as brought while it waits, and not a moment longer.
        private static void Waits(TwinState it, int player, double hostClock)
        {
            it.HeldBy = it.PulledBy = null;
            it.LastMovedBy = player;
            it.WaitingUntil = it.CountsUntil = hostClock + WaitSeconds;
        }

        private bool EndWaits(double hostClock)
        {
            bool changed = false;
            foreach (TwinState it in twins)
                if (it.WaitingUntil > 0 && hostClock >= it.WaitingUntil - Rounding)
                {
                    it.WaitingUntil = 0;
                    changed = true;
                }
            return changed;
        }

        // Whether it does not walk by itself in this step.
        private static bool IsMoved(TwinState it, Area plot, IReadOnlyList<(int Player, Body Body)> standing, double hostClock,
            double passed, ref bool anyMoved)
        {
            if (it.HeldBy is int holder)
            {
                if (BodyOf(standing, holder) is Body hand)
                    anyMoved |= Goes(it, Inside(plot, hand.X), CarrySpeed, passed);
                return true;
            }
            if (it.PulledBy is int puller)
            {
                anyMoved = true;
                if (BodyOf(standing, puller) is Body to)
                {
                    // Not past the moment at which the pull is over.
                    double pulls = Math.Min(passed, Math.Max(0, it.PullUntil - (hostClock - passed)));
                    float away = it.X - to.X;
                    float goal = Math.Abs(away) <= PullStopsAt ? it.X : Inside(plot, to.X + Math.Sign(away) * PullStopsAt);
                    Goes(it, goal, PullSpeed, pulls);
                    if (it.X != goal && hostClock < it.PullUntil - Rounding)
                        return true;
                }
                Waits(it, puller, hostClock);
                return true;
            }
            if (it.ShoveTo is float end)
            {
                anyMoved |= Goes(it, end, ShoveSpeed, passed, turns: false);
                if (Math.Abs(it.X - end) < 1e-3f)
                    it.ShoveTo = null;
                return true;
            }
            if (!it.StandsStill)
                return false;
            it.BowLeft = Math.Max(0, it.BowLeft - passed);
            return true;
        }

        // Whether it moved.
        private static bool Goes(TwinState it, float to, float speed, double passed, bool turns = true)
        {
            float step = speed * (float)passed, x = Math.Abs(to - it.X) <= step ? to : it.X + Math.Sign(to - it.X) * step;
            if (x == it.X)
                return false;
            if (turns)
                it.FacesRight = x > it.X;
            it.X = x;
            return true;
        }

        private static float Inside(Area plot, float x) =>
            Math.Max(plot.X + TwinSize / 2f, Math.Min(plot.X + PlotWidth - TwinSize / 2f, x));

        private static Body? BodyOf(IReadOnlyList<(int Player, Body Body)> standing, int player)
        {
            for (int i = 0; i < standing.Count; i++)
                if (standing[i].Player == player)
                    return standing[i].Body;
            return null;
        }

        // Whether a pair has found each other. Two that nobody brought walk past each other.
        private bool StepPairs(double hostClock)
        {
            bool any = false;
            for (int i = 0; i < twins.Count; i++)
            {
                TwinState one = twins[i];
                TwinState mate = twins.Find(other => other.PairId == one.PairId && other.Id > one.Id);
                if (mate == null)
                    continue;
                if (one.Mood == TwinMood.Cross || mate.Mood == TwinMood.Cross)
                {
                    one.CloseSince = null;
                    continue;
                }
                bool close = Math.Abs(one.X - mate.X) <= PairsWithin;
                bool brought = one.Mover(hostClock) != null || mate.Mover(hostClock) != null;
                if (!close)
                    one.CloseSince = null;
                else if (brought)
                    one.CloseSince ??= hostClock;
                // What has begun goes on, also when the time of whoever brought them is up.
                double from = one.CloseSince ?? hostClock;
                if (!(brought && Touched(one, mate)) && !(one.CloseSince != null && hostClock - from >= PairSeconds - Rounding))
                    continue;
                Finds(one, mate, from);
                any = true;
                i--;
            }
            return any;
        }

        // Anywhere on their way in this step. They are of one kind, so at one height.
        private static bool Touched(TwinState one, TwinState mate)
        {
            float before = one.XBefore - mate.XBefore, after = one.X - mate.X;
            return before * after <= 0 || Math.Min(Math.Abs(before), Math.Abs(after)) < TwinSize;
        }

        private void Finds(TwinState one, TwinState mate, double from)
        {
            var movers = new[] { one.Mover(from), mate.Mover(from) }.Where(who => who != null).Select(who => who.Value).Distinct().ToList();
            twins.Remove(one);
            twins.Remove(mate);
            PairsScored++;
            found.Add((PairsScored, movers));
            // The moment itself, not every pair after it.
            if (PairsScored == Goal)
                foreach (TwinState free in twins)
                    if (free.HeldBy == null && free.Mood == TwinMood.Calm)
                        free.BowLeft = BowSeconds;
        }

        internal IReadOnlyList<(ushort Pairs, IReadOnlyList<int> Movers)> TakeFound()
        {
            if (found.Count == 0)
                return Array.Empty<(ushort, IReadOnlyList<int>)>();
            var all = found.ToList();
            found.Clear();
            return all;
        }
    }
}
