using System;

namespace Lantern.Rules
{
    /// <summary>The Host's end of everything that is said about the World. Not written yet: the tests come first.</summary>
    public sealed class WorldHost
    {
        public const int MostBytes = 65_536;

        public WorldHost(World world, WorldObjects objects, LooseItems loose, Visits visits) { }
        public void Connect(int player, Action<byte[]> send) { }
        public void Disconnect(int player) { }
        public bool IsIn(int player) => false;
        public void See(int player, Body body) { }
        public void Tick(double now) { }
        public void Changed(Spot spot) { }
        public void Hear(int player, byte[] message) { }
    }
}
