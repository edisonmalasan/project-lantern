using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>
    /// Which Chunk views the game has on this PC, and which to make, draw again or free. Ask Look in every picture, and
    /// do as it says in the same one: draw each Chunk of the first list with ChunkPainter, in a view made now if there is
    /// none, and free the views of the second. A new one for each World. When to draw again does not hang on the look.
    /// </summary>
    public sealed class ChunkViews
    {
        /// <summary>A view is made this near the picture, in Blocks, and freed only further off than KeptWithin.</summary>
        public const float MadeWithin = 8, KeptWithin = 16;

        // The Chunks beside, below and above, and those at the corners.
        private static readonly (int X, int Y)[] sides = { (-1, 0), (1, 0), (0, -1), (0, 1), (-1, -1), (1, -1), (-1, 1), (1, 1) };

        // What a view was drawn from: its own versions, and of each Chunk round it the Blocks that touch it, null where
        // the ground is not there.
        private sealed class View
        {
            public int Blocks, Objects;
            public readonly int[] Versions = new int[sides.Length];
            public readonly Block?[][] Borders = new Block?[sides.Length][];
        }

        private readonly World world;
        private readonly WorldObjects objects;
        private readonly Func<Chunk, bool> has;
        private readonly Dictionary<Chunk, View> views = new Dictionary<Chunk, View>();

        /// <summary>has: ArrivedChunks.Has on a Guest's PC, null on the Host's.</summary>
        public ChunkViews(World world, WorldObjects objects, Func<Chunk, bool> has = null)
        {
            this.world = world ?? throw new ArgumentNullException(nameof(world));
            this.objects = objects ?? throw new ArgumentNullException(nameof(objects));
            this.has = has;
        }

        public IReadOnlyCollection<Chunk> Made => views.Keys;

        /// <summary>
        /// draw: at most so many Chunks, the nearest first; what does not fit comes at a later call. free: all that are
        /// far now, or whose ground is not there any more. Both lists are cleared first.
        /// </summary>
        public void Look(Picture picture, int most, List<Chunk> draw, List<Chunk> free)
        {
            if (most < 1)
                throw new ArgumentOutOfRangeException(nameof(most), most, "Nothing would ever be drawn.");
            draw.Clear();
            free.Clear();
            // Ground that a Guest has left is unknown again, and its view goes with it.
            foreach (Chunk chunk in views.Keys)
                if (!IsNear(picture, chunk, KeptWithin) || !IsThere(chunk))
                    free.Add(chunk);
            foreach (Chunk chunk in free)
                views.Remove(chunk);

            foreach (KeyValuePair<Chunk, View> view in views)
                if (HasChanged(view.Key, view.Value))
                    draw.Add(view.Key);
            AddNew(picture, draw);

            List<Chunk> nearest = draw.OrderBy(chunk => Far(picture, chunk)).ThenBy(chunk => chunk.Y).ThenBy(chunk => chunk.X)
                .Take(most).ToList();
            draw.Clear();
            draw.AddRange(nearest);
            foreach (Chunk chunk in draw)
                Remember(chunk);
        }

        private void AddNew(Picture picture, List<Chunk> into)
        {
            // Held to the World before they are numbers of Chunks: a camera may be anywhere.
            int Number(float block, int blocks) => (int)Math.Floor(Math.Clamp(block, 0, blocks - 1) / Chunk.Size);
            float across = picture.Width / 2 + MadeWithin, up = picture.Height / 2 + MadeWithin;
            for (int y = Number(picture.Y - up, world.Height); y <= Number(picture.Y + up, world.Height); y++)
                for (int x = Number(picture.X - across, world.Width); x <= Number(picture.X + across, world.Width); x++)
                {
                    var chunk = new Chunk(x, y);
                    if (!views.ContainsKey(chunk) && IsThere(chunk) && IsNear(picture, chunk, MadeWithin))
                        into.Add(chunk);
                }
        }

        private static bool IsNear(Picture picture, Chunk chunk, float within)
        {
            Spot corner = chunk.Corner;
            return corner.X < picture.X + picture.Width / 2 + within && corner.X + Chunk.Size > picture.X - picture.Width / 2 - within
                && corner.Y < picture.Y + picture.Height / 2 + within && corner.Y + Chunk.Size > picture.Y - picture.Height / 2 - within;
        }

        // Squared, from the middle of the picture to the middle of the Chunk.
        private static float Far(Picture picture, Chunk chunk)
        {
            float across = chunk.Corner.X + Chunk.Size / 2f - picture.X, up = chunk.Corner.Y + Chunk.Size / 2f - picture.Y;
            return across * across + up * up;
        }

        private bool IsThere(Chunk chunk) => has == null || has(chunk);

        private bool IsInside(Chunk chunk) => chunk.X >= 0 && chunk.Y >= 0 && world.Contains(chunk.Corner);

        private int VersionOf(Chunk chunk) => IsThere(chunk) ? world.VersionOf(chunk) : -1;

        private bool HasChanged(Chunk chunk, View view)
        {
            if (world.VersionOf(chunk) != view.Blocks || objects.VersionOf(chunk) != view.Objects)
                return true;
            for (int side = 0; side < sides.Length; side++)
            {
                var next = new Chunk(chunk.X + sides[side].X, chunk.Y + sides[side].Y);
                if (!IsInside(next) || VersionOf(next) == view.Versions[side])
                    continue;
                // Something changed over there. It matters only if it changed along this border.
                if (!Border(chunk, side).SequenceEqual(view.Borders[side]))
                    return true;
                view.Versions[side] = VersionOf(next);
            }
            return false;
        }

        private void Remember(Chunk chunk)
        {
            if (!views.TryGetValue(chunk, out View view))
                views.Add(chunk, view = new View());
            view.Blocks = world.VersionOf(chunk);
            view.Objects = objects.VersionOf(chunk);
            for (int side = 0; side < sides.Length; side++)
            {
                var next = new Chunk(chunk.X + sides[side].X, chunk.Y + sides[side].Y);
                if (!IsInside(next))
                    continue;
                view.Versions[side] = VersionOf(next);
                view.Borders[side] = Border(chunk, side);
            }
        }

        // All that lies beyond that side or corner and touches this Chunk, whole: whatever a look reads of it.
        private Block?[] Border(Chunk chunk, int side)
        {
            (int x, int y) = sides[side];
            Spot corner = chunk.Corner;
            var seen = new Block?[x != 0 && y != 0 ? 1 : Chunk.Size];
            for (int i = 0; i < seen.Length; i++)
            {
                var spot = new Spot(corner.X + (x < 0 ? -1 : x > 0 ? Chunk.Size : i), corner.Y + (y < 0 ? -1 : y > 0 ? Chunk.Size : i));
                if (world.Contains(spot) && IsThere(Chunk.Of(spot)))
                    seen[i] = world[spot];
            }
            return seen;
        }
    }
}
