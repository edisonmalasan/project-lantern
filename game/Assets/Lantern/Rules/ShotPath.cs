using System;

namespace Lantern.Rules
{
    /// <summary>Where a shot is at any time, worked out from its start alone, so that every PC gets the same.</summary>
    public readonly struct ShotPath
    {
        public readonly float X, Y, SpeedX, SpeedY, Falls;

        public ShotPath(float x, float y, float dirX, float dirY, float speed, float falls) => throw new NotImplementedException();

        public (float X, float Y) At(double seconds) => throw new NotImplementedException();
    }
}
