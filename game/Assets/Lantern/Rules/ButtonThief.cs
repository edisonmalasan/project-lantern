namespace Lantern.Rules
{
    public static class ButtonThief
    {
        /// <summary>How fast it runs away, and after how long it drops what it took.</summary>
        public const float FleeSpeed = 8, GivesUpAfter = 12;

        /// <summary>So many of one material, or the coins of so many Mobs.</summary>
        public const int MaterialTaken = 3, MobsWorthOfCoins = 5;
    }
}
