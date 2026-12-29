using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>What a Moth Lamp is after: a player or a lit lamp.</summary>
    public readonly struct Lure
    {
        /// <summary>The middle of it.</summary>
        public readonly float X, Y;
        public readonly bool IsLamp;
        /// <summary>The player's Id; -1 for a lamp.</summary>
        public readonly int Player;

        internal Lure(float x, float y, bool isLamp, int player)
        {
            X = x;
            Y = y;
            IsLamp = isLamp;
            Player = player;
        }
    }

    /// <summary>
    /// The Moth Lamp: it floats to the brightest thing and pours moths at it. docs/sandbox/mob-numbers.md has it in
    /// detail. How far it sees a player is Mob.Sight, how near one must be before it pours Mob.AttackFar.
    /// </summary>
    public static class MothLamp
    {
        public const int Moths = 5;

        /// <summary>How wide the fan of moths opens, and how far apart two moths are in it.</summary>
        public const float FanDegrees = 60, ApartDegrees = FanDegrees / (Moths - 1);

        /// <summary>From how far it sees a lit lamp, and how near it goes to one.</summary>
        public const float LampSight = 20, KeepsOffLamps = 2;

        private static Mob Moth => Mob.Of(MobKind.MothLamp);

        /// <summary>
        /// The brightest thing for a Moth Lamp with this body: a healing player; else the nearest lit lamp; else the
        /// player with the most Light, the nearer one if equal. All along a free line. Null if there is none.
        /// </summary>
        public static Lure? Brightest(World world, Body moth, IReadOnlyList<SeenPlayer> players, IEnumerable<Spot> lamps,
            bool inTheDark)
        {
            float far = Moth.SightIn(inTheDark);
            SeenPlayer? healing = null, brightest = null;
            float healingAway = float.MaxValue, brightestAway = float.MaxValue;
            foreach (SeenPlayer player in players)
            {
                if (!player.VisibleFrom(moth.X, moth.Y) || !MobSight.Sees(world, moth.X, moth.Y, player.Body, far))
                    continue;
                float away = Away(moth, player.Body.X, player.Body.Y);
                if (player.IsHealing && away < healingAway)
                {
                    healing = player;
                    healingAway = away;
                }
                if (brightest is SeenPlayer best && (player.Light < best.Light
                    || player.Light == best.Light && away >= brightestAway))
                    continue;
                brightest = player;
                brightestAway = away;
            }
            if (healing is SeenPlayer first)
                return new Lure(first.Body.X, first.Body.Y, false, first.Id);

            Lure? lamp = null;
            float lampAway = LampSight * LampSight;
            foreach (Spot at in lamps)
            {
                float x = at.X + 0.5f, y = at.Y + 0.5f, away = Away(moth, x, y);
                if (away > lampAway || !MobSight.IsClear(world, moth.X, moth.Y, x, y))
                    continue;
                lamp = new Lure(x, y, true, -1);
                lampAway = away;
            }
            if (lamp != null)
                return lamp;
            return brightest is SeenPlayer them ? new Lure(them.Body.X, them.Body.Y, false, them.Id) : (Lure?)null;
        }

        /// <summary>Whether a player is near enough to pour at, whatever it is after.</summary>
        public static bool MayPour(World world, Body moth, IReadOnlyList<SeenPlayer> players)
        {
            foreach (SeenPlayer player in players)
                if (player.VisibleFrom(moth.X, moth.Y) && MobSight.Sees(world, moth.X, moth.Y, player.Body, Moth.AttackFar))
                    return true;
            return false;
        }

        private static float Away(Body from, float x, float y) => (x - from.X) * (x - from.X) + (y - from.Y) * (y - from.Y);
    }
}
