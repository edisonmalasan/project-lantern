using System;
using System.Collections.Generic;
using System.Linq;

namespace Lantern.Rules
{
    /// <summary>For every boss: no attack three times in a row, and everybody is meant in turn. The Host's.</summary>
    internal sealed class BossTurns
    {
        private readonly Func<int, int> draw;
        private int? last, beforeLast;
        private int lastTarget;

        /// <summary>Given n, draw gives a whole number from 0 to n - 1.</summary>
        public BossTurns(Func<int, int> draw)
        {
            this.draw = draw;
            Forget();
        }

        /// <summary>A fight begins: nothing of the last one counts.</summary>
        public void Forget()
        {
            ForgetMoves();
            lastTarget = int.MinValue;
        }

        public void ForgetMoves() => last = beforeLast = null;

        /// <summary>One of these, but not what it did the last two times. Tell it with Did.</summary>
        public int Any(params int[] allowed)
        {
            // If nothing else is allowed, it is that again.
            if (last == beforeLast && last is int twice && allowed.Any(move => move != twice))
                allowed = allowed.Where(move => move != twice).ToArray();
            return allowed[draw(allowed.Length)];
        }

        public void Did(int move)
        {
            beforeLast = last;
            last = move;
        }

        /// <summary>The next of these players, by their numbers.</summary>
        public int Next(IEnumerable<int> players)
        {
            int[] inOrder = players.OrderBy(id => id).ToArray();
            int next = Array.FindIndex(inOrder, id => id > lastTarget);
            return lastTarget = inOrder[Math.Max(next, 0)];
        }
    }
}
