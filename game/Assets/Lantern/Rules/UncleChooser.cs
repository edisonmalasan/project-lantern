using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>What Great-Uncle Gulp does. The numbers will be sent: never change one.</summary>
    public enum UncleMove : byte
    {
        Flop = 0,
        Pips = 1,
        Pour = 2,
        Topple = 3,
        Clap = 4,
        Roll = 5,
        LittleFlop = 6,
        Bite = 7,
        Slurp = 8
    }

    /// <summary>One attack: what, by which of his bodies, and whom it means.</summary>
    public readonly struct UncleTurn
    {
        public readonly UncleMove Move;
        /// <summary>0, but for three little uncles: the number of the one whose turn it is.</summary>
        public readonly int Body;
        /// <summary>One player, or two for Pips. Nobody: his first Pour, which goes to his bed.</summary>
        public readonly IReadOnlyList<int> Targets;

        internal UncleTurn(UncleMove move, int body, params int[] targets)
        {
            Move = move;
            Body = body;
            Targets = targets;
        }
    }

    /// <summary>
    /// The Host's: what he does next, when, and to whom. He keeps each shape for a while and then pours himself out. From
    /// half his health he bites a hole of his own first, and leaves everybody time to spoil it.
    /// </summary>
    public sealed class UncleChooser
    {
        public UncleShape Shape => throw new NotImplementedException();
        public UncleChooser(Func<int, int> draw) { }
        public void Begin(double now) { }
        public void Becomes(UncleShape shape, double now, bool isBelowHalf) { }
        public void Over(double now, bool isBelowHalf) { }
        public UncleTurn? Next(double now, bool isBelowHalf, IReadOnlyDictionary<int, float> bodies, IEnumerable<BossPlayer> players) =>
            throw new NotImplementedException();
    }
}
