namespace Lantern
{
    /// <summary>Every word the player reads.</summary>
    public static class UiText
    {
        public const string Title = "Project Lantern";
        public const string Play = "Play";
        public const string Join = "Join";
        public const string Address = "Host address";
        public const string Cancel = "Cancel";
        public const string Resume = "Resume";
        public const string Leave = "Leave";
        public const string PauseHint = "The game keeps running.";
        public const string Starting = "Starting...";
        public const string Joining = "Joining...";

        /// <summary>What to tell the player after a session ended. Empty when there is nothing to say.</summary>
        public static string Message(SessionEnd end) => end switch
        {
            SessionEnd.HostLeft => "The Host left the game.",
            SessionEnd.ConnectionLost => "Lost the connection to the Host.",
            SessionEnd.CouldNotJoin => "No game answered. Check the address and that the Host is playing.",
            SessionEnd.BadAddress => "That address does not work. Check how it is written.",
            SessionEnd.GameFull => $"That game is full. It takes {GameSession.MaxPlayers} players.",
            SessionEnd.CouldNotHost => "Could not start a game. Is another copy already hosting on this PC?",
            _ => ""
        };
    }
}
