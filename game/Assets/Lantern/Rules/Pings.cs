using System.Collections.Generic;

namespace Lantern.Rules
{
    public enum PingWord : byte { Here, Come, Wait, Help, Look }

    public enum PingOn : byte { Place, Chest, Mob, Thing }

    public enum PingAnswer : byte { Set, TooMany, TooFar, NotThere }

    public readonly struct PingRequest
    {
        public readonly PingWord Word;
        public readonly PingOn On;
        public readonly int Id;
        public readonly float X, Y;

        public PingRequest(PingWord word, PingOn on, int id, float x, float y)
        {
            Word = word;
            On = on;
            Id = id;
            X = x;
            Y = y;
        }
    }

    public sealed class Ping
    {
        public int Player, Id;
        public PingWord Word;
        public PingOn On;
        public float X, Y, Left;

        public Ping(int player, PingWord word, PingOn on, int id, float x, float y, float left = Pings.Lasts) { }
    }

    public interface IPingSights
    {
        IEnumerable<int> Mobs { get; }
        IEnumerable<int> Things { get; }
        Body? Mob(int id);
        Body? Thing(int id);
        bool IsLit(Spot spot);
    }

    public sealed class Pings
    {
        public const float Lasts = 10;

        public Pings(World world, WorldObjects objects, IPingSights sights) { }

        public IReadOnlyCollection<Ping> All => throw new System.NotImplementedException();
        public PingAnswer Ask(int player, Body body, PingRequest request) => throw new System.NotImplementedException();
        public void Leave(int player) => throw new System.NotImplementedException();
        public IReadOnlyList<int> Passes(float seconds) => throw new System.NotImplementedException();
    }

    public static class PingAim
    {
        public static PingRequest At(WorldObjects objects, IPingSights sights, float x, float y, PingWord word) => throw new System.NotImplementedException();

        public static PingRequest Toward(World world, WorldObjects objects, IPingSights sights, Picture picture, Body you,
            float x, float y, PingWord word) => throw new System.NotImplementedException();
    }
}
