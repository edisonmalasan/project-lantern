using System;

namespace Lantern.Rules
{
    /// <summary>
    /// How a Sand Gulp runs apart, and where its flag goes: docs/sandbox/first-lands-mobs.md. WorldHost does it by itself
    /// (MobRunsApart).
    /// </summary>
    public static class SandGulp
    {
        /// <summary>From one running apart to the next.</summary>
        public const double Again = 3;
        /// <summary>How long it builds itself up.</summary>
        public const double Builds = 0.8;
        /// <summary>All damage while it does counts so many times. Not so what burns it.</summary>
        public const int Doubled = 2;
        public const float FlagSpeed = 8;
        public const int FlagFar = 8;
        public const int StepsUp = 1, StepsDown = 2;

        /// <summary>It stands there, and every Block that carries it is loose.</summary>
        internal static bool StandsOnLoose(World world, Mob mob, Spot at)
        {
            if (!MobWalking.CanStand(world, mob, at))
                return false;
            for (int x = at.X; x < at.X + mob.Columns; x++)
            {
                Block under = world[new Spot(x, at.Y - 1)];
                if (under.CarriesFeet && Digging.GroundOf(under.Kind) != Ground.Loose)
                    return false;
            }
            return true;
        }

        /// <summary>One column further along the ground; null if its flag cannot go there.</summary>
        internal static Spot? Next(World world, WorldObjects objects, Mob mob, Spot at, bool right)
        {
            var next = new Spot(at.X + (right ? 1 : -1), at.Y);
            if (!HasRoom(world, objects, mob, next))
            {
                next = new Spot(next.X, at.Y + StepsUp);
                return HasRoom(world, objects, mob, new Spot(at.X, next.Y)) && HasRoom(world, objects, mob, next) && StandsOnLoose(world, mob, next)
                    ? next
                    : (Spot?)null;
            }
            for (int down = 0; down < StepsDown && !MobWalking.CanStand(world, mob, next); down++)
                next = new Spot(next.X, next.Y - 1);
            return HasRoom(world, objects, mob, next) && StandsOnLoose(world, mob, next) ? next : (Spot?)null;
        }

        private static bool HasRoom(World world, WorldObjects objects, Mob mob, Spot at)
        {
            for (int x = at.X; x < at.X + mob.Columns; x++)
                for (int y = at.Y; y < at.Y + mob.Rows; y++)
                    if (objects.IsShutDoor(new Spot(x, y)))
                        return false;
            return MobWalking.HasRoom(world, mob, at);
        }
    }

    /// <summary>The flag of one that has run apart, on its way along the ground.</summary>
    internal sealed class SandFlag
    {
        private readonly Mob mob;
        private readonly bool right;
        private readonly double since;
        // The last place it has reached, and how many columns that is from where it began.
        private Spot at;
        private int gone;
        // Its ground was dug away.
        private Hop falls;
        private double fallsSince;

        /// <summary>It has come to where it builds itself up.</summary>
        public bool IsOver { get; private set; }

        public Body Body { get; private set; }

        public SandFlag(Mob mob, Spot from, bool right, double since)
        {
            this.mob = mob;
            this.right = right;
            this.since = since;
            at = from;
            Body = mob.BodyAt(from);
        }

        /// <summary>Where it will come up if nobody changes the ground. Where it is, if it has no way at all.</summary>
        public Spot Ends(World world, WorldObjects objects)
        {
            Spot end = at;
            for (int far = gone; far < SandGulp.FlagFar && SandGulp.Next(world, objects, mob, end, right) is Spot next; far++)
                end = next;
            return end;
        }

        public void Step(World world, WorldObjects objects, double now)
        {
            if (falls == null)
                Runs(world, objects, now);
            if (falls == null)
                return;
            Body = falls.At(now - fallsSince);
            IsOver = now >= fallsSince + falls.Seconds;
        }

        private void Runs(World world, WorldObjects objects, double now)
        {
            while (true)
            {
                Body = mob.BodyAt(at);
                if (!MobWalking.CanStand(world, mob, at))
                {
                    falls = new Hop(world, mob, at, MobWalking.WhereItLands(world, mob, at));
                    fallsSince = now;
                    return;
                }
                if (gone == SandGulp.FlagFar || !(SandGulp.Next(world, objects, mob, at, right) is Spot next))
                {
                    IsOver = true;
                    return;
                }
                double along = (now - since) * SandGulp.FlagSpeed - gone;
                if (along < 1)
                {
                    Body = new Body(Body.X + (right ? 1 : -1) * (float)Math.Max(0, along), Body.Y, Body.Width, Body.Height);
                    return;
                }
                at = next;
                gone++;
            }
        }
    }
}
