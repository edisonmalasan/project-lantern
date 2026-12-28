using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>One place of the stall: what hangs there, and for how many Claim tickets.</summary>
    public readonly struct StallGood
    {
        /// <summary>None: it hangs there with its card "soon", and nobody can buy it yet.</summary>
        public readonly ItemKind Kind;
        public readonly int Tickets;

        public bool IsOnSale => Kind != ItemKind.None;

        public StallGood(ItemKind kind, int tickets)
        {
            Kind = kind;
            Tickets = tickets > 0 ? tickets : throw new ArgumentOutOfRangeException(nameof(tickets));
        }
    }

    /// <summary>
    /// The stall of the Night of Lost Things (#98, slice 2R-5): where its counter is and what it has. Every PC reads the
    /// same.
    /// </summary>
    public static class Stall
    {
        /// <summary>From the middle of the player to the middle of the counter: so near to buy, and so far closes the page.</summary>
        public const float Reach = 3, LeavesAt = 5;

        /// <summary>
        /// From left to right: an Outfit piece (step 3), The Other Boot (2S puts its item here), the Odd Glove (step 4).
        /// </summary>
        public static readonly IReadOnlyList<StallGood> Stock = Array.AsReadOnly(new[]
        {
            new StallGood(ItemKind.None, 5), new StallGood(ItemKind.None, 10), new StallGood(ItemKind.None, 15)
        });

        /// <summary>The middle of the counter, a body without a size.</summary>
        public static Body Counter(Area plot) => new Body(plot.X + WorldNight.PlotWidth / 2f, plot.Y + 1.5f, 0, 0);

        public static bool IsNear(Area plot, Body player) => player.IsWithin(Reach, Counter(plot).X, Counter(plot).Y);

        /// <summary>The page closes.</summary>
        public static bool HasLeft(Area plot, Body player) => !player.IsWithin(LeavesAt, Counter(plot).X, Counter(plot).Y);
    }
}
