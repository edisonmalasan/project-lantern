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
            (float wayX, float wayY) = Way(dirX, dirY);
            if (wayX == 0f && wayY == 0f)
                throw new ArgumentException($"A shot goes some way, not ({dirX}, {dirY}).");
            X = x;
            Y = y;
            SpeedX = wayX * speed;
            SpeedY = wayY * speed;
            Falls = falls;
        }

        /// <summary>
        /// The way of this blow's shot, with the speed that its player had on a thread. All of it together is no faster than
        /// Power.Fastest.
        /// </summary>
        internal ShotPath(Blow blow, Power power) : this(blow.X, blow.Y, blow.DirX, blow.DirY, power.Speed, power.Falls)
        {
            if (blow.MovesX == 0 && blow.MovesY == 0)
                return;
            double x = (double)SpeedX + blow.MovesX, y = (double)SpeedY + blow.MovesY, speed = Math.Sqrt(x * x + y * y);
            double part = speed > power.Fastest ? power.Fastest / speed : 1;
            SpeedX = (float)(x * part);
            SpeedY = (float)(y * part);
        }

        /// <summary>
        /// The same direction with length 1, or (0, 0) if this is none. In double, where the square of any float is
        /// neither nothing nor endless.
        /// </summary>
        internal static (float X, float Y) Way(float dirX, float dirY)
        {
            double length = Math.Sqrt((double)dirX * dirX + (double)dirY * dirY);
            return length > 0 && !double.IsInfinity(length)
                ? ((float)(dirX / length), (float)(dirY / length))
                : (0f, 0f);
        }

        public (float X, float Y) At(double seconds) =>
            ((float)(X + SpeedX * seconds), (float)(Y + SpeedY * seconds - Falls / 2.0 * seconds * seconds));
    }
}
