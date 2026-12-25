using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>Make once at the warning. Time starts at the end of the warning.</summary>
    public sealed class Arm
    {
        private readonly ArmShape shape;
        private readonly World world;
        private readonly WorldObjects objects;
        private readonly HashSet<int> hit = new HashSet<int>();
        private readonly float from;
        private readonly int way;

        public readonly float Height, Warned;

        public Arm(ArmShape shape, World world, WorldObjects objects, Body mob, Body player)
        {
            this.shape = shape;
            this.world = world;
            this.objects = objects;
            way = player.X >= mob.X ? 1 : -1;
            from = mob.X + way * mob.Width / 2;
            float lift = Math.Max(0, (mob.Height - shape.High) / 2);
            Height = Math.Clamp(player.Y, mob.Y - lift, mob.Y + lift);
            Warned = Free(shape.Far);
        }

        private float Free(float far)
        {
            int first = way > 0 ? (int)Math.Floor(from) : (int)Math.Ceiling(from) - 1;
            int bottom = (int)Math.Floor(Height - shape.High / 2);
            for (int x = first; ; x += way)
            {
                float distance = way > 0 ? x - from : from - (x + 1);
                if (distance >= far)
                    return far;
                for (int y = bottom; y < Height + shape.High / 2; y++)
                {
                    var spot = new Spot(x, y);
                    if (world[spot].IsSolid || objects.IsShutDoor(spot))
                        return Math.Max(0, distance);
                }
            }
        }

        public float Reach(double seconds) => Free(Math.Clamp((float)seconds * shape.Speed, 0, Warned));

        public bool TryHit(int player, Body body, double seconds)
        {
            if (seconds <= 0 || seconds > shape.LastsFor)
                return false;
            float far = Reach(seconds);
            float left = way > 0 ? from : from - far;
            return far > 0 && body.Overlaps(left, Height - shape.High / 2, left + far, Height + shape.High / 2)
                && hit.Add(player);
        }
    }
}
