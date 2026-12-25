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
        internal static bool Stands(World world, Spot at) => at.Y > 0 && Clear(world, at)
            && (world[Below(at)].HoldsThread || Board(world[Below(at)]));

        private static bool Bank(World world, Spot at, int side) =>
            world.Contains(Beside(at, side)) && world[Beside(at, side)].HoldsThread;

        internal static bool Grip(World world, Spot at) =>
            Bank(world, at, -1) || Bank(world, at, 1) || Board(world[at]);

        internal static bool Lip(World world, Spot at) =>
            Clear(world, Below(at)) && Grip(world, Below(at));

        // A broken climb can wait on a grip. Once falling, a wall is no landing.
        internal static bool Drops(World world, Spot at, bool wasDropping) =>
            Clear(world, at) && !Stands(world, at) && (wasDropping || !Grip(world, at) && !Lip(world, at));

        private static bool MustExit(World world, Spot at, int? exitRow) =>
            !Stands(world, at) && Lip(world, at) && (at.Y == exitRow || !Grip(world, at))
                && (Stands(world, Beside(at, -1)) || Stands(world, Beside(at, 1)));

        // Without a full route take the bank if possible, otherwise go back down to the grip.
        internal static Spot? DownOrOff(World world, Spot at, int exitRow, bool dropping)
        {
            if (dropping)
                return at.Y == 0 || Clear(world, Below(at)) ? Below(at) : (Spot?)null;
            if (Stands(world, at))
                return null;
            // Closing the exits may itself add two grips. At the lip, retreat one row even then.
            if (Grip(world, at) && (at.Y != exitRow || !Lip(world, at)))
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

        internal static bool CanStep(World world, Spot from, Spot to, int? exitRow)
        {
            if (!Clear(world, to))
                return false;
            if (from.X == to.X)
            {
                if (from.Y > to.Y)
                    return Grip(world, to);
                if (from.Y == exitRow && !Stands(world, from) && Lip(world, from))
                    return false;
                // A last rise without a new grip needs somewhere to step off.
                return Grip(world, from) && (to.Y != exitRow && Grip(world, to) || Stands(world, to)
                    || Stands(world, Beside(to, -1)) || Stands(world, Beside(to, 1)));
            }
            if (from.Y == to.Y)
                return Stands(world, to) && (Stands(world, from) || Grip(world, from) || Lip(world, from))
                    || Stands(world, from) && (Grip(world, to) || Lip(world, to));
            // Going up, rise first. Going down, cross first. A shaft exit costs two steps.
            Spot corner = from.Y < to.Y ? new Spot(from.X, to.Y) : new Spot(to.X, from.Y);
            return Stands(world, from) && Stands(world, to) && Clear(world, corner);
        }

        internal ResidentWays(World world, Spot feet, int? exitRow = null)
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
                    if (reached.ContainsKey(to) || !CanStep(world, at, to, exitRow))
                        return;
                    reached.Add(to, (at, reached[at].Steps + 1));
                    queue.Enqueue(to);
                }
                Visit(-1, 0);
                Visit(1, 0);
                // On reopening at the lip, take a bank first. The search has already visited the lip,
                // so it cannot send the baker straight back from that bank to the shaft.
                if (at == feet && MustExit(world, at, exitRow))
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

        internal static Spot? ByLamp(WorldPlan plan, WorldObjects objects, Func<Spot, bool> canStand)
        {
            Spot aim = plan.Start;
            foreach (Find find in plan.Finds)
            {
                int away = plan.Start.X - find.Spot.X;
                if (find.Kind != FindKind.Lamp || find.Spot.Y != plan.Start.Y || Math.Abs(away) < 3 || Math.Abs(away) > 6
                    || objects[find.Spot] is not { Kind: ObjectKind.Lamp, IsOfTheWorld: true })
                    continue;
                aim = Beside(find.Spot, Math.Sign(away));
                if (canStand(aim))
                    return aim;
                Spot other = Beside(find.Spot, -Math.Sign(away));
                if (canStand(other))
                    return other;
                break;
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
