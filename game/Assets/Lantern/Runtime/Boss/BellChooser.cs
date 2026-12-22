using System;
using System.Collections.Generic;

namespace Lantern
{
    /// <summary>The Host's rules for what the boss does next, and to whom.</summary>
    public sealed class BellChooser
    {
        private BellMove? last, beforeLast;
        private int lastTarget = -1;

        public void Reset()
        {
            last = beforeLast = null;
            lastTarget = -1;
        }

        /// <summary>
        /// A random one of the moves allowed now, but never the same one three times in a row.
        /// The roll gets a count and returns a number from zero to one less than it.
        /// </summary>
        public BellMove NextMove(IReadOnlyList<BellMove> allowed, Func<int, int> roll)
        {
            var choices = new List<BellMove>(allowed);
            if (last == beforeLast && choices.Count > 1 && last.HasValue)
                choices.Remove(last.Value);

            BellMove move = choices[roll(choices.Count)];
            Remember(move);
            return move;
        }

        /// <summary>Counts a move that was not chosen here, so the next choice takes it into account.</summary>
        public void Remember(BellMove move)
        {
            beforeLast = last;
            last = move;
        }

        /// <summary>
        /// Takes turns: the next living player after the last one aimed at. The list must not be empty.
        /// </summary>
        public int NextTarget(IReadOnlyList<int> living)
        {
            int next = int.MaxValue, lowest = int.MaxValue;
            foreach (int id in living)
            {
                lowest = Math.Min(lowest, id);
                if (id > lastTarget)
                    next = Math.Min(next, id);
            }
            return lastTarget = next < int.MaxValue ? next : lowest;
        }
    }
}
