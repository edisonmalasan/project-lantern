using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Who lives in which room of one World, and since when: SavedWorld.Rooms, in the World's file. Only the Host has this.
    /// It also keeps the doors that somebody looks at. A room is looked at again only when it is asked for after something
    /// changed near it, so say ChangedAt for every Block and back wall. Of objects it hears by itself.
    /// </summary>
    public sealed class WorldRooms
    {
        private const char Mark = 'R';

        private sealed class Home
        {
            // A Spot in the room: whatever becomes of its walls, they live where this is.
            public Spot Anchor;
            public long Day;

            // The room as it was when it was last looked at, without what lies beyond a wall that is gone.
            public IReadOnlyCollection<Spot> Inside;
            public RoomReach? Reach;
            public bool IsOutdated = true;
        }

        private readonly World world;
        private readonly WorldObjects objects;
        private readonly WorldClock clock;
        internal long Day => clock.Day;
        private readonly List<RoomWatch> watches = new List<RoomWatch>();
        // Each side of a door as it was last judged for moving in, failures too. Who lives there is not part of it.
        private readonly Dictionary<(Spot Door, bool Right), FoundRoom> sides = new Dictionary<(Spot, bool), FoundRoom>();
        private SortedDictionary<ResidentKind, Home> homes = new SortedDictionary<ResidentKind, Home>();

        /// <summary>All three are those of the same World.</summary>
        public WorldRooms(World world, WorldObjects objects, WorldClock clock)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            this.clock = clock ?? throw new ArgumentNullException(nameof(clock));
            objects.Added += ChangedAt;
            objects.Removed += (it, kept) => ChangedAt(it);
        }

        /// <summary>Whether a Spot is in a place that a boss has now. When that changes, call AllChanged.</summary>
        public Predicate<Spot> IsBossPlace { get; set; }

        /// <summary>Who is on their way into a room. When that changes, call OutdateWatches.</summary>
        internal Func<FoundRoom, ResidentKind> Coming;

        /// <summary>Somebody has moved in or out.</summary>
        internal event Action Moved;

        /// <summary>How often a room was looked at.</summary>
        public int Looks { get; private set; }

        // ---- Asking

        /// <summary>
        /// What the door says to somebody who stands there: RoomCheck.FromDoor, with who lives there. Of two who live in what
        /// has become one room, whoever is nearer to the door. Throws if no door stands there.
        /// </summary>
        public RoomReport ReportFor(Spot door, float playerX) => Find(door, playerX).Report;

        /// <summary>Whether it is a room and nobody lives there.</summary>
        public bool IsFreeRoom(Spot door, float playerX) => ReportFor(door, playerX) is RoomReport report && report.IsRoom && report.Resident == ResidentKind.None;

        /// <summary>A Spot in the room where they live, whatever has become of it. Null if they live nowhere.</summary>
        public Spot? HomeOf(ResidentKind resident)
        {
            if (!homes.TryGetValue(resident, out Home home))
                return null;
            Renew(home);
            return home.Anchor;
        }

        // An arrival needs footing, not a new room verdict or another move-in date.
        internal Spot? ReturnSpot(ResidentKind resident)
        {
            if (HomeOf(resident) is not Spot anchor)
                return null;
            IReadOnlyCollection<Spot> inside = homes[resident].Inside;
            return inside.Where(at => ResidentWays.Stands(world, at) && inside.Contains(new Spot(at.X, at.Y + 1)))
                .OrderBy(at => Math.Abs(at.X - anchor.X) + Math.Abs(at.Y - anchor.Y))
                .ThenBy(at => at.Y).ThenBy(at => at.X)
                .Select(at => (Spot?)at).FirstOrDefault();
        }

        internal FoundRoom Find(Spot door, float playerX)
        {
            FoundRoom found = RoomCheck.FromDoor(world, objects, door, playerX, IsBossPlace);
            Looks++;
            return WithResident(found);
        }

        // This side of the door, if it is a room and nobody lives there. It is looked at again only after something near it
        // has changed. Never the other side's answer, as Find may give.
        internal FoundRoom Fit(Spot door, bool isRight)
        {
            if (!sides.TryGetValue((door, isRight), out FoundRoom found))
            {
                found = RoomCheck.OnSide(world, objects, door, isRight, IsBossPlace);
                if (found == null)
                    return null;
                Looks++;
                sides.Add((door, isRight), found);
            }
            return found.Report.IsRoom && LivingIn(found).Count == 0 ? found : null;
        }

        // What was kept of this side has turned out wrong.
        internal void LookAgain(Spot door, bool isRight) => sides.Remove((door, isRight));

        private FoundRoom WithResident(FoundRoom found)
        {
            Spot door = found.Report.Door;
            // Of two equally near the first, and they are in the order of their numbers.
            KeyValuePair<ResidentKind, Home> nearest = LivingIn(found)
                .OrderBy(one => Math.Abs(one.Value.Anchor.X - door.X) + Math.Abs(one.Value.Anchor.Y - door.Y)).FirstOrDefault();
            found.Report.Resident = nearest.Key;
            // The first Bright of a World is 1, and its day is 0.
            found.Report.MovedInBright = nearest.Value == null ? 0 : nearest.Value.Day + 1;
            if (nearest.Value == null && Coming != null)
                found.Report.WaitingResident = Coming(found);
            return found;
        }

        private List<KeyValuePair<ResidentKind, Home>> LivingIn(FoundRoom found)
        {
            foreach (Home home in homes.Values)
                Renew(home);
            return homes.Where(one => found.Has(one.Value.Anchor)).ToList();
        }

        // ---- Moving in and out

        /// <summary>
        /// They live there from today on, and no longer where they lived before. NotNeeded: it is no room. Taken: somebody
        /// else lives there. If it is their room already, they have lived there as long as before. Throws if no door stands
        /// there.
        /// </summary>
        public Refusal Assign(ResidentKind resident, Spot door, float playerX)
        {
            if (!IsKnown(resident))
                throw new ArgumentOutOfRangeException(nameof(resident), resident, "Nobody of that kind lives in rooms.");
            FoundRoom found = Find(door, playerX);
            if (!found.Report.IsRoom)
                return Refusal.NotNeeded;
            List<ResidentKind> there = LivingIn(found).Select(one => one.Key).ToList();
            if (there.Any(one => one != resident))
                return Refusal.Taken;
            if (there.Count == 0)
            {
                homes[resident] = new Home { Anchor = found.First.Value, Day = clock.Day, Inside = found.Inside };
                OutdateWatches();
                Moved?.Invoke();
            }
            return Refusal.None;
        }

        /// <summary>They live nowhere now. False if they did not before.</summary>
        public bool Vacate(ResidentKind resident)
        {
            bool did = homes.Remove(resident);
            if (did)
            {
                OutdateWatches();
                Moved?.Invoke();
            }
            return did;
        }

        private static bool IsKnown(ResidentKind resident) => resident != ResidentKind.None && Enum.IsDefined(typeof(ResidentKind), resident);

        // ---- What changes

        private void ChangedAt(WorldObject it)
        {
            foreach (Spot spot in it.Spots)
                ChangedAt(spot);
        }

        /// <summary>A Block or a back wall there is another now.</summary>
        public void ChangedAt(Spot spot)
        {
            foreach (Home home in homes.Values)
                home.IsOutdated |= home.Reach?.Has(spot) ?? true;
            foreach (RoomWatch watch in watches)
                watch.IsOutdated |= watch.Reach.Has(spot);
            foreach ((Spot, bool) side in sides.Where(one => one.Value.Reach.Has(spot)).Select(one => one.Key).ToList())
                sides.Remove(side);
        }

        /// <summary>Something else that counts has changed: where bosses are.</summary>
        public void AllChanged()
        {
            sides.Clear();
            OutdateWatches();
        }

        // The cards may say something else, though no room has changed.
        internal void OutdateWatches()
        {
            foreach (RoomWatch watch in watches)
                watch.IsOutdated = true;
        }

        // The Anchor stays unless something fills it or cuts off a corner with it, in which nobody can live. Then it goes to the
        // part of the room that is left: a closed one with a door before any other, then the lowest.
        private void Renew(Home home)
        {
            if (!home.IsOutdated)
                return;
            home.IsOutdated = false;
            IReadOnlyCollection<Spot> was = home.Inside ?? new[] { home.Anchor };
            RoomCheck.Pocket now = Around(home.Anchor);
            if (now == null || now.IsClosed && now.Inside.Count < RoomCheck.Least && !HasDoor(now))
            {
                (bool IsHome, Spot First, RoomCheck.Pocket Pocket)? best = null;
                List<Spot> left = was.Where(spot => now == null || !now.Inside.Contains(spot)).OrderBy(spot => spot.Y).ThenBy(spot => spot.X).ToList();
                while (left.Count > 0)
                {
                    Spot first = left[0];
                    left.RemoveAt(0);
                    RoomCheck.Pocket part = Around(first);
                    if (part == null)
                        continue;
                    var inside = new HashSet<Spot>(part.Inside);
                    left.RemoveAll(inside.Contains);
                    bool isHome = part.IsClosed && HasDoor(part);
                    if (best == null || isHome && !best.Value.IsHome)
                        best = (isHome, first, part);
                }
                if (best != null && (now == null || best.Value.IsHome))
                {
                    home.Anchor = best.Value.First;
                    now = best.Value.Pocket;
                }
            }
            home.Reach = now?.Reach(new[] { home.Anchor });
            home.Inside = now == null || now.IsTooLarge ? was : now.Inside;
        }

        private RoomCheck.Pocket Around(Spot spot)
        {
            RoomCheck.Pocket there = RoomCheck.Around(world, objects, spot);
            if (there != null)
                Looks++;
            return there;
        }

        private bool HasDoor(RoomCheck.Pocket pocket) => RoomCheck.DoorsOf(objects, pocket.Inside).Any();

        // ---- Looking at a door

        /// <summary>
        /// Somebody opens the card of this door. The side stays the same however they go. Call Stop when they shut it. Throws
        /// if no door stands there.
        /// </summary>
        public RoomWatch Watch(Spot door, float playerX)
        {
            var watch = new RoomWatch(Find(door, playerX));
            watches.Add(watch);
            return watch;
        }

        public void Stop(RoomWatch watch) => watches.Remove(watch);

        /// <summary>
        /// Those that say something else than before. Ask in every tick: it looks only at rooms near which something changed.
        /// One whose door is gone has no Report, and is not watched any longer.
        /// </summary>
        public IReadOnlyList<RoomWatch> TakeChanged()
        {
            var changed = new List<RoomWatch>();
            foreach (RoomWatch watch in watches.Where(one => one.IsOutdated).ToList())
            {
                FoundRoom found = RoomCheck.OnSide(world, objects, watch.Door, watch.IsRight, IsBossPlace);
                if (found != null)
                {
                    Looks++;
                    WithResident(found);
                }
                if (watch.Becomes(found))
                    changed.Add(watch);
                if (found == null)
                    Stop(watch);
            }
            return changed;
        }

        // ---- In the World's file

        /// <summary>
        /// A PackedRecord with the letter R: how many live somewhere, and for each, in the order of their numbers, the number,
        /// a Spot in their room and the day they moved in.
        /// </summary>
        public byte[] Pack()
        {
            foreach (Home home in homes.Values)
                Renew(home);
            return PackedRecord.Write(Mark, writer =>
            {
                writer.Write((byte)homes.Count);
                foreach (KeyValuePair<ResidentKind, Home> one in homes)
                {
                    writer.Write((byte)one.Key);
                    writer.Write(one.Value.Anchor.X);
                    writer.Write(one.Value.Anchor.Y);
                    writer.Write(one.Value.Day);
                }
            });
        }

        /// <summary>
        /// Throws InvalidDataException, and changes nothing, if the bytes are not what Pack writes in this World. Its hour, its
        /// Blocks and its objects must be there before.
        /// </summary>
        public void Unpack(byte[] packed)
        {
            homes = PackedRecord.Read(packed, Mark, reader =>
            {
                var read = new SortedDictionary<ResidentKind, Home>();
                var last = ResidentKind.None;
                for (int left = reader.ReadByte(); left > 0; left--)
                {
                    var resident = (ResidentKind)reader.ReadByte();
                    if (!IsKnown(resident) || resident <= last)
                        throw new InvalidDataException($"{resident} is nobody who lives in rooms, is there twice or is not in order.");
                    last = resident;
                    var home = new Home { Anchor = new Spot(reader.ReadInt32(), reader.ReadInt32()), Day = reader.ReadInt64() };
                    if (!world.Contains(home.Anchor))
                        throw new InvalidDataException($"{resident} lives outside this World.");
                    if (home.Day < 0 || home.Day > clock.Day)
                        throw new InvalidDataException($"{resident} moved in on day {home.Day}, and it is day {clock.Day}.");
                    // The strict order check above already rules out a second home for this Resident.
                    read[resident] = home;
                }
                return read;
            });
            // Now, while their Spots are still as they were saved: the next Block may stand on one.
            foreach (Home home in homes.Values)
                Renew(home);
            OutdateWatches();
        }
    }

    /// <summary>A door whose card somebody has open: WorldRooms.Watch.</summary>
    public sealed class RoomWatch
    {
        internal bool IsOutdated;

        internal RoomWatch(FoundRoom found)
        {
            Door = found.Report.Door;
            IsRight = found.IsRight;
            Report = found.Report;
            Reach = found.Reach;
        }

        public Spot Door { get; }

        /// <summary>It is about the side to the right of the door.</summary>
        public bool IsRight { get; }

        /// <summary>Null once the door is gone.</summary>
        public RoomReport Report { get; private set; }

        internal RoomReach Reach { get; private set; }

        // True if it says something else now.
        internal bool Becomes(FoundRoom found)
        {
            IsOutdated = false;
            bool isNew = found == null || !found.Report.IsSame(Report);
            Report = found?.Report;
            if (found != null)
                Reach = found.Reach;
            return isNew;
        }
    }
}
