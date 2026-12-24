using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The Silt Diver: it swims through loose ground and bursts up under a player. Its place is the left one of its two
    /// Spots. On firm ground it can neither move nor attack. docs/sandbox/mob-numbers.md has it in detail.
    /// </summary>
    public static class SiltDiver
    {
        /// <summary>How wide its burst is. How high is Mob.AttackFar.</summary>
        public const float BurstWide = 2;

        /// <summary>How far across a player's middle may be from its own when it bursts.</summary>
        public const float BurstsAcross = 1;

        /// <summary>From how far it hears digging.</summary>
        public const float DiggingHeard = 15;

        private static Mob Diver => Mob.Of(MobKind.SiltDiver);

        private static bool IsLoose(Block block) => block.IsSolid && Digging.GroundOf(block.Kind) == Ground.Loose;

        /// <summary>Whether its whole body is in loose ground here.</summary>
        public static bool IsIn(World world, Spot at)
        {
            for (int x = 0; x < Diver.Columns; x++)
                if (!IsLoose(world[new Spot(at.X + x, at.Y)]))
                    return false;
            return true;
        }

        public static bool IsIn(World world, Mob digger, Spot at) => false;

        public static Spot Swim(World world, Mob digger, Spot from, DigHearing ear, IReadOnlyList<SeenPlayer> players,
            bool inTheDark, bool held = false) => from;

        public static Spot SwimTowards(World world, Mob digger, Spot from, float x, float y, bool held = false) => from;

        public static bool Sees(World world, Mob digger, Spot at, SeenPlayer player, bool inTheDark) => false;

        public static bool BurstsAt(World world, Mob digger, Spot at, SeenPlayer player) => false;

        public static Spot? Chimney(World world, Mob digger, Spot at) => null;

        public static Spot ComesUpAt(World world, Mob digger, Spot at) => at;

        /// <summary>
        /// Its next step through loose ground to the place nearest to (x, y): where it is when it goes nowhere.
        /// </summary>
        public static Spot SwimTowards(World world, Spot from, float x, float y) => !IsIn(world, from) ? from
            : FreeWay.Towards(from, to => IsIn(world, to), to =>
            {
                Body there = Diver.BodyAt(to);
                return (there.X - x) * (there.X - x) + (there.Y - y) * (there.Y - y);
            }, 0);

        /// <summary>
        /// Its next step: to the last digging it heard, else to the nearest player it sees. Sound goes before sight.
        /// </summary>
        public static Spot Swim(World world, Spot from, DigHearing ear, IReadOnlyList<SeenPlayer> players, bool inTheDark)
        {
            if (ear.Following is Spot dug)
                return SwimTowards(world, from, dug.X + 0.5f, dug.Y + 0.5f);
            Body body = Diver.BodyAt(from);
            Body? nearest = null;
            float best = float.MaxValue;
            foreach (SeenPlayer player in players)
            {
                float x = player.Body.X - body.X, y = player.Body.Y - body.Y;
                if (x * x + y * y >= best || !Sees(world, from, player, inTheDark))
                    continue;
                best = x * x + y * y;
                nearest = player.Body;
            }
            return nearest is Body them ? SwimTowards(world, from, them.X, them.Y) : from;
        }

        /// <summary>
        /// It looks out from just above the loose ground over it, along a free line. A column with something firm on its
        /// loose ground is blind.
        /// </summary>
        public static bool Sees(World world, Spot at, SeenPlayer player, bool inTheDark)
        {
            if (player.HasFallen)
                return false;
            for (int x = 0; x < Diver.Columns; x++)
            {
                var eye = new Spot(at.X + x, at.Y + 1);
                while (IsLoose(world[eye]))
                    eye = new Spot(eye.X, eye.Y + 1);
                // From inside something firm no line is free.
                if (MobSight.Sees(world, eye.X + 0.5f, eye.Y + 0.5f, player.Body, Diver.SightIn(inTheDark)))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Whether it may begin its warning here: in loose ground, free Spots above it, and the player near enough
        /// across and above, along a free line from over one of its Spots. Under the loose ground no line is free.
        /// </summary>
        public static bool BurstsAt(World world, Spot at, SeenPlayer player)
        {
            float middle = at.X + Diver.Columns / 2f, top = at.Y + 1;
            if (player.HasFallen || !IsIn(world, at) || Math.Abs(player.Body.X - middle) > BurstsAcross
                || player.Body.Y > top + Diver.AttackFar)
                return false;
            for (int x = 0; x < Diver.Columns; x++)
                if (world[new Spot(at.X + x, at.Y + 1)].IsSolid)
                    return false;
            for (int x = 0; x < Diver.Columns; x++)
                if (MobSight.IsClear(world, at.X + x + 0.5f, top + 0.5f, player.Body.X, player.Body.Y))
                    return true;
            return false;
        }
    }
}
