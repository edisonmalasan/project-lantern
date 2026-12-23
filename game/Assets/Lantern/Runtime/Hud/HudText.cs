namespace Lantern
{
    /// <summary>Every word shown over the game itself. The menus' words are in UiText.</summary>
    public static class HudText
    {
        public const string Wick = "Wick";
        public const string Reed = "Reed";
        public const string TheBell = "The Bell";

        /// <summary>The name beside a player's health. Made once for each display, not every frame.</summary>
        public static string Label(string name, bool own) => own ? name + " (you)" : name;
    }
}
