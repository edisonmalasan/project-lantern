using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Whether the space behind a door counts as a room, and what is missing: docs/sandbox/ticket-rooms.md (#90). It looks
    /// at the World as it is now and changes nothing.
    /// </summary>
    public static class RoomCheck
    {
        /// <summary>In Spots.</summary>
        public const int Least = 30, Most = 400, LeastHigh = 3;

        /// <summary>No Block that an evil turned may be so near to any Spot of it, or nearer.</summary>
        public const int SickNear = 12;

        // So many Spots it looks at, the nearest first, to tell a hole from the open. All of the room must be among them, and
        // there are at most 2,900 within 37 steps of a door: as far as the last corner of a room of 20 x 20.
        private const int Looks = 3000;

        /// <summary>
        /// The room at this door, either of whose Spots will do: on the side where the player stands if that is closed, else
        /// on the other if that is, else the smaller. isBossPlace: whether a Spot is in a place that a boss has now. Throws
        /// if no door stands there.
        /// </summary>
        public static FoundRoom FromDoor(World world, WorldObjects objects, Spot door, float playerX, Predicate<Spot> isBossPlace = null)
        {
            if (world == null)
                throw new ArgumentNullException(nameof(world));
            if (objects == null)
                throw new ArgumentNullException(nameof(objects));
            WorldObject asked = objects[door];
            if (asked?.Kind != ObjectKind.Door)
                throw new ArgumentException("No door stands there.", nameof(door));

            var search = new Search(world, objects);
            bool isRight = playerX >= asked.Spot.X + 0.5f;
            Pocket pocket = search.Beside(asked, isRight);
            if (!pocket.IsClosed)
            {
                Pocket other = search.Beside(asked, !isRight);
                if (other.IsClosed || Counts(other) < Counts(pocket))
                {
                    pocket = other;
                    isRight = !isRight;
                }
            }
            return Judge(world, objects, asked, isRight, pocket, isBossPlace);
        }

        /// <summary>The same, but always on this side. Null if no door stands there now.</summary>
        internal static FoundRoom OnSide(World world, WorldObjects objects, Spot door, bool isRight, Predicate<Spot> isBossPlace)
        {
            WorldObject asked = objects[door];
            return asked?.Kind != ObjectKind.Door ? null
                : Judge(world, objects, asked, isRight, new Search(world, objects).Beside(asked, isRight), isBossPlace);
        }

        /// <summary>The space that this Spot is in, asked without a door. Null if something fills it.</summary>
        internal static Pocket Around(World world, WorldObjects objects, Spot spot) => new Search(world, objects).At(spot);

        // Where the door is walled up there is less of a room than anywhere.
        private static int Counts(Pocket pocket) => pocket.Inside.Count == 0 ? int.MaxValue : pocket.Inside.Count;

        private static FoundRoom Judge(World world, WorldObjects objects, WorldObject door, bool isRight, Pocket pocket, Predicate<Spot> isBossPlace)
        {
            var inside = new HashSet<Spot>(pocket.Inside);
            List<ObjectType> things = inside.Select(spot => objects[spot]?.Type).Where(type => type != null).ToList();
            List<Spot> bare = inside.Where(spot => !WallType.Of(world[spot].Wall).IsBuilt).ToList();
            var report = new RoomReport
            {
                Door = door.Spot,
                HasDoor = true,
                HasLight = things.Any(type => type.IsRoomLight),
                HasTable = things.Any(type => type.IsRoomTable),
                HasChair = things.Any(type => type.IsRoomChair),
                WallsClosed = pocket.IsClosed,
                BackWallsComplete = inside.Count > 0 && bare.Count == 0,
                Size = inside.Count,
                Height = HeightOf(inside),
                TooLarge = pocket.IsTooLarge,
                SickDistance = SickDistance(world, inside),
                InBossPlace = isBossPlace != null && inside.Concat(door.Spots).Any(spot => isBossPlace(spot)),
                NearestGap = pocket.Gap,
                NearestMissingBack = bare.Count == 0 ? (Spot?)null : bare
                    .OrderBy(spot => Math.Abs(spot.X - door.Spot.X) + Math.Abs(spot.Y - door.Spot.Y)).ThenBy(spot => spot.Y).ThenBy(spot => spot.X).First()
            };
            List<Spot> doors = DoorsOf(objects, inside).Where(spot => spot != door.Spot)
                .OrderBy(spot => spot.Y).ThenBy(spot => spot.X).Prepend(door.Spot).ToList();
            return new FoundRoom(report, isRight, inside, doors, pocket.Reach(door.Spots));
        }

        /// <summary>The lower Spot of every door in the walls of it.</summary>
        internal static IEnumerable<Spot> DoorsOf(WorldObjects objects, IEnumerable<Spot> inside) => inside.SelectMany(spot => Around(spot))
            .Select(spot => objects[spot]).Where(it => it?.Kind == ObjectKind.Door).Select(it => it.Spot).Distinct();

        private static int HeightOf(HashSet<Spot> inside)
        {
            int highest = 0;
            foreach (Spot foot in inside)
            {
                if (inside.Contains(new Spot(foot.X, foot.Y - 1)))
                    continue;
                int high = 1;
                while (inside.Contains(new Spot(foot.X, foot.Y + high)))
                    high++;
                highest = Math.Max(highest, high);
            }
            return highest;
        }

        private static int? SickDistance(World world, HashSet<Spot> inside)
        {
            if (inside.Count == 0)
                return null;
            int nearest = SickNear * SickNear + 1;
            int left = Math.Max(0, inside.Min(spot => spot.X) - SickNear), right = Math.Min(world.Width - 1, inside.Max(spot => spot.X) + SickNear);
            int low = Math.Max(0, inside.Min(spot => spot.Y) - SickNear), high = Math.Min(world.Height - 1, inside.Max(spot => spot.Y) + SickNear);
            for (int x = left; x <= right; x++)
                for (int y = low; y <= high; y++)
                    if (world[new Spot(x, y)].Sickness != Sickness.None)
                        foreach (Spot spot in inside)
                            nearest = Math.Min(nearest, (spot.X - x) * (spot.X - x) + (spot.Y - y) * (spot.Y - y));
            return nearest > SickNear * SickNear ? (int?)null : (int)Math.Ceiling(Math.Sqrt(nearest));
        }

        private static Spot[] Around(Spot spot) => new[]
        {
            new Spot(spot.X, spot.Y - 1), new Spot(spot.X - 1, spot.Y), new Spot(spot.X + 1, spot.Y), new Spot(spot.X, spot.Y + 1)
        };

        /// <summary>The space on one side of a door, as far as it counts.</summary>
        internal sealed class Pocket
        {
            public IReadOnlyList<Spot> Inside = Array.Empty<Spot>();
            public bool IsClosed, IsTooLarge;
            public Spot? Gap;

            /// <summary>All that was looked at to find it.</summary>
            public IReadOnlyList<Spot> Seen = Array.Empty<Spot>();

            /// <summary>Where a change can make another thing of it: what was looked at, and where sick ground is too near.</summary>
            public RoomReach Reach(IEnumerable<Spot> door)
            {
                List<Spot> own = Inside.Concat(door).ToList();
                // An opening is told by what lies two further.
                return new RoomReach(Bounds(own).Around(SickNear), Bounds(own.Concat(Seen).ToList()).Around(2));
            }

            private static Area Bounds(List<Spot> spots)
            {
                int x = spots.Min(spot => spot.X), y = spots.Min(spot => spot.Y);
                return new Area(x, y, spots.Max(spot => spot.X) - x + 1, spots.Max(spot => spot.Y) - y + 1);
            }
        }

        private sealed class Search
        {
            private readonly World world;
            private readonly WorldObjects objects;

            public Search(World world, WorldObjects objects)
            {
                this.world = world;
                this.objects = objects;
            }

            // Outside the World there is only Frame.
            private bool IsOpen(Spot spot) => !world[spot].CarriesFeet && objects[spot]?.Kind != ObjectKind.Door;

            private bool IsAtTheEdge(Spot spot) => spot.X == 0 || spot.X == world.Width - 1 || spot.Y == 0 || spot.Y == world.Height - 1;

            public Pocket Beside(WorldObject door, bool isRight)
            {
                Spot[] from = door.Spots.Select(spot => new Spot(spot.X + (isRight ? 1 : -1), spot.Y)).Where(IsOpen).ToArray();
                return from.Length == 0 ? new Pocket() : From(from);
            }

            public Pocket At(Spot spot) => IsOpen(spot) ? From(new[] { spot }) : null;

            private Pocket From(Spot[] from)
            {
                List<Spot> near = Fill(from, Most + 1, IsOpen);
                if (near.Count <= Most && !near.Any(IsAtTheEdge))
                    return new Pocket { Inside = near, Seen = near, IsClosed = true };
                List<Spot> seen = Fill(from, Looks, IsOpen);
                return UpToTheGap(from, seen) ?? new Pocket { Inside = near.Take(Most).ToList(), Seen = seen, IsTooLarge = true };
            }

            // As if every small hole to the open were closed. Null if that makes no room of it either.
            private Pocket UpToTheGap(Spot[] from, List<Spot> seen)
            {
                var all = new HashSet<Spot>(seen);
                Dictionary<Spot, List<Spot>> narrow = seen.Select(spot => (Spot: spot, Whole: HoleAt(spot)))
                    .Where(one => one.Whole.Count > 0).ToDictionary(one => one.Spot, one => one.Whole);

                // The open is what goes on where it stopped looking, without passing through anything narrow.
                var outside = new HashSet<Spot>(Fill(
                    seen.Where(spot => !narrow.ContainsKey(spot) && (IsAtTheEdge(spot) || Around(spot).Any(next => IsOpen(next) && !all.Contains(next)))),
                    int.MaxValue, spot => all.Contains(spot) && !narrow.ContainsKey(spot)));
                // Each as a whole, also where only one of its two Spots is beside the open.
                var closed = new HashSet<Spot>(narrow.Where(one => IsAtTheEdge(one.Key) || Around(one.Key).Any(outside.Contains)).SelectMany(one => one.Value));

                List<Spot> inside = Fill(from.Where(spot => !closed.Contains(spot)), Most + 1, spot => IsOpen(spot) && !closed.Contains(spot));
                if (inside.Count == 0 || inside.Count > Most || inside.Any(spot => IsAtTheEdge(spot) || outside.Contains(spot)))
                    return null;
                return new Pocket { Inside = inside, Seen = seen, Gap = Nearest(closed, from.Where(spot => !closed.Contains(spot)), new HashSet<Spot>(inside)) };
            }

            // Every Spot of each straight opening, one or two wide, that this one is in. Empty if it is in none.
            private List<Spot> HoleAt(Spot spot)
            {
                var whole = new List<Spot>();
                foreach ((int x, int y) in new[] { (1, 0), (0, 1) })
                {
                    Spot At(int along) => new Spot(spot.X + x * along, spot.Y + y * along);
                    int before = IsOpen(At(-1)) ? 1 : 0, after = IsOpen(At(1)) ? 1 : 0;
                    if (before + after > 1 || before == 1 && IsOpen(At(-2)) || after == 1 && IsOpen(At(2)))
                        continue;
                    for (int along = -before; along <= after; along++)
                        whole.Add(At(along));
                }
                return whole;
            }

            // In steps through the room. Of those equally near the lowest, and of these the leftmost.
            private static Spot Nearest(HashSet<Spot> holes, IEnumerable<Spot> from, HashSet<Spot> inside)
            {
                var known = new HashSet<Spot>();
                for (List<Spot> now = from.ToList(); ; now = now.SelectMany(spot => Around(spot)).ToList())
                {
                    now = now.Where(spot => holes.Contains(spot) || inside.Contains(spot)).Where(known.Add).ToList();
                    List<Spot> met = now.Where(holes.Contains).ToList();
                    if (met.Count > 0)
                        return met.OrderBy(spot => spot.Y).ThenBy(spot => spot.X).First();
                    if (now.Count == 0)
                        throw new InvalidOperationException("A room that a hole closes has that hole beside it.");
                }
            }

            // The nearest first, and no more than so many.
            private static List<Spot> Fill(IEnumerable<Spot> from, int most, Predicate<Spot> goes)
            {
                List<Spot> found = from.Distinct().ToList();
                var known = new HashSet<Spot>(found);
                for (int i = 0; i < found.Count; i++)
                    foreach (Spot spot in Around(found[i]))
                    {
                        if (found.Count >= most)
                            return found;
                        if (goes(spot) && known.Add(spot))
                            found.Add(spot);
                    }
                return found;
            }
        }
    }
}
