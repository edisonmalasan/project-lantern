using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The nearest Spot without a solid Block, for every Spot of a World at once. Counted in steps to the side, up and
    /// down. It takes the same time however full the World is and however many ask.
    /// </summary>
    internal sealed class FreeSpots
    {
        private readonly World world;
        // By Spot, row after row: the number of the nearest free one, or -1 if there is none at all.
        private readonly int[] nearest;

        public FreeSpots(World world)
        {
            this.world = world;
            nearest = new int[world.Width * world.Height];
            var next = new Queue<int>();
            for (int i = 0; i < nearest.Length; i++)
            {
                bool isFree = !world[SpotAt(i)].IsSolid;
                nearest[i] = isFree ? i : -1;
                if (isFree && HasSolidBeside(SpotAt(i)))
                    next.Enqueue(i);
            }
            // From all free ones outwards, one step at a time.
            while (next.Count > 0)
            {
                int from = next.Dequeue();
                foreach (Spot beside in Beside(SpotAt(from)))
                {
                    if (!world.Contains(beside) || nearest[NumberOf(beside)] != -1)
                        continue;
                    nearest[NumberOf(beside)] = nearest[from];
                    next.Enqueue(NumberOf(beside));
                }
            }
        }

        /// <summary>The Spot itself if it is free. In a World that is solid all over, it stays where it is, but inside.</summary>
        public Spot NearestTo(Spot spot)
        {
            var inside = new Spot(Math.Clamp(spot.X, 0, world.Width - 1), Math.Clamp(spot.Y, 0, world.Height - 1));
            int free = nearest[NumberOf(inside)];
            return free == -1 ? inside : SpotAt(free);
        }

        private bool HasSolidBeside(Spot spot)
        {
            foreach (Spot beside in Beside(spot))
                if (world.Contains(beside) && world[beside].IsSolid)
                    return true;
            return false;
        }

        private static Spot[] Beside(Spot spot) => new[]
        {
            new Spot(spot.X, spot.Y + 1), new Spot(spot.X - 1, spot.Y), new Spot(spot.X + 1, spot.Y), new Spot(spot.X, spot.Y - 1)
        };

        private int NumberOf(Spot spot) => spot.Y * world.Width + spot.X;

        private Spot SpotAt(int number) => new Spot(number % world.Width, number / world.Width);
    }
}
