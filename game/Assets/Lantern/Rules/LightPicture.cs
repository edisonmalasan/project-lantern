using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public readonly struct ShiningPlayer
    {
        public ShiningPlayer(int id, Body body, int light, int mostLight) { }
    }

    public sealed class LightPicture
    {
        public LightPicture(World world, Func<Chunk, bool> has = null) { }

        public Spot Corner { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int WorkedOut { get; private set; }
        public byte[] Cells { get; private set; } = new byte[0];
        public (byte Day, byte Lamp, byte Deep) this[Spot spot] => default;

        public (Spot Corner, int Width, int Height) Update(Picture view, IReadOnlyList<ShiningPlayer> players,
            IEnumerable<LightSource> lamps, int daylight) => default;

        public static IEnumerable<LightSource> Lamps(World world, WorldObjects objects, StuckFlames flames = null,
            IReadOnlyList<HungLamp> hung = null) => new LightSource[0];
    }
}
