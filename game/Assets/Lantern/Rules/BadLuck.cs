using System;

namespace Lantern.Rules
{
    /// <summary>One character's misses in a row. It goes with the character into every World.</summary>
    public sealed class BadLuck
    {
        public int Misses(Counter counter) => 0;
        public bool Happens(Odds odds, Counter? counter, Rolls rolls, int luck) => throw new NotImplementedException();
        public void Forget(Counter counter) => throw new NotImplementedException();
        public byte[] Pack() => throw new NotImplementedException();
        public void Unpack(byte[] packed) => throw new NotImplementedException();
    }
}
