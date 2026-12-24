using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>A candle's flame on one side of a Block.</summary>
    public readonly struct StuckFlame
    {
        public readonly Spot Spot;
        public readonly CellSide Side;
        /// <summary>Who threw it.</summary>
        public readonly int Player;
        /// <summary>When it goes out, on the clock of the PC that holds it.</summary>
        public readonly double Until;

        public StuckFlame(Spot spot, CellSide side, int player, double until)
        {
            Spot = spot;
            Side = side;
            Player = player;
            Until = until;
        }

        /// <summary>What it lights with, from the Spot in front of its side.</summary>
        public LightSource Light => throw new NotImplementedException();
    }

    /// <summary>
    /// The candle's flames that are stuck to Blocks (docs/sandbox/first-weapons.md, section 5). The Host keeps the list;
    /// every PC lights its own picture from it, so light itself is never sent. They are not saved with the World.
    /// </summary>
    public sealed class StuckFlames
    {
        public const int EachPlayer = 3, LightBlocks = 5;
        public const double Burns = 120;

        /// <summary>The next to go out comes first.</summary>
        public IReadOnlyList<StuckFlame> All => throw new NotImplementedException();

        /// <summary>
        /// A flame meets this side of this Block. False if nothing can stick there. A side that has one already keeps it,
        /// whoever threw it, and it burns as if new.
        /// </summary>
        public bool Stick(World world, int player, Spot spot, CellSide side, double now) => throw new NotImplementedException();

        /// <summary>Puts out what has burned long enough and what has lost its Block. True if any went out.</summary>
        public bool Prune(World world, double now) => throw new NotImplementedException();

        /// <summary>For somebody who joins late: each flame with the time it has left.</summary>
        public byte[] Pack(double now) => throw new NotImplementedException();

        /// <summary>Throws InvalidDataException if it is not such a list.</summary>
        public static StuckFlames Unpack(byte[] bytes, double now) => throw new NotImplementedException();
    }
}
