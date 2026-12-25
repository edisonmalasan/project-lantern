using System;

namespace Lantern.Rules
{
    /// <summary>What a climbing Mob holds on to. Each is a quarter turn to the left from the one before.</summary>
    public enum ClimbsOn
    {
        Floor,
        RightWall,
        Ceiling,
        LeftWall
    }

    /// <summary>Where a climbing Mob is on its surface, and which way it goes there.</summary>
    public readonly struct Climb : IEquatable<Climb>
    {
        /// <summary>The left one of the Spots it takes up, in the lowest row.</summary>
        public readonly Spot At;
        public readonly ClimbsOn On;
        /// <summary>To the right on a floor, up a right wall, to the left on a ceiling and down a left wall; or the other way.</summary>
        public readonly bool Forwards;
        /// <summary>It is going round an outer corner, and until its next step holds on to that alone.</summary>
        public readonly bool OnCorner;

        public Climb(Spot at, ClimbsOn on = ClimbsOn.Floor, bool forwards = true, bool onCorner = false)
        {
            At = at;
            On = on;
            Forwards = forwards;
            OnCorner = onCorner;
        }

        public bool Equals(Climb other) => At == other.At && On == other.On && Forwards == other.Forwards && OnCorner == other.OnCorner;
        public override bool Equals(object other) => other is Climb climb && Equals(climb);
        public override int GetHashCode() => HashCode.Combine(At, On, Forwards, OnCorner);
        public override string ToString() => $"{At} {On} {(Forwards ? "forwards" : "backwards")}{(OnCorner ? " on a corner" : "")}";
    }

    /// <summary>
    /// How a climbing Mob gets about: along floor, wall and ceiling, round inner and outer corners, one Spot at a time. It
    /// never lets go to cross a gap. Frame, which is all round the World, holds nobody: there is the end of its way.
    ///
    /// It reads the World as it is at every call, so what was dug or placed counts at once.
    /// </summary>
    public static class MobClimbing
    {
        /// <summary>Whether it can be here: it has room, and one of its sides is on something that holds it.</summary>
        public static bool CanHold(World world, Mob mob, Spot at)
        {
            if (!MobWalking.HasRoom(world, mob, at))
                return false;
            for (int on = 0; on < 4; on++)
                if (Holds(world, mob, at, (ClimbsOn)on))
                    return true;
            return false;
        }

        /// <summary>
        /// Its body there: against what it holds on to, and not turned, so what can be hit is the same box on a wall.
        /// </summary>
        public static Body BodyAt(Mob mob, Climb climb)
        {
            (int x, int y) = To(climb.On);
            return new Body(climb.At.X + mob.Columns / 2f + x * (mob.Columns - mob.Width) / 2,
                climb.At.Y + mob.Rows / 2f + y * (mob.Rows - mob.Height) / 2, mob.Width, mob.Height);
        }

        /// <summary>
        /// What it holds on to: what it did, if that is still there, or another side that something is right beside. At an
        /// outer corner that is what its next step goes along. Null if nothing holds it, also if there is more of its surface
        /// further on: then it Falls.
        /// </summary>
        public static ClimbsOn? Grip(World world, Mob mob, Climb climb)
        {
            if (climb.OnCorner)
            {
                Spot to = Ahead(climb.At, climb.On, climb.Forwards);
                if (MobWalking.HasRoom(world, mob, to) && Holds(world, mob, to, climb.On))
                    return climb.On;
            }
            ClimbsOn on = climb.On;
            for (int i = 0; i < 4; i++, on = Turn(on, 1))
                if (Holds(world, mob, climb.At, on))
                    return on;
            return null;
        }

        /// <summary>Its next step along its surface, the way it goes. The same place, if it can go no further.</summary>
        public static Climb Next(World world, Mob mob, Climb from)
        {
            if (!(Grip(world, mob, from) is ClimbsOn on))
                return from;
            int turn = from.Forwards ? 1 : -1;
            for (int i = 0; i < 4; i++)
            {
                Spot to = Ahead(from.At, on, from.Forwards);
                if (MobWalking.HasRoom(world, mob, to))
                    return Holds(world, mob, to, on) ? new Climb(to, on, from.Forwards)
                        : IsBeside(world, mob, to, on, block => block.IsSolid) ? from
                        // Past an edge it holds on to the corner alone, and goes round it with the next step.
                        : new Climb(to, Turn(on, -turn), from.Forwards, onCorner: true);
                // What is in its way it goes along next.
                on = Turn(on, turn);
                if (!Holds(world, mob, from.At, on))
                    return from;
            }
            return from;
        }

        /// <summary>The same place, the other way.</summary>
        public static Climb Turned(World world, Mob mob, Climb climb)
        {
            ClimbsOn? grip = Grip(world, mob, climb);
            if (grip is ClimbsOn on && !Holds(world, mob, climb.At, on))
                // At an outer corner it goes back along the side that it came from.
                return new Climb(climb.At, Turn(on, climb.Forwards ? 1 : -1), !climb.Forwards, onCorner: true);
            return new Climb(climb.At, grip ?? climb.On, !climb.Forwards);
        }

        // So many steps each way it looks to find out which one leads away.
        private const int LooksAhead = 4;

        /// <summary>The same place, turned to the way that leads away from there.</summary>
        public static Climb Away(World world, Mob mob, Climb from, float x, float y)
        {
            Climb turned = Turned(world, mob, from), on = from, back = turned;
            for (int i = 0; i < LooksAhead; i++)
            {
                on = Next(world, mob, on);
                back = Next(world, mob, back);
            }
            return Square(mob, back, x, y) > Square(mob, on, x, y) ? turned : from;
        }

        /// <summary>
        /// Its next step, whichever way comes nearest to there. The same place, if neither comes nearer than it is.
        /// </summary>
        public static Climb Nearer(World world, Mob mob, Climb from, float x, float y)
        {
            Climb nearest = from;
            foreach (Climb way in new[] { from, Turned(world, mob, from) })
            {
                Climb next = Next(world, mob, way);
                if (IsNearer(mob, next, nearest, x, y))
                    nearest = next;
            }
            return nearest;
        }

        /// <summary>Whether this place is nearer to there than the other one.</summary>
        public static bool IsNearer(Mob mob, Climb climb, Climb other, float x, float y) => Square(mob, climb, x, y) < Square(mob, other, x, y);

        /// <summary>Whether it still has room and a hold there.</summary>
        public static bool CanStay(World world, Mob mob, Climb climb) =>
            MobWalking.HasRoom(world, mob, climb.At) && Grip(world, mob, climb) != null;

        /// <summary>Where one that has lost its hold comes to lie: straight down, on the next ground.</summary>
        public static Climb Falls(World world, Mob mob, Climb from)
        {
            Spot at = from.At;
            while (MobWalking.HasRoom(world, mob, new Spot(at.X, at.Y - 1)))
                at = new Spot(at.X, at.Y - 1);
            return new Climb(at, ClimbsOn.Floor, from.Forwards);
        }

        private static float Square(Mob mob, Climb climb, float x, float y)
        {
            Body there = BodyAt(mob, climb);
            return (there.X - x) * (there.X - x) + (there.Y - y) * (there.Y - y);
        }

        private static ClimbsOn Turn(ClimbsOn on, int turn) => (ClimbsOn)(((int)on + turn + 4) % 4);

        private static (int X, int Y) To(ClimbsOn on) => on switch
        {
            ClimbsOn.Floor => (0, -1),
            ClimbsOn.RightWall => (1, 0),
            ClimbsOn.Ceiling => (0, 1),
            _ => (-1, 0)
        };

        // Forwards is a quarter turn to the left from what it holds on to.
        private static Spot Ahead(Spot at, ClimbsOn on, bool forwards)
        {
            (int x, int y) = To(Turn(on, forwards ? 1 : -1));
            return new Spot(at.X + x, at.Y + y);
        }

        private static bool Holds(World world, Mob mob, Spot at, ClimbsOn on) =>
            IsBeside(world, mob, at, on, block => block.IsSolid && block.Kind != BlockKind.Frame);

        // Whether one like that is right beside this side of it.
        private static bool IsBeside(World world, Mob mob, Spot at, ClimbsOn on, Func<Block, bool> isOne)
        {
            (int x, int y) = To(on);
            for (int across = 0; across < mob.Columns; across++)
                for (int up = 0; up < mob.Rows; up++)
                {
                    var spot = new Spot(at.X + across + x, at.Y + up + y);
                    bool isInIt = spot.X >= at.X && spot.X < at.X + mob.Columns && spot.Y >= at.Y && spot.Y < at.Y + mob.Rows;
                    if (!isInIt && isOne(world[spot]))
                        return true;
                }
            return false;
        }
    }
}
