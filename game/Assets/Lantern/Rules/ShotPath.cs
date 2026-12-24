using System;

namespace Lantern.Rules
{
    /// <summary>Where a shot is at any time, worked out from its start alone, so that every PC gets the same.</summary>
    public readonly struct ShotPath
    {
        public readonly float X, Y, SpeedX, SpeedY, Falls;

        /// <summary>The direction may have any length but none.</summary>
        public ShotPath(float x, float y, float dirX, float dirY, float speed, float falls)
        {
            float length = (float)Math.Sqrt(dirX * dirX + dirY * dirY);
            if (!(length > 0f) || float.IsInfinity(length))
                throw new ArgumentException($"A shot goes some way, not ({dirX}, {dirY}).");
            X = x;
            Y = y;
            SpeedX = dirX / length * speed;
            SpeedY = dirY / length * speed;
            Falls = falls;
        }

        public (float X, float Y) At(double seconds) =>
            ((float)(X + SpeedX * seconds), (float)(Y + SpeedY * seconds - Falls / 2.0 * seconds * seconds));
    }
}
