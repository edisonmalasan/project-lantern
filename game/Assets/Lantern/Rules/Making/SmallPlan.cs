using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// One shaft that the seed puts between the surface and the street. Where it would cut a room, only its upper part
    /// stands there: at TurnRow it turns aside and goes down beside the room.
    /// </summary>
    public sealed class SmallShaft
    {
        public const int Width = 4;
        /// <summary>The floor of the drift that joins the two parts.</summary>
        public const int TurnRow = 402;
        /// <summary>The floor of the street, where it ends.</summary>
        public const int Street = 350;
        /// <summary>The floor of a drift and the three free rows over it.</summary>
        internal const int DriftHeight = 4;

        public readonly string Name;
        /// <summary>The leftmost column at the surface and at the street. Mostly the same.</summary>
        public readonly int X, FootX;

        public SmallShaft(string name, int x, int footX)
        {
            Name = name;
            X = x;
            FootX = footX;
        }

        /// <summary>Its leftmost column in this row.</summary>
        public int ColumnAt(int row) => row < TurnRow ? FootX : X;

        /// <summary>What it takes up: itself, or its upper part, its drift and its lower part.</summary>
        public IEnumerable<SmallPlace> Ways()
        {
            if (FootX == X)
            {
                yield return Road(Name, new Area(X, Street, Width, SmallPlaces.FlatRow - Street + 1), SmallSide.Both);
                yield break;
            }
            int west = Math.Min(X, FootX);
            yield return Road(Name, new Area(X, TurnRow, Width, SmallPlaces.FlatRow - TurnRow + 1), SmallSide.Top);
            yield return Road(Name + "_drift", new Area(west, TurnRow, Math.Abs(X - FootX) + Width, DriftHeight), SmallSide.Both);
            yield return Road(Name + "_foot", new Area(FootX, Street, Width, TurnRow - Street + 1), SmallSide.Bottom);
        }

        private static SmallPlace Road(string name, Area bounds, SmallSide side) => new SmallPlace(SmallKind.Road, name, bounds, side);

        public override string ToString() => $"{Name} at {X}" + (FootX == X ? "" : $", from {FootX} down");

        /// <summary>
        /// The shaft that the seed wants at this column, among these places. Null and in one line why, if there is no
        /// room for it.
        /// </summary>
        public static SmallShaft Among(IReadOnlyList<SmallPlace> places, string name, int x, int startX, out string why)
        {
            // One whole column stays beside a room.
            Area[] rooms = places.Where(place => place.Kind == SmallKind.Footprint || place.Kind == SmallKind.LaterHall || place.Kind == SmallKind.Basin)
                .Select(place => place.Bounds.Around(1, 0)).ToArray();
            bool IsFree(int column) => !rooms.Any(room => SmallPlan.Share(room, new Area(column, Street, Width, TurnRow - Street + 1)));

            int footX = x;
            for (int away = 1; !IsFree(footX) && away < SmallPlaces.Width; away++)
            {
                int west = x - away, east = x + away;
                bool isWestNearer = Math.Abs(west - startX) < Math.Abs(east - startX);
                footX = IsFree(isWestNearer ? west : east) ? isWestNearer ? west : east : isWestNearer ? east : west;
            }

            var shaft = new SmallShaft(name, x, footX);
            // A shaft may cross a road, but not the way into a place: nobody shall meet a way down there.
            SmallPlace inTheWay = places.FirstOrDefault(place => place.Kind != SmallKind.Road && place.Kind != SmallKind.Nook
                && shaft.Ways().Any(way => SmallPlan.Share(place.Bounds.Around(1, 0), way.Bounds)));
            why = inTheWay == null ? null : $"{shaft} would cut {inTheWay.Name}";
            return inTheWay == null ? shaft : null;
        }
    }

    /// <summary>
    /// Where everything of one Small World will be, before a Block of it is made: docs/sandbox/ticket-small-world.md. It
    /// is SmallPlaces with the shafts of the seed and the nooks that dodge them, half of the time turned round.
    /// </summary>
    public sealed class SmallPlan
    {
        // The number of its row of random numbers, as a step of the World maker has one.
        private const int Step = 56;

        /// <summary>The Belfry is to the west of the start.</summary>
        public bool Mirrored { get; private set; }
        public Spot Start { get; private set; }
        public Spot Crumb { get; private set; }
        public Area Belfry { get; private set; }
        public Area CrumbPocket { get; private set; }
        /// <summary>Those of the table, in its order and with the nooks where they are now, and after them the ways of this seed.</summary>
        public IReadOnlyList<SmallPlace> Places { get; private set; }
        public IReadOnlyList<SmallBasin> Basins { get; private set; }

        private SmallPlan()
        {
        }

        /// <summary>
        /// The same seed and attempt give the same on every PC. Null and in one line why, if this attempt does not
        /// work out.
        /// </summary>
        public static SmallPlan Draw(ulong seed, int attempt, out string why) =>
            // Last, so that both ways round have the same places.
            Draw(seed, attempt, ShouldMirror(seed, attempt), out why);

        // What the seed's shafts are called, by land.
        private const string InTheWhitewood = "whitewood", InTheMeadow = "meadow", InTheDunes = "dunes", ShaftName = "_shaft_", DriftName = "_drift";

        /// <summary>One of the seed's seven shafts, or a part of one that turns aside.</summary>
        internal static bool IsShaftOfTheSeed(SmallPlace place) =>
            new[] { InTheWhitewood, InTheMeadow, InTheDunes }.Any(land => place.Name.StartsWith(land + ShaftName, StringComparison.Ordinal));
        internal static bool IsDrift(SmallPlace place) => IsShaftOfTheSeed(place) && place.Name.EndsWith(DriftName, StringComparison.Ordinal);

        /// <summary>One of the four roads, or a way under a side land.</summary>
        internal static bool IsRoad(SmallPlace place) => place.Name.StartsWith("road_", StringComparison.Ordinal)
            || place.Name == "upper_ice_way" || place.Name == "upper_dunes_way";

        internal static bool ShouldMirror(ulong seed, int attempt) => new Chance(seed, attempt, Step).Range(0, 1) == 0;

        /// <summary>The same with the side as asked for, for tests.</summary>
        public static SmallPlan Draw(ulong seed, int attempt, bool isMirrored, out string why)
        {
            SmallLayouts layouts = SmallLayouts.Draw(seed, attempt);
            MeadowPart green = layouts.Meadow.Parts.Single(part => part.Kind == MeadowKind.Start);
            int start = green.X + green.Width / 2;
            var plan = new SmallPlan
            {
                Start = new Spot(start, SmallPlaces.FlatRow + 1),
                Crumb = new Spot(start, SmallPlaces.FlatRow - 8),
                CrumbPocket = new Area(start - 3, SmallPlaces.FlatRow - 10, 7, 7),
                Belfry = new Area(start + 90, SmallPlaces.FlatRow - 1, 32, 17),
                Basins = SmallPlaces.Basins
            };
            // No window and no shaft comes near the Belfry or the pocket, so nobody asks for them. A test does.
            var shafts = new List<SmallShaft>();
            foreach ((string name, int x) in ShaftsOf(layouts))
            {
                SmallShaft shaft = SmallShaft.Among(SmallPlaces.All, name, x, start, out why);
                if (shaft == null)
                    return null;
                shafts.Add(shaft);
            }

            IReadOnlyList<SmallPlace> found = PlaceNooks(SmallPlaces.All, SmallPlaces.Windows, shafts, out why);
            if (found == null)
                return null;
            plan.Places = SmallPlaces.All.Select(place => found.FirstOrDefault(one => one.Name == place.Name) ?? place)
                .Concat(shafts.SelectMany(shaft => shaft.Ways()))
                .Concat(found.Where(one => one.Kind == SmallKind.Approach)).ToArray();
            if (isMirrored)
                plan.TurnRound();
            return plan;
        }

        private static IEnumerable<(string, int)> ShaftsOf(SmallLayouts layouts)
        {
            IEnumerable<(string, int)> Named(string land, IEnumerable<int> columns) =>
                columns.Select((x, i) => ($"{land}{ShaftName}{i + 1}", x));

            var meadow = layouts.Meadow.Parts.Where(part => part.ShaftX.HasValue).Select(part => part.ShaftX.Value);
            return Named(InTheWhitewood, layouts.Sides[0].Shafts).Concat(Named(InTheMeadow, meadow)).Concat(Named(InTheDunes, layouts.Sides[1].Shafts));
        }

        internal void TurnRound()
        {
            Mirrored = !Mirrored;
            Start = SmallPlaces.Mirrored(Start);
            Crumb = SmallPlaces.Mirrored(Crumb);
            Belfry = SmallPlaces.Mirrored(Belfry);
            CrumbPocket = SmallPlaces.Mirrored(CrumbPocket);
            Places = Places.Select(place => place.Mirrored()).ToArray();
            Basins = Basins.Select(basin => basin.Mirrored()).ToArray();
        }

        /// <summary>The foot of what stands in this nook: its left one, and its right one in a World turned round.</summary>
        public Spot FootOf(SmallPlace nook) => new Spot(Mirrored ? nook.Bounds.Right : nook.Bounds.X, nook.Bounds.Y);

        // --- In the World's file ---

        // A World keeps the Plan that it was made with, whatever becomes of the table. So these are not asked of the table.
        private const int Nooks = 23;
        // Of places, basins and fills. A World has some 170.
        private const int MostInAList = 1000;

        /// <summary>Everything in the Plan, in this order.</summary>
        internal void Write(BinaryWriter writer)
        {
            void WriteSpot(Spot spot)
            {
                writer.Write(spot.X);
                writer.Write(spot.Y);
            }
            void WriteArea(Area area)
            {
                writer.Write(area.X);
                writer.Write(area.Y);
                writer.Write(area.Width);
                writer.Write(area.Height);
            }

            writer.Write(Mirrored);
            WriteSpot(Start);
            WriteSpot(Crumb);
            WriteArea(Belfry);
            WriteArea(CrumbPocket);
            writer.Write(Places.Count);
            foreach (SmallPlace place in Places)
            {
                writer.Write((byte)place.Kind);
                writer.Write(place.Name);
                WriteArea(place.Bounds);
                writer.Write((byte)place.Side);
                writer.Write(place.For != null);
                if (place.For != null)
                    writer.Write(place.For);
            }
            writer.Write(Basins.Count);
            foreach (SmallBasin basin in Basins)
            {
                writer.Write(basin.Name);
                writer.Write((byte)basin.Kind);
                writer.Write(basin.Fills.Count);
                foreach (Area fill in basin.Fills)
                    WriteArea(fill);
            }
        }

        /// <summary>What Write wrote, of a World of this size. Throws if it cannot be one.</summary>
        internal static SmallPlan Read(BinaryReader reader, int width, int height)
        {
            if (width != SmallPlaces.Width || height != SmallPlaces.Height)
                throw new InvalidDataException($"A World of {width} x {height} has the Plan of a Small World.");
            var all = new Area(0, 0, width, height);

            Spot ReadSpot()
            {
                var spot = new Spot(reader.ReadInt32(), reader.ReadInt32());
                return all.Contains(spot) ? spot : throw new InvalidDataException($"The Plan has something at {spot}, outside its World.");
            }
            Area ReadArea(Area within)
            {
                var area = new Area(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
                // Asked so that no sum can run over.
                bool isWithin = area.Width > 0 && area.Height > 0 && area.X >= within.X && area.Y >= within.Y
                    && area.Width <= within.Right - area.X + 1 && area.Height <= within.Top - area.Y + 1;
                return isWithin ? area : throw new InvalidDataException($"The Plan has {area}, which is not in {within}.");
            }
            int ReadCount()
            {
                int count = PackedRecord.ReadCount(reader);
                // Asked before the memory is taken.
                return count <= MostInAList ? count : throw new InvalidDataException($"The Plan has a list of {count}.");
            }
            T Known<T>(T kind) where T : Enum =>
                Enum.IsDefined(typeof(T), kind) ? kind : throw new InvalidDataException($"The Plan has a {typeof(T).Name} this game does not know: {kind}.");

            var plan = new SmallPlan
            {
                Mirrored = PackedRecord.ReadYesOrNo(reader), Start = ReadSpot(), Crumb = ReadSpot(), Belfry = ReadArea(all), CrumbPocket = ReadArea(all)
            };
            var places = new List<SmallPlace>();
            var names = new HashSet<string>();
            for (int left = ReadCount(); left > 0; left--)
            {
                SmallKind kind = Known((SmallKind)reader.ReadByte());
                string name = reader.ReadString();
                if (!names.Add(name))
                    throw new InvalidDataException($"The Plan has two places with the name {name}.");
                Area bounds = ReadArea(all);
                SmallSide side = Known((SmallSide)reader.ReadByte());
                places.Add(new SmallPlace(kind, name, bounds, side, PackedRecord.ReadYesOrNo(reader) ? reader.ReadString() : null));
            }
            int nooks = places.Count(place => place.Kind == SmallKind.Nook);
            if (nooks != Nooks)
                throw new InvalidDataException($"The Plan has {nooks} nooks.");

            var basins = new List<SmallBasin>();
            for (int left = ReadCount(); left > 0; left--)
            {
                string name = reader.ReadString();
                SmallPlace outline = places.Find(place => place.Name == name);
                if (outline == null)
                    throw new InvalidDataException($"The Plan has the basin {name} and no such place.");
                if (basins.Exists(basin => basin.Name == name))
                    throw new InvalidDataException($"The Plan has two basins with the name {name}.");
                BasinKind kind = Known((BasinKind)reader.ReadByte());
                var fills = new Area[ReadCount()];
                for (int i = 0; i < fills.Length; i++)
                    fills[i] = ReadArea(outline.Bounds);
                basins.Add(new SmallBasin(name, kind, fills));
            }
            (plan.Places, plan.Basins) = (places, basins);
            return plan;
        }

        /// <summary>Whether the two have a Spot in common.</summary>
        public static bool Share(Area one, Area other) =>
            one.X <= other.Right && other.X <= one.Right && one.Y <= other.Top && other.Y <= one.Top;

        // --- The search ---

        /// <summary>More than this from every later hall, across or up.</summary>
        private const int FromLaterHalls = 20;
        /// <summary>So much floor at the least lies between a nook in a cellar and its shaft.</summary>
        private const int LeastFloor = 4;

        // A nook that stands, with its way if it has one of its own.
        private sealed class Stood
        {
            public SmallPlace Nook, Way;
        }

        /// <summary>
        /// Puts one nook into each window, in this order: as near to its place in the table as the rules allow. The
        /// answer is the nooks and the ways that some of them need, or null and in one line why. For tests the table,
        /// the windows and the shafts are given.
        /// </summary>
        public static IReadOnlyList<SmallPlace> PlaceNooks(IReadOnlyList<SmallPlace> places, IReadOnlyList<NookWindow> windows,
            IReadOnlyList<SmallShaft> shafts, out string why)
        {
            why = null;
            SmallPlace[] built = places.Where(place => place.Kind != SmallKind.Nook).Concat(shafts.SelectMany(shaft => shaft.Ways())).ToArray();
            var stand = new List<Stood>();
            // Those that are left to try of the nook before.
            IEnumerator<Stood> before = null;
            foreach (NookWindow window in windows)
            {
                SmallPlace target = places.Single(place => place.Name == window.Name);
                IEnumerator<Stood> Tries() => Candidates(target, window, shafts).Where(one => IsLegal(one, built, stand)).GetEnumerator();

                IEnumerator<Stood> now = Tries();
                bool isFound = now.MoveNext();
                if (!isFound && before != null)
                {
                    // One step back, never two.
                    stand.RemoveAt(stand.Count - 1);
                    while (!isFound && before.MoveNext())
                    {
                        stand.Add(before.Current);
                        now = Tries();
                        isFound = now.MoveNext();
                        if (!isFound)
                            stand.RemoveAt(stand.Count - 1);
                    }
                }
                if (!isFound)
                {
                    why = $"there is no room for {window.Name}";
                    return null;
                }
                stand.Add(now.Current);
                before = now;
            }
            return stand.Select(one => one.Nook).Concat(stand.Where(one => one.Way != null).Select(one => one.Way)).ToArray();
        }

        // The nearest to the target first, then the lower row, then the smaller column.
        private static IEnumerable<Stood> Candidates(SmallPlace target, NookWindow window, IReadOnlyList<SmallShaft> shafts)
        {
            int x = target.Bounds.X, y = target.Bounds.Y;
            // In a window one row high there is a road or a way already.
            bool isInACellar = window.Feet.Height > 1;
            int farthest = Math.Max(x - window.Feet.X, window.Feet.Right - x) + Math.Max(y - window.Feet.Y, window.Feet.Top - y);
            for (int far = 0; far <= farthest; far++)
                for (int up = -far; up <= far; up++)
                {
                    int across = far - Math.Abs(up);
                    foreach (int column in across == 0 ? new[] { x } : new[] { x - across, x + across })
                    {
                        var foot = new Spot(column, y + up);
                        if (!window.Feet.Contains(foot))
                            continue;
                        if (!isInACellar)
                            yield return new Stood { Nook = At(target, foot, target.Side) };
                        else if (WayFrom(target, foot, shafts) is SmallPlace way)
                            yield return new Stood { Nook = At(target, foot, way.Side), Way = way };
                    }
                }
        }

        private static SmallPlace At(SmallPlace target, Spot foot, SmallSide side) => new SmallPlace(target.Kind, target.Name,
            new Area(foot.X, foot.Y, target.Bounds.Width, target.Bounds.Height), side, target.For);

        // The drift from a nook in a cellar to the nearest shaft. Its Side is where the shaft is, and the nook's mouth.
        private static SmallPlace WayFrom(SmallPlace nook, Spot foot, IReadOnlyList<SmallShaft> shafts)
        {
            int floor = foot.Y - 1;
            Area? nearest = null;
            foreach (int column in shafts.Select(shaft => shaft.ColumnAt(floor)).OrderBy(column => column))
            {
                bool isWest = column < foot.X;
                int from = isWest ? column + SmallShaft.Width : foot.X + nook.Bounds.Width, to = isWest ? foot.X : column;
                // From west to east, so that of two as near the west one stays.
                if (nearest == null || to - from < nearest.Value.Width)
                    nearest = new Area(from, floor, to - from, SmallShaft.DriftHeight);
            }
            if (nearest == null || nearest.Value.Width < LeastFloor)
                return null;
            return new SmallPlace(SmallKind.Approach, nook.Name + "_way", nearest.Value,
                nearest.Value.X < foot.X ? SmallSide.West : SmallSide.East, nook.Name);
        }

        private static bool IsLegal(Stood one, IEnumerable<SmallPlace> built, List<Stood> before)
        {
            Area nook = one.Nook.Bounds;
            foreach (SmallPlace place in built)
            {
                // Its own landing, or the road on whose floor it stands.
                bool isItsOwn = place.For == one.Nook.Name || one.Way == null && place.Kind == SmallKind.Road
                    && place.Bounds.Width > place.Bounds.Height && place.Bounds.Y == nook.Y - 1;
                if (!isItsOwn && Share(nook, place.Bounds) || one.Way != null && Share(one.Way.Bounds, place.Bounds))
                    return false;
                if (place.Kind == SmallKind.LaterHall && Math.Max(Apart(nook.X, nook.Right, place.Bounds.X, place.Bounds.Right),
                    Apart(nook.Y, nook.Top, place.Bounds.Y, place.Bounds.Top)) <= FromLaterHalls)
                    return false;
                if (place.Kind == SmallKind.Wick && !AreFarEnough(one.Nook, place))
                    return false;
            }
            return before.All(other => AreFarEnough(one.Nook, other.Nook)
                && (other.Way == null || !Share(nook, other.Way.Bounds))
                // Two such ways never meet: each ends at the first shaft on its side.
                && (one.Way == null || !Share(one.Way.Bounds, other.Nook.Bounds)));
        }

        // The smallest difference of two columns or rows, 0 where they share one.
        private static int Apart(int from, int to, int otherFrom, int otherTo) => Math.Max(0, Math.Max(otherFrom - to, from - otherTo));

        // Between the feet, before the World is turned round. One of the two is enough.
        private static bool AreFarEnough(SmallPlace one, SmallPlace other)
        {
            int across = Math.Abs(one.Bounds.X - other.Bounds.X), up = Math.Abs(one.Bounds.Y - other.Bounds.Y);
            bool isFlame = one.Name.StartsWith("flame_", StringComparison.Ordinal), isOtherFlame = other.Name.StartsWith("flame_", StringComparison.Ordinal);
            return isFlame && isOtherFlame ? across >= 150 || up >= 80
                : isFlame || isOtherFlame ? across >= 60 || up >= 40
                : across >= 150 || up >= 60;
        }
    }
}
