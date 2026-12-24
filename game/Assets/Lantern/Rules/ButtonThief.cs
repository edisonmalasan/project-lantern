using System;
using System.Collections.Generic;

namespace Lantern.Rules
{
    /// <summary>
    /// The Button Thief: it walks up to a player, grabs, and runs. In a player's Light it freezes, as long as it holds
    /// nothing. What it does when is ThiefMind, what it holds Thefts. docs/sandbox/mob-numbers.md has it in detail.
    /// How far it sees is Mob.Sight, how near it grabs Mob.AttackFar.
    /// </summary>
    public static class ButtonThief
    {
        /// <summary>How fast it runs away, and after how long it drops what it took.</summary>
        public const float FleeSpeed = 8, GivesUpAfter = 12;

        /// <summary>So many of one material, or the coins of so many Mobs.</summary>
        public const int MaterialTaken = 3, MobsWorthOfCoins = 5;

        /// <summary>As luggage only so much of it, from the ground up, can be hit.</summary>
        public const float LuggageHeight = 0.9f;

        private static Mob Thief => Mob.Of(MobKind.ButtonThief);

        public static bool Sees(World world, Body thief, SeenPlayer player, bool inTheDark) =>
            !player.HasFallen && MobSight.Sees(world, thief.X, thief.Y, player.Body, Thief.SightIn(inTheDark));

        public static bool CanGrab(Body thief, Body player) => thief.IsWithin(Thief.AttackFar, player.X, player.Y);

        /// <summary>
        /// Whether it is in somebody's Light: within their own circle, on the side they face, along a free line. A
        /// lamp's light does not count.
        /// </summary>
        public static bool IsLit(World world, Body thief, IEnumerable<SeenPlayer> players)
        {
            foreach (SeenPlayer player in players)
            {
                if (player.HasFallen || (player.FacesRight ? thief.X < player.Body.X : thief.X > player.Body.X))
                    continue;
                var at = new Spot((int)Math.Floor(player.Body.X), (int)Math.Floor(player.Body.Y));
                float reach = (LightSource.Spirit(at, player.Light, player.MostLight).Strength - Light.Air)
                    / (float)Light.Air;
                if (MobSight.Sees(world, player.Body.X, player.Body.Y, thief, reach))
                    return true;
            }
            return false;
        }

        /// <summary>What can be hit of it here. It keeps its room, so it can always get up again.</summary>
        public static Body HitBody(Spot at, bool isLuggage)
        {
            Body whole = Thief.BodyAt(at);
            return isLuggage ? new Body(whole.X, at.Y + LuggageHeight / 2, whole.Width, LuggageHeight) : whole;
        }
    }
}
