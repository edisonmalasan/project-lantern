using System;

namespace Lantern.Rules
{
    /// <summary>What the bird can see, and where its feet fit.</summary>
    public static class KindShade
    {
        public const float Flight = 7;
        private static Mob Line => Mob.Of(MobKind.KindShade);

        internal static bool Calls(World world, MobState bird, Body player, Vitals life)
        {
            if (2 * life.Health >= life.Most || !MobSight.Sees(world, bird.X, bird.Y, player, Line.Sight))
                return false;
            for (int row = (int)Math.Floor(player.Y); row < world.Height; row++)
                if (world[new Spot((int)Math.Floor(player.X), row)].IsSolid)
                    return false;
            return true;
        }

        // The closest free place beside the player. Look from the left, so it wins a tie.
        internal static Spot? Beside(World world, WorldObjects objects, Body player)
        {
            Spot? best = null;
            float distance = float.PositiveInfinity;
            int feet = (int)Math.Floor(player.Y - player.Height / 2 + Body.Touch);
            for (int x = (int)Math.Ceiling(player.X - 3); x <= player.X + 3; x++)
            {
                if (Math.Abs(player.X - x) < (Line.Width + player.Width) / 2)
                    continue;
                for (int y = Math.Max(0, feet - (int)MobSpawning.NearUp); y <= feet + (int)MobSpawning.NearUp; y++)
                {
                    float square = (player.X - x) * (player.X - x) + (y - feet) * (y - feet);
                    var at = new Spot(x - Line.Columns / 2, y);
                    if (square >= distance || !MobWalking.CanStand(world, Line, at) || !Fits(world, objects, at))
                        continue;
                    distance = square;
                    best = at;
                }
            }
            return best;
        }

        internal static bool Fits(World world, WorldObjects objects, Spot at)
        {
            if (!MobFloating.HasRoom(world, Line, at))
                return false;
            for (int x = 0; x < Line.Columns; x++)
                for (int y = 0; y < Line.Rows; y++)
                    if (objects.IsShutDoor(new Spot(at.X + x, at.Y + y)))
                        return false;
            return true;
        }

        public static bool Covers(World world, MobState bird, Body player) =>
            Math.Abs(player.X - bird.X) <= 3 && Math.Abs(player.Y - bird.Y) <= Line.Height / 2
            && MobSight.IsClear(world, bird.X, bird.Y, player.X, player.Y);

        /// <summary>The warning is the full column. A new Block may shorten the strike.</summary>
        public static Body Beak(MobState bird, World world = null)
        {
            float column = bird.Act == MobAct.Warns && bird.AttackAim(bird.Since).HasValue
                ? Math.Clamp(bird.AimX, bird.X - 3, bird.X + 3) : bird.X;
            float top = bird.Y + Line.Height / 2, bottom = top - Line.Height;
            if (world != null)
                for (int y = (int)Math.Ceiling(top) - 1; y >= Math.Floor(bottom); y--)
                    for (int x = (int)Math.Floor(column - 0.5f); x < column + 0.5f; x++)
                        if (world[new Spot(x, y)].IsSolid)
                            bottom = Math.Min(top, y + 1);
            return new Body(column, (top + bottom) / 2, 1, top - bottom);
        }

        /// <summary>The head (0), left leg (1) and right leg (2). There is no box for the skin.</summary>
        public static Body? Part(MobState bird, byte part)
        {
            float feet = bird.Y - Line.Height / 2;
            if (part == 0)
                return new Body(bird.X, bird.Act == MobAct.Rests ? feet + 0.5f : feet + 3.5f, 1, 1);
            if (part != 1 && part != 2)
                return null;
            float side = (Line.Width - 0.3f) / 2;
            return new Body(bird.X + (part == 1 ? -side : side), feet + 1, 0.3f, 2);
        }

        /// <summary>On the attacker's PC. Test the head first so a blow across it and a leg gives only the better hit.</summary>
        public static HitTarget? Touches(int id, MobState bird, Body blow)
        {
            for (byte part = 0; part <= 2; part++)
                if (Part(bird, part).Value.Overlaps(blow.X - blow.Width / 2, blow.Y - blow.Height / 2,
                    blow.X + blow.Width / 2, blow.Y + blow.Height / 2))
                    return HitTarget.Mob(id, part);
            return null;
        }
    }
}
