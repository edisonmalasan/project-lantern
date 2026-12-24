using System.Collections.Generic;

namespace Lantern.Rules
{
    public readonly struct FriendThere
    {
        public FriendThere(int player, Body body, int health, int fullHealth, bool isGhost) { }
    }

    public sealed class FriendArrow
    {
        public int Player, Blocks;
        public float X, Y, Degrees;
        public bool Droops, IsEmber;
        public ScreenArea Box;
    }

    public sealed class PingMark
    {
        public Ping Ping;
        public int Blocks;
        public float X, Y, Degrees;
        public ScreenArea Box;
    }

    public sealed class EdgeMarks
    {
        public IReadOnlyList<FriendArrow> Arrows;
        public IReadOnlyList<PingMark> Pings;

        public static EdgeMarks Place(Picture picture, Body you, IReadOnlyList<FriendThere> friends, IEnumerable<Ping> pings,
            IReadOnlyList<ScreenArea> keptFree) => throw new System.NotImplementedException();
    }
}
