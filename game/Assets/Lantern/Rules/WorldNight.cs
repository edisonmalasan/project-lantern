using System;
using System.IO;

namespace Lantern.Rules
{
    /// <summary>The phase of a Night of Lost Things (#98). The numbers are sent and saved: never change one.</summary>
    public enum NightPhase : byte
    {
        None = 0,
        Warning = 1,
        Open = 2
    }

    /// <summary>Why a scheduled Night of Lost Things is held back (#98, WaitBoss checked last). Never change a number.</summary>
    public enum NightWaitReason : byte
    {
        None = 0,
        WaitFloor = 1,
        WaitAir = 2,
        WaitBuilt = 3,
        WaitBoss = 4
    }

    /// <summary>One-shot Night notices from Host to Guests (#98). Never change a number.</summary>
    public enum NightNoticeKind : byte
    {
        Warning = 1,
        BlockedAtWarning = 2,
        BlockedAtDim = 3,
        Opened = 4,
        FirstCross = 5,
        Dawn = 6
    }

    /// <summary>A one-shot notice of the Night of Lost Things. Never replayed to late joiners.</summary>
    public readonly struct NightNotice : IEquatable<NightNotice>
    {
        public readonly NightNoticeKind Kind;
        public readonly NightWaitReason Reason;
        public readonly ushort PairsScored;

        public NightNotice(NightNoticeKind kind, NightWaitReason reason = NightWaitReason.None, ushort pairsScored = 0)
        {
            Kind = kind;
            Reason = reason;
            PairsScored = pairsScored;
        }

        internal void Write(BinaryWriter writer)
        {
            writer.Write((byte)Kind);
            writer.Write((byte)Reason);
            writer.Write(PairsScored);
        }

        internal static NightNotice Read(BinaryReader reader)
        {
            var kind = (NightNoticeKind)Messages.ReadUpTo(reader, (int)NightNoticeKind.Dawn);
            if (kind < NightNoticeKind.Warning)
                throw new InvalidDataException("There is no such Night notice.");
            var reason = (NightWaitReason)Messages.ReadUpTo(reader, (int)NightWaitReason.WaitBoss);
            bool blocked = kind == NightNoticeKind.BlockedAtWarning || kind == NightNoticeKind.BlockedAtDim;
            if (blocked ? reason == NightWaitReason.None : reason != NightWaitReason.None)
                throw new InvalidDataException("That Night notice has the wrong reason.");
            ushort pairsScored = reader.ReadUInt16();
            if (kind != NightNoticeKind.Dawn && pairsScored != 0)
                throw new InvalidDataException("That Night notice carries no pairs.");
            return new NightNotice(kind, reason, pairsScored);
        }

        public bool Equals(NightNotice other) => Kind == other.Kind && Reason == other.Reason && PairsScored == other.PairsScored;
        public override bool Equals(object other) => other is NightNotice notice && Equals(notice);
        public override int GetHashCode() => HashCode.Combine(Kind, Reason, PairsScored);
        public static bool operator ==(NightNotice a, NightNotice b) => a.Equals(b);
        public static bool operator !=(NightNotice a, NightNotice b) => !a.Equals(b);
        public override string ToString() => Reason != NightWaitReason.None ? $"{Kind} ({Reason})"
            : Kind == NightNoticeKind.Dawn ? $"{Kind} ({PairsScored})" : Kind.ToString();
    }

    /// <summary>Snapshot of the Night of Lost Things on each PC (#98, slice 2R-1).</summary>
    public readonly struct NightState : IEquatable<NightState>
    {
        public readonly NightPhase Phase;
        public readonly Area Plot;
        public readonly ushort Goal;

        public NightState(NightPhase phase, Area plot, ushort goal)
        {
            Phase = phase;
            Plot = plot;
            Goal = goal;
        }

        internal void Write(BinaryWriter writer)
        {
            writer.Write((byte)Phase);
            writer.Write(Plot.X);
            writer.Write(Plot.Y);
            writer.Write(Plot.Width);
            writer.Write(Plot.Height);
            writer.Write(Goal);
        }

        internal static NightState Read(BinaryReader reader)
        {
            var phase = (NightPhase)Messages.ReadUpTo(reader, (int)NightPhase.Open);
            var plot = new Area(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
            bool emptyPlot = plot.Width == 0 && plot.Height == 0 && plot.X == 0 && plot.Y == 0;
            bool validPlot = plot.X >= 0 && plot.Y >= 0 && plot.Width == WorldNight.PlotWidth && plot.Height == WorldNight.PlotHeight;
            if (phase != NightPhase.None ? !validPlot : !(emptyPlot || validPlot))
                throw new InvalidDataException("That Night state has an impossible plot.");
            ushort goal = reader.ReadUInt16();
            bool validGoal = phase == NightPhase.Open ? goal >= 20 && goal <= 50 && goal % 10 == 0 : goal == 0;
            if (!validGoal)
                throw new InvalidDataException("That Night state has an impossible goal.");
            return new NightState(phase, plot, goal);
        }

        public bool Equals(NightState other) =>
            Phase == other.Phase && Plot.X == other.Plot.X && Plot.Y == other.Plot.Y
            && Plot.Width == other.Plot.Width && Plot.Height == other.Plot.Height && Goal == other.Goal;
        public override bool Equals(object other) => other is NightState state && Equals(state);
        public override int GetHashCode() => HashCode.Combine(Phase, Plot.X, Plot.Y, Plot.Width, Plot.Height, Goal);
        public static bool operator ==(NightState a, NightState b) => a.Equals(b);
        public static bool operator !=(NightState a, NightState b) => !a.Equals(b);
    }

    /// <summary>
    /// Schedule, plot checks, plot protection and dawn cleanup for the Night of Lost Things (#98, slice 2R-1;
    /// docs/sandbox/ticket-night-of-lost-things.md).
    /// </summary>
    public sealed class WorldNight
    {
        public const int PlotWidth = 30, PlotHeight = 15, StallWidth = 6, StallHeight = 6, StallOffsetX = 12, StallOffsetY = 1;
        public const double WarningSeconds = 60, BossWaitSeconds = 3 * 60, BuiltKeepClear = 10;
        private const int CooldownDays = 3, BrightOdds = 6, ChanceStep = 70;
        private const char Mark = 'N';

        public bool FirstNightDone { get; private set; }
        public long? FirstNightDay { get; private set; }
        public long? LastNightDay { get; private set; }
        public long TonightRolledDay { get; private set; } = -1;
        public bool TonightHasNight { get; private set; }
        public bool NightPending { get; private set; }
        public NightPhase Phase { get; private set; }
        public byte PeakPlayers { get; private set; }

        private long warningLookedDay = -1, dimLookedDay = -1, bossWaitedDay = -1;

        public static ushort GoalFor(int players) => (ushort)(10 + 10 * Math.Max(1, Math.Min(4, players)));

        public static Area StallOf(Area plot) => new Area(plot.X + StallOffsetX, plot.Y + StallOffsetY, StallWidth, StallHeight);

        /// <summary>Whether tonight's Bright roll / schedule means a Night will try to open at this Dim (seam for 3M).</summary>
        public bool WillRunTonight(WorldClock clock) =>
            !clock.IsDim && IsScheduledOn(clock.Day);

        internal bool HoldsClock(WorldClock clock, bool hasPlot) =>
            hasPlot && (Phase != NightPhase.None
                || (!clock.IsDim && clock.IntoDay >= WorldClock.BrightLasts - WarningSeconds && IsScheduledOn(clock.Day)));

        internal NightState Snapshot(Area? stallPlot) =>
            new NightState(Phase, stallPlot ?? default, Phase == NightPhase.Open ? GoalFor(PeakPlayers) : (ushort)0);

        private bool IsScheduledOn(long day) =>
            NightPending || (!FirstNightDone && FirstNightDay == day) || (TonightRolledDay == day && TonightHasNight);

        internal bool GrowPeakPlayers(int standingPlayers)
        {
            if (Phase != NightPhase.Open)
                return false;
            byte next = (byte)Math.Max(1, Math.Min(4, standingPlayers));
            if (next <= PeakPlayers)
                return false;
            PeakPlayers = next;
            return true;
        }

        internal static NightWaitReason PlotProblem(World world, WorldObjects objects, Area plot, bool isBossFighting)
        {
            for (int x = plot.X; x <= plot.Right; x++)
            {
                var floor = new Spot(x, plot.Y);
                Block block = world[floor];
                if (!block.HoldsThread || block.Shape != BlockShape.Full)
                    return NightWaitReason.WaitFloor;
            }
            for (int y = plot.Y + 1; y <= plot.Top; y++)
                for (int x = plot.X; x <= plot.Right; x++)
                {
                    var spot = new Spot(x, y);
                    if (world[spot].Kind != BlockKind.None || !objects.IsFree(spot))
                        return NightWaitReason.WaitAir;
                }

            Area stall = StallOf(plot);
            int limit = (int)BuiltKeepClear;
            int minY = Math.Max(0, stall.Y - limit), maxY = Math.Min(world.Height - 1, stall.Top + limit);
            int minX = Math.Max(0, stall.X - limit), maxX = Math.Min(world.Width - 1, stall.Right + limit);
            for (int y = minY; y <= maxY; y++)
                for (int x = minX; x <= maxX; x++)
                {
                    var spot = new Spot(x, y);
                    if (plot.Contains(spot))
                        continue;
                    int nx = Math.Max(stall.X, Math.Min(stall.Right, x));
                    int ny = Math.Max(stall.Y, Math.Min(stall.Top, y));
                    int dx = x - nx, dy = y - ny;
                    if (dx * dx + dy * dy > limit * limit)
                        continue;
                    Block block = world[spot];
                    if (block.IsPlaced || WallType.Of(block.Wall).IsBuilt
                        || (objects[spot] is WorldObject it && !it.IsOfTheWorld)
                        || objects.Lamps.Takes(spot) || objects.Boxes.Takes(spot))
                        return NightWaitReason.WaitBuilt;
                }

            return isBossFighting ? NightWaitReason.WaitBoss : NightWaitReason.None;
        }

        internal (bool StateChanged, NightNotice? Notice) Step(World world, WorldObjects objects, WorldClock clock,
            WorldBosses bosses, Area? stallPlot, ulong seed, bool isBossFighting, int standingPlayers)
        {
            if (stallPlot == null)
                return (false, null);
            Area plot = stallPlot.Value;

            if (Phase == NightPhase.Open)
            {
                if (!clock.IsDim)
                {
                    Phase = NightPhase.None;
                    FirstNightDone = true;
                    PeakPlayers = 0;
                    return (true, new NightNotice(NightNoticeKind.Dawn));
                }
                return (false, null);
            }

            if (!bosses.WasBeaten(Hush.Number))
                return (false, null);

            if (FirstNightDay == null)
            {
                FirstNightDay = bosses.BeatenOn(Hush.Number).Value + (bosses.FirstWonInDim(Hush.Number) ? 2 : 1);
                if (!FirstNightDone && (clock.Day > FirstNightDay.Value || (clock.Day == FirstNightDay.Value && clock.IsDim)))
                    NightPending = true;
            }

            if (!clock.IsDim && clock.Day != TonightRolledDay)
            {
                TonightRolledDay = clock.Day;
                if (NightPending || (!FirstNightDone && clock.Day == FirstNightDay))
                    TonightHasNight = true;
                else if (LastNightDay != null && clock.Day >= LastNightDay.Value + CooldownDays)
                    TonightHasNight = new Chance(seed, unchecked((int)clock.Day), ChanceStep).OneIn(BrightOdds);
                else
                    TonightHasNight = false;
            }

            if (!clock.IsDim && clock.IntoDay >= WorldClock.BrightLasts - WarningSeconds)
            {
                if (IsScheduledOn(clock.Day) && warningLookedDay != clock.Day)
                {
                    warningLookedDay = clock.Day;
                    NightWaitReason why = PlotProblem(world, objects, plot, isBossFighting);
                    if (why == NightWaitReason.None)
                    {
                        Phase = NightPhase.Warning;
                        return (true, new NightNotice(NightNoticeKind.Warning));
                    }
                    return (false, new NightNotice(NightNoticeKind.BlockedAtWarning, why));
                }
                return (false, null);
            }

            if (clock.IsDim)
            {
                bool due = Phase == NightPhase.Warning || IsScheduledOn(clock.Day);
                if (due && dimLookedDay != clock.Day)
                {
                    double dimSeconds = clock.IntoDay - WorldClock.BrightLasts;
                    if (bossWaitedDay == clock.Day)
                    {
                        if (dimSeconds > BossWaitSeconds)
                        {
                            dimLookedDay = clock.Day;
                            return (false, new NightNotice(NightNoticeKind.BlockedAtDim, NightWaitReason.WaitBoss));
                        }
                        if (isBossFighting)
                            return (false, null);
                    }
                    else if (dimSeconds > BossWaitSeconds)
                    {
                        dimLookedDay = clock.Day;
                        bool wasNotNone = Phase != NightPhase.None;
                        Phase = NightPhase.None;
                        NightPending = true;
                        TonightHasNight = false;
                        return (wasNotNone, null);
                    }
                    NightWaitReason reason = PlotProblem(world, objects, plot, isBossFighting);
                    if (reason == NightWaitReason.None)
                    {
                        dimLookedDay = clock.Day;
                        Phase = NightPhase.Open;
                        LastNightDay = clock.Day;
                        NightPending = false;
                        TonightHasNight = false;
                        PeakPlayers = (byte)Math.Max(1, Math.Min(4, standingPlayers));
                        return (true, new NightNotice(NightNoticeKind.Opened));
                    }
                    if (reason == NightWaitReason.WaitBoss && dimSeconds <= BossWaitSeconds)
                    {
                        bool wasNotNone = Phase != NightPhase.None;
                        bossWaitedDay = clock.Day;
                        Phase = NightPhase.None;
                        NightPending = true;
                        TonightHasNight = false;
                        return (wasNotNone, null);
                    }
                    dimLookedDay = clock.Day;
                    bool cleared = Phase != NightPhase.None;
                    Phase = NightPhase.None;
                    NightPending = true;
                    TonightHasNight = false;
                    return (cleared, new NightNotice(NightNoticeKind.BlockedAtDim, reason));
                }
            }

            return (false, null);
        }

        public byte[] Pack() => PackedRecord.Write(Mark, writer =>
        {
            writer.Write(FirstNightDone);
            writer.Write(FirstNightDay ?? -1);
            writer.Write(LastNightDay ?? -1);
            writer.Write(TonightRolledDay);
            writer.Write(TonightHasNight);
            writer.Write(NightPending);
            writer.Write((byte)Phase);
            writer.Write(PeakPlayers);
            writer.Write(warningLookedDay);
            writer.Write(dimLookedDay);
        });

        public void Unpack(byte[] packed)
        {
            (bool firstDone, long? firstDay, long? lastDay, long rolledDay, bool tonight, bool pending,
                NightPhase phase, byte peak, long warnDay, long dimDay) = PackedRecord.Read(packed, Mark, reader =>
            {
                bool fDone = PackedRecord.ReadYesOrNo(reader);
                long fDay = reader.ReadInt64();
                long lDay = reader.ReadInt64();
                long rDay = reader.ReadInt64();
                bool tHas = PackedRecord.ReadYesOrNo(reader);
                bool pend = PackedRecord.ReadYesOrNo(reader);
                var p = (NightPhase)Messages.ReadUpTo(reader, (int)NightPhase.Open);
                byte pk = reader.ReadByte();
                long wDay = reader.ReadInt64();
                long dDay = reader.ReadInt64();
                if (fDay < -1 || lDay < -1 || rDay < -1 || wDay < -1 || dDay < -1)
                    throw new InvalidDataException("A Night day is below -1.");
                if (p == NightPhase.Open ? (pk < 1 || pk > 4) : pk != 0)
                    throw new InvalidDataException("A Night has an impossible player count.");
                return (fDone, fDay == -1 ? (long?)null : fDay, lDay == -1 ? (long?)null : lDay, rDay, tHas, pend, p, pk, wDay, dDay);
            });
            FirstNightDone = firstDone;
            FirstNightDay = firstDay;
            LastNightDay = lastDay;
            TonightRolledDay = rolledDay;
            TonightHasNight = tonight;
            NightPending = pending;
            Phase = phase;
            PeakPlayers = peak;
            warningLookedDay = warnDay;
            dimLookedDay = dimDay;
        }
    }
}
