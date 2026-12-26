using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    public sealed class Trap
    {
        public Spot At => default;
        public bool FacesRight => false;
        public int TiedTo => 0;
        public PinOrgan Organ => null;
    }

    /// <summary>The traps of a World.</summary>
    public sealed class WorldTraps
    {
        public IReadOnlyList<Trap> All => Array.Empty<Trap>();
        public Trap Find(int number) => null;
        public int AddOrgan(Spot at, bool facesRight, int tiedTo = 0) => 0;
        public int AddThread(Spot from, Spot to) => 0;
        public bool Remove(int number) => false;
        public double? Began(int number) => null;

        public IReadOnlyList<(int Trap, PinEvent What)> Passes(World world, double now, double seconds,
            IReadOnlyList<TrapBody> players, IReadOnlyList<TrapBody> mobs, Func<Spot, bool> isNear) =>
            Array.Empty<(int, PinEvent)>();

        public bool Cross(int thread, double now, Func<Spot, bool> isNear) => false;

        public bool MayHit(int organ, double began, int pin, Guid who, Body there, double struck, double now) => false;

        public void Hits(int organ, double began, int pin, Guid who, double struck) { }

        public void GroundChanged(World world, Spot spot) { }

        public byte[] Pack() => Array.Empty<byte>();

        public void Unpack(byte[] packed) { }
    }
}
