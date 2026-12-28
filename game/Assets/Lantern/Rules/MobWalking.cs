using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>What a walking Mob does next on its way to a player.</summary>
    public readonly struct MobWay
    {
        /// <summary>Whether there is a way at all.</summary>
        public readonly bool Reaches;
        /// <summary>The next place it goes to: where it is, when it goes nowhere.</summary>
        public readonly Spot Next;

        public MobWay(bool reaches, Spot next)
        {
            Reaches = reaches;
            Next = next;
        }
    }

    /// <summary>
    /// How a walking Mob gets about on ground that changes: it steps up 1, jumps 2 up and across a gap of 2, and drops
    /// any height. A place is named by the left one of the Spots it takes up, in the row of its feet. A slope or a
    /// half fills its Spot.
    ///
    /// One that hops goes the same ways in hops: over ground as far as its HopShape says, up and over gaps as the others.
    ///
    /// It reads the World as it is at every call and remembers nothing, so what was dug or placed counts at once. No
    /// chance and no clock: the same Blocks and the same bodies give the same answer on every PC.
    /// </summary>
    public static class MobWalking
    {
        /// <summary>How high it jumps, and across how wide a gap, in Blocks.</summary>
        public const int JumpUp = 2, JumpOver = 2;

        /// <summary>
        /// Whether it can stand here: its whole body is in free Spots, and something under one of its columns carries
        /// it.
        /// </summary>
        public static bool CanStand(World world, Mob mob, Spot at) => HasRoom(world, mob, at) && IsCarried(world, mob, at);

        /// <summary>The place a Mob with this body is at.</summary>
        public static Spot PlaceOf(Mob mob, Body body) => new Spot(
            (int)Math.Floor(body.X - mob.Columns / 2f + 0.5f), (int)Math.Ceiling(body.Y - body.Height / 2f - Body.Touch));

        /// <summary>
        /// The way from where it is to the player: to stand under or right beside them, on the ground they stand on or
        /// would land on. It is looked for no further than near: MobSpawning.NearAcross to each side and NearUp up and
        /// down, so one call looks at 65 by 42 Spots at the most, however far off the player is. Without a way it goes
        /// as near as it can without getting stuck there. From a place outside the World there is no way.
        ///
        /// When to ask: when a Mob has finished a step, when its player's Spot changed or when a Chunk near it changed.
        /// Never every frame.
        /// </summary>
        public static MobWay Way(World world, Mob mob, Spot from, Body player)
        {
            if (!mob.GoesOnGround)
                throw new ArgumentException("It neither walks nor hops.", nameof(mob));
            if (!world.Contains(from))
                return new MobWay(false, from);
            Spot stands = WhereItLands(world, mob, from);
            MobWay way = FromStanding(world, mob, stands, player);
            return stands == from ? way : new MobWay(way.Reaches, stands);
        }

        /// <summary>
        /// What a walking Mob does next to get away: towards the place farthest from the nearest player that it can get
        /// to without any step on the other side of them, so that it never runs past. Reaches is false when it is
        /// cornered. It looks as far as Way does.
        /// </summary>
        public static MobWay Away(World world, Mob mob, Spot from, IReadOnlyList<Body> players)
        {
            if (!mob.GoesOnGround)
                throw new ArgumentException("It neither walks nor hops.", nameof(mob));
            if (!world.Contains(from) || players.Count == 0)
                return new MobWay(false, from);
            Spot stands = WhereItLands(world, mob, from);
            if (stands != from)
                return new MobWay(true, stands);
            Body here = mob.BodyAt(from);
            Body near = players[0];
            foreach (Body player in players)
                if (Square(player, here) < Square(near, here))
                    near = player;
            // Where a step would be past them it does not look at all, so no way leads through there either.
            int leftmost = 0, rightmost = world.Width - 1;
            if (here.X > near.X)
                leftmost = (int)Math.Ceiling(near.X - mob.Columns / 2f);
            else if (here.X < near.X)
                rightmost = (int)Math.Floor(near.X - mob.Columns / 2f) + mob.Columns - 1;
            Spot next = WalkFrom(world, mob, from, leftmost, rightmost).TowardsNearest(place =>
            {
                Body there = mob.BodyAt(place);
                float closest = float.MaxValue;
                foreach (Body player in players)
                    closest = Math.Min(closest, Square(player, there));
                return -closest;
            });
            return new MobWay(next != from, next);
        }

        /// <summary>
        /// What a walking Mob does next while it waits for its turn to attack (Mob.KeepsFrom): away from whoever is too
        /// near, after its own player if they are too far off, and between that it stands. One that keeps no distance just
        /// goes its Way. player is the one it is after, players are all it runs from.
        /// </summary>
        public static MobWay Keep(World world, Mob mob, Spot from, Body player, IReadOnlyList<Body> players)
        {
            Body here = mob.BodyAt(from);
            foreach (Body one in players)
                if (Square(one, here) < mob.KeepsFrom * mob.KeepsFrom)
                    return Away(world, mob, from, players);
            if (Square(player, here) > mob.KeepsTo * mob.KeepsTo)
                return Way(world, mob, from, player);
            return new MobWay(true, world.Contains(from) ? WhereItLands(world, mob, from) : from);
        }

        private static float Square(Body a, Body b) => (a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y);

        // Where nothing carries it, it falls first, and that is where it goes next.
        internal static Spot WhereItLands(World world, Mob mob, Spot from)
        {
            while (!IsCarried(world, mob, from) && HasRoom(world, mob, new Spot(from.X, from.Y - 1)))
                from = new Spot(from.X, from.Y - 1);
            return from;
        }

        private static MobWay FromStanding(World world, Mob mob, Spot from, Body player)
        {
            int column = (int)Math.Floor(player.X);
            int row = GroundUnder(world, column, player);
            Walk walk = WalkFrom(world, mob, from);

            Spot? toThem = walk.TowardsOne(place => place.Y == row && column >= place.X - 1 && column <= place.X + mob.Columns);
            if (toThem is Spot next)
                return new MobWay(true, next);
            return new MobWay(false, walk.TowardsNearest(place => Square(mob.BodyAt(place), player)));
        }

        /// <summary>Every place it can get to from this one, no further than Way looks. None if it cannot stand here.</summary>
        internal static HashSet<Spot> PlacesFrom(World world, Mob mob, Spot from) =>
            world.Contains(from) && CanStand(world, mob, from) ? new HashSet<Spot>(WalkFrom(world, mob, from).Places) : new HashSet<Spot>();

        // Everywhere it can get from here, no further than near and within these columns.
        private static Walk WalkFrom(World world, Mob mob, Spot from, int leftmost = 0, int rightmost = int.MaxValue)
        {
            int left = Math.Max(Math.Max(0, leftmost), from.X - (int)MobSpawning.NearAcross);
            int right = Math.Min(Math.Min(world.Width - 1, rightmost), from.X + (int)MobSpawning.NearAcross);
            // The lowest row looked at only shows that there is more below: nothing is found standing on it.
            int bottom = Math.Max(0, from.Y - (int)MobSpawning.NearUp - 1);
            int top = Math.Min(world.Height - 1, from.Y + (int)MobSpawning.NearUp);
            var area = new Area(left, bottom, right - left + 1, top - bottom + 1);

            // A body wider than one Block is over a gap for less of the way across it.
            var gait = new Walker.Gait
            {
                JumpUp = JumpUp, JumpAcross = 1, DashAcross = JumpOver + 2 - mob.Columns, FarOnlyOverGaps = true
            };
            if (mob.Hop != null)
            {
                // The widest gap in places: one Mob two wide stands on either side of a gap of 2, with one place between.
                int gaps = JumpOver + 1 - mob.Columns;
                gait = new Walker.Gait
                {
                    // A narrow hopper may need an extra column to clear a gap. On level ground
                    // it still stops at its usual distance.
                    JumpUp = mob.Hop.Step, JumpAcross = mob.Hop.Far <= gaps ? mob.Hop.Far : 1,
                    FarOnlyOverGaps = mob.Hop.Far <= gaps, DashAcross = Math.Max(mob.Hop.Far, gaps + 1),
                    GapsAcross = gaps, FarthestFirst = true
                };
            }
            // Never less than two, also for one that is 1 high: a hop needs the room above it (Hop).
            return new Walker(world, area, mob.Columns, Math.Max(2, mob.Rows), gait).From(from, digs: false);
        }

        // The row the player stands in, or would land in.
        private static int GroundUnder(World world, int column, Body player)
        {
            int row = (int)Math.Ceiling(player.Y - player.Height / 2f - Body.Touch);
            while (row > 0 && !world[new Spot(column, row - 1)].CarriesFeet)
                row--;
            return row;
        }

        /// <summary>Whether it has room at every place from this one's column to that one, so many rows higher.</summary>
        internal static bool HasRoom(World world, Mob mob, Spot from, int toColumn, int higher)
        {
            for (int x = Math.Min(from.X, toColumn); x <= Math.Max(from.X, toColumn); x++)
                if (!HasRoom(world, mob, new Spot(x, from.Y + higher)))
                    return false;
            return true;
        }

        internal static bool HasRoom(World world, Mob mob, Spot at)
        {
            for (int x = 0; x < mob.Columns; x++)
                for (int y = 0; y < mob.Rows; y++)
                    if (world[new Spot(at.X + x, at.Y + y)].IsSolid)
                        return false;
            return true;
        }

        private static bool IsCarried(World world, Mob mob, Spot at)
        {
            for (int x = 0; x < mob.Columns; x++)
                if (world[new Spot(at.X + x, at.Y - 1)].CarriesFeet)
                    return true;
            return false;
        }
    }
}
