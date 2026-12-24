using System;

namespace Lantern.Rules
{
    /// <summary>A Guest's end of everything that is said about the World. Not written yet: the tests come first.</summary>
    public sealed class WorldGuest
    {
        public WorldGuest(SavedCharacter character, Action<byte[]> send) { }
        public bool IsIn => false;
        public JoinRefusal Refused => JoinRefusal.None;
        public World World => null;
        public WorldObjects Objects => null;
        public ArrivedChunks Ground => null;
        public void Join() { }
        public Refusal Dig(Spot spot, Body player) => Refusal.None;
        public void Hear(byte[] message) { }
    }
}
