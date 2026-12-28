using System;

namespace Lantern.Rules
{
    /// <summary>
    /// A Singing Dunes cactus pricks standing players (docs/sandbox/lands-table.md). Its prick box is 0.6 × 2.5 inside
    /// the 1 × 3 drawing so a full jump clears it.
    /// </summary>
    public static class Cactus
    {
        public const float PrickWidth = 0.6f, PrickHeight = 2.5f;
        public const int Damage = 5;

        /// <summary>Whether body touches the 0.6 × 2.5 prick box of a cactus at base at with height.</summary>
        public static bool Overlaps(Body body, Spot at, int height)
        {
            if (height <= 0)
                return false;
            float inset = (1f - PrickWidth) / 2f;
            return body.Overlaps(at.X + inset, at.Y, at.X + 1f - inset, at.Y + Math.Min(height, PrickHeight));
        }

        /// <summary>The base Spot of a standing cactus in objects whose prick box meets player, or null.</summary>
        public static Spot? Touched(WorldObjects objects, Body player)
        {
            if (objects == null)
                throw new ArgumentNullException(nameof(objects));
            int left = (int)Math.Floor(player.X - player.Width / 2f);
            int right = (int)Math.Floor(player.X + player.Width / 2f);
            int bottom = (int)Math.Floor(player.Y - player.Height / 2f);
            int top = (int)Math.Floor(player.Y + player.Height / 2f);
            for (int x = left; x <= right; x++)
                for (int y = bottom; y <= top; y++)
                    if (objects[new Spot(x, y)] is WorldObject it && it.Kind == ObjectKind.Cactus
                        && Overlaps(player, it.Spot, it.Height))
                        return it.Spot;
            return null;
        }
    }
}
