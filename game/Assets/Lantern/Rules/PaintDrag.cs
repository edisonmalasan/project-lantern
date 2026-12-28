using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>One held press outside build mode. Feed the tool's footprints each frame and Finish on release.</summary>
    public sealed class PaintDrag
    {
        private readonly WorldGuest guest;
        private readonly PaintSide side;
        private readonly byte colour;
        private readonly HashSet<Spot> spots = new HashSet<Spot>();
        private Body last;
        private double elapsed;

        public PaintDrag(WorldGuest guest, PaintSide side, byte colour)
        {
            this.guest = guest;
            this.side = side;
            this.colour = colour;
        }

        public Refusal Step(double seconds, Body player, IEnumerable<Spot> touched)
        {
            // Every footprint kept for one window fits the same circle of reach, hence at most 11 by 11.
            Refusal previous = Refusal.None;
            if (spots.Any(at => !player.Reaches(at)))
                previous = Finish();
            foreach (Spot at in touched)
                if (player.Reaches(at) && guest.World.Contains(at))
                    spots.Add(at);
            if (spots.Count == 0)
                return previous;
            last = player;
            elapsed += seconds;
            if (elapsed + 1e-9 < 0.1)
                return previous;
            Refusal now = Finish();
            return previous == Refusal.None ? now : previous;
        }

        public Refusal Finish()
        {
            if (spots.Count == 0)
                return Refusal.None;
            Refusal why = guest.Paint(spots, side, colour, last);
            spots.Clear();
            elapsed = 0;
            return why;
        }
    }
}
