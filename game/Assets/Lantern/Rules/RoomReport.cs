using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>Who can live in a room. The numbers are in saved Worlds: never change one, and add new ones at the end.</summary>
    public enum ResidentKind : byte
    {
        None = 0,
        Crumb = 1,
        Peg = 2
    }

    /// <summary>
    /// What a door says of the room behind it: docs/sandbox/ticket-rooms.md, 5. The screen makes the words of it.
    /// </summary>
    public sealed class RoomReport
    {
        /// <summary>The lower Spot of the door that was asked.</summary>
        public Spot Door { get; internal set; }

        public bool HasDoor { get; internal set; }
        public bool HasLight { get; internal set; }
        public bool HasTable { get; internal set; }
        public bool HasChair { get; internal set; }

        /// <summary>No way leads out but through doors.</summary>
        public bool WallsClosed { get; internal set; }

        /// <summary>Behind every Spot of it is a back wall that somebody built.</summary>
        public bool BackWallsComplete { get; internal set; }

        /// <summary>
        /// How many Spots were counted: up to the gap, if there is one, and RoomCheck.Most at the most. 0 if the door is
        /// walled up on this side.
        /// </summary>
        public int Size { get; internal set; }

        /// <summary>The most Spots one straight above the other.</summary>
        public int Height { get; internal set; }

        /// <summary>It is larger than a room may be, or open somewhere with no small gap to name.</summary>
        public bool TooLarge { get; internal set; }

        /// <summary>From the nearest Block that an evil turned, in Blocks, rounded up. Null if none is too near.</summary>
        public int? SickDistance { get; internal set; }

        public bool SafeFromSickness => SickDistance == null;
        public bool InBossPlace { get; internal set; }

        /// <summary>Close this one first. Null if the walls are closed, or if it is TooLarge.</summary>
        public Spot? NearestGap { get; internal set; }

        /// <summary>The Spot nearest to the door that has no built back wall.</summary>
        public Spot? NearestMissingBack { get; internal set; }

        public ResidentKind Resident { get; internal set; }

        /// <summary>For "since Bright ...": the first Bright of a World is 1. 0 if nobody lives here.</summary>
        public long MovedInBright { get; internal set; }

        /// <summary>Whoever would move in if it were a room.</summary>
        public ResidentKind WaitingResident { get; internal set; }

        /// <summary>Whether its size is right, across and upwards.</summary>
        public bool HasGoodSize => !TooLarge && Size >= RoomCheck.Least && Size <= RoomCheck.Most && Height >= RoomCheck.LeastHigh;

        /// <summary>How many of the eight are right: one for each picture on the card.</summary>
        public int PassedCount => new[]
        {
            HasDoor, HasLight, HasTable, HasChair, WallsClosed, BackWallsComplete, HasGoodSize, SafeFromSickness && !InBossPlace
        }.Count(isRight => isRight);

        public bool IsRoom => PassedCount == 8;

        /// <summary>Whether a card would show the same.</summary>
        internal bool IsSame(RoomReport other) => All.Equals(other.All);

        private object All => (Door, HasDoor, HasLight, HasTable, HasChair, WallsClosed, BackWallsComplete, Size, Height, TooLarge, SickDistance,
            InBossPlace, NearestGap, NearestMissingBack, Resident, MovedInBright, WaitingResident);
    }

    /// <summary>Two areas. Nothing outside both of them changes anything about a room.</summary>
    internal readonly struct RoomReach
    {
        private readonly Area near, seen;

        public RoomReach(Area near, Area seen)
        {
            this.near = near;
            this.seen = seen;
        }

        public bool Has(Spot spot) => near.Contains(spot) || seen.Contains(spot);
    }

    /// <summary>The room itself, for the Host. A Guest hears only the report.</summary>
    public sealed class FoundRoom
    {
        internal FoundRoom(RoomReport report, bool isRight, HashSet<Spot> inside, IReadOnlyList<Spot> doors, RoomReach reach)
        {
            Report = report;
            IsRight = isRight;
            Inside = inside;
            Doors = doors;
            Reach = reach;
            First = inside.Count == 0 ? (Spot?)null : inside.OrderBy(spot => spot.Y).ThenBy(spot => spot.X).First();
        }

        public RoomReport Report { get; }

        /// <summary>It is the side to the right of the door that was asked.</summary>
        public bool IsRight { get; }

        /// <summary>Every Spot that was counted.</summary>
        public IReadOnlyCollection<Spot> Inside { get; }

        /// <summary>The lowest of them, and of those the leftmost: the same whichever door is asked. Null if there is none.</summary>
        public Spot? First { get; }

        /// <summary>The lower Spot of every door in its walls, the one that was asked first.</summary>
        public IReadOnlyList<Spot> Doors { get; }

        internal RoomReach Reach { get; }

        public bool Has(Spot spot) => ((HashSet<Spot>)Inside).Contains(spot);
    }
}
