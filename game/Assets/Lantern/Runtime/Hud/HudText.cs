namespace Lantern
{
    /// <summary>Every word shown over the game itself. The menus' words are in UiText.</summary>
    public static class HudText
    {
        public const string Wick = "Wick";
        public const string Reed = "Reed";
        public const string TheBell = "The Bell";

        // Lines of help. The key stands in front, so each begins with what to do with it. Seven words at most.
        public const string FreeFriend = "Tap to free your friend";
        public const string Shove = "Attack to shove";
        public const string Revive = "Stand close to revive your friend";
        public const string HoldOpen = "Hold to keep it open";
        public const string Heal = "Hold to heal";
        public const string Swing = "Hold to swing";
        public const string Jump = "Jump";
        public const string Dash = "Dash";
        public const string StartFight = "Jump, then swing up at the Clapper";

        /// <summary>The name beside a player's health. Made once for each display, not every frame.</summary>
        public static string Label(string name, bool own) => own ? name + " (you)" : name;
    }
}
