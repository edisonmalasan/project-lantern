using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// Where a body of one size can be put at once in a World that is dug and built in. A place is the Spot of its feet;
    /// the body stands in the middle of that column.
    /// </summary>
    internal sealed class Footing
    {
        /// <summary>Nobody is put over a deeper drop, in Blocks.</summary>
        public const int DeepestDrop = 3;

        private readonly World world;
        private readonly WorldObjects objects;
        private readonly Func<Spot, bool> isUnknown;
        private readonly float width, height;

        /// <summary>isUnknown is ArrivedChunks.IsUnknown on a Guest's PC, and null on the Host's.</summary>
        public Footing(World world, WorldObjects objects, float width, float height, Func<Spot, bool> isUnknown = null)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            if (!(width > 0 && width < 3 && height > 0 && height < 5))
                throw new ArgumentOutOfRangeException(nameof(width), $"Nobody is {width} x {height}.");
            this.width = width;
            this.height = height;
            this.isUnknown = isUnknown;
        }

        public Body At(Spot feet) => new Body(feet.X + 0.5f, feet.Y + height / 2f, width, height);

        /// <summary>The Spot in which somebody's feet are.</summary>
        public static Spot FeetOf(Body body) =>
            new Spot((int)Math.Floor(body.X), (int)Math.Floor(body.Y - body.Height / 2f + Body.Touch));

        /// <summary>It is in no Block, in no shut door, inside the World, and in ground that this PC knows.</summary>
        public bool Fits(Spot feet)
        {
            Body body = At(feet);
            int left = (int)Math.Floor(body.X - width / 2f + Body.Touch), right = (int)Math.Floor(body.X + width / 2f - Body.Touch);
            int top = (int)Math.Floor(body.Y + height / 2f - Body.Touch);
            for (int y = feet.Y; y <= top; y++)
                for (int x = left; x <= right; x++)
                {
                    var spot = new Spot(x, y);
                    if (!world.Contains(spot) || IsUnknown(spot) || IsShut(spot)
                        || world[spot].IsSolid && body.IsIn(spot, world[spot].Shape))
                        return false;
                }
            return true;
        }

        /// <summary>It fits, falls no deeper than that, and can go or dig on from there.</summary>
        public bool IsGood(Spot feet) => Fits(feet) && HasGround(feet) && CanGoOn(feet);

        /// <summary>Under the World is Frame: one can stand on it.</summary>
        public bool HasGround(Spot feet)
        {
            for (int drop = 0; drop <= DeepestDrop; drop++)
            {
                var below = new Spot(feet.X, feet.Y - 1 - drop);
                if (below.Y < 0)
                    return true;
                if (!world.Contains(below) || IsUnknown(below))
                    return false;
                if (world[below].CarriesFeet)
                    return true;
            }
            return false;
        }

        private bool CanGoOn(Spot feet)
        {
            foreach (Spot beside in Beside(feet))
                if (Fits(beside) || world.Contains(beside) && !IsUnknown(beside) && world[beside].IsSolid && world[beside].Kind != BlockKind.Frame)
                    return true;
            return false;
        }

        public static Spot[] Beside(Spot spot) => new[]
        {
            new Spot(spot.X + 1, spot.Y), new Spot(spot.X - 1, spot.Y), new Spot(spot.X, spot.Y + 1), new Spot(spot.X, spot.Y - 1)
        };

        /// <summary>
        /// The good place nearest to this Spot, however far, or null if the whole World has none. In rings, so that it is
        /// quick where there is one near by.
        /// </summary>
        public Spot? Nearest(Spot to)
        {
            Spot? best = null;
            long bestAway = long.MaxValue;
            int furthest = Math.Max(Math.Max(to.X, world.Width - 1 - to.X), Math.Max(to.Y, world.Height - 1 - to.Y));
            for (int ring = 0; ring <= furthest && (long)ring * ring < bestAway; ring++)
                for (int y = Math.Max(0, to.Y - ring); y <= Math.Min(world.Height - 1, to.Y + ring); y++)
                {
                    bool isEdge = y == to.Y - ring || y == to.Y + ring;
                    for (int x = to.X - ring; x <= to.X + ring; x += isEdge || ring == 0 ? 1 : 2 * ring)
                    {
                        var spot = new Spot(x, y);
                        long across = x - to.X, up = y - to.Y, away = across * across + up * up;
                        if (away >= bestAway || x < 0 || x >= world.Width || !IsGood(spot))
                            continue;
                        best = spot;
                        bestAway = away;
                    }
                }
            return best;
        }

        public bool IsOpen(Spot spot) => world.Contains(spot) && !IsUnknown(spot) && !IsShut(spot) && !world[spot].IsSolid;

        private bool IsUnknown(Spot spot) => isUnknown != null && isUnknown(spot);

        private bool IsShut(Spot spot) => objects[spot] is WorldObject there && there.Kind == ObjectKind.Door && !there.IsOpen;
    }
}
