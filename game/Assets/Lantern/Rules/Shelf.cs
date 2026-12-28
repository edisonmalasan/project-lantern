using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// What is on a Brewing Shelf that stands: nothing, or one batch for the whole World. Only the Host's ShelfHost
    /// changes it. It is neither saved nor sent yet.
    /// </summary>
    public sealed class Shelf
    {
        private static readonly IReadOnlyList<Stack> nothing = Array.Empty<Stack>();

        /// <summary>The recipe of the batch. Null if the Shelf is empty.</summary>
        public Recipe Brews { get; private set; }

        /// <summary>The very things that went into it, for whoever breaks the Shelf. Empty if there is no batch.</summary>
        public IReadOnlyList<Stack> Paid { get; private set; } = nothing;

        /// <summary>So long it still brews, in seconds of play.</summary>
        public double Left { get; private set; }

        public bool IsEmpty => Brews == null;

        internal void Begin(Recipe recipe, IReadOnlyList<Stack> paid)
        {
            Brews = recipe;
            Paid = paid;
            Left = Brewing.Seconds;
        }
    }
}
