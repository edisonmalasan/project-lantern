using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    // One search from the Resident. Keep only the chosen steps once all destinations have been compared.
    internal sealed class ResidentWays
    {
        private readonly Dictionary<Spot, (Spot From, int Steps)> reached = new Dictionary<Spot, (Spot, int)>();

        internal static Spot Below(Spot at) => new Spot(at.X, at.Y - 1);
        private static Spot Beside(Spot at, int side) => new Spot(at.X + side, at.Y);

        private static bool Board(Block it) => it.Shape == BlockShape.Platform && it.CarriesFeet;
        internal static bool Clear(World world, Spot at) => !world[at].IsSolid && !world[new Spot(at.X, at.Y + 1)].IsSolid;
        internal static bool Stands(World world, Spot at) => at.Y > 0 && Clear(world, at) && world[Below(at)].CarriesFeet;

        // Loose ground carries feet, but gives no hold.
        private static bool Bank(World world, Spot at, int side) =>
            world.Contains(Beside(at, side)) && world[Beside(at, side)].HoldsThread;

        internal static bool Grip(World world, Spot at) =>
            Bank(world, at, -1) || Bank(world, at, 1) || Board(world[at]);

        // Above the last grip. Walls built here make it one more row of the shaft.
        internal static bool Lip(World world, Spot at) =>
            !Grip(world, at) && Clear(world, Below(at)) && Grip(world, Below(at));

        // A broken climb can wait on a grip. Once falling, a wall is no landing.
        internal static bool Drops(World world, Spot at, bool wasDropping) =>
            Clear(world, at) && !Stands(world, at) && (wasDropping || !Grip(world, at) && !Lip(world, at));

        private static bool MustExit(World world, Spot at) =>
            !Stands(world, at) && Lip(world, at) && (Stands(world, Beside(at, -1)) || Stands(world, Beside(at, 1)));

        // Without a full route take the bank if possible, otherwise go back down to the grip.
        internal static Spot? DownOrOff(World world, Spot at, bool dropping)
        {
            if (dropping)
                return at.Y == 0 || Clear(world, Below(at)) ? Below(at) : (Spot?)null;
            if (Stands(world, at) || Grip(world, at))
                return null;
            if (Stands(world, Beside(at, -1)))
                return Beside(at, -1);
            if (Stands(world, Beside(at, 1)))
                return Beside(at, 1);
            return Below(at);
        }

        // If a Block closes on them, a free neighbouring body is still a way out.
        internal static Spot? Escape(World world, Spot at)
        {
            foreach (Spot to in new[] { Beside(at, -1), Beside(at, 1), new Spot(at.X, at.Y + 1), Below(at) })
                if (Clear(world, to))
                    return to;
            return null;
        }

        internal static bool CanStep(World world, Spot from, Spot to)
        {
            if (!Clear(world, to))
                return false;
            if (from.X == to.X)
            {
                if (from.Y > to.Y)
                    return Grip(world, to);
                // A last rise without a new grip needs somewhere to step off.
                return Grip(world, from) && (Grip(world, to) || Stands(world, to)
                    || Stands(world, Beside(to, -1)) || Stands(world, Beside(to, 1)));
            }
            if (from.Y == to.Y)
                return Stands(world, to) && (Stands(world, from) || Grip(world, from) || Lip(world, from))
                    || Stands(world, from) && (Grip(world, to) || Lip(world, to));
            // Going up, rise first. Going down, cross first. A shaft exit costs two steps.
            Spot corner = from.Y < to.Y ? new Spot(from.X, to.Y) : new Spot(to.X, from.Y);
            return Stands(world, from) && Stands(world, to) && Clear(world, corner);
        }

        internal ResidentWays(World world, Spot feet)
        {
            var queue = new Queue<Spot>();
            reached.Add(feet, (feet, 0));
            queue.Enqueue(feet);
            while (queue.Count != 0)
            {
                Spot at = queue.Dequeue();
                void Visit(int dx, int dy)
                {
                    var to = new Spot(at.X + dx, at.Y + dy);
                    if (reached.ContainsKey(to) || !CanStep(world, at, to))
                        return;
                    reached.Add(to, (at, reached[at].Steps + 1));
                    queue.Enqueue(to);
                }
                Visit(-1, 0);
                Visit(1, 0);
                // On reopening at the lip, take a bank first. The search has already visited the lip,
                // so it cannot send the baker straight back from that bank to the shaft.
                if (at == feet && MustExit(world, at))
                    continue;
                Visit(0, 1);
                Visit(0, -1);
                Visit(-1, 1);
                Visit(1, 1);
                Visit(-1, -1);
                Visit(1, -1);
            }
        }

        internal int? Distance(Spot at) => reached.TryGetValue(at, out var way) ? way.Steps : (int?)null;

        internal Stack<Spot> To(Spot at)
        {
            var steps = new Stack<Spot>();
            while (reached[at].Steps > 0)
            {
                steps.Push(at);
                at = reached[at].From;
            }
            return steps;
        }

        // Only Peg's first trip may end at an intermediate footing. A reachable exit anywhere
        // in the cellar counts. Keeping both choices here lets the Host reuse one search.
        internal (Spot? Walk, bool Wait, Spot? Arrival) PegRoute(World world, WorldPlan plan, WorldObjects objects,
            Func<Spot, bool> free)
        {
            bool Available(Spot at) => Stands(world, at) && free(at);
            Spot? whole = ByLamp(plan, objects, at => Available(at) && reached.ContainsKey(at), true, out Spot lamp);
            if (whole.HasValue)
                return (whole, false, whole);
            Spot? stop = null;
            var best = (int.MaxValue, int.MaxValue, int.MaxValue, int.MaxValue);
            foreach (Find find in plan.Finds)
            {
                if (find.Kind != FindKind.Peg)
                    continue;
                Area cellar = plan.Reserved.Find(area => area.Contains(find.Spot));
                foreach (var pair in reached)
                {
                    Spot at = pair.Key;
                    if (cellar.Contains(at) || !Available(at))
                        continue;
                    var rank = (Math.Abs(at.X - lamp.X) + Math.Abs(at.Y - lamp.Y), pair.Value.Steps, at.X, at.Y);
                    if (rank.CompareTo(best) >= 0)
                        continue;
                    best = rank;
                    stop = at;
                }
                break;
            }
            return (stop, stop.HasValue, ByLamp(plan, objects, Available, true, out _));
        }

        internal static Spot? ByLamp(WorldPlan plan, WorldObjects objects, Func<Spot, bool> canStand) =>
            ByLamp(plan, objects, canStand, false, out _);

        internal static Spot FirstLamp(WorldPlan plan, WorldObjects objects)
        {
            foreach (Find find in plan.Finds)
            {
                int away = Math.Abs(plan.Start.X - find.Spot.X);
                if (find.Kind == FindKind.Lamp && find.Spot.Y == plan.Start.Y && away >= 3 && away <= 6
                    && objects[find.Spot] is { Kind: ObjectKind.Lamp, IsOfTheWorld: true })
                    return find.Spot;
            }
            return plan.Start;
        }

        private static Spot? ByLamp(WorldPlan plan, WorldObjects objects, Func<Spot, bool> canStand, bool onlyBeside,
            out Spot lamp)
        {
            Spot aim = plan.Start;
            lamp = FirstLamp(plan, objects);
            if (lamp != aim)
            {
                int side = Math.Sign(aim.X - lamp.X);
                aim = Beside(lamp, side);
                if (canStand(aim))
                    return aim;
                Spot other = Beside(lamp, -side);
                if (canStand(other))
                    return other;
                if (onlyBeside)
                    return null;
            }
            for (int d = 0; d <= 6; d++)
            {
                if (canStand(Beside(aim, -d)))
                    return Beside(aim, -d);
                if (d > 0 && canStand(Beside(aim, d)))
                    return Beside(aim, d);
            }
            return null;
        }
    }
}
