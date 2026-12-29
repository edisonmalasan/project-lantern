using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// What is on a Brewing Shelf that stands: nothing, one batch that brews, or its bottles. One for the whole World.
    /// Only the Host's ShelfHost changes it. Saved with the Object.
    /// </summary>
    public sealed partial class Shelf
    {
        private static readonly IReadOnlyList<Stack> nothing = Array.Empty<Stack>();

        /// <summary>One number per placement and then per batch, until the World closes.</summary>
        public int Number { get; internal set; }

        /// <summary>The estimated finish on the shared clock. Only a Host update makes bottles available.</summary>
        public double Until { get; internal set; }

        public int SecondsLeft(double now) => Brews == null ? 0 : (int)Math.Ceiling(Math.Clamp(Until - now, 0, Brewing.Seconds));

        /// <summary>The recipe of the batch. Null if none brews.</summary>
        public Recipe Brews { get; private set; }

        /// <summary>The very things that went into it, for whoever breaks the Shelf. Empty if none brews.</summary>
        public IReadOnlyList<Stack> Paid { get; private set; } = nothing;

        /// <summary>Remaining play seconds on the Host. A Guest uses SecondsLeft.</summary>
        public double Left { get; private set; }

        /// <summary>The bottles that are done, for anybody. Nothing while a batch brews.</summary>
        public Stack Waiting { get; internal set; }

        public bool IsEmpty => Brews == null && Waiting.IsNothing;

        internal void Begin(Recipe recipe, IReadOnlyList<Stack> paid)
        {
            Brews = recipe;
            Paid = paid;
            Left = Brewing.Seconds;
        }

        // False if it still brews after so many seconds more.
        internal bool Passes(double seconds)
        {
            Left -= seconds;
            // The many small steps of a minute add up to a hair more or less than it.
            if (Left > 1e-6)
                return false;
            Finish();
            return true;
        }

        // A fall takes the contents out before the World announces the removal.
        internal IReadOnlyList<Stack> Spill()
        {
            IReadOnlyList<Stack> stacks = Waiting.IsNothing ? Paid : new[] { Waiting };
            Waiting = default;
            ClearBatch();
            return stacks;
        }

        private void ClearBatch()
        {
            Brews = null;
            Paid = nothing;
            Left = 0;
            Until = 0;
        }

        // All that went in becomes the bottles, in one step.
        internal void Finish()
        {
            ItemCount made = Brews.Makes[0];
            Waiting = new Stack(made.Kind, made.Count);
            ClearBatch();
        }
    }
}
