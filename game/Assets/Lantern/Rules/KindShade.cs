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
    }
}
