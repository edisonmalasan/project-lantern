using System;

namespace Lantern.Rules
{
    public sealed class WorldClock
    {
        public const double BrightLasts = 0, DimLasts = 0, ChangeLasts = 0;

        public WorldClock(double time = 0) { }
        public double Time => throw new NotImplementedException();
        public void Passes(double seconds) => throw new NotImplementedException();
        public long Day => throw new NotImplementedException();
        public double IntoDay => throw new NotImplementedException();
        public bool IsDim => throw new NotImplementedException();
        public float Dimness => throw new NotImplementedException();
        public int Daylight => throw new NotImplementedException();
        public MobPlace SurfacePlace => throw new NotImplementedException();
    }
}
