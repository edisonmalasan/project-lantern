using System;

namespace Lantern.Rules
{
    /// <summary>
    /// What Hard Head does on a dash (#91, section 8): the Host sweeps the player's 0.8 square horizontally at 22 for
    /// 0.16 s up to cover and pushes each eligible small Mob touched 3 Blocks that way over MobPush.Lasts.
    /// </summary>
    public static class HardHead
    {
        public const float Speed = 22f, Lasts = 0.16f, Square = 0.8f, PushFar = 3f;
        public const double Cooldown = 0.35;

        /// <summary>
        /// Where the swept 0.8 square stops and its full bounding box (Left, Bottom, Right, Top). Solid Blocks and shut
        /// doors stop the sweep; Platforms let it pass.
        /// </summary>
        public static (float StopX, float Left, float Bottom, float Right, float Top) Sweep(
            World world, WorldObjects objects, float x, float y, bool facesLeft)
        {
            float half = Square / 2f;
            float endX = x + (facesLeft ? -1f : 1f) * Speed * Lasts;
            CellHit? hit = CellCast.First(world, x, y, endX, y, half - Body.Touch, platformsStop: false, objects: objects);
            float stopX = hit?.X ?? endX;
            return (stopX, Math.Min(x, stopX) - half, y - half, Math.Max(x, stopX) + half, y + half);
        }
    }
}
