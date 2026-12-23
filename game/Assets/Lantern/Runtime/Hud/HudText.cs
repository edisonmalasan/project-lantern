using FishNet.Object;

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

        // Up to this many, hits are counted. Before that, how much of the boss was beaten says more.
        private const int CountedHits = 10;

        /// <summary>
        /// What to say after a lost attempt: how close it was, then on a second line one thing the players did for
        /// each other. Either may be missing, and with neither there is nothing to say.
        /// </summary>
        public static string AfterLoss(in FightLoss loss)
        {
            string close = HowClose(loss), deed = Deed(loss);
            return close.Length > 0 && deed.Length > 0 ? close + "\n" + deed : close + deed;
        }

        private static string HowClose(in FightLoss loss)
        {
            if (loss.HitsLeft == 1)
                return "The Bell was 1 hit from falling.";
            if (loss.HitsLeft <= CountedHits)
                return $"The Bell was {loss.HitsLeft} hits from falling.";

            // Named by the nearest quarter. Less than a quarter is no comfort, so it is left out.
            float beaten = 1f - loss.HealthShareLeft;
            return beaten < 0.25f ? ""
                : beaten < 0.375f ? "The Bell was a quarter beaten."
                : beaten < 0.625f ? "The Bell was half beaten."
                : "The Bell was three quarters beaten.";
        }

        private static string Deed(in FightLoss loss)
        {
            if (loss.Count <= 0)
                return "";

            switch (loss.Deed)
            {
                case TeamDeed.SnareFreed:
                    // Either may have left the game by now.
                    return loss.Helper != null && loss.Helped != null
                        ? $"{NameOf(loss.Helper)} freed {NameOf(loss.Helped)}{Times(loss.Count)}."
                        : $"The Snare was broken{Times(loss.Count)}.";
                case TeamDeed.Revived:
                    return $"A Ghost was revived{Times(loss.Count)}.";
                case TeamDeed.LightPassed:
                    return $"You shared {loss.Count} Light.";
                default:
                    return "";
            }
        }

        private static string NameOf(NetworkObject player) => SpiritIdentity.NameOf(SpiritIdentity.IsWick(player));

        private static string Times(int count) => count == 1 ? "" : count == 2 ? " twice" : $" {count} times";

        /// <summary>The name beside a player's health. Made once for each display, not every frame.</summary>
        public static string Label(string name, bool own) => own ? name + " (you)" : name;
    }
}
