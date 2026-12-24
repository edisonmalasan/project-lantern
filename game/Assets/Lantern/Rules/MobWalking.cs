using System;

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
            if (!mob.Walks)
                throw new ArgumentException("It does not walk.", nameof(mob));
            if (!world.Contains(from))
                return new MobWay(false, from);
            // Nothing carries it: it falls first, and that is where it goes next.
            Spot stands = from;
            while (!IsCarried(world, mob, stands) && HasRoom(world, mob, new Spot(stands.X, stands.Y - 1)))
                stands = new Spot(stands.X, stands.Y - 1);
            MobWay way = FromStanding(world, mob, stands, player);
            return stands == from ? way : new MobWay(way.Reaches, stands);
        }

        private static MobWay FromStanding(World world, Mob mob, Spot from, Body player)
        {
            int column = (int)Math.Floor(player.X);
            int row = GroundUnder(world, column, player);

            int left = Math.Max(0, from.X - (int)MobSpawning.NearAcross);
            int right = Math.Min(world.Width - 1, from.X + (int)MobSpawning.NearAcross);
            // The lowest row looked at only shows that there is more below: nothing is found standing on it.
            int bottom = Math.Max(0, from.Y - (int)MobSpawning.NearUp - 1);
            int top = Math.Min(world.Height - 1, from.Y + (int)MobSpawning.NearUp);
            var area = new Area(left, bottom, right - left + 1, top - bottom + 1);

            // A body wider than one Block is over a gap for less of the way across it.
            var gait = new Walker.Gait
            {
                JumpUp = JumpUp, JumpAcross = 1, DashAcross = JumpOver + 2 - mob.Columns, FarOnlyOverGaps = true
            };
            Walk walk = new Walker(world, area, mob.Columns, gait).From(from, digs: false);

            Spot? toThem = walk.TowardsOne(place => place.Y == row && column >= place.X - 1 && column <= place.X + mob.Columns);
            if (toThem is Spot next)
                return new MobWay(true, next);
            return new MobWay(false, walk.TowardsNearest(place =>
            {
                Body there = mob.BodyAt(place);
                return (there.X - player.X) * (there.X - player.X) + (there.Y - player.Y) * (there.Y - player.Y);
            }));
        }

        // The row the player stands in, or would land in.
        private static int GroundUnder(World world, int column, Body player)
        {
            int row = (int)Math.Ceiling(player.Y - player.Height / 2f - Body.Touch);
            while (row > 0 && !world[new Spot(column, row - 1)].CarriesFeet)
                row--;
            return row;
        }

        private static bool HasRoom(World world, Mob mob, Spot at)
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
