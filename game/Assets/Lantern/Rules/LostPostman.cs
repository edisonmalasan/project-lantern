using System;

namespace Lantern.Rules
{
    /// <summary>The Lost Postman's throw, from the warning on the Host to the letters on each PC.</summary>
    public static class LostPostman
    {
        private static Mob Line => Mob.Of(MobKind.LostPostman);
        private static FanShape Fan => (FanShape)Line.Attack;
        internal static bool HasLetter(int shot) => shot >= 0 && shot < Fan.Shots;
        internal static float Width => Fan.Across;
        internal static bool Bats(Weapon weapon) => weapon != null
            && (weapon.Class == WeaponClass.Steel || weapon.Style == HandStyle.Baton);

        /// <summary>Show help.letter_bat until this player has sent one back this night. Taking one comes first.</summary>
        public static bool ShowBatHelp(Weapon ready, LifeState state, bool warning, bool incoming,
            bool battedThisNight, bool canTake) =>
            state == LifeState.Stands && Bats(ready) && (warning || incoming) && !battedThisNight && !canTake;

        /// <summary>When his turn comes, start the warning only at the distance he tries to keep.</summary>
        public static bool StartThrow(MobAttack attack, Body from, Body player)
        {
            float x = player.X - from.X, y = player.Y - from.Y;
            float square = x * x + y * y;
            return square >= Line.KeepsFrom * Line.KeepsFrom && square <= Line.KeepsTo * Line.KeepsTo && attack.Start();
        }

        /// <summary>Where this throw began, even for a friend who first heard of it after he moved.</summary>
        public static MothFan Letters(MobState it)
        {
            if (it.Kind != MobKind.LostPostman || it.Act != MobAct.Strikes)
                throw new ArgumentException("There is no throw of letters here.", nameof(it));
            return new MothFan(it.FromX, it.FromY, it.AimX, it.AimY, Fan);
        }
    }
}
