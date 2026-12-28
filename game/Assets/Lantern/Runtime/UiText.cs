namespace Lantern
{
    /// <summary>The menus' words, and the Bell's two hints. Words over the fight are in HudText.</summary>
    public static class UiText
    {
        public const string Title = "Project Lantern";
        public const string Play = "Play";
        // Draft keys from first-world-shell-ui. Keep the Writer's replacements together.
        private static readonly System.Collections.Generic.Dictionary<string, string> words = new()
        {
            ["menu.play_world"] = "Play World",
            ["pause.leave_anyway"] = "Leave without saving",
            ["save.retry_leave.do"] = "Check your disk space and try saving again.",
            ["save.ended.do"] = "Some changes may be lost.",

            ["save.failed"] = "This could not be saved. Is your disk full?",
            ["pause.leave"] = "Save and leave",
            ["pause.leave_guest"] = "Leave",
        };

        public static string Words(string key) => words[key];
        private static string Pair(string cause, string action) => Words(cause) + "\n" + Words(action);
        public static string World => Words("menu.play_world");
        public static string RetrySave => Pair("save.failed", "save.retry_leave.do");
        public static string LeaveAnyway => Words("pause.leave_anyway");
        public static string SaveAndLeave => Words("pause.leave");
        public const string Join = "Join";
        public const string Address = "Host address";
        public const string Cancel = "Cancel";
        public const string Quit = "Quit";
        public const string Resume = "Resume";
        public static string Leave => Words("pause.leave_guest");
        public const string PauseHint = "The game keeps running.";
        public const string Starting = "Starting...";
        public const string Joining = "Joining...";
        public const string Invite = "Invite a friend";
        public const string Controls = "Controls";
        public const string Settings = "Settings";
        public const string Back = "Back";
        public const string Music = "Music";
        public const string Effects = "Effects";
        public const string CameraShake = "Camera shake";
        public const string On = "On";
        public const string Off = "Off";
        public const string SettingsHint = "Left and right change a setting.";
        public const string Keyboard = "Keyboard and mouse";
        public const string Controller = "Controller (Xbox names in brackets)";
        public const string HitTheClapper = "Hit the Clapper to begin";
        public const string BellSilenced = "The Bell is silent! It will hang again soon.";
        public const string StillOpeningRoom = "Steam is still opening a room. Press Invite again in a moment.";
        public const string ThenHostAgain = "Then choose Leave, press Play again and invite your friend.";
        public const string StartedWithoutSteam =
            "This game was started without Steam, so nobody can be invited into it. " +
            "Choose Leave, press Play again and invite your friend.";
        public const string NeedsNormalStart =
            "Invitations do not work in the Unity Editor or from a command-line start. " +
            "Start the built game the normal way, with Steam running.";

        /// <summary>What to tell the player after a session ended. Empty when there is nothing to say.</summary>
        public static string Message(SessionEnd end) => end switch
        {
            SessionEnd.HostLeft => "The Host left the game.",
            SessionEnd.OtherVersion => "Your game and the Host's game need the same version. Check for updates.",
            SessionEnd.AlreadyHere => "This character is already in the World.",
            SessionEnd.CharacterUnreadable => "The Host could not read this character. Check your game version.",
            SessionEnd.SaveInUse => "Another copy of the game has this save open. Close it and try again.",
            SessionEnd.CannotOpenWorld => "Could not open the World or character. Check your saves and disk space.",
            SessionEnd.SaveFailed => Pair("save.failed", "save.ended.do"),
            SessionEnd.ConnectionLost => "Lost the connection to the Host.",
            SessionEnd.CouldNotJoin => "No game answered. Check the address and that the Host is playing.",
            SessionEnd.BadAddress => "That address does not work. Check how it is written.",
            SessionEnd.GameFull => $"That game is full. It takes {GameSession.MaxPlayers} players.",
            SessionEnd.CouldNotHost => "Could not start a game. Is another copy already hosting on this PC?",
            SessionEnd.CouldNotJoinThroughSteam =>
                "Could not reach the Host through Steam. Check they are still playing, then ask to be invited again.",
            SessionEnd.CouldNotHostThroughSteam =>
                "Could not start a game through Steam. Restart Steam and the game, then try again.",
            SessionEnd.SteamClosed => "Steam closed, so the game ended.",
            _ => ""
        };
    }
}
