using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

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

    public enum LostThingKind : byte
    {
        Glove = 1,
        Hat = 2,
        OddKey = 3,
        Boot = 4,
        Umbrella = 5
    }

    /// <summary>One live lost thing twin during an open Night of Lost Things (#98, slice 2R-2).</summary>
    public readonly struct NightTwin : IEquatable<NightTwin>
    {
        public readonly int Id;
        public readonly int PairId;
        public readonly LostThingKind Kind;
        public readonly byte Stitch;
        public readonly float X, Y;
        public readonly bool FacesRight;
        public readonly double CrossAt;
        /// <summary>Whose thread is tied to it, if anybody's. The first player's number is 0, so nobody is null.</summary>
        public readonly int? HeldBy;
        /// <summary>Until then by the Host's clock it stands where somebody brought it. 0 if it does not wait.</summary>
        public readonly double WaitingUntil;
        public readonly TwinMood Mood;
        /// <summary>Its number in WorldGuest.Mobs while it is cross, else 0. Draw that Mob then, with this one's Stitch.</summary>
        public readonly int MobId;
        /// <summary>Until then by the Host's clock it lies there beaten. 0 if it does not.</summary>
        public readonly double CalmedUntil;

        public NightTwin(int id, int pairId, LostThingKind kind, byte stitch, float x, float y, bool facesRight, double crossAt = 0,
            int? heldBy = null, double waitingUntil = 0, TwinMood mood = TwinMood.Calm, int mobId = 0, double calmedUntil = 0)
        {
            Id = id;
            PairId = pairId;
            Kind = kind;
            Stitch = stitch;
            X = x;
            Y = y;
            FacesRight = facesRight;
            CrossAt = crossAt;
            HeldBy = heldBy;
            WaitingUntil = waitingUntil;
            Mood = mood;
            MobId = mobId;
            CalmedUntil = calmedUntil;
        }

        public bool Equals(NightTwin other) =>
            Id == other.Id && PairId == other.PairId && Kind == other.Kind && Stitch == other.Stitch
            && X == other.X && Y == other.Y && FacesRight == other.FacesRight && CrossAt == other.CrossAt
            && HeldBy == other.HeldBy && WaitingUntil == other.WaitingUntil && Mood == other.Mood && MobId == other.MobId
            && CalmedUntil == other.CalmedUntil;

        public override bool Equals(object other) => other is NightTwin twin && Equals(twin);
        public override int GetHashCode() => HashCode.Combine(Id, PairId, Kind, Stitch, X, Y, FacesRight, CrossAt);
        public static bool operator ==(NightTwin a, NightTwin b) => a.Equals(b);
        public static bool operator !=(NightTwin a, NightTwin b) => !a.Equals(b);
    }

    /// <summary>Snapshot of the Night of Lost Things on each PC (#98, slices 2R-1 &amp; 2R-2).</summary>
    public readonly struct NightState : IEquatable<NightState>
    {
        public readonly NightPhase Phase;
        public readonly Area Plot;
        public readonly ushort Goal;
        public readonly IReadOnlyList<NightTwin> Twins;
        public readonly IReadOnlyList<int> SlowedPlayers;
        /// <summary>So many pairs have found each other in this Night.</summary>
        public readonly ushort PairsScored;
        /// <summary>Some lost thing has turned cross in this Night: the line about it was said.</summary>
        public readonly bool CrossSeen;
        /// <summary>
        /// When it opened, by the Host's clock. Null outside an open Night, and in a World that was closed and opened since:
        /// then it began long ago.
        /// </summary>
        public readonly double? OpenedAt;

        /// <summary>What the stall has no more of for whom in this Night: which player, and which thing they bought.</summary>
        public readonly IReadOnlyList<(int Player, ItemKind Kind)> Sold;

        // Four players, and three places at the stall.
        private const int MostSold = 12;

        /// <summary>So long after it opened the line with the side of the stall is shown, also to whoever joins.</summary>
        public const double StartLineSeconds = 10;

        /// <summary>Whether that line shows now, by the Host's clock.</summary>
        public bool ShowsStart(double now) => OpenedAt is double opened && now < opened + StartLineSeconds;

        public NightState(NightPhase phase, Area plot, ushort goal,
            IReadOnlyList<NightTwin> twins = null, IReadOnlyList<int> slowedPlayers = null, ushort pairsScored = 0,
            bool crossSeen = false, double? openedAt = null, IReadOnlyList<(int, ItemKind)> sold = null)
        {
            Phase = phase;
            Plot = plot;
            Goal = goal;
            Twins = twins ?? Array.Empty<NightTwin>();
            SlowedPlayers = slowedPlayers ?? Array.Empty<int>();
            PairsScored = pairsScored;
            CrossSeen = crossSeen;
            OpenedAt = openedAt;
            Sold = sold ?? Array.Empty<(int, ItemKind)>();
        }

        internal void Write(BinaryWriter writer)
        {
            writer.Write((byte)Phase);
            writer.Write(Plot.X);
            writer.Write(Plot.Y);
            writer.Write(Plot.Width);
            writer.Write(Plot.Height);
            writer.Write(Goal);
            writer.Write(PairsScored);
            writer.Write(CrossSeen);
            writer.Write(OpenedAt.HasValue);
            if (OpenedAt is double opened)
                writer.Write(opened);
            IReadOnlyList<NightTwin> liveTwins = Twins ?? Array.Empty<NightTwin>();
            writer.Write((byte)liveTwins.Count);
            for (int i = 0; i < liveTwins.Count; i++)
            {
                NightTwin t = liveTwins[i];
                writer.Write(t.Id);
                writer.Write(t.PairId);
                writer.Write((byte)t.Kind);
                writer.Write(t.Stitch);
                writer.Write(t.X);
                writer.Write(t.Y);
                writer.Write(t.FacesRight);
                writer.Write(t.CrossAt);
                writer.Write(t.HeldBy.HasValue);
                if (t.HeldBy is int holder)
                    writer.Write(holder);
                writer.Write(t.WaitingUntil);
                writer.Write((byte)t.Mood);
                writer.Write(t.MobId);
                writer.Write(t.CalmedUntil);
            }
            IReadOnlyList<int> slowed = SlowedPlayers ?? Array.Empty<int>();
            writer.Write((byte)slowed.Count);
            for (int i = 0; i < slowed.Count; i++)
                writer.Write(slowed[i]);
            writer.Write((byte)Sold.Count);
            foreach ((int player, ItemKind kind) in Sold)
            {
                writer.Write(player);
                writer.Write((ushort)kind);
            }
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
            ushort pairsScored = reader.ReadUInt16();
            if (phase != NightPhase.Open && pairsScored > 0)
                throw new InvalidDataException("Pairs are only found in an open Night.");
            bool crossSeen = PackedRecord.ReadYesOrNo(reader);
            if (phase != NightPhase.Open && crossSeen)
                throw new InvalidDataException("Nothing turns cross outside an open Night.");
            double? openedAt = PackedRecord.ReadYesOrNo(reader) ? Messages.ReadTime(reader) : (double?)null;
            if (openedAt.HasValue && (phase != NightPhase.Open || openedAt < 0))
                throw new InvalidDataException("That Night opened at an impossible time.");

            byte twinCount = Messages.ReadUpTo(reader, WorldNight.MaxLivePairs * 2);
            if (phase != NightPhase.Open && twinCount > 0)
                throw new InvalidDataException("A Night has twins outside an open Night.");
            var twins = twinCount == 0 ? Array.Empty<NightTwin>() : new NightTwin[twinCount];
            for (int i = 0; i < twinCount; i++)
            {
                int id = reader.ReadInt32();
                int pairId = reader.ReadInt32();
                if (id <= 0 || pairId <= 0)
                    throw new InvalidDataException("A Night twin has an impossible id.");
                var kind = (LostThingKind)Messages.ReadUpTo(reader, (int)LostThingKind.Umbrella);
                if (kind < LostThingKind.Glove)
                    throw new InvalidDataException("A Night twin has an unknown kind.");
                byte stitch = Messages.ReadUpTo(reader, WorldNight.MaxLivePairs - 1);
                float x = Messages.ReadNumber(reader);
                float y = Messages.ReadNumber(reader);
                bool facesRight = PackedRecord.ReadYesOrNo(reader);
                double crossAt = Messages.ReadTime(reader);
                bool canCross = kind == LostThingKind.Boot || kind == LostThingKind.Umbrella;
                if (crossAt < 0 || (!canCross && crossAt != 0))
                    throw new InvalidDataException("A Night twin has an impossible crossing time.");
                int? heldBy = PackedRecord.ReadYesOrNo(reader) ? reader.ReadInt32() : (int?)null;
                double waitingUntil = Messages.ReadTime(reader);
                if (waitingUntil < 0 || heldBy.HasValue && waitingUntil != 0)
                    throw new InvalidDataException("A Night twin waits, or it is held.");
                var mood = (TwinMood)Messages.ReadUpTo(reader, (int)TwinMood.Cross);
                int mobId = reader.ReadInt32();
                double calmedUntil = Messages.ReadTime(reader);
                if (mood != TwinMood.Calm && (!crossSeen || !canCross || crossAt != 0 || heldBy.HasValue || waitingUntil != 0))
                    throw new InvalidDataException("A Night twin that is not calm is only that.");
                if (mood == TwinMood.Cross ? mobId <= 0 : mobId != 0)
                    throw new InvalidDataException("A Night twin is a Mob while it is cross, and only then.");
                if (calmedUntil < 0 || mood != TwinMood.Calmed && calmedUntil != 0)
                    throw new InvalidDataException("A Night twin rests only after it was beaten.");
                twins[i] = new NightTwin(id, pairId, kind, stitch, x, y, facesRight, crossAt, heldBy, waitingUntil, mood, mobId, calmedUntil);
            }

            byte slowedCount = Messages.ReadUpTo(reader, 4);
            if (phase != NightPhase.Open && slowedCount > 0)
                throw new InvalidDataException("A Night has slowed players outside an open Night.");
            var slowed = slowedCount == 0 ? Array.Empty<int>() : new int[slowedCount];
            for (int i = 0; i < slowedCount; i++)
                slowed[i] = reader.ReadInt32();

            var sold = new (int, ItemKind)[Messages.ReadUpTo(reader, MostSold)];
            if (phase != NightPhase.Open && sold.Length > 0)
                throw new InvalidDataException("The stall sells only in an open Night.");
            for (int i = 0; i < sold.Length; i++)
            {
                int player = reader.ReadInt32();
                ItemKind kind = Item.Of((ItemKind)reader.ReadUInt16()).Kind;
                if (kind == ItemKind.None)
                    throw new InvalidDataException("Nobody bought that.");
                sold[i] = (player, kind);
            }

            return new NightState(phase, plot, goal, twins, slowed, pairsScored, crossSeen, openedAt, sold);
        }

        public bool Equals(NightState other)
        {
            if (Phase != other.Phase || Plot.X != other.Plot.X || Plot.Y != other.Plot.Y
                || Plot.Width != other.Plot.Width || Plot.Height != other.Plot.Height || Goal != other.Goal
                || PairsScored != other.PairsScored || CrossSeen != other.CrossSeen || OpenedAt != other.OpenedAt)
                return false;
            IReadOnlyList<NightTwin> aTwins = Twins ?? Array.Empty<NightTwin>();
            IReadOnlyList<NightTwin> bTwins = other.Twins ?? Array.Empty<NightTwin>();
            if (aTwins.Count != bTwins.Count)
                return false;
            for (int i = 0; i < aTwins.Count; i++)
                if (!aTwins[i].Equals(bTwins[i]))
                    return false;
            IReadOnlyList<int> aSlowed = SlowedPlayers ?? Array.Empty<int>();
            IReadOnlyList<int> bSlowed = other.SlowedPlayers ?? Array.Empty<int>();
            if (aSlowed.Count != bSlowed.Count)
                return false;
            for (int i = 0; i < aSlowed.Count; i++)
                if (aSlowed[i] != bSlowed[i])
                    return false;
            return (Sold ?? Array.Empty<(int, ItemKind)>()).SequenceEqual(other.Sold ?? Array.Empty<(int, ItemKind)>());
        }

        public override bool Equals(object other) => other is NightState state && Equals(state);
        public override int GetHashCode() =>
            HashCode.Combine(Phase, Plot.X, Plot.Y, Plot.Width, Plot.Height, Goal, Twins?.Count ?? 0, SlowedPlayers?.Count ?? 0);
        public static bool operator ==(NightState a, NightState b) => a.Equals(b);
        public static bool operator !=(NightState a, NightState b) => !a.Equals(b);
    }

    /// <summary>
    /// Schedule, plot checks, plot protection and dawn cleanup for the Night of Lost Things (#98, slice 2R-1;
    /// docs/sandbox/ticket-night-of-lost-things.md).
    /// </summary>
    public sealed partial class WorldNight
    {
        public const int PlotWidth = 30, PlotHeight = 15, StallWidth = 6, StallHeight = 6, StallOffsetX = 12, StallOffsetY = 1;
        public const double WarningSeconds = 60, BossWaitSeconds = 3 * 60, BuiltKeepClear = 10;
        public const int SlotCount = 5, MaxLivePairs = 5;
        public const double MinLowPopulationSeconds = 5.0, CrossSeconds = 30.0, GloveSlowSeconds = 1.0;
        public const float TwinSize = 0.9f, FloorTwinYOffset = 1.45f, UmbrellaYOffset = 2.5f;
        public const float MaxRangeNear = 25f, SyncRange = 100f, HatFleeRange = 3f, GloveSlowScale = 2f / 3f;
        private const int CooldownDays = 3, BrightOdds = 6, ChanceStep = 70, TwinsChanceStep = 71;
        private const char Mark = 'N';

        private sealed partial class TwinState
        {
            public readonly int Id, PairId;
            public readonly LostThingKind Kind;
            public readonly byte Stitch;
            public float X, Y;
            public bool FacesRight;
            public double CrossAt, TimerLeft;

            public TwinState(int id, int pairId, LostThingKind kind, byte stitch, float x, float y,
                bool facesRight, double crossAt, double timerLeft)
            {
                Id = id;
                PairId = pairId;
                Kind = kind;
                Stitch = stitch;
                X = x;
                Y = y;
                FacesRight = facesRight;
                CrossAt = crossAt;
                TimerLeft = timerLeft;
            }

            public NightTwin Snapshot() => new NightTwin(Id, PairId, Kind, Stitch, X, Y, FacesRight, CrossAt, HeldBy, WaitingUntil,
                Mood, MobId, CalmedUntil);
        }

        public bool FirstNightDone { get; private set; }
        public long? FirstNightDay { get; private set; }
        public long? LastNightDay { get; private set; }
        public long TonightRolledDay { get; private set; } = -1;
        public bool TonightHasNight { get; private set; }
        public bool NightPending { get; private set; }
        public NightPhase Phase { get; private set; }
        public byte PeakPlayers { get; private set; }
        public ushort Goal => Phase == NightPhase.Open ? GoalFor(PeakPlayers) : (ushort)0;
        public ushort PairsSpawned { get; private set; }
        /// <summary>So many pairs have found each other in this Night.</summary>
        public ushort PairsScored { get; private set; }
        public int NextSlotLetter { get; private set; }
        public double NextPairIn { get; private set; }
        public bool HasHeldArrival => heldArrivals > 0;
        public IReadOnlyList<NightTwin> Twins => twinViews;

        private long warningLookedDay = -1, dimLookedDay = -1, bossWaitedDay = -1;
        private int heldArrivals, nextPairId = 1, nextTwinId = 1, consecutiveSameKind;
        private bool hadCrossable;
        private LostThingKind? lastKind;
        private readonly List<TwinState> twins = new List<TwinState>();
        private readonly List<NightTwin> twinViews = new List<NightTwin>();
        private readonly SortedDictionary<int, double> slowedUntil = new SortedDictionary<int, double>();
        private readonly List<int> slowedPlayers = new List<int>();

        public static ushort GoalFor(int players) => (ushort)(10 + 10 * Math.Max(1, Math.Min(4, players)));

        public static double IntervalFor(int peakPlayers, ushort pairsSpawned)
        {
            int players = Math.Clamp(peakPlayers, 1, 4);
            ushort goal = GoalFor(players);
            if (players == 1 && pairsSpawned >= goal)
                return 10.0;
            return players switch
            {
                1 => 15.0,
                2 => 10.0,
                3 => 7.5,
                _ => 6.0
            };
        }

        public static Area StallOf(Area plot) => new Area(plot.X + StallOffsetX, plot.Y + StallOffsetY, StallWidth, StallHeight);

        public static (Area Left, Area Right) SlotFootprints(Area plot, int slot)
        {
            if (slot < 0 || slot >= SlotCount)
                throw new ArgumentOutOfRangeException(nameof(slot));
            return (new Area(plot.X + 8 - 2 * slot, plot.Y + 1, 2, 2),
                new Area(plot.X + 20 + 2 * slot, plot.Y + 1, 2, 2));
        }

        public double TimerLeftOf(int twinId)
        {
            for (int i = 0; i < twins.Count; i++)
                if (twins[i].Id == twinId)
                    return twins[i].TimerLeft;
            return 0;
        }

        public LostThingKind DrawNextKindForTest(Chance chance, int pairsAlreadySpawned, int crossableLivePairs,
            bool alreadyHadCrossable, LostThingKind? previousKind, int sameKindRun) =>
            DrawNextKind(chance, pairsAlreadySpawned, crossableLivePairs, alreadyHadCrossable, previousKind, sameKindRun);

        private static LostThingKind DrawNextKind(Chance chance, int pairsAlreadySpawned, int crossableLivePairs,
            bool alreadyHadCrossable, LostThingKind? previousKind, int sameKindRun)
        {
            bool allowCrossable = crossableLivePairs < 2;
            Span<LostThingKind> candidates = stackalloc LostThingKind[5];
            int count = 0;
            if (pairsAlreadySpawned == 2 && !alreadyHadCrossable && allowCrossable)
            {
                candidates[count++] = LostThingKind.Boot;
                candidates[count++] = LostThingKind.Umbrella;
            }
            else
            {
                candidates[count++] = LostThingKind.Glove;
                candidates[count++] = LostThingKind.Hat;
                candidates[count++] = LostThingKind.OddKey;
                if (allowCrossable)
                {
                    candidates[count++] = LostThingKind.Boot;
                    candidates[count++] = LostThingKind.Umbrella;
                }
            }

            if (previousKind is LostThingKind prev && sameKindRun >= 2)
            {
                for (int i = 0; i < count; i++)
                    if (candidates[i] == prev)
                    {
                        candidates[i] = candidates[count - 1];
                        count--;
                        break;
                    }
            }

            return candidates[chance.Range(0, count - 1)];
        }

        internal static bool IsWithinSyncRange(Area? stallPlot, Body? body) =>
            stallPlot is Area plot && body is Body seen && IsWithinDistance(plot, seen.X, seen.Y, SyncRange);

        private static bool IsWithinDistance(Area plot, float x, float y, float range)
        {
            float dx = x < plot.X ? plot.X - x : (x > plot.X + PlotWidth ? x - (plot.X + PlotWidth) : 0f);
            float dy = y < plot.Y ? plot.Y - y : (y > plot.Y + PlotHeight ? y - (plot.Y + PlotHeight) : 0f);
            return dx * dx + dy * dy <= range * range;
        }

        /// <summary>Whether tonight's Bright roll / schedule means a Night will try to open at this Dim (seam for 3M).</summary>
        public bool WillRunTonight(WorldClock clock) =>
            !clock.IsDim && IsScheduledOn(clock.Day);

        internal bool HoldsClock(WorldClock clock, bool hasPlot) =>
            hasPlot && (Phase != NightPhase.None
                || (!clock.IsDim && clock.IntoDay >= WorldClock.BrightLasts - WarningSeconds && IsScheduledOn(clock.Day)));

        // By the Host's clock, which begins anew in an opened World: so it is not saved.
        private double? openedAt;

        /// <summary>When it opened, by the Host's clock. Null while none is open, and in a World that was opened since.</summary>
        public double? OpenedAt => openedAt;

        internal NightState Snapshot(Area? stallPlot, IReadOnlyList<(int, ItemKind)> sold = null) =>
            new NightState(Phase, stallPlot ?? default, Goal, twinViews.ToArray(), slowedPlayers.ToArray(), PairsScored, CrossSeen,
                openedAt, sold);

        private bool IsScheduledOn(long day) =>
            NightPending || (!FirstNightDone && FirstNightDay == day) || (TonightRolledDay == day && TonightHasNight);

        internal bool GrowPeakPlayers(int standingPlayers)
        {
            if (Phase != NightPhase.Open)
                return false;
            byte next = (byte)Math.Clamp(standingPlayers, 1, 4);
            if (next <= PeakPlayers)
                return false;
            PeakPlayers = next;
            NextPairIn = Math.Min(NextPairIn, IntervalFor(PeakPlayers, PairsSpawned));
            return true;
        }

        internal bool ClearPair(int pairId)
        {
            int removed = twins.RemoveAll(t => t.PairId == pairId);
            if (removed == 0)
                return false;
            RefreshTwinViews();
            ClampForLowPopulation();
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

        internal (bool StateChanged, bool Moved, NightNotice? Notice) Step(World world, WorldObjects objects, WorldClock clock,
            WorldBosses bosses, Area? stallPlot, ulong seed, bool isBossFighting,
            int standingPlayers, IReadOnlyList<(int Player, Body Body)> standing, double hostClock, double passed)
        {
            if (stallPlot == null)
                return (false, false, null);
            Area plot = stallPlot.Value;

            if (Phase == NightPhase.Open)
                return StepOpen(plot, clock, seed, standingPlayers, standing, hostClock, passed);

            (bool stateChanged, NightNotice? notice) = StepSchedule(world, objects, clock, bosses, plot, seed, isBossFighting, standingPlayers);
            if (Phase == NightPhase.Open)
                OnNightOpened(plot, seed, standing, hostClock);
            return (stateChanged, false, notice);
        }

        private (bool StateChanged, bool Moved, NightNotice? Notice) StepOpen(Area plot, WorldClock clock, ulong seed,
            int standingPlayers, IReadOnlyList<(int Player, Body Body)> standing, double hostClock, double passed)
        {
            if (!clock.IsDim)
            {
                ushort scored = PairsScored;
                IsOver();
                return (true, false, new NightNotice(NightNoticeKind.Dawn, pairsScored: scored));
            }

            bool discreteChanged = GrowPeakPlayers(standingPlayers);
            if (EndWaits(hostClock))
                discreteChanged = true;
            for (int i = 0; i < twins.Count; i++)
                twins[i].XBefore = twins[i].X;
            bool moved = passed > 0 && StepWandering(plot, standing, hostClock, passed);
            if (StepPairs(hostClock))
                discreteChanged = true;
            if (StepGloveSlow(standing, hostClock))
                discreteChanged = true;
            bool anyNear = IsAnyStandingNear(plot, standing);
            bool wasCrossSeen = CrossSeen;
            if (StepTimers(plot, anyNear, hostClock, passed))
                discreteChanged = true;

            while (heldArrivals > 0 && LivePairsCount < MaxLivePairs)
            {
                if (!TrySpawnPair(plot, seed, standing, hostClock, anyNear))
                    break;
                heldArrivals--;
                NextPairIn = IntervalFor(PeakPlayers, PairsSpawned);
                discreteChanged = true;
            }

            if (passed > 0)
            {
                NextPairIn -= passed;
                while (NextPairIn <= 1e-9)
                {
                    if (LivePairsCount >= MaxLivePairs || !TrySpawnPair(plot, seed, standing, hostClock, anyNear))
                    {
                        heldArrivals = Math.Min(heldArrivals + 1, 1);
                        NextPairIn += IntervalFor(PeakPlayers, PairsSpawned);
                        break;
                    }
                    discreteChanged = true;
                    NextPairIn += IntervalFor(PeakPlayers, PairsSpawned);
                }
            }

            ClampForLowPopulation();
            RefreshTwinViews();
            return (discreteChanged, moved, CrossSeen && !wasCrossSeen ? new NightNotice(NightNoticeKind.FirstCross) : (NightNotice?)null);
        }

        private void OnNightOpened(Area plot, ulong seed, IReadOnlyList<(int Player, Body Body)> standing, double hostClock)
        {
            ClearOpenState();
            openedAt = hostClock;
            bool anyNear = IsAnyStandingNear(plot, standing);
            if (TrySpawnPair(plot, seed, standing, hostClock, anyNear))
            {
                NextPairIn = IntervalFor(PeakPlayers, PairsSpawned);
                ClampForLowPopulation();
            }
            else
            {
                heldArrivals = 1;
                NextPairIn = 0;
            }
            RefreshTwinViews();
        }

        private void IsOver()
        {
            ClearOpenState();
            Phase = NightPhase.None;
            FirstNightDone = true;
            PeakPlayers = 0;
        }

        /// <summary>A World that was closed at the warning or in the Night, and this game finds no place for the stall.</summary>
        internal void HasNoStall()
        {
            if (Phase == NightPhase.Open)
                IsOver();
            Phase = NightPhase.None;
        }

        private void ClearOpenState()
        {
            twins.Clear();
            twinViews.Clear();
            slowedUntil.Clear();
            slowedPlayers.Clear();
            PairsSpawned = 0;
            PairsScored = 0;
            CrossSeen = false;
            openedAt = null;
            found.Clear();
            NextPairIn = 0;
            heldArrivals = 0;
            NextSlotLetter = 0;
            nextPairId = 1;
            nextTwinId = 1;
            lastKind = null;
            consecutiveSameKind = 0;
            hadCrossable = false;
        }

        private int LivePairsCount
        {
            get
            {
                int count = 0;
                int lastId = -1;
                for (int i = 0; i < twins.Count; i++)
                {
                    int id = twins[i].PairId;
                    if (id != lastId)
                    {
                        lastId = id;
                        count++;
                    }
                }
                return count;
            }
        }

        private int CrossableLivePairsCount
        {
            get
            {
                int count = 0;
                int lastId = -1;
                for (int i = 0; i < twins.Count; i++)
                {
                    TwinState t = twins[i];
                    if (t.PairId == lastId)
                        continue;
                    lastId = t.PairId;
                    if (t.Kind == LostThingKind.Boot || t.Kind == LostThingKind.Umbrella)
                        count++;
                }
                return count;
            }
        }

        private void ClampForLowPopulation()
        {
            if (LivePairsCount < 2)
                NextPairIn = Math.Min(NextPairIn, MinLowPopulationSeconds);
        }

        private bool TrySpawnPair(Area plot, ulong seed, IReadOnlyList<(int Player, Body Body)> standing, double hostClock, bool anyNear)
        {
            for (int offset = 0; offset < SlotCount; offset++)
            {
                int slot = (NextSlotLetter + offset) % SlotCount;
                (Area left, Area right) = SlotFootprints(plot, slot);
                bool leftFree = !IsFootprintBlocked(left, standing);
                bool rightFree = !IsFootprintBlocked(right, standing);
                if (!leftFree || !rightFree)
                    continue;

                var chance = new Chance(seed, unchecked((int)(LastNightDay ?? 0) * 1024 + PairsSpawned), TwinsChanceStep);
                LostThingKind kind = DrawNextKind(chance, PairsSpawned, CrossableLivePairsCount, hadCrossable, lastKind, consecutiveSameKind);
                byte stitch = NextFreeStitch();
                int pairId = nextPairId++;
                float y = kind == LostThingKind.Umbrella ? plot.Y + UmbrellaYOffset : plot.Y + FloorTwinYOffset;
                bool canCross = kind == LostThingKind.Boot || kind == LostThingKind.Umbrella;
                double timerLeft = canCross ? CrossSeconds : 0;
                double crossAt = canCross && anyNear ? hostClock + CrossSeconds : 0;

                if (leftFree)
                    twins.Add(new TwinState(nextTwinId++, pairId, kind, stitch, left.X + 1f, y, true, crossAt, timerLeft));
                if (rightFree)
                    twins.Add(new TwinState(nextTwinId++, pairId, kind, stitch, right.X + 1f, y, false, crossAt, timerLeft));

                PairsSpawned++;
                NextSlotLetter = (slot + 1) % SlotCount;
                if (lastKind == kind)
                    consecutiveSameKind++;
                else
                {
                    lastKind = kind;
                    consecutiveSameKind = 1;
                }
                if (canCross)
                    hadCrossable = true;
                return true;
            }
            return false;
        }

        private byte NextFreeStitch()
        {
            for (byte stitch = 0; stitch < MaxLivePairs; stitch++)
            {
                bool used = false;
                for (int i = 0; i < twins.Count; i++)
                    if (twins[i].Stitch == stitch)
                    {
                        used = true;
                        break;
                    }
                if (!used)
                    return stitch;
            }
            return 0;
        }

        private bool IsFootprintBlocked(Area box, IReadOnlyList<(int Player, Body Body)> standing)
        {
            float left = box.X, bottom = box.Y, right = box.X + box.Width, above = box.Y + box.Height;
            for (int i = 0; i < standing.Count; i++)
                if (standing[i].Body.Overlaps(left, bottom, right, above))
                    return true;
            for (int i = 0; i < twins.Count; i++)
                if (new Body(twins[i].X, twins[i].Y, TwinSize, TwinSize).Overlaps(left, bottom, right, above))
                    return true;
            return false;
        }

        private static bool IsAnyStandingNear(Area plot, IReadOnlyList<(int Player, Body Body)> standing)
        {
            for (int i = 0; i < standing.Count; i++)
                if (IsWithinDistance(plot, standing[i].Body.X, standing[i].Body.Y, MaxRangeNear))
                    return true;
            return false;
        }

        private bool StepWandering(Area plot, IReadOnlyList<(int Player, Body Body)> standing, double hostClock, double passed)
        {
            if (twins.Count == 0)
                return false;
            float minX = plot.X + TwinSize / 2f;
            float maxX = plot.X + PlotWidth - TwinSize / 2f;
            bool anyMoved = false;
            for (int i = 0; i < twins.Count; i++)
            {
                TwinState twin = twins[i];
                if (IsMoved(twin, plot, standing, hostClock, passed, ref anyMoved))
                    continue;
                bool facesRight = twin.FacesRight;
                float speed = twin.Kind switch
                {
                    LostThingKind.Glove => 3f,
                    LostThingKind.Hat => HatSpeedAndDirection(twin, standing, ref facesRight),
                    LostThingKind.OddKey => 4f,
                    LostThingKind.Boot => 3f,
                    LostThingKind.Umbrella => 3f,
                    _ => 3f
                };
                float x = twin.X + (facesRight ? 1f : -1f) * speed * (float)passed;
                if (x < minX)
                {
                    x = minX;
                    facesRight = true;
                }
                else if (x > maxX)
                {
                    x = maxX;
                    facesRight = false;
                }
                if (Math.Abs(x - twin.X) > 1e-6f || facesRight != twin.FacesRight)
                    anyMoved = true;
                twin.X = x;
                twin.FacesRight = facesRight;
            }
            return anyMoved;
        }

        private static float HatSpeedAndDirection(TwinState hat, IReadOnlyList<(int Player, Body Body)> standing, ref bool facesRight)
        {
            float bestDistSq = HatFleeRange * HatFleeRange;
            Body? nearest = null;
            for (int i = 0; i < standing.Count; i++)
            {
                Body body = standing[i].Body;
                float dx = body.X - hat.X;
                float dy = body.Y - hat.Y;
                float d2 = dx * dx + dy * dy;
                if (d2 <= bestDistSq)
                {
                    bestDistSq = d2;
                    nearest = body;
                }
            }
            if (nearest is Body player)
            {
                facesRight = hat.X >= player.X;
                return 6f;
            }
            return 2f;
        }

        private bool StepGloveSlow(IReadOnlyList<(int Player, Body Body)> standing, double hostClock)
        {
            for (int s = 0; s < standing.Count; s++)
            {
                (int player, Body body) = standing[s];
                for (int i = 0; i < twins.Count; i++)
                {
                    TwinState twin = twins[i];
                    if (twin.Kind != LostThingKind.Glove || twin.HeldBy == player)
                        continue;
                    var twinBody = new Body(twin.X, twin.Y, TwinSize, TwinSize);
                    if (twinBody.Overlaps(body.X - body.Width / 2f, body.Y - body.Height / 2f,
                        body.X + body.Width / 2f, body.Y + body.Height / 2f))
                    {
                        slowedUntil[player] = hostClock + GloveSlowSeconds;
                        break;
                    }
                }
            }

            if (slowedUntil.Count > 0)
            {
                var expired = new List<int>();
                foreach (KeyValuePair<int, double> entry in slowedUntil)
                {
                    if (entry.Value <= hostClock + 1e-9 || !ContainsStandingPlayer(standing, entry.Key))
                        expired.Add(entry.Key);
                }
                for (int i = 0; i < expired.Count; i++)
                    slowedUntil.Remove(expired[i]);
            }

            bool changed = slowedUntil.Count != slowedPlayers.Count;
            if (!changed)
            {
                int idx = 0;
                foreach (int player in slowedUntil.Keys)
                    if (slowedPlayers[idx++] != player)
                    {
                        changed = true;
                        break;
                    }
            }
            if (changed)
            {
                slowedPlayers.Clear();
                foreach (int player in slowedUntil.Keys)
                    slowedPlayers.Add(player);
            }
            return changed;
        }

        private static bool ContainsStandingPlayer(IReadOnlyList<(int Player, Body Body)> standing, int player)
        {
            for (int i = 0; i < standing.Count; i++)
                if (standing[i].Player == player)
                    return true;
            return false;
        }

        private bool StepTimers(Area plot, bool anyNear, double hostClock, double passed)
        {
            bool changed = false;
            for (int i = 0; i < twins.Count; i++)
            {
                TwinState twin = twins[i];
                if (!CanCross(twin.Kind) || twin.Mood == TwinMood.Cross)
                    continue;
                if (twin.Mood == TwinMood.Calmed)
                {
                    changed |= LiesStill(twin, plot, hostClock);
                    continue;
                }
                if (!anyNear || twin.StandsStill)
                {
                    if (twin.CrossAt != 0)
                    {
                        twin.CrossAt = 0;
                        changed = true;
                    }
                    continue;
                }
                if (twin.CrossAt == 0)
                {
                    twin.TimerLeft = Math.Min(twin.TimerLeft, CrossSeconds);
                    changed = true;
                }
                if (passed > 0)
                    twin.TimerLeft = Math.Max(0, twin.TimerLeft - passed);
                twin.CrossAt = hostClock + twin.TimerLeft;
                if (twin.TimerLeft > Rounding)
                    continue;
                TurnsCross(twin);
                CrossSeen = true;
                changed = true;
            }
            return changed;
        }

        private void RefreshTwinViews()
        {
            twinViews.Clear();
            for (int i = 0; i < twins.Count; i++)
                twinViews.Add(twins[i].Snapshot());
        }

        private (bool StateChanged, NightNotice? Notice) StepSchedule(World world, WorldObjects objects, WorldClock clock,
            WorldBosses bosses, Area plot, ulong seed, bool isBossFighting, int standingPlayers)
        {

            if (!bosses.WasBeaten(Hush.Number))
                return (false, null);

            if (FirstNightDay == null)
            {
                FirstNightDay = bosses.BeatenOn(Hush.Number).Value + 1;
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
                    else if (BossWaitSeconds < dimSeconds)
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
            writer.Write(PairsSpawned);
            writer.Write(NextPairIn);
            writer.Write((byte)NextSlotLetter);
            writer.Write((byte)heldArrivals);
            writer.Write(nextPairId);
            writer.Write(nextTwinId);
            writer.Write(hadCrossable);
            writer.Write((byte)(lastKind ?? 0));
            writer.Write((byte)consecutiveSameKind);
            writer.Write((byte)twins.Count);
            for (int i = 0; i < twins.Count; i++)
            {
                TwinState t = twins[i];
                writer.Write(t.Id);
                writer.Write(t.PairId);
                writer.Write((byte)t.Kind);
                writer.Write(t.Stitch);
                writer.Write(t.X);
                writer.Write(t.Y);
                writer.Write(t.FacesRight);
                writer.Write(t.TimerLeft);
                writer.Write((byte)t.Mood);
                writer.Write(t.ChanceSpent);
            }
            writer.Write(PairsScored);
            writer.Write(CrossSeen);
        });

        public void Unpack(byte[] packed)
        {
            var loadedTwins = new List<TwinState>();
            ushort spawned = 0, scored = 0;
            double pairIn = 0;
            int slotLetter = 0, held = 0, nPairId = 1, nTwinId = 1, sameRun = 0;
            bool hadCross = false, crossSeen = false;
            LostThingKind? prevKind = null;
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
                if (p == NightPhase.Open && lDay < 0)
                    throw new InvalidDataException("A Night is open that opened on no day.");
                if (p == NightPhase.Open ? (pk < 1 || pk > 4) : pk != 0)
                    throw new InvalidDataException("A Night has an impossible player count.");

                ushort sp = reader.ReadUInt16();
                double nIn = Messages.ReadTime(reader);
                byte sl = Messages.ReadUpTo(reader, SlotCount - 1);
                byte h = Messages.ReadUpTo(reader, 1);
                int pid = reader.ReadInt32();
                int tid = reader.ReadInt32();
                bool hc = PackedRecord.ReadYesOrNo(reader);
                byte lkByte = Messages.ReadUpTo(reader, (int)LostThingKind.Umbrella);
                byte sr = Messages.ReadUpTo(reader, 2);
                byte tCount = Messages.ReadUpTo(reader, MaxLivePairs * 2);
                if (nIn < 0 || pid < 1 || tid < 1)
                    throw new InvalidDataException("A Night has impossible counters.");
                if (p != NightPhase.Open && (tCount > 0 || sp > 0 || h > 0))
                    throw new InvalidDataException("A closed Night holds twins.");

                loadedTwins.Clear();
                for (int i = 0; i < tCount; i++)
                {
                    int id = reader.ReadInt32();
                    int pairId = reader.ReadInt32();
                    if (id <= 0 || pairId <= 0 || id >= tid || pairId >= pid)
                        throw new InvalidDataException("A saved twin has an impossible id.");
                    var kind = (LostThingKind)Messages.ReadUpTo(reader, (int)LostThingKind.Umbrella);
                    if (kind < LostThingKind.Glove)
                        throw new InvalidDataException("A saved twin has an unknown kind.");
                    byte stitch = Messages.ReadUpTo(reader, MaxLivePairs - 1);
                    float x = Messages.ReadNumber(reader);
                    float y = Messages.ReadNumber(reader);
                    bool facesRight = PackedRecord.ReadYesOrNo(reader);
                    double timerLeft = Messages.ReadTime(reader);
                    bool canCross = kind == LostThingKind.Boot || kind == LostThingKind.Umbrella;
                    var mood = (TwinMood)Messages.ReadUpTo(reader, (int)TwinMood.Cross);
                    bool spent = PackedRecord.ReadYesOrNo(reader);
                    double most = mood == TwinMood.Calm ? CrossSeconds : mood == TwinMood.Calmed ? CalmSeconds : 0;
                    if (timerLeft < 0 || timerLeft > most || (!canCross && timerLeft != 0))
                        throw new InvalidDataException("A saved twin has an impossible timer.");
                    if (!canCross && (mood != TwinMood.Calm || spent) || mood == TwinMood.Calmed && !spent)
                        throw new InvalidDataException("A saved twin has an impossible mood.");
                    loadedTwins.Add(new TwinState(id, pairId, kind, stitch, x, y, facesRight, 0, timerLeft) { Mood = mood, ChanceSpent = spent });
                }

                ushort sc = reader.ReadUInt16();
                if (sc > sp)
                    throw new InvalidDataException("More pairs are found than ever came.");
                bool seen = PackedRecord.ReadYesOrNo(reader);
                if (!seen && loadedTwins.Exists(one => one.Mood != TwinMood.Calm || one.ChanceSpent))
                    throw new InvalidDataException("One was cross, and nobody saw it.");

                spawned = sp;
                scored = sc;
                crossSeen = seen;
                pairIn = nIn;
                slotLetter = sl;
                held = h;
                nPairId = pid;
                nTwinId = tid;
                hadCross = hc;
                prevKind = lkByte == 0 ? (LostThingKind?)null : (LostThingKind)lkByte;
                sameRun = sr;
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
            PairsSpawned = spawned;
            PairsScored = scored;
            CrossSeen = crossSeen;
            openedAt = null;
            NextPairIn = pairIn;
            NextSlotLetter = slotLetter;
            heldArrivals = held;
            nextPairId = nPairId;
            nextTwinId = nTwinId;
            hadCrossable = hadCross;
            lastKind = prevKind;
            consecutiveSameKind = sameRun;
            slowedUntil.Clear();
            slowedPlayers.Clear();
            twins.Clear();
            twins.AddRange(loadedTwins);
            RefreshTwinViews();
        }
    }
}
