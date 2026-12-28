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

        /// <summary>
        /// It is in no Block, in no shut door, and in ground that this PC knows. Outside the World is Frame, so it is
        /// inside too.
        /// </summary>
        public bool Fits(Spot feet)
        {
            Body body = At(feet);
            int left = (int)Math.Floor(body.X - width / 2f + Body.Touch), right = (int)Math.Floor(body.X + width / 2f - Body.Touch);
            int top = (int)Math.Floor(body.Y + height / 2f - Body.Touch);
            for (int y = feet.Y; y <= top; y++)
                for (int x = left; x <= right; x++)
                {
                    var spot = new Spot(x, y);
                    if (IsUnknown(spot) || IsShut(spot)
                        || world[spot].IsSolid && body.IsIn(spot, world[spot].Shape))
                        return false;
                }
            return true;
        }

        /// <summary>It fits, falls no deeper than that, and can go or dig on from there.</summary>
        public bool IsGood(Spot feet) => Fits(feet) && HasGround(feet) && CanGoOn(feet);

        /// <summary>Whether what is right under these feet is known and holds them.</summary>
        public bool CarriesAt(Spot feet)
        {
            var below = new Spot(feet.X, feet.Y - 1);
            return !IsUnknown(below) && world[below].CarriesFeet;
        }

        public bool HasGround(Spot feet)
        {
            for (int drop = 0; drop <= DeepestDrop; drop++)
            {
                var below = new Spot(feet.X, feet.Y - 1 - drop);
                if (IsUnknown(below))
                    return false;
                if (world[below].CarriesFeet)
                    return true;
            }
            return false;
        }

        private bool CanGoOn(Spot feet)
        {
            foreach (Spot beside in Beside(feet))
                if (Fits(beside) || world[beside].IsSolid && world[beside].Kind != BlockKind.Frame)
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
        public Spot? Nearest(Spot to, Func<Spot, bool> free = null)
        {
            Spot? best = null;
            long bestAway = long.MaxValue;
            int furthest = Math.Max(Math.Max(to.X, world.Width - 1 - to.X), Math.Max(to.Y, world.Height - 1 - to.Y));
            for (int ring = 0; ring <= furthest && (long)ring * ring < bestAway; ring++)
            {
                // Only what is in the World: in a long one, most of a ring is not.
                int left = Math.Max(0, to.X - ring), right = Math.Min(world.Width - 1, to.X + ring);
                foreach (int y in new[] { to.Y - ring, to.Y + ring })
                    for (int x = left; x <= right && y >= 0 && y < world.Height; x++)
                        Look(x, y);
                int low = Math.Max(0, to.Y - ring + 1), high = Math.Min(world.Height - 1, to.Y + ring - 1);
                foreach (int x in new[] { to.X - ring, to.X + ring })
                    for (int y = low; y <= high && x >= 0 && x < world.Width; y++)
                        Look(x, y);
            }
            return best;

            void Look(int x, int y)
            {
                long across = x - to.X, up = y - to.Y, away = across * across + up * up;
                if (away >= bestAway || !IsGood(new Spot(x, y)) || free != null && !free(new Spot(x, y)))
                    return;
                best = new Spot(x, y);
                bestAway = away;
            }
        }

        /// <summary>One can reach through it.</summary>
        public bool IsOpen(Spot spot) => !IsShut(spot) && !world[spot].IsSolid;

        private bool IsUnknown(Spot spot) => isUnknown != null && isUnknown(spot);

        private bool IsShut(Spot spot) => objects.IsShutDoor(spot);
    }
}
