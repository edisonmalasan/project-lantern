using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>For a picture: a stuck flame that was hit has let go here, at that time by the Host's clock, and flies at this.</summary>
    public readonly struct LeapingFlame
    {
        public readonly float X, Y;
        public readonly HitTarget Target;
        /// <summary>Whose flame it is.</summary>
        public readonly int Player;
        public readonly double At;

        public LeapingFlame(float x, float y, HitTarget target, int player, double at)
        {
            X = x;
            Y = y;
            Target = target;
            Player = player;
            At = at;
        }
    }

    /// <summary>
    /// A stuck flame on its way to the nearest enemy, after somebody hit it (docs/sandbox/first-weapons.md, section 5). The
    /// Host flies it: straight at where that enemy is now.
    /// </summary>
    public sealed class FlameLeap
    {
        /// <summary>How near an enemy must be, how fast it flies, and how far at most if they run.</summary>
        public const float Sight = 8f, Speed = 16f, Furthest = 12f;
        public const int Damage = 8;

        // It looks whom it touches so often on its way.
        private const float Piece = 0.1f;

        private double clock;
        private float flown;

        public FlameLeap(int player, float x, float y, int enemy, double now)
        {
            Player = player;
            X = FromX = x;
            Y = y;
            Enemy = enemy;
            clock = now;
        }

        public int Player { get; }
        /// <summary>Whom it flies at.</summary>
        public int Enemy { get; }
        /// <summary>The column where it was stuck.</summary>
        public float FromX { get; }
        public float X { get; private set; }
        public float Y { get; private set; }
        public bool IsOver { get; private set; }

        /// <summary>The nearest enemy that a flame here can see, or null: then it only flickers.</summary>
        public static int? Nearest(World world, float x, float y, IReadOnlyList<(int Enemy, Body Body)> enemies)
        {
            int? nearest = null;
            float best = Sight;
            foreach ((int enemy, Body body) in enemies)
            {
                float away = WeaponHost.Gap(body, x, y);
                if (away > best || nearest != null && away == best
                    || CellCast.First(world, x, y, body.X, body.Y, 0f, platformsStop: false) != null)
                    continue;
                best = away;
                nearest = enemy;
            }
            return nearest;
        }

        /// <summary>Flies on until now. Whom it hit: the first enemy that it touches, also another than it flies at.</summary>
        public int? Step(World world, IReadOnlyList<(int Enemy, Body Body)> enemies, double now)
        {
            float far = (float)(Math.Max(0, now - clock) * Speed);
            clock = Math.Max(clock, now);
            Body? goal = PorchLight.Find(enemies, Enemy);
            if (!(goal is Body there))
                IsOver = true;
            else
                while (!IsOver)
                {
                    foreach ((int enemy, Body body) in enemies)
                        if (body.Touches(X, Y, WeaponHost.TargetRadius))
                        {
                            IsOver = true;
                            return enemy;
                        }
                    float across = there.X - X, up = there.Y - Y, left = (float)Math.Sqrt(across * across + up * up);
                    float go = Math.Min(Piece, Math.Min(far, left));
                    if (flown >= Furthest)
                        IsOver = true;
                    if (IsOver || go <= 0)
                        break;
                    float x = X + across / left * go, y = Y + up / left * go;
                    IsOver = CellCast.First(world, X, Y, x, y, Shot.Radius, platformsStop: false) != null;
                    X = x;
                    Y = y;
                    flown += go;
                    far -= go;
                }
            return null;
        }
    }
}
