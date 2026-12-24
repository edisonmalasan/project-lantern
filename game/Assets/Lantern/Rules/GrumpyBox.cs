using System.Collections.Generic;

namespace Lantern.Rules
{
    public readonly struct Punch
    {
        public bool Up => false;
        public int Side => 0;
        public IReadOnlyList<int> Mobs => null;
    }

    public sealed class GrumpyBox
    {
        public const double Tune = 0.90, FistTime = 0.10, Sulk = 2.00, Airborne = 1.1;
        public const float FistFar = 2.5f, Beside = 1.5f, Within = 4f, ThrowHeight = 8f, ThrowSpeed = 29.4f, NearTheLid = 2f;
        public const int Damage = 38;

        public int Owner => 0;
        public Spot Cell => default;
        public double? TuneFrom => null;

        public bool Start(double at) => false;
        public bool FiresBy(double now) => false;
        public bool IsOnLid(Body body, float upSpeed) => false;
        public bool Wakes(World world, Body body, float upSpeed) => false;
        public Punch Strikes(World world, IEnumerable<Body> players, IReadOnlyList<(int Mob, Body Body)> mobs) => default;
    }

    public sealed class GrumpyBoxes
    {
        public const float AlongAim = 3f;
        public const int Higher = 2;

        public IReadOnlyList<GrumpyBox> All => new GrumpyBox[0];
        public GrumpyBox Of(int owner) => null;
        public bool Takes(Spot spot) => false;
        public bool CanStand(World world, Spot cell, int owner, ILampRoom room) => false;
        public Spot? Where(World world, Body player, float x, float y, int owner, ILampRoom room) => null;
        public static (float X, float Y) Along(World world, Body player, float dirX, float dirY) => default;
        public bool Stand(World world, int owner, Spot cell, ILampRoom room) => false;
        public IReadOnlyList<int> Settle(World world, ILampRoom room) => new int[0];
        public bool Remove(int owner) => false;
        public void Clear() { }
        public byte[] Pack() => new byte[4];
        public static GrumpyBoxes Unpack(byte[] bytes) => new GrumpyBoxes();
    }
}
