using Lantern.Rules;

namespace Lantern
{
    /// <summary>The menus' words, and the Bell's two hints. Words over the fight are in HudText.</summary>
    public static class UiText
    {
        public const string Title = "Project Lantern";
        public static string Play => Words("menu.play");
        // First World menu, help and feedback keys, words-step-1 sections 8, 9, 11 and 12.
        private static readonly System.Collections.Generic.Dictionary<string, string> words = new()
        {
            ["menu.play_world"] = "Play your World",
            ["help.dig"] = "Hold to dig",
            ["help.place"] = "Hold to place",
            ["help.quick_bar"] = "Choose what is in your hand",
            ["pause.leave_anyway"] = "Leave without saving",
            ["save.retry_leave.do"] = "Nothing is lost yet. Free some space, then try again.",
            ["save.ended.do"] = "What you did since the last save may be lost.",
            ["join.version"] = "Your game and your friend's are different versions.",
            ["join.version.do"] = "Update both games, then join again.",
            ["join.already_here"] = "This character is already in that World.",
            ["join.already_here.do"] = "Wait a moment, then try again. Is it open on another PC?",
            ["join.unreadable"] = "Your friend's game cannot read this character.",
            ["join.unreadable.do"] = "It is safe with you. Update both games, then join again.",
            ["load.failed"] = "Your World or your character could not be opened.",
            ["load.failed.do"] = "Try again. If that does not help, restart your PC.",
            ["end.host_closed"] = "Your friend closed the game.",
            ["refuse.tool_weak"] = "You need a stronger tool.",
            ["refuse.thread_hold"] = "Your thread cannot hold here.",
            ["refuse.thread_covered"] = "Something is in your thread's way.",
            ["refuse.taken_already"] = "You already took yours.",
            ["refuse.flame_limit"] = "You have all the spare flames you can use.",

            // Published keys from words-step-1 and words-step-2.
            ["menu.play"] = "Play",
            ["menu.join"] = "Join a friend",
            ["menu.cancel"] = "Cancel",
            ["load.loading"] = "Opening your World...",
            ["join.joining"] = "Going to your friend...",
            ["join.arriving"] = "The World is coming. One moment.",
            ["join.bad_address"] = "This address does not work.",
            ["join.bad_address.do"] = "Check how it is written.",
            ["join.no_answer"] = "No game answered.",
            ["join.no_answer.do"] = "Check the address, and that your friend is playing.",
            ["join.full"] = "This game is full.",
            ["join.full.do"] = "{number} can play here at the same time.",
            ["host.failed"] = "Your game could not start.",
            ["host.failed.do"] = "Is it already open on this PC?",
            ["load.in_use"] = "This World is already open in another game.",
            ["load.character_in_use"] = "This character is already open in another game.",
            ["load.in_use.do"] = "Close it there, then try again.",
            ["load.world_newer"] = "This World is newer than your game.",
            ["load.character_newer"] = "This character is newer than your game.",
            ["load.newer.do"] = "Update the game. Nothing was changed.",
            ["load.none_good"] = "This file is damaged, and no good copy is left.",
            ["load.none_good.do"] = "We kept the file.",
            ["end.lost"] = "The connection is gone.",
            ["end.host_left.do"] = "What you carry is safe with you.",
            ["end.lost.do"] = "You can join again. What you carry is safe.",
            ["refuse.too_far"] = "Too far away.",
            ["refuse.protected"] = "This has to stay.",
            ["refuse.protected.stall"] = "Not while the stall is here.",
            ["refuse.protected.wall"] = "Nobody can dig these walls.",
            ["refuse.protected.under"] = "Something stands on it. Take that away first.",
            ["refuse.first_lamp"] = "The first lamp always stays.",
            ["refuse.not_arrived"] = "This part of the World is still coming.",
            ["refuse.pick_too_weak"] = "Too hard. This needs a pick with power {number}.",
            ["refuse.taken"] = "Something is there already.",
            ["refuse.nothing_to_hold_on"] = "It needs a Block beside it, or a wall behind it.",
            ["refuse.somebody_there"] = "Somebody stands there.",
            ["refuse.cannot_be_placed"] = "You cannot place this.",
            ["refuse.changed"] = "A friend was faster.",
            ["refuse.chest_not_empty"] = "This chest is not empty.",
            ["refuse.no_more"] = "You have no more of these.",
            ["refuse.bag_full"] = "Your bag is full.",
            ["refuse.wall_there"] = "Take the old wall down first.",
            ["refuse.thread_loose"] = "Too loose. Your thread slips off.",
            ["pickup.line"] = "+ {number} {item}",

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
        public static string Join => Words("menu.join");
        public const string Address = "Host address";
        public static string Cancel => Words("menu.cancel");
        public const string Quit = "Quit";
        public const string Resume = "Resume";
        public static string Leave => Words("pause.leave_guest");
        public const string PauseHint = "The game keeps running.";
        public const string Starting = "Starting...";
        public static string Joining => Words("join.joining");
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

        internal static string ThreadReason(ThreadRefusal why) => why switch
        {
            ThreadRefusal.Loose => "refuse.thread_loose",
            ThreadRefusal.Covered => "refuse.thread_covered",
            ThreadRefusal.DoesNotHold => "refuse.thread_hold",
            ThreadRefusal.TooFar => "refuse.too_far",
            _ => null
        };

        // Host replies have no reliable cursor or tool. Only the same local step supplies those.
        internal static string Reason(Refusal why, WorldGuest me = null, Spot? target = null)
        {
            if (why == Refusal.Protected && me != null && target is Spot spot)
            {
                if (me.Ground?.IsUnknown(spot) == true)
                    return "refuse.not_arrived";
                if (me.World[spot].Kind == BlockKind.Frame)
                    return "refuse.protected.wall";
                if (Waking.IsFirstLamp(me.Objects, spot))
                    return "refuse.first_lamp";
                if (me.World[spot].Kind != BlockKind.None && me.Objects.IsProtected(spot))
                    return "refuse.protected.under";
            }
            return why switch
            {
                Refusal.TooFar => "refuse.too_far",
                Refusal.Protected => "refuse.protected",
                Refusal.StallProtected => "refuse.protected.stall",
                Refusal.PickTooWeak => "refuse.tool_weak",
                Refusal.Taken => "refuse.taken",
                Refusal.NothingToHoldOn => "refuse.nothing_to_hold_on",
                Refusal.SomebodyThere => "refuse.somebody_there",
                Refusal.CannotBePlaced => "refuse.cannot_be_placed",
                Refusal.Changed => "refuse.changed",
                Refusal.NotEmpty => "refuse.chest_not_empty",
                Refusal.NotInTheBag => "refuse.no_more",
                Refusal.NoRoom => "refuse.bag_full",
                Refusal.WallThere => "refuse.wall_there",
                Refusal.HoldsNoThread => "refuse.thread_hold",
                Refusal.TakenAlready => "refuse.taken_already",
                Refusal.HasEnough => "refuse.flame_limit",
                _ => null
            };
        }

        /// <summary>What to tell the player after a session ended. Empty when there is nothing to say.</summary>
        public static string Message(SessionEnd end, bool world = false, bool saved = false,
            Rules.SaveRefusal? file = null, bool character = false) => end switch
        {
            SessionEnd.HostLeft when world => Words("end.host_closed") + (saved ? "\n" + Words("end.host_left.do") : ""),
            SessionEnd.HostLeft => "The Host left the game.",
            SessionEnd.OtherVersion => Pair("join.version", "join.version.do"),
            SessionEnd.AlreadyHere => Pair("join.already_here", "join.already_here.do"),
            SessionEnd.CharacterUnreadable => Pair("join.unreadable", "join.unreadable.do"),
            SessionEnd.SaveInUse => Pair(character ? "load.character_in_use" : "load.in_use", "load.in_use.do"),
            SessionEnd.CannotOpenWorld when file == Rules.SaveRefusal.NewerGame =>
                Pair(character ? "load.character_newer" : "load.world_newer", "load.newer.do"),
            SessionEnd.CannotOpenWorld when file == Rules.SaveRefusal.Damaged => Pair("load.none_good", "load.none_good.do"),
            SessionEnd.CannotOpenWorld => Pair("load.failed", "load.failed.do"),
            SessionEnd.SaveFailed => Pair("save.failed", "save.ended.do"),
            SessionEnd.ConnectionLost => Words("end.lost") + (saved ? "\n" + Words("end.lost.do") : ""),
            SessionEnd.CouldNotJoin => Pair("join.no_answer", "join.no_answer.do"),
            SessionEnd.BadAddress => Pair("join.bad_address", "join.bad_address.do"),
            SessionEnd.GameFull => Pair("join.full", "join.full.do").Replace("{number}", GameSession.MaxPlayers.ToString()),
            SessionEnd.CouldNotHost => Pair("host.failed", "host.failed.do"),
            SessionEnd.CouldNotJoinThroughSteam =>
                "Could not reach the Host through Steam. Check they are still playing, then ask to be invited again.",
            SessionEnd.CouldNotHostThroughSteam =>
                "Could not start a game through Steam. Restart Steam and the game, then try again.",
            SessionEnd.SteamClosed => "Steam closed, so the game ended.",
            _ => ""
        };
    }
}
