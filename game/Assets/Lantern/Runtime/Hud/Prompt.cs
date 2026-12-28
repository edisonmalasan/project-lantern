using UnityEngine;

namespace Lantern
{
    /// <summary>
    /// One line of help over the game: what to press and what it does. All is the list, the most important first,
    /// and only one shows at a time. PromptChooser decides when.
    /// </summary>
    internal sealed class Prompt
    {
        /// <summary>A button by its name on each device, and the binding of the Player action it stands for.</summary>
        internal sealed class Key
        {
            public readonly string Action, KeyboardPath, ControllerPath;
            private readonly string keyboard, xbox, playStation;

            public Key(string action, string keyboardPath, string keyboard, string controllerPath, string xbox,
                string playStation)
            {
                Action = action;
                KeyboardPath = keyboardPath;
                ControllerPath = controllerPath;
                this.keyboard = keyboard;
                this.xbox = xbox;
                this.playStation = playStation;
            }

            public string On(DeviceKind device) => device switch
            {
                DeviceKind.Xbox => xbox,
                DeviceKind.PlayStation => playStation,
                _ => keyboard
            };
        }

        // A test compares these with the game's real controls, so a changed binding cannot be forgotten here.
        private static readonly Key
            Jumping = new("Jump", "<Keyboard>/space", "Space", "<Gamepad>/buttonSouth", "A", "Cross"),
            Dashing = new("Dash", "<Keyboard>/leftShift", "Shift", "<Gamepad>/rightShoulder", "RB", "R1"),
            Attacking = new("Attack", "<Mouse>/leftButton", "Left mouse", "<Gamepad>/buttonWest", "X", "Square"),
            Healing = new("Heal", "<Keyboard>/f", "F", "<Gamepad>/buttonNorth", "Y", "Triangle"),
            Tethering = new("Tether", "<Mouse>/rightButton", "Right mouse", "<Gamepad>/leftTrigger", "LT", "L2"),
            Upwards = new("Move", "<Keyboard>/w", "W", "<Gamepad>/leftStick", "Stick up", "Stick up");

        public static readonly Prompt
            FreeFriend = new(HudText.FreeFriend, Tethering),
            Shove = new(HudText.Shove, Attacking),
            Revive = new(HudText.Revive),
            HoldOpen = new(HudText.HoldOpen, Tethering) { Lingers = true },
            Heal = new(HudText.Heal, Healing),
            Swing = new(HudText.Swing, Tethering) { Lingers = true },
            Jump = new(HudText.Jump, Jumping),
            Dash = new(HudText.Dash, Dashing),
            StartFight = new(HudText.StartFight, Upwards, Attacking);

        // The World has its own actions. The Bell's chooser and Player map stay separate.
        internal static readonly Key WorldUse = new("Use", "<Mouse>/leftButton", "Left mouse",
            "<Gamepad>/rightTrigger", "RT", "R2");
        private static readonly Key Choosing = new("Next place", "<Keyboard>/1", "1 to 8",
            "<Gamepad>/dpad/right", "D-pad left or right", "D-pad left or right");
        private static readonly Prompt Dig = new(UiText.Words("help.dig"), WorldUse),
            Place = new(UiText.Words("help.place"), WorldUse),
            QuickBar = new(UiText.Words("help.quick_bar"), Choosing);

        internal static Prompt ForWorld(Rules.WorldHint hint) => hint switch
        {
            Rules.WorldHint.Dig => Dig,
            Rules.WorldHint.Place => Place,
            Rules.WorldHint.QuickBar => QuickBar,
            _ => null
        };

        public static readonly Prompt[] All =
            { FreeFriend, Shove, Revive, HoldOpen, Heal, Swing, Jump, Dash, StartFight };

        private Prompt(string words, params Key[] keys)
        {
            Words = words;
            Keys = keys;
        }

        public string Words { get; }
        public Key[] Keys { get; }

        /// <summary>
        /// Its moment comes and goes quickly, so it stays a little longer than that, to be read and not flicker.
        /// </summary>
        public bool Lingers { get; private set; }
    }
}
